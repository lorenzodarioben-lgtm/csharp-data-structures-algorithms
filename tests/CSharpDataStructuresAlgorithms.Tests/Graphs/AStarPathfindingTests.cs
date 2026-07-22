using CSharpDataStructuresAlgorithms.Graphs;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Graphs;

public sealed class AStarPathfindingTests
{
    [Fact]
    public void FindsTheSameOptimalRouteAsDijkstra()
    {
        WeightedGraph<string> graph = CreateGraph();
        Dictionary<string, double> estimates = new()
        {
            ["A"] = 4,
            ["B"] = 1,
            ["C"] = 3,
            ["D"] = 0
        };

        PathSearchResult<string> result = AStarPathfinding.FindPath(graph, "A", "D", (node, _) => estimates[node]);
        ShortestPathResult<string> dijkstra = DijkstraShortestPath.FindShortestPaths(graph, "A");

        Assert.True(result.Found);
        Assert.Equal(dijkstra.GetDistance("D"), result.TotalCost);
        Assert.Equal(dijkstra.GetPath("D"), result.Path);
    }

    [Fact]
    public void ReturnsNoRouteForAnUnreachableDestinationAndHandlesIdenticalEndpoints()
    {
        WeightedGraph<string> graph = CreateGraph();
        graph.AddNode("isolated");

        PathSearchResult<string> noRoute = AStarPathfinding.FindPath(graph, "A", "isolated", static (_, _) => 0);
        PathSearchResult<string> sameEndpoint = AStarPathfinding.FindPath(graph, "A", "A", static (_, _) => 0);

        Assert.False(noRoute.Found);
        Assert.Empty(noRoute.Path);
        Assert.True(double.IsPositiveInfinity(noRoute.TotalCost));
        Assert.True(sameEndpoint.Found);
        Assert.Equal(0, sameEndpoint.TotalCost);
        Assert.Equal(new[] { "A" }, sameEndpoint.Path);
    }

    [Fact]
    public void ReopensNodesForFiniteInconsistentHeuristics()
    {
        WeightedGraph<string> graph = CreateGraph();
        Dictionary<string, double> estimates = new()
        {
            ["A"] = 3,
            ["B"] = 0,
            ["C"] = 2,
            ["D"] = 0
        };

        PathSearchResult<string> result = AStarPathfinding.FindPath(graph, "A", "D", (node, _) => estimates[node]);

        Assert.Equal(4, result.TotalCost);
        Assert.Equal(new[] { "A", "C", "B", "D" }, result.Path);
    }

    [Fact]
    public void RejectsInvalidHeuristicsAndNegativeWeights()
    {
        WeightedGraph<string> graph = CreateGraph();
        Assert.Throws<ArgumentOutOfRangeException>(() => AStarPathfinding.FindPath(graph, "A", "D", static (_, _) => double.NaN));

        WeightedGraph<string> negative = new();
        negative.AddNode("A");
        negative.AddNode("B");
        negative.AddEdge("A", "B", -1);
        Assert.Throws<ArgumentException>(() => AStarPathfinding.FindPath(negative, "A", "B", static (_, _) => 0));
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
