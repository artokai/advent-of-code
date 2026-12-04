using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D04;

[PuzzleInfo(year: 2026, day: 4, part: 2, title: "Perilous Pier")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        var input = Input.AsSingleLine();
        return Solver.FindPatternLength(input).ToString();
    }
}
