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
  +SelectElevator(elevators: IEnumerable~Elevator~, requestFloor: int, requestedDirection: Direction) Elevator
}

class IElevatorEnergyModel {
  <<interface>>
  +GetMoveEnergyCost(elevatorCapacity: int) decimal
}

class Elevator {
  +DefaultCapacity: int
  +MaxCapacity: int
  +Id: int
  +CurrentFloor: int
  +MinFloor: int
  +MaxFloor: int
  +Direction: Direction
  +State: ElevatorState
  +Capacity: int
  +EnergyConsumed: decimal
  +OccupancyCount: int
  +HasAvailableCapacity: bool
  +Occupants: IReadOnlyCollection~Person~
  +Stops: IReadOnlyCollection~int~
  +Step() void
  +AddStop(floor: int) bool
  +TryBoard(person: Person) bool
  +UnloadAtCurrentFloor() IReadOnlyList~Person~
  +IsValidCapacity(capacity: int) bool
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
  +TotalSteps: int
  +DesiredDirection: Direction
  +AssignToElevator(elevatorId: int) void
  +ClearAssignment() void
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

class ScanRoutingStrategy {
  +Step(elevator: Elevator) void
}

class SstfRoutingStrategy {
  +Step(elevator: Elevator) void
}

class RoutingStrategyFactory {
  +Create(strategyType: RoutingStrategyType) IElevatorRoutingStrategy
}

class NearestElevatorScheduler {
  +SelectElevator(elevators: IEnumerable~Elevator~, requestFloor: int, requestedDirection: Direction) Elevator
}

class LinearEnergyModel {
  +DefaultBaseMoveEnergy: decimal
  +DefaultEnergyPerAdditionalCapacityUnit: decimal
  +GetMoveEnergyCost(elevatorCapacity: int) decimal
}

class ElevatorController {
  +DefaultElevatorCount: int
  +DefaultMinFloor: int
  +DefaultMaxFloor: int
  +HandlePersonRequest(startFloor: int, destinationFloor: int) bool
  +Step() void
  +GetSystemState() SystemStateSnapshot
  +TotalControllerSteps: int
  +TotalWaitStepIncrements: int
  +TotalRideStepIncrements: int
  +WaitingPeopleCount: int
  +RidingPeopleCount: int
  +ArrivedPeopleCount: int
}

class SystemStateSnapshot {
  <<record>>
  +MinFloor: int
  +MaxFloor: int
  +ControllerSteps: int
  +TotalEnergyConsumed: decimal
  +TotalWaitStepIncrements: int
  +TotalRideStepIncrements: int
  +WaitingPeopleCount: int
  +RidingPeopleCount: int
  +ArrivedPeopleCount: int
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
  +EnergyConsumed: decimal
  +OccupancyCount: int
  +Capacity: int
  +Stops: IReadOnlyList~int~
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
  +WaitSteps: int
  +RideSteps: int
  +TotalSteps: int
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

class RoutingStrategyType {
  <<enum>>
  Look
  Scan
  Sstf
}

IElevatorRoutingStrategy <|.. LookRoutingStrategy
IElevatorRoutingStrategy <|.. NearestStopRoutingStrategy
IElevatorRoutingStrategy <|.. ScanRoutingStrategy
IElevatorRoutingStrategy <|.. SstfRoutingStrategy
IElevatorScheduler <|.. NearestElevatorScheduler
IElevatorEnergyModel <|.. LinearEnergyModel

ElevatorController *-- "1..*" Elevator : manages
ElevatorController o-- "0..*" Person : tracks
ElevatorController --> IElevatorScheduler : uses
ElevatorController ..> IElevatorRoutingStrategy : ctor input
ElevatorController ..> IElevatorEnergyModel : optional ctor input

Elevator --> IElevatorRoutingStrategy : delegates routing
Elevator --> IElevatorEnergyModel : move energy cost
Elevator ..> LinearEnergyModel : default model
Elevator *-- "0..*" Person : occupants
Elevator --> Direction
Elevator --> ElevatorState

Person --> PersonState
Person --> Direction : DesiredDirection

RoutingStrategyFactory ..> RoutingStrategyType : maps
RoutingStrategyFactory ..> LookRoutingStrategy : creates
RoutingStrategyFactory ..> ScanRoutingStrategy : creates
RoutingStrategyFactory ..> SstfRoutingStrategy : creates
SstfRoutingStrategy --> NearestStopRoutingStrategy : delegates

SystemStateSnapshot *-- "1..*" ElevatorStateSnapshot : elevators
SystemStateSnapshot *-- "1..*" FloorStateSnapshot : floors
SystemStateSnapshot *-- "0..*" PersonSnapshot : people

ElevatorStateSnapshot --> Direction
ElevatorStateSnapshot --> ElevatorState
ElevatorStateSnapshot *-- "0..*" PersonSnapshot : occupants
FloorStateSnapshot *-- "0..*" PersonSnapshot : waitingPeople
PersonSnapshot --> PersonState
```
