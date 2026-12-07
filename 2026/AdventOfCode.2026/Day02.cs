using System.Runtime.CompilerServices;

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
        var result = sequence + sequence;

        var list = input.ToList();
        var count = 0;

        while (list.Count > 0)
        {
            var (character, index) = getHighest(result, list);
            count += index;
            list.Remove(character);
            result = result[index..];
            result += sequence;
        }

        return count.ToString();

    }

    private static (char character, int index) getHighest(string value, List<char> input)
    {
        var highest = input.Select(x => (character: x, count: value[1..].IndexOf(x) + 1)).OrderByDescending(x => x.count);
        var result = highest.First();
        return result;
    }

}
