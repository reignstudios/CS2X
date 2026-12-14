// The memory layout of HashSet<T>: what a build with "cs2x --collections memory" has, and a
// build for a platform that decides so. The speed layout, which is the default of every platform
// so far, is HashSet.cs. Each file is the whole class, and a build compiles one of them.
#if CS2X_COLLECTIONS_MEMORY
using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A set of items in a hash table, in the layout that favors memory: the table of
    /// Dictionary&lt;TKey, TValue&gt; in this layout without the values (see Dictionary.Memory.cs).
    /// The array of entries is always exactly as long as the set, Count is the length field of
    /// that array, an entry is the next entry of its chain and the item, and removing an item
    /// moves the last entry into its place.
    ///
    /// Items are hashed and compared as in the speed layout, by EqualityComparer&lt;T&gt;.Default,
    /// the set operations take anything foreach walks, and what is modified from .NET is the
    /// same (see HashSet.cs), with two differences:
    ///   - foreach gives the items in the order they were added as long as nothing was removed,
    ///     as the speed layout does, but Remove moves the last item forward. The operations that
    ///     remove several items at once (IntersectWith, ExceptWith, RemoveWhere) keep the order
    ///     of those that stay;
    ///   - a set that a foreach walks may be cleared and may not be removed from: the loop would
    ///     pass over the item that took the place of the removed one.
    /// </summary>
    public class HashSet<T> : IEnumerable<T>
    {
        // The first entry of the chain of each bucket, plus one: 0 is an empty bucket, so a new array is ready.
        private int[] _buckets;

        // Exactly as long as the set.
        private Entry[] _entries;

        // 32 minus the number of bits of a bucket index.
        private int _shift;

        public HashSet()
        {
            _buckets = new int[2];
            _entries = new Entry[0];
            _shift = 31;
        }

        /// <summary>The capacity sizes the buckets, so that they are not rebuilt while that many items are added. The entries are always as many as the set has.</summary>
        public HashSet(int capacity)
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

        /// <summary>A set with the items of a collection, each once.</summary>
        public HashSet(IEnumerable<T> collection)
        {
            _buckets = new int[2];
            _entries = new Entry[0];
            _shift = 31;
            foreach (T item in collection) Add(item);
        }

        [CS2X.NativeFieldName("_entries.length")]
        public int Count { get; }

        /// <summary>Adds the item and returns true, or returns false when the set has it.</summary>
        public bool Add(T item)
        {
            int bucket = (int)(((uint)EqualityComparer<T>.Default.GetHashCode(item) * 2654435769u) >> _shift);
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (EqualityComparer<T>.Default.Equals(_entries[i].value, item)) return false;
                i = _entries[i].next;
            }

            int count = _entries.Length;
            Array.Resize(ref _entries, count + 1);
            _entries[count].value = item;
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
            int bucket = (int)(((uint)EqualityComparer<T>.Default.GetHashCode(item) * 2654435769u) >> _shift);
            int last = -1;
            int i = _buckets[bucket] - 1;
            while (i >= 0)
            {
                if (EqualityComparer<T>.Default.Equals(_entries[i].value, item))
                {
                    if (last < 0) _buckets[bucket] = _entries[i].next + 1;
                    else _entries[last].next = _entries[i].next;
                    RemoveEntry(i);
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
            int count = _entries.Length;
            bool[] kept = new bool[count];
            for (int i = 0; i < count; i++) kept[i] = !match(_entries[i].value);
            return KeepOnly(kept);
        }

        public void Clear()
        {
            if (_entries.Length == 0) return;
            Array.Resize(ref _entries, 0);
            _buckets = new int[2];
            _shift = 31;
        }

        /// <summary>Adds every item of the other collection that the set does not have.</summary>
        public void UnionWith(IEnumerable<T> other)
        {
            foreach (T item in other) Add(item);
        }

        /// <summary>Removes every item of the other collection from the set.</summary>
        public void ExceptWith(IEnumerable<T> other)
        {
            // The items are marked first and removed afterwards: the other collection may be this set.
            int count = _entries.Length;
            bool[] kept = new bool[count];
            for (int i = 0; i < count; i++) kept[i] = true;
            foreach (T item in other)
            {
                int i = FindEntry(item);
                if (i >= 0) kept[i] = false;
            }
            KeepOnly(kept);
        }

        /// <summary>Keeps only the items that the other collection has as well.</summary>
        public void IntersectWith(IEnumerable<T> other)
        {
            bool[] kept = new bool[_entries.Length];
            foreach (T item in other)
            {
                int i = FindEntry(item);
                if (i >= 0) kept[i] = true;
            }
            KeepOnly(kept);
        }

        /// <summary>Keeps the items that only one of the two has: those of the set that the other collection lacks, and those of the other collection that the set lacked.</summary>
        public void SymmetricExceptWith(IEnumerable<T> other)
        {
            // The other collection may have an item more than once, and may be this set.
            HashSet<T> others = new HashSet<T>();
            foreach (T item in other) others.Add(item);
            int count = others._entries.Length;
            for (int i = 0; i < count; i++)
            {
                T item = others._entries[i].value;
                if (!Remove(item)) Add(item);
            }
        }

        /// <summary>Whether the other collection has every item of the set.</summary>
        public bool IsSubsetOf(IEnumerable<T> other)
        {
            bool[] found = new bool[_entries.Length];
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
            return count == _entries.Length;
        }

        /// <summary>Whether the other collection has every item of the set, and one more at least.</summary>
        public bool IsProperSubsetOf(IEnumerable<T> other)
        {
            bool[] found = new bool[_entries.Length];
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
            return more && count == _entries.Length;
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
            bool[] found = new bool[_entries.Length];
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
            return count < _entries.Length;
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
            bool[] found = new bool[_entries.Length];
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
            return count == _entries.Length;
        }

        /// <summary>Copies the items into an array, from its start on.</summary>
        public void CopyTo(T[] array)
        {
            CopyTo(array, 0);
        }

        /// <summary>Copies the items into an array, from the given index on.</summary>
        public void CopyTo(T[] array, int arrayIndex)
        {
            int count = _entries.Length;
            for (int i = 0; i < count; i++) array[arrayIndex + i] = _entries[i].value;
        }

        /// <summary>Sizes the buckets for this many items at least, so that they are not rebuilt while items are added, and returns the items they are good for. The entries themselves are always as many as the set has.</summary>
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

        /// <summary>Gives back the room the set does not need: the fewest buckets that are good for its items.</summary>
        public void TrimExcess()
        {
            int size = 2;
            while (size * 2 < _entries.Length) size *= 2;
            if (size != _buckets.Length) Rebuild(size);
        }

        /// <summary>
        /// The array the set keeps its entries in, itself and not a copy: the fastest way to walk
        /// them, and unsafe. It is exactly as long as the set, and every entry of it is in use.
        /// Nothing of an entry may be written: it belongs to the table. It is the array of the
        /// set only until an item is added or removed: after that a reference taken before is to
        /// the resized array or to an array that is no longer in use, and code must not rely on
        /// which (Array.Resize). Take it again after every change of the set. Each target and
        /// each layout has its own backing storage, so code that uses it is written for one of
        /// them.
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
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return GetEnumerator();
        }

        // The entry of the item, or -1.
        private int FindEntry(T item)
        {
            Entry[] entries = _entries;
            int i = _buckets[(int)(((uint)EqualityComparer<T>.Default.GetHashCode(item) * 2654435769u) >> _shift)] - 1;
            while (i >= 0)
            {
                if (EqualityComparer<T>.Default.Equals(entries[i].value, item)) return i;
                i = entries[i].next;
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
                int bucket = (int)(((uint)EqualityComparer<T>.Default.GetHashCode(_entries[end].value) * 2654435769u) >> _shift);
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

        // Keeps the entries that are marked, in their order, and returns how many were removed.
        private int KeepOnly(bool[] kept)
        {
            int count = _entries.Length;
            int left = 0;
            for (int i = 0; i < count; i++)
            {
                if (!kept[i]) continue;
                if (left != i) _entries[left] = _entries[i];
                left++;
            }
            if (left == count) return 0;
            Array.Resize(ref _entries, left);
            Rebuild(_buckets.Length);
            return count - left;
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
                int bucket = (int)(((uint)EqualityComparer<T>.Default.GetHashCode(_entries[i].value) * 2654435769u) >> shift);
                _entries[i].next = _buckets[bucket] - 1;
                _buckets[bucket] = i + 1;
            }
        }

        /// <summary>An entry of the table (GetBackingArray): the next entry of its chain (-1 at the end) and the item.</summary>
        public struct Entry
        {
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
                Entry[] entries = _set._entries;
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
#endif
