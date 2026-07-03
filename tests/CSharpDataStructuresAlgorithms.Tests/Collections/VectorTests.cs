using CSharpDataStructuresAlgorithms.Collections;
using CSharpDataStructuresAlgorithms.Sorting;

namespace CSharpDataStructuresAlgorithms.Tests;

internal static class VectorTests
{
    public static void Register(TestRunner runner)
    {
        runner.Run("Vector supports add, insert, remove and indexing", AddInsertRemoveAndIndex);
        runner.Run("Vector searches sorted data with default and custom comparers", BinarySearchUsesComparerOrdering);
        runner.Run("Vector delegates to custom sorting algorithms", SortUsesCustomSorter);
        runner.Run("Vector rejects invalid indexes and capacities", RejectsInvalidArguments);
    }

    private static void AddInsertRemoveAndIndex()
    {
        Vector<int> vector = new(2);
        vector.Add(10);
        vector.Add(30);
        vector.Insert(1, 20);

        Check.Equal(3, vector.Count);
        Check.True(vector.Capacity >= 3);
        Check.Sequence(new[] { 10, 20, 30 }, vector.ToArray());
        Check.Equal(1, vector.IndexOf(20));
        Check.True(vector.Contains(30));

        vector[1] = 25;
        Check.Sequence(new[] { 10, 25, 30 }, vector.ToArray());
        Check.True(vector.Remove(25));
        Check.False(vector.Remove(99));
        vector.RemoveAt(0);
        Check.Sequence(new[] { 30 }, vector.ToArray());

        vector.Clear();
        Check.Equal(0, vector.Count);
    }

    private static void BinarySearchUsesComparerOrdering()
    {
        Vector<int> ascending = new();
        foreach (int value in new[] { 1, 3, 5, 7, 9 })
        {
            ascending.Add(value);
        }

        Check.Equal(2, ascending.BinarySearch(5));
        Check.Equal(-1, ascending.BinarySearch(6));

        IComparer<int> descendingComparer = Comparer<int>.Create((left, right) => right.CompareTo(left));
        Vector<int> descending = new();
        foreach (int value in new[] { 9, 7, 5, 3, 1 })
        {
            descending.Add(value);
        }

        Check.Equal(1, descending.BinarySearch(7, descendingComparer));
        Check.Equal(-1, descending.BinarySearch(8, descendingComparer));
    }

    private static void SortUsesCustomSorter()
    {
        Vector<int> vector = new();
        foreach (int value in new[] { 5, 1, 4, 1, 3 })
        {
            vector.Add(value);
        }

        vector.Sort(new MergeSortTopDown());
        Check.Sequence(new[] { 1, 1, 3, 4, 5 }, vector.ToArray());

        IComparer<int> descendingComparer = Comparer<int>.Create((left, right) => right.CompareTo(left));
        vector.Sort(new RandomizedQuickSort(123), descendingComparer);
        Check.Sequence(new[] { 5, 4, 3, 1, 1 }, vector.ToArray());
    }

    private static void RejectsInvalidArguments()
    {
        Check.Throws<ArgumentOutOfRangeException>(() => new Vector<int>(-1));

        Vector<int> vector = new();
        vector.Add(1);

        Check.Throws<ArgumentOutOfRangeException>(() => _ = vector[-1]);
        Check.Throws<ArgumentOutOfRangeException>(() => vector[1] = 2);
        Check.Throws<ArgumentOutOfRangeException>(() => vector.Insert(3, 2));
        Check.Throws<ArgumentOutOfRangeException>(() => vector.RemoveAt(2));
    }
}
