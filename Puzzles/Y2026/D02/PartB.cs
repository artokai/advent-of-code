using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D02;

[PuzzleInfo(year: 2026, day: 2, part: 2, title: "Fulminating Farmland")]
public class PartB : SolverBase
{
    private const string PATTERN = "roygbv";
    private const int PATTERN_LENGTH = 6;

    public override string Solve()
    {
        var colorToIndex = PATTERN
            .AsEnumerable()
            .ToDictionary(c => c, c => PATTERN.IndexOf(c));

        var program = Input.AsSingleLine();
        var count = program.Length;
        var instructions = program
            .AsEnumerable()
            .Select(c => colorToIndex[c])
            .GroupBy(n => n)
            .ToDictionary(g => g.Key, g => g.Count());

        var pos = 0;
        var distance = 0;
        while (count > 0)
        {
            var targetPos = ChooseBest(instructions, pos);
            instructions[targetPos]--;
            distance += GetDistance(pos, targetPos);
            pos = targetPos;
            count--;
        }

        return distance.ToString();
    }

    private int GetDistance(int from, int to)
    {
        return (to > from)
                ? to - from
                : to + PATTERN_LENGTH - from;
    }

    private int ChooseBest(Dictionary<int, int> instruction, int pos)
    {
        return instruction
            .Where(kvp => kvp.Value > 0)
            .Select(kvp => new
            {
                Pos = kvp.Key,
                Distance = GetDistance(pos, kvp.Key)
            })
            .OrderByDescending(x => x.Distance)
            .Select(x => x.Pos)
            .First();
    }

}
