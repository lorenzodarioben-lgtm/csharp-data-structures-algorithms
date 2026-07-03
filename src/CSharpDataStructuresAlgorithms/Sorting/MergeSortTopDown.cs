namespace CSharpDataStructuresAlgorithms.Sorting;

/// <summary>
/// Stable recursive merge sort using one auxiliary buffer for the requested range.
/// </summary>
public sealed class MergeSortTopDown : ISorter
{
    public void Sort<T>(T[] array, int index, int length, IComparer<T>? comparer = null)
        where T : IComparable<T>
    {
        IComparer<T> order = SortGuard.Validate(array, index, length, comparer);
        if (length <= 1)
        {
            return;
        }

        T[] auxiliary = new T[length];
        SplitAndSort(array, auxiliary, index, index + length - 1, order);
    }

    private static void SplitAndSort<T>(T[] array, T[] auxiliary, int low, int high, IComparer<T> comparer)
        where T : IComparable<T>
    {
        if (low >= high)
        {
            return;
        }

        int middle = low + ((high - low) / 2);
        SplitAndSort(array, auxiliary, low, middle, comparer);
        SplitAndSort(array, auxiliary, middle + 1, high, comparer);
        Merge(array, auxiliary, low, middle, high, comparer);
    }

    private static void Merge<T>(T[] array, T[] auxiliary, int low, int middle, int high, IComparer<T> comparer)
        where T : IComparable<T>
    {
        for (int i = low; i <= high; i++)
        {
            auxiliary[i - low] = array[i];
        }

        int left = 0;
        int leftEnd = middle - low;
        int right = leftEnd + 1;
        int rightEnd = high - low;
        int destination = low;

        while (left <= leftEnd && right <= rightEnd)
        {
            if (comparer.Compare(auxiliary[left], auxiliary[right]) <= 0)
            {
                array[destination++] = auxiliary[left++];
            }
            else
            {
                array[destination++] = auxiliary[right++];
            }
        }

        while (left <= leftEnd)
        {
            array[destination++] = auxiliary[left++];
        }

        while (right <= rightEnd)
        {
            array[destination++] = auxiliary[right++];
        }
    }
}
