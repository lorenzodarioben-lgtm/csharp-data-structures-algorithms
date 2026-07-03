using System.Text;

namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>
/// Doubly linked list implemented with head and tail sentinel nodes.
/// </summary>
public sealed class DoublyLinkedList<T>
{
    private readonly Node _head;
    private readonly Node _tail;

    public DoublyLinkedList()
    {
        _head = new Node(default!, this);
        _tail = new Node(default!, this);
        _head.Next = _tail;
        _tail.Previous = _head;
    }

    public int Count { get; private set; }

    public IDoublyLinkedListNode<T>? First => Count == 0 ? null : _head.Next;

    public IDoublyLinkedListNode<T>? Last => Count == 0 ? null : _tail.Previous;

    public IDoublyLinkedListNode<T>? Before(IDoublyLinkedListNode<T> node)
    {
        Node current = ValidateNode(node, nameof(node));
        return ReferenceEquals(current.Previous, _head) ? null : current.Previous;
    }

    public IDoublyLinkedListNode<T>? After(IDoublyLinkedListNode<T> node)
    {
        Node current = ValidateNode(node, nameof(node));
        return ReferenceEquals(current.Next, _tail) ? null : current.Next;
    }

    public IDoublyLinkedListNode<T> AddFirst(T value) => AddBetween(value, _head, _head.Next!);

    public IDoublyLinkedListNode<T> AddLast(T value) => AddBetween(value, _tail.Previous!, _tail);

    public IDoublyLinkedListNode<T> AddBefore(IDoublyLinkedListNode<T> before, T value)
    {
        Node anchor = ValidateNode(before, nameof(before));
        return AddBetween(value, anchor.Previous!, anchor);
    }

    public IDoublyLinkedListNode<T> AddAfter(IDoublyLinkedListNode<T> after, T value)
    {
        Node anchor = ValidateNode(after, nameof(after));
        return AddBetween(value, anchor, anchor.Next!);
    }

    public IDoublyLinkedListNode<T>? Find(T value)
    {
        EqualityComparer<T> equality = EqualityComparer<T>.Default;
        for (Node current = _head.Next!; !ReferenceEquals(current, _tail); current = current.Next!)
        {
            if (equality.Equals(current.Value, value))
            {
                return current;
            }
        }

        return null;
    }

    public void Remove(IDoublyLinkedListNode<T> node)
    {
        Node target = ValidateNode(node, nameof(node));
        target.Previous!.Next = target.Next;
        target.Next!.Previous = target.Previous;
        target.Previous = null;
        target.Next = null;
        target.Owner = null;
        Count--;
    }

    public void RemoveFirst()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Cannot remove from an empty list.");
        }

        Remove(_head.Next!);
    }

    public void RemoveLast()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Cannot remove from an empty list.");
        }

        Remove(_tail.Previous!);
    }

    public void Clear()
    {
        Node current = _head.Next!;
        while (!ReferenceEquals(current, _tail))
        {
            Node next = current.Next!;
            current.Previous = null;
            current.Next = null;
            current.Owner = null;
            current = next;
        }

        _head.Next = _tail;
        _tail.Previous = _head;
        Count = 0;
    }

    public T[] ToArray()
    {
        T[] result = new T[Count];
        int index = 0;
        for (Node current = _head.Next!; !ReferenceEquals(current, _tail); current = current.Next!)
        {
            result[index++] = current.Value;
        }

        return result;
    }

    public override string ToString()
    {
        StringBuilder builder = new("[");
        bool first = true;
        for (Node current = _head.Next!; !ReferenceEquals(current, _tail); current = current.Next!)
        {
            if (!first)
            {
                builder.Append(',');
            }

            builder.Append(current.Value);
            first = false;
        }

        builder.Append(']');
        return builder.ToString();
    }

    private Node AddBetween(T value, Node previous, Node next)
    {
        Node node = new(value, this)
        {
            Previous = previous,
            Next = next
        };

        previous.Next = node;
        next.Previous = node;
        Count++;
        return node;
    }

    private Node ValidateNode(IDoublyLinkedListNode<T> node, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(node, parameterName);

        if (node is not Node realNode || !ReferenceEquals(realNode.Owner, this) || realNode.Previous is null || realNode.Next is null)
        {
            throw new InvalidOperationException("The node is not an active member of this list.");
        }

        return realNode;
    }

    private sealed class Node : IDoublyLinkedListNode<T>
    {
        public Node(T value, DoublyLinkedList<T> owner)
        {
            Value = value;
            Owner = owner;
        }

        public T Value { get; }

        public Node? Previous { get; set; }

        public Node? Next { get; set; }

        public DoublyLinkedList<T>? Owner { get; set; }
    }
}
