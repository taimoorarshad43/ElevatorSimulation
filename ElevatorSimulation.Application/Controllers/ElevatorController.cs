using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Requests;
using ElevatorSimulation.Application.Interfaces;

namespace ElevatorSimulation.Application.Controllers;

public sealed class ElevatorController
{
    // Makes elevators list and a scheduler
    private readonly List<Elevator> _elevators = [];
    private readonly IElevatorScheduler _scheduler;

    // Floors are hardcoded for now but will be variable soon
    private const int MinFloor = 0;
    private const int MaxFloor = 9;

    // Constructor initializes the scheduler and should take a variable number of elevators (right now we hardcode 3)
    // Takes a scheduler and a routing strategy
    public ElevatorController(IElevatorScheduler scheduler, IElevatorRoutingStrategy routing)
    {
        _scheduler = scheduler;

        for (var i = 0; i < 3; i++)
        {
            _elevators.Add(new Elevator(i, MinFloor, routing));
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

    // All this does is call the step method on each elevator
    public void Step()
    {
        foreach (var elevator in _elevators)
        {
            elevator.Step(MinFloor, MaxFloor);
        }
    }

    // For a CLI interface, we need to get the status of the elevators
    // Returns a status string for each elevator
    public IReadOnlyList<string> GetStatusLines()
    {
        return _elevators.Select(elevator =>
        {
            var pending = elevator.Stops.Count == 0
                ? "-"
                : string.Join(", ", elevator.Stops);
            return $"Elevator {elevator.Id}: floor={elevator.CurrentFloor}, direction={elevator.Direction}, stops=[{pending}]";
        }).ToList();
    }

    // Helper function to check if the floor is valid
    private static bool IsValidFloor(int floor)
        => floor >= MinFloor && floor <= MaxFloor;
}