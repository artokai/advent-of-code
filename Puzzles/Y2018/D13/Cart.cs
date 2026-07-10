using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2018.D13;

public class Cart
{
    public Vector2DInt Position;
    public Vector2DInt Direction;

    public bool Disabled;

    public int TurnState = 0;
    public Cart(int x, int y, Vector2DInt dir)
    {
        Position = new Vector2DInt(x, y);
        Direction = dir;
        TurnState = 0;
        Disabled = false;
    }
}
