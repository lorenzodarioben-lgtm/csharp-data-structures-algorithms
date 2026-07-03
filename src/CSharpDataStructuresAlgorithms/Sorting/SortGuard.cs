namespace CSharpDataStructuresAlgorithms.Sorting;

internal static class SortGuard
{
    public static IComparer<T> Validate<T>(T[] array, int index, int length, IComparer<T>? comparer)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(array);

        if (index < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index must be non-negative.");
        }

        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be non-negative.");
        }

        if (index > array.Length - length)
        {
            throw new ArgumentException("The requested range exceeds the array bounds.");
        }

        return comparer ?? Comparer<T>.Default;
    }
}
