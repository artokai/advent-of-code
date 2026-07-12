using System.Text;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D14;

[PuzzleInfo(year: 2018, day: 14, part: 1, title: "Chocolate Charts")]
public partial class PartA : SolverBase
{
    public override string Solve()
    {
        var recipesToCreate = int.Parse(Input.AsSingleLine());
        var recipes = new List<byte>(recipesToCreate + 10) { 3, 7 };
        var elfOneIndex = 0;
        var elfTwoIndex = 1;

        while (recipes.Count < recipesToCreate + 10)
        {
            var totalScore = recipes[elfOneIndex] + recipes[elfTwoIndex];
            if (totalScore >= 10)
            {
                recipes.Add(1);
            }

            recipes.Add((byte)(totalScore % 10));
            elfOneIndex = (elfOneIndex + recipes[elfOneIndex] + 1) % recipes.Count;
            elfTwoIndex = (elfTwoIndex + recipes[elfTwoIndex] + 1) % recipes.Count;
        }

        var sb = new StringBuilder();
        for (var i = recipesToCreate; i < recipesToCreate + 10; i++)
        {
            sb.Append(recipes[i]);
        }
        return sb.ToString();
    }
}
