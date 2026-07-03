using CSharpDataStructuresAlgorithms.Collections;

namespace CSharpDataStructuresAlgorithms.Tests;

internal static class DoublyLinkedListTests
{
    public static void Register(TestRunner runner)
    {
        runner.Run("Doubly linked list adds and traverses from sentinels", AddAndTraverse);
        runner.Run("Doubly linked list inserts before and after nodes", InsertBeforeAndAfter);
        runner.Run("Doubly linked list removes first, last and arbitrary nodes", RemoveNodes);
        runner.Run("Doubly linked list rejects invalid node usage", RejectInvalidNodes);
        runner.Run("Doubly linked list supports null values through default equality", SupportsNullValues);
    }

    private static void AddAndTraverse()
    {
        DoublyLinkedList<string> list = new();
        IDoublyLinkedListNode<string> middle = list.AddLast("b");
        IDoublyLinkedListNode<string> first = list.AddFirst("a");
        IDoublyLinkedListNode<string> last = list.AddLast("c");

        Check.Equal(3, list.Count);
        Check.Equal(first, list.First);
        Check.Equal(last, list.Last);
        Check.Equal(middle, list.After(first));
        Check.Equal(middle, list.Before(last));
        Check.Sequence(new[] { "a", "b", "c" }, list.ToArray());
    }

    private static void InsertBeforeAndAfter()
    {
        DoublyLinkedList<string> list = new();
        IDoublyLinkedListNode<string> a = list.AddLast("a");
        IDoublyLinkedListNode<string> d = list.AddLast("d");

        list.AddAfter(a, "b");
        list.AddBefore(d, "c");

        Check.Sequence(new[] { "a", "b", "c", "d" }, list.ToArray());
        Check.Equal("[a,b,c,d]", list.ToString());
        Check.Equal("c", list.Find("c")!.Value);
    }

    private static void RemoveNodes()
    {
        DoublyLinkedList<int> list = new();
        IDoublyLinkedListNode<int> one = list.AddLast(1);
        IDoublyLinkedListNode<int> two = list.AddLast(2);
        IDoublyLinkedListNode<int> three = list.AddLast(3);

        list.Remove(two);
        Check.Sequence(new[] { 1, 3 }, list.ToArray());
        list.RemoveFirst();
        Check.Sequence(new[] { 3 }, list.ToArray());
        list.RemoveLast();
        Check.Equal(0, list.Count);
        Check.Equal(null, list.First);
        Check.Equal(null, list.Last);

        Check.Throws<InvalidOperationException>(() => list.Remove(one));
        Check.Throws<InvalidOperationException>(() => list.Remove(three));
    }

    private static void RejectInvalidNodes()
    {
        DoublyLinkedList<int> first = new();
        DoublyLinkedList<int> second = new();
        IDoublyLinkedListNode<int> foreign = second.AddLast(10);

        Check.Throws<InvalidOperationException>(() => first.Remove(foreign));
        Check.Throws<InvalidOperationException>(() => first.AddAfter(foreign, 11));
        Check.Throws<InvalidOperationException>(() => first.RemoveFirst());
        Check.Throws<InvalidOperationException>(() => first.RemoveLast());

        IDoublyLinkedListNode<int> node = first.AddLast(1);
        first.Clear();
        Check.Throws<InvalidOperationException>(() => first.After(node));
    }

    private static void SupportsNullValues()
    {
        DoublyLinkedList<string?> list = new();
        list.AddLast(null);
        list.AddLast("value");

        Check.Equal(null, list.Find(null)!.Value);
        Check.Equal("value", list.Find("value")!.Value);
    }
}
