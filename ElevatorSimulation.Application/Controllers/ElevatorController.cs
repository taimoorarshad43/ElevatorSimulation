using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Energy;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Application.Interfaces;
using ElevatorSimulation.Application.Models;

namespace ElevatorSimulation.Application.Controllers;

// This class orchestrates the elevator system
// It handles the scheduling of elevators and the routing of people
// It also keeps track of the system state and the energy consumed
// It is the entry point for the CLI interface and the API

public sealed class ElevatorController
{
    public const int DefaultElevatorCount = 3;
    public const int DefaultMinFloor = 0;
    public const int DefaultMaxFloor = 9;

    // Makes elevators list and a scheduler
    private readonly List<Elevator> _elevators = [];
    private readonly Dictionary<int, Queue<Person>> _waitingPeopleByFloor = [];
    private readonly Dictionary<int, Person> _people = [];
    private readonly IElevatorScheduler _scheduler;
    private int _nextPersonId = 1;                      // In the future we can use a GUID for the person ID but for now we'll use a simple integer
    private readonly int _minFloor;
    private readonly int _maxFloor;

    // Constructor initializes scheduler and applies one routing strategy to every elevator.
    public ElevatorController(
        IElevatorScheduler scheduler,
        IElevatorRoutingStrategy routing,
        IElevatorEnergyModel? energyModel = null,
        int elevatorCount = DefaultElevatorCount,
        int elevatorCapacity = Elevator.DefaultCapacity,
        int minFloor = DefaultMinFloor,
        int maxFloor = DefaultMaxFloor)
        : this(
            scheduler,
            _ => routing ?? throw new ArgumentNullException(nameof(routing)),
            energyModel,
            elevatorCount,
            elevatorCapacity,
            minFloor,
            maxFloor)
    {
    }

