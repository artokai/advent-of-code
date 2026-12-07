using Artokai.AOC.Core;
using Artokai.AOC.Core.Geometry;
using Microsoft.Z3;

namespace Artokai.AOC.Puzzles.Y2026.D07;

public record CoordinateExpression(RealExpr X, RealExpr Y);

[PuzzleInfo(year: 2026, day: 7, part: 2, title: "Lava Flows")]
public class PartB : SolverBase
{
    private Dictionary<string, CoordinateExpression> expressions = new();

    public override string Solve()
    {
        var ruleData = InputParser.Parse(Input);
        var result = FindLocation(ruleData, "X");
        return $"{result.X},{result.Y}";
    }

    private CoordinateExpression GetOrCreateCoordinateExpression(Context context, Dictionary<string, CoordinateExpression> expressions, string location)
    {
        if (!expressions.ContainsKey(location))
        {
            var expression = new CoordinateExpression(context.MkRealConst($"{location}_x"), context.MkRealConst($"{location}_y"));
            expressions.Add(location, expression);
        }
        return expressions[location];
    }

    private HashSet<string> FindRelevantRuleIds(RuleData ruleData, string targetLocation)
    {
        var relevantRules = new HashSet<string>();
        var pending = new Queue<string>();
        var visited = new HashSet<string>();
        pending.Enqueue(targetLocation);

        while (pending.Count > 0)
        {
            var location = pending.Dequeue();
            if (!visited.Add(location))
                continue;

            foreach (var ruleId in ruleData.RulesMentioningLocation[location])
            {
                // Don't process the same rule twice
                if (!relevantRules.Add(ruleId))
                    continue;

                // Queue all rules mentioned by the rule
                var rule = ruleData.Rules[ruleId];
                pending.Enqueue(rule.Location);
                if (rule is RelativeRule relative)
                    pending.Enqueue(relative.RelativeTo);
                if (rule is BetweenRule between)
                {
                    pending.Enqueue(between.A);
                    pending.Enqueue(between.B);
                }
            }
        }

        return relevantRules;
    }

    private Vector2DInt FindLocation(RuleData ruleData, string targetLocation)
    {
        using var context = new Context();
        using var solver = context.MkSolver();
        expressions = new Dictionary<string, CoordinateExpression>();

        // Add only relevant rules to the solver
        var relevantRules = FindRelevantRuleIds(ruleData, targetLocation);
        foreach (var ruleId in relevantRules)
        {
            var rule = ruleData.Rules[ruleId];
            var point = GetOrCreateCoordinateExpression(context, expressions, rule.Location);
            if (rule is AtRule at)
            {
                solver.Assert(context.MkEq(point.X, context.MkInt(at.X)));
                solver.Assert(context.MkEq(point.Y, context.MkInt(at.Y)));
            }
            else if (rule is RelativeRule relative)
            {
                var other = GetOrCreateCoordinateExpression(context, expressions, relative.RelativeTo);
                var dx = context.MkInt(relative.Dx);
                var dy = context.MkInt(relative.Dy);
                solver.Assert(context.MkEq(point.X, context.MkAdd(other.X, dx)));
                solver.Assert(context.MkEq(point.Y, context.MkAdd(other.Y, dy)));
            }
            else if (rule is BetweenRule between)
            {
                var first = GetOrCreateCoordinateExpression(context, expressions, between.A);
                var second = GetOrCreateCoordinateExpression(context, expressions, between.B);
                solver.Assert(context.MkEq(context.MkMul(context.MkInt(2), point.X), context.MkAdd(first.X, second.X)));
                solver.Assert(context.MkEq(context.MkMul(context.MkInt(2), point.Y), context.MkAdd(first.Y, second.Y)));
            }
            else
            {
                throw new InvalidOperationException($"Unknown rule type: {rule.GetType().Name}");
            }
        }

        // Add our target expression and solve them
        var target = GetOrCreateCoordinateExpression(context, expressions, targetLocation);
        var status = solver.Check();
        if (status != Status.SATISFIABLE)
            throw new InvalidOperationException($"Location for {targetLocation} is not solvable!");

        var model = solver.Model;
        var x = (RatNum)model.Evaluate(target.X, true);
        var y = (RatNum)model.Evaluate(target.Y, true);
        return new Vector2DInt(x.Numerator.Int, y.Numerator.Int);
    }
}

