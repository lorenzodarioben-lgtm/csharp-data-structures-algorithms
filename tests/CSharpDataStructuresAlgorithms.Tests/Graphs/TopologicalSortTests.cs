using CSharpDataStructuresAlgorithms.Graphs;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Graphs;

public sealed class TopologicalSortTests
{
    [Fact]
    public void SortsDisconnectedDagComponentsInDeterministicValidOrder()
    {
        Graph<string> graph = new();
        foreach (string node in new[] { "A", "B", "C", "D", "E" })
        {
            graph.AddNode(node);
        }

        graph.AddEdge("A", "C");
        graph.AddEdge("B", "C");
        graph.AddEdge("C", "D");

        IReadOnlyList<string> order = TopologicalSort.Sort(graph);

        Assert.Equal(new[] { "A", "B", "E", "C", "D" }, order);
        Assert.False(TopologicalSort.HasDirectedCycle(graph));
    }

    [Fact]
    public void DetectsCyclesAndRefusesToSortThem()
    {
        Graph<int> graph = new();
        foreach (int node in new[] { 1, 2, 3 })
        {
            graph.AddNode(node);
        }

        graph.AddEdge(1, 2);
        graph.AddEdge(2, 3);
        graph.AddEdge(3, 1);

        Assert.True(TopologicalSort.HasDirectedCycle(graph));
        Assert.Throws<InvalidOperationException>(() => TopologicalSort.Sort(graph));
    }

    [Fact]
    public void RejectsUndirectedGraphs()
    {
        Graph<int> graph = new(isDirected: false);
        graph.AddNode(1);
        graph.AddNode(2);
        graph.AddEdge(1, 2);

        Assert.Throws<ArgumentException>(() => TopologicalSort.Sort(graph));
        Assert.Throws<ArgumentException>(() => TopologicalSort.HasDirectedCycle(graph));
    }
}
