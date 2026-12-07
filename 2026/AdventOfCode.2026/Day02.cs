namespace AdventOfCode._2026;

public class Day02 : BaseDay
{
    private readonly char[] input;

    public Day02()
    {
        input = File.ReadAllText(InputFilePath).ToArray();
    }

    public override ValueTask<string> Solve_1() => new(Part1(input));
    public override ValueTask<string> Solve_2() => new(Part2(input));


    private const string sequence = "roygbv";

    public static string Part1(char[] input)
    {
        var start = sequence + sequence;
        var count = 0;

        foreach (var c in input)
        {
            var index = start[1..].IndexOf(c) + 1;
            count += index;
            start = start[index..];
            start += sequence;
        }

        return count.ToString();
    }

    public static string Part2(char[] input)
    {
        char[] order = ['r', 'o', 'y', 'g', 'b', 'v'];
        char[] result = input.OrderBy(c => Array.IndexOf(order, c)).ToArray();
        return Part1(result);
    }

}
