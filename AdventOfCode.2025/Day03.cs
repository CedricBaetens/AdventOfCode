namespace AdventOfCode._2025;

public class Day03 : BaseDay
{
    private readonly string[] _input;

    public Day03()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var outputs = new List<int>();
        foreach (var line in _input)
        {
            // Loop each character
            var max = 0;

            for (int i = 0; i < line.Length - 1; i++)
            {
                var number1 = line[i];

                var rest = line[(i + 1)..];

                var number2 = GetLargestNumber(rest);

                var result = int.Parse($"{number1}{number2}");
                if (result > max)
                {
                    max = result;
                }
            }

            outputs.Add(max);
        }

        var sum = outputs.Sum();
        return new ValueTask<string>(sum.ToString());

        char GetLargestNumber(string input)
        {
            var largest = input
                .Select(x => int.Parse(x.ToString()))
                .Max();
            return largest.ToString()[0];
        }
    }
    public override ValueTask<string> Solve_2()
    {
        var outputs = new List<long>();
        foreach (var line in _input)
        {
            var size = 12;

            // Loop each character
            var largest = new List<char>();

            int i = 0;
            while (size != 0)
            {
                var remainingNumbers = line[i..^(size - 1)];
                var index = GetIndexOfLargestNumber(remainingNumbers);
                var number = remainingNumbers[index];
                i += index;
                largest.Add(number);
                size--;
                i++;
            }

            var combined =  string.Join("", largest);
            outputs.Add(long.Parse(combined));
        }

        return new ValueTask<string>(outputs.Sum().ToString());

        int GetIndexOfLargestNumber(string input)
        {
            return input
                .Select((ch, index) => new { Value = ch - '0', Index = index })
                .OrderByDescending(x => x.Value)
                .First()
                .Index;
        }
    }
}