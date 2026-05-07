# Domain and Behavioral Design

## Purpose

This document captures the domain model and execution behavior for the elevator simulation.
## Scope

- Multi-elevator simulation within configurable floor bounds.
- Person trip requests (`startFloor -> destinationFloor`) with assignment and transport lifecycle.
- Pluggable per-elevator routing strategies (`Look`, `Scan`, `Sstf`).
- Configurable linear movement energy model.
- Two execution surfaces:
  - local CLI loop
  - stateful in-memory HTTP API for frontend control

## Non-Goals (Current)

- Real-time async dispatching or multithreaded simulation internals.
- Persistence (database/event store) of simulation history.
- Production-grade authz/authn and multi-tenant API sessions.
- Elevator sub-systems like emergency handling, sensors, door safety timing realism.

## Repository Boundaries

| Path | Responsibility |
|---|---|
| `ElevatorSimulation.Domain` | Core entities, enums, routing interfaces/implementations, energy model |
| `ElevatorSimulation.Application` | Orchestration (`ElevatorController`) and scheduling (`IElevatorScheduler`) |
| `ElevatorSimulation.Api` | Minimal API endpoints and stateful `SimulationHost` |
| `ElevatorSimulation.Cli` | Interactive command loop for manual simulation driving |
| `ElevatorSimulation.Tests` | Unit and integration tests (including API integration via `WebApplicationFactory`) |
| `frontend` | React + Three.js visualization and API client |

## High-Level Architecture

```mermaid
flowchart LR
    UI[React Frontend] -->|HTTP JSON| API[ElevatorSimulation.Api]
    CLI[ElevatorSimulation.Cli] --> APP[ElevatorSimulation.Application]
    API --> HOST[SimulationHost]
    HOST --> APP
    APP --> DOMAIN[ElevatorSimulation.Domain]
    UI -.configure/step/add person.-> API
```

## Domain Model (Core Types)

| Type | Layer | Responsibility |
|---|---|---|
| `Elevator` | Domain | Maintains current floor, stops, occupants, direction/state, and move energy consumption |
| `Person` | Domain | Represents rider lifecycle and wait/ride timing counters |
| `IElevatorRoutingStrategy` | Domain | Defines per-tick movement behavior for one elevator |
| `LookRoutingStrategy` / `ScanRoutingStrategy` / `SstfRoutingStrategy` | Domain | Concrete routing policies |
| `IElevatorScheduler` | Application | Selects which elevator should service a pickup request |
| `NearestElevatorScheduler` | Application | Chooses nearest elevator by absolute floor distance, then lowest id |
| `ElevatorController` | Application | Orchestrates requests, assignment, stepping, boarding/unloading, and snapshot projection |
| `SimulationHost` | API | Thread-safe in-memory host around one `ElevatorController` instance |

## Structural Class Diagram

```mermaid
classDiagram
direction LR

class ElevatorController {
  +HandlePersonRequest(startFloor, destinationFloor) bool
  +Step() void
  +GetSystemState() SystemStateSnapshot
}

class Elevator {
  +Id: int
  +CurrentFloor: int
  +Direction: Direction
  +State: ElevatorState
  +EnergyConsumed: decimal
  +Step() void
  +AddStop(floor) bool
  +TryBoard(person) bool
  +UnloadAtCurrentFloor() IReadOnlyList~Person~
}

class Person {
  +Id: int
  +StartFloor: int
  +DestinationFloor: int
  +State: PersonState
  +WaitSteps: int
  +RideSteps: int
  +AssignToElevator(id) void
  +Board(id, floor) void
  +Arrive(floor) void
}

class IElevatorScheduler {
  <<interface>>
  +SelectElevator(elevators, requestFloor, requestedDirection) Elevator
}

class NearestElevatorScheduler
class IElevatorRoutingStrategy {
  <<interface>>
  +Step(elevator) void
}
class LookRoutingStrategy
class ScanRoutingStrategy
class SstfRoutingStrategy

ElevatorController *-- Elevator : manages many
ElevatorController o-- Person : tracks
ElevatorController --> IElevatorScheduler : uses
Elevator --> IElevatorRoutingStrategy : delegates

IElevatorScheduler <|.. NearestElevatorScheduler
IElevatorRoutingStrategy <|.. LookRoutingStrategy
IElevatorRoutingStrategy <|.. ScanRoutingStrategy
IElevatorRoutingStrategy <|.. SstfRoutingStrategy
```

