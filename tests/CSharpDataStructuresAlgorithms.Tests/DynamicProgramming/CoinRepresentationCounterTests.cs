using CSharpDataStructuresAlgorithms.DynamicProgramming;

namespace CSharpDataStructuresAlgorithms.Tests;

internal static class CoinRepresentationCounterTests
{
    public static void Register(TestRunner runner)
    {
        runner.Run("Coin representation counter matches small known values", SmallKnownValues);
        runner.Run("Coin representation counter is deterministic for large values", LargeValueIsDeterministic);
        runner.Run("Coin representation counter rejects negative sums", RejectsNegativeInput);
    }

    private static void SmallKnownValues()
    {
        long[] expected = { 1, 1, 2, 1, 3, 2, 3, 1, 4, 3, 5, 2, 5, 3, 4, 1, 5 };
        for (int sum = 0; sum < expected.Length; sum++)
        {
            Check.Equal(expected[sum], CoinRepresentationCounter.CountRepresentations(sum), $"sum {sum}");
        }
    }

    private static void LargeValueIsDeterministic()
    {
        const long sum = 1_000_000_000_000L;
        long first = CoinRepresentationCounter.CountRepresentations(sum);
        long second = CoinRepresentationCounter.CountRepresentations(sum);

        Check.True(first > 0);
        Check.Equal(first, second);
    }

    private static void RejectsNegativeInput()
    {
        Check.Throws<ArgumentOutOfRangeException>(() => CoinRepresentationCounter.CountRepresentations(-1));
    }
}
