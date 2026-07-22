using CSharpDataStructuresAlgorithms.Graphs;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Graphs;

public sealed class DijkstraShortestPathTests
{
    [Fact]
    public void FindsShortestDistancesAndReconstructsRoutes()
    {
        WeightedGraph<string> graph = CreateGraph();
        ShortestPathResult<string> result = DijkstraShortestPath.FindShortestPaths(graph, "A");

        Assert.Equal(0, result.GetDistance("A"));
        Assert.Equal(1, result.GetDistance("C"));
        Assert.Equal(3, result.GetDistance("B"));
        Assert.Equal(4, result.GetDistance("D"));
        Assert.Equal(new[] { "A" }, result.GetPath("A"));
        Assert.Equal(new[] { "A", "C", "B", "D" }, result.GetPath("D"));
    }

    [Fact]
    public void ReportsUnreachableNodesWithoutInventingRoutes()
    {
        WeightedGraph<string> graph = CreateGraph();
        graph.AddNode("isolated");
        ShortestPathResult<string> result = DijkstraShortestPath.FindShortestPaths(graph, "A");

        Assert.False(result.IsReachable("isolated"));
        Assert.True(double.IsPositiveInfinity(result.GetDistance("isolated")));
        Assert.Empty(result.GetPath("isolated"));
    }

    [Fact]
    public void RejectsNegativeWeightsAndUnknownSources()
    {
        WeightedGraph<string> graph = new();
        graph.AddNode("A");
        graph.AddNode("B");
        graph.AddEdge("A", "B", -1);

        Assert.Throws<ArgumentException>(() => DijkstraShortestPath.FindShortestPaths(graph, "A"));
        Assert.Throws<ArgumentException>(() => DijkstraShortestPath.FindShortestPaths(graph, "missing"));
    }

    [Fact]
    public void UsesTheGraphComparerForSourcesAndDestinations()
    {
        WeightedGraph<string> graph = new(comparer: StringComparer.OrdinalIgnoreCase);
        graph.AddNode("Start");
        graph.AddNode("Finish");
        graph.AddEdge("Start", "Finish", 2);

        ShortestPathResult<string> result = DijkstraShortestPath.FindShortestPaths(graph, "start");

        Assert.Equal(2, result.GetDistance("FINISH"));
        Assert.Equal(new[] { "Start", "Finish" }, result.GetPath("finish"));
    }

    private static WeightedGraph<string> CreateGraph()
    {
        WeightedGraph<string> graph = new();
        foreach (string node in new[] { "A", "B", "C", "D" })
        {
            graph.AddNode(node);
        }

        graph.AddEdge("A", "B", 4);
        graph.AddEdge("A", "C", 1);
        graph.AddEdge("C", "B", 2);
        graph.AddEdge("B", "D", 1);
        graph.AddEdge("C", "D", 5);
        return graph;
    }
}
