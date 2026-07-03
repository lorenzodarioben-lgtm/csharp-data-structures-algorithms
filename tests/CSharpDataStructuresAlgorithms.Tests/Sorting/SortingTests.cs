using CSharpDataStructuresAlgorithms.Sorting;

namespace CSharpDataStructuresAlgorithms.Tests;

internal static class SortingTests
{
    public static void Register(TestRunner runner)
    {
        runner.Run("Sorters order full arrays with duplicates", SortFullArrays);
        runner.Run("Sorters only modify the requested subrange", SortSubranges);
        runner.Run("Sorters respect custom comparers", SortWithCustomComparer);
        runner.Run("Sorters reject invalid ranges", RejectInvalidRanges);
    }

    private static ISorter[] CreateSorters() => new ISorter[]
    {
        new MergeSortTopDown(),
        new MergeSortBottomUp(),
        new RandomizedQuickSort(12345)
    };

    private static void SortFullArrays()
    {
        foreach (ISorter sorter in CreateSorters())
        {
            int[] values = { 5, 1, 4, 1, 3, 2 };
            sorter.Sort(values, 0, values.Length);
            Check.Sequence(new[] { 1, 1, 2, 3, 4, 5 }, values, sorter.GetType().Name);
        }
    }

    private static void SortSubranges()
    {
        foreach (ISorter sorter in CreateSorters())
        {
            int[] values = { 99, 5, 3, 4, 0 };
            sorter.Sort(values, 1, 3);
            Check.Sequence(new[] { 99, 3, 4, 5, 0 }, values, sorter.GetType().Name);
        }
    }

    private static void SortWithCustomComparer()
    {
        IComparer<int> descending = Comparer<int>.Create((left, right) => right.CompareTo(left));

        foreach (ISorter sorter in CreateSorters())
        {
            int[] values = { 1, 3, 2, 5, 4 };
            sorter.Sort(values, 0, values.Length, descending);
            Check.Sequence(new[] { 5, 4, 3, 2, 1 }, values, sorter.GetType().Name);
        }
    }

    private static void RejectInvalidRanges()
    {
        ISorter sorter = new MergeSortTopDown();
        Check.Throws<ArgumentNullException>(() => sorter.Sort<int>(null!, 0, 0));
        Check.Throws<ArgumentOutOfRangeException>(() => sorter.Sort(new[] { 1 }, -1, 1));
        Check.Throws<ArgumentOutOfRangeException>(() => sorter.Sort(new[] { 1 }, 0, -1));
        Check.Throws<ArgumentException>(() => sorter.Sort(new[] { 1 }, 1, 1));
    }
}
