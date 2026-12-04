namespace AdventOfCode._2025;

public class Day02 : BaseDay
{
    private readonly string[] _input;

    public Day02()
    {
        var input = File.ReadAllText(InputFilePath);
        _input = input.Split(',');
    }

    public override ValueTask<string> Solve_1()
    {
        var invalidIds = new List<long>();
        foreach (var line in _input)
        {
            var split = line.Split('-');
            var start = long.Parse(split[0]);
            var end = long.Parse(split[1]);

            for (long i = start; i <= end; i++)
            {
                var id = i.ToString();
                var middleIndex = id.Length / 2;

                var left = id[..middleIndex];
                var right = id[middleIndex..];
                if (left == right)
                {
                    invalidIds.Add(i);
                }
            }
        }

        var result = invalidIds.Sum();

        return ValueTask.FromResult(result.ToString());
    }
    public override ValueTask<string> Solve_2()
    {
        var invalidIds = new List<long>();
        foreach (var line in _input)
        {
            var split = line.Split('-');
            var start = long.Parse(split[0]);
            var end = long.Parse(split[1]);

            for (long i = start; i <= end; i++)
            {
                var id = i.ToString();

                for (int chunkSize = 1; chunkSize <= id.Length; chunkSize++)
                {
                    if (id.Length % chunkSize != 0)
                    {
                        continue;
                    }

                    var chunks = Enumerable
                        .Range(0, id.Length / chunkSize)
                        .Select(k => id.Substring(k * chunkSize, chunkSize))
                        .ToList();

                    if (chunks.Count == 1)
                    {
                        continue;
                    }

                    var count = chunks.GroupBy(x => x).Count();
                    if (count == 1)
                    {
                        invalidIds.Add(i);
                        break;
                    }
                }
            }
        }

        var result = invalidIds.Sum();

        return ValueTask.FromResult(result.ToString());
    }
}