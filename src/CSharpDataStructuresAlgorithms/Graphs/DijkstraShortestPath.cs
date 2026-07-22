using CSharpDataStructuresAlgorithms.Collections;

namespace CSharpDataStructuresAlgorithms.Graphs;

/// <summary>Computes shortest paths in finite, non-negative weighted graphs.</summary>
public static class DijkstraShortestPath
{
    /// <summary>Computes the shortest distance and route from a source to every graph node.</summary>
    /// <remarks>Runs in O((V + E) log V) time and uses O(V) additional space.</remarks>
    /// <exception cref="ArgumentException">Thrown when the graph contains a negative edge weight.</exception>
    public static ShortestPathResult<TNode> FindShortestPaths<TNode>(WeightedGraph<TNode> graph, TNode source)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(graph);
        TNode start = graph.GetCanonicalNode(source, nameof(source));
        ValidateNonNegativeWeights(graph);

        Dictionary<TNode, double> distances = new(graph.NodeComparer);
        Dictionary<TNode, TNode> predecessors = new(graph.NodeComparer);
        foreach (TNode node in graph.Nodes)
        {
            distances[node] = double.PositiveInfinity;
        }

        distances[start] = 0;
        Heap<double, TNode> frontier = new();
        frontier.Insert(0, start);

        while (!frontier.IsEmpty)
        {
            IHeapNode<double, TNode> next = frontier.Delete();
            TNode current = next.Value;
            double currentDistance = next.Key;
            if (currentDistance != distances[current])
            {
                continue;
            }

            foreach (WeightedEdge<TNode> edge in graph.Neighbors(current))
            {
                double candidateDistance = currentDistance + edge.Weight;
                if (candidateDistance >= distances[edge.Destination])
                {
                    continue;
                }

                distances[edge.Destination] = candidateDistance;
                predecessors[edge.Destination] = current;
                frontier.Insert(candidateDistance, edge.Destination);
            }
        }

        return new ShortestPathResult<TNode>(start, graph.Nodes, graph.NodeComparer, distances, predecessors);
    }

    private static void ValidateNonNegativeWeights<TNode>(WeightedGraph<TNode> graph)
        where TNode : notnull
    {
        foreach (TNode node in graph.Nodes)
        {
            if (graph.Neighbors(node).Any(edge => edge.Weight < 0))
            {
                throw new ArgumentException("Dijkstra's algorithm requires all edge weights to be non-negative.", nameof(graph));
            }
        }
    }
}

/// <summary>Contains the shortest-path distances and reconstructed routes from one source node.</summary>
/// <typeparam name="TNode">The type used to identify graph nodes.</typeparam>
public sealed class ShortestPathResult<TNode> where TNode : notnull
{
    private readonly IReadOnlyList<TNode> _nodes;
    private readonly IEqualityComparer<TNode> _comparer;
    private readonly IReadOnlyDictionary<TNode, double> _distances;
    private readonly IReadOnlyDictionary<TNode, TNode> _predecessors;

    internal ShortestPathResult(
        TNode source,
        IReadOnlyList<TNode> nodes,
        IEqualityComparer<TNode> comparer,
        IReadOnlyDictionary<TNode, double> distances,
        IReadOnlyDictionary<TNode, TNode> predecessors)
    {
        Source = source;
        _nodes = nodes.ToArray();
        _comparer = comparer;
        _distances = new Dictionary<TNode, double>(distances, comparer);
        _predecessors = new Dictionary<TNode, TNode>(predecessors, comparer);
    }

    /// <summary>Gets the source node used to calculate this result.</summary>
    public TNode Source { get; }

    /// <summary>Gets a snapshot of shortest distances keyed by their canonical graph node.</summary>
    public IReadOnlyDictionary<TNode, double> Distances => _distances;

    /// <summary>Returns whether the destination is reachable from <see cref="Source"/>.</summary>
    public bool IsReachable(TNode destination) => !double.IsPositiveInfinity(GetDistance(destination));

    /// <summary>Gets the shortest distance, or positive infinity when the destination is unreachable.</summary>
    public double GetDistance(TNode destination) => _distances[GetCanonicalNode(destination, nameof(destination))];

    /// <summary>Returns the shortest route, or an empty sequence when the destination is unreachable.</summary>
    public IReadOnlyList<TNode> GetPath(TNode destination)
    {
        TNode current = GetCanonicalNode(destination, nameof(destination));
        if (double.IsPositiveInfinity(_distances[current]))
        {
            return [];
        }

        List<TNode> path = [current];
        while (!_comparer.Equals(current, Source))
        {
            current = _predecessors[current];
            path.Add(current);
        }

        path.Reverse();
        return path;
    }

    private TNode GetCanonicalNode(TNode node, string parameterName)
    {
        if (node is null)
        {
            throw new ArgumentNullException(parameterName);
        }

        foreach (TNode existing in _nodes)
        {
            if (_comparer.Equals(existing, node))
            {
                return existing;
            }
        }

        throw new ArgumentException("The node is not present in the graph used for this result.", parameterName);
    }
}
