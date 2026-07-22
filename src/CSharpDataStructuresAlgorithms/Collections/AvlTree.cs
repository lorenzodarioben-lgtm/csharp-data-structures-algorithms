namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>Stores unique values in a self-balancing binary search tree.</summary>
/// <typeparam name="T">The value type ordered by the supplied comparer.</typeparam>
public sealed class AvlTree<T> where T : notnull
{
    private readonly IComparer<T> _comparer;
    private Node? _root;

    /// <summary>Initializes an AVL tree using the supplied ordering comparer.</summary>
    public AvlTree(IComparer<T>? comparer = null)
    {
        _comparer = comparer ?? Comparer<T>.Default;
    }

    /// <summary>Gets the number of values stored in the tree.</summary>
    public int Count { get; private set; }

    /// <summary>Gets the number of nodes on the longest root-to-leaf path, or zero for an empty tree.</summary>
    public int Height => HeightOf(_root);

    /// <summary>Adds a value when an equivalent value is not already present.</summary>
    /// <returns><see langword="true"/> when the value was added; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Runs in O(log n) time.</remarks>
    public bool Add(T value)
    {
        ValidateValue(value, nameof(value));
        bool added = false;
        _root = Insert(_root, value, ref added);
        if (added)
        {
            Count++;
        }

        return added;
    }

    /// <summary>Returns whether an equivalent value is present.</summary>
    /// <remarks>Runs in O(log n) time.</remarks>
    public bool Contains(T value)
    {
        ValidateValue(value, nameof(value));
        Node? current = _root;
        while (current is not null)
        {
            int comparison = _comparer.Compare(value, current.Value);
            if (comparison == 0)
            {
                return true;
            }

            current = comparison < 0 ? current.Left : current.Right;
        }

        return false;
    }

    /// <summary>Removes a value when it is present.</summary>
    /// <returns><see langword="true"/> when a value was removed; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Runs in O(log n) time.</remarks>
    public bool Remove(T value)
    {
        ValidateValue(value, nameof(value));
        bool removed = false;
        _root = Remove(_root, value, ref removed);
        if (removed)
        {
            Count--;
        }

        return removed;
    }

    /// <summary>Returns a snapshot of values in comparer order.</summary>
    /// <remarks>Runs in O(n) time and uses O(h) traversal space.</remarks>
    public IReadOnlyList<T> InOrder()
    {
        List<T> values = new(Count);
        Stack<Node> pending = new();
        Node? current = _root;

        while (current is not null || pending.Count > 0)
        {
            while (current is not null)
            {
                pending.Push(current);
                current = current.Left;
            }

            current = pending.Pop();
            values.Add(current.Value);
            current = current.Right;
        }

        return values;
    }

    /// <summary>Validates binary-search ordering, cached heights, and AVL balance constraints.</summary>
    public bool ValidateInvariants()
    {
        bool valid = true;
        Validate(_root, false, default!, false, default!, ref valid);
        return valid;
    }

    private Node Insert(Node? node, T value, ref bool added)
    {
        if (node is null)
        {
            added = true;
            return new Node(value);
        }

        int comparison = _comparer.Compare(value, node.Value);
        if (comparison < 0)
        {
            node.Left = Insert(node.Left, value, ref added);
        }
        else if (comparison > 0)
        {
            node.Right = Insert(node.Right, value, ref added);
        }
        else
        {
            return node;
        }

        return Balance(node);
    }

    private Node? Remove(Node? node, T value, ref bool removed)
    {
        if (node is null)
        {
            return null;
        }

        int comparison = _comparer.Compare(value, node.Value);
        if (comparison < 0)
        {
            node.Left = Remove(node.Left, value, ref removed);
        }
        else if (comparison > 0)
        {
            node.Right = Remove(node.Right, value, ref removed);
        }
        else
        {
            removed = true;
            if (node.Left is null)
            {
                return node.Right;
            }

            if (node.Right is null)
            {
                return node.Left;
            }

            Node successor = FindMinimum(node.Right);
            node.Value = successor.Value;
            bool successorRemoved = false;
            node.Right = Remove(node.Right, successor.Value, ref successorRemoved);
        }

        return Balance(node);
    }

    private static Node FindMinimum(Node node)
    {
        while (node.Left is not null)
        {
            node = node.Left;
        }

        return node;
    }

    private static int HeightOf(Node? node) => node?.Height ?? 0;

    private static void UpdateHeight(Node node) => node.Height = Math.Max(HeightOf(node.Left), HeightOf(node.Right)) + 1;

    private static int BalanceFactor(Node node) => HeightOf(node.Left) - HeightOf(node.Right);

    private static Node Balance(Node node)
    {
        UpdateHeight(node);
        int balance = BalanceFactor(node);
        if (balance > 1)
        {
            if (BalanceFactor(node.Left!) < 0)
            {
                node.Left = RotateLeft(node.Left!);
            }

            return RotateRight(node);
        }

        if (balance < -1)
        {
            if (BalanceFactor(node.Right!) > 0)
            {
                node.Right = RotateRight(node.Right!);
            }

            return RotateLeft(node);
        }

        return node;
    }

    private static Node RotateLeft(Node root)
    {
        Node pivot = root.Right!;
        root.Right = pivot.Left;
        pivot.Left = root;
        UpdateHeight(root);
        UpdateHeight(pivot);
        return pivot;
    }

    private static Node RotateRight(Node root)
    {
        Node pivot = root.Left!;
        root.Left = pivot.Right;
        pivot.Right = root;
        UpdateHeight(root);
        UpdateHeight(pivot);
        return pivot;
    }

    private int Validate(Node? node, bool hasLower, T lower, bool hasUpper, T upper, ref bool valid)
    {
        if (node is null)
        {
            return 0;
        }

        if ((hasLower && _comparer.Compare(node.Value, lower) <= 0) ||
            (hasUpper && _comparer.Compare(node.Value, upper) >= 0))
        {
            valid = false;
        }

        int leftHeight = Validate(node.Left, hasLower, lower, true, node.Value, ref valid);
        int rightHeight = Validate(node.Right, true, node.Value, hasUpper, upper, ref valid);
        int expectedHeight = Math.Max(leftHeight, rightHeight) + 1;
        if (node.Height != expectedHeight || Math.Abs(leftHeight - rightHeight) > 1)
        {
            valid = false;
        }

        return expectedHeight;
    }

    private static void ValidateValue(T value, string parameterName)
    {
        if (value is null)
        {
            throw new ArgumentNullException(parameterName);
        }
    }

    private sealed class Node(T value)
    {
        public T Value { get; set; } = value;

        public Node? Left { get; set; }

        public Node? Right { get; set; }

        public int Height { get; set; } = 1;
    }
}
