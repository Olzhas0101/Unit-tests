using System;
using System.Collections.Generic;

namespace TDDKatas
{
    public class RecentlyUsedList
    {
        private readonly List<string> _items;
        private readonly int _capacity;
        private readonly bool _isBounded;

        public RecentlyUsedList() : this(5)
        {
        }

        public RecentlyUsedList(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(capacity), "Capacity must be greater than zero.");

            _capacity = capacity;
            _isBounded = true;
            _items = new List<string>();
        }

        public RecentlyUsedList(bool unbounded)
        {
            _isBounded = !unbounded;
            _capacity = unbounded ? int.MaxValue : 5;
            _items = new List<string>();
        }

        public int Count => _items.Count;

        public int Capacity => _capacity;

        public void Add(string item)
        {
            if (string.IsNullOrEmpty(item))
                throw new ArgumentException("Null or empty strings are not allowed.", nameof(item));

            var existingIndex = _items.IndexOf(item);
            if (existingIndex >= 0)
            {
                _items.RemoveAt(existingIndex);
            }

            _items.Insert(0, item);

            if (_isBounded && _items.Count > _capacity)
            {
                _items.RemoveAt(_items.Count - 1);
            }
        }

        public string this[int index]
        {
            get
            {
                if (index < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(index), "Index cannot be negative.");

                if (index >= _items.Count)
                    throw new ArgumentOutOfRangeException(
                        nameof(index), "Index is out of bounds.");

                return _items[index];
            }
        }
    }
}
