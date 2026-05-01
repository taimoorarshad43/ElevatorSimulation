using ElevatorSimulation.Core.Contracts;

namespace ElevatorSimulation.Core.Domain;

public sealed class Elevator
{
    private readonly HashSet<Request> _requests = [];
    private IElevatorRoutingStrategy _routingStrategy;

    public Elevator(int id, int startFloor, IElevatorRoutingStrategy routingStrategy, Direction initialDirection = Direction.Idle)
    {
        if (routingStrategy is null)
        {
            throw new ArgumentNullException(nameof(routingStrategy));
        }

        Id = id;
        CurrentFloor = startFloor;
        Direction = initialDirection;
        _routingStrategy = routingStrategy;
    }

    public int Id { get; }

    public int CurrentFloor { get; private set; }

    public Direction Direction { get; private set; }

    public string RoutingAlgorithm => _routingStrategy.Name;

    public IReadOnlyCollection<Request> PendingRequests => _requests;

    public bool HasPendingRequests => _requests.Count > 0;

    public void SetRoutingStrategy(IElevatorRoutingStrategy routingStrategy)
    {
        if (routingStrategy is null)
        {
            throw new ArgumentNullException(nameof(routingStrategy));
        }

        _routingStrategy = routingStrategy;
    }

    public bool TryAddRequest(Request request)
    {
        // Assignment rule: requests for current floor are no-op and successful.
        if (request.Floor == CurrentFloor)
        {
            return true;
        }

        return _requests.Add(request);
    }

    public void Step(int minFloor, int maxFloor)
    {
        _routingStrategy.Step(this, minFloor, maxFloor);
    }

    public Request? FindNearestRequest()
    {
        Request? nearest = null;
        var minDistance = int.MaxValue;

        foreach (var request in _requests)
        {
            var distance = Math.Abs(request.Floor - CurrentFloor);
            if (distance < minDistance)
            {
                nearest = request;
                minDistance = distance;
                continue;
            }

            if (distance == minDistance && nearest.HasValue && request.Floor < nearest.Value.Floor)
            {
                nearest = request;
            }
        }

        return nearest;
    }

    public bool ClearServicedRequestsAtCurrentFloor(Direction travelDirection)
    {
        var removed = false;

        removed |= _requests.Remove(new Request(CurrentFloor, RequestType.Destination));

        if (travelDirection is Direction.Up or Direction.Idle)
        {
            removed |= _requests.Remove(new Request(CurrentFloor, RequestType.PickupUp));
        }

        if (travelDirection is Direction.Down or Direction.Idle)
        {
            removed |= _requests.Remove(new Request(CurrentFloor, RequestType.PickupDown));
        }

        return removed;
    }

    public bool HasRequestsAhead(Direction direction)
    {
        foreach (var request in _requests)
        {
            if (direction == Direction.Up && request.Floor > CurrentFloor)
            {
                return true;
            }

            if (direction == Direction.Down && request.Floor < CurrentFloor)
            {
                return true;
            }
        }

        return false;
    }

    public void SetDirectionTowardNearestRequest()
    {
        var nearest = FindNearestRequest();
        if (!nearest.HasValue)
        {
            SetDirection(Direction.Idle);
            return;
        }

        if (nearest.Value.Floor > CurrentFloor)
        {
            SetDirection(Direction.Up);
            return;
        }

        if (nearest.Value.Floor < CurrentFloor)
        {
            SetDirection(Direction.Down);
            return;
        }

        Direction = nearest.Value.Type switch
        {
            RequestType.PickupUp => Direction.Up,
            RequestType.PickupDown => Direction.Down,
            _ => Direction.Idle
        };
    }

    public void SetDirection(Direction direction)
    {
        Direction = direction;
    }

    public void MoveOneFloor(int minFloor, int maxFloor)
    {
        if (Direction == Direction.Up && CurrentFloor < maxFloor)
        {
            CurrentFloor++;
            return;
        }

        if (Direction == Direction.Down && CurrentFloor > minFloor)
        {
            CurrentFloor--;
        }
    }

    public ElevatorSnapshot ToSnapshot()
    {
        var pending = _requests
            .OrderBy(request => request.Floor)
            .ThenBy(request => request.Type)
            .ToArray();

        return new ElevatorSnapshot(Id, CurrentFloor, Direction, pending, RoutingAlgorithm);
    }
}
