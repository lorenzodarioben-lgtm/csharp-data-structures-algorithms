using CSharpDataStructuresAlgorithms.Collections;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Collections;

public sealed class DisjointSetTests
{
    [Fact]
    public void MakeSetAndUnionTrackComponents()
    {
        DisjointSet<int> sets = new();
        foreach (int value in new[] { 1, 2, 3, 4 })
        {
            Assert.True(sets.MakeSet(value));
        }

        Assert.False(sets.MakeSet(1));
        Assert.True(sets.Union(1, 2));
        Assert.True(sets.Union(3, 4));
        Assert.True(sets.Union(2, 3));
        Assert.False(sets.Union(1, 4));
        Assert.Equal(4, sets.Count);
        Assert.Equal(1, sets.ComponentCount);
        Assert.True(sets.AreConnected(1, 4));
    }

    [Fact]
    public void FindCompressesRepeatedPathsToTheSameRepresentative()
    {
        DisjointSet<int> sets = new();
        foreach (int value in Enumerable.Range(1, 8))
        {
            sets.MakeSet(value);
        }

        sets.Union(1, 2);
        sets.Union(3, 4);
        sets.Union(5, 6);
        sets.Union(7, 8);
        sets.Union(1, 3);
        sets.Union(5, 7);
        sets.Union(1, 5);

        int representative = sets.Find(8);
        Assert.Equal(representative, sets.Find(8));
        Assert.Equal(representative, sets.Find(6));
        Assert.Equal(1, sets.ComponentCount);
    }

    [Fact]
    public void SupportsCustomComparersAndRejectsUnknownElements()
    {
        DisjointSet<string> sets = new(StringComparer.OrdinalIgnoreCase);
        sets.MakeSet("First");
        sets.MakeSet("Second");
        sets.Union("first", "SECOND");

        Assert.Equal("First", sets.Find("FIRST"));
        Assert.True(sets.AreConnected("first", "second"));
        Assert.Throws<ArgumentException>(() => sets.Find("missing"));
    }
}
