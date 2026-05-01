using ElevatorSimulation.Core.Domain;
using ElevatorSimulation.Core.Services;

namespace ElevatorSimulation.Tests;

public sealed class ElevatorControllerTests
{
    [Fact]
    public void RequestPickup_ReturnsFalse_ForInvalidFloor()
    {
        var controller = new ElevatorController();

        var accepted = controller.RequestPickup(-1, RequestType.PickupUp);

        Assert.False(accepted);
    }

    [Fact]
    public void AddDestination_CurrentFloor_IsNoOpAndReturnsTrue()
    {
        var controller = new ElevatorController();

        var accepted = controller.AddDestination(0, 0);
        var snapshot = controller.GetSnapshots()[0];

        Assert.True(accepted);
        Assert.Empty(snapshot.PendingRequests);
    }

    [Fact]
    public void SetRoutingAlgorithm_UpdatesActiveAlgorithmAndRejectsUnknown()
    {
        var controller = new ElevatorController();

        var switchedToLook = controller.SetRoutingAlgorithm("look");
        Assert.True(switchedToLook);
        Assert.Equal("look", controller.CurrentRoutingAlgorithm);
        Assert.False(controller.CurrentRoutingAlgorithmIsScaffolded);

        var switchedToFcfs = controller.SetRoutingAlgorithm("fcfs");
        Assert.True(switchedToFcfs);
        Assert.Equal("fcfs", controller.CurrentRoutingAlgorithm);
        Assert.True(controller.CurrentRoutingAlgorithmIsScaffolded);

        var switchedToUnknown = controller.SetRoutingAlgorithm("not-real");
        Assert.False(switchedToUnknown);
        Assert.Equal("fcfs", controller.CurrentRoutingAlgorithm);
    }
}
