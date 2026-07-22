# C# Data Structures and Algorithms

A readable .NET 9 library of custom data structures and algorithms. The project is built as a portfolio-quality implementation exercise: public APIs have explicit contracts, generic collections accept comparers where ordering or equality matters, and every feature is covered by automated tests.

## Highlights

- Custom dynamic array, binary heap, doubly linked list, disjoint set, AVL tree, trie, and LRU cache.
- Generic directed or undirected adjacency-list graphs with deterministic enumeration.
- Breadth-first search, depth-first search, Dijkstra shortest paths, A* pathfinding, topological sorting, and directed-cycle detection.
- Comparison-based sorting, dynamic programming examples, and a grid traversal problem.
- xUnit test suite, coverage collection in continuous integration, and BenchmarkDotNet performance scenarios.

## Project Layout

```text
.
|-- src/CSharpDataStructuresAlgorithms/
|   |-- Collections/                 Custom collection implementations
|   |-- DynamicProgramming/          Memoization and partitioning examples
|   |-- Graphs/                      Graph models and graph algorithms
|   |-- Grid/                        Grid traversal example
|   `-- Sorting/                     In-place comparison sorters
|-- tests/CSharpDataStructuresAlgorithms.Tests/
|-- benchmarks/CSharpDataStructuresAlgorithms.Benchmarks/
|-- docs/DESIGN.md
`-- .github/workflows/dotnet.yml
```

## Implementations and Complexity

| Area | Implementation | Representative operations | Time complexity | Additional space |
| --- | --- | --- | --- | --- |
| Collections | `Vector<T>` | indexed access, append, insert/remove, binary search | O(1), amortized O(1), O(n), O(log n) | O(n) storage |
| Collections | `DoublyLinkedList<T>` | insert/remove with an active node handle | O(1) | O(n) storage |
| Collections | `Heap<TKey, TValue>` | peek, insert, delete, decrease key | O(1), O(log n), O(log n), O(log n) | O(n) |
| Collections | `DisjointSet<T>` | make set, find, union | O(1), amortized O(α(n)), amortized O(α(n)) | O(n) |
| Collections | `AvlTree<T>` | add, lookup, remove, ordered enumeration | O(log n), O(log n), O(log n), O(n) | O(n) |
| Collections | `Trie` | add, exact lookup, remove, prefix lookup | O(k), O(k), O(k), O(p + r) | O(total characters) |
| Collections | `LruCache<TKey, TValue>` | set, get, remove, eviction | O(1) | O(capacity) |
| Sorting | Merge sort and randomized quicksort | range sort | O(n log n) average; quicksort O(n²) worst case | merge O(n); quicksort stack O(log n) average |
| Graphs | BFS and DFS | reachable traversal | O(V + E) | O(V) |
| Graphs | Dijkstra | single-source shortest paths with non-negative weights | O((V + E) log V) | O(V) |
| Graphs | A* | least-cost route with finite caller heuristic | O((V + E) log V) | O(V) |
| Graphs | Topological sort and cycle detection | directed graph analysis | O(V + E) | O(V) |
| Grid | `FungusInfestationSolver` | multi-source infection and safe-route traversal | O(rows × columns) | O(rows × columns) |
| Dynamic programming | `MinimumDequePartitionSolver` | rank-based partition search | O(n³ log n) | O(n²) |
| Dynamic programming | `CoinRepresentationCounter` | memoized binary recurrence | O(k²), k = bit length | O(k²) |

`r` in trie prefix lookup is the total character count in the returned strings. `α(n)` is the inverse Ackermann function.

## Quick Examples

### Generic collections with comparers

```csharp
var priority = Comparer<Job>.Create((left, right) => left.Priority.CompareTo(right.Priority));
var queue = new Heap<Job, string>(priority);
queue.Insert(new Job(2), "background");
queue.Insert(new Job(1), "interactive");

string next = queue.Delete().Value; // interactive
```

```csharp
var cache = new LruCache<string, string>(capacity: 2);
cache.Set("profile:42", "cached profile");
cache.TryGetValue("profile:42", out string? profile);
```

### Traversal and shortest paths

```csharp
var graph = new Graph<string>();
foreach (string node in new[] { "build", "test", "package" })
{
    graph.AddNode(node);
}

graph.AddEdge("build", "test");
graph.AddEdge("test", "package");
IReadOnlyList<string> order = TopologicalSort.Sort(graph);
```

