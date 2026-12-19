using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A list of items in an array that grows, for the Micro runtime, which has no garbage
    /// collector. The array has spare capacity that doubles (Array.Resize, which is realloc) and
    /// the list counts its items: Count is a field.
    ///
    /// The list owns its array and nothing else. Dispose frees the array and the list itself, so
    /// "using (List<int> list = new List<int>())" leaves nothing, and a list that is not in a
    /// using statement is freed with list.Dispose(), not with GC.Free, which would leave the
    /// array. Items that are objects are the program's: it frees them before the list, and an
    /// item that is removed or replaced is not freed by the list. Add and Insert keep the item
    /// they are given ([CS2X.Keeps]), so "list.Add(new Item())" gives the item to the list's
    /// owner and not to the compiler.
    ///
    /// Nothing is checked by default, as everywhere in CS2X: an index outside the list is found
    /// with --argument-checks (ArgumentOutOfRangeException, as in .NET), and a list that is
    /// changed while a foreach walks it is not found at all.
    /// </summary>
    public class List<T> : IDisposable
    {
        private T[] _items;

        public List()
        {
            _items = new T[4];
        }

        public List(int capacity)
        {
            _items = new T[capacity < 4 ? 4 : capacity];
        }

        /// <summary>Frees the array of the list and the list. The list must not be used afterwards.</summary>
        public void Dispose()
        {
            GC.Free(_items);
            GC.Free(this);
        }

        public int Count { get; private set; }

        public T this[int index]
        {
            get
            {
#if CS2X_ARGUMENT_CHECKS
                if (index < 0 || index >= Count) ThrowIndex();
#endif
                return _items[index];
            }
            set
            {
#if CS2X_ARGUMENT_CHECKS
                if (index < 0 || index >= Count) ThrowIndex();
#endif
                _items[index] = value;
            }
        }

        // Count is read from the list each time and not kept in a local: a local that lives across
        // the call of Array.Resize takes a register the function must save, and the path without
        // a resize would pay for it (22 million calls with Visual C++: 31 ms, and 56 ms with a local).
        public void Add([CS2X.Keeps] T item)
        {
            if (Count == _items.Length) Array.Resize(ref _items, Count * 2);
            _items[Count] = item;
            Count++;
        }

        /// <summary>Makes the list empty. Items that are objects are not freed: they are the program's.</summary>
        public void Clear()
        {
            Count = 0;
        }

        public bool Contains(T item)
        {
            return IndexOf(item) >= 0;
        }

        /// <summary>The index of the first item that equals the given one (EqualityComparer&lt;T&gt;.Default), or -1.</summary>
        public int IndexOf(T item)
        {
            int count = Count;
            for (int i = 0; i < count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(_items[i], item)) return i;
            }
            return -1;
        }

        public void Insert(int index, [CS2X.Keeps] T item)
        {
#if CS2X_ARGUMENT_CHECKS
            if (index < 0 || index > Count) ThrowIndex();
#endif
            int count = Count;
            if (count == _items.Length) Array.Resize(ref _items, count * 2);
            for (int i = count; i > index; i--) _items[i] = _items[i - 1];
            _items[index] = item;
            Count = count + 1;
        }

        public void RemoveAt(int index)
        {
#if CS2X_ARGUMENT_CHECKS
            if (index < 0 || index >= Count) ThrowIndex();
#endif
            int last = Count - 1;
            for (int i = index; i < last; i++) _items[i] = _items[i + 1];
            Count = last;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index < 0) return false;
            RemoveAt(index);
            return true;
        }

        /// <summary>A new array with the items of the list, which the caller frees.</summary>
        [CS2X.ReturnsNew]
        public T[] ToArray()
        {
            int count = Count;
            T[] result = new T[count];
            for (int i = 0; i < count; i++) result[i] = _items[i];
            return result;
        }

        /// <summary>
        /// The array the list keeps its items in, itself and not a copy: the fastest way to the
        /// items, and unsafe. It has spare capacity, so it is usually longer than the list: only
        /// its first Count items are items of the list, and its Length is not Count. What is
        /// written into it is written into the list. It is the array of the list only until the
        /// list grows: Add and Insert resize it when it is full, and after a resize a reference
        /// taken before is to the resized array or to an array that is no longer in use, and
        /// code must not rely on which (Array.Resize). Take it again after every change of the list.
        /// </summary>
        public T[] GetBackingArray()
        {
            return _items;
        }

        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

#if CS2X_ARGUMENT_CHECKS
        private static void ThrowIndex()
        {
            CS2X.ArgumentChecks.Failed();
            throw new ArgumentOutOfRangeException("index");
        }
#endif

        /// <summary>
        /// What foreach walks a list with: a struct in a local of the loop. Current is a field.
        /// </summary>
        public struct Enumerator
        {
            private readonly List<T> _list;
            private int _index;

            internal Enumerator(List<T> list)
            {
                _list = list;
                _index = 0;
                Current = default(T);
            }

            public T Current { get; private set; }

            public bool MoveNext()
            {
                List<T> list = _list;
                if (_index < list.Count)
                {
                    Current = list._items[_index];
                    _index++;
                    return true;
                }
                return false;
            }
        }
    }
}
