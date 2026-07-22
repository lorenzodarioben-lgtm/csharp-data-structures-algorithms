namespace CSharpDataStructuresAlgorithms.Graphs;

/// <summary>Provides deterministic breadth-first and depth-first traversals for graph nodes.</summary>
public static class GraphTraversal
{
    /// <summary>
    /// Visits all nodes reachable from <paramref name="source"/> in breadth-first order.
    /// </summary>
    /// <remarks>Runs in O(V + E) time and uses O(V) additional space for the reachable subgraph.</remarks>
    public static IReadOnlyList<TNode> BreadthFirst<TNode>(Graph<TNode> graph, TNode source)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(graph);
        TNode start = graph.GetCanonicalNode(source, nameof(source));
        HashSet<TNode> visited = new(graph.NodeComparer) { start };
        Queue<TNode> pending = new();
        List<TNode> order = [];
        pending.Enqueue(start);

        while (pending.Count > 0)
        {
            TNode current = pending.Dequeue();
            order.Add(current);

            foreach (TNode neighbor in graph.Neighbors(current))
            {
                if (visited.Add(neighbor))
                {
                    pending.Enqueue(neighbor);
                }
            }
        }

        return order;
    }

    /// <summary>
    /// Visits all nodes reachable from <paramref name="source"/> in depth-first preorder.
    /// </summary>
    /// <remarks>Runs in O(V + E) time and uses O(V) additional space for the reachable subgraph.</remarks>
    public static IReadOnlyList<TNode> DepthFirst<TNode>(Graph<TNode> graph, TNode source)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(graph);
        TNode start = graph.GetCanonicalNode(source, nameof(source));
        HashSet<TNode> visited = new(graph.NodeComparer);
        Stack<TNode> pending = new();
        List<TNode> order = [];
        pending.Push(start);

        while (pending.Count > 0)
        {
            TNode current = pending.Pop();
            if (!visited.Add(current))
            {
                continue;
            }

            order.Add(current);
            IReadOnlyList<TNode> neighbors = graph.Neighbors(current);
            for (int index = neighbors.Count - 1; index >= 0; index--)
            {
                if (!visited.Contains(neighbors[index]))
                {
                    pending.Push(neighbors[index]);
                }
            }
        }

        return order;
    }

    /// <summary>Returns whether a destination is reachable from a source node.</summary>
    /// <remarks>Runs in O(V + E) time and uses O(V) additional space for the reachable subgraph.</remarks>
    public static bool IsReachable<TNode>(Graph<TNode> graph, TNode source, TNode destination)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(graph);
        TNode target = graph.GetCanonicalNode(destination, nameof(destination));

        foreach (TNode node in BreadthFirst(graph, source))
        {
            if (graph.NodeComparer.Equals(node, target))
            {
                return true;
            }
        }

        return false;
    }
}
