using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Requests;
using ElevatorSimulation.Application.Interfaces;

namespace ElevatorSimulation.Application.Controllers;

public sealed class ElevatorController
{
    private readonly List<Elevator> _elevators = [];
    private readonly IElevatorScheduler _scheduler;

    private const int MinFloor = 0;
    private const int MaxFloor = 9;

    public ElevatorController(IElevatorScheduler scheduler, IElevatorRoutingStrategy routing)
    {
        _scheduler = scheduler;

        for (var i = 0; i < 3; i++)
        {
            _elevators.Add(new Elevator(i, MinFloor, routing));
        }
    }

    public bool HandleHallRequest(HallRequest request)
    {
        if (!IsValidFloor(request.Floor)) return false;
        var normalizedDirection = request.Direction.Trim().ToLowerInvariant();
        if (normalizedDirection is not ("up" or "down")) return false;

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

    public void Step()
    {
        foreach (var elevator in _elevators)
        {
            elevator.Step(MinFloor, MaxFloor);
        }
    }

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

    private static bool IsValidFloor(int floor)
        => floor >= MinFloor && floor <= MaxFloor;
}