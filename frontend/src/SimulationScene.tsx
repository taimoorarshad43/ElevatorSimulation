import { OrbitControls, PerspectiveCamera } from "@react-three/drei";
import { Canvas, useFrame } from "@react-three/fiber";
import { useMemo, useRef } from "react";
import { Group, MathUtils } from "three";
import type {
  ElevatorStateSnapshot,
  FloorStateSnapshot,
  SystemStateSnapshot,
} from "./types";

const FLOOR_SPACING = 1.5;
const SHAFT_SPACING = 2.8;
const SHAFT_SIDE_PADDING = 1.7;
const SHAFT_OUTSET = 0.9;

function floorToY(floor: number, minFloor: number): number {
  return (floor - minFloor) * FLOOR_SPACING;
}

type ElevatorPosition = {
  elevatorId: number;
  x: number;
  z: number;
};

function getSideDistribution(elevatorCount: number): [number, number, number, number] {
  const basePerSide = Math.floor(elevatorCount / 4);
  const remainder = elevatorCount % 4;

  return [
    basePerSide + (remainder > 0 ? 1 : 0),
    basePerSide + (remainder > 1 ? 1 : 0),
    basePerSide + (remainder > 2 ? 1 : 0),
    basePerSide,
  ];
}

function distributeAlongSide(count: number, sideLength: number, padding: number): number[] {
  if (count <= 0) {
    return [];
  }
  if (count === 1) {
    return [0];
  }

  const min = -sideLength / 2 + padding;
  const max = sideLength / 2 - padding;
  const step = (max - min) / (count - 1);

  return Array.from({ length: count }, (_, index) => min + step * index);
}

function getPerimeterElevatorPositions(
  elevatorCount: number,
  buildingWidth: number,
  buildingDepth: number,
): ElevatorPosition[] {
  const [frontCount, rightCount, backCount, leftCount] = getSideDistribution(elevatorCount);
  const frontOffsets = distributeAlongSide(frontCount, buildingWidth, SHAFT_SIDE_PADDING);
  const rightOffsets = distributeAlongSide(rightCount, buildingDepth, SHAFT_SIDE_PADDING);
  const backOffsets = distributeAlongSide(backCount, buildingWidth, SHAFT_SIDE_PADDING);
  const leftOffsets = distributeAlongSide(leftCount, buildingDepth, SHAFT_SIDE_PADDING);

  const halfWidth = buildingWidth / 2;
  const halfDepth = buildingDepth / 2;
  const positions: ElevatorPosition[] = [];
  let elevatorId = 0;

  for (const x of frontOffsets) {
    positions.push({
      elevatorId: elevatorId++,
      x,
      z: -halfDepth - SHAFT_OUTSET,
    });
  }

  for (const z of rightOffsets) {
    positions.push({
      elevatorId: elevatorId++,
      x: halfWidth + SHAFT_OUTSET,
      z,
    });
  }

  for (const x of backOffsets) {
    positions.push({
      elevatorId: elevatorId++,
      x,
      z: halfDepth + SHAFT_OUTSET,
    });
  }

  for (const z of leftOffsets) {
    positions.push({
      elevatorId: elevatorId++,
      x: -halfWidth - SHAFT_OUTSET,
      z,
    });
  }

  return positions;
}

function ElevatorCar({
  elevator,
  x,
  z,
  minFloor,
  motionResponsiveness,
}: {
  elevator: ElevatorStateSnapshot;
  x: number;
  z: number;
  minFloor: number;
  motionResponsiveness: number;
}) {
  const ref = useRef<Group>(null);
  const targetY = floorToY(elevator.currentFloor, minFloor);

  useFrame((_, delta) => {
    if (!ref.current) {
      return;
    }
    const blend = 1 - Math.exp(-delta * motionResponsiveness);
    ref.current.position.y = MathUtils.lerp(ref.current.position.y, targetY, blend);
  });

  const occupantDots = useMemo(() => {
    const maxRender = Math.min(8, elevator.occupants.length);
    return Array.from({ length: maxRender }, (_, index) => {
      const row = Math.floor(index / 4);
      const col = index % 4;
      return {
        key: `occ-${index}`,
        x: -0.42 + col * 0.28,
        y: -0.22 + row * 0.26,
      };
    });
  }, [elevator.occupants.length]);

  return (
    <group ref={ref} position={[x, targetY, z]}>
      <mesh castShadow>
        <boxGeometry args={[1.35, 1.4, 1.15]} />
        <meshStandardMaterial
          color={elevator.state === "OpeningDoors" ? "#8b5cf6" : "#6366f1"}
          metalness={0.2}
          roughness={0.35}
        />
      </mesh>
      {occupantDots.map((dot) => (
        <mesh key={dot.key} position={[dot.x, dot.y, 0.62]}>
          <sphereGeometry args={[0.08, 12, 12]} />
          <meshStandardMaterial color="#fbbf24" />
        </mesh>
      ))}
    </group>
  );
}

