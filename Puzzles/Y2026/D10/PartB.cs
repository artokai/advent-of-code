using Artokai.AOC.Core;
using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D10;

[PuzzleInfo(year: 2026, day: 10, part: 2, title: "Icy Expanse")]
public class PartB : SolverBase
{
    private Vector2DInt[] _directions = [Vector2DInt.Up, Vector2DInt.Right, Vector2DInt.Down, Vector2DInt.Left];

    public override string Solve()
    {
        var maps = Input
            .SplitOnEmptyLines()
            .Select(part => part.AsCharTable());
        var result = maps.Aggregate(1L, (acc, cur) => acc * SolveMap(cur));
        return result.ToString();
    }

    public long SolveMap(char[,] map)
    {
        var robots = map.LocateAndSwap('@', '.').ToList();
        var shelters = map.LocateAndSwap('S', '.').ToList();
        var goalKey = shelters.Aggregate("", (acc, cur) => acc += $"({cur.X},{cur.Y})");
        var distanceMap = CreateDistanceMap(map, shelters);

        // A*: Use priority queue with heuristic as priority
        // Steps taken so far + an estimate that never exceeds the actual remaining steps
        var q = new PriorityQueue<State, int>();

        var startState = new State(0, robots);
        var startStateKey = startState.GetKey();
        var bestStepsSoFar = new Dictionary<string, int> { { startStateKey, 0 } };
        q.Enqueue(startState, GetMinStepsToShelter(robots, distanceMap));

        while (q.Count > 0)
        {
            var current = q.Dequeue();
            var currentKey = current.GetKey();

            // Check if we already know a shorter path here
            if (current.steps > bestStepsSoFar[currentKey])
                continue;

            // Did we reach our goal?
            if (currentKey == goalKey)
            {
                return current.steps;
            }

            // Branch to all four directions
            foreach (var dir in _directions)
            {
                var nextRobots = current.robots
                    .Select(r => (cur: r, next: r + dir))
                    .Select(pair => map[pair.next.X, pair.next.Y] == '.' ? pair.next : pair.cur)
                    .ToList();
                var nextState = new State(current.steps + 1, nextRobots);
                var nextStateKey = nextState.GetKey();

                // We found a new location or our current route is better than the previous one
                if (!bestStepsSoFar.ContainsKey(nextStateKey) || bestStepsSoFar[nextStateKey] > nextState.steps)
                {
                    bestStepsSoFar[nextStateKey] = nextState.steps;
                    q.Enqueue(nextState, nextState.steps + GetMinStepsToShelter(nextRobots, distanceMap));
                }
            }
        }
        throw new Exception("Solution not found!");
    }

    private int[,] CreateDistanceMap(char[,] map, List<Vector2DInt> shelters)
    {
        var width = map.GetLength(0);
        var height = map.GetLength(1);
        var distanceMap = new int[width, height];
        for (var x = 0; x < width; x++)
            for (var y = 0; y < height; y++)
                distanceMap[x, y] = -1;

        var q = new Queue<Vector2DInt>();
        foreach (var shelter in shelters)
        {
            distanceMap[shelter.X, shelter.Y] = 0;
            q.Enqueue(shelter);
        }

        while (q.Count > 0)
        {
            var current = q.Dequeue();
            foreach (var dir in _directions)
            {
                var next = current + dir;
                if (map[next.X, next.Y] == '#' || distanceMap[next.X, next.Y] >= 0)
                    continue;

                distanceMap[next.X, next.Y] = distanceMap[current.X, current.Y] + 1;
                q.Enqueue(next);
            }
        }
        return distanceMap;
    }

    private static int GetMinStepsToShelter(List<Vector2DInt> robots, int[,] distances)
    {
        // Minimum possible steps to get all robots to reach the shelter
        // is the steps needed to move the furthest robot to goal.
        return robots.Max(robot => distances[robot.X, robot.Y]);
    }
}

public readonly record struct State(int steps, List<Vector2DInt> robots)
{
    public string GetKey() => robots.Aggregate("", (acc, cur) => acc += $"({cur.X},{cur.Y})");
}