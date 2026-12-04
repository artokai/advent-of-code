using Artokai.AOC.Core.Input;

namespace Artokai.AOC.Puzzles.Y2026.D03;

public static class InputParser
{
    public static Map ParseInput(PuzzleInput input)
    {
        var chars = input.AsCharTable();
        var width = chars.GetLength(0);
        var height = chars.GetLength(1);
        return new Map(chars, width, height);
    }
}

public record Map(char[,] Grid, int Width, int Height);