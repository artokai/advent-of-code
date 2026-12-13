using Artokai.AOC.Core;
using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D12;

[PuzzleInfo(year: 2026, day: 12, part: 1, title: "Unfathomable Workshop")]
public class PartA : SolverBase
{
    private const int UP = 1;
    private const int RIGHT = 2;
    private const int DOWN = 4;
    private const int LEFT = 8;

    private readonly int[] ALL_DIRS = [UP, RIGHT, DOWN, LEFT];

    private Dictionary<char, Room> rooms = new();
    private readonly Dictionary<string, Dictionary<int, long>> memo = new();

    public override string Solve()
    {
        rooms.Clear();
        memo.Clear();
        var parts = Input.SplitOnEmptyLines();
        for (var i = 0; i < parts.Count; i += 4)
        {
            var id = parts[i].AsSingleLine()[parts[i].AsSingleLine().IndexOf('"') + 1];
            var recusive = parts[i + 1].AsCharTable();
            var mundane = parts[i + 2].AsCharTable();
            var width = recusive.GetLength(0);
            var height = recusive.GetLength(1);
            var room = new Room(id, width, height, recusive, mundane);
            rooms.Add(id, room);
        }

        // Analyzing the input shows that we need to worry about
        // entering the room (recursive or not) from it's middle point
        //
        // So we can treat each room's entry/exit point as nodes (4) and
        // inside the room we have 6 edges left-up, up-right, right-bottom,
        // bottom-left, left-right and upd down.

        var edges = SolveEdges('T', 9);
        if (!edges.ContainsKey(LEFT | RIGHT))
            return "NO SOLUTION FOUND!";
        var shortestPath = edges[LEFT | RIGHT] - 1;
        return shortestPath.ToString();
    }

    private Dictionary<int, long> SolveEdges(char roomId, int recursionLevel)
    {
        var room = rooms[roomId];
        var cacheKey = $"{roomId}_{recursionLevel}";
        if (memo.ContainsKey(cacheKey))
        {
            return memo[cacheKey];
        }

        // Find the mundane paths when we're deep enough
        if (recursionLevel == 0)
        {
            var mundaneEdges = SolveMundaneEdges(room);
            memo[cacheKey] = mundaneEdges;
            return mundaneEdges;
        }

        var recursiveEdges = SolveRecursiveEdges(room, recursionLevel);
        memo[cacheKey] = recursiveEdges;
        return recursiveEdges;
    }

    private Dictionary<int, long> SolveMundaneEdges(Room room)
    {
        var mundane = room.Mundane;
        var w = mundane.GetLength(0);
        var h = mundane.GetLength(1);

        var edges = new Dictionary<int, long>();
        var leftDistances = BuildMundaneDistanceMap(mundane, new Vector2DInt(0, h / 2));
        var lu = leftDistances[w / 2, 0];
        if (lu > 0)
            edges.Add(LEFT + UP, lu);

        var lr = leftDistances[w - 1, h / 2];
        if (lr > 0)
            edges.Add(LEFT + RIGHT, lr);

        var ld = leftDistances[w / 2, h - 1];
        if (ld > 0)
            edges.Add(LEFT + DOWN, ld);

        var rightDistances = BuildMundaneDistanceMap(mundane, new Vector2DInt(w - 1, h / 2));
        var ru = rightDistances[w / 2, 0];
        if (ru > 0)
            edges.Add(RIGHT + UP, ru);

        var rd = rightDistances[w / 2, h - 1];
        if (rd > 0)
            edges.Add(RIGHT + DOWN, rd);

        var topDistances = BuildMundaneDistanceMap(mundane, new Vector2DInt(w / 2, 0));
        var ud = topDistances[w / 2, h - 1];
        if (ud > 0)
            edges.Add(UP + DOWN, ud);

        return edges;
    }

    private long[,] BuildMundaneDistanceMap(char[,] mundane, Vector2DInt start)
    {
        var w = mundane.GetLength(0);
        var h = mundane.GetLength(1);

        var distances = new long[w, h];
        var visited = new HashSet<Vector2DInt>();
        var q = new Queue<(Vector2DInt, long)>();

        // We add an extra step for entering the room
        // This way we don't have to add it when switching from room to another.
        // But since we start inside a room, we need to subract one step from
        // the final answer.
        q.Enqueue((start, 1L));
        while (q.Count > 0)
        {
            var (cur, steps) = q.Dequeue();

            if (visited.Contains(cur))
                continue;
            visited.Add(cur);

            if (cur.X < 0 || cur.Y < 0 || cur.X >= w || cur.Y >= h)
                continue;

            if (mundane[cur.X, cur.Y] != '.')
                continue;

            distances[cur.X, cur.Y] = steps;
            q.Enqueue((cur + Vector2DInt.Up, steps + 1));
            q.Enqueue((cur + Vector2DInt.Right, steps + 1));
            q.Enqueue((cur + Vector2DInt.Down, steps + 1));
            q.Enqueue((cur + Vector2DInt.Left, steps + 1));
        }
        return distances;
    }

