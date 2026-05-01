using ElevatorSimulation.Core.Contracts;
using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Dispatch;

public sealed class NearestEligibleDispatchStrategy : IHallCallDispatchStrategy
{
    public int SelectElevator(IReadOnlyList<Elevator> elevators, Request hallRequest)
    {
        if (!hallRequest.IsPickup())
        {
            return -1;
        }

        var direction = hallRequest.Type == RequestType.PickupUp ? Direction.Up : Direction.Down;

        var movingToward = FindClosestElevator(
            elevators,
            hallRequest.Floor,
            elevator => elevator.Direction == direction && IsMovingToward(elevator, direction, hallRequest.Floor));

        if (movingToward >= 0)
        {
            return movingToward;
        }

        var nearestIdle = FindClosestElevator(
            elevators,
            hallRequest.Floor,
            elevator => elevator.Direction == Direction.Idle);

        if (nearestIdle >= 0)
        {
            return nearestIdle;
        }

        return FindClosestElevator(elevators, hallRequest.Floor, _ => true);
    }

    private static bool IsMovingToward(Elevator elevator, Direction direction, int requestedFloor)
    {
        return direction switch
        {
            Direction.Up => elevator.CurrentFloor <= requestedFloor,
            Direction.Down => elevator.CurrentFloor >= requestedFloor,
            _ => false
        };
    }

    private static int FindClosestElevator(
        IReadOnlyList<Elevator> elevators,
        int requestedFloor,
        Func<Elevator, bool> predicate)
    {
        var selectedIndex = -1;
        var minDistance = int.MaxValue;

        for (var index = 0; index < elevators.Count; index++)
        {
            var elevator = elevators[index];
            if (!predicate(elevator))
            {
                continue;
            }

            var distance = Math.Abs(elevator.CurrentFloor - requestedFloor);
            if (distance < minDistance)
            {
                minDistance = distance;
                selectedIndex = index;
            }
        }

        return selectedIndex;
    }
}
