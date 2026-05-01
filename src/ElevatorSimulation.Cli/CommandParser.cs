namespace ElevatorSimulation.Cli;

internal static class CommandParser
{
    public static string[] SplitArgs(string input)
    {
        return input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
