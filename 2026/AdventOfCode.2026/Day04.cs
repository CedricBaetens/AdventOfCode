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
        return "Unsolved";
    }


    public static string Part2(string[] input)
    {
        return "Unsolved";
    }

}
