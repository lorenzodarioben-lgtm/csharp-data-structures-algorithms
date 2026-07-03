namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>
/// Handle returned by a heap so callers can later adjust a node's priority.
/// </summary>
public interface IHeapNode<out TKey, out TValue>
{
    TKey Key { get; }

    TValue Value { get; }

    int Position { get; }
}
