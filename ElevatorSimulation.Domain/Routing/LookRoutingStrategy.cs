using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Routing;

// LOOK: sweep in the current direction only as far as the outermost pending stop,
// then reverse (does not ride to blank roof/ground like classic SCAN).
// Considered to the most optimal routing strategy for this assignment
public sealed class LookRoutingStrategy : IElevatorRoutingStrategy
{
    public void Step(Elevator elevator)
    {
        // If there are no stops, set the direction to idle, nothing else to do
        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Idle);
            return;
        }

        EstablishDirectionIfIdle(elevator);

        if (elevator.Direction == Direction.Idle)
        {
            return;
        }

        if (elevator.Direction == Direction.Up)
        {
            var above = elevator.Stops.Where(s => s > elevator.CurrentFloor).ToList();
            if (above.Count > 0)
            {
                var target = above.Min();
                if (elevator.CurrentFloor < target)
                {
                    elevator.MoveOneFloorUp();
                }
            }
            else
            {
                var below = elevator.Stops.Where(s => s < elevator.CurrentFloor).ToList();
                if (below.Count > 0)
                {
                    elevator.SetDirectionForRouting(Direction.Down);
                    var target = below.Max();
                    if (elevator.CurrentFloor > target)
                    {
                        elevator.MoveOneFloorDown();
                    }
                }
                else
                {
                    elevator.SetDirectionForRouting(Direction.Idle);
                }
            }
        }
        else if (elevator.Direction == Direction.Down)
        {
            var below = elevator.Stops.Where(s => s < elevator.CurrentFloor).ToList();
            if (below.Count > 0)
            {
                var target = below.Max();
                if (elevator.CurrentFloor > target)
                {
                    elevator.MoveOneFloorDown();
                }
            }
            else
            {
                var above = elevator.Stops.Where(s => s > elevator.CurrentFloor).ToList();
                if (above.Count > 0)
                {
                    elevator.SetDirectionForRouting(Direction.Up);
                    var target = above.Min();
                    if (elevator.CurrentFloor < target)
                    {
                        elevator.MoveOneFloorUp();
                    }
                }
                else
                {
                    elevator.SetDirectionForRouting(Direction.Idle);
                }
            }
        }

        elevator.RemoveStopAtCurrentFloorIfPresent();

        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Idle);
        }
    }

    // Picks the direction when we get stops
    // If not idle, or no stops, do nothing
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

        // Make list of stops above and below the current floor
        var above = stops.Where(s => s > elevator.CurrentFloor).ToList();
        var below = stops.Where(s => s < elevator.CurrentFloor).ToList();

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
            if (upDist < downDist)
            {
                elevator.SetDirectionForRouting(Direction.Up);
            }
            else if (downDist < upDist)
            {
                elevator.SetDirectionForRouting(Direction.Down);
            }
            else
            {
                elevator.SetDirectionForRouting(Direction.Up);
            }
        }
    }
}
