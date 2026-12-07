using Artokai.AOC.Core;
using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D07;

[PuzzleInfo(year: 2026, day: 7, part: 1, title: "Lava Flows")]
public class PartA : SolverBase
{
    private Dictionary<string, Vector2DInt> _locations = new();

    public override string Solve()
    {
        _locations = new();
        var ruleData = InputParser.Parse(Input);
        var atRules = ruleData.Rules.Values.OfType<AtRule>().ToList();
        foreach (var atRule in atRules)
        {
            _locations[atRule.Location] = new Vector2DInt(atRule.X, atRule.Y);
        }
        var result = Find(ruleData, "SHOVEL");
        return $"{result.X},{result.Y}";
    }

    private Vector2DInt Find(RuleData ruleData, string location)
    {
        if (_locations.ContainsKey(location))
        {
            return _locations[location];
        }

        // Naively just try to follow the rules and solve locations on the way
        var ruleIds = ruleData.LocationRuleIds[location];
        var rules = ruleIds.Select(id => ruleData.Rules[id]).ToList();
        foreach (var rule in rules)
        {
            if (rule is AtRule atRule)
            {
                _locations[location] = new Vector2DInt(atRule.X, atRule.Y);
                return _locations[location];
            }

            if (rule is RelativeRule relativeRule)
            {
                var refLocation = Find(ruleData, relativeRule.RelativeTo);
                _locations[location] = new Vector2DInt(refLocation.X + relativeRule.Dx, refLocation.Y + relativeRule.Dy);
                return _locations[location];
            }

            if (rule is BetweenRule betweenRule)
            {
                var loc1 = Find(ruleData, betweenRule.A);
                var loc2 = Find(ruleData, betweenRule.B);
                var dx = (loc2.X - loc1.X) / 2;
                var dy = (loc2.Y - loc1.Y) / 2;
                _locations[location] = new Vector2DInt(loc1.X + dx, loc1.Y + dy);
                return _locations[location];
            }
        }

        throw new InvalidOperationException($"Did not find a solvable rule for location '{location}'");
    }
}