    private Dictionary<int, long> SolveRecursiveEdges(Room room, int recursionLevel)
    {
        // Find shortest distances left->right
        var edges = new Dictionary<int, long>();

        var lu = FindShortestRecursivePathsLength(room, LEFT, UP, recursionLevel);
        if (lu > 0)
            edges.Add(LEFT + UP, lu);

        var lr = FindShortestRecursivePathsLength(room, LEFT, RIGHT, recursionLevel);
        if (lr > 0)
            edges.Add(LEFT + RIGHT, lr);

        var ld = FindShortestRecursivePathsLength(room, LEFT, DOWN, recursionLevel);
        if (ld > 0)
            edges.Add(LEFT + DOWN, ld);

        var ru = FindShortestRecursivePathsLength(room, RIGHT, UP, recursionLevel);
        if (ru > 0)
            edges.Add(RIGHT + UP, ru);

        var rd = FindShortestRecursivePathsLength(room, RIGHT, DOWN, recursionLevel);
        if (rd > 0)
            edges.Add(RIGHT + DOWN, rd);

        var ud = FindShortestRecursivePathsLength(room, UP, DOWN, recursionLevel);
        if (ud > 0)
            edges.Add(UP + DOWN, ud);

        return edges;
    }

    private long FindShortestRecursivePathsLength(Room room, int enterSide, int leaveSide, int recursionLevel)
    {
        if (recursionLevel <= 0)
            throw new Exception("Cannot find recursive edges on level 0.");

        var distances = new Dictionary<Node, long>();
        var w = room.Width;
        var h = room.Height;

        var start = GetBorderMiddlePos(room, enterSide);
        var end = GetBorderMiddlePos(room, leaveSide);

        // Each letter in map consist of 4 nodes (top, right, bottom, left)
        // So a node consist of letter position and the direction we entered it
        var startNode = new Node(start, enterSide);
        distances[startNode] = 0L;

        // Exit node is outside the current recurive map
        // We leave from the middle border pos to the right (and enter from left)
        var exitNode = new Node(end + GetPosDelta(leaveSide), GetOppositeSide(leaveSide));

        // Find shortest path using Dijksta
        // Priority queue, ensures that we process the shortest paths first
        var q = new PriorityQueue<Node, long>();
        q.Enqueue(startNode, 0L);

        while (q.Count > 0)
        {
            var cur = q.Dequeue();

            if (cur == exitNode)
                return distances[cur];

            // Ignore all outside positions (exit pos is checked above)
            var curPos = cur.Position;
            if (curPos.X < 0 || curPos.Y < 0 || curPos.X >= w || curPos.Y >= h)
                continue;

            var curSide = cur.Side;
            var curRoomKey = room.Recursive[curPos.X, curPos.Y];
            var curEdges = SolveEdges(curRoomKey, recursionLevel - 1);
            foreach (var targetSide in ALL_DIRS)
            {
                if (targetSide == curSide)
                    continue;

                var edgeKey = curSide | targetSide;
                if (curEdges.ContainsKey(edgeKey))
                {
                    var edgeLength = curEdges[edgeKey];
                    var targetPos = curPos + GetPosDelta(targetSide);

                    var node = new Node(targetPos, GetOppositeSide(targetSide));
                    var newDistance = distances[cur] + edgeLength;
                    var prevDistance = distances.ContainsKey(node) ? distances[node] : long.MaxValue;
                    if (newDistance < prevDistance)
                    {
                        distances[node] = newDistance;
                        q.Enqueue(node, newDistance);
                    }
                }
            }
        }

        // No path found
        return -1L;
    }

    private Vector2DInt GetBorderMiddlePos(Room room, int dir)
    {
        var w = room.Width;
        var h = room.Height;
        return dir switch
        {
            UP => new Vector2DInt(w / 2, 0),
            RIGHT => new Vector2DInt(w - 1, h / 2),
            DOWN => new Vector2DInt(w / 2, h - 1),
            LEFT => new Vector2DInt(0, h / 2),
            _ => throw new Exception("Invalid direction: {dir}")
        };
    }

    private Vector2DInt GetPosDelta(int dir)
    {
        return dir switch
        {
            UP => Vector2DInt.Up,
            RIGHT => Vector2DInt.Right,
            DOWN => Vector2DInt.Down,
            LEFT => Vector2DInt.Left,
            _ => throw new Exception("Invalid direction: {dir}")
        };
    }

    private int GetOppositeSide(int side)
    {
        return side switch
        {
            UP => DOWN,
            RIGHT => LEFT,
            DOWN => UP,
            LEFT => RIGHT,
            _ => throw new Exception("Invalid side: {side}")
        };
    }
}

public record Room(char Id, int Width, int Height, char[,] Recursive, char[,] Mundane);

public readonly record struct Node(Vector2DInt Position, int Side);
