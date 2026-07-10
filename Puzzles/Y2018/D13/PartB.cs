using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D13;

[PuzzleInfo(year: 2018, day: 13, part: 2, title: "Mine Cart Madness")]
public class PartB : SolverBase
{

    public override string Solve()
    {
        var (map, carts) = InputParser.Parse(Input);
        var runningCarts = carts.Count;

        var handleCrash = (Cart a, Cart b) =>
        {
            a.Disabled = true;
            b.Disabled = true;
            runningCarts = carts.Count(c => !c.Disabled);
            return true;
        };

        while (runningCarts > 1)
        {
            Simulator.Step(map, carts, handleCrash);
        }

        var remainingCart = carts.First(c => !c.Disabled);

        return $"{remainingCart.Position.X},{remainingCart.Position.Y}";
    }
}
