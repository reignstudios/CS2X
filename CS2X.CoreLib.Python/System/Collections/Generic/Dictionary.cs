using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// Values by key, over the dict of Python.
    ///
    /// The entries are in three arrays, which are Python lists that grow in place: the keys,
    /// the values, and for each entry a number that says whether it is in use. A dict of Python
    /// finds the entry of a key, and it is the hash table: there are no buckets of CS2X's own,
    /// and nothing is resized by CS2X. How the dict is used depends on the key type, which the
    /// compiler decides for each Dictionary type (CS2X.TypeTraits):
    ///   - a string, a number, a bool, a char or an enum is itself the key of the dict, whose
    ///     value is the entry. Python hashes and compares it, natively, and that is the same
    ///     as "==" of C#;
    ///   - any other key (a struct, a tuple, a class) is hashed and compared the way
    ///     EqualityComparer&lt;TKey&gt;.Default says, as on every target: a struct by the
    ///     "int GetHashCode()" and "bool Equals(T other)" it declares, which it must, and a
    ///     class by its virtual GetHashCode() and Equals(object). The key of the dict is the
    ///     hash code, its value the first entry with that hash code, and the entries with one
    ///     hash code are a chain.
    /// An entry that is removed joins a list of free entries and is the next one used, so the
    /// arrays never shrink while keys come and go, and foreach, which walks the arrays, gives
    /// the entries in the order they were added as long as nothing was removed, on every
    /// version of Python (a dict keeps that order itself only from Python 3.7 on).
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
    ///   - a capacity is accepted and not used: the lists and the dict of Python grow themselves;
    ///   - Keys and Values are collections of their own types (KeyCollection, ValueCollection)
    ///     with Count, CopyTo and foreach, and nothing else.
    /// </summary>
    public class Dictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        // A dict of Python: from the key to its entry, or from a hash code to the first entry of its chain.
        private object _map;

        // The entries, one field in each array. "next" is -1 for an entry in use that ends its
        // chain, the next entry of the chain otherwise, and -3 minus the next free entry when
        // the entry is free. The arrays are as long as the entries that are or were in use.
        private int[] _next;
        private TKey[] _keys;
        private TValue[] _values;

        // The first free entry, or -1.
        private int _freeList;

        private KeyCollection _keyCollection;
        private ValueCollection _valueCollection;

        public Dictionary()
        {
            _map = NewMap();
            _next = new int[0];
            _keys = new TKey[0];
            _values = new TValue[0];
            _freeList = -1;
        }

        /// <summary>The capacity is accepted and not used: the lists and the dict of Python grow themselves.</summary>
        public Dictionary(int capacity)
        {
            _map = NewMap();
            _next = new int[0];
            _keys = new TKey[0];
            _values = new TValue[0];
            _freeList = -1;
        }

        /// <summary>A dictionary with the pairs of a collection: another dictionary, or anything foreach gives pairs of.</summary>
        public Dictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection)
        {
            _map = NewMap();
            _next = new int[0];
            _keys = new TKey[0];
            _values = new TValue[0];
            _freeList = -1;
            foreach (KeyValuePair<TKey, TValue> pair in collection) Add(pair.Key, pair.Value);
        }

        [CS2X.Native("dict")]
        private static extern object NewMap();

        // A key that is the key of the dict itself.
        [CS2X.Native("$0.get($1, -1)")]
        private static extern int Lookup(object map, TKey key);

        [CS2X.Native("$0[$1] = $2")]
        private static extern void Store(object map, TKey key, int entry);

        // Takes the key out of the dict and gives its entry, or -1.
        [CS2X.Native("$0.pop($1, -1)")]
        private static extern int Take(object map, TKey key);

        // A hash code as the key of the dict.
        [CS2X.Native("$0.get($1, -1)")]
        private static extern int LookupHash(object map, int hashCode);

        [CS2X.Native("$0[$1] = $2")]
        private static extern void StoreHash(object map, int hashCode, int entry);

        [CS2X.Native("del $0[$1]")]
        private static extern void DropHash(object map, int hashCode);

        [CS2X.Native("$0.clear()")]
        private static extern void ClearMap(object map);

        [CS2X.Native("$0.append($1)")]
        private static extern void AppendNext(int[] next, int item);

        [CS2X.Native("$0.append($1)")]
        private static extern void AppendKey(TKey[] keys, TKey key);

        [CS2X.Native("$0.append($1)")]
        private static extern void AppendValue(TValue[] values, TValue value);

        public int Count { get; private set; }

        public TValue this[TKey key]
        {
            get
            {
                int i;
                if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint) i = Lookup(_map, key);
                else i = FindEntry(key);
#if CS2X_ARGUMENT_CHECKS
                if (i < 0) ThrowKeyNotFound();
#else
                if (i < 0) return default(TValue);
#endif
                return _values[i];
            }
            set
            {
                if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint)
                {
                    int i = Lookup(_map, key);
                    if (i >= 0) _values[i] = value;
                    else Store(_map, key, NewEntry(key, value, -1));
                }
                else
                {
                    int i = FindOrAdd(key, value);
                    if (i >= 0) _values[i] = value;
                }
            }
        }

        public void Add(TKey key, TValue value)
        {
            int i;
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint)
            {
                i = Lookup(_map, key);
                if (i < 0) Store(_map, key, NewEntry(key, value, -1));
            }
            else
            {
                i = FindOrAdd(key, value);
            }
            if (i >= 0)
            {
#if CS2X_ARGUMENT_CHECKS
                ThrowDuplicateKey();
#endif
                _values[i] = value;
            }
        }

        /// <summary>Adds the key with the value and returns true, or returns false and changes nothing when the dictionary has the key.</summary>
        public bool TryAdd(TKey key, TValue value)
        {
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint)
            {
                if (Lookup(_map, key) >= 0) return false;
                Store(_map, key, NewEntry(key, value, -1));
                return true;
            }
            else
            {
                return FindOrAdd(key, value) < 0;
            }
        }

        public bool ContainsKey(TKey key)
        {
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint) return Lookup(_map, key) >= 0;
            else return FindEntry(key) >= 0;
        }

        /// <summary>Whether a key has this value (EqualityComparer&lt;TValue&gt;.Default). It looks at every entry.</summary>
        public bool ContainsValue(TValue value)
        {
            int used = _next.Length;
            for (int i = 0; i < used; i++)
            {
                if (_next[i] >= -1 && EqualityComparer<TValue>.Default.Equals(_values[i], value)) return true;
            }
            return false;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            int i;
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint) i = Lookup(_map, key);
            else i = FindEntry(key);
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
            int i;
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint) i = Lookup(_map, key);
            else i = FindEntry(key);
            return i >= 0 ? _values[i] : default(TValue);
        }

        public TValue GetValueOrDefault(TKey key, TValue defaultValue)
        {
            int i;
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint) i = Lookup(_map, key);
            else i = FindEntry(key);
            return i >= 0 ? _values[i] : defaultValue;
        }

        public bool Remove(TKey key)
        {
            int i;
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint) i = Take(_map, key);
            else i = Unlink(key);
            if (i < 0) return false;
            Free(i);
            return true;
        }

        public bool Remove(TKey key, out TValue value)
        {
            int i;
            if (CS2X.TypeTraits<TKey>.IsString || CS2X.TypeTraits<TKey>.IsInteger || CS2X.TypeTraits<TKey>.IsFloatingPoint) i = Take(_map, key);
            else i = Unlink(key);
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
            if (_next.Length == 0) return;
            ClearMap(_map);
            Array.Resize(ref _next, 0);
            Array.Resize(ref _keys, 0);
            Array.Resize(ref _values, 0);
            _freeList = -1;
            Count = 0;
        }

        /// <summary>Does nothing, and returns the capacity that was asked for or the entries there are, whichever is more: the lists and the dict of Python grow themselves.</summary>
        public int EnsureCapacity(int capacity)
        {
            int used = _next.Length;
            return capacity > used ? capacity : used;
        }

        /// <summary>
        /// Gives back the room the dictionary does not need: the entries are moved together, in
        /// the order foreach gives them, so that no free entry is left.
        /// </summary>
        public void TrimExcess()
        {
            int used = _next.Length;
            if (Count == used) return;

            int[] next = _next;
            TKey[] keys = _keys;
            TValue[] values = _values;
            _map = NewMap();
            _next = new int[0];
            _keys = new TKey[0];
            _values = new TValue[0];
            _freeList = -1;
            Count = 0;
            for (int i = 0; i < used; i++)
            {
                if (next[i] >= -1) Add(keys[i], values[i]);
            }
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
        /// "next" at i. They are GetBackingCount() long, and an entry whose "next" is below -1 is
        /// free (its key was removed): skip it. A value may be written; the keys and the "next"
        /// belong to the table. They are the arrays of the dictionary only until the dictionary
        /// is next changed: take them again after every change of the dictionary. Each target
        /// has its own backing storage, so code that uses it is written for one of them.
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
            return _next.Length;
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

        // The members above look a key up themselves where it is the key of the dict (a string,
        // a number, a bool, a char, an enum), so that a lookup is one call and not two. The
        // three methods that follow are for every other key: the dict has hash codes.

        // The entry of the key, or -1.
        private int FindEntry(TKey key)
        {
            int i = LookupHash(_map, EqualityComparer<TKey>.Default.GetHashCode(key));
            while (i >= 0)
            {
                if (EqualityComparer<TKey>.Default.Equals(_keys[i], key)) return i;
                i = _next[i];
            }
            return -1;
        }

        // The entry of the key when the dictionary has it: its value is left as it is. When it
        // does not, the key is added with the value, and what is returned is the complement of
        // its entry (below zero).
        private int FindOrAdd(TKey key, TValue value)
        {
            int hashCode = EqualityComparer<TKey>.Default.GetHashCode(key);
            int first = LookupHash(_map, hashCode);
            int i = first;
            while (i >= 0)
            {
                if (EqualityComparer<TKey>.Default.Equals(_keys[i], key)) return i;
                i = _next[i];
            }
            i = NewEntry(key, value, first);
            StoreHash(_map, hashCode, i);
            return ~i;
        }

        // An entry for the key and the value: a free one, or a new one at the end of the arrays.
        private int NewEntry(TKey key, TValue value, int next)
        {
            int i = _freeList;
            if (i >= 0)
            {
                _freeList = -3 - _next[i];
                _next[i] = next;
                _keys[i] = key;
                _values[i] = value;
            }
            else
            {
                i = _next.Length;
                AppendNext(_next, next);
                AppendKey(_keys, key);
                AppendValue(_values, value);
            }
            Count++;
            return i;
        }

        // Takes the entry of the key out of its chain and returns it, or -1. The entry still has
        // its key and value: Free lets them go.
        private int Unlink(TKey key)
        {
            int hashCode = EqualityComparer<TKey>.Default.GetHashCode(key);
            int last = -1;
            int i = LookupHash(_map, hashCode);
            while (i >= 0)
            {
                if (EqualityComparer<TKey>.Default.Equals(_keys[i], key))
                {
                    if (last >= 0) _next[last] = _next[i];
                    else if (_next[i] >= 0) StoreHash(_map, hashCode, _next[i]);
                    else DropHash(_map, hashCode);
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
                int[] next = _dictionary._next;
                while (_index < next.Length)
                {
                    int i = _index;
                    _index = i + 1;
                    if (next[i] >= -1)
                    {
                        Current = new KeyValuePair<TKey, TValue>(_dictionary._keys[i], _dictionary._values[i]);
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
                int[] next = _dictionary._next;
                TKey[] keys = _dictionary._keys;
                int used = next.Length;
                for (int i = 0; i < used; i++)
                {
                    if (next[i] >= -1)
                    {
                        array[index] = keys[i];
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
                    int[] next = _dictionary._next;
                    while (_index < next.Length)
                    {
                        int i = _index;
                        _index = i + 1;
                        if (next[i] >= -1)
                        {
                            Current = _dictionary._keys[i];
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
                int[] next = _dictionary._next;
                TValue[] values = _dictionary._values;
                int used = next.Length;
                for (int i = 0; i < used; i++)
                {
                    if (next[i] >= -1)
                    {
                        array[index] = values[i];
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
                    int[] next = _dictionary._next;
                    while (_index < next.Length)
                    {
                        int i = _index;
                        _index = i + 1;
                        if (next[i] >= -1)
                        {
                            Current = _dictionary._values[i];
                            return true;
                        }
                    }
                    return false;
                }
            }
        }
    }
}
