using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Entities;

public sealed class Elevator
{
    private readonly SortedSet<int> _stops = [];
    private readonly IElevatorRoutingStrategy _routing;

    public Elevator(int id, int startFloor, IElevatorRoutingStrategy routing)
    {
        Id = id;
        CurrentFloor = startFloor;
        Direction = Direction.Idle;
        _routing = routing;
    }

    public int Id { get; }

    public int CurrentFloor { get; private set; }

    public Direction Direction { get; private set; }

    public IReadOnlyCollection<int> Stops => _stops;

    public void Step(int minFloor, int maxFloor)
        => _routing.Step(this, minFloor, maxFloor);

    public bool AddStop(int floor, int minFloor, int maxFloor)
    {
        if (floor < minFloor || floor > maxFloor)
        {
            return false;
        }

        if (floor == CurrentFloor)
        {
            return true;
        }

        return _stops.Add(floor);
    }

    internal void SetDirectionForRouting(Direction direction)
        => Direction = direction;

    internal void MoveOneFloorUp(int maxFloor)
    {
        if (CurrentFloor < maxFloor)
        {
            CurrentFloor++;
        }

        Direction = Direction.Up;
    }

    internal void MoveOneFloorDown(int minFloor)
    {
        if (CurrentFloor > minFloor)
        {
            CurrentFloor--;
        }

        Direction = Direction.Down;
    }

    internal void RemoveStopAtCurrentFloorIfPresent()
        => _stops.Remove(CurrentFloor);
}
