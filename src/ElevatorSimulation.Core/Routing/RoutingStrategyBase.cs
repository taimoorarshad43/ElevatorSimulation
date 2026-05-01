using ElevatorSimulation.Core.Contracts;
using ElevatorSimulation.Core.Domain;

namespace ElevatorSimulation.Core.Routing;

public abstract class RoutingStrategyBase : IElevatorRoutingStrategy
{
    public abstract string Name { get; }

    public abstract string Description { get; }

    public virtual bool IsScaffolded => false;

    public abstract void Step(Elevator elevator, int minFloor, int maxFloor);

    protected static bool PrepareDirectionAndStopIfNeeded(Elevator elevator)
    {
        if (!elevator.HasPendingRequests)
        {
            elevator.SetDirection(Direction.Idle);
            return true;
        }

        if (elevator.Direction == Direction.Idle)
        {
            elevator.SetDirectionTowardNearestRequest();
        }

        if (elevator.ClearServicedRequestsAtCurrentFloor(elevator.Direction))
        {
            if (!elevator.HasPendingRequests)
            {
                elevator.SetDirection(Direction.Idle);
            }

            return true;
        }

        return false;
    }
}
