using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Application.Models;

public sealed record SystemStateSnapshot(
    int MinFloor,
    int MaxFloor,
    int ControllerSteps,
    int TotalWaitStepIncrements,
    int TotalRideStepIncrements,
    int WaitingPeopleCount,
    int RidingPeopleCount,
    int ArrivedPeopleCount,
    IReadOnlyList<ElevatorStateSnapshot> Elevators,
    IReadOnlyList<FloorStateSnapshot> Floors,
    IReadOnlyList<PersonSnapshot> People);

public sealed record ElevatorStateSnapshot(
    int ElevatorId,
    int CurrentFloor,
    Direction Direction,
    ElevatorState State,
    int OccupancyCount,
    int Capacity,
    IReadOnlyList<int> Stops,
    IReadOnlyList<PersonSnapshot> Occupants);

public sealed record FloorStateSnapshot(
    int Floor,
    IReadOnlyList<PersonSnapshot> WaitingPeople);

public sealed record PersonSnapshot(
    int PersonId,
    int StartFloor,
    int DestinationFloor,
    PersonState State,
    int WaitSteps,
    int RideSteps,
    int TotalSteps,
    int? AssignedElevatorId);
