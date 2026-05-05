using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Entities;

public sealed class Elevator
{
    private readonly SortedSet<int> _stops = [];
    private readonly IElevatorRoutingStrategy _routing;

    // Constructor
    // Give the elevator an id, start floor, and routing strategy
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

    // Step is where we put the routing strategy to work
    public void Step(int minFloor, int maxFloor)
        => _routing.Step(this, minFloor, maxFloor);

    public bool AddStop(int floor, int minFloor, int maxFloor)
    {
        // Safety check
        if (floor < minFloor || floor > maxFloor)
        {
            return false;
        }

        // If the floor is the current floor, we don't need to add it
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
