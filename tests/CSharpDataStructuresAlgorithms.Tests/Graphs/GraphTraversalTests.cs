using CSharpDataStructuresAlgorithms.Graphs;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Graphs;

public sealed class GraphTraversalTests
{
    [Fact]
    public void TraversalsAreDeterministicAndCycleSafe()
    {
        Graph<string> graph = CreateGraph();
        graph.AddEdge("D", "A");

        Assert.Equal(new[] { "A", "B", "C", "D" }, GraphTraversal.BreadthFirst(graph, "A"));
        Assert.Equal(new[] { "A", "B", "D", "C" }, GraphTraversal.DepthFirst(graph, "A"));
    }

    [Fact]
    public void TraversalsOnlyReturnTheReachableComponent()
    {
        Graph<string> graph = CreateGraph();
        graph.AddNode("isolated");

        Assert.Equal(new[] { "A", "B", "C", "D" }, GraphTraversal.BreadthFirst(graph, "A"));
        Assert.True(GraphTraversal.IsReachable(graph, "A", "D"));
        Assert.False(GraphTraversal.IsReachable(graph, "A", "isolated"));
    }

    [Fact]
    public void TraversalResolvesCustomComparerNodesAndRejectsUnknownSources()
    {
        Graph<string> graph = new(comparer: StringComparer.OrdinalIgnoreCase);
        graph.AddNode("Start");
        graph.AddNode("Finish");
        graph.AddEdge("Start", "Finish");

        Assert.Equal(new[] { "Start", "Finish" }, GraphTraversal.BreadthFirst(graph, "start"));
        Assert.Throws<ArgumentException>(() => GraphTraversal.DepthFirst(graph, "missing"));
    }

    private static Graph<string> CreateGraph()
    {
        Graph<string> graph = new();
        foreach (string node in new[] { "A", "B", "C", "D" })
        {
            graph.AddNode(node);
        }

        graph.AddEdge("A", "B");
        graph.AddEdge("A", "C");
        graph.AddEdge("B", "D");
        graph.AddEdge("C", "D");
        return graph;
    }
}
