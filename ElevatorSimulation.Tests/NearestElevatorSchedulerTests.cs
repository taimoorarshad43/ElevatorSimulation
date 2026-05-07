using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class NearestElevatorSchedulerTests
{
    [Fact]
    public void SelectElevator_ReturnsNearestElevator()
    {
        var routing = new SstfRoutingStrategy();
        var scheduler = new NearestElevatorScheduler();
        var elevators = new List<Elevator>
        {
            new(0, 0, 0, 9, routing),
            new(1, 5, 0, 9, routing),
            new(2, 9, 0, 9, routing)
        };

        var selected = scheduler.SelectElevator(elevators, requestFloor: 6, requestedDirection: Direction.Up);

        Assert.Equal(1, selected.Id);
    }

}
