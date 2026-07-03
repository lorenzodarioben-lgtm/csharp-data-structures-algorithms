# C# Data Structures and Algorithms

A focused C# portfolio library containing custom implementations of core data structures and algorithms. It is designed to show implementation work, algorithmic reasoning, validation behavior, and automated testing, with a clean project layout and no generated build artifacts committed.

## Technical Purpose

The project collects complementary collection types, sorting algorithms, graph/grid traversal, and dynamic-programming examples into one reusable .NET solution. The code favors clear contracts and testability while preserving the custom algorithm implementations rather than replacing them with framework shortcuts.

## Included Implementations

| Area | Type | Key Techniques | Time Complexity | Auxiliary Space |
| --- | --- | --- | --- | --- |
| Collections | `Vector<T>` | Dynamic array growth, indexed operations, binary search over sorted data, sorter injection | Access O(1), append amortized O(1), insert/remove O(n), binary search O(log n) | O(n) storage |
| Sorting | `MergeSortTopDown` | Recursive divide-and-conquer merge sort, stable merge | O(n log n) | O(n) |
| Sorting | `MergeSortBottomUp` | Iterative run merging, stable merge | O(n log n) | O(n) |
| Sorting | `RandomizedQuickSort` | Random pivot selection, in-place partitioning | Average O(n log n), worst O(n^2) | Average O(log n) stack, worst O(n) stack |
| Collections | `Heap<TKey, TValue>` | Binary heap, comparer-driven priority, bottom-up heap construction, delete, decrease-key handles | Peek O(1), insert/delete/decrease-key O(log n), build heap O(n) | O(n) storage |
| Collections | `DoublyLinkedList<T>` | Head/tail sentinels, node handles, O(1) insertion/removal by node | Add/remove by node O(1), find O(n) | O(n) storage |
| Grid Algorithms | `FungusInfestationSolver` | Multi-source BFS for infection, BFS for safe player traversal | O(rows * columns) | O(rows * columns) |
| Dynamic Programming | `MinimumDequePartitionSolver` | Rank compression, segment feasibility checks, prefix DP | O(n^3 log n) | O(n^2) |
| Dynamic Programming | `CoinRepresentationCounter` | Recurrence over parity, memoization | O(k^2) memoized states where k is the bit length of the sum | O(k^2) |

## Implementation Details

- Generic comparer support is used by the sorting algorithms, vector sorting, binary search, and heap priority order.
- The heap returns node handles so `DecreaseKey` can validate that the target is still present and update its position after swaps.
- The doubly linked list uses sentinel nodes to simplify boundary cases and tracks node ownership to prevent cross-list corruption.
- Randomized quicksort keeps the custom partitioning logic and only randomizes pivot selection.
- The grid solver computes infection arrival times first, then only allows player moves that reach a cell strictly before infection.
- The minimum-deques solver expects distinct integer values and rejects duplicates because the rank-based formulation depends on unique ranks.
- The coin-representation solver counts ways to form a non-negative sum using two coins of each power of two.

## Repository Structure

```text
.
|-- src/
|   `-- CSharpDataStructuresAlgorithms/
|       |-- Collections/
|       |-- DynamicProgramming/
|       |-- Grid/
|       `-- Sorting/
|-- tests/
|   `-- CSharpDataStructuresAlgorithms.Tests/
|       |-- Collections/
|       |-- DynamicProgramming/
|       |-- Grid/
|       `-- Sorting/
|-- .github/workflows/dotnet.yml
|-- .gitignore
|-- LICENSE
|-- README.md
`-- csharp-data-structures-algorithms.sln
```

## Build and Test

Requirements:

- .NET SDK 9.x

Restore dependencies:

```powershell
dotnet restore
```

Build in Release configuration:

```powershell
dotnet build --configuration Release --no-restore
```

Run the automated test suite:

```powershell
dotnet run --configuration Release --project tests\CSharpDataStructuresAlgorithms.Tests\CSharpDataStructuresAlgorithms.Tests.csproj --no-build
```

The test project is a dependency-free console test runner. It exits with code `1` on failure, which keeps local and CI execution simple without requiring external test packages.

## Testing Summary

The automated tests cover:

- Vector growth, indexing, insertion, removal, sorting, binary search, and invalid arguments.
- Merge sort and quicksort full-array sorting, subrange sorting, custom comparers, and invalid ranges.
- Heap insertion, deletion, comparer-driven max-heap behavior, bottom-up construction, decrease-key, clear, and invalid handles.
- Doubly linked-list sentinel behavior, insertion before/after nodes, removal, null values, and invalid node ownership.
- Grid BFS finite survival, indefinite survival, no-fungus cases, unsafe route blocking, and malformed grids.
- Minimum-deques known examples, sorted/reverse inputs, empty input, duplicate rejection, and null rejection.
- Coin-representation small known values, large deterministic calls, and negative input rejection.

## Design Decisions

The repository groups related collection, sorting, traversal, and dynamic-programming examples into one cohesive library rather than splitting them across many small projects. This keeps the public surface coherent: one collections namespace, one sorting namespace, one grid-algorithm namespace, and one dynamic-programming namespace.

Build artifacts, binaries, and IDE files are excluded from version control. The test suite uses compact, hand-written examples rather than generated fixtures so the repository stays readable and maintainable.

## License

MIT License. See [LICENSE](LICENSE).
