using Artokai.AOC.Core.Geometry;
using Artokai.AOC.Core.Input;

namespace Artokai.AOC.Puzzles.Y2018.D13;

public static class InputParser
{
    public static (Map map, List<Cart> carts) Parse(PuzzleInput input)
    {
        var lines = input.AsLines();
        var map = new Map(lines[0].Length, lines.Count);
        var carts = new List<Cart>();
        for (var y = 0; y < map.Height; y++)
        {
            var line = lines[y];
            for (var x = 0; x < map.Width; x++)
            {
                var index = y * map.Width + x;
                var c = line[x];
                switch (c)
                {
                    case '-':
                        map.Grid[index] = map.Left + map.Right;
                        break;
                    case '<':
                        map.Grid[index] = map.Left + map.Right;
                        carts.Add(new Cart(x, y, Vector2DInt.Left));
                        break;
                    case '>':
                        map.Grid[index] = map.Left + map.Right;
                        carts.Add(new Cart(x, y, Vector2DInt.Right));
                        break;
                    case '|':
                        map.Grid[index] = map.Up + map.Down;
                        break;
                    case '^':
                        map.Grid[index] = map.Up + map.Down;
                        carts.Add(new Cart(x, y, Vector2DInt.Up));
                        break;
                    case 'v':
                        map.Grid[index] = map.Up + map.Down;
                        carts.Add(new Cart(x, y, Vector2DInt.Down));
                        break;
                    case '/':
                        map.Grid[index] = map.CanMove(x, y - 1, map.Down)
                            ? map.Up + map.Left
                            : map.Right + map.Down;
                        break;
                    case '\\':
                        map.Grid[index] = map.CanMove(x, y - 1, map.Down)
                             ? map.Up + map.Right
                             : map.Left + map.Down;
                        break;
                    case '+':
                        map.Grid[index] = map.Up + map.Right + map.Down + map.Left + map.Intersection;
                        break;
                    default:
                        map.Grid[index] = 0;
                        break;
                }
            }
        }

        return (map, carts);
    }
}
