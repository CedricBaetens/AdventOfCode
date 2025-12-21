namespace AdventOfCode._2025;

public class Day05 : BaseDay
{
    private string[] _input;

    public Day05()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var freshIds = _input
            .Where(x => x.Contains('-'))
            .Select(x =>
            {
                var split = x.Split('-');
                var from = long.Parse(split[0]);
                var to = long.Parse(split[1]);
                return (from, to);
            })
            .ToList();

        var ingredients = _input
            .Where(x => !x.Contains('-') && !string.IsNullOrEmpty(x))
            .Select(long.Parse)
            .ToArray();

        var fresh = 0;
        foreach (var id in ingredients)
        {
            if (freshIds.Any(x => id >= x.from && id <= x.to))
            {
                fresh++;
            }
        }

        return ValueTask.FromResult(fresh.ToString());
    }
    public override ValueTask<string> Solve_2()
    {
        var freshIds = _input
            .Where(x => x.Contains('-'))
            .Select(x =>
            {
                var split = x.Split('-');
                var from = long.Parse(split[0]);
                var to = long.Parse(split[1]);
                return (from, to);
            })
            .OrderBy(x => x.from)
            .ToList();

        // Merge overlapping
        var merged = new List<(long from, long to)>();
        foreach (var range in freshIds)
        {
            if (merged.Count == 0)
            {
                merged.Add(range);
                continue;
            }

            var last = merged[^1];

            if (range.from <= last.to)
            {
                merged[^1] = (last.from, Math.Max(last.to, range.to));
            }
            else
            {
                merged.Add(range);
            }
        }

        long total = 0;
        foreach (var range in merged)
        {
            var count = (range.to - range.from) + 1;
            total += count;
        }

        return ValueTask.FromResult(total.ToString());
    }
}