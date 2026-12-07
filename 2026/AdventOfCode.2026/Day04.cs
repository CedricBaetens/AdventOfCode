using System.Security.Principal;

namespace AdventOfCode._2026;

public class Day04 : BaseDay
{
    private readonly string[] input;

    public Day04()
    {
        input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(Part1(input));
    public override ValueTask<string> Solve_2() => new(Part2(input));

    public static string Part1(string[] input)
    {
        var result = 0;

        foreach (var value in input)
        {
            var chunks = Enumerable.Range(1, value.Length)
                .Select(x => value.Chunk(x))
                .ToList();

            var matches = chunks.Where(chunk =>
            {
                var maxLength = chunk.Max(s => s.Length);
                for (var i = 0; i < maxLength; i++)
                {
                    var chars = chunk
                        .Select(s => s.ElementAtOrDefault(i))
                        .Where(c => c is not ('?' or '\0'))
                        .Distinct();

                    if (chars.Count() > 1)
                    {
                        return false;
                    }

                }
                return true;
            });


            var count = matches
            .Select(x => x.First().Count())
            .OrderBy(x => x)
            .First();

            result += count;
        }

        return result.ToString();
    }

    public static string Part2(string[] input)
    {
        var value = string.Join("", input);

        var chunks = Enumerable.Range(1, value.Length)
                        .Select(x => value.Chunk(x))
                        .ToList();

        var matches = chunks.Where(chunk =>
        {
            var maxLength = chunk.Max(s => s.Length);
            for (var i = 0; i < maxLength; i++)
            {
                var chars = chunk
                    .Select(s => s.ElementAtOrDefault(i))
                    .Where(c => c is not ('?' or '\0'))
                    .Distinct();

                if (chars.Count() > 1)
                {
                    return false;
                }

            }
            return true;
        });


        var count = matches
        .Select(x => x.First().Count())
        .OrderBy(x => x)
        .First();

        return count.ToString();
    }
}
