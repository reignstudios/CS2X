using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// Values by key in a hash table, for the Micro runtime, which has no garbage collector.
    ///
    /// The table is the one of the C core library in its speed layout: an array of entries
    /// (hash code, next entry of the chain, key and value side by side) and an array of buckets,
    /// each the first entry of a chain. Both have a power of two as their length and double
    /// when the entries are used up; the bucket of a hash code is its product with a constant,
    /// shifted (Fibonacci hashing). An entry that is removed joins a list of free entries.
    ///
    /// The dictionary owns its two arrays and nothing else. Dispose frees them and the
    /// dictionary itself, so a dictionary is freed with Dispose() or by a using statement, and
    /// not with GC.Free, which would leave the arrays. Keys and values that are objects are the
    /// program's: it frees them before the dictionary (foreach gives every pair), and a key or a
    /// value that is removed or replaced is not freed by the dictionary. Remove with two "out"
    /// parameters gives the key and the value the dictionary had, so that both can be freed.
    ///
    /// Add, TryAdd and the indexer keep the key and the value they are given ([CS2X.Keeps]), so
    /// a new object written there is not freed by the compiler. A new key that is written there
    /// and that the dictionary has already (an equal one) is stored nowhere and so is left:
    /// make such a key in a variable, and free it when the dictionary did not take it. A key
    /// that is only looked up (ContainsKey, TryGetValue, Remove, reading the indexer) is lent,
    /// and the compiler frees a new one after the call.
    ///
    /// Keys are hashed and compared by EqualityComparer&lt;TKey&gt;.Default, which the compiler
    /// writes out for the key type: a number or an enum is its own hash code and compared with
    /// "==", a string by its text, a class by its virtual GetHashCode() and Equals(object), and a
    /// struct by the "int GetHashCode()" and "bool Equals(T other)" it declares, which it must.
    ///
    /// Nothing is checked by default, as everywhere in CS2X: reading a key the dictionary does
    /// not have gives the default of the value type, and Add of a key it has replaces the value.
    /// With --argument-checks the first throws KeyNotFoundException and the second
    /// ArgumentException, which end the program: this runtime has no catch. A null key is a key
    /// like any other. foreach gives the entries in the order they were added, as long as
    /// nothing was removed. Keys and Values are structs that foreach walks, with Count and
    /// CopyTo: the dictionary seen another way, and no objects.
    /// </summary>
    public class Dictionary<TKey, TValue> : IDisposable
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

        public Dictionary()
        {
            Initialize(4);
        }

        public Dictionary(int capacity)
        {
            Initialize(capacity);
        }

        /// <summary>Frees the two arrays of the dictionary and the dictionary. It must not be used afterwards.</summary>
        public void Dispose()
        {
            GC.Free(_buckets);
            GC.Free(_entries);
            GC.Free(this);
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

        public TValue this[[CS2X.Keeps] TKey key]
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

        public void Add([CS2X.Keeps] TKey key, [CS2X.Keeps] TValue value)
        {
            int i = FindOrAdd(key);
            if (i < 0) i = ~i;
#if CS2X_ARGUMENT_CHECKS
            else ThrowDuplicateKey();
#endif
            _entries[i].value = value;
        }

        /// <summary>Adds the key with the value and returns true, or returns false and changes nothing when the dictionary has the key.</summary>
        public bool TryAdd([CS2X.Keeps] TKey key, [CS2X.Keeps] TValue value)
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

        /// <summary>
        /// Removes the key and gives the key and the value the dictionary had for it: the key is
        /// the object the dictionary kept, which need not be the one that was passed.
        /// </summary>
        public bool Remove(TKey key, out TKey storedKey, out TValue value)
        {
            int i = Unlink(key);
            if (i < 0)
            {
                storedKey = default(TKey);
                value = default(TValue);
                return false;
            }
            storedKey = _entries[i].key;
            value = _entries[i].value;
            Free(i);
            return true;
        }

        /// <summary>Makes the dictionary empty. Keys and values that are objects are not freed: they are the program's.</summary>
        public void Clear()
        {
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
            GC.Free(_buckets);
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
            GC.Free(old);
        }

        /// <summary>The keys, as a collection that foreach walks. It is the dictionary seen another way, not a copy, and no object.</summary>
        public KeyCollection Keys
        {
            get { return new KeyCollection(this); }
        }

        /// <summary>The values, as a collection that foreach walks. It is the dictionary seen another way, not a copy, and no object.</summary>
        public ValueCollection Values
        {
            get { return new ValueCollection(this); }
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
            GC.Free(_buckets);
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
        public struct Enumerator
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
        public struct KeyCollection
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

            public struct Enumerator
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
        public struct ValueCollection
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

            public struct Enumerator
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
