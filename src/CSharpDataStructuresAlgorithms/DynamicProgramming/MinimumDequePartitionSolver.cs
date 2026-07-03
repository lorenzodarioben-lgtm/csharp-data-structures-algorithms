namespace CSharpDataStructuresAlgorithms.DynamicProgramming;

/// <summary>
/// Finds the minimum number of sorted deques needed to partition a sequence of distinct values.
/// </summary>
public static class MinimumDequePartitionSolver
{
    public static int GetMinimumDequeCount(int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        int n = values.Length;
        if (n == 0)
        {
            return 0;
        }

        int[] sorted = (int[])values.Clone();
        Array.Sort(sorted);
        for (int i = 1; i < sorted.Length; i++)
        {
            if (sorted[i] == sorted[i - 1])
            {
                throw new ArgumentException("Values must be distinct.", nameof(values));
            }
        }

        Dictionary<int, int> rankByValue = new(n);
        for (int rank = 0; rank < sorted.Length; rank++)
        {
            rankByValue[sorted[rank]] = rank;
        }

        int[] rankAtPosition = new int[n];
        int[] positionOfRank = new int[n];
        for (int position = 0; position < n; position++)
        {
            int rank = rankByValue[values[position]];
            rankAtPosition[position] = rank;
            positionOfRank[rank] = position;
        }

        bool[,] buildable = new bool[n, n];
        for (int low = 0; low < n; low++)
        {
            for (int high = low; high < n; high++)
            {
                buildable[low, high] = IsBuildable(low, high, positionOfRank, rankAtPosition);
            }
        }

        int[] best = new int[n + 1];
        Array.Fill(best, int.MaxValue);
        best[0] = 0;

        for (int end = 1; end <= n; end++)
        {
            for (int start = 0; start < end; start++)
            {
                if (buildable[start, end - 1] && best[start] != int.MaxValue)
                {
                    best[end] = Math.Min(best[end], best[start] + 1);
                }
            }
        }

        return best[n];
    }

    private static bool IsBuildable(int lowRank, int highRank, int[] positionOfRank, int[] rankAtPosition)
    {
        int size = highRank - lowRank + 1;
        int[] orderedPositions = new int[size];
        for (int rank = lowRank; rank <= highRank; rank++)
        {
            orderedPositions[rank - lowRank] = positionOfRank[rank];
        }

        Array.Sort(orderedPositions);

        int minimum = rankAtPosition[orderedPositions[0]];
        int maximum = minimum;
        for (int i = 1; i < orderedPositions.Length; i++)
        {
            int rank = rankAtPosition[orderedPositions[i]];
            if (rank < minimum)
            {
                minimum = rank;
            }
            else if (rank > maximum)
            {
                maximum = rank;
            }
            else
            {
                return false;
            }
        }

        return true;
    }
}
