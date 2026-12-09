using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D09;

public class GridSolver
{
    private int _width;
    private int _height;

    public Map? Solve(Map map, bool allowUnknowns)
    {
        _width = map.Width;
        _height = map.Height;

        // Convert to collapsible map
        var grid = map.cells.Select<char, HashSet<char>>(c => c switch
        {
            '.' => ['|', '-', 'F', '7', 'L', 'J'],
            _ => [c]
        }).ToArray();

        var undoLayer = new Dictionary<int, char[]>();
        var solvedGrid = SolveGrid(grid, undoLayer, allowUnknowns);
        return solvedGrid == null
            ? null
            : new Map(solvedGrid, _width, _height);
    }

    private char[]? SolveGrid(HashSet<char>[] grid, Dictionary<int, char[]> undoLayer, bool allowUnknowns, List<int>? cellsToPropagate = null)
    {
        // If caller did not pass us the indexes to check, we need to check them all.
        if (cellsToPropagate == null)
            cellsToPropagate = Enumerable.Range(0, grid.Length).ToList();

        // Propagate our rules to the grid
        // - Keep track of original values in the undoLayer
        //   Copying the grid for each branch takes long time, restoring original values is faster
        var valid = Propagate(grid, undoLayer, cellsToPropagate);
        if (!valid)
        {
            RestoreUndo(grid, undoLayer);
            return null;
        }

        // Find the index of a cell that has smallest number of possibilities
        var index = Enumerable.Range(0, grid.Length)
            .Where(i => grid[i].Count > 1)
            .OrderBy(i => grid[i].Count)
            .FirstOrDefault(-1);

        // All cells have a single solution!
        var solutionFound = index < 0;
        if (solutionFound || allowUnknowns)
        {
            return [.. grid.Select(l => l.Count == 1 ? l.First() : '.')];
        }

        // Try all possibilities in the cell with fewest options using recursion
        foreach (var candidate in grid[index])
        {
            var branchUndoLayer = new Dictionary<int, char[]>();
            branchUndoLayer.Add(index, [.. grid[index]]);
            grid[index] = [candidate];
            var branchSolution = SolveGrid(grid, branchUndoLayer, allowUnknowns, [index, .. GetNeighbourIndexes(index)]);
            if (branchSolution != null)
            {
                return branchSolution;
            }

            // Undo this branch since solution was not found there
            RestoreUndo(grid, branchUndoLayer);
        }

        // No solution found, undo and return
        RestoreUndo(grid, undoLayer);
        return null;
    }

    private void RestoreUndo(HashSet<char>[] grid, Dictionary<int, char[]> undoLayer)
    {
        foreach (var (i, candidates) in undoLayer)
        {
            grid[i] = [.. candidates];
        }
    }

    private bool Propagate(HashSet<char>[] grid, Dictionary<int, char[]> undo, List<int> initialCellsToCheck)
    {
        var q = new Queue<int>(initialCellsToCheck);
        var queued = new bool[grid.Length];
        foreach (var index in q)
            queued[index] = true;
        var requiredLoopLength = grid.Count(options => !options.Contains('#'));

        while (q.Count > 0)
        {
            //var changed = new HashSet<int>();
            var idx = q.Dequeue();
            queued[idx] = false;

            var startCount = grid[idx].Count;
            char[] originalCandidates = undo.TryGetValue(idx, out var savedCandidates)
                ? savedCandidates
                : [.. grid[idx]];

            // If this cells has no options left, this is an invalid solution
            if (startCount <= 0)
                return false;

            var coord = GetCoord(idx);

            var topCoord = new Vector2DInt(coord.X, coord.Y - 1);
            var top = GetAt(grid, topCoord);
            var topC = GetCollapsed(top);

            var rightCoord = new Vector2DInt(coord.X + 1, coord.Y);
            var right = GetAt(grid, rightCoord);
            var rightC = GetCollapsed(right);

            var bottomCoord = new Vector2DInt(coord.X, coord.Y + 1);
            var bottom = GetAt(grid, bottomCoord);
            var bottomC = GetCollapsed(bottom);

            var leftCoord = new Vector2DInt(coord.X - 1, coord.Y);
            var left = GetAt(grid, leftCoord);
            var leftC = GetCollapsed(left);

            // Neighbours cannot connect to us
            if (!HasDown(top)) { grid[idx].IntersectWith(['#', '-', 'F', '7']); }
            if (!HasLeft(right)) { grid[idx].IntersectWith(['#', '|', '7', 'J']); }
            if (!HasUp(bottom)) { grid[idx].IntersectWith(['#', '-', 'L', 'J']); }
            if (!HasRight(left)) { grid[idx].IntersectWith(['#', '|', 'F', 'L']); }

            // Neighbours must connect to us
            if (HasOnlyDown(top)) { grid[idx].IntersectWith(['|', 'L', 'J']); }
            if (HasOnlyLeft(right)) { grid[idx].IntersectWith(['-', 'L', 'F']); }
            if (HasOnlyUp(bottom)) { grid[idx].IntersectWith(['|', 'F', '7']); }
            if (HasOnlyRight(left)) { grid[idx].IntersectWith(['-', 'J', '7']); }

            // Remove all candidates that would cause a circuit to close too early
            foreach (var candidate in grid[idx].Where(c => c != '#').ToArray())
            {
                var loopLength = GetLoopLength(grid, coord, candidate);
                if (loopLength > 0 && loopLength < requiredLoopLength)
                {
                    grid[idx].Remove(candidate);
                }
            }

            // Did our cell change?
            var endCount = grid[idx].Count;
            var changed = endCount != startCount;
            if (changed)
            {
                undo[idx] = originalCandidates;
            }

            // If current cell became empty -> Invalid solution
            if (endCount <= 0)
                return false;

            // Change occurred -> queue neighbour check
            if (changed)
            {
                var unqueuedNeighbours = new[] { topCoord, rightCoord, bottomCoord, leftCoord }
                    .Where(coord => !IsOutside(coord))
                    .Select(coord => GetIndex(coord))
                    .Where(idx => !queued[idx]);
                foreach (var i in unqueuedNeighbours)
                {
                    queued[i] = true;
                    q.Enqueue(i);
                }
            }
        }

        return true;
    }

