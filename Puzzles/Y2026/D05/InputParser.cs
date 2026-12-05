using Artokai.AOC.Core.Input;

namespace Artokai.AOC.Puzzles.Y2026.D05;

public static class InputParser
{
    public static List<Button> ParseInput(PuzzleInput input)
    {
        var inputs = input
            .AsSingleLine()
            .Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        var buttons = inputs
            .Select(definition => new Button(definition))
            .ToList();

        return buttons;
    }
}
