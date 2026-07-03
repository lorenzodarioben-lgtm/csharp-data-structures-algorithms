namespace CSharpDataStructuresAlgorithms.Grid;

/// <summary>
/// Solves a grid survival problem using breadth-first traversal from the infection sources and the player start.
/// </summary>
public static class FungusInfestationSolver
{
    private const int NotVisited = -1;
    private static readonly (int Row, int Col)[] Directions =
    {
        (-1, 0),
        (1, 0),
        (0, -1),
        (0, 1)
    };

    public static int MaxSurvivalHours(string[] grid)
    {
        GridInfo info = Validate(grid);
        int[] infectionHour = ComputeInfectionHours(grid, info);
        int[] travelHour = ComputePlayerTravelHours(grid, info, infectionHour);

        int best = 0;
        for (int i = 0; i < travelHour.Length; i++)
        {
            if (travelHour[i] == NotVisited)
            {
                continue;
            }

            if (infectionHour[i] == NotVisited)
            {
                return -1;
            }

            if (infectionHour[i] > best)
            {
                best = infectionHour[i];
            }
        }

        return best;
    }

    private static int[] ComputeInfectionHours(string[] grid, GridInfo info)
    {
        int[] hours = CreateHourArray(info.CellCount);
        Queue<int> queue = new();

        foreach (int seed in info.FungusSeeds)
        {
            hours[seed] = 0;
            queue.Enqueue(seed);
        }

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            int row = current / info.Width;
            int col = current % info.Width;
            int nextHour = hours[current] + 1;

            foreach ((int rowDelta, int colDelta) in Directions)
            {
                int nextRow = row + rowDelta;
                int nextCol = col + colDelta;
                if (!IsInside(nextRow, nextCol, info.Height, info.Width))
                {
                    continue;
                }

                int next = ToIndex(nextRow, nextCol, info.Width);
                if (hours[next] != NotVisited || grid[nextRow][nextCol] == '#')
                {
                    continue;
                }

                hours[next] = nextHour;
                queue.Enqueue(next);
            }
        }

        return hours;
    }

    private static int[] ComputePlayerTravelHours(string[] grid, GridInfo info, int[] infectionHour)
    {
        int[] hours = CreateHourArray(info.CellCount);
        if (infectionHour[info.PlayerStart] == 0)
        {
            return hours;
        }

        Queue<int> queue = new();
        hours[info.PlayerStart] = 0;
        queue.Enqueue(info.PlayerStart);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            int row = current / info.Width;
            int col = current % info.Width;
            int nextHour = hours[current] + 1;

            foreach ((int rowDelta, int colDelta) in Directions)
            {
                int nextRow = row + rowDelta;
                int nextCol = col + colDelta;
                if (!IsInside(nextRow, nextCol, info.Height, info.Width))
                {
                    continue;
                }

                int next = ToIndex(nextRow, nextCol, info.Width);
                if (hours[next] != NotVisited)
                {
                    continue;
                }

                char cell = grid[nextRow][nextCol];
                if (cell == '#' || cell == 'F')
                {
                    continue;
                }

                if (infectionHour[next] != NotVisited && nextHour >= infectionHour[next])
                {
                    continue;
                }

                hours[next] = nextHour;
                queue.Enqueue(next);
            }
        }

        return hours;
    }

    private static int[] CreateHourArray(int length)
    {
        int[] hours = new int[length];
        Array.Fill(hours, NotVisited);
        return hours;
    }

    private static GridInfo Validate(string[] grid)
    {
        ArgumentNullException.ThrowIfNull(grid);

        if (grid.Length == 0)
        {
            throw new ArgumentException("Grid must contain at least one row.", nameof(grid));
        }

        if (grid[0] is null)
        {
            throw new ArgumentException("Grid rows must not be null.", nameof(grid));
        }

        if (grid[0].Length == 0)
        {
            throw new ArgumentException("Grid rows must not be empty.", nameof(grid));
        }

        int width = grid[0].Length;
        List<int> fungusSeeds = new();
        int playerStart = NotVisited;

        for (int row = 0; row < grid.Length; row++)
        {
            if (grid[row] is null)
            {
                throw new ArgumentException("Grid rows must not be null.", nameof(grid));
            }

            if (grid[row].Length != width)
            {
                throw new ArgumentException("Grid must be rectangular.", nameof(grid));
            }

            for (int col = 0; col < width; col++)
            {
                char cell = grid[row][col];
                int index = ToIndex(row, col, width);

                if (cell == 'F')
                {
                    fungusSeeds.Add(index);
                }
                else if (cell == '$')
                {
                    if (playerStart != NotVisited)
                    {
                        throw new ArgumentException("Grid must contain exactly one player start.", nameof(grid));
                    }

                    playerStart = index;
                }
                else if (cell != '.' && cell != '#')
                {
                    throw new ArgumentException($"Invalid grid character '{cell}'.", nameof(grid));
                }
            }
        }

        if (playerStart == NotVisited)
        {
            throw new ArgumentException("Grid must contain exactly one player start.", nameof(grid));
        }

        return new GridInfo(width, grid.Length, playerStart, fungusSeeds.ToArray());
    }

    private static bool IsInside(int row, int col, int height, int width)
        => (uint)row < (uint)height && (uint)col < (uint)width;

    private static int ToIndex(int row, int col, int width) => (row * width) + col;

    private readonly record struct GridInfo(int Width, int Height, int PlayerStart, int[] FungusSeeds)
    {
        public int CellCount => Width * Height;
    }
}
