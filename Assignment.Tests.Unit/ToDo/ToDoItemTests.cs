using System;
using Assignment.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoItemTests
    {
        [TestMethod]
        public void Constructor_WithValidValues_StoresNameAndPriority()
        {
            // Arrange + Act
            var item = new ToDoItem("Kupiti hleb", ToDoPriorities.Medium);

            // Assert
            Assert.AreEqual("Kupiti hleb", item.Name);
            Assert.AreEqual(ToDoPriorities.Medium, item.Priority);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("  ")]
        public void Constructor_WhenNameIsEmpty_ThrowsArgumentException(string name)
        {
            // Act + Assert
            ArgumentException exception = Assert.ThrowsExactly<ArgumentException>(() => new ToDoItem(name, ToDoPriorities.High));
            Assert.AreEqual("name", exception.ParamName);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(4)]
        [DataRow(-1)]
        public void Constructor_WhenPriorityIsOutOfRange_ThrowsArgumentOutOfRangeException(int priority)
        {
            // Act + Assert
            ArgumentOutOfRangeException exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ToDoItem("Stavka", priority));
            Assert.AreEqual("priority", exception.ParamName);
        }

        [TestMethod]
        public void Priorities_All_ContainsOneTwoThree()
        {
            // Arrange + Act + Assert
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new System.Collections.Generic.List<int>(ToDoPriorities.All));
        }
    }
}
