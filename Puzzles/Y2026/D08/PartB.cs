using System.Text;
using Artokai.AOC.Core;

namespace Artokai.AOC.Puzzles.Y2026.D08;

[PuzzleInfo(year: 2026, day: 8, part: 2, title: "Word Pass")]
public class PartB : SolverBase
{
    private Dictionary<long, char> _memo = new();

    public override string Solve()
    {
        var lines = Input.AsLines();
        var seed = lines[0].Split(" ")[1].Trim();
        var passwordStartPos = 100_000_000_000_000 + int.Parse(lines[1].Split(" ")[2].Trim()) - 1;
        var passwordLength = int.Parse(lines[2].Split(" ")[2].Trim());

        _memo.Clear();
        var sb = new StringBuilder();
        for (var i = 0; i < passwordLength; i++)
        {
            var c = GetCharAt(seed, passwordStartPos + i);
            sb.Append(c);
        }

        return sb.ToString();
    }

    private char GetCharAt(string seed, long pos)
    {
        if (_memo.ContainsKey(pos))
            return _memo[pos];

        if (pos < seed.Length)
        {
            _memo[pos] = seed[(int)pos];
            return _memo[pos];
        }

        // Find out which block (N) generated the wanted character
        // SEED122333444455555
        // n + (n-1) + (n-2) + ... + 2 + 1 => n * (n + 1) / 2
        var seedlessPosition = pos - seed.Length;
        var n = 1L;
        while (n * (n + 1) / 2 <= seedlessPosition)
            n++;
        var blockStartPos = n * (n - 1) / 2;

        // Location inside the block
        var positionInBlock = seedlessPosition - blockStartPos;

        // Find out which letter was the source for it
        // - Characters in block n, are copied from position n-1 onwards
        //
        // 01234567890123456789
        //      1  333    55555
        // ABCDEacbedccaedebcae
        //       22   4444
        //
        var sourceStartPos = n - 1;
        var sourceLength = n;
        var sourceEndPos = sourceStartPos + sourceLength - 1;

        // Copied blocks are reversed, so get the position from the end
        var sourceCharPos = sourceEndPos - positionInBlock;

        // Recursively work our way to the seed
        var c = GetCharAt(seed, sourceCharPos);
        _memo[pos] = c;
        return c;
    }
}
