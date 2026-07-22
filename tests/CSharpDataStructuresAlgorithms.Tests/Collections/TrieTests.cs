using CSharpDataStructuresAlgorithms.Collections;
using Xunit;

namespace CSharpDataStructuresAlgorithms.Tests.Collections;

public sealed class TrieTests
{
    [Fact]
    public void StoresExactWordsAndEnumeratesSharedPrefixesDeterministically()
    {
        Trie trie = new();
        foreach (string word in new[] { "cat", "car", "card", "care" })
        {
            Assert.True(trie.Add(word));
        }

        Assert.False(trie.Add("cat"));
        Assert.True(trie.Contains("card"));
        Assert.False(trie.Contains("ca"));
        Assert.Equal(new[] { "car", "card", "care" }, trie.FindByPrefix("car"));
        Assert.Equal(new[] { "car", "card", "care", "cat" }, trie.FindByPrefix(""));
        Assert.Empty(trie.FindByPrefix("missing"));
    }

    [Fact]
    public void RemovalPreservesWordsThatShareTheRemovedPrefix()
    {
        Trie trie = new();
        foreach (string word in new[] { "car", "card", "care", "cat" })
        {
            trie.Add(word);
        }

        Assert.True(trie.Remove("car"));
        Assert.False(trie.Contains("car"));
        Assert.True(trie.Contains("card"));
        Assert.True(trie.Contains("care"));
        Assert.False(trie.Remove("car"));
        Assert.True(trie.Remove("cat"));
        Assert.Equal(new[] { "card", "care" }, trie.FindByPrefix("ca"));
        Assert.Equal(2, trie.Count);
    }

    [Fact]
    public void DocumentsAndEnforcesTheEmptyStringPolicy()
    {
        Trie trie = new();

        Assert.Throws<ArgumentException>(() => trie.Add(""));
        Assert.Throws<ArgumentException>(() => trie.Contains(""));
        Assert.Throws<ArgumentException>(() => trie.Remove(""));
        Assert.Throws<ArgumentNullException>(() => trie.FindByPrefix(null!));
    }
}
