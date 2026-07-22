using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests;

/// <summary>
/// Preserves the established implementation scenarios while moving execution to the standard test runner.
/// </summary>
public sealed class ExistingCoverageTests
{
    [Fact]
    public void VectorScenariosPass() => Run(VectorTests.Register);

    [Fact]
    public void SortingScenariosPass() => Run(SortingTests.Register);

    [Fact]
    public void HeapScenariosPass() => Run(HeapTests.Register);

    [Fact]
    public void DoublyLinkedListScenariosPass() => Run(DoublyLinkedListTests.Register);

    [Fact]
    public void FungusInfestationScenariosPass() => Run(FungusInfestationSolverTests.Register);

    [Fact]
    public void MinimumDequePartitionScenariosPass() => Run(MinimumDequePartitionSolverTests.Register);

    [Fact]
    public void CoinRepresentationScenariosPass() => Run(CoinRepresentationCounterTests.Register);

    private static void Run(Action<TestRunner> register)
    {
        TestRunner runner = new();
        register(runner);
    }
}
