using ElevatorSimulation.Api.Contracts;
using ElevatorSimulation.Api.Simulation;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<SimulationHost>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173",
                "http://localhost:4173",
                "http://127.0.0.1:4173",
                "https://elevatorsimulation-frontend.onrender.com")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();
app.UseCors();

app.MapGet("/api/simulation/state", (SimulationHost host) =>
    Results.Ok(host.GetState()));

app.MapGet("/api/simulation/config", (SimulationHost host) =>
    Results.Ok(host.GetConfiguration()));

app.MapPost("/api/simulation/config", (ConfigureSimulationRequest request, SimulationHost host) =>
{
    try
    {
        return Results.Ok(host.Configure(request.ToConfiguration()));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/api/simulation/reset", (SimulationHost host) =>
    Results.Ok(host.Reset()));

app.MapPost("/api/simulation/people", (PersonTripRequest request, SimulationHost host) =>
{
    var result = host.AddPerson(request.StartFloor, request.DestinationFloor);
    if (!result.Accepted)
    {
        return Results.BadRequest(new { error = "Invalid person trip request." });
    }

    return Results.Ok(result.State);
});

app.MapPost("/api/simulation/steps", (StepSimulationRequest request, SimulationHost host) =>
{
    if (request.Count <= 0)
    {
        return Results.BadRequest(new { error = "Step count must be greater than zero." });
    }

    return Results.Ok(host.Step(request.Count));
});

app.Run();

public partial class Program;
