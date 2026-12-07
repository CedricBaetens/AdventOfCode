using Xunit;

namespace AdventOfCode._2026.Tests;

public class Day01Tests
{
    private static string[] ReadInput(string fileName)
    {
        return File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Inputs", fileName));
    }


    [Theory]
    [InlineData("01.example.txt", "186276")]
    [InlineData("01.txt", "36376469")]
    public void Part1(string fileName, string expected)
    {
        Assert.Equal(expected, Day01.Part1(ReadInput(fileName)));
    }

    [Theory]
    [InlineData("01.example.txt", "TODO", Skip = "Awaiting the Part 2 example answer.")]
    [InlineData("01.txt", "TODO", Skip = "Awaiting the Part 2 actual answer.")]
    public void Part2(string fileName, string expected)
    {
        Assert.Equal(expected, Day01.Part2(ReadInput(fileName)));
    }
}
