namespace CSharpDataStructuresAlgorithms.Tests;

internal static class Program
{
    public static int Main()
    {
        TestRunner runner = new();

        VectorTests.Register(runner);
        SortingTests.Register(runner);
        HeapTests.Register(runner);
        DoublyLinkedListTests.Register(runner);
        FungusInfestationSolverTests.Register(runner);
        MinimumDequePartitionSolverTests.Register(runner);
        CoinRepresentationCounterTests.Register(runner);

        return runner.Finish();
    }
}
