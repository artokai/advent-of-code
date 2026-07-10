using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2018.D13;

public class Map
{
    public readonly int Up = 1;
    public readonly int Left = 2;
    public readonly int Down = 4;
    public readonly int Right = 8;
    public readonly int Intersection = 16;

    public int Width { get; }
    public int Height { get; }
    public int[] Grid { get; }

    public int Get(int x, int y)
    {
        return (x < 0 || x >= Width || y < 0 || y >= Height)
        ? 0
        : Grid[y * Width + x];
    }

    public bool CanMove(int x, int y, int direction)
    {
        var data = Get(x, y);
        return (data & direction) > 0;
    }

    public bool CanMove(Vector2DInt position, Vector2DInt direction)
    {
        return CanMove(position.X, position.Y, direction);
    }

    public bool CanMove(int x, int y, Vector2DInt direction)
    {
        if (direction == Vector2DInt.Up)
            return CanMove(x, y, Up);
        if (direction == Vector2DInt.Right)
            return CanMove(x, y, Right);
        if (direction == Vector2DInt.Down)
            return CanMove(x, y, Down);
        return CanMove(x, y, Left);
    }

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
        Grid = new int[width * height];
    }
}
