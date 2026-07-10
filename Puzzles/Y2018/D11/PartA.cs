using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D11;

[PuzzleInfo(year: 2018, day: 11, part: 1, title: "Chronal Charge")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var gridSize = 300;
        var serialNumber = int.Parse(Input.AsSingleLine());
        var grid = GridFactory.Create(gridSize, serialNumber);

        var resultX = 0;
        var resultY = 0;
        var resultSum = int.MinValue;
        for (var y = 0; y < gridSize - 2; y++)
        {
            for (var x = 0; x < gridSize - 2; x++)
            {
                var current =
                    grid[y * gridSize + x] +
                    grid[y * gridSize + x + 1] +
                    grid[y * gridSize + x + 2] +
                    grid[(y + 1) * gridSize + x] +
                    grid[(y + 1) * gridSize + x + 1] +
                    grid[(y + 1) * gridSize + x + 2] +
                    grid[(y + 2) * gridSize + x] +
                    grid[(y + 2) * gridSize + x + 1] +
                    grid[(y + 2) * gridSize + x + 2];

                if (current > resultSum)
                {
                    resultSum = current;
                    resultX = x;
                    resultY = y;
                }
            }
        }

        return $"{resultX + 1},{resultY + 1}";
    }
}
