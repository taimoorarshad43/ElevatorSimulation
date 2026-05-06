namespace ElevatorSimulation.Domain.Enums;

public enum Direction
{
    Down = -1,
    Idle = 0,
    Up = 1
}

public enum ElevatorState
{
    Idle = 0,
    Moving = 1,
    OpeningDoors = 2,
    ClosingDoors = 3
}
