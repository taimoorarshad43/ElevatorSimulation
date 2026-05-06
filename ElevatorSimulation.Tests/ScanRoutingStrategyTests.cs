using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class ScanRoutingStrategyTests
{
    [Fact]
    public void Step_AtTopOfSweep_WithOppositeStop_ContinuesToBoundaryBeforeReversing()
    {
        var lookStrategy = new LookRoutingStrategy();
        var scanStrategy = new ScanRoutingStrategy();

        var lookElevator = new Elevator(0, 5, 0, 9, lookStrategy);
        lookElevator.AddStop(8);
        lookElevator.AddStop(2);

        var scanElevator = new Elevator(1, 5, 0, 9, scanStrategy);
        scanElevator.AddStop(8);
        scanElevator.AddStop(2);

        for (var i = 0; i < 3; i++)
        {
            lookStrategy.Step(lookElevator);
            scanStrategy.Step(scanElevator);
        }

        Assert.Equal(8, lookElevator.CurrentFloor);
        Assert.Equal(8, scanElevator.CurrentFloor);

        lookStrategy.Step(lookElevator);
        scanStrategy.Step(scanElevator);

        Assert.Equal(7, lookElevator.CurrentFloor);
        Assert.Equal(9, scanElevator.CurrentFloor);
    }
}
