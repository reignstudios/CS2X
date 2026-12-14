// The memory layout of Dictionary<TKey, TValue>: what a build with "cs2x --collections memory"
// has, and a build for a platform that decides so. The speed layout, which is the default of
// every platform so far, is Dictionary.cs. Each file is the whole class, and a build compiles
// one of them.
#if CS2X_COLLECTIONS_MEMORY
using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// Values by key in a hash table, in the layout that favors memory.
    ///
    /// The array of entries is always exactly as long as the dictionary: there is no spare
    /// capacity, no count field and no list of free entries. Count is the length field of the
    /// array ([NativeFieldName]), and adding a key resizes the array by one entry with
    /// Array.Resize, which the garbage collector does in place wherever the block of the array
    /// has the room. An entry is the next entry of its chain, the key and the value: the hash
    /// code of a key is not kept and is computed again when the buckets are rebuilt. The
    /// buckets are a power of two of numbers, between half as many and as many as the entries,
    /// so a chain has one or two entries on average. Removing a key moves the last entry into
    /// its place.
    ///
    /// What it costs against the speed layout: the call of the collector for every key that is
    /// added, a comparison of keys for every entry of a chain (the speed layout compares hash
    /// codes first), and the hash code of one more key for every removal.
    ///
    /// Keys are hashed and compared as in the speed layout, by EqualityComparer&lt;TKey&gt;.Default,
    /// and what is modified from .NET is the same (see Dictionary.cs), with two differences:
    ///   - foreach gives the entries in the order they were added as long as nothing was removed,
    ///     as the speed layout does, but a removal moves the last entry forward;
    ///   - a dictionary that a foreach walks may be cleared and may not be removed from: the
    ///     loop would pass over the entry that took the place of the removed one.
    /// </summary>
    public class Dictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        // The first entry of the chain of each bucket, plus one: 0 is an empty bucket, so a new array is ready.
        private int[] _buckets;

        // Exactly as long as the dictionary.
        private Entry[] _entries;

        // 32 minus the number of bits of a bucket index.
        private int _shift;

        private KeyCollection _keys;
        private ValueCollection _values;

        public Dictionary()
        {
            _buckets = new int[2];
            _entries = new Entry[0];
            _shift = 31;
        }

        /// <summary>The capacity sizes the buckets, so that they are not rebuilt while that many keys are added. The entries are always as many as the dictionary has.</summary>
        public Dictionary(int capacity)
        {
            int size = 2;
            int shift = 31;
            while (size * 2 < capacity)
            {
                size *= 2;
                shift--;
            }
            _buckets = new int[size];
            _entries = new Entry[0];
            _shift = shift;
        }

        /// <summary>A dictionary with the pairs of a collection: another dictionary, or anything foreach gives pairs of.</summary>
        public Dictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection)
        {
            _buckets = new int[2];
            _entries = new Entry[0];
            _shift = 31;
            foreach (KeyValuePair<TKey, TValue> pair in collection) Add(pair.Key, pair.Value);
        }

        [CS2X.NativeFieldName("_entries.length")]
        public int Count { get; }

        public TValue this[TKey key]
        {
            get
            {
                int i = FindEntry(key);
#if CS2X_ARGUMENT_CHECKS
                if (i < 0) ThrowKeyNotFound();
#else
                if (i < 0) return default(TValue);
#endif
                return _entries[i].value;
            }
            set
            {
                int i = FindOrAdd(key);
                if (i < 0) i = ~i;
                _entries[i].value = value;
            }
        }

        public void Add(TKey key, TValue value)
        {
            int i = FindOrAdd(key);
            if (i < 0) i = ~i;
#if CS2X_ARGUMENT_CHECKS
            else ThrowDuplicateKey();
#endif
            _entries[i].value = value;
        }

        /// <summary>Adds the key with the value and returns true, or returns false and changes nothing when the dictionary has the key.</summary>
        public bool TryAdd(TKey key, TValue value)
        {
            int i = FindOrAdd(key);
            if (i >= 0) return false;
            _entries[~i].value = value;
            return true;
        }

        public bool ContainsKey(TKey key)
        {
            return FindEntry(key) >= 0;
        }

        /// <summary>Whether a key has this value (EqualityComparer&lt;TValue&gt;.Default). It looks at every entry.</summary>
        public bool ContainsValue(TValue value)
        {
            int count = _entries.Length;
            for (int i = 0; i < count; i++)
            {
                if (EqualityComparer<TValue>.Default.Equals(_entries[i].value, value)) return true;
            }
            return false;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            int i = FindEntry(key);
            if (i >= 0)
            {
                value = _entries[i].value;
                return true;
            }
            value = default(TValue);
            return false;
        }

        /// <summary>The value of the key, or the default of the value type when the dictionary does not have the key.</summary>
        public TValue GetValueOrDefault(TKey key)
        {
            int i = FindEntry(key);
            return i >= 0 ? _entries[i].value : default(TValue);
        }

        public TValue GetValueOrDefault(TKey key, TValue defaultValue)
        {
            int i = FindEntry(key);
            return i >= 0 ? _entries[i].value : defaultValue;
        }

        public bool Remove(TKey key)
        {
            int i = Unlink(key);
            if (i < 0) return false;
            RemoveEntry(i);
            return true;
        }

        public bool Remove(TKey key, out TValue value)
        {
            int i = Unlink(key);
            if (i < 0)
            {
                value = default(TValue);
                return false;
            }
            value = _entries[i].value;
            RemoveEntry(i);
            return true;
        }

        public void Clear()
        {
            if (_entries.Length == 0) return;
            Array.Resize(ref _entries, 0);
            _buckets = new int[2];
            _shift = 31;
        }

        /// <summary>Sizes the buckets for this many entries at least, so that they are not rebuilt while keys are added, and returns the entries they are good for. The entries themselves are always as many as the dictionary has.</summary>
        public int EnsureCapacity(int capacity)
        {
            int size = _buckets.Length;
            if (size * 2 < capacity)
            {
                while (size * 2 < capacity) size *= 2;
                Rebuild(size);
            }
            return size * 2;
        }

        /// <summary>Gives back the room the dictionary does not need: the fewest buckets that are good for its entries.</summary>
        public void TrimExcess()
        {
            int size = 2;
            while (size * 2 < _entries.Length) size *= 2;
            if (size != _buckets.Length) Rebuild(size);
        }

        /// <summary>The keys, as a collection that foreach walks. It is the dictionary seen another way, not a copy.</summary>
        public KeyCollection Keys
        {
            get
            {
                if (_keys == null) _keys = new KeyCollection(this);
                return _keys;
            }
        }

        /// <summary>The values, as a collection that foreach walks. It is the dictionary seen another way, not a copy.</summary>
        public ValueCollection Values
        {
            get
            {
                if (_values == null) _values = new ValueCollection(this);
                return _values;
            }
        }

        /// <summary>
        /// The array the dictionary keeps its entries in, itself and not a copy: the fastest way
        /// to walk them, and unsafe. It is exactly as long as the dictionary, and every entry of
        /// it is in use. The value of an entry may be written; its "next" and its key belong to
        /// the table. It is the array of the dictionary only until a key is added or removed:
        /// after that a reference taken before is to the resized array or to an array that is no
        /// longer in use, and code must not rely on which (Array.Resize). Take it again after
        /// every change of the dictionary. Each target and each layout has its own backing
        /// storage, so code that uses it is written for one of them.
        /// </summary>
        public Entry[] GetBackingArray()
        {
            return _entries;
        }

        /// <summary>The number of entries of GetBackingArray() that are in use: all of them, in this layout.</summary>
        public int GetBackingCount()
        {
            return _entries.Length;
        }

        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        // C# asks for this method of the interface. It is never called and never compiled: foreach
        // calls the public method above (IEnumerable<T>).
        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            return GetEnumerator();
        }

        // The entry of the key, or -1.
        private int FindEntry(TKey key)
        {
            Entry[] entries = _entries;
            int i = _buckets[(int)(((uint)EqualityComparer<TKey>.Default.GetHashCode(key) * 2654435769u) >> _shift)] - 1;
            while (i >= 0)
            {
                if (EqualityComparer<TKey>.Default.Equals(entries[i].key, key)) return i;
                i = entries[i].next;
            }
            return -1;
        }

        // The entry of the key when the dictionary has it. When it does not, the key is added
        // with no value yet, and what is returned is the complement of its entry (below zero).
        private int FindOrAdd(TKey key)
        {
            int bucket = (int)(((uint)EqualityComparer<TKey>.Default.GetHashCode(key) * 2654435769u) >> _shift);
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (EqualityComparer<TKey>.Default.Equals(_entries[i].key, key)) return i;
                i = _entries[i].next;
            }

            int count = _entries.Length;
            Array.Resize(ref _entries, count + 1);
            _entries[count].key = key;
            if (count >= _buckets.Length * 2)
            {
                // Chains of two entries on average: twice the buckets, and every entry into its new one.
                Rebuild(_buckets.Length * 2);
            }
            else
            {
                _entries[count].next = _buckets[bucket] - 1;
                _buckets[bucket] = count + 1;
            }
            return ~count;
        }

        // Takes the entry of the key out of its chain and returns it, or -1. The entry is still
        // in the array: RemoveEntry takes it out.
        private int Unlink(TKey key)
        {
            int bucket = (int)(((uint)EqualityComparer<TKey>.Default.GetHashCode(key) * 2654435769u) >> _shift);
            int last = -1;
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (EqualityComparer<TKey>.Default.Equals(_entries[i].key, key))
                {
                    if (last < 0) _buckets[bucket] = _entries[i].next + 1;
                    else _entries[last].next = _entries[i].next;
                    return i;
                }
                last = i;
                i = _entries[i].next;
            }
            return -1;
        }

        // Takes an entry that is in no chain out of the array: the last entry moves into its
        // place, and what pointed at the last entry points at its new place.
        private void RemoveEntry(int i)
        {
            int end = _entries.Length - 1;
            if (i != end)
            {
                int bucket = (int)(((uint)EqualityComparer<TKey>.Default.GetHashCode(_entries[end].key) * 2654435769u) >> _shift);
                int j = _buckets[bucket] - 1;
                if (j == end)
                {
                    _buckets[bucket] = i + 1;
                }
                else
                {
                    while (_entries[j].next != end) j = _entries[j].next;
                    _entries[j].next = i;
                }
                _entries[i] = _entries[end];
            }
            Array.Resize(ref _entries, end);
        }

        // New buckets of the given size, a power of two, and every entry into its bucket.
        private void Rebuild(int size)
        {
            int shift = 31;
            for (int length = 2; length < size; length *= 2) shift--;
            _buckets = new int[size];
            _shift = shift;
            int count = _entries.Length;
            for (int i = 0; i < count; i++)
            {
                int bucket = (int)(((uint)EqualityComparer<TKey>.Default.GetHashCode(_entries[i].key) * 2654435769u) >> shift);
                _entries[i].next = _buckets[bucket] - 1;
                _buckets[bucket] = i + 1;
            }
        }

