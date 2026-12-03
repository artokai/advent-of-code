using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace Artokai.AOC.CliTool.Handlers;

public class UpdateDocsHandler
{
    private class PuzzleInfo(int year, int day, string title, string partA, string partB)
    {
        public int Year { get; set; } = year;
        public int Day { get; set; } = day;
        public string Title { get; set; } = title;
        public string PartA { get; set; } = partA;
        public string PartB { get; set; } = partB;
    }

    private IConfiguration _configuration;

    public UpdateDocsHandler(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Invoke(int? optionalTargetYear = null)
    {
        var puzzles = GetPuzzles(optionalTargetYear);
        foreach (var puzzleYear in puzzles.Keys)
        {            
            if (optionalTargetYear.HasValue && puzzleYear != optionalTargetYear.Value)
                continue;
            WriteYearlyMarkdown(puzzleYear, puzzles[puzzleYear]);
        }
        UpdateReadMe(puzzles, optionalTargetYear);
    }

    private Dictionary<int, Dictionary<int, PuzzleInfo>> GetPuzzles(int? optionalTargetYear = null)
    {
        var years = new Dictionary<int, Dictionary<int, PuzzleInfo>>();
        var puzzlesPath = Path.GetFullPath(Path.Combine("..", "Puzzles"));
        if (!Directory.Exists(puzzlesPath))
        {
            return years;
        }

        // Initialize empty year dictionaries based on folders
        var directoryYears = Directory.GetDirectories(puzzlesPath)
            .Select(d => Path.GetFileName(d))
            .Where(d => Regex.IsMatch(d, @"^Y\d{4}$"))
            .Select(d => int.Parse(d[1..]))
            .ToList();
        foreach (var y in directoryYears)
        {
            if (!years.ContainsKey(y))
            {
                years.Add(y, new Dictionary<int, PuzzleInfo>());
            }
        }

        // Find all .cs files in puzzle directories
        var puzzlesPathWithOptionalYear = optionalTargetYear.HasValue
            ? Path.Combine(puzzlesPath, $"Y{optionalTargetYear.Value:D4}")
            : puzzlesPath;
        if (!Directory.Exists(puzzlesPathWithOptionalYear))
        {
            return years;
        }

        var partFiles = Directory.GetFiles(puzzlesPathWithOptionalYear, "*.cs", SearchOption.AllDirectories);
        foreach (var filePath in partFiles)
        {
            var puzzleInfo = ExtractPuzzleInfoFromFile(filePath);
            if (puzzleInfo == null)
                continue;

            var year = puzzleInfo.Value.Year;
            var day = puzzleInfo.Value.Day;
            var part = puzzleInfo.Value.Part;
            var title = puzzleInfo.Value.Title;
            var filename = Path.GetFileName(filePath);

            if (!years.ContainsKey(year))
            {
                years[year] = new Dictionary<int, PuzzleInfo>();
            }

            if (!years[year].ContainsKey(day))
            {
                years[year].Add(day, new PuzzleInfo(year, day, title, "", ""));
            }

            if (part == 1)
            {
                years[year][day].PartA = filename;
            }
            else if (part == 2)
            {
                years[year][day].PartB = filename;
            }
        }

        return years;
    }

    private (int Year, int Day, int Part, string Title)? ExtractPuzzleInfoFromFile(string filePath)
    {
        try
        {
            var content = File.ReadAllText(filePath);
            
            // Regex to match [PuzzleInfo(...)] with named parameters in any order
            var pattern = @"\[PuzzleInfo\((.*?)\)\]";
            var match = Regex.Match(content, pattern, RegexOptions.Singleline);
            
            if (!match.Success)
                return null;

            var parameters = match.Groups[1].Value;

            // Extract year
            var yearMatch = Regex.Match(parameters, @"year\s*:\s*(\d+)");
            if (!yearMatch.Success)
                return null;
            var year = int.Parse(yearMatch.Groups[1].Value);

            // Extract day
            var dayMatch = Regex.Match(parameters, @"day\s*:\s*(\d+)");
            if (!dayMatch.Success)
                return null;
            var day = int.Parse(dayMatch.Groups[1].Value);

            // Extract part
            var partMatch = Regex.Match(parameters, @"part\s*:\s*(\d+)");
            if (!partMatch.Success)
                return null;
            var part = int.Parse(partMatch.Groups[1].Value);

            // Extract title (quoted string)
            var titleMatch = Regex.Match(parameters, @"title\s*:\s*""([^""]*)""");
            if (!titleMatch.Success)
                return null;
            var title = titleMatch.Groups[1].Value;

            return (year, day, part, title);
        }
        catch
        {
            // Silently skip files that can't be parsed
            return null;
        }
    }

    private int GetPuzzleDaysInYear(int year)
    {
        // Starting from 2025 there are only 12 puzzle days per year
        return year < 2025 ? 25 : 12;
    }

    private void WriteYearlyMarkdown(int year, Dictionary<int, PuzzleInfo> puzzles)
    {
        var sb = new StringBuilder();
        sb.Append($"# Advent of Code - {year}\n");
        sb.Append('\n');
        sb.Append("| Day | Title | Part 1 | Part 2 |\n");
        sb.Append("| --: | :---- | :----- | :----- |\n");

        var puzzleDaysInYear = GetPuzzleDaysInYear(year);
        for (var day = 1; day <= puzzleDaysInYear; day++)
        {
            var puzzleInfo = puzzles.ContainsKey(day) ? puzzles[day] : null;
            var title = (puzzleInfo != null) ? puzzles[day].Title : "???";
            var partA = (puzzleInfo != null && !string.IsNullOrEmpty(puzzleInfo.PartA)) ? $"[Part 1](D{day:D2}/{puzzles[day].PartA})" : "";
            var partB = (puzzleInfo != null && !string.IsNullOrEmpty(puzzleInfo.PartB)) ? $"[Part 2](D{day:D2}/{puzzles[day].PartB})" : "";
            sb.Append($"| {day} | [{title}](https://adventofcode.com/{year}/day/{day}) | {partA} | {partB} |\n");
        }

        var path = Path.Combine("..", "Puzzles", $"Y{year}", "README.md");
        File.WriteAllText(path, sb.ToString());
    }

    private void UpdateReadMe(Dictionary<int, Dictionary<int, PuzzleInfo>> puzzles, int? optionalTargetYear = null)
    {
        var lines = File.ReadAllLines(Path.Combine("..", "README.md"));
        var sb = new StringBuilder();

        var latestYear = puzzles.Keys.OrderByDescending(year => year).First();
        var shouldUpdateYearsection = !optionalTargetYear.HasValue || latestYear == optionalTargetYear.Value;
        var yearStatistics = puzzles.ToDictionary(
                year => year.Key,
                year => year.Value.Count);

        var shouldSkip = false;
        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            var line = lines[lineIndex];

            if (line.StartsWith("## Year") && shouldUpdateYearsection)
            {
                shouldSkip = true;
                var puzzleDaysInYear = GetPuzzleDaysInYear(latestYear);

                sb.Append($"## Year {latestYear}\n");
                sb.Append('\n');
                sb.Append("| Day | Title | Part 1 | Part 2 |\n");
                sb.Append("| --: | :---- | :----- | :----- |\n");

                for (var day = 1; day <= puzzleDaysInYear; day++)
                {
                    var puzzleInfo = puzzles[latestYear].ContainsKey(day) ? puzzles[latestYear][day] : null;
                    var title = (puzzleInfo != null) ? puzzleInfo.Title : "???";
                    var partA = (puzzleInfo != null && !string.IsNullOrEmpty(puzzleInfo.PartA)) ? $"[Part 1](Puzzles/Y{latestYear}/D{day:D2}/{puzzles[latestYear][day].PartA})" : "";
                    var partB = (puzzleInfo != null && !string.IsNullOrEmpty(puzzleInfo.PartB)) ? $"[Part 2](Puzzles/Y{latestYear}/D{day:D2}/{puzzles[latestYear][day].PartB})" : "";
                    sb.Append($"| {day} | [{title}](https://adventofcode.com/{latestYear}/day/{day}) | {partA} | {partB} |\n");
                }
                sb.Append('\n');
            }
            else if (line.StartsWith("## All years"))
            {
                shouldSkip = true;
                sb.Append(line + "\n");
                sb.Append('\n');

                // Read old statistics from README
                var oldStatistics = new Dictionary<int, int>();
                var nextLineIndex = lineIndex + 1;
                var oldLine = lines[nextLineIndex].Trim();
                while (nextLineIndex < lines.Length && !oldLine.StartsWith("## "))
                {
                    // - [2026](Puzzles/Y2026/README.md) (1 / 12)
                    var statisticsMatch = Regex.Match(
                        oldLine,
                        @"^-\s*\[(?<year>\d+)\]\s*\(.*?\)\s*\(\s*(?<completed>\d+)\s*/\s*(?<total>\d+)\s*\)\s*$");
                    if (statisticsMatch.Success)
                    {
                        var year = int.Parse(statisticsMatch.Groups["year"].Value);
                        var completedDaysCount = int.Parse(statisticsMatch.Groups["completed"].Value);
                        oldStatistics[year] = completedDaysCount;
                    }

                    nextLineIndex++;
                    oldLine = (nextLineIndex < lines.Length)
                        ? lines[nextLineIndex].Trim()
                        : "";
                }
                lineIndex = nextLineIndex - 1;

                // Update our new statistic based on old values if we skipped scanning all years
                foreach (var oldStatistic in oldStatistics)
                {
                    if (!optionalTargetYear.HasValue || oldStatistic.Key != optionalTargetYear.Value)
                    {
                        yearStatistics[oldStatistic.Key] = oldStatistic.Value;
                    }
                }

                foreach (var year in yearStatistics.Keys.OrderByDescending(year => year))
                {
                    var completedDaysCount = yearStatistics[year];
                    var puzzleDaysInYear = GetPuzzleDaysInYear(year);
                    sb.Append($"- [{year}](Puzzles/Y{year}/README.md) ({completedDaysCount} / {puzzleDaysInYear})\n");
                }
                sb.Append("\n");
            }
            else if (line.StartsWith("## "))
            {
                shouldSkip = false;
            }

            if (!shouldSkip)
            {
                sb.Append(line + "\n");
            }
        }

        File.WriteAllText(Path.Combine("..", "README.md"), sb.ToString(), Encoding.UTF8);
    }
}
