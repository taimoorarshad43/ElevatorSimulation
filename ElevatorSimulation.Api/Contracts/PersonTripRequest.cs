namespace ElevatorSimulation.Api.Contracts;

public sealed record PersonTripRequest(
    int StartFloor,
    int DestinationFloor);
