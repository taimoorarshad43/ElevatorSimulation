using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Routing;

// Each step moves one floor toward the geometrically nearest pending stop (SSTF-like).
public sealed class NearestStopRoutingStrategy : IElevatorRoutingStrategy
{
    public void Step(Elevator elevator)
    {
        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Idle);
            return;
        }

        var next = elevator.Stops.MinBy(stop => Math.Abs(stop - elevator.CurrentFloor));
        if (next == elevator.CurrentFloor)
        {
            elevator.RemoveStopAtCurrentFloorIfPresent();
            elevator.SetDirectionForRouting(Direction.Idle);
            return;
        }

        if (next > elevator.CurrentFloor)
        {
            elevator.MoveOneFloorUp();
        }
        else
        {
            elevator.MoveOneFloorDown();
        }

        elevator.RemoveStopAtCurrentFloorIfPresent();

        if (elevator.Stops.Count == 0)
        {
            elevator.SetDirectionForRouting(Direction.Idle);
        }
    }
}
