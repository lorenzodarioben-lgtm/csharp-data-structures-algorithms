using CSharpDataStructuresAlgorithms.DynamicProgramming;

namespace CSharpDataStructuresAlgorithms.Tests;

internal static class MinimumDequePartitionSolverTests
{
    public static void Register(TestRunner runner)
    {
        runner.Run("Minimum deque solver handles known examples", KnownExamples);
        runner.Run("Minimum deque solver handles sorted and empty inputs", SortedAndEmptyInputs);
        runner.Run("Minimum deque solver rejects duplicate and null inputs", RejectsInvalidInputs);
    }

    private static void KnownExamples()
    {
        Check.Equal(1, MinimumDequePartitionSolver.GetMinimumDequeCount(new[] { 50, 45, 55, 60, 65, 40, 70, 35, 30, 75 }));
        Check.Equal(2, MinimumDequePartitionSolver.GetMinimumDequeCount(new[] { 3, 6, 0, 9, 5, 4 }));
        Check.Equal(5, MinimumDequePartitionSolver.GetMinimumDequeCount(new[] { 0, 2, 1, 4, 3, 6, 5, 8, 7, 9 }));
    }

    private static void SortedAndEmptyInputs()
    {
        Check.Equal(0, MinimumDequePartitionSolver.GetMinimumDequeCount(Array.Empty<int>()));
        Check.Equal(1, MinimumDequePartitionSolver.GetMinimumDequeCount(new[] { 1, 2, 3, 4, 5 }));
        Check.Equal(1, MinimumDequePartitionSolver.GetMinimumDequeCount(new[] { 5, 4, 3, 2, 1 }));
    }

    private static void RejectsInvalidInputs()
    {
        Check.Throws<ArgumentNullException>(() => MinimumDequePartitionSolver.GetMinimumDequeCount(null!));
        Check.Throws<ArgumentException>(() => MinimumDequePartitionSolver.GetMinimumDequeCount(new[] { 1, 2, 2 }));
    }
}
