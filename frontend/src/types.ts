export type Direction = "Down" | "Idle" | "Up";
export type ElevatorState = "Idle" | "Moving" | "OpeningDoors" | "ClosingDoors";
export type PersonState = "InHall" | "InCar" | "Arrived";
export type RoutingStrategyType = "Look" | "Scan" | "Sstf";

export interface PersonSnapshot {
  personId: number;
  startFloor: number;
  destinationFloor: number;
  state: PersonState;
  waitSteps: number;
  rideSteps: number;
  totalSteps: number;
  assignedElevatorId: number | null;
}

export interface ElevatorStateSnapshot {
  elevatorId: number;
  currentFloor: number;
  direction: Direction;
  state: ElevatorState;
  energyConsumed: number;
  occupancyCount: number;
  capacity: number;
  stops: number[];
  occupants: PersonSnapshot[];
}

export interface FloorStateSnapshot {
  floor: number;
  waitingPeople: PersonSnapshot[];
}

export interface SystemStateSnapshot {
  minFloor: number;
  maxFloor: number;
  controllerSteps: number;
  totalEnergyConsumed: number;
  totalWaitStepIncrements: number;
  totalRideStepIncrements: number;
  waitingPeopleCount: number;
  ridingPeopleCount: number;
  arrivedPeopleCount: number;
  elevators: ElevatorStateSnapshot[];
  floors: FloorStateSnapshot[];
  people: PersonSnapshot[];
}

export interface SimulationConfiguration {
  elevatorCount: number;
  elevatorCapacity: number;
  minFloor: number;
  maxFloor: number;
  baseMoveEnergy: number;
  energyPerAdditionalCapacityUnit: number;
  elevatorStrategies: RoutingStrategyType[] | null;
}

export const ROUTING_OPTIONS: RoutingStrategyType[] = ["Look", "Scan", "Sstf"];
