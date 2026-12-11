using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D09;

[PuzzleInfo(year: 2026, day: 9, part: 2, title: "Peaceful Parlor")]
public class PartB : SolverBase
{

    public override string Solve()
    {
        var map = InputParser.Parse(Input);
        var solver = new GridSolver();
        var solution = solver.Solve(map, false);
        if (solution == null)
            return "Solution not found!";

        // print solution
        for (int y = 0; y < solution.Height; y++)
        {
            for (int x = 0; x < solution.Width; x++)
            {
                Console.Write(solution.cells[y * solution.Width + x]);
            }
            Console.WriteLine();
        }

        var duration = DurationCalculator.GetPrintDuration(solution);
        return duration.ToString();
    }
}
