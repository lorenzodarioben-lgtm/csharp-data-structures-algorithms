using System.Text;
using CSharpDataStructuresAlgorithms.Sorting;

namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>
/// Generic dynamic array with indexed access, insertion, removal, sorting and binary search support.
/// </summary>
public sealed class Vector<T> where T : IComparable<T>
{
    private const int DefaultCapacity = 10;
    private T[] _items;

    public Vector()
        : this(DefaultCapacity)
    {
    }

    public Vector(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative.");
        }

        _items = new T[capacity == 0 ? DefaultCapacity : capacity];
    }

    public int Count { get; private set; }

    public int Capacity => _items.Length;

    public T this[int index]
    {
        get
        {
            ValidateExistingIndex(index);
            return _items[index];
        }
        set
        {
            ValidateExistingIndex(index);
            _items[index] = value;
        }
    }

    public void Add(T item)
    {
        EnsureCapacity(Count + 1);
        _items[Count++] = item;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Insert index must be within the vector bounds.");
        }

        EnsureCapacity(Count + 1);
        for (int i = Count; i > index; i--)
        {
            _items[i] = _items[i - 1];
        }

        _items[index] = item;
        Count++;
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index < 0)
        {
            return false;
        }

        RemoveAt(index);
        return true;
    }

    public void RemoveAt(int index)
    {
        ValidateExistingIndex(index);

        for (int i = index; i < Count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        Count--;
        _items[Count] = default!;
    }

    public void Clear()
    {
        Array.Clear(_items, 0, Count);
        Count = 0;
    }

    public int IndexOf(T item)
    {
        EqualityComparer<T> equality = EqualityComparer<T>.Default;
        for (int i = 0; i < Count; i++)
        {
            if (equality.Equals(_items[i], item))
            {
                return i;
            }
        }

        return -1;
    }

    public bool Contains(T item) => IndexOf(item) >= 0;

    public void Sort() => Array.Sort(_items, 0, Count);

    public void Sort(IComparer<T>? comparer) => Array.Sort(_items, 0, Count, comparer ?? Comparer<T>.Default);

    public void Sort(ISorter? sorter, IComparer<T>? comparer = null)
    {
        if (sorter is null)
        {
            Sort(comparer);
            return;
        }

        sorter.Sort(_items, 0, Count, comparer ?? Comparer<T>.Default);
    }

    /// <summary>
    /// Searches a vector that is already sorted under the supplied comparer.
    /// </summary>
    public int BinarySearch(T item, IComparer<T>? comparer = null)
    {
        IComparer<T> order = comparer ?? Comparer<T>.Default;
        int left = 0;
        int right = Count - 1;

        while (left <= right)
        {
            int middle = left + ((right - left) / 2);
            int comparison = order.Compare(item, _items[middle]);

            if (comparison == 0)
            {
                return middle;
            }

            if (comparison < 0)
            {
                right = middle - 1;
            }
            else
            {
                left = middle + 1;
            }
        }

        return -1;
    }

    public T[] ToArray()
    {
        T[] result = new T[Count];
        Array.Copy(_items, result, Count);
        return result;
    }

    public override string ToString()
    {
        StringBuilder builder = new("[");
        for (int i = 0; i < Count; i++)
        {
            if (i > 0)
            {
                builder.Append(',');
            }

            builder.Append(_items[i]);
        }

        builder.Append(']');
        return builder.ToString();
    }

    private void EnsureCapacity(int requiredCapacity)
    {
        if (requiredCapacity <= _items.Length)
        {
            return;
        }

        int nextCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;
        if (nextCapacity < requiredCapacity)
        {
            nextCapacity = requiredCapacity;
        }

        Array.Resize(ref _items, nextCapacity);
    }

    private void ValidateExistingIndex(int index)
    {
        if ((uint)index >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index must refer to an existing vector element.");
        }
    }
}
