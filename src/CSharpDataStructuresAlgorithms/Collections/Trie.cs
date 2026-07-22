using System.Text;

namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>Stores non-empty strings for exact and prefix-based lookup.</summary>
public sealed class Trie
{
    private readonly Node _root = new();

    /// <summary>Gets the number of unique strings in the trie.</summary>
    public int Count { get; private set; }

    /// <summary>Adds a string when it is not already stored.</summary>
    /// <returns><see langword="true"/> when the string was added; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Runs in O(k) time, where k is the string length. Empty strings are not stored.</remarks>
    public bool Add(string word)
    {
        ValidateWord(word, nameof(word));
        Node current = _root;
        foreach (char character in word)
        {
            if (!current.Children.TryGetValue(character, out Node? child))
            {
                child = new Node();
                current.Children.Add(character, child);
            }

            current = child;
        }

        if (current.IsWord)
        {
            return false;
        }

        current.IsWord = true;
        Count++;
        return true;
    }

    /// <summary>Returns whether a complete string is stored.</summary>
    /// <remarks>Runs in O(k) time, where k is the string length. Empty strings are not stored.</remarks>
    public bool Contains(string word)
    {
        ValidateWord(word, nameof(word));
        return TryFindNode(word, out Node? node) && node is not null && node.IsWord;
    }

    /// <summary>Removes a stored string without removing longer strings that share its prefix.</summary>
    /// <returns><see langword="true"/> when the string was removed; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Runs in O(k) time, where k is the string length. Empty strings are not stored.</remarks>
    public bool Remove(string word)
    {
        ValidateWord(word, nameof(word));
        Node current = _root;
        List<(Node Parent, char Character)> path = new(word.Length);
        foreach (char character in word)
        {
            if (!current.Children.TryGetValue(character, out Node? child))
            {
                return false;
            }

            path.Add((current, character));
            current = child;
        }

        if (!current.IsWord)
        {
            return false;
        }

        current.IsWord = false;
        Count--;
        for (int index = path.Count - 1; index >= 0; index--)
        {
            (Node parent, char character) = path[index];
            Node child = parent.Children[character];
            if (child.IsWord || child.Children.Count > 0)
            {
                break;
            }

            parent.Children.Remove(character);
        }

        return true;
    }

    /// <summary>Returns all stored strings that begin with a prefix in ordinal lexical order.</summary>
    /// <remarks>Runs in O(p + r), where p is the prefix length and r is the returned character count. An empty prefix returns every stored string.</remarks>
    public IReadOnlyList<string> FindByPrefix(string prefix)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        if (!TryFindNode(prefix, out Node? node) || node is null)
        {
            return [];
        }

        List<string> results = [];
        StringBuilder current = new(prefix);
        CollectWords(node, current, results);
        return results;
    }

    private bool TryFindNode(string text, out Node? node)
    {
        Node current = _root;
        foreach (char character in text)
        {
            if (!current.Children.TryGetValue(character, out Node? child))
            {
                node = null;
                return false;
            }

            current = child;
        }

        node = current;
        return true;
    }

    private static void CollectWords(Node node, StringBuilder current, List<string> results)
    {
        if (node.IsWord)
        {
            results.Add(current.ToString());
        }

        foreach ((char character, Node child) in node.Children)
        {
            current.Append(character);
            CollectWords(child, current, results);
            current.Length--;
        }
    }

    private static void ValidateWord(string word, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(word, parameterName);
        if (word.Length == 0)
        {
            throw new ArgumentException("Empty strings are not supported.", parameterName);
        }
    }

    private sealed class Node
    {
        public SortedDictionary<char, Node> Children { get; } = [];

        public bool IsWord { get; set; }
    }
}
