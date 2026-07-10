using System.Security.AccessControl;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D11;

[PuzzleInfo(year: 2018, day: 11, part: 2, title: "Chronal Charge")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        var gridSize = 300;
        var serialNumber = int.Parse(Input.AsSingleLine());
        var grid = GridFactory.Create(gridSize, serialNumber);

        var resultX = 0;
        var resultY = 0;
        var resultSize = 0;
        var resultSum = int.MinValue;
        for (var y = 0; y < gridSize - 1; y++)
        {
            for (var x = 0; x < gridSize - 1; x++)
            {
                var maxSquareSize = Math.Min(
                    gridSize - x,
                    gridSize - y
                );

                var current = grid[y * gridSize + x];
                for (var size = 2; size <= maxSquareSize; size++)
                {
                    var rightX = x + size - 1;
                    var bottomY = y + size - 1;
                    for (var i = 0; i < size; i++)
                    {
                        current += grid[(y + i) * gridSize + rightX];
                        current += grid[bottomY * gridSize + x + i];
                    }

                    if (current > resultSum)
                    {
                        resultSum = current;
                        resultX = x;
                        resultY = y;
                        resultSize = size;
                    }
                }
            }
        }

        return $"{resultX + 1},{resultY + 1},{resultSize}";
    }
}
