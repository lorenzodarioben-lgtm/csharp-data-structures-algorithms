# Design Notes

## API Principles

The library keeps public types small and explicit. Collections do not expose mutable internal storage, graph neighbour and node accessors return snapshots, and operations that need stable performance document their expected complexity beside the public API.

Generic data structures use the comparer that matches their problem:

- Equality comparers identify nodes, cache keys, and disjoint-set elements.
- Ordering comparers define heap priority, sorted-vector order, search-tree order, and sorter order.

This allows domain objects to remain free of an artificial default ordering when the caller can provide a meaningful ordering at the operation boundary.

## Graph Model

`Graph<TNode>` and `WeightedGraph<TNode>` use adjacency lists and require nodes to exist before an edge is added. The graph preserves node insertion order and neighbour insertion order, making traversal and Kahn topological-sort output reproducible. An equality comparer also determines which node instance is retained as the canonical value for equivalent inputs.

The unweighted graph supports directed and undirected modes. A logical undirected edge creates reciprocal adjacency entries but contributes one to `EdgeCount`. A weighted graph accepts only finite weights; pathfinding algorithms separately enforce their non-negative-cost contract.

The graph algorithms build on these types:

- BFS uses a queue and marks a node on enqueue, preventing cycles from scheduling duplicate work.
- DFS uses an explicit stack and pushes neighbours in reverse insertion order to retain intuitive preorder traversal.
- Dijkstra uses the custom binary heap and skips stale queued distances after a better route is discovered.
- A* uses an estimated-priority queue with deterministic sequence tie-breaking. It permits finite inconsistent heuristics by reopening improved nodes and draining the frontier before selecting the final route.
- Topological sort uses Kahn's indegree algorithm. Cycle detection uses depth-first visit states and reports back edges.

## Collection Choices

`DisjointSet<T>` combines union by rank and path compression. AVL nodes cache their height and are rebalanced after both insertion and deletion. The public invariant validator checks order, height, and balance relationships without exposing tree nodes.

The trie uses sorted child maps so prefix enumeration is deterministic. Removal only prunes nodes that no longer form a word or prefix for another word. The LRU cache combines a dictionary with a private doubly linked chain: dictionary lookup locates an entry and pointer updates move it to the most-recent position in constant time.

## Error Handling

Argument validation is intentionally close to the public boundary:

- `ArgumentNullException` identifies null references that cannot be accepted.
- `ArgumentOutOfRangeException` identifies capacities, weights, or heuristic values outside their documented range.
- `ArgumentException` identifies values that are valid in isolation but invalid for the current collection or graph.
- `InvalidOperationException` identifies state-dependent failures such as deleting from an empty heap or topologically sorting a cyclic graph.

Node handles from the heap and doubly linked list include enough internal state to reject stale or foreign handles. This keeps a caller from silently corrupting a different collection instance.

## Testing and Extension

Tests are organized by feature with xUnit and cover ordinary scenarios, invalid arguments, custom comparers, stale handles, shared trie prefixes, rotations, graph cycles, disconnected components, unreachable routes, and repeated structural changes. Continuous integration runs the full suite and collects coverage on every main-branch update and pull request.

Natural extensions include negative-weight graph algorithms, iterable collection interfaces, additional shortest-path heuristics, and specialized graph representations for dense data. Each should preserve the existing contract style: deterministic results where practical, explicit validation, and complexity notes on public operations.
