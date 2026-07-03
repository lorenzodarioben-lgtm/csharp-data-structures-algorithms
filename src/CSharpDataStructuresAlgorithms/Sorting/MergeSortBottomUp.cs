namespace CSharpDataStructuresAlgorithms.Sorting;

/// <summary>
/// Stable iterative merge sort that merges adjacent runs of size 1, 2, 4 and so on.
/// </summary>
public sealed class MergeSortBottomUp : ISorter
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
        int rangeEnd = index + length;

        for (int width = 1; width < length; width *= 2)
        {
            for (int low = index; low < rangeEnd; low += 2 * width)
            {
                int middle = Math.Min(low + width - 1, rangeEnd - 1);
                int high = Math.Min(low + (2 * width) - 1, rangeEnd - 1);

                if (middle < high)
                {
                    Merge(array, auxiliary, low, middle, high, order);
                }
            }
        }
    }

    private static void Merge<T>(T[] array, T[] auxiliary, int low, int middle, int high, IComparer<T> comparer)
        where T : IComparable<T>
    {
        int count = high - low + 1;
        for (int i = 0; i < count; i++)
        {
            auxiliary[i] = array[low + i];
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
