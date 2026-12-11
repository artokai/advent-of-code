using System.Text.RegularExpressions;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D11;

[PuzzleInfo(year: 2026, day: 11, part: 1, title: "Sprawling Warehouse")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var instructions = Input.AsLines()
            .Select(line => ToInstruction(line))
            .ToList();

        var acc = 2026L;
        foreach (var instruction in instructions)
        {
            acc = instruction(acc);
        }
        return acc.ToString();
    }

    private Func<long, long> ToInstruction(string line)
    {
        var pattern = @"^\s*acc\s*=\s*(?<first>\S+)\s*(?<operator>[+-])\s*(?<second>\S+)(?:\s+if\s+acc\s*(?<comparison>[<>])\s*(?<threshold>[+-]?\d+))?\s*$";
        var match = Regex.Match(line, pattern);
        if (!match.Success)
            throw new ArgumentException($"Invalid instruction: {line}");

        var hasCondition = match.Groups["comparison"].Success;
        var first = match.Groups["first"].Value;
        var firstIsAcc = first == "acc";
        var second = match.Groups["second"].Value;
        var op = match.Groups["operator"].Value;
        var comparison = hasCondition ? match.Groups["comparison"].Value : null;
        var threshold = hasCondition ? long.Parse(match.Groups["threshold"].Value) : 0;

        Func<long, bool> condition = hasCondition
            ? (acc => comparison == "<" ? acc < threshold : acc > threshold)
            : (acc) => true;

        Func<long, long> operation = firstIsAcc
            ? (acc => op == "+" ? acc + long.Parse(second) : acc - long.Parse(second))
            : (acc => op == "+" ? long.Parse(first) + acc : long.Parse(first) - acc);

        Func<long, long> instruction = acc => condition(acc) ? operation(acc) : acc;
        return instruction;
    }
}
