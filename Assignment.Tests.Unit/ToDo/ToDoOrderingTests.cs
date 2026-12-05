using System;
using System.Collections.Generic;
using System.Linq;
using Assignment.Models;
using Assignment.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.ToDo
{
    // Pravilo redosleda iz zadatka:
    //   prioritet 1 -> iza poslednje stavke sa prioritetom 1, a ispred prve sa prioritetom 2
    //   prioritet 2 -> iza poslednje stavke sa prioritetom 2, a ispred prve sa prioritetom 3
    //   prioritet 3 -> na kraj liste

    [TestClass]
    [TestCategory("Unit")]
    public class ToDoOrderingTests
    {
        private const int High = ToDoPriorities.High;
        private const int Medium = ToDoPriorities.Medium;
        private const int Low = ToDoPriorities.Low;

        /// <summary>Lista stavki sa datim prioritetima; imena su "P{prioritet}-{redni broj}".</summary>
        private static List<ToDoItem> ListOf(params int[] priorities)
        {
            return priorities.Select((p, i) => new ToDoItem($"P{p}-{i}", p)).ToList();
        }

        [TestMethod]
        public void Insert_Priority1_GoesAfterLastPriority1AndBeforeFirstPriority2()
        {
            // Arrange
            List<ToDoItem> items = ListOf(High, High, Medium, Medium, Low);

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, High);

            // Assert
            Assert.AreEqual(2, index);
        }

        [TestMethod]
        public void Insert_Priority2_GoesAfterLastPriority2AndBeforeFirstPriority3()
        {
            // Arrange
            List<ToDoItem> items = ListOf(High, Medium, Medium, Low, Low);

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, Medium);

            // Assert
            Assert.AreEqual(3, index);
        }

        [TestMethod]
        public void Insert_Priority3_GoesToEnd()
        {
            // Arrange
            List<ToDoItem> items = ListOf(High, Medium, Low, Low);

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, Low);

            // Assert
            Assert.AreEqual(items.Count, index);
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void Insert_IntoEmptyList_ReturnsZero(int priority)
        {
            // Arrange
            var items = new List<ToDoItem>();

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, priority);

            // Assert
            Assert.AreEqual(0, index);
        }

        [TestMethod]
        public void Insert_SamePriority_PreservesInsertionOrder()
        {
            // Arrange
            var items = new List<ToDoItem>();

            // Act
            ToDoOrdering.Insert(items, new ToDoItem("prva", Medium));
            ToDoOrdering.Insert(items, new ToDoItem("druga", Medium));
            ToDoOrdering.Insert(items, new ToDoItem("treca", Medium));

            // Assert
            CollectionAssert.AreEqual(new[] { "prva", "druga", "treca" }, items.Select(i => i.Name).ToArray());
        }

        [TestMethod]
        public void Insert_Priority1_WhenNoPriority1Exists_GoesToStart()
        {
            // Arrange
            List<ToDoItem> items = ListOf(Medium, Low);

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, High);

            // Assert
            Assert.AreEqual(0, index);
        }

        [TestMethod]
        public void Insert_Priority2_WhenOnlyPriority3Exists_GoesBeforeThem()
        {
            // Arrange
            List<ToDoItem> items = ListOf(Low, Low);

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, Medium);

            // Assert
            Assert.AreEqual(0, index);
        }

        [TestMethod]
        public void Insert_Priority2_WhenOnlyPriority1Exists_GoesToEnd()
        {
            // Arrange
            List<ToDoItem> items = ListOf(High, High);

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, Medium);

            // Assert
            Assert.AreEqual(items.Count, index);
        }

        [TestMethod]
        [DataRow(1, 2)]
        [DataRow(2, 3)]
        [DataRow(3, 4)]
        public void GetInsertIndex_ForFixedList_ReturnsExpectedIndex(int priority, int expectedIndex)
        {
            // Arrange
            List<ToDoItem> items = ListOf(High, High, Medium, Low);

            // Act
            int index = ToDoOrdering.GetInsertIndex(items, priority);

            // Assert
            Assert.AreEqual(expectedIndex, index);
        }

        [TestMethod]
        public void Insert_Scenario_3_1_2_1_3_2_ProducesExpectedOrder()
        {
            // Arrange
            var items = new List<ToDoItem>();
            var input = new[]
            {
                new ToDoItem("A", Low),
                new ToDoItem("B", High),
                new ToDoItem("C", Medium),
                new ToDoItem("D", High),
                new ToDoItem("E", Low),
                new ToDoItem("F", Medium),
            };

            // Act
            foreach (ToDoItem item in input)
            {
                ToDoOrdering.Insert(items, item);
            }

            // Assert
            CollectionAssert.AreEqual(new[] { "B", "D", "C", "F", "A", "E" }, items.Select(i => i.Name).ToArray());
        }

        [TestMethod]
        public void Insert_ReturnsIndexWhereItemWasInserted()
        {
            // Arrange
            List<ToDoItem> items = ListOf(High, Low);
            var item = new ToDoItem("novi", Medium);

            // Act
            int index = ToDoOrdering.Insert(items, item);

            // Assert
            Assert.AreEqual(1, index);
            Assert.AreSame(item, items[index]);
        }

        [TestMethod]
        public void GetInsertIndex_WhenListIsNull_ThrowsArgumentNullException()
        {
            // Act + Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => ToDoOrdering.GetInsertIndex(null, High));
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(4)]
        public void GetInsertIndex_WhenPriorityIsInvalid_ThrowsArgumentOutOfRangeException(int priority)
        {
            // Arrange
            var items = new List<ToDoItem>();

            // Act + Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ToDoOrdering.GetInsertIndex(items, priority));
        }

        [TestMethod]
        public void Insert_WhenItemIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            var items = new List<ToDoItem>();

            // Act + Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => ToDoOrdering.Insert(items, null));
        }
    }
}
