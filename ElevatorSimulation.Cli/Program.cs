using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Models;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Energy;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Routing;
using ElevatorSimulation.Domain.Enums;
using System.Globalization;

const string usage = "Usage: dotnet run -- [elevatorCount] [elevatorCapacity] [minFloor maxFloor] [baseMoveEnergy energyPerAdditionalCapacityUnit]";
if (!TryParseStartupOptions(args, out var options))
{
    Console.WriteLine(usage);
    return;
}

// Default routing strategy is LOOK - will add SCAN, FCFS, etc. later
ElevatorController controller;
try
{
    controller = new ElevatorController(
        new NearestElevatorScheduler(),
        new LookRoutingStrategy(),
        energyModel: new LinearEnergyModel(options.BaseMoveEnergy, options.EnergyPerAdditionalCapacityUnit),
        elevatorCount: options.ElevatorCount,
        elevatorCapacity: options.ElevatorCapacity,
        minFloor: options.MinFloor,
        maxFloor: options.MaxFloor);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
    return;
}

Console.WriteLine("Simple Elevator CLI");
Console.WriteLine("Commands: status | json | person <startFloor> <destinationFloor> | step [count] | help | quit");
RenderSystem(controller.GetSystemState());

// Main loop, will continue running
while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    var command = parts[0].ToLowerInvariant();

    switch (command)
    {
        case "status":
            RenderSystem(controller.GetSystemState());
            break;

        case "json":
            Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(
                controller.GetSystemState(),
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
            break;

        case "person":
            if (parts.Length != 3
                || !int.TryParse(parts[1], out var startFloor)
                || !int.TryParse(parts[2], out var destinationFloor))
            {
                Console.WriteLine("Usage: person <startFloor> <destinationFloor>");
                break;
            }

            var personOk = controller.HandlePersonRequest(startFloor, destinationFloor);
            Console.WriteLine(personOk ? "Person trip accepted." : "Person trip rejected.");
            break;

        case "step":
            var steps = 1;
            if (parts.Length == 2 && (!int.TryParse(parts[1], out steps) || steps <= 0))
            {
                Console.WriteLine("Usage: step [count]");
                break;
            }

            if (parts.Length > 2)
            {
                Console.WriteLine("Usage: step [count]");
                break;
            }

            for (var i = 0; i < steps; i++)
            {
                controller.Step();
                RenderSystem(controller.GetSystemState());
            }
            break;

        case "help":
            Console.WriteLine("Commands: status | json | person <startFloor> <destinationFloor> | step [count] | help | quit");
            break;

        case "quit":
        case "exit":
            return;

        default:
            Console.WriteLine("Unknown command. Type 'help' to see available commands.");
            break;
    }
}

static void RenderSystem(SystemStateSnapshot state)
{
    Console.WriteLine();
    Console.WriteLine(
        $"Steps={state.ControllerSteps} | waiting={state.WaitingPeopleCount} riding={state.RidingPeopleCount} arrived={state.ArrivedPeopleCount} | waitSteps={state.TotalWaitStepIncrements} rideSteps={state.TotalRideStepIncrements} energy={state.TotalEnergyConsumed:F2}");

    var elevatorsByFloor = state.Elevators
        .GroupBy(elevator => elevator.CurrentFloor)
        .ToDictionary(group => group.Key, group => group.OrderBy(elevator => elevator.ElevatorId).ToList());

    foreach (var floor in state.Floors.OrderByDescending(floor => floor.Floor))
    {
        var elevatorCells = elevatorsByFloor.TryGetValue(floor.Floor, out var floorElevators)
            ? string.Join(" ", floorElevators.Select(FormatElevatorCell))
            : "-";

        var waiting = floor.WaitingPeople.Count == 0
            ? "-"
            : string.Join(", ", floor.WaitingPeople.Select(person => $"P{person.PersonId}->{person.DestinationFloor}"));

        Console.WriteLine($"F{floor.Floor,3} | elevators: {elevatorCells,-35} | waiting: {waiting}");
    }

    Console.WriteLine(new string('-', 92));
    foreach (var elevator in state.Elevators.OrderBy(elevator => elevator.ElevatorId))
    {
        var occupants = elevator.Occupants.Count == 0
            ? "-"
            : string.Join(", ", elevator.Occupants.Select(person =>
                $"P{person.PersonId}({person.StartFloor}->{person.DestinationFloor},w{person.WaitSteps},r{person.RideSteps})"));
        var stops = elevator.Stops.Count == 0 ? "-" : string.Join(", ", elevator.Stops);
        Console.WriteLine(
            $"E{elevator.ElevatorId} @F{elevator.CurrentFloor} dir={elevator.Direction} state={elevator.State} load={elevator.OccupancyCount}/{elevator.Capacity} energy={elevator.EnergyConsumed:F2} stops=[{stops}] riders: {occupants}");
    }
    Console.WriteLine();
}

