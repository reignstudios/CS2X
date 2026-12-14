// The speed layout of Dictionary<TKey, TValue>: what a build has unless it asks for the memory
// layout with "cs2x --collections memory" or its platform decides so (CS2X_COLLECTIONS_MEMORY),
// which is Dictionary.Memory.cs. Each file is the whole class, and a build compiles one of them.
#if !CS2X_COLLECTIONS_MEMORY
using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// Values by key in a hash table, in the layout that favors speed.
    ///
    /// The table is the one of .NET: an array of entries (hash code, next entry of the chain, key
    /// and value side by side, so that a lookup reads one piece of memory) and an array of
    /// buckets, each the first entry of a chain. Both have a power of two as their length and
    /// double when the entries are used up; the bucket of a hash code is its product with a
    /// constant, shifted (Fibonacci hashing), so no division is done and hash codes that share
    /// their low bits (addresses, multiples) still spread. An entry that is removed joins a list
    /// of free entries and is the next one used.
    ///
    /// Keys are hashed and compared by EqualityComparer&lt;TKey&gt;.Default, which the compiler
    /// writes out for the key type: a number or an enum is its own hash code and compared with
    /// "==", a string by its text, a class by its virtual GetHashCode() and Equals(object), and a
    /// struct by the "int GetHashCode()" and "bool Equals(T other)" it declares, which it must.
    /// There are no comparer objects: a dictionary has no constructor that takes one.
    ///
    /// Modified from .NET, where nothing is checked by default, as everywhere in CS2X:
    ///   - reading a key the dictionary does not have (the indexer) gives the default of the value
    ///     type, and Add of a key it has replaces the value, as the indexer does. With
    ///     --argument-checks the first throws KeyNotFoundException and the second
    ///     ArgumentException, as in .NET;
    ///   - a null key is a key like any other;
    ///   - a dictionary that is added to while a foreach walks it is not found, where .NET throws
    ///     InvalidOperationException. Remove and Clear during a foreach are allowed, as in .NET;
    ///   - foreach gives the entries in the order they were added, as long as nothing was
    ///     removed. .NET promises no order and CS2X promises this one, on every target;
    ///   - Keys and Values are collections of their own types (KeyCollection, ValueCollection)
    ///     with Count, CopyTo and foreach, and nothing else.
    /// </summary>
    public class Dictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        // The first entry of the chain of each bucket, plus one: 0 is an empty bucket, so a new array is ready.
        private int[] _buckets;
        private Entry[] _entries;

        // 32 minus the number of bits of a bucket index.
        private int _shift;

        // The entries in use, free ones included: the entries after it were never used.
        private int _used;

        // The first free entry, or -1. A free entry has -3 minus the next free entry as its "next".
        private int _freeList;

        private KeyCollection _keys;
        private ValueCollection _values;

        public Dictionary()
        {
            Initialize(4);
        }

        public Dictionary(int capacity)
        {
            Initialize(capacity);
        }

        /// <summary>A dictionary with the pairs of a collection: another dictionary, or anything foreach gives pairs of.</summary>
        public Dictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection)
        {
            Initialize(4);
            foreach (KeyValuePair<TKey, TValue> pair in collection) Add(pair.Key, pair.Value);
        }

        private void Initialize(int capacity)
        {
            int size = 4;
            int shift = 30;
            while (size < capacity)
            {
                size *= 2;
                shift--;
            }
            _buckets = new int[size];
            _entries = new Entry[size];
            _shift = shift;
            _freeList = -1;
        }

        public int Count { get; private set; }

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
            int used = _used;
            for (int i = 0; i < used; i++)
            {
                if (_entries[i].next >= -1 && EqualityComparer<TValue>.Default.Equals(_entries[i].value, value)) return true;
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
            Free(i);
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
            Free(i);
            return true;
        }

        public void Clear()
        {
            // The keys and values are let go, so that the collector does not keep what the dictionary no longer has.
            int used = _used;
            if (used == 0) return;
            int size = _buckets.Length;
            for (int i = 0; i < size; i++) _buckets[i] = 0;
            for (int i = 0; i < used; i++) _entries[i] = default(Entry);
            _used = 0;
            _freeList = -1;
            Count = 0;
        }

        /// <summary>Makes room for this many entries at least, and returns the room there is.</summary>
        public int EnsureCapacity(int capacity)
        {
            int size = _entries.Length;
            if (size >= capacity) return size;
            while (size < capacity) size *= 2;
            Resize(size);
            return size;
        }

        /// <summary>
        /// Gives back the room the dictionary does not need: the smallest table that holds its
        /// entries, with the entries moved together in the order foreach gives them.
        /// </summary>
        public void TrimExcess()
        {
            int size = 4;
            int shift = 30;
            while (size < Count)
            {
                size *= 2;
                shift--;
            }
            if (size == _entries.Length && _used == Count) return;

            Entry[] old = _entries;
            int used = _used;
            _buckets = new int[size];
            _entries = new Entry[size];
            _shift = shift;
            _freeList = -1;
            int count = 0;
            for (int i = 0; i < used; i++)
            {
                if (old[i].next < -1) continue;
                int bucket = (int)(((uint)old[i].hashCode * 2654435769u) >> shift);
                _entries[count] = old[i];
                _entries[count].next = _buckets[bucket] - 1;
                _buckets[bucket] = count + 1;
                count++;
            }
            _used = count;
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
        /// to walk them, and unsafe. Only its first GetBackingCount() entries were ever used, and
        /// of those an entry whose "next" is below -1 is free (its key was removed): skip it. The
        /// value of an entry may be written; its hash code, its "next" and its key belong to the
        /// table. It is the array of the dictionary only until the dictionary grows: after that a
        /// reference taken before is to the resized array or to an array that is no longer in
        /// use, and code must not rely on which (Array.Resize). Take it again after every change
        /// of the dictionary. Each target and each layout has its own backing storage, so code
        /// that uses it is written for one of them.
        /// </summary>
        public Entry[] GetBackingArray()
        {
            return _entries;
        }

        /// <summary>The number of entries of GetBackingArray() that are or were in use: free ones are among them.</summary>
        public int GetBackingCount()
        {
            return _used;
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
            int hashCode = EqualityComparer<TKey>.Default.GetHashCode(key);
            Entry[] entries = _entries;
            int i = _buckets[(int)(((uint)hashCode * 2654435769u) >> _shift)] - 1;
            while (i >= 0)
            {
                if (entries[i].hashCode == hashCode && EqualityComparer<TKey>.Default.Equals(entries[i].key, key)) return i;
                i = entries[i].next;
            }
            return -1;
        }

        // The entry of the key when the dictionary has it. When it does not, the key is added
        // with no value yet, and what is returned is the complement of its entry (below zero).
        private int FindOrAdd(TKey key)
        {
            int hashCode = EqualityComparer<TKey>.Default.GetHashCode(key);
            int bucket = (int)(((uint)hashCode * 2654435769u) >> _shift);
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (_entries[i].hashCode == hashCode && EqualityComparer<TKey>.Default.Equals(_entries[i].key, key)) return i;
                i = _entries[i].next;
            }

            int index = _freeList;
            if (index >= 0)
            {
                _freeList = -3 - _entries[index].next;
            }
            else
            {
                index = _used;
                if (index == _entries.Length)
                {
                    Resize(index * 2);
                    bucket = (int)(((uint)hashCode * 2654435769u) >> _shift);
                }
                _used = index + 1;
            }
            _entries[index].hashCode = hashCode;
            _entries[index].next = _buckets[bucket] - 1;
            _entries[index].key = key;
            _buckets[bucket] = index + 1;
            Count++;
            return ~index;
        }

        // Takes the entry of the key out of its chain and returns it, or -1. The entry still has
        // its key and value: Free lets them go.
        private int Unlink(TKey key)
        {
            int hashCode = EqualityComparer<TKey>.Default.GetHashCode(key);
            int bucket = (int)(((uint)hashCode * 2654435769u) >> _shift);
            int last = -1;
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (_entries[i].hashCode == hashCode && EqualityComparer<TKey>.Default.Equals(_entries[i].key, key))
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

        private void Free(int i)
        {
            _entries[i].hashCode = 0;
            _entries[i].next = -3 - _freeList;
            _entries[i].key = default(TKey);
            _entries[i].value = default(TValue);
            _freeList = i;
            Count--;
        }

        // Both arrays get the new size, a power of two, and every entry in use is put into its new bucket.
        private void Resize(int size)
        {
            int shift = _shift;
            for (int length = _buckets.Length; length < size; length *= 2) shift--;
            Array.Resize(ref _entries, size);
            _buckets = new int[size];
            _shift = shift;
            int used = _used;
            for (int i = 0; i < used; i++)
            {
                if (_entries[i].next < -1) continue;
                int bucket = (int)(((uint)_entries[i].hashCode * 2654435769u) >> shift);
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
        /// An entry of the table (GetBackingArray): the hash code of the key, the next entry of
        /// its chain (-1 at the end; below -1 when the entry is free), the key and the value.
        /// </summary>
        public struct Entry
        {
            public int hashCode;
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
                Dictionary<TKey, TValue> dictionary = _dictionary;
                while (_index < dictionary._used)
                {
                    int i = _index;
                    _index = i + 1;
                    if (dictionary._entries[i].next >= -1)
                    {
                        Current = new KeyValuePair<TKey, TValue>(dictionary._entries[i].key, dictionary._entries[i].value);
                        return true;
                    }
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
                get { return _dictionary.Count; }
            }

            /// <summary>Copies the keys into an array, from the given index on.</summary>
            public void CopyTo(TKey[] array, int index)
            {
                Dictionary<TKey, TValue> dictionary = _dictionary;
                int used = dictionary._used;
                for (int i = 0; i < used; i++)
                {
                    if (dictionary._entries[i].next >= -1)
                    {
                        array[index] = dictionary._entries[i].key;
                        index++;
                    }
                }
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
                    Dictionary<TKey, TValue> dictionary = _dictionary;
                    while (_index < dictionary._used)
                    {
                        int i = _index;
                        _index = i + 1;
                        if (dictionary._entries[i].next >= -1)
                        {
                            Current = dictionary._entries[i].key;
                            return true;
                        }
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
                get { return _dictionary.Count; }
            }

            /// <summary>Copies the values into an array, from the given index on.</summary>
            public void CopyTo(TValue[] array, int index)
            {
                Dictionary<TKey, TValue> dictionary = _dictionary;
                int used = dictionary._used;
                for (int i = 0; i < used; i++)
                {
                    if (dictionary._entries[i].next >= -1)
                    {
                        array[index] = dictionary._entries[i].value;
                        index++;
                    }
                }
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
                    Dictionary<TKey, TValue> dictionary = _dictionary;
                    while (_index < dictionary._used)
                    {
                        int i = _index;
                        _index = i + 1;
                        if (dictionary._entries[i].next >= -1)
                        {
                            Current = dictionary._entries[i].value;
                            return true;
                        }
                    }
                    return false;
                }
            }
        }
    }
}
#endif
