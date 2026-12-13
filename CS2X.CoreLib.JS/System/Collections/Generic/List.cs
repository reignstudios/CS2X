using System;

namespace System.Collections.Generic
{
    /// <summary>
    /// A list of items in an array that grows.
    ///
    /// The array has spare capacity and the list counts its items: Count is a field. An array of numbers is a typed
    /// array in JavaScript and has a fixed size, so resizing it by one item would copy it every time.
    /// So the array doubles when it is full, as in .NET.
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

        public void Add(T item)
        {
            if (Count == _items.Length) Array.Resize(ref _items, Count * 2);
            _items[Count] = item;
            Count++;
        }

        public void Clear()
        {
            // The items are let go, so that the collector does not keep what the list no longer has.
            for (int i = 0; i < Count; i++) _items[i] = default(T);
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
            if (Count == _items.Length) Array.Resize(ref _items, Count * 2);
            for (int i = Count; i > index; i--) _items[i] = _items[i - 1];
            _items[index] = item;
            Count++;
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
        /// list grows: Add and Insert replace it when it is full, and a reference taken before
        /// is then to an array the list no longer uses. Take it again after every change of the list.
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
                if (_index < _list.Count)
                {
                    Current = _list._items[_index];
                    _index++;
                    return true;
                }
                return false;
            }
        }
    }
}