using Xunit;

namespace AdventOfCode._2026.Tests;

public class Day03Tests
{
    private static string[] ReadInput(string fileName) =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Inputs", fileName));

    private static string[] ReadExample(string fileName, int exampleNumber)
    {
        var examples = string.Join("\n", ReadInput(fileName)).Split("\n\n");
        return examples[exampleNumber - 1].Split('\n');
    }

    [Theory]
    [InlineData(1, "1")]
    [InlineData(2, "1")]
    [InlineData(3, "1")]
    [InlineData(4, "1")]
    [InlineData(5, "2")]
    [InlineData(6, "2")]
    [InlineData(7, "2")]
    [InlineData(8, "2")]
    [InlineData(9, "5")]
    [InlineData(10, "30")]
    public void Part1Example(int exampleNumber, string expected)
    {
        Assert.Equal(expected, Day03.Part1(ReadExample("03.part1.example.txt", exampleNumber)));
    }

    [Theory]
    [InlineData("03.txt", "384")]
    public void Part1(string fileName, string expected)
    {
        Assert.Equal(expected, Day03.Part1(ReadInput(fileName)));
    }

    [Theory]
    [InlineData(1, "1")]
    [InlineData(2, "1")]
    [InlineData(3, "1")]
    [InlineData(4, "1")]
    [InlineData(5, "6")]
    [InlineData(6, "6")]
    [InlineData(7, "5")]
    [InlineData(8, "196")]
    public void Part2Example(int exampleNumber, string expected)
    {
        Assert.Equal(expected, Day03.Part2(ReadExample("03.part2.example.txt", exampleNumber)));
    }

    [Theory]
    [InlineData("03.txt", "TODO", Skip = "Awaiting actual answer.")]
    public void Part2(string fileName, string expected)
    {
        Assert.Equal(expected, Day03.Part2(ReadInput(fileName)));
    }
}
