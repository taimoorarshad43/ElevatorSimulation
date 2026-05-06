using ElevatorSimulation.Application.Controllers;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Requests;
using ElevatorSimulation.Domain.Routing;

var elevatorCapacity = 8;
if (args.Length > 1 || (args.Length == 1 && !int.TryParse(args[0], out _)))
{
    Console.WriteLine("Usage: dotnet run -- [elevatorCapacity]");
    return;
}

if (args.Length == 1 && int.TryParse(args[0], out var parsedCapacity))
{
    elevatorCapacity = parsedCapacity;
}

// Default routing strategy is LOOK - will add SCAN, FCFS, etc. later
ElevatorController controller;
try
{
    controller = new ElevatorController(
        new NearestElevatorScheduler(),
        new LookRoutingStrategy(),
        elevatorCount: 3,
        elevatorCapacity: elevatorCapacity);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
    return;
}

Console.WriteLine("Simple Elevator CLI");
Console.WriteLine("Commands: status | person <startFloor> <destinationFloor> | hall <floor> <up|down> | dest <elevatorId> <floor> | step [count] | help | quit");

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
            foreach (var line in controller.GetStatusLines())
            {
                Console.WriteLine(line);
            }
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

        case "hall":
            if (parts.Length != 3 || !int.TryParse(parts[1], out var hallFloor))
            {
                Console.WriteLine("Usage: hall <floor> <up|down>");
                break;
            }

            if (!Enum.TryParse<Direction>(parts[2], ignoreCase: true, out var hallDirection)
                || hallDirection == Direction.Idle)
            {
                Console.WriteLine("Usage: hall <floor> <up|down>");
                break;
            }

            var hallRequest = new HallRequest(hallFloor, hallDirection);
            var hallOk = controller.HandleHallRequest(hallRequest);
            Console.WriteLine(hallOk ? "Hall call accepted." : "Hall call rejected.");
            break;

        case "dest":
            if (parts.Length != 3
                || !int.TryParse(parts[1], out var elevatorId)
                || !int.TryParse(parts[2], out var destinationFloor))
            {
                Console.WriteLine("Usage: dest <elevatorId> <floor>");
                break;
            }

            var carRequest = new CarRequest(elevatorId, destinationFloor);
            var destOk = controller.HandleCarRequest(carRequest);
            Console.WriteLine(destOk ? "Destination accepted." : "Destination rejected.");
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
            }

            Console.WriteLine($"Advanced {steps} step(s).");
            break;

        case "help":
            Console.WriteLine("Commands: status | person <startFloor> <destinationFloor> | hall <floor> <up|down> | dest <elevatorId> <floor> | step [count] | help | quit");
            break;

        case "quit":
        case "exit":
            return;

        default:
            Console.WriteLine("Unknown command. Type 'help' to see available commands.");
            break;
    }
}
