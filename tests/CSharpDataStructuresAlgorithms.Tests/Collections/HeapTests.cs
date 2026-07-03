using CSharpDataStructuresAlgorithms.Collections;

namespace CSharpDataStructuresAlgorithms.Tests;

internal static class HeapTests
{
    public static void Register(TestRunner runner)
    {
        runner.Run("Heap inserts and deletes in comparer order", InsertDeleteMinOrder);
        runner.Run("Heap supports max-heap behavior through comparer", CustomComparerCreatesMaxHeap);
        runner.Run("Heap builds bottom-up and supports decrease-key", BuildHeapAndDecreaseKey);
        runner.Run("Heap validates empty and inconsistent operations", RejectsInvalidOperations);
        runner.Run("Heap clear invalidates existing handles", ClearInvalidatesHandles);
    }

    private static void InsertDeleteMinOrder()
    {
        Heap<int, string> heap = new();
        heap.Insert(5, "five");
        heap.Insert(1, "one");
        heap.Insert(3, "three");

        Check.Equal(3, heap.Count);
        Check.Equal(1, heap.Peek().Key);
        Check.Equal("one", heap.Delete().Value);
        Check.Equal("three", heap.Delete().Value);
        Check.Equal("five", heap.Delete().Value);
        Check.True(heap.IsEmpty);
    }

    private static void CustomComparerCreatesMaxHeap()
    {
        IComparer<int> descending = Comparer<int>.Create((left, right) => right.CompareTo(left));
        Heap<int, string> heap = new(descending);
        heap.Insert(1, "one");
        heap.Insert(5, "five");
        heap.Insert(3, "three");

        Check.Equal(5, heap.Peek().Key);
        Check.Sequence(new[] { 5, 3, 1 }, new[] { heap.Delete().Key, heap.Delete().Key, heap.Delete().Key });
    }

    private static void BuildHeapAndDecreaseKey()
    {
        Heap<int, string> heap = new();
        IHeapNode<int, string>[] handles = heap.BuildHeap(new[] { 7, 3, 9, 5 }, new[] { "seven", "three", "nine", "five" });

        Check.Equal(4, heap.Count);
        Check.Equal(3, heap.Peek().Key);

        heap.DecreaseKey(handles[2], 1);
        Check.Equal("nine", heap.Peek().Value);
        Check.Equal(1, handles[2].Key);

        IHeapNode<int, string> deleted = heap.Delete();
        Check.Equal("nine", deleted.Value);
        Check.Equal(-1, deleted.Position);
        Check.Throws<InvalidOperationException>(() => heap.DecreaseKey(deleted, 0));
    }

    private static void RejectsInvalidOperations()
    {
        Heap<int, string> heap = new();
        Check.Throws<InvalidOperationException>(() => heap.Peek());
        Check.Throws<InvalidOperationException>(() => heap.Delete());
        Check.Throws<ArgumentException>(() => heap.BuildHeap(new[] { 1, 2 }, new[] { "one" }));

        IHeapNode<int, string> handle = heap.Insert(2, "two");
        Check.Throws<InvalidOperationException>(() => heap.BuildHeap(new[] { 1 }, new[] { "one" }));
        Check.Throws<ArgumentException>(() => heap.DecreaseKey(handle, 3));
    }

    private static void ClearInvalidatesHandles()
    {
        Heap<int, string> heap = new();
        IHeapNode<int, string> handle = heap.Insert(10, "ten");
        heap.Clear();

        Check.Equal(0, heap.Count);
        Check.Equal(-1, handle.Position);
        Check.Throws<InvalidOperationException>(() => heap.DecreaseKey(handle, 1));
    }
}