    // Constructor initializes scheduler with per-elevator routing strategy selection.
    // Used for when we want to have different elevators have different routing strategies.
    public ElevatorController(
        IElevatorScheduler scheduler,
        Func<int, IElevatorRoutingStrategy> routingSelector,
        IElevatorEnergyModel? energyModel = null,
        int elevatorCount = DefaultElevatorCount,
        int elevatorCapacity = Elevator.DefaultCapacity,
        int minFloor = DefaultMinFloor,
        int maxFloor = DefaultMaxFloor)
    {
        ArgumentNullException.ThrowIfNull(scheduler);
        ArgumentNullException.ThrowIfNull(routingSelector);

        if (elevatorCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elevatorCount), "Elevator count must be greater than zero.");
        }
        if (minFloor >= maxFloor)
        {
            throw new ArgumentOutOfRangeException(nameof(minFloor), "Minimum floor must be less than maximum floor.");
        }
        var floorCount = maxFloor - minFloor + 1;
        if (elevatorCount > floorCount)
        {
            throw new ArgumentOutOfRangeException(nameof(elevatorCount), "Elevator count cannot exceed total number of floors.");
        }

        _scheduler = scheduler;
        var energyModelToUse = energyModel ?? new LinearEnergyModel();
        _minFloor = minFloor;
        _maxFloor = maxFloor;

        for (var i = 0; i < elevatorCount; i++)
        {
            var routing = routingSelector(i)
                ?? throw new ArgumentException("Routing selector returned null strategy.", nameof(routingSelector));

            _elevators.Add(new Elevator(i, _minFloor, _minFloor, _maxFloor, routing, energyModelToUse, elevatorCapacity));
        }
    }

    // Handles a person request
    // Adds the person to the waiting queue for the start floor
    // Assigns the person to an elevator if there is one available
    public bool HandlePersonRequest(int startFloor, int destinationFloor)
    {
        if (!IsValidFloor(startFloor) || !IsValidFloor(destinationFloor) || startFloor == destinationFloor)
        {
            return false;
        }

        var person = new Person(_nextPersonId++, startFloor, destinationFloor);
        _people[person.Id] = person;

        if (!_waitingPeopleByFloor.TryGetValue(startFloor, out var waitingQueue))
        {
            waitingQueue = new Queue<Person>();
            _waitingPeopleByFloor[startFloor] = waitingQueue;
        }

        waitingQueue.Enqueue(person);
        AssignWaitingPeopleToElevators();
        return true;
    }

    // All this does is call the step method on each elevator
    // Also keeps track of how many steps the controller has taken
    public void Step()
    {
        TotalControllerSteps++;
        CountActivePersonStepTimings();

        foreach (var elevator in _elevators)
        {
            elevator.Step();
            if (elevator.State == ElevatorState.OpeningDoors)
            {
                elevator.UnloadAtCurrentFloor();
                BoardWaitingPeopleAtCurrentFloor(elevator);
            }
        }

        AssignWaitingPeopleToElevators();
    }

    public int TotalControllerSteps { get; private set; }

    public int TotalWaitStepIncrements { get; private set; }

    public int TotalRideStepIncrements { get; private set; }

    public int WaitingPeopleCount => _people.Values.Count(person => person.State == PersonState.InHall);

    public int RidingPeopleCount => _people.Values.Count(person => person.State == PersonState.InCar);

    public int ArrivedPeopleCount => _people.Values.Count(person => person.State == PersonState.Arrived);

    // Returns a snapshot of the system state
    // Need this for our CLI interface as well as the API
    public SystemStateSnapshot GetSystemState()
    {
        var elevatorSnapshots = _elevators
            .Select(elevator => new ElevatorStateSnapshot(
                ElevatorId: elevator.Id,
                CurrentFloor: elevator.CurrentFloor,
                Direction: elevator.Direction,
                State: elevator.State,
                EnergyConsumed: elevator.EnergyConsumed,
                OccupancyCount: elevator.OccupancyCount,
                Capacity: elevator.Capacity,
                Stops: elevator.Stops.Order().ToList(),
                Occupants: elevator.Occupants
                    .Select(ToPersonSnapshot)
                    .OrderBy(person => person.PersonId)
                    .ToList()))
            .OrderBy(elevator => elevator.ElevatorId)
            .ToList();

        var floorSnapshots = Enumerable
            .Range(_minFloor, _maxFloor - _minFloor + 1)
            .Select(floor =>
            {
                var waitingPeople = _waitingPeopleByFloor.TryGetValue(floor, out var queue)
                    ? queue.Select(ToPersonSnapshot)
                        .OrderBy(person => person.PersonId)
                        .ToList()
                    : [];
                return new FloorStateSnapshot(floor, waitingPeople);
            })
            .OrderByDescending(floor => floor.Floor)
            .ToList();

        var peopleSnapshots = _people.Values
            .Select(ToPersonSnapshot)
            .OrderBy(person => person.PersonId)
            .ToList();

        return new SystemStateSnapshot(
            MinFloor: _minFloor,
            MaxFloor: _maxFloor,
            ControllerSteps: TotalControllerSteps,
            TotalEnergyConsumed: _elevators.Sum(elevator => elevator.EnergyConsumed),
            TotalWaitStepIncrements: TotalWaitStepIncrements,
            TotalRideStepIncrements: TotalRideStepIncrements,
            WaitingPeopleCount: WaitingPeopleCount,
            RidingPeopleCount: RidingPeopleCount,
            ArrivedPeopleCount: ArrivedPeopleCount,
            Elevators: elevatorSnapshots,
            Floors: floorSnapshots,
            People: peopleSnapshots);
    }

    // Helper function to check if the floor is valid
    private bool IsValidFloor(int floor)
        => floor >= _minFloor && floor <= _maxFloor;

    private void AssignWaitingPeopleToElevators()
    {
        foreach (var floor in _waitingPeopleByFloor.Keys.ToList())
        {
            var queue = _waitingPeopleByFloor[floor];
            foreach (var person in queue)
            {
                if (person.State != PersonState.InHall)
                {
                    continue;
                }

                if (person.AssignedElevatorId is int assignedElevatorId)
                {
                    var assignedElevator = _elevators.FirstOrDefault(elevator => elevator.Id == assignedElevatorId);
                    if (assignedElevator is not null && assignedElevator.HasAvailableCapacity)
                    {
                        continue;
                    }

                    person.ClearAssignment();
                }

                var availableElevators = _elevators
                    .Where(elevator => elevator.HasAvailableCapacity)
                    .ToList();

                if (availableElevators.Count == 0)
                {
                    break;
                }

                var selectedElevator = _scheduler.SelectElevator(availableElevators, person.StartFloor, person.DesiredDirection);
                person.AssignToElevator(selectedElevator.Id);
                selectedElevator.AddStop(person.StartFloor);
            }
        }
    }

    // Helper method to board waiting people at the current floor
    // If the elevator is at the current floor and has waiting people, it will board them
    // If the elevator is not at the current floor, it will not board any people
    private void BoardWaitingPeopleAtCurrentFloor(Elevator elevator)
    {
        if (!_waitingPeopleByFloor.TryGetValue(elevator.CurrentFloor, out var queue) || queue.Count == 0)
        {
            return;
        }

        var waitingCount = queue.Count;
        for (var i = 0; i < waitingCount; i++)
        {
            var person = queue.Dequeue();

            if (person.State != PersonState.InHall)
            {
                continue;
            }

            if (person.AssignedElevatorId != elevator.Id || !elevator.TryBoard(person))
            {
                queue.Enqueue(person);
                continue;
            }

            elevator.AddStop(person.DestinationFloor);
        }

        if (queue.Count == 0)
        {
            _waitingPeopleByFloor.Remove(elevator.CurrentFloor);
        }
    }

    // Helper method to count the steps for each person
    private void CountActivePersonStepTimings()
    {
        foreach (var person in _people.Values)
        {
            if (person.State == PersonState.InHall)
            {
                person.CountStep();
                TotalWaitStepIncrements++;
            }
            else if (person.State == PersonState.InCar)
            {
                person.CountStep();
                TotalRideStepIncrements++;
            }
        }
    }

    // Helper method to convert a person to a snapshot
    // Used for the CLI interface and the API
    private static PersonSnapshot ToPersonSnapshot(Person person)
        => new(
            PersonId: person.Id,
            StartFloor: person.StartFloor,
            DestinationFloor: person.DestinationFloor,
            State: person.State,
            WaitSteps: person.WaitSteps,
            RideSteps: person.RideSteps,
            TotalSteps: person.TotalSteps,
            AssignedElevatorId: person.AssignedElevatorId);
}