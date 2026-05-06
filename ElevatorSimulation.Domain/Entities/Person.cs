using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Entities;

public sealed class Person
{
    public Person(int id, int startFloor, int destinationFloor)
    {
        Id = id;
        StartFloor = startFloor;
        DestinationFloor = destinationFloor;
        CurrentFloor = startFloor;
        State = PersonState.Waiting;
    }

    public int Id { get; }

    public int StartFloor { get; }

    public int DestinationFloor { get; }

    public int CurrentFloor { get; private set; }

    public int? AssignedElevatorId { get; private set; }

    public PersonState State { get; private set; }

    public Direction DesiredDirection =>
        DestinationFloor > StartFloor ? Direction.Up : Direction.Down;

    public void AssignToElevator(int elevatorId)
        => AssignedElevatorId = elevatorId;

    public void ClearAssignment()
        => AssignedElevatorId = null;

    public void Board(int elevatorId, int currentFloor)
    {
        AssignedElevatorId = elevatorId;
        CurrentFloor = currentFloor;
        State = PersonState.Riding;
    }

    public void Arrive(int currentFloor)
    {
        CurrentFloor = currentFloor;
        State = PersonState.Arrived;
        AssignedElevatorId = null;
    }
}
