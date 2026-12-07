using System.Text.RegularExpressions;
using Artokai.AOC.Core.Input;

namespace Artokai.AOC.Puzzles.Y2026.D07;

public static class InputParser
{
    private static readonly Regex reAt = new Regex(" is at (?<x>[+-]?\\d+),(?<y>[+-]?\\d+)");
    private static readonly Regex reRelative = new Regex(" is (?<dx>[+-]?\\d+),(?<dy>[+-]?\\d+) from (?<key>\\w+)");
    private static readonly Regex reBetween = new Regex(" is between (?<key1>\\w+) and (?<key2>\\w+)");

    public static RuleData Parse(PuzzleInput input)
    {
        var rules = new Dictionary<string, Rule>();
        var locationRules = new Dictionary<string, List<string>>();
        var mentions = new Dictionary<string, List<string>>();

        var AddLocationMention = (string location, string ruleId) =>
        {
            if (!mentions.ContainsKey(location))
                mentions.Add(location, new List<string>());
            mentions[location].Add(ruleId);
        };

        var lines = input.AsLines();
        foreach (var line in lines)
        {
            var location = line[..line.IndexOf(' ')];
            var ruleId = $"RULE_{rules.Count}";

            // Direct rule for location
            if (!locationRules.ContainsKey(location))
                locationRules.Add(location, new());
            locationRules[location].Add(ruleId);

            var atMatch = reAt.Match(line);
            if (atMatch.Success)
            {
                AddLocationMention(location, ruleId);
                rules.Add(ruleId, new AtRule(location, int.Parse(atMatch.Groups["x"].Value), int.Parse(atMatch.Groups["y"].Value)));
                continue;
            }

            var relativeMatch = reRelative.Match(line);
            if (relativeMatch.Success)
            {
                var reference = relativeMatch.Groups["key"].Value;
                var dx = int.Parse(relativeMatch.Groups["dx"].Value);
                var dy = int.Parse(relativeMatch.Groups["dy"].Value);
                AddLocationMention(location, ruleId);
                AddLocationMention(reference, ruleId);
                rules.Add(ruleId, new RelativeRule(location, reference, dx, dy));
                continue;
            }

            var betweenMatch = reBetween.Match(line);
            if (betweenMatch.Success)
            {
                var first = betweenMatch.Groups["key1"].Value;
                var second = betweenMatch.Groups["key2"].Value;
                AddLocationMention(location, ruleId);
                AddLocationMention(first, ruleId);
                AddLocationMention(second, ruleId);
                rules.Add(ruleId, new BetweenRule(location, first, second));
                continue;
            }

            throw new FormatException($"Unknown instruction: {line}");
        }

        return new RuleData(rules, locationRules, mentions);
    }
}

public abstract record Rule(string Location);
public sealed record AtRule(string Location, int X, int Y) : Rule(Location);
public sealed record RelativeRule(string Location, string RelativeTo, int Dx, int Dy) : Rule(Location);
public sealed record BetweenRule(string Location, string A, string B) : Rule(Location);
public record RuleData(Dictionary<string, Rule> Rules, Dictionary<string, List<string>> LocationRuleIds, Dictionary<string, List<string>> RulesMentioningLocation);