using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Routing;

// SSTF: shortest-seek-time-first (nearest requested floor first).
public sealed class SstfRoutingStrategy : IElevatorRoutingStrategy
{
    private readonly NearestStopRoutingStrategy _nearestStopRouting = new();

    public void Step(Elevator elevator)
        => _nearestStopRouting.Step(elevator);
}
