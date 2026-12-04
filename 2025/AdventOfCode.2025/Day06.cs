namespace AdventOfCode._2025;

public class Day06 : BaseDay
{
    private string[] _input;

    public Day06()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var numbers = _input[..^1]
            .Select(x => x.Split(' ').Where(y => !string.IsNullOrEmpty(y)).ToList())
            .ToList();

        var symbols = _input[^1]
            .Split(' ')
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        var columns = symbols.Count;

        // Loop each column
        long total = 0;
        for (int i = 0; i < columns; i++)
        {
            var symbol = symbols[i];
            var number = numbers
                .Select(x => x[i])
                .Select(long.Parse)
                .ToList();

            var result = number.Aggregate((x, y) =>
            {
                if (symbol == "*")
                {
                    return x * y;
                }

                if (symbol == "+")
                {
                    return x + y;
                }

                return 0;
            });
            total += result;
        }

        return new ValueTask<string>($"{total}");
    }
    public override ValueTask<string> Solve_2()
    {
        var numbers = _input[..^1]
            .Select(x => x.Split(' ').Where(y => !string.IsNullOrEmpty(y)).ToList())
            .ToList();

        var symbols = _input[^1]
            .Split(' ')
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        var columns = symbols.Count;

        // Loop each column
        long total = 0;
        for (int i = 0; i < columns; i++)
        {
            var symbol = symbols[i];
            var number = numbers
                .Select(x => x[i])
                .ToList();

            var test = number
                .Select(x => x[^1]);


            // var result = number.Aggregate((x, y) =>
            // {
            //     if (symbol == "*")
            //     {
            //         return x * y;
            //     }
            //     
            //     if (symbol == "+")
            //     {
            //         return x + y;
            //     }
            //     
            //     return 0;
            // });
            // total += result;
        }

        return new ValueTask<string>($"{total}");
    }
}