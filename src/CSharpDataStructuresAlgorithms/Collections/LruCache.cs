namespace CSharpDataStructuresAlgorithms.Collections;

/// <summary>Stores a fixed number of key-value pairs and evicts the least recently used pair first.</summary>
/// <typeparam name="TKey">The type used to identify cached values.</typeparam>
/// <typeparam name="TValue">The cached value type.</typeparam>
public sealed class LruCache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, Entry> _entries;
    private Entry? _mostRecent;
    private Entry? _leastRecent;

    /// <summary>Initializes a cache with a positive fixed capacity.</summary>
    public LruCache(int capacity, IEqualityComparer<TKey>? comparer = null)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Cache capacity must be positive.");
        }

        Capacity = capacity;
        _entries = new Dictionary<TKey, Entry>(comparer);
    }

    /// <summary>Gets the maximum number of cached pairs.</summary>
    public int Capacity { get; }

    /// <summary>Gets the number of cached pairs.</summary>
    public int Count => _entries.Count;

    /// <summary>Gets a snapshot of keys from most recently used to least recently used.</summary>
    public IReadOnlyList<TKey> KeysMostRecentFirst
    {
        get
        {
            List<TKey> keys = new(Count);
            for (Entry? current = _mostRecent; current is not null; current = current.Next)
            {
                keys.Add(current.Key);
            }

            return keys;
        }
    }

    /// <summary>Stores a value and marks its key as most recently used.</summary>
    /// <remarks>Runs in O(1) time. Inserting past capacity evicts the least recently used entry.</remarks>
    public void Set(TKey key, TValue value)
    {
        ValidateKey(key, nameof(key));
        if (_entries.TryGetValue(key, out Entry? existing))
        {
            existing.Value = value;
            MoveToMostRecent(existing);
            return;
        }

        Entry entry = new(key, value);
        _entries.Add(key, entry);
        AttachAsMostRecent(entry);
        if (Count > Capacity)
        {
            EvictLeastRecent();
        }
    }

    /// <summary>Attempts to retrieve a value and marks its key as most recently used on success.</summary>
    /// <remarks>Runs in O(1) time.</remarks>
    public bool TryGetValue(TKey key, out TValue value)
    {
        ValidateKey(key, nameof(key));
        if (!_entries.TryGetValue(key, out Entry? entry))
        {
            value = default!;
            return false;
        }

        MoveToMostRecent(entry);
        value = entry.Value;
        return true;
    }

    /// <summary>Removes a key when present.</summary>
    /// <returns><see langword="true"/> when an entry was removed; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Runs in O(1) time.</remarks>
    public bool Remove(TKey key)
    {
        ValidateKey(key, nameof(key));
        if (!_entries.Remove(key, out Entry? entry))
        {
            return false;
        }

        Detach(entry);
        return true;
    }

    /// <summary>Removes every cached pair.</summary>
    public void Clear()
    {
        _entries.Clear();
        _mostRecent = null;
        _leastRecent = null;
    }

    private void EvictLeastRecent()
    {
        Entry entry = _leastRecent!;
        _entries.Remove(entry.Key);
        Detach(entry);
    }

    private void MoveToMostRecent(Entry entry)
    {
        if (ReferenceEquals(entry, _mostRecent))
        {
            return;
        }

        Detach(entry);
        AttachAsMostRecent(entry);
    }

    private void AttachAsMostRecent(Entry entry)
    {
        entry.Previous = null;
        entry.Next = _mostRecent;
        if (_mostRecent is not null)
        {
            _mostRecent.Previous = entry;
        }
        else
        {
            _leastRecent = entry;
        }

        _mostRecent = entry;
    }

    private void Detach(Entry entry)
    {
        if (entry.Previous is not null)
        {
            entry.Previous.Next = entry.Next;
        }
        else
        {
            _mostRecent = entry.Next;
        }

        if (entry.Next is not null)
        {
            entry.Next.Previous = entry.Previous;
        }
        else
        {
            _leastRecent = entry.Previous;
        }

        entry.Previous = null;
        entry.Next = null;
    }

    private static void ValidateKey(TKey key, string parameterName)
    {
        if (key is null)
        {
            throw new ArgumentNullException(parameterName);
        }
    }

    private sealed class Entry(TKey key, TValue value)
    {
        public TKey Key { get; } = key;

        public TValue Value { get; set; } = value;

        public Entry? Previous { get; set; }

        public Entry? Next { get; set; }
    }
}
