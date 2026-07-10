using System.Text;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D12;

[PuzzleInfo(year: 2018, day: 12, part: 2, title: "Subterranean Sustainability")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        var (state, rules) = InputParser.Parse(Input);
        var maxGenerations = 50_000_000_000L;
        var memo = new Dictionary<string, (string, long)>();

        var zeroPos = 0L;
        for (var generation = 0; generation < maxGenerations; generation++)
        {
            var startState = state;
            if (memo.ContainsKey(startState))
            {
                var (output, delta) = memo[startState];

                // If the pattern freezes, we can quit the loop
                // We just need to adjust the zero pot position accordingly
                if (state == startState)
                {
                    zeroPos += delta * (maxGenerations - generation);
                    break;
                }

                // We know the output for this round, no need to calculate it
                state = output;
                zeroPos += delta;
                continue;
            }

            state = "...." + state + "....";
            var sb = new StringBuilder();
            for (var i = 2; i < state.Length - 2; i++)
            {
                var block = state.Substring(i - 2, 5);
                sb.Append(rules[block]);
            }
            state = sb.ToString();

            var firstPlant = state.IndexOf('#');
            state = state.Substring(firstPlant).TrimEnd('.');
            var zeroPosDelta = 2 - firstPlant;
            zeroPos += zeroPosDelta;
            memo.Add(startState, (state, zeroPosDelta));
        }

        // Sum up the pot numbers which have a plant in them
        var result = 0L;
        for (var i = 0; i < state.Length; i++)
        {
            result += state[i] == '#' ? i - zeroPos : 0;
        }
        return result.ToString();
    }
}
