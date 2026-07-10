namespace Artokai.AOC.Puzzles.Y2018.D13;

public static class Simulator
{
    public static void Step(Map map, List<Cart> carts, Func<Cart, Cart, bool> crashHandler)
    {
        var moveOrder = carts
            .Where(c => !c.Disabled)
            .OrderBy(c => c.Position.Y).ThenBy(c => c.Position.X);

        foreach (var mover in moveOrder)
        {
            // Skip disabled carts
            if (mover.Disabled)
            {
                continue;
            }

            mover.Position = mover.Position + mover.Direction;
            var rail = map.Get(mover.Position.X, mover.Position.Y);

            // Intersection
            if ((rail & map.Intersection) > 0)
            {
                switch (mover.TurnState)
                {
                    case 0:
                        mover.Direction = mover.Direction.TurnLeft();
                        break;
                    case 1:
                        // Don't turn
                        break;
                    case 2:
                        mover.Direction = mover.Direction.TurnRight();
                        break;
                }
                mover.TurnState = (mover.TurnState + 1) % 3;
            }
            else
            {
                // Turn on corners
                if (!map.CanMove(mover.Position, mover.Direction))
                {
                    mover.Direction = map.CanMove(mover.Position, mover.Direction.TurnLeft())
                    ? mover.Direction.TurnLeft()
                    : mover.Direction.TurnRight();
                }
            }

            // Check for crash (only non-disabled ones)
            var collisionTarget = carts
                .Where(c => !c.Disabled)
                .Where(c => c != mover)
                .FirstOrDefault(c => c.Position == mover.Position);
            if (collisionTarget != null)
            {
                var shouldContinue = crashHandler(mover, collisionTarget);
                if (!shouldContinue)
                {
                    return;
                }
            }
        }
    }
}
