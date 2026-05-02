namespace ElevatorSimulation.Cli;

public sealed class ElevatorController
{
    private const int ElevatorCount = 3;
    private const int MinFloor = 0;
    private const int MaxFloor = 9;

    private readonly List<Elevator> _elevators = [];

    public ElevatorController()
    {
        for (var id = 0; id < ElevatorCount; id++)
        {
            _elevators.Add(new Elevator(id, MinFloor));
        }
    }

    public bool RequestElevator(int floor, string direction)
    {
        if (!IsValidFloor(floor))
        {
            return false;
        }

        var normalizedDirection = direction.Trim().ToLowerInvariant();
        if (normalizedDirection is not ("up" or "down"))
        {
            return false;
        }

        var elevator = SelectNearestElevator(floor);
        return elevator.AddStop(floor, MinFloor, MaxFloor);
    }

    public bool AddDestination(int elevatorId, int floor)
    {
        if (!IsValidFloor(floor))
        {
            return false;
        }

        var elevator = _elevators.FirstOrDefault(e => e.Id == elevatorId);
        if (elevator is null)
        {
            return false;
        }

        return elevator.AddStop(floor, MinFloor, MaxFloor);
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
    {
        return floor >= MinFloor && floor <= MaxFloor;
    }

    private Elevator SelectNearestElevator(int floor)
    {
        return _elevators
            .OrderBy(elevator => Math.Abs(elevator.CurrentFloor - floor))
            .ThenBy(elevator => elevator.Id)
            .First();
    }
}
