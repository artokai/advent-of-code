namespace Artokai.AOC.Puzzles.Y2026.D04;

public static class Solver
{
    public static int FindPatternLength(string line)
    {
        for (var patternLength = 1; patternLength <= line.Length; patternLength++)
        {
            var patternWithWildcards = FindWildcardPatternOfLength(line, patternLength);
            if (patternWithWildcards != null) return patternLength;
        }

        throw new InvalidOperationException($"No pattern found for line '{line}'!");
    }


    // A wildcard pattern uses '?' for positions where any character is allowed.
    // For example any pattern matching "r??g" is a shortest solution for input "r??gr??g"
    public static string? FindWildcardPatternOfLength(string line, int patternLength)
    {
        var pattern = new char[patternLength];
        Array.Fill(pattern, '?');

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];

            // If input string has ? our pattern does not need to match it
            if (c == '?')
            {
                continue;
            }

            // Check if our pattern matches the input string at current position
            var patternPos = i % patternLength;
            if (pattern[patternPos] != '?' && pattern[patternPos] != c)
            {
                return null;
            }

            // The line had a char at this position, so our pattern must match it
            pattern[patternPos] = c;
        }

        return new string(pattern);
    }
}
