using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Requests;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class NearestElevatorSchedulerTests
{
    [Fact]
    public void SelectElevator_ReturnsNearestElevator()
    {
        var routing = new NearestStopRoutingStrategy();
        var scheduler = new NearestElevatorScheduler();
        var elevators = new List<Elevator>
        {
            new(0, 0, routing),
            new(1, 5, routing),
            new(2, 9, routing)
        };

        var selected = scheduler.SelectElevator(elevators, new HallRequest(6, Direction.Up));

        Assert.Equal(1, selected.Id);
    }

    [Fact]
    public void SelectElevator_WhenDistanceTies_ReturnsLowerElevatorId()
    {
        var routing = new NearestStopRoutingStrategy();
        var scheduler = new NearestElevatorScheduler();
        var elevators = new List<Elevator>
        {
            new(0, 4, routing),
            new(1, 6, routing)
        };

        var selected = scheduler.SelectElevator(elevators, new HallRequest(5, Direction.Down));

        Assert.Equal(0, selected.Id);
    }
}
