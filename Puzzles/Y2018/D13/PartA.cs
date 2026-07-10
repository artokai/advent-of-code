
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D13;

[PuzzleInfo(year: 2018, day: 13, part: 1, title: "Mine Cart Madness")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var (map, carts) = InputParser.Parse(Input);
        Cart? crashingCart = null;

        var handleCrash = (Cart crasher, Cart _) =>
        {
            crashingCart = crasher;
            return false;
        };

        while (crashingCart == null)
        {
            Simulator.Step(map, carts, handleCrash);
        }

        return $"{crashingCart.Position.X},{crashingCart.Position.Y}";
    }
}
