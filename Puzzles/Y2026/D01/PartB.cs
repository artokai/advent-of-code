using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D01;

[PuzzleInfo(year: 2026, day: 1, part: 2, title: "Dusty Shed")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        return Input.AsLines()
            .GroupBy(l => l)
            .OrderBy(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .Aggregate((acc, n) => acc * n)
            .ToString();
    }
}
