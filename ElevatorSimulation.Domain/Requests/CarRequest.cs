namespace ElevatorSimulation.Domain.Requests;

public sealed class CarRequest : ElevatorRequest
{
    public int ElevatorId { get; }

    public CarRequest(int elevatorId, int floor) : base(floor)
    {
        ElevatorId = elevatorId;
    }
}