using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D04;

[PuzzleInfo(year: 2026, day: 4, part: 1, title: "Perilous Pier")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var input = Input.AsLines();
        var sum = input.Aggregate(
            0,
            (acc, line) => acc + Solver.FindPatternLength(line)
        );
        return sum.ToString();
    }
}
