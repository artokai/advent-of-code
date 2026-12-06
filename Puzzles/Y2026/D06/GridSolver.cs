using Artokai.AOC.Core.Geometry;

namespace Artokai.AOC.Puzzles.Y2026.D06;

public class GridSolver
{
    public int[]? Solve(Dictionary<int, HashSet<int>> nodes)
    {
        // All nodes have either 2, 3 or 4 connections.
        // Choose the smallest id as out top-left corner
        var corners = nodes
            .Where(kvp => kvp.Value.Count == 2)
            .Select(kvp => kvp.Key)
            .ToList();
        var edgesNodes = nodes
            .Where(kvp => kvp.Value.Count == 3)
            .Select(kvp => kvp.Key)
            .ToList();
        var internalNodes = nodes
            .Where(kvp => kvp.Value.Count == 4)
            .Select(kvp => kvp.Key)
            .ToList();
        var minCorner = corners.Min(c => c);
        var otherCorners = corners.Where(c => c != minCorner).ToList();

        // The grid is a square, initialize it with the possibilities
        var size = Convert.ToInt32(Math.Sqrt(nodes.Keys.Count));
        var grid = new HashSet<int>[size * size];
        grid[0] = [minCorner];
        for (var i = 1; i < grid.Length; i++)
        {
            var coord = GetCoord(i, size);
            if ((coord.X == 0 || coord.X == size - 1) && (coord.Y == 0 || coord.Y == size - 1))
            {
                grid[i] = [.. otherCorners];
            }
            else if (coord.X > 0 && coord.X < size - 1 && coord.Y > 0 && coord.Y < size - 1)
            {
                grid[i] = [.. internalNodes];
            }
            else
            {
                grid[i] = [.. edgesNodes];
            }
        }

        // Try to solve it
        if (!TrySolve(grid, nodes, size))
            return null;

        // Solution found -> return as simple int array
        return grid.Select(cell => cell.Single()).ToArray();
    }

    private bool TrySolve(HashSet<int>[] grid, Dictionary<int, HashSet<int>> nodes, int size)
    {
        if (!Propagate(grid, nodes, size))
            return false;

        // Find the index of the cell that has smallest number of possibilities
        var index = Enumerable.Range(0, grid.Length)
            .Where(i => grid[i].Count > 1)
            .OrderBy(i => grid[i].Count)
            .FirstOrDefault(-1);

        // All cells have a single solution!
        if (index == -1)
            return true;

        // Try all possibilities in the cell with fewest options using recursion
        foreach (var candidate in grid[index])
        {
            var branch = grid.Select(options => new HashSet<int>(options)).ToArray();
            branch[index] = [candidate];
            if (TrySolve(branch, nodes, size))
            {
                // If we found a solution -> use the solved grid
                Array.Copy(branch, grid, grid.Length);
                return true;
            }
        }

        return false;
    }

    private bool Propagate(HashSet<int>[] grid, Dictionary<int, HashSet<int>> nodes, int size)
    {
        // Begin with checking all the cells in the grid
        var queue = new Queue<int>(Enumerable.Range(0, grid.Length));
        var queued = Enumerable.Repeat(true, grid.Length).ToArray();

        void Enqueue(int index)
        {
            // Skip if the node is already queued
            if (queued[index])
                return;

            queue.Enqueue(index);
            queued[index] = true;
        }

        while (queue.Count > 0)
        {
            var i = queue.Dequeue();
            queued[i] = false;
            var changedCells = new HashSet<int>();

            // If any node contains 0 options, this is not a valid solution
            if (grid[i].Count == 0)
                return false;

            // Keep a candidate only if every neighbouring cell has at least one option connected to it.
            foreach (var neighbour in GetNeighbourIndexes(i, size))
            {
                var neighbourOptions = grid[neighbour];
                var removedCount = grid[i].RemoveWhere(node =>
                {
                    var connectedNodes = nodes[node];
                    var canConnectToCurrentNeighbour = neighbourOptions.Overlaps(connectedNodes);
                    return !canConnectToCurrentNeighbour;
                });

                if (removedCount > 0)
                    changedCells.Add(i);
            }

            // If the number of options for a cell is 1, it cannot appear anywher else
            if (grid[i].Count == 1)
            {
                var nodeId = grid[i].Single();
                for (var j = 0; j < grid.Length; j++)
                {
                    if (j == i) continue;
                    if (grid[j].Remove(nodeId))
                    {
                        changedCells.Add(j);
                        Enqueue(j);
                    }
                }
            }

            // Queue neighbours of all cells whose options changed.
            var neighboursToCheck = changedCells.SelectMany(cell => GetNeighbourIndexes(cell, size)).ToHashSet();
            foreach (var neighbour in neighboursToCheck)
            {
                Enqueue(neighbour);

            }
        }

        return true;
    }

    private IEnumerable<int> GetNeighbourIndexes(int index, int size)
    {
        var coord = GetCoord(index, size);
        if (coord.X > 0)
            yield return index - 1;
        if (coord.X < size - 1)
            yield return index + 1;
        if (coord.Y > 0)
            yield return index - size;
        if (coord.Y < size - 1)
            yield return index + size;
    }

    private Vector2DInt GetCoord(int index, int size)
    {
        return new Vector2DInt(index % size, index / size);
    }
}
