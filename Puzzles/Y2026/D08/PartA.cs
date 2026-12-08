using System.Text;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D08;

[PuzzleInfo(year: 2026, day: 8, part: 1, title: "Word Pass")]
public class PartA : SolverBase
{
    public override string Solve()
    {
        var lines = Input.AsLines();
        var seed = lines[0].Split(" ")[1].Trim();
        var passwordStartPos = int.Parse(lines[1].Split(" ")[2].Trim()) - 1;
        var passwordLength = int.Parse(lines[2].Split(" ")[2].Trim());

        var n = 1;
        var minLength = passwordStartPos + passwordLength;
        var generated = seed;
        while (generated.Length < minLength)
        {
            generated += new string(generated.Substring(n - 1, n).Reverse().ToArray());
            n++;
        }

        return generated.Substring(passwordStartPos, passwordLength);
    }
}