function WaitingPeople({
  floor,
  buildingWidth,
  buildingDepth,
  minFloor,
}: {
  floor: FloorStateSnapshot;
  buildingWidth: number;
  buildingDepth: number;
  minFloor: number;
}) {
  const y = floorToY(floor.floor, minFloor);
  const xStart = -buildingWidth / 2 + 1.1;
  const zBase = -buildingDepth / 2 - 1.4;
  const maxRendered = Math.min(15, floor.waitingPeople.length);

  return (
    <group>
      {Array.from({ length: maxRendered }, (_, index) => {
        const row = Math.floor(index / 5);
        const col = index % 5;
        return (
          <mesh
            key={`wait-${floor.floor}-${index}`}
            position={[xStart + col * 0.26, y - 0.18 + row * 0.24, zBase]}
          >
            <sphereGeometry args={[0.09, 10, 10]} />
            <meshStandardMaterial color="#34d399" />
          </mesh>
        );
      })}
    </group>
  );
}

function SceneContents({
  state,
  motionResponsiveness,
}: {
  state: SystemStateSnapshot;
  motionResponsiveness: number;
}) {
  const floorCount = state.maxFloor - state.minFloor + 1;
  const buildingHeight = floorCount * FLOOR_SPACING;
  const maxPerSide = Math.max(1, Math.ceil(state.elevators.length / 4));
  const sideSpan = maxPerSide > 1 ? (maxPerSide - 1) * SHAFT_SPACING : 0;
  const buildingWidth = Math.max(11, sideSpan + 7.4);
  const buildingDepth = buildingWidth;
  const centerY = (buildingHeight - FLOOR_SPACING) / 2;
  const elevatorPositions = getPerimeterElevatorPositions(
    state.elevators.length,
    buildingWidth,
    buildingDepth,
  );
  const positionByElevatorId = new Map(
    elevatorPositions.map((position) => [position.elevatorId, position] as const),
  );

  return (
    <>
      <ambientLight intensity={0.7} />
      <directionalLight position={[10, 24, 12]} intensity={1.15} castShadow />

      <mesh position={[0, centerY, 0]} receiveShadow>
        <boxGeometry args={[buildingWidth, buildingHeight + 1.2, buildingDepth]} />
        <meshPhysicalMaterial
          color="#dbeafe"
          transparent
          opacity={0.12}
          roughness={0.2}
          metalness={0}
          clearcoat={1}
        />
      </mesh>

      {Array.from({ length: floorCount }, (_, index) => {
        const floor = state.minFloor + index;
        const y = floorToY(floor, state.minFloor);
        return (
          <group key={`floor-${floor}`}>
            <mesh position={[0, y - 0.55, 0]}>
              <boxGeometry args={[buildingWidth + 0.7, 0.08, buildingDepth + 0.3]} />
              <meshStandardMaterial color="#64748b" transparent opacity={0.24} />
            </mesh>
          </group>
        );
      })}

      {elevatorPositions.map((position) => (
        <mesh key={`shaft-${position.elevatorId}`} position={[position.x, centerY, position.z]}>
          <boxGeometry args={[1.55, buildingHeight + 1.2, 1.35]} />
          <meshPhysicalMaterial color="#bfdbfe" transparent opacity={0.18} roughness={0.3} />
        </mesh>
      ))}

      {state.floors.map((floor) => (
        <WaitingPeople
          key={`waiting-${floor.floor}`}
          floor={floor}
          buildingWidth={buildingWidth}
          buildingDepth={buildingDepth}
          minFloor={state.minFloor}
        />
      ))}

      {state.elevators.map((elevator) => {
        const position = positionByElevatorId.get(elevator.elevatorId);
        if (!position) {
          return null;
        }

        return (
          <ElevatorCar
            key={elevator.elevatorId}
            elevator={elevator}
            x={position.x}
            z={position.z}
            minFloor={state.minFloor}
            motionResponsiveness={motionResponsiveness}
          />
        );
      })}
    </>
  );
}

export function SimulationScene({
  state,
  motionResponsiveness,
}: {
  state: SystemStateSnapshot;
  motionResponsiveness: number;
}) {
  const floorCount = state.maxFloor - state.minFloor + 1;
  const buildingHeight = floorCount * FLOOR_SPACING;
  const maxPerSide = Math.max(1, Math.ceil(state.elevators.length / 4));
  const sideSpan = maxPerSide > 1 ? (maxPerSide - 1) * SHAFT_SPACING : 0;
  const buildingWidth = Math.max(11, sideSpan + 7.4);
  const buildingDepth = buildingWidth;
  const centerY = (buildingHeight - FLOOR_SPACING) / 2;
  const framingSpan = Math.max(buildingWidth, buildingHeight, buildingDepth);
  const cameraDistance = framingSpan * 2.2;
  const cameraHeight = centerY + buildingHeight * 0.25;

  return (
    <Canvas shadows dpr={[1, 2]}>
      <color attach="background" args={["#ffffff"]} />
      <PerspectiveCamera makeDefault position={[0, cameraHeight, cameraDistance]} fov={38} near={0.1} far={500} />
      <SceneContents state={state} motionResponsiveness={motionResponsiveness} />
      <OrbitControls
        target={[0, centerY, 0]}
        minDistance={4}
        maxDistance={framingSpan * 9}
        minPolarAngle={0.08}
        maxPolarAngle={Math.PI * 0.495}
        enablePan
        enableDamping
        dampingFactor={0.08}
      />
    </Canvas>
  );
}
