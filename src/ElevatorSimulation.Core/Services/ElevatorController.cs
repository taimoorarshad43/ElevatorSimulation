using ElevatorSimulation.Core.Configuration;
using ElevatorSimulation.Core.Contracts;
using ElevatorSimulation.Core.Dispatch;
using ElevatorSimulation.Core.Domain;
using ElevatorSimulation.Core.Routing;

namespace ElevatorSimulation.Core.Services;

public sealed class ElevatorController
{
    private readonly List<Elevator> _elevators;
    private readonly IHallCallDispatchStrategy _dispatchStrategy;
    private readonly IRoutingStrategyFactory _routingStrategyFactory;

    public ElevatorController(
        BuildingConfiguration? configuration = null,
        IHallCallDispatchStrategy? dispatchStrategy = null,
        IRoutingStrategyFactory? routingStrategyFactory = null,
        string initialAlgorithm = "scan")
    {
        Configuration = configuration ?? new BuildingConfiguration();
        _dispatchStrategy = dispatchStrategy ?? new NearestEligibleDispatchStrategy();
        _routingStrategyFactory = routingStrategyFactory ?? new RoutingStrategyFactory();

        if (!_routingStrategyFactory.TryCreate(initialAlgorithm, out var strategy))
        {
            _routingStrategyFactory.TryCreate("scan", out strategy);
        }

        if (strategy is null)
        {
            throw new InvalidOperationException("Unable to initialize routing strategy.");
        }

        CurrentRoutingAlgorithm = strategy.Name;
        CurrentRoutingAlgorithmDescription = strategy.Description;
        CurrentRoutingAlgorithmIsScaffolded = strategy.IsScaffolded;

        _elevators = new List<Elevator>(Configuration.ElevatorCount);
        for (var index = 0; index < Configuration.ElevatorCount; index++)
        {
            _routingStrategyFactory.TryCreate(CurrentRoutingAlgorithm, out var elevatorStrategy);
            if (elevatorStrategy is null)
            {
                throw new InvalidOperationException("Unable to create routing strategy for elevator.");
            }

            _elevators.Add(new Elevator(index, Configuration.MinFloor, elevatorStrategy));
        }
    }

    public BuildingConfiguration Configuration { get; }

    public IReadOnlyList<Elevator> Elevators => _elevators;

    public string CurrentRoutingAlgorithm { get; private set; }

    public string CurrentRoutingAlgorithmDescription { get; private set; }

    public bool CurrentRoutingAlgorithmIsScaffolded { get; private set; }

    public IReadOnlyCollection<string> SupportedRoutingAlgorithms => _routingStrategyFactory.SupportedAlgorithms;

    public bool RequestPickup(int floor, RequestType type)
    {
        if (type is not (RequestType.PickupUp or RequestType.PickupDown))
        {
            return false;
        }

        if (!Configuration.IsValidFloor(floor))
        {
            return false;
        }

        var request = new Request(floor, type);
        var elevatorIndex = _dispatchStrategy.SelectElevator(_elevators, request);
        if (elevatorIndex < 0)
        {
            return false;
        }

        return _elevators[elevatorIndex].TryAddRequest(request);
    }

    public bool AddDestination(int elevatorIndex, int floor)
    {
        if (elevatorIndex < 0 || elevatorIndex >= _elevators.Count)
        {
            return false;
        }

        if (!Configuration.IsValidFloor(floor))
        {
            return false;
        }

        return _elevators[elevatorIndex].TryAddRequest(new Request(floor, RequestType.Destination));
    }

    public bool SetRoutingAlgorithm(string algorithmName)
    {
        if (!_routingStrategyFactory.TryCreate(algorithmName, out var strategy))
        {
            return false;
        }

        CurrentRoutingAlgorithm = strategy.Name;
        CurrentRoutingAlgorithmDescription = strategy.Description;
        CurrentRoutingAlgorithmIsScaffolded = strategy.IsScaffolded;

        foreach (var elevator in _elevators)
        {
            _routingStrategyFactory.TryCreate(CurrentRoutingAlgorithm, out var elevatorStrategy);
            if (elevatorStrategy is null)
            {
                throw new InvalidOperationException("Unable to apply routing strategy.");
            }

            elevator.SetRoutingStrategy(elevatorStrategy);
        }

        return true;
    }

    public void Step()
    {
        foreach (var elevator in _elevators)
        {
            elevator.Step(Configuration.MinFloor, Configuration.MaxFloor);
        }
    }

    public IReadOnlyList<ElevatorSnapshot> GetSnapshots()
    {
        return _elevators.Select(elevator => elevator.ToSnapshot()).ToArray();
    }
}
