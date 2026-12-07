namespace AdventOfCode._2026;

public class Day03 : BaseDay
{
    private readonly string[] input;

    public Day03()
    {
        input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(Part1(input));
    public override ValueTask<string> Solve_2() => new(Part2(input));

    public static string Part1(string[] input)
    {
        var matrix = ToMatrix(input);

        int count = 0;

        var max = matrix.GetLength(0) - 1;

        for (int x = 0; x < matrix.GetLength(0); x++)
        {
            for (int y = 0; y < matrix.GetLength(1); y++)
            {
                if (matrix[x, y] == '#')
                {
                    var squares = squareCount(matrix, x, y, max);
                    count += squares;
                }
            }
        }

        return count.ToString();
    }

    public static string Part2(string[] input)
    {
        return "unsolved";
        // var matrix = ToMatrix(input);

        // int count = 0;

        // var max = matrix.GetLength(0) - 1;

        // for (int x = 0; x < matrix.GetLength(0); x++)
        // {
        //     for (int y = 0; y < matrix.GetLength(1); y++)
        //     {
        //         if (matrix[x, y] == '#')
        //         {
        //             var squares = squareCount(matrix, x, y, max);
        //             count += squares;
        //         }
        //     }
        // }

        // return count.ToString();
    }

    private static int squareCount(char[,] matrix, int x, int y, int max)
    {
        var count = 0;

        for (int i = 1; i <= max; i++)
        {
            if (x + i > max || y + i > max)
            {
                break;
            }

            if (matrix[x + i, y + i] == '#' && matrix[x, y + i] == '#' && matrix[x + i, y] == '#')
            {
                count++;
            }
        }
        return count;
    }

    private static char[,] ToMatrix(string[] input)
    {
        char[,] grid = new char[input[0].Length, input.Length];

        for (int y = 0; y < input.Length; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                grid[x, y] = input[y][x];
            }
        }
        return grid;
    }
}
