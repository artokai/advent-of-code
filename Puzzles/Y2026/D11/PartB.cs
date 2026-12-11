using System.Text.RegularExpressions;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D11;

[PuzzleInfo(year: 2026, day: 11, part: 2, title: "Sprawling Warehouse")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        var lines = Input.AsLines();
        var instructions = Input.AsLines()
            .Select(line => ToInstruction(line))
            .ToList();

        // We operate on ranges instead of individual values
        // The acc in the beginning is [-inf, +inf]
        //
        // Example 1: acc = acc + 1" => results in single range [-inf, +inf] and that range contains 2026
        // Example 2: "acc = acc - 1 if acc > 2026" => splits the range into two new ranges:
        //   [2027, +inf] matches and becomes [2026, +inf] (contains 2026, from start 2027)
        //   [-inf, 2026] does not match and stays as is (contains 2026, from start 2026)
        //   Both ranges contain 2026 and are counted => 2
        // Example 3:
        //   acc = acc - 1 if acc < 2026 (=> [-inf, 2024], [2026, +inf])
        //   acc = acc + 1 if acc < 2026 (=> [-inf, 2025], [2026, +inf])
        //   Only [2026, +inf] contains 2026 (from start 2026) => 1
        var startRange = new Range(long.MinValue, long.MaxValue);

        // Same range can appear multiple times, keep track of how many of them are
        // so we can execute the instruction for each range only once
        var ranges = new Dictionary<Range, long> { { startRange, 1 } };

        foreach (var instruction in instructions)
        {
            var newRanges = new Dictionary<Range, long>();
            foreach (var kvp in ranges)
            {
                var range = kvp.Key;
                var count = kvp.Value;
                var resultRanges = instruction(range);
                foreach (var resultRange in resultRanges)
                {
                    if (newRanges.ContainsKey(resultRange))
                        newRanges[resultRange] += count;
                    else
                        newRanges[resultRange] = count;
                }
            }
            ranges = newRanges;
        }

        // Count how many ranges contain 2026
        var result = ranges.Keys
            .Where(r => r.Contains(2026))
            .Sum(r => ranges[r])
            .ToString();
        return result;
    }

    private Func<Range, IEnumerable<Range>> ToInstruction(string line)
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

        Func<Range, Range> operation = firstIsAcc
            ? (range => op == "+" ? range.Add(long.Parse(second)) : range.Subtract(long.Parse(second)))
            : (range => op == "+" ? range.Add(long.Parse(first)) : range.SubtractFrom(long.Parse(first)));

        // Instruction without a condition just adjust the range endpoints
        if (!hasCondition)
            return range => new[] { operation(range) };

        // Condition may split the range into two parts:
        // 1) Part of input range that matches the condition (and where operation is applied)
        // 2) Part of input range that does not match the condition (remains unchanged)
        return range =>
        {
            var (below, equal, above) = range.Split(threshold);
            var (matching, nonMatching) = comparison == ">"
                ? (above, Range.Join(below, equal))
                : (below, Range.Join(equal, above));

            var result = new List<Range>();
            if (matching != null) result.Add(operation(matching));
            if (nonMatching != null) result.Add(nonMatching);
            return result;
        };
    }
}

public record Range(long Start, long End)
{
    public bool Contains(long value) => value >= Start && value <= End;

    public Range Add(long value) => new Range(
        Start == long.MinValue ? long.MinValue : Start + value,
        End == long.MaxValue ? long.MaxValue : End + value
    );

    public Range Subtract(long value) => new Range(
        Start == long.MinValue ? long.MinValue : Start - value,
        End == long.MaxValue ? long.MaxValue : End - value
    );

    // value: mirrors the range, so the ends swap: 10 - [2, 5] = {8,7,6,5} = [5, 8] = [10-5, 10-2].
    // -inf/+inf: 10 - [2, +inf] = [-inf, 8] (because 10 - +inf = -inf)
    public Range SubtractFrom(long value) => new Range(
        End == long.MaxValue ? long.MinValue : value - End,
        Start == long.MinValue ? long.MaxValue : value - Start
    );

    public (Range? Below, Range? Equal, Range? Above) Split(long value)
    {
        if (value < Start) return (null, null, this);
        if (value > End) return (this, null, null);

        return (
            value > Start ? new Range(Start, value - 1) : null,
            new Range(value, value),
            value < End ? new Range(value + 1, End) : null
        );
    }

    public static Range? Join(Range? a, Range? b)
    {
        if (a == null)
            return b;
        if (b == null)
            return a;
        return new Range(Math.Min(a.Start, b.Start), Math.Max(a.End, b.End));
    }
}