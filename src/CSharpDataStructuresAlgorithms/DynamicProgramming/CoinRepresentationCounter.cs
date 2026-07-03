namespace CSharpDataStructuresAlgorithms.DynamicProgramming;

/// <summary>
/// Counts representations of a sum using two coins of each power of two.
/// </summary>
public static class CoinRepresentationCounter
{
    public static long CountRepresentations(long sum)
    {
        if (sum < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sum), "Sum must be non-negative.");
        }

        Dictionary<long, long> cache = new()
        {
            [0L] = 1L,
            [1L] = 1L
        };

        return Count(sum, cache);
    }

    private static long Count(long sum, Dictionary<long, long> cache)
    {
        if (cache.TryGetValue(sum, out long known))
        {
            return known;
        }

        long result;
        if ((sum & 1L) == 1L)
        {
            result = Count(sum >> 1, cache);
        }
        else
        {
            long half = sum >> 1;
            result = Count(half, cache) + Count(half - 1L, cache);
        }

        cache[sum] = result;
        return result;
    }
}
