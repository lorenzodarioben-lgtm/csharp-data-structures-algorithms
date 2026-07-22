using CSharpDataStructuresAlgorithms.Collections;

namespace CSharpDataStructuresAlgorithms.Graphs;

/// <summary>Finds least-cost routes in non-negative weighted graphs using a caller-supplied heuristic.</summary>
public static class AStarPathfinding
{
    /// <summary>
    /// Finds a least-cost route between two graph nodes.
    /// </summary>
    /// <remarks>
    /// Runs in O((V + E) log V) time and O(V) additional space. The search continues after first reaching the
    /// target, so finite inconsistent heuristics remain safe and cannot make the returned route less optimal.
    /// </remarks>
    public static PathSearchResult<TNode> FindPath<TNode>(
        WeightedGraph<TNode> graph,
        TNode source,
        TNode destination,
        Func<TNode, TNode, double> heuristic)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(heuristic);
        TNode start = graph.GetCanonicalNode(source, nameof(source));
        TNode target = graph.GetCanonicalNode(destination, nameof(destination));
        ValidateNonNegativeWeights(graph);

        if (graph.NodeComparer.Equals(start, target))
        {
            return PathSearchResult<TNode>.CreateFound([start], 0);
        }

        Dictionary<TNode, double> distances = new(graph.NodeComparer) { [start] = 0 };
        Dictionary<TNode, TNode> predecessors = new(graph.NodeComparer);
        Heap<SearchPriority, TNode> frontier = new();
        long sequence = 0;
        frontier.Insert(new SearchPriority(GetHeuristic(heuristic, start, target), 0, sequence++), start);

        while (!frontier.IsEmpty)
        {
            IHeapNode<SearchPriority, TNode> next = frontier.Delete();
            TNode current = next.Value;
            if (!distances.TryGetValue(current, out double currentDistance) || next.Key.Distance != currentDistance)
            {
                continue;
            }

            foreach (WeightedEdge<TNode> edge in graph.Neighbors(current))
            {
                double candidateDistance = currentDistance + edge.Weight;
                if (double.IsPositiveInfinity(candidateDistance) ||
                    (distances.TryGetValue(edge.Destination, out double knownDistance) && candidateDistance >= knownDistance))
                {
                    continue;
                }

                distances[edge.Destination] = candidateDistance;
                predecessors[edge.Destination] = current;
                double estimatedTotal = candidateDistance + GetHeuristic(heuristic, edge.Destination, target);
                if (double.IsPositiveInfinity(estimatedTotal))
                {
                    throw new ArgumentOutOfRangeException(nameof(heuristic), "The heuristic and route cost must produce a finite estimate.");
                }

                frontier.Insert(new SearchPriority(estimatedTotal, candidateDistance, sequence++), edge.Destination);
            }
        }

        if (!distances.TryGetValue(target, out double totalCost))
        {
            return PathSearchResult<TNode>.NotFound();
        }

        List<TNode> path = [target];
        TNode currentNode = target;
        while (!graph.NodeComparer.Equals(currentNode, start))
        {
            currentNode = predecessors[currentNode];
            path.Add(currentNode);
        }

        path.Reverse();
        return PathSearchResult<TNode>.CreateFound(path, totalCost);
    }

    private static double GetHeuristic<TNode>(Func<TNode, TNode, double> heuristic, TNode node, TNode target)
    {
        double value = heuristic(node, target);
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(nameof(heuristic), "The heuristic must return a finite value.");
        }

        return value;
    }

    private static void ValidateNonNegativeWeights<TNode>(WeightedGraph<TNode> graph)
        where TNode : notnull
    {
        foreach (TNode node in graph.Nodes)
        {
            if (graph.Neighbors(node).Any(edge => edge.Weight < 0))
            {
                throw new ArgumentException("A* pathfinding requires all edge weights to be non-negative.", nameof(graph));
            }
        }
    }

    private readonly record struct SearchPriority(double Estimate, double Distance, long Sequence) : IComparable<SearchPriority>
    {
        public int CompareTo(SearchPriority other)
        {
            int estimateComparison = Estimate.CompareTo(other.Estimate);
            if (estimateComparison != 0)
            {
                return estimateComparison;
            }

            int distanceComparison = Distance.CompareTo(other.Distance);
            return distanceComparison != 0 ? distanceComparison : Sequence.CompareTo(other.Sequence);
        }
    }
}

/// <summary>Represents the outcome of a route search.</summary>
/// <typeparam name="TNode">The type used to identify graph nodes.</typeparam>
public sealed class PathSearchResult<TNode>
{
    private PathSearchResult(bool found, IReadOnlyList<TNode> path, double totalCost)
    {
        Found = found;
        Path = path;
        TotalCost = totalCost;
    }

    /// <summary>Gets whether a route was found.</summary>
    public bool Found { get; }

    /// <summary>Gets the route in source-to-destination order, or an empty sequence when none exists.</summary>
    public IReadOnlyList<TNode> Path { get; }

    /// <summary>Gets the route cost, or positive infinity when no route exists.</summary>
    public double TotalCost { get; }

    internal static PathSearchResult<TNode> CreateFound(IReadOnlyList<TNode> path, double totalCost) => new(true, path.ToArray(), totalCost);

    internal static PathSearchResult<TNode> NotFound() => new(false, [], double.PositiveInfinity);
}
