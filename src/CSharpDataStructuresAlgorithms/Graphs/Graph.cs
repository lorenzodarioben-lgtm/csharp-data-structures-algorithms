namespace CSharpDataStructuresAlgorithms.Graphs;

/// <summary>
/// Represents an adjacency-list graph whose node and neighbour enumeration follows insertion order.
/// </summary>
/// <typeparam name="TNode">The type used to identify a node.</typeparam>
public sealed class Graph<TNode> where TNode : notnull
{
    private readonly Dictionary<TNode, List<TNode>> _adjacency;
    private readonly List<TNode> _nodes = [];

    /// <summary>
    /// Initializes a graph.
    /// </summary>
    /// <param name="isDirected">Whether an edge applies only from its source to its destination.</param>
    /// <param name="comparer">The comparer used to identify equivalent nodes.</param>
    public Graph(bool isDirected = true, IEqualityComparer<TNode>? comparer = null)
    {
        IsDirected = isDirected;
        _adjacency = new Dictionary<TNode, List<TNode>>(comparer);
    }

    /// <summary>Gets whether the graph treats edges as directed.</summary>
    public bool IsDirected { get; }

    /// <summary>Gets the number of nodes in the graph.</summary>
    public int NodeCount => _nodes.Count;

    /// <summary>Gets the number of logical edges in the graph.</summary>
    public int EdgeCount { get; private set; }

    /// <summary>Gets the comparer used to identify equivalent nodes.</summary>
    public IEqualityComparer<TNode> NodeComparer => _adjacency.Comparer;

    /// <summary>Gets a snapshot of nodes in insertion order.</summary>
    public IReadOnlyList<TNode> Nodes => _nodes.ToArray();

    /// <summary>Adds a node when it is not already present.</summary>
    /// <returns><see langword="true"/> when a node was added; otherwise, <see langword="false"/>.</returns>
    public bool AddNode(TNode node)
    {
        ValidateNode(node, nameof(node));
        if (_adjacency.ContainsKey(node))
        {
            return false;
        }

        _adjacency.Add(node, []);
        _nodes.Add(node);
        return true;
    }

    /// <summary>Adds an edge when an equivalent edge does not already exist.</summary>
    /// <remarks>Both endpoint nodes must already be present.</remarks>
    /// <returns><see langword="true"/> when an edge was added; otherwise, <see langword="false"/>.</returns>
    public bool AddEdge(TNode source, TNode destination)
    {
        TNode sourceNode = GetCanonicalNode(source, nameof(source));
        TNode destinationNode = GetCanonicalNode(destination, nameof(destination));
        List<TNode> sourceNeighbors = _adjacency[sourceNode];
        List<TNode> destinationNeighbors = _adjacency[destinationNode];

        if (sourceNeighbors.Contains(destinationNode, _adjacency.Comparer))
        {
            return false;
        }

        sourceNeighbors.Add(destinationNode);
        if (!IsDirected && !_adjacency.Comparer.Equals(sourceNode, destinationNode))
        {
            destinationNeighbors.Add(sourceNode);
        }

        EdgeCount++;
        return true;
    }

    /// <summary>Returns whether an equivalent node is present.</summary>
    public bool ContainsNode(TNode node) => node is not null && _adjacency.ContainsKey(node);

    /// <summary>Gets a snapshot of a node's adjacent nodes in insertion order.</summary>
    public IReadOnlyList<TNode> Neighbors(TNode node) => GetNeighbors(node, nameof(node)).ToArray();

    private List<TNode> GetNeighbors(TNode node, string parameterName) => _adjacency[GetCanonicalNode(node, parameterName)];

    internal TNode GetCanonicalNode(TNode node, string parameterName)
    {
        ValidateNode(node, parameterName);
        foreach (TNode existing in _nodes)
        {
            if (_adjacency.Comparer.Equals(existing, node))
            {
                return existing;
            }
        }

        throw new ArgumentException("The node is not present in this graph.", parameterName);
    }

    private static void ValidateNode(TNode node, string parameterName)
    {
        if (node is null)
        {
            throw new ArgumentNullException(parameterName);
        }
    }
}

