namespace AdventOfCode._2025;

public class Day04 : BaseDay
{
    private readonly string[] _input;

    public Day04()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var offsets = new List<(int x, int y)>()
        {
            (-1, 0),
            (1, 0),

            (-1, 1),
            (0, 1),
            (1, 1),

            (-1, -1),
            (0, -1),
            (1, -1),
        };
        var grid = GetGrid();

        var width = grid.GetLength(1);
        var height = grid.GetLength(0);

        var rollsToPickup = 0;

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var cell = grid[x, y];
            if (cell != Type.Empty)
            {
                continue;
            }

            var adjacentRolls = 0;
            foreach (var offset in offsets)
            {
                var x1 = x + offset.x;
                var y1 = y + offset.y;

                if (x1 < 0 || x1 >= width || y1 < 0 || y1 >= height)
                {
                    continue;
                }

                if (grid[x1, y1] == Type.Roll)
                {
                    adjacentRolls++;
                }
            }

            if (adjacentRolls < 4)
            {
                rollsToPickup++;
            }
        }

        return ValueTask.FromResult(rollsToPickup.ToString());
    }
    public override ValueTask<string> Solve_2()
    {
        var grid = GetGrid();

        var rollsPickedUp = 0;

        while (true)
        {
            var result = Pickup(grid);
            if (result == 0)
            {
                break;
            }

            rollsPickedUp += result;
        }

        return ValueTask.FromResult(rollsPickedUp.ToString());
    }

    private int Pickup(Type[,] grid)
    {
        var offsets = new List<(int x, int y)>()
        {
            (-1, 0),
            (1, 0),

            (-1, 1),
            (0, 1),
            (1, 1),

            (-1, -1),
            (0, -1),
            (1, -1),
        };

        var width = grid.GetLength(1);
        var height = grid.GetLength(0);

        var rollsToPickup = new List<(int x, int y)>();

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var cell = grid[x, y];
            if (cell != Type.Roll)
            {
                continue;
            }

            var adjacentRolls = new List<(int x, int y)>();

            foreach (var offset in offsets)
            {
                var x1 = x + offset.x;
                var y1 = y + offset.y;

                if (x1 < 0 || x1 >= width || y1 < 0 || y1 >= height)
                {
                    continue;
                }

                if (grid[x1, y1] == Type.Roll)
                {
                    adjacentRolls.Add((x1, y1));
                }
            }

            if (adjacentRolls.Count < 4)
            {
                rollsToPickup.Add((x, y));
            }
        }

        foreach (var roll in rollsToPickup)
        {
            grid[roll.x, roll.y] = Type.Empty;
        }

        return rollsToPickup.Count;
    }

    private Type[,] GetGrid()
    {
        var rows = _input
            .Select(x => x.ToArray())
            .ToArray();

        int rowCount = rows.Length;
        int colCount = rows[0].Length;

        var result = new Type[rowCount, colCount];

        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < colCount; j++)
            {
                var cell = rows[i][j];
                if (cell == '@')
                {
                    result[i, j] = Type.Roll;
                }
                else
                {
                    result[i, j] = Type.Empty;
                }
            }
        }

        return result;
    }

    enum Type
    {
        Empty,
        Roll
    }
}