using ElevatorSimulation.Core.Dispatch;
using ElevatorSimulation.Core.Domain;
using ElevatorSimulation.Core.Routing;

namespace ElevatorSimulation.Tests;

public sealed class DispatchStrategyTests
{
    [Fact]
    public void SelectElevator_PrefersMovingTowardBeforeIdle()
    {
        var strategy = new NearestEligibleDispatchStrategy();
        var elevators = new List<Elevator>
        {
            new(0, 4, new ScanRoutingStrategy(), Direction.Up),
            new(1, 5, new ScanRoutingStrategy(), Direction.Idle),
            new(2, 0, new ScanRoutingStrategy(), Direction.Idle)
        };

        var selected = strategy.SelectElevator(elevators, new Request(6, RequestType.PickupUp));

        Assert.Equal(0, selected);
    }

    [Fact]
    public void SelectElevator_FallsBackToNearestIdleWhenNoEligibleMovingElevator()
    {
        var strategy = new NearestEligibleDispatchStrategy();
        var elevators = new List<Elevator>
        {
            new(0, 8, new ScanRoutingStrategy(), Direction.Up),
            new(1, 2, new ScanRoutingStrategy(), Direction.Idle),
            new(2, 5, new ScanRoutingStrategy(), Direction.Down)
        };

        var selected = strategy.SelectElevator(elevators, new Request(6, RequestType.PickupUp));

        Assert.Equal(1, selected);
    }

    [Fact]
    public void SelectElevator_FallsBackToNearestAnyWhenNoIdleOrEligibleMovingElevator()
    {
        var strategy = new NearestEligibleDispatchStrategy();
        var elevators = new List<Elevator>
        {
            new(0, 8, new ScanRoutingStrategy(), Direction.Up),
            new(1, 2, new ScanRoutingStrategy(), Direction.Down),
            new(2, 1, new ScanRoutingStrategy(), Direction.Down)
        };

        var selected = strategy.SelectElevator(elevators, new Request(6, RequestType.PickupUp));

        Assert.Equal(0, selected);
    }
}
