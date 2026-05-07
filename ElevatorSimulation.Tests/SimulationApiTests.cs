using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ElevatorSimulation.Application.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ElevatorSimulation.Tests;

public class SimulationApiTests
{
    private static readonly JsonSerializerOptions SnapshotJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task ConfigureAndReset_RebuildsSimulationWithCurrentConfig()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var configureResponse = await client.PostAsJsonAsync("/api/simulation/config", new
        {
            ElevatorCount = 2,
            ElevatorCapacity = 4,
            MinFloor = -1,
            MaxFloor = 3,
            BaseMoveEnergy = 1.25m,
            EnergyPerAdditionalCapacityUnit = 2.0m
        });
        configureResponse.EnsureSuccessStatusCode();

        var configuredState = await configureResponse.Content.ReadFromJsonAsync<SystemStateSnapshot>(SnapshotJsonOptions);
        Assert.NotNull(configuredState);
        Assert.Equal(-1, configuredState.MinFloor);
        Assert.Equal(3, configuredState.MaxFloor);
        Assert.Equal(2, configuredState.Elevators.Count);

        var stepResponse = await client.PostAsJsonAsync("/api/simulation/steps", new { Count = 1 });
        stepResponse.EnsureSuccessStatusCode();
        var steppedState = await stepResponse.Content.ReadFromJsonAsync<SystemStateSnapshot>(SnapshotJsonOptions);
        Assert.NotNull(steppedState);
        Assert.Equal(1, steppedState.ControllerSteps);

        var resetResponse = await client.PostAsync("/api/simulation/reset", content: null);
        resetResponse.EnsureSuccessStatusCode();
        var resetState = await resetResponse.Content.ReadFromJsonAsync<SystemStateSnapshot>(SnapshotJsonOptions);
        Assert.NotNull(resetState);
        Assert.Equal(0, resetState.ControllerSteps);
        Assert.Equal(-1, resetState.MinFloor);
        Assert.Equal(3, resetState.MaxFloor);
        Assert.Equal(2, resetState.Elevators.Count);
    }

    [Fact]
    public async Task StepsEndpoint_AdvancesSimulationState()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var personResponse = await client.PostAsJsonAsync("/api/simulation/people", new
        {
            StartFloor = 0,
            DestinationFloor = 2
        });
        personResponse.EnsureSuccessStatusCode();

        var stepResponse = await client.PostAsJsonAsync("/api/simulation/steps", new { Count = 2 });
        stepResponse.EnsureSuccessStatusCode();
        var state = await stepResponse.Content.ReadFromJsonAsync<SystemStateSnapshot>(SnapshotJsonOptions);

        Assert.NotNull(state);
        Assert.Equal(2, state.ControllerSteps);
        Assert.Single(state.People);
        Assert.True(state.People[0].TotalSteps > 0);
    }

    [Fact]
    public async Task InvalidPersonRequest_ReturnsBadRequest()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/simulation/people", new
        {
            StartFloor = 3,
            DestinationFloor = 3
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

}
