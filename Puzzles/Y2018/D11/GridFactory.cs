namespace Artokai.AOC.Puzzles.Y2018.D11;

public static class GridFactory
{
    public static int[] Create(int gridSize, int serialNumber)
    {
        var grid = new int[gridSize * gridSize];
        for (var y = 0; y < gridSize; y++)
        {
            for (var x = 0; x < gridSize; x++)
            {
                var rackId = x + 1 + 10;
                var start = rackId * (y + 1);
                var increased = start + serialNumber;
                var multiplied = increased * rackId;
                var capped = multiplied % 1_000 / 100;
                var power = capped - 5;
                grid[y * gridSize + x] = power;

            }
        }
        return grid;
    }
}