using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Routing;

/// <summary>
/// LOOK: sweep in the current direction only as far as the outermost pending stop,
/// then reverse (does not ride to blank roof/ground like classic SCAN).
/// </summary>
public sealed class LookRoutingStrategy : IElevatorRoutingStrategy
{
    public void Step(Elevator elevator, int minFloor, int maxFloor)
    {
        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting("IDLE");
            return;
        }

        EstablishDirectionIfIdle(elevator);

        if (elevator.Direction == "IDLE")
        {
            return;
        }

        if (elevator.Direction == "UP")
        {
            var above = elevator.Stops.Where(s => s > elevator.CurrentFloor).ToList();
            if (above.Count > 0)
            {
                var target = above.Min();
                if (elevator.CurrentFloor < target)
                {
                    elevator.MoveOneFloorUp(maxFloor);
                }
            }
            else
            {
                var below = elevator.Stops.Where(s => s < elevator.CurrentFloor).ToList();
                if (below.Count > 0)
                {
                    elevator.SetDirectionForRouting("DOWN");
                    var target = below.Max();
                    if (elevator.CurrentFloor > target)
                    {
                        elevator.MoveOneFloorDown(minFloor);
                    }
                }
                else
                {
                    elevator.SetDirectionForRouting("IDLE");
                }
            }
        }
        else if (elevator.Direction == "DOWN")
        {
            var below = elevator.Stops.Where(s => s < elevator.CurrentFloor).ToList();
            if (below.Count > 0)
            {
                var target = below.Max();
                if (elevator.CurrentFloor > target)
                {
                    elevator.MoveOneFloorDown(minFloor);
                }
            }
            else
            {
                var above = elevator.Stops.Where(s => s > elevator.CurrentFloor).ToList();
                if (above.Count > 0)
                {
                    elevator.SetDirectionForRouting("UP");
                    var target = above.Min();
                    if (elevator.CurrentFloor < target)
                    {
                        elevator.MoveOneFloorUp(maxFloor);
                    }
                }
                else
                {
                    elevator.SetDirectionForRouting("IDLE");
                }
            }
        }

        elevator.RemoveStopAtCurrentFloorIfPresent();

        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting("IDLE");
        }
    }

    private static void EstablishDirectionIfIdle(Elevator elevator)
    {
        if (elevator.Direction != "IDLE")
        {
            return;
        }

        var stops = elevator.Stops.ToList();
        if (stops.Count == 0)
        {
            return;
        }

        var above = stops.Where(s => s > elevator.CurrentFloor).ToList();
        var below = stops.Where(s => s < elevator.CurrentFloor).ToList();

        if (above.Count > 0 && below.Count == 0)
        {
            elevator.SetDirectionForRouting("UP");
        }
        else if (below.Count > 0 && above.Count == 0)
        {
            elevator.SetDirectionForRouting("DOWN");
        }
        else if (above.Count > 0 && below.Count > 0)
        {
            var nearestUp = above.Min();
            var nearestDown = below.Max();
            var upDist = nearestUp - elevator.CurrentFloor;
            var downDist = elevator.CurrentFloor - nearestDown;
            if (upDist < downDist)
            {
                elevator.SetDirectionForRouting("UP");
            }
            else if (downDist < upDist)
            {
                elevator.SetDirectionForRouting("DOWN");
            }
            else
            {
                elevator.SetDirectionForRouting("UP");
            }
        }
    }
}
