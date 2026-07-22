using BenchmarkDotNet.Attributes;
using CSharpDataStructuresAlgorithms.Collections;
using CSharpDataStructuresAlgorithms.Graphs;

namespace CSharpDataStructuresAlgorithms.Benchmarks;

[MemoryDiagnoser]
public sealed class AlgorithmBenchmarks
{
    private AvlTree<int> _tree = null!;
    private Trie _trie = null!;
    private Graph<int> _graph = null!;
    private WeightedGraph<int> _weightedGraph = null!;

    [Params(100, 1_000)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _tree = new AvlTree<int>();
        _trie = new Trie();
        _graph = new Graph<int>();
        _weightedGraph = new WeightedGraph<int>();

        for (int index = 0; index < Size; index++)
        {
            _tree.Add(index);
            _trie.Add($"word-{index:D5}");
            _graph.AddNode(index);
            _weightedGraph.AddNode(index);
        }

        for (int index = 0; index < Size - 1; index++)
        {
            _graph.AddEdge(index, index + 1);
            _weightedGraph.AddEdge(index, index + 1, 1);
            if (index + 2 < Size)
            {
                _graph.AddEdge(index, index + 2);
                _weightedGraph.AddEdge(index, index + 2, 2.5);
            }
        }
    }

    [Benchmark]
    public int VectorAppend()
    {
        Vector<int> vector = new();
        for (int index = 0; index < Size; index++)
        {
            vector.Add(index);
        }

        return vector.Count;
    }

    [Benchmark]
    public int HeapInsertAndRemove()
    {
        Heap<int, int> heap = new();
        for (int index = Size; index > 0; index--)
        {
            heap.Insert(index, index);
        }

        int total = 0;
        while (!heap.IsEmpty)
        {
            total += heap.Delete().Value;
        }

        return total;
    }

    [Benchmark]
    public int BreadthFirstTraversal() => GraphTraversal.BreadthFirst(_graph, 0).Count;

    [Benchmark]
    public double DijkstraShortestPathCost() => DijkstraShortestPath.FindShortestPaths(_weightedGraph, 0).GetDistance(Size - 1);

    [Benchmark]
    public bool AvlLookup() => _tree.Contains(Size / 2);

    [Benchmark]
    public int TriePrefixLookup() => _trie.FindByPrefix("word-00").Count;
}
