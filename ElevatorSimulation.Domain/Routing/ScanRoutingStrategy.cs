using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Routing;

// SCAN: continue sweeping to building boundary in current direction before reversing.
// Good but not as optimal as LOOK
public sealed class ScanRoutingStrategy : IElevatorRoutingStrategy
{
    public void Step(Elevator elevator)
    {
        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Idle);
            return;
        }

        EstablishDirectionIfIdle(elevator);

        if (elevator.Direction == Direction.Up)
        {
            if (elevator.CurrentFloor < elevator.MaxFloor)
            {
                elevator.MoveOneFloorUp();
            }
            else
            {
                elevator.SetDirectionForRouting(Direction.Down);
                if (elevator.CurrentFloor > elevator.MinFloor)
                {
                    elevator.MoveOneFloorDown();
                }
            }
        }
        else if (elevator.Direction == Direction.Down)
        {
            if (elevator.CurrentFloor > elevator.MinFloor)
            {
                elevator.MoveOneFloorDown();
            }
            else
            {
                elevator.SetDirectionForRouting(Direction.Up);
                if (elevator.CurrentFloor < elevator.MaxFloor)
                {
                    elevator.MoveOneFloorUp();
                }
            }
        }

        elevator.RemoveStopAtCurrentFloorIfPresent();

        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Idle);
        }
    }

    private static void EstablishDirectionIfIdle(Elevator elevator)
    {
        if (elevator.Direction != Direction.Idle)
        {
            return;
        }

        var stops = elevator.Stops.ToList();
        if (stops.Count == 0)
        {
            return;
        }

        var above = stops.Where(stop => stop > elevator.CurrentFloor).ToList();
        var below = stops.Where(stop => stop < elevator.CurrentFloor).ToList();

        if (above.Count > 0 && below.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Up);
        }
        else if (below.Count > 0 && above.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Down);
        }
        else if (above.Count > 0 && below.Count > 0)
        {
            var nearestUp = above.Min();
            var nearestDown = below.Max();
            var upDist = nearestUp - elevator.CurrentFloor;
            var downDist = elevator.CurrentFloor - nearestDown;

            elevator.SetDirectionForRouting(upDist <= downDist ? Direction.Up : Direction.Down);
        }
    }
}
