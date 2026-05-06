using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Entities;

public sealed class Elevator
{
    private readonly SortedSet<int> _stops = [];
    private readonly IElevatorRoutingStrategy _routing;
    private readonly List<Person> _occupants = [];
    private bool _doorOpenPending;
    private bool _doorClosePending;

    public const int DefaultCapacity = 8;
    public const int MaxCapacity = 15;

    // Constructor
    // Give the elevator an id, start floor, and routing strategy
    public Elevator(int id, int startFloor, IElevatorRoutingStrategy routing, int capacity = DefaultCapacity)
    {
        if (!IsValidCapacity(capacity))
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), $"Capacity must be between 1 and {MaxCapacity}.");
        }

        Id = id;
        CurrentFloor = startFloor;
        Direction = Direction.Idle;
        State = ElevatorState.Idle;
        _routing = routing;
        Capacity = capacity;
    }

    public int Id { get; }

    public int CurrentFloor { get; private set; }

    public Direction Direction { get; private set; }

    public ElevatorState State { get; private set; }

    public int Capacity { get; }

    public int OccupancyCount => _occupants.Count;

    public bool HasAvailableCapacity => OccupancyCount < Capacity;

    public IReadOnlyCollection<Person> Occupants => _occupants;

    public IReadOnlyCollection<int> Stops => _stops;

    // Step advances one state action at a time so door operations are explicit.
    public void Step(int minFloor, int maxFloor)
    {
        if (_doorOpenPending)
        {
            _doorOpenPending = false;
            _doorClosePending = true;
            Direction = Direction.Idle;
            State = ElevatorState.OpeningDoors;
            return;
        }

        if (_doorClosePending)
        {
            _doorClosePending = false;
            Direction = Direction.Idle;
            State = ElevatorState.ClosingDoors;
            return;
        }

        var floorBeforeStep = CurrentFloor;
        var stopsBeforeStep = _stops.ToHashSet();

        _routing.Step(this, minFloor, maxFloor);

        State = floorBeforeStep == CurrentFloor
            ? ElevatorState.Idle
            : ElevatorState.Moving;

        if (stopsBeforeStep.Contains(CurrentFloor))
        {
            QueueDoorCycle();
        }
    }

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
            QueueDoorCycle();
            return true;
        }

        return _stops.Add(floor);
    }

    public bool TryBoard(Person person)
    {
        if (person.State != PersonState.InHall || !HasAvailableCapacity)
        {
            return false;
        }

        person.Board(Id, CurrentFloor);
        _occupants.Add(person);
        return true;
    }

    public IReadOnlyList<Person> UnloadAtCurrentFloor()
    {
        var departingPeople = _occupants
            .Where(person => person.DestinationFloor == CurrentFloor)
            .ToList();

        if (departingPeople.Count == 0)
        {
            return departingPeople;
        }

        foreach (var person in departingPeople)
        {
            person.Arrive(CurrentFloor);
        }

        _occupants.RemoveAll(person => person.DestinationFloor == CurrentFloor);
        return departingPeople;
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

    public static bool IsValidCapacity(int capacity)
        => capacity > 0 && capacity <= MaxCapacity;

    private void QueueDoorCycle()
    {
        if (_doorOpenPending || _doorClosePending || State == ElevatorState.OpeningDoors || State == ElevatorState.ClosingDoors)
        {
            return;
        }

        _doorOpenPending = true;
    }
}
