using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D06;

[PuzzleInfo(year: 2026, day: 6, part: 1, title: "Obscured Airfield")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var nodes = InputParser.Parse(Input);
        var grid = new GridSolver().Solve(nodes);
        if (grid is null)
            return "Solution not found!";

        var size = Convert.ToInt32(Math.Sqrt(grid.Length));
        var middle = size / 2;
        return grid[middle * size + middle].ToString();
    }
}

