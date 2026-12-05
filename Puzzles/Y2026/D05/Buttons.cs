namespace Artokai.AOC.Puzzles.Y2026.D05;

public class Button
{
    private readonly Func<int, int> handlePress;

    public Button(string input)
    {
        handlePress = ParseDefinition(input);
    }

    public int Press(int value) => handlePress(value);

    private static Func<int, int> ParseDefinition(string input)
    {
        input = input[1..^1];

        if (input == "oct")
            return value => int.Parse(Convert.ToString(value, 8));

        if (input == "bksp")
            return value => value / 10;

        if (input.StartsWith("*"))
        {
            var factor = int.Parse(input[1..]);
            return value => value * factor;
        }

        if (input.StartsWith("/"))
        {
            var divisor = int.Parse(input[1..]);
            return value => value / divisor;
        }

        var arrowPos = input.IndexOf("->");
        if (arrowPos >= 0)
        {
            var from = input[..arrowPos];
            var to = input[(arrowPos + 2)..];
            return value => int.Parse(value.ToString().Replace(from, to));
        }

        var buttonValue = int.Parse(input);
        return value => value * 10 + buttonValue;
    }

}
