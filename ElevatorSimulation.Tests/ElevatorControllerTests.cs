using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Requests;
using ElevatorSimulation.Domain.Routing;

namespace ElevatorSimulation.Tests;

public class ElevatorControllerTests
{
    [Fact]
    public void HandleHallRequest_ReturnsFalse_ForInvalidFloor()
    {
        var controller = CreateController();

        var accepted = controller.HandleHallRequest(new HallRequest(99, Direction.Up));

        Assert.False(accepted);
    }

    [Fact]
    public void HandleCarRequest_ReturnsFalse_ForUnknownElevator()
    {
        var controller = CreateController();

        var accepted = controller.HandleCarRequest(new CarRequest(99, 2));

        Assert.False(accepted);
    }

    [Fact]
    public void HandleCarRequest_AddsStop_ForTargetElevator()
    {
        var controller = CreateController();

        var accepted = controller.HandleCarRequest(new CarRequest(1, 2));
        var statusLines = controller.GetStatusLines();

        Assert.True(accepted);
        Assert.Contains(statusLines, line => line.Contains("Elevator 1:") && line.Contains("stops=[2]"));
    }

    [Fact]
    public void Step_MovesElevatorTowardStop_AndClearsStopAtDestination()
    {
        var controller = CreateController();
        controller.HandleCarRequest(new CarRequest(1, 2));

        controller.Step();
        controller.Step();

        var statusLines = controller.GetStatusLines();

        Assert.Contains(statusLines, line => line.Contains("Elevator 1: floor=2"));
        Assert.Contains(statusLines, line => line.Contains("Elevator 1:") && line.Contains("stops=[-]"));
    }

    private static ElevatorController CreateController()
        => new(new NearestElevatorScheduler(), new NearestStopRoutingStrategy());
}
