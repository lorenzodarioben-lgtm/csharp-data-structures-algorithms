using CSharpDataStructuresAlgorithms.Collections;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Collections;

public sealed class AvlTreeTests
{
    [Theory]
    [InlineData(new[] { 30, 20, 10 })]
    [InlineData(new[] { 10, 20, 30 })]
    [InlineData(new[] { 30, 10, 20 })]
    [InlineData(new[] { 10, 30, 20 })]
    public void BalancesAllRotationShapes(int[] values)
    {
        AvlTree<int> tree = new();
        foreach (int value in values)
        {
            Assert.True(tree.Add(value));
        }

        Assert.Equal(new[] { 10, 20, 30 }, tree.InOrder());
        Assert.Equal(2, tree.Height);
        Assert.True(tree.ValidateInvariants());
    }

    [Fact]
    public void RemovesLeavesSingleChildNodesAndTwoChildNodes()
    {
        AvlTree<int> tree = new();
        foreach (int value in new[] { 20, 10, 30, 5, 15, 25, 40, 35 })
        {
            tree.Add(value);
        }

        Assert.True(tree.Remove(5));
        Assert.True(tree.Remove(40));
        Assert.True(tree.Remove(20));
        Assert.False(tree.Remove(99));
        Assert.Equal(new[] { 10, 15, 25, 30, 35 }, tree.InOrder());
        Assert.Equal(5, tree.Count);
        Assert.True(tree.ValidateInvariants());
    }

    [Fact]
    public void RejectsDuplicatesAndUsesCustomOrdering()
    {
        AvlTree<int> tree = new(Comparer<int>.Create((left, right) => right.CompareTo(left)));
        Assert.True(tree.Add(1));
        Assert.True(tree.Add(3));
        Assert.True(tree.Add(2));
        Assert.False(tree.Add(2));

        Assert.True(tree.Contains(3));
        Assert.False(tree.Contains(4));
        Assert.Equal(new[] { 3, 2, 1 }, tree.InOrder());
        Assert.True(tree.ValidateInvariants());
    }
}