static string FormatElevatorCell(ElevatorStateSnapshot elevator)
{
    var direction = elevator.Direction switch
    {
        Direction.Up => "^",
        Direction.Down => "v",
        _ => "="
    };
    var state = elevator.State switch
    {
        ElevatorState.OpeningDoors => "O",
        ElevatorState.ClosingDoors => "C",
        _ => "-"
    };
    return $"[E{elevator.ElevatorId}{direction}{state} {elevator.OccupancyCount}/{elevator.Capacity}]";
}

static bool TryParseStartupOptions(string[] args, out StartupOptions options)
{
    var elevatorCount = ElevatorController.DefaultElevatorCount;
    var elevatorCapacity = Elevator.DefaultCapacity;
    var minFloor = ElevatorController.DefaultMinFloor;
    var maxFloor = ElevatorController.DefaultMaxFloor;
    var baseMoveEnergy = LinearEnergyModel.DefaultBaseMoveEnergy;
    var energyPerAdditionalCapacityUnit = LinearEnergyModel.DefaultEnergyPerAdditionalCapacityUnit;
    options = new StartupOptions(
        ElevatorCount: elevatorCount,
        ElevatorCapacity: elevatorCapacity,
        MinFloor: minFloor,
        MaxFloor: maxFloor,
        BaseMoveEnergy: baseMoveEnergy,
        EnergyPerAdditionalCapacityUnit: energyPerAdditionalCapacityUnit);

    if (args.Length is 3 or 5 or > 6)
    {
        return false;
    }

    if (args.Length >= 1 && !int.TryParse(args[0], out elevatorCount))
    {
        return false;
    }

    if (args.Length >= 2 && !int.TryParse(args[1], out elevatorCapacity))
    {
        return false;
    }

    if (args.Length >= 4
        && (!int.TryParse(args[2], out minFloor)
            || !int.TryParse(args[3], out maxFloor)))
    {
        return false;
    }

    if (args.Length == 6
        && (!decimal.TryParse(args[4], NumberStyles.Float, CultureInfo.InvariantCulture, out baseMoveEnergy)
            || !decimal.TryParse(args[5], NumberStyles.Float, CultureInfo.InvariantCulture, out energyPerAdditionalCapacityUnit)))
    {
        return false;
    }

    options = new StartupOptions(
        ElevatorCount: elevatorCount,
        ElevatorCapacity: elevatorCapacity,
        MinFloor: minFloor,
        MaxFloor: maxFloor,
        BaseMoveEnergy: baseMoveEnergy,
        EnergyPerAdditionalCapacityUnit: energyPerAdditionalCapacityUnit);

    return true;
}

internal readonly record struct StartupOptions(
    int ElevatorCount,
    int ElevatorCapacity,
    int MinFloor,
    int MaxFloor,
    decimal BaseMoveEnergy,
    decimal EnergyPerAdditionalCapacityUnit);
