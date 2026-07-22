using CSharpDataStructuresAlgorithms.Collections;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Collections;

public sealed class LruCacheTests
{
    [Fact]
    public void ReadsAndWritesUpdateRecencyBeforeEviction()
    {
        LruCache<string, int> cache = new(2);
        cache.Set("a", 1);
        cache.Set("b", 2);

        Assert.True(cache.TryGetValue("a", out int value));
        Assert.Equal(1, value);
        cache.Set("c", 3);

        Assert.False(cache.TryGetValue("b", out _));
        Assert.Equal(new[] { "c", "a" }, cache.KeysMostRecentFirst);
        Assert.True(cache.TryGetValue("a", out _));
        Assert.Equal(new[] { "a", "c" }, cache.KeysMostRecentFirst);
    }

    [Fact]
    public void UpdatingAnExistingKeyDoesNotChangeCountAndUsesTheConfiguredComparer()
    {
        LruCache<string, string> cache = new(2, StringComparer.OrdinalIgnoreCase);
        cache.Set("First", "original");
        cache.Set("Second", "second");
        cache.Set("FIRST", "updated");

        Assert.Equal(2, cache.Count);
        Assert.True(cache.TryGetValue("first", out string? value));
        Assert.Equal("updated", value);
        Assert.Equal(new[] { "First", "Second" }, cache.KeysMostRecentFirst);
    }

    [Fact]
    public void RemovesAndClearsEntriesAndRejectsInvalidCapacity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LruCache<int, int>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LruCache<int, int>(-1));

        LruCache<int, string> cache = new(2);
        cache.Set(1, "one");
        Assert.True(cache.Remove(1));
        Assert.False(cache.Remove(1));
        cache.Set(2, "two");
        cache.Clear();

        Assert.Equal(0, cache.Count);
        Assert.Empty(cache.KeysMostRecentFirst);
        Assert.False(cache.TryGetValue(2, out _));
    }
}
