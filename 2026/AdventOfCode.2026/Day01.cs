namespace AdventOfCode._2026;

public class Day01 : BaseDay
{
    private readonly string[] input;

    public Day01()
    {
        input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(Part1(input));
    public override ValueTask<string> Solve_2() => new(Part2(input));

    public static string Part1(string[] input)
    {
        var numbers = input.Select(x => int.Parse(x));
        var counts = numbers.CountBy(x => x).OrderByDescending(x => x.Value);
        var result = counts.Select(x => x.Key).Take(3).Aggregate((x, y) => x * y);
        return result.ToString();
    }

    public static string Part2(string[] input)
    {
        var numbers = input.Select(x => int.Parse(x));
        var counts = numbers.CountBy(x => x).OrderBy(x => x.Value);
        var result = counts.Select(x => x.Key).Take(3).Aggregate((x, y) => x * y);
        return result.ToString();
    }

}
