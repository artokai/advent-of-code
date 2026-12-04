using Artokai.AOC.Core;
using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D03;

[PuzzleInfo(year: 2026, day: 3, part: 2, title: "Foggy Forest")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        var map = InputParser.ParseInput(Input);
        var squares = FindRotatedSquares(map);
        return squares.ToString();
    }

    private int FindRotatedSquares(Map map)
    {
        var count = 0;
        for (var x = 0; x < map.Width - 1; x++)
        {
            for (var y = 0; y < map.Height - 1; y++)
            {
                if (map.Grid[x, y] != '#')
                    continue;

                for (var dx = 1; x + dx < map.Width; dx++)
                {
                    for (var dy = 0; y + dy < map.Height; dy++)
                    {
                        var edgeVector1 = new Vector2DInt(dx, dy);
                        var edgeVector2 = edgeVector1.TurnRight();
                        var edgeVector3 = edgeVector2.TurnRight();

                        var p1 = new Vector2DInt(x, y);
                        var p2 = p1 + edgeVector1;
                        var p3 = p2 + edgeVector2;
                        var p4 = p3 + edgeVector3;
                        var points = new[] { p1, p2, p3, p4 };

                        if (points.Any(p => p.X < 0 || p.X >= map.Width || p.Y < 0 || p.Y >= map.Height))
                            continue;

                        if (points.All(p => map.Grid[p.X, p.Y] == '#'))
                        {
                            count++;
                        }
                    }
                }
            }
        }

        return count;
    }
}
