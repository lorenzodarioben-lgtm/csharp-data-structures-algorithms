using CSharpDataStructuresAlgorithms.Collections;
using CSharpDataStructuresAlgorithms.Graphs;
using CSharpDataStructuresAlgorithms.Sorting;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests;

public sealed class InvariantAndEdgeCaseTests
{
    [Fact]
    public void ComparerDrivenCollectionsAndSortersSupportNonComparableValues()
    {
        IComparer<UnorderedItem> comparer = Comparer<UnorderedItem>.Create((left, right) => left.Rank.CompareTo(right.Rank));
        Vector<UnorderedItem> vector = new();
        vector.Add(new UnorderedItem(3));
        vector.Add(new UnorderedItem(1));
        vector.Add(new UnorderedItem(2));

        vector.Sort(new MergeSortTopDown(), comparer);
        Assert.Equal(new[] { 1, 2, 3 }, vector.ToArray().Select(item => item.Rank));
        Assert.Equal(1, vector.BinarySearch(new UnorderedItem(2), comparer));

        Heap<UnorderedItem, string> heap = new(comparer);
        heap.Insert(new UnorderedItem(4), "four");
        heap.Insert(new UnorderedItem(1), "one");
        heap.Insert(new UnorderedItem(2), "two");
        Assert.Equal(new[] { "one", "two", "four" }, new[] { heap.Delete().Value, heap.Delete().Value, heap.Delete().Value });
    }

    [Fact]
    public void AvlTreeMaintainsItsInvariantsThroughRepeatedMixedRemovals()
    {
        AvlTree<int> tree = new();
        foreach (int value in Enumerable.Range(1, 100))
        {
            tree.Add(value);
        }

        foreach (int value in Enumerable.Range(1, 100).Where(value => value % 2 == 0))
        {
            Assert.True(tree.Remove(value));
            Assert.True(tree.ValidateInvariants());
        }

        Assert.Equal(Enumerable.Range(1, 100).Where(value => value % 2 != 0), tree.InOrder());
        Assert.Equal(50, tree.Count);
    }

    [Fact]
    public void GraphAlgorithmsHandleSelfLoopsAndUnreachableTargetsSafely()
    {
        Graph<int> graph = new();
        graph.AddNode(1);
        graph.AddNode(2);
        graph.AddNode(3);
        graph.AddEdge(1, 1);
        graph.AddEdge(1, 2);

        Assert.Equal(new[] { 1, 2 }, GraphTraversal.BreadthFirst(graph, 1));
        Assert.True(TopologicalSort.HasDirectedCycle(graph));
        Assert.Throws<InvalidOperationException>(() => TopologicalSort.Sort(graph));

        WeightedGraph<int> weighted = new();
        weighted.AddNode(1);
        weighted.AddNode(2);
        weighted.AddNode(3);
        weighted.AddEdge(1, 2, 1);
        PathSearchResult<int> result = AStarPathfinding.FindPath(weighted, 1, 3, static (_, _) => 0);
        Assert.False(result.Found);
        Assert.Empty(result.Path);
    }

    private sealed record UnorderedItem(int Rank);
}
