using ElevatorSimulation.Cli;
using ElevatorSimulation.Core.Domain;
using ElevatorSimulation.Core.Services;

var controller = new ElevatorController();

Console.WriteLine("Elevator Simulation CLI");
Console.WriteLine($"Building: {controller.Configuration.ElevatorCount} elevators, floors {controller.Configuration.MinFloor}-{controller.Configuration.MaxFloor}");
Console.WriteLine();

PromptForInitialAlgorithm(controller);
PrintHelp(controller.SupportedRoutingAlgorithms);

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    var commandParts = CommandParser.SplitArgs(input);
    if (commandParts.Length == 0)
    {
        continue;
    }

    var command = commandParts[0].ToLowerInvariant();
    switch (command)
    {
        case "status":
            PrintStatus(controller);
            break;
        case "hall":
            HandleHallCommand(controller, commandParts);
            break;
        case "dest":
            HandleDestinationCommand(controller, commandParts);
            break;
        case "step":
            HandleStepCommand(controller, commandParts);
            break;
        case "algorithm":
            HandleAlgorithmCommand(controller, commandParts);
            break;
        case "help":
            PrintHelp(controller.SupportedRoutingAlgorithms);
            break;
        case "quit":
        case "exit":
            return;
        default:
            Console.WriteLine("Unknown command. Type 'help' to see available commands.");
            break;
    }
}

static void PromptForInitialAlgorithm(ElevatorController controller)
{
    Console.Write($"Select routing algorithm [{string.Join(", ", controller.SupportedRoutingAlgorithms)}] (default: scan): ");
    var selected = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(selected))
    {
        Console.WriteLine("Using default algorithm: scan");
        return;
    }

    if (!controller.SetRoutingAlgorithm(selected))
    {
        Console.WriteLine($"Unknown algorithm '{selected}'. Using default algorithm: scan.");
        return;
    }

    PrintAlgorithmStatus(controller);
}

static void HandleHallCommand(ElevatorController controller, IReadOnlyList<string> args)
{
    if (args.Count != 3 || !int.TryParse(args[1], out var floor))
    {
        Console.WriteLine("Usage: hall <floor> up|down");
        return;
    }

    var requestType = args[2].ToLowerInvariant() switch
    {
        "up" => RequestType.PickupUp,
        "down" => RequestType.PickupDown,
        _ => (RequestType?)null
    };

    if (!requestType.HasValue)
    {
        Console.WriteLine("Usage: hall <floor> up|down");
        return;
    }

    var accepted = controller.RequestPickup(floor, requestType.Value);
    Console.WriteLine(accepted ? "Hall request accepted." : "Hall request rejected.");
}

static void HandleDestinationCommand(ElevatorController controller, IReadOnlyList<string> args)
{
    if (args.Count != 3 || !int.TryParse(args[1], out var elevatorIndex) || !int.TryParse(args[2], out var floor))
    {
        Console.WriteLine("Usage: dest <elevatorIndex> <floor>");
        return;
    }

    var accepted = controller.AddDestination(elevatorIndex, floor);
    Console.WriteLine(accepted ? "Destination request accepted." : "Destination request rejected.");
}

static void HandleStepCommand(ElevatorController controller, IReadOnlyList<string> args)
{
    var count = 1;
    if (args.Count > 2 || (args.Count == 2 && (!int.TryParse(args[1], out count) || count <= 0)))
    {
        Console.WriteLine("Usage: step [count]");
        return;
    }

    for (var index = 0; index < count; index++)
    {
        controller.Step();
    }

    Console.WriteLine($"Advanced {count} step(s).");
}

static void HandleAlgorithmCommand(ElevatorController controller, IReadOnlyList<string> args)
{
    if (args.Count != 2)
    {
        Console.WriteLine($"Usage: algorithm <{string.Join("|", controller.SupportedRoutingAlgorithms)}>");
        return;
    }

    var changed = controller.SetRoutingAlgorithm(args[1]);
    if (!changed)
    {
        Console.WriteLine($"Unknown algorithm '{args[1]}'.");
        return;
    }

    PrintAlgorithmStatus(controller);
}

static void PrintAlgorithmStatus(ElevatorController controller)
{
    var suffix = controller.CurrentRoutingAlgorithmIsScaffolded ? " (scaffolded fallback behavior)" : string.Empty;
    Console.WriteLine($"Routing algorithm: {controller.CurrentRoutingAlgorithm}{suffix}");
    Console.WriteLine(controller.CurrentRoutingAlgorithmDescription);
}

static void PrintStatus(ElevatorController controller)
{
    foreach (var snapshot in controller.GetSnapshots())
    {
        var requests = snapshot.PendingRequests.Count == 0
            ? "-"
            : string.Join(", ", snapshot.PendingRequests.Select(FormatRequest));

        Console.WriteLine(
            $"Elevator {snapshot.ElevatorId}: floor={snapshot.CurrentFloor}, direction={snapshot.Direction}, " +
            $"algorithm={snapshot.RoutingAlgorithm}, requests=[{requests}]");
    }
}

static string FormatRequest(Request request)
{
    var type = request.Type switch
    {
        RequestType.PickupUp => "PICKUP_UP",
        RequestType.PickupDown => "PICKUP_DOWN",
        RequestType.Destination => "DESTINATION",
        _ => request.Type.ToString().ToUpperInvariant()
    };

    return $"{type}:{request.Floor}";
}

static void PrintHelp(IReadOnlyCollection<string> supportedAlgorithms)
{
    Console.WriteLine("Commands:");
    Console.WriteLine("  status");
    Console.WriteLine("  hall <floor> up|down");
    Console.WriteLine("  dest <elevatorIndex> <floor>");
    Console.WriteLine("  step [count]");
    Console.WriteLine($"  algorithm <{string.Join("|", supportedAlgorithms)}>");
    Console.WriteLine("  help");
    Console.WriteLine("  quit");
}
