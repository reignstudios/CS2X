// The speed layout of HashSet<T>: what a build has unless it asks for the memory layout with
// "cs2x --collections memory" or its platform decides so (CS2X_COLLECTIONS_MEMORY), which is
// HashSet.Memory.cs. Each file is the whole class, and a build compiles one of them.
#if !CS2X_COLLECTIONS_MEMORY
using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A set of items in a hash table, in the layout that favors speed: the table of
    /// Dictionary&lt;TKey, TValue&gt; without the values (see Dictionary.cs). An entry is the hash
    /// code of its item, the next entry of the chain and the item.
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
        private Entry[] _entries;

        // 32 minus the number of bits of a bucket index.
        private int _shift;

        // The entries in use, free ones included: the entries after it were never used.
        private int _used;

        // The first free entry, or -1. A free entry has -3 minus the next free entry as its "next".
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
            _entries = new Entry[size];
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
                if (_entries[i].hashCode == hashCode && EqualityComparer<T>.Default.Equals(_entries[i].value, item)) return false;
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
            _entries[index].value = item;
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
                actualValue = _entries[i].value;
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
                if (_entries[i].hashCode == hashCode && EqualityComparer<T>.Default.Equals(_entries[i].value, item))
                {
                    if (last < 0) _buckets[bucket] = _entries[i].next + 1;
                    else _entries[last].next = _entries[i].next;
                    _entries[i].next = -3 - _freeList;
                    _entries[i].value = default(T);
                    _freeList = i;
                    Count--;
                    return true;
                }
                last = i;
                i = _entries[i].next;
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
                if (_entries[i].next < -1) continue;
                T item = _entries[i].value;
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
            for (int i = 0; i < used; i++) _entries[i] = default(Entry);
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
                if (!kept[i] && _entries[i].next >= -1) Remove(_entries[i].value);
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
                if (others._entries[i].next < -1) continue;
                T item = others._entries[i].value;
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
                if (_entries[i].next >= -1)
                {
                    array[arrayIndex] = _entries[i].value;
                    arrayIndex++;
                }
            }
        }

        /// <summary>Makes room for this many items at least, and returns the room there is.</summary>
        public int EnsureCapacity(int capacity)
        {
            int size = _entries.Length;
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

        /// <summary>
        /// The array the set keeps its entries in, itself and not a copy: the fastest way to walk
        /// them, and unsafe. Only its first GetBackingCount() entries were ever used, and of
        /// those an entry whose "next" is below -1 is free (its item was removed): skip it.
        /// Nothing of an entry may be written: it belongs to the table. It is the array of the
        /// set only until the set grows: after that a reference taken before is to the resized
        /// array or to an array that is no longer in use, and code must not rely on which
        /// (Array.Resize). Take it again after every change of the set. Each target and each
        /// layout has its own backing storage, so code that uses it is written for one of them.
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
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return GetEnumerator();
        }

        // The entry of the item, or -1.
        private int FindEntry(T item)
        {
            int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
            Entry[] entries = _entries;
            int i = _buckets[(int)(((uint)hashCode * 2654435769u) >> _shift)] - 1;
            while (i >= 0)
            {
                if (entries[i].hashCode == hashCode && EqualityComparer<T>.Default.Equals(entries[i].value, item)) return i;
                i = entries[i].next;
            }
            return -1;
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

        /// <summary>
        /// An entry of the table (GetBackingArray): the hash code of the item, the next entry of
        /// its chain (-1 at the end; below -1 when the entry is free) and the item.
        /// </summary>
        public struct Entry
        {
            public int hashCode;
            public int next;
            public T value;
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
                    if (set._entries[i].next >= -1)
                    {
                        Current = set._entries[i].value;
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
#endif
