using Artokai.AOC.Core.Input;

namespace Artokai.AOC.Puzzles.Y2018.D12;

public static class InputParser
{
    public static (string input, Dictionary<string, char> rules) Parse(PuzzleInput input)
    {
        var parts = input.SplitOnEmptyLines();
        var state = parts[0].AsSingleLine().Substring(15);
        var ruleInput = parts[1].AsLines();
        var rules = ruleInput.ToDictionary(
            l => l.Substring(0, 5),
            l => l[9]
        );
        return (state, rules);
    }
}
