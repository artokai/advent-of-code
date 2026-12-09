namespace Artokai.AOC.Puzzles.Y2026.D09;

public static class DurationCalculator
{
    public static long GetPrintDuration(Map map)
    {
        var duration = 0L;
        for (var y = 0; y < map.Height; y++)
        {
            for (var x = 0; x < map.Width; x++)
            {
                var i = y * map.Width + x;
                var factor = 1 + 1_000 * x + y;
                var tileDuration = map.cells[i] switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0
                };
                duration += factor * tileDuration;
            }
        }
        return duration;
    }
}