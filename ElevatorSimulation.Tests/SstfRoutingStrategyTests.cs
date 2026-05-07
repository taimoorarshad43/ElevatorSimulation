using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class SstfRoutingStrategyTests
{
    [Fact]
    public void Step_WithNoStops_KeepsElevatorIdle()
    {
        var strategy = new SstfRoutingStrategy();
        var elevator = new Elevator(0, 3, 0, 9, strategy);

        strategy.Step(elevator);

        Assert.Equal(3, elevator.CurrentFloor);
        Assert.Equal(Direction.Idle, elevator.Direction);
    }

    [Fact]
    public void Step_MovesTowardNearestStop_AndRemovesStopWhenReached()
    {
        var strategy = new SstfRoutingStrategy();
        var elevator = new Elevator(0, 5, 0, 9, strategy);
        elevator.AddStop(6);
        elevator.AddStop(2);

        strategy.Step(elevator);

        Assert.Equal(6, elevator.CurrentFloor);
        Assert.Equal(Direction.Up, elevator.Direction);
        Assert.DoesNotContain(6, elevator.Stops);
        Assert.Contains(2, elevator.Stops);
    }
}
