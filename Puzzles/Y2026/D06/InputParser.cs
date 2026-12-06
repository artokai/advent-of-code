using Artokai.AOC.Core.Input;

namespace Artokai.AOC.Puzzles.Y2026.D06;

public static class InputParser
{
    public static Dictionary<int, HashSet<int>> Parse(PuzzleInput input)
    {
        var nodes = new Dictionary<int, HashSet<int>>();

        var lines = input.AsLines();
        foreach (var line in lines)
        {
            var parts = line.Split("-", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var nodeId = int.Parse(parts[0]);
            var connections = parts[1]
                .Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.Parse(s))
                .ToList();

            if (!nodes.ContainsKey(nodeId))
                nodes.Add(nodeId, new HashSet<int>());

            foreach (var otherId in connections)
            {
                if (!nodes.ContainsKey(otherId))
                    nodes.Add(otherId, new HashSet<int>());
                nodes[nodeId].Add(otherId);
                nodes[otherId].Add(nodeId);
            }
        }

        return nodes;
    }
}
