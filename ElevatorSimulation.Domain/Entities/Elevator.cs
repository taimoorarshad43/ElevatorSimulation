using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Energy;

namespace ElevatorSimulation.Domain.Entities;

public sealed class Elevator
{
    // Implementing information expert pattern
    // The elevator is the expert on its own state and behavior
    private readonly SortedSet<int> _stops = [];
    private readonly IElevatorRoutingStrategy _routing;
    private readonly IElevatorEnergyModel _energyModel;
    private readonly List<Person> _occupants = [];
    private bool _doorOpenPending;
    private bool _doorClosePending;

    public const int DefaultCapacity = 8;
    public const int MaxCapacity = 15;      // For now keeping this as hardcoded max

    // Constructor
    // Give the elevator an id, start floor, and routing strategy

    // Two constructors, one default and one for dependency injection
    public Elevator(int id, int startFloor, int minFloor, int maxFloor, IElevatorRoutingStrategy routing, int capacity = DefaultCapacity)
        : this(id, startFloor, minFloor, maxFloor, routing, new LinearEnergyModel(), capacity)
    {
    }

    public Elevator(
        int id,
        int startFloor,
        int minFloor,
        int maxFloor,
        IElevatorRoutingStrategy routing,
        IElevatorEnergyModel energyModel,
        int capacity = DefaultCapacity)
    {
        if (!IsValidCapacity(capacity))
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), $"Capacity must be between 1 and {MaxCapacity}.");
        }
        if (energyModel is null)
        {
            throw new ArgumentNullException(nameof(energyModel));
        }
        if (minFloor >= maxFloor)
        {
            throw new ArgumentOutOfRangeException(nameof(minFloor), "Minimum floor must be less than maximum floor.");
        }
        if (startFloor < minFloor || startFloor > maxFloor)
        {
            throw new ArgumentOutOfRangeException(nameof(startFloor), "Start floor must be within the configured floor range.");
        }

        Id = id;
        CurrentFloor = startFloor;
        MinFloor = minFloor;
        MaxFloor = maxFloor;
        Direction = Direction.Idle;
        State = ElevatorState.Idle;
        _routing = routing;
        _energyModel = energyModel;
        Capacity = capacity;
    }

    public int Id { get; }

    public int CurrentFloor { get; private set; }

    public int MinFloor { get; }

    public int MaxFloor { get; }

    public Direction Direction { get; private set; }

    public ElevatorState State { get; private set; }

    public int Capacity { get; }

    public decimal EnergyConsumed { get; private set; }

    public int OccupancyCount => _occupants.Count;

    public bool HasAvailableCapacity => OccupancyCount < Capacity;

    public IReadOnlyCollection<Person> Occupants => _occupants;

    public IReadOnlyCollection<int> Stops => _stops;

    // Step advances one state action at a time so door operations are explicit.
    public void Step()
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

        _routing.Step(this);        // Elevators can have different routing strategies

        State = floorBeforeStep == CurrentFloor
            ? ElevatorState.Idle
            : ElevatorState.Moving;

        if (stopsBeforeStep.Contains(CurrentFloor))
        {
            QueueDoorCycle();
        }
    }

    public bool AddStop(int floor)
    {
        // Safety check
        if (floor < MinFloor || floor > MaxFloor)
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

    // Internal helper methods to set the direction for routing and move the elevator one floor up or down
    // Used by the routing strategy files
    internal void SetDirectionForRouting(Direction direction)
        => Direction = direction;

    internal void MoveOneFloorUp()
    {
        var floorBeforeMove = CurrentFloor;
        if (CurrentFloor < MaxFloor)
        {
            CurrentFloor++;
        }

        Direction = Direction.Up;
        if (CurrentFloor != floorBeforeMove)
        {
            ConsumeMoveEnergy();
        }
    }

    internal void MoveOneFloorDown()
    {
        var floorBeforeMove = CurrentFloor;
        if (CurrentFloor > MinFloor)
        {
            CurrentFloor--;
        }

        Direction = Direction.Down;
        if (CurrentFloor != floorBeforeMove)
        {
            ConsumeMoveEnergy();
        }
    }

    internal void RemoveStopAtCurrentFloorIfPresent()
        => _stops.Remove(CurrentFloor);

    public static bool IsValidCapacity(int capacity)
        => capacity > 0 && capacity <= MaxCapacity;

    // Used by the AddStop method to queue the door cycle
    private void QueueDoorCycle()
    {
        if (_doorOpenPending || _doorClosePending || State == ElevatorState.OpeningDoors || State == ElevatorState.ClosingDoors)
        {
            return;
        }

        _doorOpenPending = true;
    }

    private void ConsumeMoveEnergy()
        => EnergyConsumed += _energyModel.GetMoveEnergyCost(Capacity);
}
