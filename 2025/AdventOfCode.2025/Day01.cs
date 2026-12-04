namespace AdventOfCode._2025;

public class Day01 : BaseDay
{
    private readonly string[] _input;

    public Day01()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new($"{CalculatePassword1()}");
    public override ValueTask<string> Solve_2() => new($"{CalculatePassword2()}");

    public int CalculatePassword1()
    {
        var dial = 50;
        var count = 0;

        foreach (var line in _input)
        {
            var direction = line[0];
            var number = int.Parse(line[1..]);

            if (direction == 'R')
            {
                RotateRight(number);
            }

            if (direction == 'L')
            {
                RotateLeft(number);
            }

            if (dial == 0)
            {
                count++;
            }
        }

        void RotateRight(int number)
        {
            for (int i = 0; i < number; i++)
            {
                dial++;
                if (dial == 100)
                {
                    dial = 0;
                }
            }
        }


        void RotateLeft(int number)
        {
            for (int i = 0; i < number; i++)
            {
                dial--;
                if (dial == -1)
                {
                    dial = 99;
                }
            }
        }

        return count;
    }
    public int CalculatePassword2()
    {
        var dial = 50;
        var count = 0;

        foreach (var line in _input)
        {
            var direction = line[0];
            var number = int.Parse(line[1..]);

            if (direction == 'R')
            {
                count += RotateRight(number);
            }

            if (direction == 'L')
            {
                count += RotateLeft(number);
            }
        }

        return count;

        int RotateRight(int number)
        {
            var result = 0;
            for (int i = 0; i < number; i++)
            {
                dial++;
                if (dial == 100)
                {
                    dial = 0;
                }

                if (dial == 0)
                {
                    result++;
                }
            }

            return result;
        }


        int RotateLeft(int number)
        {
            var result = 0;
            for (int i = 0; i < number; i++)
            {
                dial--;
                if (dial == -1)
                {
                    dial = 99;
                }

                if (dial == 0)
                {
                    result++;
                }
            }

            return result;
        }

        return count;
    }
}