using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A set of items in a hash table: the table of Dictionary&lt;TKey, TValue&gt; without the
    /// values (see Dictionary.cs). An entry is the hash code of its item, the next entry of the
    /// chain and the item, each in an array of its own: an array of a primitive type holds the numbers themselves in Java, and an array of structs would be an object for every entry.
    ///
    /// Items are hashed and compared by EqualityComparer&lt;T&gt;.Default, which the compiler
    /// writes out for the item type: a number or an enum is its own hash code and compared with
    /// "==", a string by its text, a class by its virtual GetHashCode() and Equals(object), and a
    /// struct by the "int GetHashCode()" and "bool Equals(T other)" it declares, which it must.
    /// There are no comparer objects: a set has no constructor that takes one.
    ///
    /// The set operations (UnionWith, IntersectWith, ExceptWith, SymmetricExceptWith, IsSubsetOf
    /// and the others) take anything foreach walks: another set, a list, an array, the keys of
    /// a dictionary. Each is compiled for the type it is called with.
    ///
    /// Modified from .NET, where nothing is checked by default, as everywhere in CS2X:
    ///   - a set that is added to while a foreach walks it is not found, where .NET throws
    ///     InvalidOperationException. Remove and Clear during a foreach are allowed, as in .NET;
    ///   - foreach gives the items in the order they were added, as long as nothing was removed.
    ///     .NET promises no order and CS2X promises this one, on every target.
    /// </summary>
    public class HashSet<T> : IEnumerable<T>
    {
        // The first entry of the chain of each bucket, plus one: 0 is an empty bucket, so a new array is ready.
        private int[] _buckets;

        // The entries, one field in each array. "next" is the next entry of the chain, -1 at the
        // end of it, and -3 minus the next free entry when the entry is free.
        private int[] _hashCodes;
        private int[] _next;
        private T[] _items;

        // 32 minus the number of bits of a bucket index.
        private int _shift;

        // The entries in use, free ones included: the entries after it were never used.
        private int _used;

        // The first free entry, or -1.
        private int _freeList;

        public HashSet()
        {
            Initialize(4);
        }

        public HashSet(int capacity)
        {
            Initialize(capacity);
        }

        /// <summary>A set with the items of a collection, each once.</summary>
        public HashSet(IEnumerable<T> collection)
        {
            Initialize(4);
            foreach (T item in collection) Add(item);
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
            _items = new T[size];
            _shift = shift;
            _freeList = -1;
        }

        public int Count { get; private set; }

        /// <summary>Adds the item and returns true, or returns false when the set has it.</summary>
        public bool Add(T item)
        {
            int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
            int bucket = (int)(((uint)hashCode * 2654435769u) >> _shift);
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (_hashCodes[i] == hashCode && EqualityComparer<T>.Default.Equals(_items[i], item)) return false;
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
            _items[index] = item;
            _buckets[bucket] = index + 1;
            Count++;
            return true;
        }

        public bool Contains(T item)
        {
            return FindEntry(item) >= 0;
        }

        /// <summary>Gives the item of the set that equals the given one, which may be another object.</summary>
        public bool TryGetValue(T equalValue, out T actualValue)
        {
            int i = FindEntry(equalValue);
            if (i >= 0)
            {
                actualValue = _items[i];
                return true;
            }
            actualValue = default(T);
            return false;
        }

        public bool Remove(T item)
        {
            int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
            int bucket = (int)(((uint)hashCode * 2654435769u) >> _shift);
            int last = -1;
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (_hashCodes[i] == hashCode && EqualityComparer<T>.Default.Equals(_items[i], item))
                {
                    if (last < 0) _buckets[bucket] = _next[i] + 1;
                    else _next[last] = _next[i];
                    _next[i] = -3 - _freeList;
                    _items[i] = default(T);
                    _freeList = i;
                    Count--;
                    return true;
                }
                last = i;
                i = _next[i];
            }
            return false;
        }

        /// <summary>Removes every item the test says true for, and returns how many that were.</summary>
        public int RemoveWhere(Predicate<T> match)
        {
            int removed = 0;
            int used = _used;
            for (int i = 0; i < used; i++)
            {
                if (_next[i] < -1) continue;
                T item = _items[i];
                if (match(item) && Remove(item)) removed++;
            }
            return removed;
        }

        public void Clear()
        {
            // The items are let go, so that the collector does not keep what the set no longer has.
            int used = _used;
            if (used == 0) return;
            int size = _buckets.Length;
            for (int i = 0; i < size; i++) _buckets[i] = 0;
            for (int i = 0; i < used; i++) _items[i] = default(T);
            _used = 0;
            _freeList = -1;
            Count = 0;
        }

        /// <summary>Adds every item of the other collection that the set does not have.</summary>
        public void UnionWith(IEnumerable<T> other)
        {
            foreach (T item in other) Add(item);
        }

        /// <summary>Removes every item of the other collection from the set.</summary>
        public void ExceptWith(IEnumerable<T> other)
        {
            foreach (T item in other) Remove(item);
        }

        /// <summary>Keeps only the items that the other collection has as well.</summary>
        public void IntersectWith(IEnumerable<T> other)
        {
            int used = _used;
            bool[] kept = new bool[used];
            foreach (T item in other)
            {
                int i = FindEntry(item);
                if (i >= 0) kept[i] = true;
            }
            for (int i = 0; i < used; i++)
            {
                if (!kept[i] && _next[i] >= -1) Remove(_items[i]);
            }
        }

        /// <summary>Keeps the items that only one of the two has: those of the set that the other collection lacks, and those of the other collection that the set lacked.</summary>
        public void SymmetricExceptWith(IEnumerable<T> other)
        {
            // The other collection may have an item more than once, and may be this set.
            HashSet<T> others = new HashSet<T>();
            foreach (T item in other) others.Add(item);
            int used = others._used;
            for (int i = 0; i < used; i++)
            {
                if (others._next[i] < -1) continue;
                T item = others._items[i];
                if (!Remove(item)) Add(item);
            }
        }

        /// <summary>Whether the other collection has every item of the set.</summary>
        public bool IsSubsetOf(IEnumerable<T> other)
        {
            bool[] found = new bool[_used];
            int count = 0;
            foreach (T item in other)
            {
                int i = FindEntry(item);
                if (i >= 0 && !found[i])
                {
                    found[i] = true;
                    count++;
                }
            }
            return count == Count;
        }

        /// <summary>Whether the other collection has every item of the set, and one more at least.</summary>
        public bool IsProperSubsetOf(IEnumerable<T> other)
        {
            bool[] found = new bool[_used];
            int count = 0;
            bool more = false;
            foreach (T item in other)
            {
                int i = FindEntry(item);
                if (i < 0)
                {
                    more = true;
                }
                else if (!found[i])
                {
                    found[i] = true;
                    count++;
                }
            }
            return more && count == Count;
        }

        /// <summary>Whether the set has every item of the other collection.</summary>
        public bool IsSupersetOf(IEnumerable<T> other)
        {
            foreach (T item in other)
            {
                if (FindEntry(item) < 0) return false;
            }
            return true;
        }

        /// <summary>Whether the set has every item of the other collection, and one more at least.</summary>
        public bool IsProperSupersetOf(IEnumerable<T> other)
        {
            bool[] found = new bool[_used];
            int count = 0;
            foreach (T item in other)
            {
                int i = FindEntry(item);
                if (i < 0) return false;
                if (!found[i])
                {
                    found[i] = true;
                    count++;
                }
            }
            return count < Count;
        }

        /// <summary>Whether the set and the other collection share an item.</summary>
        public bool Overlaps(IEnumerable<T> other)
        {
            foreach (T item in other)
            {
                if (FindEntry(item) >= 0) return true;
            }
            return false;
        }

        /// <summary>Whether the set and the other collection have the same items, however often the other collection has each.</summary>
        public bool SetEquals(IEnumerable<T> other)
        {
            bool[] found = new bool[_used];
            int count = 0;
            foreach (T item in other)
            {
                int i = FindEntry(item);
                if (i < 0) return false;
                if (!found[i])
                {
                    found[i] = true;
                    count++;
                }
            }
            return count == Count;
        }

        /// <summary>Copies the items into an array, from its start on.</summary>
        public void CopyTo(T[] array)
        {
            CopyTo(array, 0);
        }

        /// <summary>Copies the items into an array, from the given index on.</summary>
        public void CopyTo(T[] array, int arrayIndex)
        {
            int used = _used;
            for (int i = 0; i < used; i++)
            {
                if (_next[i] >= -1)
                {
                    array[arrayIndex] = _items[i];
                    arrayIndex++;
                }
            }
        }

        /// <summary>Makes room for this many items at least, and returns the room there is.</summary>
        public int EnsureCapacity(int capacity)
        {
            int size = _next.Length;
            if (size >= capacity) return size;
            while (size < capacity) size *= 2;
            Resize(size);
            return size;
        }

        /// <summary>
        /// Gives back the room the set does not need: the smallest table that holds its items,
        /// with the entries moved together in the order foreach gives them.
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
            T[] oldItems = _items;
            int used = _used;
            _buckets = new int[size];
            _hashCodes = new int[size];
            _next = new int[size];
            _items = new T[size];
            _shift = shift;
            _freeList = -1;
            int count = 0;
            for (int i = 0; i < used; i++)
            {
                if (oldNext[i] < -1) continue;
                int bucket = (int)(((uint)oldHashCodes[i] * 2654435769u) >> shift);
                _hashCodes[count] = oldHashCodes[i];
                _items[count] = oldItems[i];
                _next[count] = _buckets[bucket] - 1;
                _buckets[bucket] = count + 1;
                count++;
            }
            _used = count;
        }

        /// <summary>
        /// The array the set keeps its items in, itself and not a copy: with GetBackingNext()
        /// the fastest way to walk them, and unsafe. The two arrays go together: entry i is the
        /// item at i and the "next" at i. Only the first GetBackingCount() entries were ever
        /// used, and of those an entry whose "next" is below -1 is free (its item was removed):
        /// skip it. Nothing may be written: the arrays belong to the table. They are the arrays
        /// of the set only until the set grows: take them again after every change of the set.
        /// Each target has its own backing storage, so code that uses it is written for one of
        /// them.
        /// </summary>
        public T[] GetBackingArray()
        {
            return _items;
        }

        /// <summary>The array that says which entries are in use, itself and not a copy: an entry is free when its number here is below -1. Unsafe, see GetBackingArray().</summary>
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
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return GetEnumerator();
        }

        // The entry of the item, or -1.
        private int FindEntry(T item)
        {
            int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
            int[] hashCodes = _hashCodes;
            int[] next = _next;
            T[] items = _items;
            int i = _buckets[(int)(((uint)hashCode * 2654435769u) >> _shift)] - 1;
            while (i >= 0)
            {
                if (hashCodes[i] == hashCode && EqualityComparer<T>.Default.Equals(items[i], item)) return i;
                i = next[i];
            }
            return -1;
        }

        // Every array gets the new size, a power of two, and every entry in use is put into its new bucket.
        private void Resize(int size)
        {
            int shift = _shift;
            for (int length = _buckets.Length; length < size; length *= 2) shift--;
            Array.Resize(ref _hashCodes, size);
            Array.Resize(ref _next, size);
            Array.Resize(ref _items, size);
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


        /// <summary>
        /// What foreach walks a set with: a struct in a local of the loop. Current is a field.
        /// </summary>
        public struct Enumerator : IEnumerator<T>
        {
            private readonly HashSet<T> _set;
            private int _index;

            internal Enumerator(HashSet<T> set)
            {
                _set = set;
                _index = 0;
                Current = default(T);
            }

            public T Current { get; private set; }

            public bool MoveNext()
            {
                HashSet<T> set = _set;
                while (_index < set._used)
                {
                    int i = _index;
                    _index = i + 1;
                    if (set._next[i] >= -1)
                    {
                        Current = set._items[i];
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
