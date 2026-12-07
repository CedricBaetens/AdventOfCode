using Xunit;

namespace AdventOfCode._2026.Tests;

public class Day02Tests
{
    private static string[] ReadInput(string fileName)
    {
        return File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Inputs", fileName));
    }


    [Theory]
    [InlineData("02.example0.txt", "16")]
    [InlineData("02.example1.txt", "11")]
    [InlineData("02.example2.txt", "30")]
    [InlineData("02.example3.txt", "35")]
    [InlineData("02.txt", "3681")]
    public void Part1(string fileName, string expected)
    {
        Assert.Equal(expected, Day02.Part1(ReadInput(fileName)[0].ToArray()));
    }

    [Theory]
    [InlineData("02.example.txt", "TODO")]
    [InlineData("02.txt", "TODO")]
    public void Part2(string fileName, string expected)
    {
        Assert.Equal(expected, Day02.Part2(ReadInput(fileName)[0].ToArray()));
    }
}
