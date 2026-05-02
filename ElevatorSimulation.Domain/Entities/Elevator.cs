namespace ElevatorSimulation.Domain.Entities;

public sealed class Elevator
{
    private readonly SortedSet<int> _stops = [];

    public Elevator(int id, int startFloor)
    {
        Id = id;
        CurrentFloor = startFloor;
        Direction = "IDLE";
    }

    public int Id { get; }

    public int CurrentFloor { get; private set; }

    public string Direction { get; private set; }

    public IReadOnlyCollection<int> Stops => _stops;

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

    public void Step(int minFloor, int maxFloor)
    {
        if (_stops.Count == 0)
        {
            Direction = "IDLE";
            return;
        }

        // Keep this simple for learning: always move toward the nearest pending stop.
        var next = _stops.MinBy(stop => Math.Abs(stop - CurrentFloor));
        if (next == CurrentFloor)
        {
            _stops.Remove(next);
            Direction = "IDLE";
            return;
        }

        if (next > CurrentFloor)
        {
            Direction = "UP";
            if (CurrentFloor < maxFloor)
            {
                CurrentFloor++;
            }
        }
        else
        {
            Direction = "DOWN";
            if (CurrentFloor > minFloor)
            {
                CurrentFloor--;
            }
        }

        if (_stops.Contains(CurrentFloor))
        {
            _stops.Remove(CurrentFloor);
        }

        if (_stops.Count == 0)
        {
            Direction = "IDLE";
        }
    }
}
