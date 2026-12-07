using Xunit;

namespace AdventOfCode._2026.Tests;

public class Day02Tests
{
    private static char[] ReadInput(string fileName, int lineNumber) =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Inputs", fileName))[lineNumber - 1].ToCharArray();

    [Theory]
    [InlineData(1, "16")]
    [InlineData(2, "11")]
    [InlineData(3, "30")]
    [InlineData(4, "35")]
    public void Part1Example(int exampleNumber, string expected)
    {
        Assert.Equal(expected, Day02.Part1(ReadInput("02.example.txt", exampleNumber)));
    }

    [Fact]
    public void Part1()
    {
        Assert.Equal("3681", Day02.Part1(ReadInput("02.txt", 1)));
    }

    [Fact]
    public void Part2Example()
    {
        Assert.Equal("33", Day02.Part2(ReadInput("02.example.txt", 5)));
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal("5935", Day02.Part2(ReadInput("02.txt", 1)));
    }
}
