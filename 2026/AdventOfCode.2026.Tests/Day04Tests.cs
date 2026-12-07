using Xunit;

namespace AdventOfCode._2026.Tests;

public class Day04Tests
{
    private static string[] ReadInput(string fileName) =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Inputs", fileName));

    [Theory]
    [InlineData(1, "3")]
    [InlineData(2, "2")]
    [InlineData(3, "5")]
    [InlineData(4, "4")]
    [InlineData(5, "1")]
    [InlineData(6, "1")]
    public void Part1SingleBarcode(int lineNumber, string expected)
    {
        var barcode = ReadInput("04.part1.example.txt")[lineNumber - 1];
        Assert.Equal(expected, Day04.Part1([barcode]));
    }

    [Theory]
    [InlineData("04.part1.example.txt", "16")]
    [InlineData("04.txt", "TODO", Skip = "Awaiting actual answer.")]
    public void Part1(string fileName, string expected)
    {
        Assert.Equal(expected, Day04.Part1(ReadInput(fileName)));
    }

    [Theory]
    [InlineData("04.part2.example.txt", "TODO", Skip = "Awaiting Part 2 example.")]
    [InlineData("04.txt", "TODO", Skip = "Awaiting actual answer.")]
    public void Part2(string fileName, string expected)
    {
        Assert.Equal(expected, Day04.Part2(ReadInput(fileName)));
    }
}