    private int GetLoopLength(HashSet<char>[] grid, Vector2DInt start, char candidate)
    {
        var (first, _) = GetConnections(candidate);
        var previous = start;
        var current = start + first;
        var loopLength = 1;
        var visited = new HashSet<Vector2DInt>();

        while (current != start)
        {
            if (IsOutside(current))
                return -1;

            // Loop closed before we reached start
            if (!visited.Add(current))
                return -1;

            // If node in path is not collapsed we cannot calculate the path length
            var options = grid[GetIndex(current)];
            if (options.Count != 1 || options.Contains('#'))
                return -1;

            var (a, b) = GetConnections(options.First());
            var nextA = current + a;
            var nextB = current + b;
            if (nextA != previous && nextB != previous)
            {
                // Next cell has still an invalid state
                // We point to it, but it does not point to us
                return -1;
            }
            var next = nextA == previous ? nextB : nextA;

            // Move to next cell
            previous = current;
            current = next;
            loopLength++;
        }

        return loopLength;
    }

    private static (Vector2DInt, Vector2DInt) GetConnections(char tile) => tile switch
    {
        '|' => (Vector2DInt.Up, Vector2DInt.Down),
        '-' => (Vector2DInt.Left, Vector2DInt.Right),
        'F' => (Vector2DInt.Down, Vector2DInt.Right),
        '7' => (Vector2DInt.Down, Vector2DInt.Left),
        'L' => (Vector2DInt.Up, Vector2DInt.Right),
        'J' => (Vector2DInt.Up, Vector2DInt.Left),
        _ => throw new InvalidOperationException($"Unknown trace tile: {tile}")
    };

    private char GetCollapsed(HashSet<char> options) => options.Count == 1 ? options.First() : '\0';

    private bool HasLeft(HashSet<char> options) => options.Overlaps(['-', '7', 'J']);

    private bool HasRight(HashSet<char> options) => options.Overlaps(['-', 'F', 'L']);

    private bool HasUp(HashSet<char> options) => options.Overlaps(['|', 'L', 'J']);

    private bool HasDown(HashSet<char> options) => options.Overlaps(['|', 'F', '7']);

    private bool HasOnlyLeft(HashSet<char> options) => options.Count > 0 && options.All(c => c is '-' or '7' or 'J');

    private bool HasOnlyRight(HashSet<char> options) => options.Count > 0 && options.All(c => c is '-' or 'F' or 'L');

    private bool HasOnlyUp(HashSet<char> options) => options.Count > 0 && options.All(c => c is '|' or 'L' or 'J');

    private bool HasOnlyDown(HashSet<char> options) => options.Count > 0 && options.All(c => c is '|' or 'F' or '7');

    private List<int> GetNeighbourIndexes(int index)
    {
        var coord = GetCoord(index);
        var neighbours = new List<int>();
        if (coord.Y > 0) neighbours.Add(index - _width);
        if (coord.X < _width - 1) neighbours.Add(index + 1);
        if (coord.Y < _height - 1) neighbours.Add(index + _width);
        if (coord.X > 0) neighbours.Add(index - 1);
        return neighbours;
    }

    private Vector2DInt GetCoord(int index) => new Vector2DInt(index % _width, index / _width);

    private int GetIndex(Vector2DInt coord) => coord.Y * _width + coord.X;

    private bool IsOutside(Vector2DInt coord) => coord.Y < 0 || coord.X < 0 || coord.Y >= _height || coord.X >= _width;

    private HashSet<char> GetAt(HashSet<char>[] grid, Vector2DInt coord) => IsOutside(coord) ? ['#'] : grid[GetIndex(coord)];

}