using System.Dynamic;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D05;

[PuzzleInfo(year: 2026, day: 5, part: 1, title: "Rhythmic Factory")]
public class PartA : SolverBase
{
    private HashSet<int> _seen = new HashSet<int>();
    private IReadOnlyList<Button> _buttons = new List<Button>();

    public override string Solve()
    {
        _seen = new HashSet<int>();
        _buttons = InputParser.ParseInput(Input);
        AddReachableResults(0, 3);
        var sum = _seen.Aggregate((acc, n) => acc + n);
        return sum.ToString();
    }

    private void AddReachableResults(int value, int maxPresses)
    {
        var hasBeenSeen = _seen.Contains(value);
        if (!hasBeenSeen)
        {
            _seen.Add(value);
        }

        if (maxPresses <= 0)
        {
            return;
        }

        foreach (var btn in _buttons)
        {
            var newValue = btn.Press(value);
            AddReachableResults(newValue, maxPresses - 1);
        }
    }
}