/// <summary>
/// Represents an adjacency-list graph with finite edge weights and deterministic enumeration.
/// </summary>
/// <typeparam name="TNode">The type used to identify a node.</typeparam>
public sealed class WeightedGraph<TNode> where TNode : notnull
{
    private readonly Dictionary<TNode, List<WeightedEdge<TNode>>> _adjacency;
    private readonly List<TNode> _nodes = [];

    /// <summary>Initializes a weighted graph.</summary>
    public WeightedGraph(bool isDirected = true, IEqualityComparer<TNode>? comparer = null)
    {
        IsDirected = isDirected;
        _adjacency = new Dictionary<TNode, List<WeightedEdge<TNode>>>(comparer);
    }

    /// <summary>Gets whether the graph treats edges as directed.</summary>
    public bool IsDirected { get; }

    /// <summary>Gets the number of nodes in the graph.</summary>
    public int NodeCount => _nodes.Count;

    /// <summary>Gets the number of logical edges in the graph.</summary>
    public int EdgeCount { get; private set; }

    /// <summary>Gets the comparer used to identify equivalent nodes.</summary>
    public IEqualityComparer<TNode> NodeComparer => _adjacency.Comparer;

    /// <summary>Gets a snapshot of nodes in insertion order.</summary>
    public IReadOnlyList<TNode> Nodes => _nodes.ToArray();

    /// <summary>Adds a node when it is not already present.</summary>
    public bool AddNode(TNode node)
    {
        ValidateNode(node, nameof(node));
        if (_adjacency.ContainsKey(node))
        {
            return false;
        }

        _adjacency.Add(node, []);
        _nodes.Add(node);
        return true;
    }

    /// <summary>Adds a finite-weight edge when an equivalent endpoint pair does not already exist.</summary>
    /// <remarks>Negative weights are represented so algorithms can reject them according to their contracts.</remarks>
    public bool AddEdge(TNode source, TNode destination, double weight)
    {
        if (double.IsNaN(weight) || double.IsInfinity(weight))
        {
            throw new ArgumentOutOfRangeException(nameof(weight), "Edge weights must be finite.");
        }

        TNode sourceNode = GetCanonicalNode(source, nameof(source));
        TNode destinationNode = GetCanonicalNode(destination, nameof(destination));
        List<WeightedEdge<TNode>> sourceNeighbors = _adjacency[sourceNode];
        List<WeightedEdge<TNode>> destinationNeighbors = _adjacency[destinationNode];

        if (sourceNeighbors.Any(edge => _adjacency.Comparer.Equals(edge.Destination, destinationNode)))
        {
            return false;
        }

        sourceNeighbors.Add(new WeightedEdge<TNode>(destinationNode, weight));
        if (!IsDirected && !_adjacency.Comparer.Equals(sourceNode, destinationNode))
        {
            destinationNeighbors.Add(new WeightedEdge<TNode>(sourceNode, weight));
        }

        EdgeCount++;
        return true;
    }

    /// <summary>Returns whether an equivalent node is present.</summary>
    public bool ContainsNode(TNode node) => node is not null && _adjacency.ContainsKey(node);

    /// <summary>Gets a snapshot of a node's outgoing weighted edges in insertion order.</summary>
    public IReadOnlyList<WeightedEdge<TNode>> Neighbors(TNode node) => GetNeighbors(node, nameof(node)).ToArray();

    private List<WeightedEdge<TNode>> GetNeighbors(TNode node, string parameterName) => _adjacency[GetCanonicalNode(node, parameterName)];

    internal TNode GetCanonicalNode(TNode node, string parameterName)
    {
        ValidateNode(node, parameterName);
        foreach (TNode existing in _nodes)
        {
            if (_adjacency.Comparer.Equals(existing, node))
            {
                return existing;
            }
        }

        throw new ArgumentException("The node is not present in this graph.", parameterName);
    }

    private static void ValidateNode(TNode node, string parameterName)
    {
        if (node is null)
        {
            throw new ArgumentNullException(parameterName);
        }
    }
}

/// <summary>Describes a weighted edge leading to <see cref="Destination"/>.</summary>
/// <typeparam name="TNode">The type used to identify a node.</typeparam>
public readonly record struct WeightedEdge<TNode>(TNode Destination, double Weight);
