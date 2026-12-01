using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D01;

[PuzzleInfo(year: 2026, day: 1, part: 1, title: "Dusty Shed")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        return Input.AsLines()
            .GroupBy(l => l)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .Aggregate((acc, n) => acc * n)
            .ToString();
    }
}
