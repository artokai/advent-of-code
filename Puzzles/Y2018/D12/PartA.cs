using System.Text;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D12;

[PuzzleInfo(year: 2018, day: 12, part: 1, title: "Subterranean Sustainability")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var (state, rules) = InputParser.Parse(Input);
        var maxGenerations = 20;

        var zeroPos = 0;
        for (var generation = 0; generation < maxGenerations; generation++)
        {
            var sb = new StringBuilder();
            state = "...." + state + "....";
            for (var i = 2; i < state.Length - 2; i++)
            {
                var block = state.Substring(i - 2, 5);
                sb.Append(rules[block]);
            }
            state = sb.ToString();
            zeroPos += 2;
        }

        // Sum up the pot numbers which have a plant in them
        var result = 0;
        for (var i = 0; i < state.Length; i++)
        {
            result += state[i] == '#' ? i - zeroPos : 0;
        }
        return result.ToString();
    }
}
