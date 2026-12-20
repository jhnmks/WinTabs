using System;
using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using wintabs.Utilities;

namespace wintabs.Tests.Utilities
{
    [TestClass]
    public class CircularBufferTest
    {
        [TestMethod]
        public void CollectionPropertiesAndWrappedContentsAreCorrect()
        {
            ICollection<int> buffer = new CircularBuffer<int>(3, [1, 2, 3]);
            buffer.Add(4);

            Assert.AreEqual(3, buffer.Count);
            Assert.IsFalse(buffer.IsReadOnly);
            CollectionAssert.AreEqual(new[] { 2, 3, 4 }, ((CircularBuffer<int>)buffer).ToArray());
            Assert.IsTrue(buffer.Contains(3));
            Assert.IsFalse(buffer.Contains(1));
        }

        [TestMethod]
        public void ContainsUsesNullSafeEquality()
        {
            var buffer = new CircularBuffer<string>(3, [null!, "value"]);

            Assert.IsTrue(buffer.Contains(null));
            Assert.IsTrue(buffer.Contains("value"));
            Assert.IsFalse(buffer.Contains("missing"));
        }

        [TestMethod]
        public void RemoveDeletesOnlyTheFirstMatchAndPreservesOrder()
        {
            var buffer = new CircularBuffer<int>(4, [1, 2, 2, 3]);

            Assert.IsTrue(buffer.Remove(2));
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, buffer.ToArray());
            Assert.IsFalse(buffer.Remove(9));
        }

        [TestMethod]
        public void RemoveWorksAcrossTheWrapBoundary()
        {
            var buffer = new CircularBuffer<int>(4, [1, 2, 3, 4]);
            buffer.PushBack(5);
            buffer.PushBack(6);

            Assert.IsTrue(buffer.Remove(4));
            CollectionAssert.AreEqual(new[] { 3, 5, 6 }, buffer.ToArray());
            buffer.PushBack(7);
            CollectionAssert.AreEqual(new[] { 3, 5, 6, 7 }, buffer.ToArray());
        }

        [TestMethod]
        public void CopyToUsesLogicalOrderAndOffset()
        {
            var buffer = new CircularBuffer<int>(3, [1, 2, 3]);
            buffer.PushBack(4);
            var destination = new int[5];

            buffer.CopyTo(destination, 1);

            CollectionAssert.AreEqual(new[] { 0, 2, 3, 4, 0 }, destination);
        }

        [TestMethod]
        public void CopyToValidatesArguments()
        {
            var buffer = new CircularBuffer<int>(2, [1, 2]);

            Assert.ThrowsExactly<ArgumentNullException>(() => buffer.CopyTo(null!, 0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => buffer.CopyTo(new int[2], -1));
            Assert.ThrowsExactly<ArgumentException>(() => buffer.CopyTo(new int[2], 1));
            Assert.ThrowsExactly<ArgumentException>(() => buffer.CopyTo([], 1));
        }

        [TestMethod]
        public void IndexerRejectsNegativeAndPastEndIndexes()
        {
            var buffer = new CircularBuffer<int>(2, [1]);

            Assert.ThrowsExactly<IndexOutOfRangeException>(() => _ = buffer[-1]);
            Assert.ThrowsExactly<IndexOutOfRangeException>(() => buffer[-1] = 2);
            Assert.ThrowsExactly<IndexOutOfRangeException>(() => _ = buffer[1]);
        }
    }
}
