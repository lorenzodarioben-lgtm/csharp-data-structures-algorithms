using System.Text;

namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>
/// Binary heap backed by a one-based array layout. The supplied comparer controls whether it behaves as a min-heap or max-heap.
/// </summary>
public sealed class Heap<TKey, TValue> where TKey : IComparable<TKey>
{
    private readonly IComparer<TKey> _comparer;
    private readonly List<Node> _items = new() { new Node(default!, default!, 0) };

    public Heap(IComparer<TKey>? comparer = null)
    {
        _comparer = comparer ?? Comparer<TKey>.Default;
    }

    public int Count { get; private set; }

    public bool IsEmpty => Count == 0;

    public IHeapNode<TKey, TValue> Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("The heap is empty.");
        }

        return _items[1];
    }

    public IHeapNode<TKey, TValue> Insert(TKey key, TValue value)
    {
        Count++;
        Node node = new(key, value, Count);
        _items.Add(node);
        UpHeap(Count);
        return node;
    }

    public IHeapNode<TKey, TValue> Delete()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("The heap is empty.");
        }

        Node root = _items[1];
        if (Count == 1)
        {
            _items.RemoveAt(1);
            Count = 0;
        }
        else
        {
            _items[1] = _items[Count];
            _items[1].Position = 1;
            _items.RemoveAt(Count);
            Count--;
            DownHeap(1);
        }

        root.Position = -1;
        return root;
    }

    public IHeapNode<TKey, TValue>[] BuildHeap(IReadOnlyList<TKey> keys, IReadOnlyList<TValue> values)
    {
        ArgumentNullException.ThrowIfNull(keys);
        ArgumentNullException.ThrowIfNull(values);

        if (Count != 0)
        {
            throw new InvalidOperationException("BuildHeap requires an empty heap.");
        }

        if (keys.Count != values.Count)
        {
            throw new ArgumentException("Keys and values must have the same length.");
        }

        IHeapNode<TKey, TValue>[] handles = new IHeapNode<TKey, TValue>[keys.Count];
        for (int i = 0; i < keys.Count; i++)
        {
            Node node = new(keys[i], values[i], i + 1);
            _items.Add(node);
            handles[i] = node;
        }

        Count = keys.Count;
        for (int i = Count / 2; i >= 1; i--)
        {
            DownHeap(i);
        }

        return handles;
    }

    /// <summary>
    /// Moves an existing heap node toward the root according to the heap comparer.
    /// </summary>
    public void DecreaseKey(IHeapNode<TKey, TValue> node, TKey newKey)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node is not Node realNode)
        {
            throw new InvalidOperationException("The node was not produced by this heap.");
        }

        int position = realNode.Position;
        if (position < 1 || position > Count || !ReferenceEquals(_items[position], realNode))
        {
            throw new InvalidOperationException("The node is no longer part of this heap.");
        }

        if (_comparer.Compare(newKey, realNode.Key) > 0)
        {
            throw new ArgumentException("The new key would move the node away from the heap root.", nameof(newKey));
        }

        realNode.Key = newKey;
        UpHeap(position);
    }

    public void Clear()
    {
        for (int i = 1; i <= Count; i++)
        {
            _items[i].Position = -1;
        }

        _items.Clear();
        _items.Add(new Node(default!, default!, 0));
        Count = 0;
    }

    public override string ToString()
    {
        StringBuilder builder = new("[");
        for (int i = 1; i <= Count; i++)
        {
            if (i > 1)
            {
                builder.Append(',');
            }

            builder.Append(_items[i]);
        }

        builder.Append(']');
        return builder.ToString();
    }

    private void UpHeap(int position)
    {
        while (position > 1)
        {
            int parent = position / 2;
            if (_comparer.Compare(_items[position].Key, _items[parent].Key) >= 0)
            {
                break;
            }

            Swap(position, parent);
            position = parent;
        }
    }

    private void DownHeap(int position)
    {
        while (true)
        {
            int left = position * 2;
            int right = left + 1;
            int best = position;

            if (left <= Count && _comparer.Compare(_items[left].Key, _items[best].Key) < 0)
            {
                best = left;
            }

            if (right <= Count && _comparer.Compare(_items[right].Key, _items[best].Key) < 0)
            {
                best = right;
            }

            if (best == position)
            {
                return;
            }

            Swap(position, best);
            position = best;
        }
    }

    private void Swap(int first, int second)
    {
        (_items[first], _items[second]) = (_items[second], _items[first]);
        _items[first].Position = first;
        _items[second].Position = second;
    }

    private sealed class Node : IHeapNode<TKey, TValue>
    {
        public Node(TKey key, TValue value, int position)
        {
            Key = key;
            Value = value;
            Position = position;
        }

        public TKey Key { get; set; }

        public TValue Value { get; }

        public int Position { get; set; }

        public override string ToString() => $"({Key},{Value},{Position})";
    }
}
