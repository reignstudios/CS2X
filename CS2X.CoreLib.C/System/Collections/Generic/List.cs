// The speed layout of List<T>: what a build has unless it asks for the memory layout with
// "cs2x --collections memory" or its platform decides so (CS2X_COLLECTIONS_MEMORY), which is
// List.Memory.cs. Each file is the whole class, and a build compiles one of them. A generic
// collection that is added and has both layouts is written the same way: Name.cs and
// Name.Memory.cs.
#if !CS2X_COLLECTIONS_MEMORY
using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A list of items in an array that grows, in the layout that favors speed.
    ///
    /// The array has spare capacity and the list counts its items: Count is a field. Add stores
    /// the item and counts, and the array doubles when it is full (Array.Resize, which the
    /// garbage collector does in place wherever the block of the array has the room), as in
    /// .NET. The price is memory: the array is up to twice as long as the list.
    ///
    /// Nothing is checked by default, as everywhere in CS2X: an index outside the list is found
    /// with --argument-checks (ArgumentOutOfRangeException, as in .NET), and a list that is
    /// changed while a foreach walks it is not found at all, where .NET throws
    /// InvalidOperationException.
    /// </summary>
    public class List<T> : IEnumerable<T>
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
        public void Add(T item)
        {
            if (Count == _items.Length) Array.Resize(ref _items, Count * 2);
            _items[Count] = item;
            Count++;
        }

        public void Clear()
        {
            // The items are let go, so that the collector does not keep what the list no longer has.
            int count = Count;
            for (int i = 0; i < count; i++) _items[i] = default(T);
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

        public void Insert(int index, T item)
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
            _items[last] = default(T);
            Count = last;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index < 0) return false;
            RemoveAt(index);
            return true;
        }

        /// <summary>A new array with the items of the list.</summary>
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

        // C# asks for this method of the interface. It is never called and never compiled: foreach
        // calls the public method above (IEnumerable<T>).
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return GetEnumerator();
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
        public struct Enumerator : IEnumerator<T>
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
#endif
