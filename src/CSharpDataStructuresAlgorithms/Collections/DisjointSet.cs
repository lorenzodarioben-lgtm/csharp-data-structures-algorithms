namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>Maintains disjoint sets with path compression and union by rank.</summary>
/// <typeparam name="T">The type used to identify set members.</typeparam>
public sealed class DisjointSet<T> where T : notnull
{
    private readonly Dictionary<T, Node> _nodes;

    /// <summary>Initializes an empty disjoint-set collection.</summary>
    public DisjointSet(IEqualityComparer<T>? comparer = null)
    {
        _nodes = new Dictionary<T, Node>(comparer);
    }

    /// <summary>Gets the number of registered elements.</summary>
    public int Count => _nodes.Count;

    /// <summary>Gets the number of independent components.</summary>
    public int ComponentCount { get; private set; }

    /// <summary>Adds an element as a singleton set when it is not already registered.</summary>
    public bool MakeSet(T element)
    {
        ValidateElement(element, nameof(element));
        if (_nodes.ContainsKey(element))
        {
            return false;
        }

        _nodes.Add(element, new Node(element));
        ComponentCount++;
        return true;
    }

    /// <summary>Finds the canonical representative of an element's component.</summary>
    /// <remarks>Runs in amortized O(α(n)) time through path compression.</remarks>
    public T Find(T element) => FindRoot(element, nameof(element));

    /// <summary>Combines the components containing two registered elements.</summary>
    /// <returns><see langword="true"/> when two components were merged; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Runs in amortized O(α(n)) time through path compression and union by rank.</remarks>
    public bool Union(T first, T second)
    {
        T firstRoot = FindRoot(first, nameof(first));
        T secondRoot = FindRoot(second, nameof(second));
        if (_nodes.Comparer.Equals(firstRoot, secondRoot))
        {
            return false;
        }

        Node firstNode = _nodes[firstRoot];
        Node secondNode = _nodes[secondRoot];
        if (firstNode.Rank < secondNode.Rank)
        {
            firstNode.Parent = secondRoot;
        }
        else if (firstNode.Rank > secondNode.Rank)
        {
            secondNode.Parent = firstRoot;
        }
        else
        {
            secondNode.Parent = firstRoot;
            firstNode.Rank++;
        }

        ComponentCount--;
        return true;
    }

    /// <summary>Returns whether two registered elements belong to the same component.</summary>
    public bool AreConnected(T first, T second) => _nodes.Comparer.Equals(FindRoot(first, nameof(first)), FindRoot(second, nameof(second)));

    private T FindRoot(T element, string parameterName)
    {
        Node elementNode = GetNode(element, parameterName);
        T root = elementNode.Element;
        while (!_nodes.Comparer.Equals(root, _nodes[root].Parent))
        {
            root = _nodes[root].Parent;
        }

        T current = elementNode.Element;
        while (!_nodes.Comparer.Equals(current, root))
        {
            Node currentNode = _nodes[current];
            T parent = currentNode.Parent;
            currentNode.Parent = root;
            current = parent;
        }

        return root;
    }

    private Node GetNode(T element, string parameterName)
    {
        ValidateElement(element, parameterName);
        if (!_nodes.TryGetValue(element, out Node? node))
        {
            throw new ArgumentException("The element is not registered in this disjoint set.", parameterName);
        }

        return node;
    }

    private static void ValidateElement(T element, string parameterName)
    {
        if (element is null)
        {
            throw new ArgumentNullException(parameterName);
        }
    }

    private sealed class Node(T element)
    {
        public T Element { get; } = element;

        public T Parent { get; set; } = element;

        public int Rank { get; set; }
    }
}
