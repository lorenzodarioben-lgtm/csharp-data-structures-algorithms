namespace CSharpDataStructuresAlgorithms.Sorting;

/// <summary>
/// In-place quicksort that chooses a random pivot before partitioning each range.
/// </summary>
public sealed class RandomizedQuickSort : ISorter
{
    private readonly Random _random;

    public RandomizedQuickSort()
        : this(new Random())
    {
    }

    public RandomizedQuickSort(int seed)
        : this(new Random(seed))
    {
    }

    private RandomizedQuickSort(Random random)
    {
        _random = random;
    }

    public void Sort<T>(T[] array, int index, int length, IComparer<T>? comparer = null)
        where T : IComparable<T>
    {
        IComparer<T> order = SortGuard.Validate(array, index, length, comparer);
        if (length <= 1)
        {
            return;
        }

        SortRange(array, index, index + length - 1, order);
    }

    private void SortRange<T>(T[] array, int low, int high, IComparer<T> comparer)
        where T : IComparable<T>
    {
        if (low >= high)
        {
            return;
        }

        int pivotIndex = _random.Next(low, high + 1);
        Swap(array, pivotIndex, high);
        int pivotFinalIndex = Partition(array, low, high, comparer);

        SortRange(array, low, pivotFinalIndex - 1, comparer);
        SortRange(array, pivotFinalIndex + 1, high, comparer);
    }

    private static int Partition<T>(T[] array, int low, int high, IComparer<T> comparer)
        where T : IComparable<T>
    {
        T pivot = array[high];
        int storeIndex = low;

        for (int scan = low; scan < high; scan++)
        {
            if (comparer.Compare(array[scan], pivot) <= 0)
            {
                Swap(array, scan, storeIndex);
                storeIndex++;
            }
        }

        Swap(array, storeIndex, high);
        return storeIndex;
    }

    private static void Swap<T>(T[] array, int first, int second)
    {
        if (first == second)
        {
            return;
        }

        (array[first], array[second]) = (array[second], array[first]);
    }
}