## Elevator State Machine

`Elevator.Step()` uses explicit pending door flags, so door operations are separate ticks.

```mermaid
stateDiagram-v2
    [*] --> Idle

    Idle --> OpeningDoors: stop reached or add stop at current floor
    OpeningDoors --> ClosingDoors: next tick
    ClosingDoors --> Idle: next tick
    Moving --> OpeningDoors: arrives at requested stop
    Moving --> Idle: no pending stops
    Idle --> Moving: pending stops and routing moves
```

## Behavioral Sequence: Person Request to Arrival

```mermaid
sequenceDiagram
    participant Client as CLI/API Client
    participant Controller as ElevatorController
    participant Scheduler as IElevatorScheduler
    participant Elevator as Elevator
    participant Person as Person

    Client->>Controller: HandlePersonRequest(start, destination)
    Controller->>Person: create + enqueue by start floor
    Controller->>Scheduler: SelectElevator(available, start, desiredDirection)
    Scheduler-->>Controller: selected elevator
    Controller->>Elevator: AddStop(start)

    loop each simulation tick
      Client->>Controller: Step()
      Controller->>Elevator: Step()
      alt elevator state == OpeningDoors
        Controller->>Elevator: UnloadAtCurrentFloor()
        Controller->>Elevator: TryBoard(waiting person)
        Controller->>Elevator: AddStop(destination)
      end
      Controller->>Controller: AssignWaitingPeopleToElevators()
    end

    Elevator->>Person: Arrive(currentFloor)
```

## Routing Strategy Behavior Summary

| Strategy | High-level behavior | Typical tradeoff |
|---|---|---|
| `Look` | Sweep only as far as farthest request in current direction, then reverse | Reduces unnecessary boundary travel vs SCAN |
| `Scan` | Continue sweep to building boundary before reversing | Predictable scan pattern, can over-travel |
| `Sstf` | Move toward nearest requested stop each tick | Good local responsiveness, can be globally unfair |

## Domain Invariants to Preserve

- `minFloor < maxFloor`.
- `elevatorCount > 0` and `elevatorCount <= floorCount`.
- `1 <= elevatorCapacity <= Elevator.MaxCapacity`.
- Person trips require valid floor range and `startFloor != destinationFloor`.
- Person lifecycle is monotonic: `InHall -> InCar -> Arrived`.
- `TotalSteps == WaitSteps + RideSteps`.
- Energy increments only when movement between floors occurs.

## Extension Notes

### Add a new routing strategy

1. Implement `IElevatorRoutingStrategy`.
2. Add enum member in `RoutingStrategyType`.
3. Wire in `RoutingStrategyFactory`.
4. Add strategy tests and API mixed-strategy config coverage.
5. Update `frontend/src/types.ts` routing option union and UI options.

### Change scheduling behavior

1. Update `IElevatorScheduler` implementation(s).
2. Verify assignment + capacity edge cases in `ElevatorControllerTests`.
3. Confirm API and frontend behavior stays deterministic under new policy.

### Add simulation clock or variable elevator speed

1. Keep `Step()` as the deterministic orchestration boundary in `ElevatorController`.
2. Introduce explicit clock semantics (`stepDurationMs` or equivalent) at configuration/model layer.
3. Add per-elevator speed policy (for example, `floorsPerStep` or movement budget) in domain/application logic, not transport layers.
4. Preserve snapshot and API compatibility by extending fields additively where possible.
