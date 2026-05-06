using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Requests;
using ElevatorSimulation.Application.Interfaces;

namespace ElevatorSimulation.Application.Controllers;

public sealed class ElevatorController
{
    // Makes elevators list and a scheduler
    private readonly List<Elevator> _elevators = [];
    private readonly Dictionary<int, Queue<Person>> _waitingPeopleByFloor = [];
    private readonly Dictionary<int, Person> _people = [];
    private readonly IElevatorScheduler _scheduler;
    private int _nextPersonId = 1;

    // Floors are hardcoded for now but will be variable soon
    private const int MinFloor = 0;
    private const int MaxFloor = 9;

    // Constructor initializes the scheduler and should take a variable number of elevators (right now we hardcode 3)
    // Takes a scheduler and a routing strategy
    public ElevatorController(
        IElevatorScheduler scheduler,
        IElevatorRoutingStrategy routing,
        int elevatorCount = 3,
        int elevatorCapacity = 8)
    {
        if (elevatorCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elevatorCount), "Elevator count must be greater than zero.");
        }

        _scheduler = scheduler;

        for (var i = 0; i < elevatorCount; i++)
        {
            _elevators.Add(new Elevator(i, MinFloor, routing, elevatorCapacity));
        }
    }

    // Where we can handle request and add new requests to the elevator later (priority, VIP, etc.)
    public bool HandleHallRequest(HallRequest request)
    {
        if (!IsValidFloor(request.Floor)) return false;

        var elevator = _scheduler.SelectElevator(_elevators, request);
        return elevator.AddStop(request.Floor, MinFloor, MaxFloor);
    }

    public bool HandleCarRequest(CarRequest request)
    {
        if (!IsValidFloor(request.Floor)) return false;

        var elevator = _elevators.FirstOrDefault(e => e.Id == request.ElevatorId);
        if (elevator is null) return false;

        return elevator.AddStop(request.Floor, MinFloor, MaxFloor);
    }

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
    public void Step()
    {
        foreach (var elevator in _elevators)
        {
            elevator.Step(MinFloor, MaxFloor);
            elevator.UnloadAtCurrentFloor();
            BoardWaitingPeopleAtCurrentFloor(elevator);
        }

        AssignWaitingPeopleToElevators();
    }

    public int WaitingPeopleCount => _people.Values.Count(person => person.State == PersonState.Waiting);

    public int RidingPeopleCount => _people.Values.Count(person => person.State == PersonState.Riding);

    public int ArrivedPeopleCount => _people.Values.Count(person => person.State == PersonState.Arrived);

    // For a CLI interface, we need to get the status of the elevators
    // Returns a status string for each elevator
    public IReadOnlyList<string> GetStatusLines()
    {
        var lines = _elevators.Select(elevator =>
        {
            var pending = elevator.Stops.Count == 0
                ? "-"
                : string.Join(", ", elevator.Stops);
            return $"Elevator {elevator.Id}: floor={elevator.CurrentFloor}, direction={elevator.Direction}, occupancy={elevator.OccupancyCount}/{elevator.Capacity}, stops=[{pending}]";
        }).ToList();

        lines.Add($"People: waiting={WaitingPeopleCount}, riding={RidingPeopleCount}, arrived={ArrivedPeopleCount}");
        return lines;
    }

    // Helper function to check if the floor is valid
    private static bool IsValidFloor(int floor)
        => floor >= MinFloor && floor <= MaxFloor;

    private void AssignWaitingPeopleToElevators()
    {
        foreach (var floor in _waitingPeopleByFloor.Keys.ToList())
        {
            var queue = _waitingPeopleByFloor[floor];
            foreach (var person in queue)
            {
                if (person.State != PersonState.Waiting)
                {
                    continue;
                }

                if (person.AssignedElevatorId is int assignedElevatorId)
                {
                    var assignedElevator = _elevators.FirstOrDefault(elevator => elevator.Id == assignedElevatorId);
                    if (assignedElevator is not null && assignedElevator.OccupancyCount < assignedElevator.Capacity)
                    {
                        continue;
                    }

                    person.ClearAssignment();
                }

                var availableElevators = _elevators
                    .Where(elevator => elevator.OccupancyCount < elevator.Capacity)
                    .ToList();

                if (availableElevators.Count == 0)
                {
                    break;
                }

                var request = new HallRequest(person.StartFloor, person.DesiredDirection);
                var selectedElevator = _scheduler.SelectElevator(availableElevators, request);
                person.AssignToElevator(selectedElevator.Id);
                selectedElevator.AddStop(person.StartFloor, MinFloor, MaxFloor);
            }
        }
    }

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

            if (person.State != PersonState.Waiting)
            {
                continue;
            }

            if (person.AssignedElevatorId != elevator.Id || !elevator.TryBoard(person))
            {
                queue.Enqueue(person);
                continue;
            }

            elevator.AddStop(person.DestinationFloor, MinFloor, MaxFloor);
        }

        if (queue.Count == 0)
        {
            _waitingPeopleByFloor.Remove(elevator.CurrentFloor);
        }
    }
}