using System;
using Xunit;
using TDDKatas;

namespace TDDKatas.Tests
{
    public class RecentlyUsedListTests
    {
        [Fact]
        public void NewList_IsEmpty()
        {
            var list = new RecentlyUsedList();
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Add_SingleItem_CountIsOne()
        {
            var list = new RecentlyUsedList();
            list.Add("first");
            Assert.Equal(1, list.Count);
        }

        [Fact]
        public void Add_Item_MostRecentIsFirst()
        {
            var list = new RecentlyUsedList();
            list.Add("first");
            list.Add("second");
            Assert.Equal("second", list[0]);
        }

        [Fact]
        public void Add_Items_LeastRecentIsLast()
        {
            var list = new RecentlyUsedList();
            list.Add("first");
            list.Add("second");
            list.Add("third");
            Assert.Equal("first", list[2]);
        }

        [Fact]
        public void Index_ReturnsItemsInLifoOrder()
        {
            var list = new RecentlyUsedList();
            list.Add("first");
            list.Add("second");
            list.Add("third");
            Assert.Equal("third", list[0]);
            Assert.Equal("second", list[1]);
            Assert.Equal("first", list[2]);
        }

        [Fact]
        public void Add_DuplicateItem_IsMovedToFront()
        {
            var list = new RecentlyUsedList();
            list.Add("first");
            list.Add("second");
            list.Add("third");
            list.Add("first");
            Assert.Equal("first", list[0]);
            Assert.Equal("third", list[1]);
            Assert.Equal("second", list[2]);
            Assert.Equal(3, list.Count);
        }

        [Fact]
        public void Add_DuplicateItem_DoesNotIncreaseCount()
        {
            var list = new RecentlyUsedList();
            list.Add("first");
            list.Add("second");
            list.Add("first");
            Assert.Equal(2, list.Count);
        }

        [Fact]
        public void Add_NullItem_ThrowsException()
        {
            var list = new RecentlyUsedList();
            Assert.Throws<ArgumentException>(() => list.Add(null));
        }

        [Fact]
        public void Add_EmptyString_ThrowsException()
        {
            var list = new RecentlyUsedList();
            Assert.Throws<ArgumentException>(() => list.Add(""));
        }

        [Fact]
        public void Index_NegativeValue_ThrowsException()
        {
            var list = new RecentlyUsedList();
            list.Add("item");
            Assert.Throws<ArgumentOutOfRangeException>(() => list[-1]);
        }

        [Fact]
        public void Index_OutOfBounds_ThrowsException()
        {
            var list = new RecentlyUsedList();
            list.Add("item");
            Assert.Throws<ArgumentOutOfRangeException>(() => list[1]);
        }

        [Fact]
        public void DefaultCapacity_IsFive()
        {
            var list = new RecentlyUsedList();
            Assert.Equal(5, list.Capacity);
        }

        [Fact]
        public void BoundedList_DropsOldestOnOverflow()
        {
            var list = new RecentlyUsedList(3);
            list.Add("first");
            list.Add("second");
            list.Add("third");
            list.Add("fourth");
            Assert.Equal(3, list.Count);
            Assert.Equal("fourth", list[0]);
            Assert.Equal("third", list[1]);
            Assert.Equal("second", list[2]);
        }

        [Fact]
        public void BoundedList_OverflowDropsLeastRecentItem()
        {
            var list = new RecentlyUsedList(2);
            list.Add("first");
            list.Add("second");
            list.Add("third");
            Assert.Equal(2, list.Count);
            Assert.Equal("third", list[0]);
            Assert.Equal("second", list[1]);
        }

        [Fact]
        public void UnboundedList_CanGrowWithoutLimit()
        {
            var list = new RecentlyUsedList(unbounded: true);
            for (int i = 0; i < 100; i++)
            {
                list.Add($"item{i}");
            }
            Assert.Equal(100, list.Count);
        }

        [Fact]
        public void Constructor_ZeroCapacity_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new RecentlyUsedList(0));
        }

        [Fact]
        public void Constructor_NegativeCapacity_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new RecentlyUsedList(-1));
        }

        [Fact]
        public void Index_WithinBounds_ReturnsCorrectItem()
        {
            var list = new RecentlyUsedList(5);
            list.Add("a");
            list.Add("b");
            list.Add("c");
            list.Add("d");
            list.Add("e");
            Assert.Equal("e", list[0]);
            Assert.Equal("a", list[4]);
        }

        [Fact]
        public void Index_AtMaxCapacityBoundary_Works()
        {
            var list = new RecentlyUsedList(5);
            list.Add("a");
            list.Add("b");
            list.Add("c");
            list.Add("d");
            list.Add("e");
            Assert.Equal("a", list[4]);
            Assert.Throws<ArgumentOutOfRangeException>(() => list[5]);
        }
    }
}
