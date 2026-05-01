namespace ElevatorSimulation.Core.Domain;

public sealed record ElevatorSnapshot(
    int ElevatorId,
    int CurrentFloor,
    Direction Direction,
    IReadOnlyList<Request> PendingRequests,
    string RoutingAlgorithm);
