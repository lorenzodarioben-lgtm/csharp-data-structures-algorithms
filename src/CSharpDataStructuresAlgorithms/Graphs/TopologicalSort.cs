namespace CSharpDataStructuresAlgorithms.Graphs;

/// <summary>Provides ordering and cycle analysis for directed graphs.</summary>
public static class TopologicalSort
{
    /// <summary>
    /// Orders a directed acyclic graph so every edge's source precedes its destination.
    /// </summary>
    /// <remarks>Runs in O(V + E) time and O(V) additional space.</remarks>
    /// <exception cref="InvalidOperationException">Thrown when the graph contains a directed cycle.</exception>
    public static IReadOnlyList<TNode> Sort<TNode>(Graph<TNode> graph)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(graph);
        EnsureDirected(graph);

        Dictionary<TNode, int> inDegree = new(graph.NodeComparer);
        foreach (TNode node in graph.Nodes)
        {
            inDegree[node] = 0;
        }

        foreach (TNode node in graph.Nodes)
        {
            foreach (TNode neighbor in graph.Neighbors(node))
            {
                inDegree[neighbor]++;
            }
        }

        Queue<TNode> ready = new();
        foreach (TNode node in graph.Nodes)
        {
            if (inDegree[node] == 0)
            {
                ready.Enqueue(node);
            }
        }

        List<TNode> order = [];
        while (ready.Count > 0)
        {
            TNode current = ready.Dequeue();
            order.Add(current);

            foreach (TNode neighbor in graph.Neighbors(current))
            {
                inDegree[neighbor]--;
                if (inDegree[neighbor] == 0)
                {
                    ready.Enqueue(neighbor);
                }
            }
        }

        if (order.Count != graph.NodeCount)
        {
            throw new InvalidOperationException("A topological order does not exist because the graph contains a directed cycle.");
        }

        return order;
    }

    /// <summary>Returns whether the graph contains a directed cycle.</summary>
    /// <remarks>Runs in O(V + E) time and O(V) additional space.</remarks>
    public static bool HasDirectedCycle<TNode>(Graph<TNode> graph)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(graph);
        EnsureDirected(graph);
        Dictionary<TNode, VisitState> states = new(graph.NodeComparer);

        foreach (TNode node in graph.Nodes)
        {
            if (!states.ContainsKey(node) && Visit(node, graph, states))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Visit<TNode>(TNode node, Graph<TNode> graph, Dictionary<TNode, VisitState> states)
        where TNode : notnull
    {
        states[node] = VisitState.Visiting;
        foreach (TNode neighbor in graph.Neighbors(node))
        {
            if (states.TryGetValue(neighbor, out VisitState state))
            {
                if (state == VisitState.Visiting)
                {
                    return true;
                }

                continue;
            }

            if (Visit(neighbor, graph, states))
            {
                return true;
            }
        }

        states[node] = VisitState.Visited;
        return false;
    }

    private static void EnsureDirected<TNode>(Graph<TNode> graph)
        where TNode : notnull
    {
        if (!graph.IsDirected)
        {
            throw new ArgumentException("Topological operations require a directed graph.", nameof(graph));
        }
    }

    private enum VisitState
    {
        Visiting,
        Visited
    }
}
