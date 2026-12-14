using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A set of items, over the roAssociativeArray of BrightScript: the table of
    /// Dictionary&lt;TKey, TValue&gt; without the values (see Dictionary.cs). The items are in an
    /// array, an roArray that grows in place, with a second array that says for each entry
    /// whether it is in use, and an associative array of BrightScript finds the entry of an
    /// item. Its keys are strings and nothing else, so how it is used depends on the item type,
    /// which the compiler decides for each HashSet type (CS2X.TypeTraits):
    ///   - a string is itself the key of the associative array, whose value is the entry. The
    ///     array is set to tell upper case from lower case (SetModeCaseSensitive);
    ///   - a number without a fraction, a bool, a char or an enum is the key as its text
    ///     (ToStr()), so two numbers are one key when they are equal;
    ///   - any other item (a float, a double, a struct, a tuple, a class) is hashed and compared
    ///     the way EqualityComparer&lt;T&gt;.Default says, as on every target: a struct by the
    ///     "int GetHashCode()" and "bool Equals(T other)" it declares, which it must, and a
    ///     class by its virtual GetHashCode() and Equals(object). The key of the associative
    ///     array is the text of the hash code, its value the first entry with that hash code,
    ///     and the entries with one hash code are a chain.
    /// There are no comparer objects: a set has no constructor that takes one.
    ///
    /// The set operations (UnionWith, IntersectWith, ExceptWith, SymmetricExceptWith, IsSubsetOf
    /// and the others) take anything foreach walks: another set, a list, an array, the keys of
    /// a dictionary. Each is compiled for the type it is called with.
    ///
    /// Modified from .NET, where nothing is checked by default, as everywhere in CS2X:
    ///   - a null string is not an item on this target: an associative array has no key that
    ///     is invalid, and BrightScript ends the program with its own error. A null item of a
    ///     class type is an item like any other;
    ///   - a set that is added to while a foreach walks it is not found, where .NET throws
    ///     InvalidOperationException. Remove and Clear during a foreach are allowed, as in .NET;
    ///   - foreach gives the items in the order they were added, as long as nothing was removed.
    ///     .NET promises no order and CS2X promises this one, on every target;
    ///   - a capacity is accepted and not used: the arrays of BrightScript grow themselves.
    /// </summary>
    public class HashSet<T> : IEnumerable<T>
    {
        // An roAssociativeArray: from the item, its text or the text of a hash code to an entry
        // (the first entry of a chain, for a hash code).
        private object _map;

        // The entries, one field in each array. "next" is -1 for an entry in use that ends its
        // chain, the next entry of the chain otherwise, and -3 minus the next free entry when
        // the entry is free. The arrays are as long as the entries that are or were in use.
        private int[] _next;
        private T[] _items;

        // The first free entry, or -1.
        private int _freeList;

        public HashSet()
        {
            _map = NewMap("roAssociativeArray");
            CaseSensitive(_map);
            _next = new int[0];
            _items = new T[0];
            _freeList = -1;
        }

        /// <summary>The capacity is accepted and not used: the arrays of BrightScript grow themselves.</summary>
        public HashSet(int capacity)
        {
            _map = NewMap("roAssociativeArray");
            CaseSensitive(_map);
            _next = new int[0];
            _items = new T[0];
            _freeList = -1;
        }

        /// <summary>A set with the items of a collection, each once.</summary>
        public HashSet(IEnumerable<T> collection)
        {
            _map = NewMap("roAssociativeArray");
            CaseSensitive(_map);
            _next = new int[0];
            _items = new T[0];
            _freeList = -1;
            foreach (T item in collection) Add(item);
        }

        [CS2X.Native("CreateObject($0)")]
        private static extern object NewMap(string type);

        [CS2X.Native("$0.SetModeCaseSensitive()")]
        private static extern void CaseSensitive(object map);

        // What a lookup gives is the entry, or invalid when the associative array does not have
        // the key: IsMissing asks which, and nothing else may be done with it before.
        [CS2X.Native("($0 = invalid)")]
        private static extern bool IsMissing(int entry);

        // A string as the key of the associative array.
        [CS2X.Native("$0.Lookup($1)")]
        private static extern int Lookup(object map, T item);

        [CS2X.Native("($0.Lookup($1) <> invalid)")]
        private static extern bool Has(object map, T item);

        [CS2X.Native("$0.AddReplace($1, $2)")]
        private static extern void Store(object map, T item, int entry);

        [CS2X.Native("$0.Delete($1)")]
        private static extern void Drop(object map, T item);

        // The text of a number as the key of the associative array.
        [CS2X.Native("$0.Lookup($1.ToStr())")]
        private static extern int LookupNumber(object map, T item);

        [CS2X.Native("($0.Lookup($1.ToStr()) <> invalid)")]
        private static extern bool HasNumber(object map, T item);

        [CS2X.Native("$0.AddReplace($1.ToStr(), $2)")]
        private static extern void StoreNumber(object map, T item, int entry);

        [CS2X.Native("$0.Delete($1.ToStr())")]
        private static extern void DropNumber(object map, T item);

        // The text of a hash code as the key of the associative array. The hash code is given
        // in a local: the text of the template is put after it.
        [CS2X.Native("$0.Lookup($1.ToStr())")]
        private static extern int LookupHash(object map, int hashCode);

        [CS2X.Native("$0.AddReplace($1.ToStr(), $2)")]
        private static extern void StoreHash(object map, int hashCode, int entry);

        [CS2X.Native("$0.Delete($1.ToStr())")]
        private static extern void DropHash(object map, int hashCode);

        [CS2X.Native("$0.Clear()")]
        private static extern void ClearMap(object map);

        [CS2X.Native("$0.Push($1)")]
        private static extern void AppendNext(int[] next, int item);

        [CS2X.Native("$0.Push($1)")]
        private static extern void AppendItem(T[] items, T item);

        public int Count { get; private set; }

        /// <summary>Adds the item and returns true, or returns false when the set has it.</summary>
        public bool Add(T item)
        {
            if (CS2X.TypeTraits<T>.IsString)
            {
                if (Has(_map, item)) return false;
                Store(_map, item, NewEntry(item, -1));
                return true;
            }
            else if (CS2X.TypeTraits<T>.IsInteger)
            {
                if (HasNumber(_map, item)) return false;
                StoreNumber(_map, item, NewEntry(item, -1));
                return true;
            }
            else
            {
                int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
                int first = LookupHash(_map, hashCode);
                if (IsMissing(first)) first = -1;
                int i = first;
                while (i >= 0)
                {
                    if (EqualityComparer<T>.Default.Equals(_items[i], item)) return false;
                    i = _next[i];
                }
                StoreHash(_map, hashCode, NewEntry(item, first));
                return true;
            }
        }

        public bool Contains(T item)
        {
            if (CS2X.TypeTraits<T>.IsString) return Has(_map, item);
            else if (CS2X.TypeTraits<T>.IsInteger) return HasNumber(_map, item);
            else return FindEntry(item) >= 0;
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
            int i;
            if (CS2X.TypeTraits<T>.IsString)
            {
                i = Lookup(_map, item);
                if (IsMissing(i)) return false;
                Drop(_map, item);
            }
            else if (CS2X.TypeTraits<T>.IsInteger)
            {
                i = LookupNumber(_map, item);
                if (IsMissing(i)) return false;
                DropNumber(_map, item);
            }
            else
            {
                int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
                int last = -1;
                i = LookupHash(_map, hashCode);
                if (IsMissing(i)) return false;
                while (i >= 0)
                {
                    if (EqualityComparer<T>.Default.Equals(_items[i], item))
                    {
                        if (last >= 0) _next[last] = _next[i];
                        else if (_next[i] >= 0) StoreHash(_map, hashCode, _next[i]);
                        else DropHash(_map, hashCode);
                        break;
                    }
                    last = i;
                    i = _next[i];
                }
            }
            if (i < 0) return false;
            _next[i] = -3 - _freeList;
            _items[i] = default(T);
            _freeList = i;
            Count--;
            return true;
        }

        /// <summary>Removes every item the test says true for, and returns how many that were.</summary>
        public int RemoveWhere(Predicate<T> match)
        {
            int removed = 0;
            int used = _next.Length;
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
            if (_next.Length == 0) return;
            ClearMap(_map);
            Array.Resize(ref _next, 0);
            Array.Resize(ref _items, 0);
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
            int used = _next.Length;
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
            int used = others._next.Length;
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
            bool[] found = new bool[_next.Length];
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
            bool[] found = new bool[_next.Length];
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
            bool[] found = new bool[_next.Length];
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
            bool[] found = new bool[_next.Length];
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
            int used = _next.Length;
            for (int i = 0; i < used; i++)
            {
                if (_next[i] >= -1)
                {
                    array[arrayIndex] = _items[i];
                    arrayIndex++;
                }
            }
        }

        /// <summary>Does nothing, and returns the capacity that was asked for or the entries there are, whichever is more: the arrays of BrightScript grow themselves.</summary>
        public int EnsureCapacity(int capacity)
        {
            int used = _next.Length;
            return capacity > used ? capacity : used;
        }

        /// <summary>
        /// Gives back the room the set does not need: the entries are moved together, in the
        /// order foreach gives them, so that no free entry is left.
        /// </summary>
        public void TrimExcess()
        {
            int used = _next.Length;
            if (Count == used) return;

            int[] next = _next;
            T[] items = _items;
            ClearMap(_map);
            _next = new int[0];
            _items = new T[0];
            _freeList = -1;
            Count = 0;
            for (int i = 0; i < used; i++)
            {
                if (next[i] >= -1) Add(items[i]);
            }
        }

        /// <summary>
        /// The array the set keeps its items in, itself and not a copy: with GetBackingNext()
        /// the fastest way to walk them, and unsafe. The two arrays go together: entry i is the
        /// item at i and the "next" at i. They are GetBackingCount() long, and an entry whose
        /// "next" is below -1 is free (its item was removed): skip it. Nothing may be written:
        /// the arrays belong to the table. They are the arrays of the set only until the set is
        /// next changed: take them again after every change of the set. Each target has its own
        /// backing storage, so code that uses it is written for one of them.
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
            return _next.Length;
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
            if (CS2X.TypeTraits<T>.IsString)
            {
                int i = Lookup(_map, item);
                if (IsMissing(i)) return -1;
                return i;
            }
            else if (CS2X.TypeTraits<T>.IsInteger)
            {
                int i = LookupNumber(_map, item);
                if (IsMissing(i)) return -1;
                return i;
            }
            else
            {
                int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
                int i = LookupHash(_map, hashCode);
                if (IsMissing(i)) return -1;
                while (i >= 0)
                {
                    if (EqualityComparer<T>.Default.Equals(_items[i], item)) return i;
                    i = _next[i];
                }
                return -1;
            }
        }

        // An entry for the item: a free one, or a new one at the end of the arrays.
        private int NewEntry(T item, int next)
        {
            int i = _freeList;
            if (i >= 0)
            {
                _freeList = -3 - _next[i];
                _next[i] = next;
                _items[i] = item;
            }
            else
            {
                i = _next.Length;
                AppendNext(_next, next);
                AppendItem(_items, item);
            }
            Count++;
            return i;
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
                int[] next = _set._next;
                while (_index < next.Length)
                {
                    int i = _index;
                    _index = i + 1;
                    if (next[i] >= -1)
                    {
                        Current = _set._items[i];
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
