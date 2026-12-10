using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D10;

public static class CharMapExtensions
{
    public static IEnumerable<Vector2DInt> LocateAndSwap(this char[,] map, char needle, char replacement)
    {
        // Scan from left to right since the maps are split in columns
        var width = map.GetLength(0);
        var height = map.GetLength(1);
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                if (map[x, y] == needle)
                {
                    map[x, y] = replacement;
                    yield return new Vector2DInt(x, y);
                }
            }
        }
    }
}
