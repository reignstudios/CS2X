using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// Values by key in a hash table.
    ///
    /// The table is the one of .NET, with the fields of its entries in four arrays of their own
    /// (hash codes, next entry of the chain, keys, values): an array of a primitive type holds
    /// the numbers themselves in Java, and an array of structs would be an object for every
    /// entry. An array of buckets has the first entry of each chain. All have a power of two as
    /// their length and double when the entries are used up; the bucket of a hash code is its
    /// product with a constant, shifted (Fibonacci hashing), so no division is done and hash
    /// codes that share their low bits still spread. An entry that is removed joins a list of
    /// free entries and is the next one used. The HashMap of Java is not used: it would box
    /// every key and value that is a number, and compares keys its own way.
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

        // The entries, one field in each array. "next" is the next entry of the chain, -1 at the
        // end of it, and -3 minus the next free entry when the entry is free.
        private int[] _hashCodes;
        private int[] _next;
        private TKey[] _keys;
        private TValue[] _values;

        // 32 minus the number of bits of a bucket index.
        private int _shift;

        // The entries in use, free ones included: the entries after it were never used.
        private int _used;

        // The first free entry, or -1.
        private int _freeList;

        private KeyCollection _keyCollection;
        private ValueCollection _valueCollection;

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
            _hashCodes = new int[size];
            _next = new int[size];
            _keys = new TKey[size];
            _values = new TValue[size];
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
                return _values[i];
            }
            set
            {
                int i = FindOrAdd(key);
                if (i < 0) i = ~i;
                _values[i] = value;
            }
        }

        public void Add(TKey key, TValue value)
        {
            int i = FindOrAdd(key);
            if (i < 0) i = ~i;
#if CS2X_ARGUMENT_CHECKS
            else ThrowDuplicateKey();
#endif
            _values[i] = value;
        }

        /// <summary>Adds the key with the value and returns true, or returns false and changes nothing when the dictionary has the key.</summary>
        public bool TryAdd(TKey key, TValue value)
        {
            int i = FindOrAdd(key);
            if (i >= 0) return false;
            _values[~i] = value;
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
                if (_next[i] >= -1 && EqualityComparer<TValue>.Default.Equals(_values[i], value)) return true;
            }
            return false;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            int i = FindEntry(key);
            if (i >= 0)
            {
                value = _values[i];
                return true;
            }
            value = default(TValue);
            return false;
        }

        /// <summary>The value of the key, or the default of the value type when the dictionary does not have the key.</summary>
        public TValue GetValueOrDefault(TKey key)
        {
            int i = FindEntry(key);
            return i >= 0 ? _values[i] : default(TValue);
        }

        public TValue GetValueOrDefault(TKey key, TValue defaultValue)
        {
            int i = FindEntry(key);
            return i >= 0 ? _values[i] : defaultValue;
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
            value = _values[i];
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
            for (int i = 0; i < used; i++)
            {
                _next[i] = 0;
                _keys[i] = default(TKey);
                _values[i] = default(TValue);
            }
            _used = 0;
            _freeList = -1;
            Count = 0;
        }

        /// <summary>Makes room for this many entries at least, and returns the room there is.</summary>
        public int EnsureCapacity(int capacity)
        {
            int size = _next.Length;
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
            if (size == _next.Length && _used == Count) return;

            int[] oldHashCodes = _hashCodes;
            int[] oldNext = _next;
            TKey[] oldKeys = _keys;
            TValue[] oldValues = _values;
            int used = _used;
            _buckets = new int[size];
            _hashCodes = new int[size];
            _next = new int[size];
            _keys = new TKey[size];
            _values = new TValue[size];
            _shift = shift;
            _freeList = -1;
            int count = 0;
            for (int i = 0; i < used; i++)
            {
                if (oldNext[i] < -1) continue;
                int bucket = (int)(((uint)oldHashCodes[i] * 2654435769u) >> shift);
                _hashCodes[count] = oldHashCodes[i];
                _keys[count] = oldKeys[i];
                _values[count] = oldValues[i];
                _next[count] = _buckets[bucket] - 1;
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
                if (_keyCollection == null) _keyCollection = new KeyCollection(this);
                return _keyCollection;
            }
        }

        /// <summary>The values, as a collection that foreach walks. It is the dictionary seen another way, not a copy.</summary>
        public ValueCollection Values
        {
            get
            {
                if (_valueCollection == null) _valueCollection = new ValueCollection(this);
                return _valueCollection;
            }
        }

        /// <summary>
        /// The array the dictionary keeps its keys in, itself and not a copy: with
        /// GetBackingValues() and GetBackingNext() the fastest way to walk the entries, and
        /// unsafe. The three arrays go together: entry i is the key at i, the value at i and the
        /// "next" at i. Only the first GetBackingCount() entries were ever used, and of those an
        /// entry whose "next" is below -1 is free (its key was removed): skip it. A value may be
        /// written; the keys and the "next" belong to the table. They are the arrays of the
        /// dictionary only until the dictionary grows: take them again after every change of the
        /// dictionary. Each target has its own backing storage, so code that uses it is written
        /// for one of them.
        /// </summary>
        public TKey[] GetBackingKeys()
        {
            return _keys;
        }

        /// <summary>The array the dictionary keeps its values in, itself and not a copy: unsafe, see GetBackingKeys().</summary>
        public TValue[] GetBackingValues()
        {
            return _values;
        }

        /// <summary>The array that says which entries are in use, itself and not a copy: an entry is free when its number here is below -1. Unsafe, see GetBackingKeys().</summary>
        public int[] GetBackingNext()
        {
            return _next;
        }

        /// <summary>The number of entries of the backing arrays that are or were in use: free ones are among them.</summary>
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
            int[] hashCodes = _hashCodes;
            int[] next = _next;
            TKey[] keys = _keys;
            int i = _buckets[(int)(((uint)hashCode * 2654435769u) >> _shift)] - 1;
            while (i >= 0)
            {
                if (hashCodes[i] == hashCode && EqualityComparer<TKey>.Default.Equals(keys[i], key)) return i;
                i = next[i];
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
                if (_hashCodes[i] == hashCode && EqualityComparer<TKey>.Default.Equals(_keys[i], key)) return i;
                i = _next[i];
            }

            int index = _freeList;
            if (index >= 0)
            {
                _freeList = -3 - _next[index];
            }
            else
            {
                index = _used;
                if (index == _next.Length)
                {
                    Resize(index * 2);
                    bucket = (int)(((uint)hashCode * 2654435769u) >> _shift);
                }
                _used = index + 1;
            }
            _hashCodes[index] = hashCode;
            _next[index] = _buckets[bucket] - 1;
            _keys[index] = key;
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
                if (_hashCodes[i] == hashCode && EqualityComparer<TKey>.Default.Equals(_keys[i], key))
                {
                    if (last < 0) _buckets[bucket] = _next[i] + 1;
                    else _next[last] = _next[i];
                    return i;
                }
                last = i;
                i = _next[i];
            }
            return -1;
        }

        private void Free(int i)
        {
            _next[i] = -3 - _freeList;
            _keys[i] = default(TKey);
            _values[i] = default(TValue);
            _freeList = i;
            Count--;
        }

        // Every array gets the new size, a power of two, and every entry in use is put into its new bucket.
        private void Resize(int size)
        {
            int shift = _shift;
            for (int length = _buckets.Length; length < size; length *= 2) shift--;
            Array.Resize(ref _hashCodes, size);
            Array.Resize(ref _next, size);
            Array.Resize(ref _keys, size);
            Array.Resize(ref _values, size);
            _buckets = new int[size];
            _shift = shift;
            int used = _used;
            for (int i = 0; i < used; i++)
            {
                if (_next[i] < -1) continue;
                int bucket = (int)(((uint)_hashCodes[i] * 2654435769u) >> shift);
                _next[i] = _buckets[bucket] - 1;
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
                    if (dictionary._next[i] >= -1)
                    {
                        Current = new KeyValuePair<TKey, TValue>(dictionary._keys[i], dictionary._values[i]);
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
                    if (dictionary._next[i] >= -1)
                    {
                        array[index] = dictionary._keys[i];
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
                        if (dictionary._next[i] >= -1)
                        {
                            Current = dictionary._keys[i];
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
                    if (dictionary._next[i] >= -1)
                    {
                        array[index] = dictionary._values[i];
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
                        if (dictionary._next[i] >= -1)
                        {
                            Current = dictionary._values[i];
                            return true;
                        }
                    }
                    return false;
                }
            }
        }
    }
}
