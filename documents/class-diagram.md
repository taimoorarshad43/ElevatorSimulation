# Elevator Simulation Class Diagram

```mermaid
classDiagram
direction LR

class IElevatorRoutingStrategy {
  <<interface>>
  +Step(elevator: Elevator) void
}

class IElevatorScheduler {
  <<interface>>
  +SelectElevator(elevators, requestFloor, requestedDirection) Elevator
}

class Elevator {
  +Id: int
  +CurrentFloor: int
  +MinFloor: int
  +MaxFloor: int
  +Direction: Direction
  +State: ElevatorState
  +Capacity: int
  +OccupancyCount: int
  +Stops
  +Step() void
  +AddStop(floor: int) bool
  +TryBoard(person: Person) bool
  +UnloadAtCurrentFloor() IReadOnlyList~Person~
}

class Person {
  +Id: int
  +StartFloor: int
  +DestinationFloor: int
  +CurrentFloor: int
  +AssignedElevatorId: int?
  +State: PersonState
  +WaitSteps: int
  +RideSteps: int
  +DesiredDirection: Direction
  +AssignToElevator(elevatorId: int) void
  +Board(elevatorId: int, currentFloor: int) void
  +Arrive(currentFloor: int) void
  +CountStep() void
}

class LookRoutingStrategy {
  +Step(elevator: Elevator) void
}

class NearestStopRoutingStrategy {
  +Step(elevator: Elevator) void
}

class NearestElevatorScheduler {
  +SelectElevator(elevators, requestFloor, requestedDirection) Elevator
}

class ElevatorController {
  +HandlePersonRequest(startFloor: int, destinationFloor: int) bool
  +Step() void
  +GetSystemState() SystemStateSnapshot
  +WaitingPeopleCount: int
  +RidingPeopleCount: int
  +ArrivedPeopleCount: int
}

class SystemStateSnapshot {
  <<record>>
  +MinFloor: int
  +MaxFloor: int
  +ControllerSteps: int
  +Elevators: IReadOnlyList~ElevatorStateSnapshot~
  +Floors: IReadOnlyList~FloorStateSnapshot~
  +People: IReadOnlyList~PersonSnapshot~
}

class ElevatorStateSnapshot {
  <<record>>
  +ElevatorId: int
  +CurrentFloor: int
  +Direction: Direction
  +State: ElevatorState
  +Occupants: IReadOnlyList~PersonSnapshot~
}

class FloorStateSnapshot {
  <<record>>
  +Floor: int
  +WaitingPeople: IReadOnlyList~PersonSnapshot~
}

class PersonSnapshot {
  <<record>>
  +PersonId: int
  +StartFloor: int
  +DestinationFloor: int
  +State: PersonState
  +AssignedElevatorId: int?
}

class Direction {
  <<enum>>
  Down
  Idle
  Up
}

class ElevatorState {
  <<enum>>
  Idle
  Moving
  OpeningDoors
  ClosingDoors
}

class PersonState {
  <<enum>>
  InHall
  InCar
  Arrived
}

IElevatorRoutingStrategy <|.. LookRoutingStrategy
IElevatorRoutingStrategy <|.. NearestStopRoutingStrategy
IElevatorScheduler <|.. NearestElevatorScheduler

ElevatorController *-- "1..*" Elevator : manages
ElevatorController o-- "0..*" Person : tracks
ElevatorController --> IElevatorScheduler : uses
ElevatorController --> IElevatorRoutingStrategy : configures

Elevator --> IElevatorRoutingStrategy : delegates routing
Elevator *-- "0..*" Person : occupants
Elevator --> Direction
Elevator --> ElevatorState

Person --> PersonState
Person --> Direction : DesiredDirection

SystemStateSnapshot *-- "1..*" ElevatorStateSnapshot : elevators
SystemStateSnapshot *-- "1..*" FloorStateSnapshot : floors
SystemStateSnapshot *-- "0..*" PersonSnapshot : people

ElevatorStateSnapshot --> Direction
ElevatorStateSnapshot --> ElevatorState
ElevatorStateSnapshot *-- "0..*" PersonSnapshot : occupants
FloorStateSnapshot *-- "0..*" PersonSnapshot : waitingPeople
PersonSnapshot --> PersonState
```
