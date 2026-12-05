using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D05;

[PuzzleInfo(year: 2026, day: 5, part: 2, title: "Rhythmic Factory")]
public class PartB : SolverBase
{
    private HashSet<int> _seen = new HashSet<int>();
    private IReadOnlyList<Button> _buttons = new List<Button>();


    public override string Solve()
    {
        _seen = new HashSet<int>();
        _buttons = InputParser.ParseInput(Input);
        AddReachableResults(0);
        var sum = _seen.Aggregate((acc, n) => acc + n);
        return sum.ToString();
    }

    private void AddReachableResults(int value)
    {
        var hasBeenSeen = _seen.Contains(value);
        if (!hasBeenSeen)
        {
            _seen.Add(value);
        }

        if (hasBeenSeen)
        {
            return;
        }

        foreach (var btn in _buttons)
        {
            var newValue = btn.Press(value);
            if (newValue < 10_000)
            {
                AddReachableResults(newValue);
            }
        }
    }
}
