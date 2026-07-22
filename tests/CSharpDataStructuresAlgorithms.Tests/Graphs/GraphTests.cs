using CSharpDataStructuresAlgorithms.Graphs;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Graphs;

public sealed class GraphTests
{
    [Fact]
    public void DirectedGraphPreservesNodeAndNeighbourInsertionOrder()
    {
        Graph<string> graph = new(comparer: StringComparer.OrdinalIgnoreCase);
        graph.AddNode("Start");
        graph.AddNode("Middle");
        graph.AddNode("End");

        Assert.True(graph.AddEdge("start", "MIDDLE"));
        Assert.True(graph.AddEdge("Start", "end"));
        Assert.False(graph.AddEdge("START", "middle"));

        Assert.Equal(new[] { "Start", "Middle", "End" }, graph.Nodes);
        Assert.Equal(new[] { "Middle", "End" }, graph.Neighbors("START"));
        Assert.Equal(2, graph.EdgeCount);
    }

    [Fact]
    public void UndirectedGraphAddsOneLogicalEdgeAndBothAdjacencies()
    {
        Graph<int> graph = new(isDirected: false);
        graph.AddNode(1);
        graph.AddNode(2);

        Assert.True(graph.AddEdge(1, 2));
        Assert.False(graph.AddEdge(2, 1));
        Assert.Equal(new[] { 2 }, graph.Neighbors(1));
        Assert.Equal(new[] { 1 }, graph.Neighbors(2));
        Assert.Equal(1, graph.EdgeCount);
    }

    [Fact]
    public void GraphRejectsEdgesWithMissingEndpoints()
    {
        Graph<string> graph = new();
        graph.AddNode("known");

        Assert.Throws<ArgumentException>(() => graph.AddEdge("known", "missing"));
        Assert.Throws<ArgumentException>(() => graph.Neighbors("missing"));
    }

    [Fact]
    public void WeightedGraphSupportsFiniteWeightsAndRejectsInvalidWeights()
    {
        WeightedGraph<string> graph = new(isDirected: false);
        graph.AddNode("a");
        graph.AddNode("b");

        Assert.True(graph.AddEdge("a", "b", 2.5));
        Assert.False(graph.AddEdge("a", "b", 7));
        Assert.Equal(new WeightedEdge<string>("b", 2.5), Assert.Single(graph.Neighbors("a")));
        Assert.Equal(new WeightedEdge<string>("a", 2.5), Assert.Single(graph.Neighbors("b")));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddEdge("a", "b", double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddEdge("a", "b", double.PositiveInfinity));
    }
}
