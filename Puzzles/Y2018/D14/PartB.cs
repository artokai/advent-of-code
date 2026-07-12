using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2018.D14;

[PuzzleInfo(year: 2018, day: 14, part: 2, title: "Chocolate Charts")]
public class PartB : SolverBase
{
    public override string Solve()
    {
        var input = Input.AsSingleLine();
        var target = input.Select(c => (byte)(c - '0')).ToArray();
        var currentTargetIndex = 0;

        var recipes = new List<byte>(25_000_000) { 3, 7 };
        var elfOneIndex = 0;
        var elfTwoIndex = 1;

        while (true)
        {
            var elfOneScore = recipes[elfOneIndex];
            var elfTwoScore = recipes[elfTwoIndex];
            var totalScore = elfOneScore + elfTwoScore;

            if (totalScore > 9)
            {
                recipes.Add(1);
                currentTargetIndex = target[currentTargetIndex] == 1 ? currentTargetIndex + 1 : 0;
                if (currentTargetIndex == target.Length)
                {
                    return (recipes.Count - target.Length).ToString();
                }
            }

            var onesScore = (byte)(totalScore % 10);
            recipes.Add(onesScore);
            currentTargetIndex = target[currentTargetIndex] == onesScore ? currentTargetIndex + 1 : 0;
            if (currentTargetIndex == target.Length)
            {
                return (recipes.Count - target.Length).ToString();
            }

            elfOneIndex = (elfOneIndex + elfOneScore + 1) % recipes.Count;
            elfTwoIndex = (elfTwoIndex + elfTwoScore + 1) % recipes.Count;
        }
    }
}
