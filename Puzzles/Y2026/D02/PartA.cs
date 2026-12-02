using Artokai.AOC.Core;
using Microsoft.Extensions.Options;

namespace Artokai.AOC.Puzzles.Y2026.D02;

[PuzzleInfo(year: 2026, day: 2, part: 1, title: "Fulminating Farmland")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var pattern = "roygbv";
        var patternLength = pattern.Length;
        var colorToIndex = pattern
            .AsEnumerable()
            .ToDictionary(c => c, c => pattern.IndexOf(c));

        var program = Input.AsSingleLine()
            .AsEnumerable()
            .Select(c => colorToIndex[c]);

        var distance = 0;
        var pos = 0;
        foreach (var targetPos in program)
        {
            distance += (targetPos > pos)
                ? targetPos - pos
                : targetPos + patternLength - pos;
            pos = targetPos;
        }

        return distance.ToString();
    }
}
