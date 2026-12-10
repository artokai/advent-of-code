using Artokai.AOC.Core;
using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D10;

[PuzzleInfo(year: 2026, day: 10, part: 1, title: "Icy Expanse")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var maps = Input
            .SplitOnEmptyLines()
            .Select(part => part.AsCharTable());
        var result = maps.Aggregate(1L, (acc, cur) => acc * SolveMap(cur));
        return result.ToString();
    }

    public long SolveMap(char[,] charMap)
    {
        var robots = charMap.LocateAndSwap('@', '.').ToList();
        var shelters = charMap.LocateAndSwap('S', '.').ToList();
        var map = ConvertToIntMap(charMap);
        Vector2DInt[] directions = [Vector2DInt.Up, Vector2DInt.Right, Vector2DInt.Down, Vector2DInt.Left];

        var steps = 0L;
        foreach (var robot in robots)
        {
            var q = new Queue<Vector2DInt>();
            map[robot.X, robot.Y] = 0;
            q.Enqueue(robot);

            while (q.Count > 0)
            {
                var cur = q.Dequeue();
                if (shelters.Any(s => s == cur))
                {
                    steps += map[cur.X, cur.Y];
                    break;
                }

                foreach (var dir in directions)
                {
                    var next = cur + dir;
                    if (map[next.X, next.Y] == 0)
                    {
                        map[next.X, next.Y] = map[cur.X, cur.Y] + 1;
                        q.Enqueue(next);
                    }
                }
            }
        }
        return steps;
    }

    private static int[,] ConvertToIntMap(char[,] charMap)
    {
        var width = charMap.GetLength(0);
        var height = charMap.GetLength(1);
        var intMap = new int[width, height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                intMap[x, y] = (charMap[x, y] == '.') ? 0 : -1;
            }
        }
        return intMap;
    }
}

