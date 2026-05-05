using ElevatorSimulation.Domain.Enums;
namespace ElevatorSimulation.Domain.Requests;

public sealed class HallRequest : ElevatorRequest
{
    public Direction Direction { get; }

    public HallRequest(int floor, Direction direction) : base(floor)
    {
        Direction = direction;
    }
}