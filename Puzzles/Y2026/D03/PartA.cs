using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D03;

[PuzzleInfo(year: 2026, day: 3, part: 1, title: "Foggy Forest")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var map = InputParser.ParseInput(Input);
        var maxSize = Math.Min(map.Width, map.Height);
        var squares = FindSquares(map, maxSize);
        return squares.ToString();
    }

    private int FindSquares(Map map, int maxSize)
    {
        if (maxSize < 2)
            return 0;

        // Count all squares of max size
        var count = 0;
        for (var x = 0; x + maxSize <= map.Width; x++)
        {
            for (var y = 0; y + maxSize <= map.Height; y++)
            {
                if (
                    map.Grid[x, y] == '#' &&
                    map.Grid[x + maxSize - 1, y] == '#' &&
                    map.Grid[x, y + maxSize - 1] == '#' &&
                    map.Grid[x + maxSize - 1, y + maxSize - 1] == '#'
                )
                {
                    count++;
                }
            }
        }

        // Recursively count smaller squares
        count += FindSquares(map, maxSize - 1);
        return count;
    }
}
