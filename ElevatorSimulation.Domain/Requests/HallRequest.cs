namespace ElevatorSimulation.Domain.Requests;

public sealed class HallRequest : ElevatorRequest
{
    public string Direction { get; }

    public HallRequest(int floor, string direction) : base(floor)
    {
        Direction = direction;
    }
}