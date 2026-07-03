namespace CSharpDataStructuresAlgorithms.Sorting;

/// <summary>
/// Defines an in-place sorting algorithm that can sort a selected array range.
/// </summary>
public interface ISorter
{
    void Sort<T>(T[] array, int index, int length, IComparer<T>? comparer = null)
        where T : IComparable<T>;
}
