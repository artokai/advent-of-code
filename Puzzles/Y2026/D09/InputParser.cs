using Artokai.AOC.Core.Input;

namespace Artokai.AOC.Puzzles.Y2026.D09;

public static class InputParser
{
    public static Map Parse(PuzzleInput input)
    {
        var lines = input.AsLines();
        var h = lines.Count;
        var w = lines[0].Length;
        var grid = lines.SelectMany(l => l).ToArray();
        return new Map(grid, w, h);
    }
}

public record Map(char[] cells, int Width, int Height);
