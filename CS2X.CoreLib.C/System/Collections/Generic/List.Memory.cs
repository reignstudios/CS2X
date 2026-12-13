// The memory layout of List<T>: what a build with "cs2x --collections memory" has, and a build
// for a platform that decides so. The speed layout, which is the default of every platform so
// far, is List.cs. Each file is the whole class, and a build compiles one of them.
#if CS2X_COLLECTIONS_MEMORY
using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A list of items in an array that grows, in the layout that favors memory.
    ///
    /// The array is always exactly as long as the list: there is no spare capacity and no count
    /// field, so a list is one reference and its items are the only memory it holds. Count is
    /// the length field of the array ([NativeFieldName]), and Add resizes the array by one item
    /// with Array.Resize, which the garbage collector does in place wherever the block of the
    /// array has the room, as realloc does in C. Nothing is copied where it has, so adding
    /// stays cheap; what it costs against the speed layout is the call of the collector for
    /// every item (measured: two to three times the time of an Add), and what it saves is
    /// the spare capacity (measured: 200,000 lists of 20 numbers each take 32 MB of heap, and
    /// 57 MB in the speed layout).
    ///
    /// Nothing is checked by default, as everywhere in CS2X: an index outside the list is found
    /// with --argument-checks (ArgumentOutOfRangeException, as in .NET) or --bounds-checks, and a
    /// list that is changed while a foreach walks it is not found at all, where .NET throws
    /// InvalidOperationException.
    /// </summary>
    public class List<T> : IEnumerable<T>
    {
        private T[] _items;

        public List()
        {
            _items = new T[0];
        }

        /// <summary>The capacity is accepted and not used: the array is always as long as the list.</summary>
        public List(int capacity)
        {
            _items = new T[0];
        }

        [CS2X.NativeFieldName("_items.length")]
        public int Count { get; }

        public T this[int index]
        {
            get
            {
#if CS2X_ARGUMENT_CHECKS
                if (index < 0 || index >= _items.Length) ThrowIndex();
#endif
                return _items[index];
            }
            set
            {
#if CS2X_ARGUMENT_CHECKS
                if (index < 0 || index >= _items.Length) ThrowIndex();
#endif
                _items[index] = value;
            }
        }

        public void Add(T item)
        {
            int count = _items.Length;
            Array.Resize(ref _items, count + 1);
            _items[count] = item;
        }

        public void Clear()
        {
            Array.Resize(ref _items, 0);
        }

        public bool Contains(T item)
        {
            return IndexOf(item) >= 0;
        }

        /// <summary>The index of the first item that equals the given one (EqualityComparer&lt;T&gt;.Default), or -1.</summary>
        public int IndexOf(T item)
        {
            int count = _items.Length;
            for (int i = 0; i < count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(_items[i], item)) return i;
            }
            return -1;
        }

        public void Insert(int index, T item)
        {
#if CS2X_ARGUMENT_CHECKS
            if (index < 0 || index > _items.Length) ThrowIndex();
#endif
            int count = _items.Length;
            Array.Resize(ref _items, count + 1);
            for (int i = count; i > index; i--) _items[i] = _items[i - 1];
            _items[index] = item;
        }

        public void RemoveAt(int index)
        {
#if CS2X_ARGUMENT_CHECKS
            if (index < 0 || index >= _items.Length) ThrowIndex();
#endif
            int last = _items.Length - 1;
            for (int i = index; i < last; i++) _items[i] = _items[i + 1];
            Array.Resize(ref _items, last);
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
            int count = _items.Length;
            T[] result = new T[count];
            for (int i = 0; i < count; i++) result[i] = _items[i];
            return result;
        }

        /// <summary>
        /// The array the list keeps its items in, itself and not a copy: the fastest way to the
        /// items, and unsafe. It is exactly Count long. What is written into it is written into
        /// the list. It is the array of the list only until the list is next changed: Add, Insert,
        /// RemoveAt, Remove and Clear resize it, and after a resize a reference taken before is
        /// to the resized array or to an array that is no longer in use, and code must not rely
        /// on which (Array.Resize). Take it again after every change of the list.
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
                T[] items = _list._items;
                if (_index < items.Length)
                {
                    Current = items[_index];
                    _index++;
                    return true;
                }
                return false;
            }
        }
    }
}
#endif