#if CS2X_ARGUMENT_CHECKS
        private static void ThrowKeyNotFound()
        {
            CS2X.ArgumentChecks.Failed();
            throw new KeyNotFoundException();
        }

        private static void ThrowDuplicateKey()
        {
            CS2X.ArgumentChecks.Failed();
            throw new ArgumentException("An item with the same key has already been added.");
        }
#endif

        /// <summary>
        /// An entry of the table (GetBackingArray): the next entry of its chain (-1 at the end),
        /// the key and the value.
        /// </summary>
        public struct Entry
        {
            public int next;
            public TKey key;
            public TValue value;
        }

        /// <summary>
        /// What foreach walks a dictionary with: a struct in a local of the loop. Current is a field.
        /// </summary>
        public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>
        {
            private readonly Dictionary<TKey, TValue> _dictionary;
            private int _index;

            internal Enumerator(Dictionary<TKey, TValue> dictionary)
            {
                _dictionary = dictionary;
                _index = 0;
                Current = default(KeyValuePair<TKey, TValue>);
            }

            public KeyValuePair<TKey, TValue> Current { get; private set; }

            public bool MoveNext()
            {
                Entry[] entries = _dictionary._entries;
                int i = _index;
                if (i < entries.Length)
                {
                    Current = new KeyValuePair<TKey, TValue>(entries[i].key, entries[i].value);
                    _index = i + 1;
                    return true;
                }
                return false;
            }
        }

        /// <summary>The keys of a dictionary (Dictionary.Keys): the dictionary seen as a collection of its keys.</summary>
        public sealed class KeyCollection : IEnumerable<TKey>
        {
            private readonly Dictionary<TKey, TValue> _dictionary;

            internal KeyCollection(Dictionary<TKey, TValue> dictionary)
            {
                _dictionary = dictionary;
            }

            public int Count
            {
                get { return _dictionary._entries.Length; }
            }

            /// <summary>Copies the keys into an array, from the given index on.</summary>
            public void CopyTo(TKey[] array, int index)
            {
                Entry[] entries = _dictionary._entries;
                int count = entries.Length;
                for (int i = 0; i < count; i++) array[index + i] = entries[i].key;
            }

            public Enumerator GetEnumerator()
            {
                return new Enumerator(_dictionary);
            }

            IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
            {
                return GetEnumerator();
            }

            public struct Enumerator : IEnumerator<TKey>
            {
                private readonly Dictionary<TKey, TValue> _dictionary;
                private int _index;

                internal Enumerator(Dictionary<TKey, TValue> dictionary)
                {
                    _dictionary = dictionary;
                    _index = 0;
                    Current = default(TKey);
                }

                public TKey Current { get; private set; }

                public bool MoveNext()
                {
                    Entry[] entries = _dictionary._entries;
                    int i = _index;
                    if (i < entries.Length)
                    {
                        Current = entries[i].key;
                        _index = i + 1;
                        return true;
                    }
                    return false;
                }
            }
        }

        /// <summary>The values of a dictionary (Dictionary.Values): the dictionary seen as a collection of its values.</summary>
        public sealed class ValueCollection : IEnumerable<TValue>
        {
            private readonly Dictionary<TKey, TValue> _dictionary;

            internal ValueCollection(Dictionary<TKey, TValue> dictionary)
            {
                _dictionary = dictionary;
            }

            public int Count
            {
                get { return _dictionary._entries.Length; }
            }

            /// <summary>Copies the values into an array, from the given index on.</summary>
            public void CopyTo(TValue[] array, int index)
            {
                Entry[] entries = _dictionary._entries;
                int count = entries.Length;
                for (int i = 0; i < count; i++) array[index + i] = entries[i].value;
            }

            public Enumerator GetEnumerator()
            {
                return new Enumerator(_dictionary);
            }

            IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
            {
                return GetEnumerator();
            }

            public struct Enumerator : IEnumerator<TValue>
            {
                private readonly Dictionary<TKey, TValue> _dictionary;
                private int _index;

                internal Enumerator(Dictionary<TKey, TValue> dictionary)
                {
                    _dictionary = dictionary;
                    _index = 0;
                    Current = default(TValue);
                }

                public TValue Current { get; private set; }

                public bool MoveNext()
                {
                    Entry[] entries = _dictionary._entries;
                    int i = _index;
                    if (i < entries.Length)
                    {
                        Current = entries[i].value;
                        _index = i + 1;
                        return true;
                    }
                    return false;
                }
            }
        }
    }
}
#endif