```csharp
var map = new WeightedGraph<string>();
foreach (string node in new[] { "start", "mid", "goal" })
{
    map.AddNode(node);
}

map.AddEdge("start", "mid", 2);
map.AddEdge("mid", "goal", 3);
PathSearchResult<string> route = AStarPathfinding.FindPath(map, "start", "goal", static (_, _) => 0);
// route.Found is true, route.Path is [start, mid, goal], route.TotalCost is 5.
```

### Prefix lookup and balanced search

```csharp
var words = new Trie();
words.Add("cart");
words.Add("card");
IReadOnlyList<string> matches = words.FindByPrefix("car");

var tree = new AvlTree<int>();
tree.Add(30);
tree.Add(10);
tree.Add(20); // performs an LR rebalance
```

## Contracts and Validation

- Graph nodes must be added before edges. Duplicate endpoint pairs are ignored, graph enumeration preserves insertion order, and undirected edges count as one logical edge.
- Weighted graphs accept finite weights; Dijkstra and A* reject negative weights because their correctness requires non-negative costs.
- Dijkstra returns positive infinity and an empty route for a known but unreachable node. A* reports an unsuccessful `PathSearchResult` with the same conventions.
- A* requires finite heuristic values. It safely reopens improved nodes and continues processing the frontier, so finite inconsistent heuristics do not reduce route optimality.
- Topological operations only accept directed graphs. Sorting a cyclic graph throws `InvalidOperationException`.
- `DisjointSet<T>`, graph types, and `LruCache<TKey, TValue>` support equality comparers. `Vector<T>`, heap, AVL tree, and sorters support ordering comparers, including for types that do not implement `IComparable<T>`.
- The AVL tree rejects duplicate values and exposes `ValidateInvariants()` for diagnostics and tests.
- The trie stores non-empty strings. `FindByPrefix("")` intentionally enumerates all stored words in ordinal lexical order.
- The LRU cache requires a positive capacity; reads and writes both update recency.
- Linked-list and heap node handles are checked for ownership and active membership before handle-based operations proceed.

More implementation details and extension points are documented in [docs/DESIGN.md](docs/DESIGN.md).

## Build, Test, and Format

Requirements: .NET SDK 9.x.

```powershell
dotnet restore
dotnet build csharp-data-structures-algorithms.sln --configuration Release --no-restore
dotnet test csharp-data-structures-algorithms.sln --configuration Release --no-restore
dotnet format --verify-no-changes --no-restore
```

Run tests with a cross-platform coverage report:

```powershell
dotnet test tests/CSharpDataStructuresAlgorithms.Tests/CSharpDataStructuresAlgorithms.Tests.csproj --configuration Release --collect:"XPlat Code Coverage" --results-directory TestResults
```

`TestResults/`, build output, benchmark artifacts, and IDE state are ignored by version control.

## Benchmarks

The benchmark project measures vector append, heap work, graph traversal, Dijkstra pathfinding, AVL lookup, and trie prefix lookup at multiple input sizes. It is compiled with the solution but not run in CI because reliable benchmark measurement uses separate processes and takes longer than a verification build.

```powershell
dotnet run --configuration Release --project benchmarks/CSharpDataStructuresAlgorithms.Benchmarks/CSharpDataStructuresAlgorithms.Benchmarks.csproj
```

See [benchmarks/README.md](benchmarks/README.md) for focused benchmark filters.

## Continuous Integration

The GitHub Actions workflow runs on pushes and pull requests targeting `main`. It restores dependencies, checks formatting, performs a warning-free Release build, runs xUnit tests with coverage collection, and compiles the benchmark project without executing full benchmark measurements.

## Limitations and Next Steps

- Graph storage is optimized for readable adjacency-list operations rather than dense matrix workloads.
- Dijkstra and A* intentionally exclude negative-weight routing; a future Bellman-Ford implementation would cover that use case.
- The trie currently uses ordinal character matching. Culture-specific matching or normalized token pipelines can be layered above it when required.
- The collection types are not synchronized for concurrent mutation; callers should coordinate access or use a concurrency-oriented abstraction where that is required.

## License

MIT. See [LICENSE](LICENSE).
