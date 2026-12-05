using System;
using System.Linq;
using Assignment.Models;
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoListViewModelTests
    {
        [TestMethod]
        public void Constructor_CreatesSubmitViewModel()
        {
            // Arrange + Act
            var viewModel = new ToDoListViewModel();

            // Assert
            Assert.IsNotNull(viewModel.ToDoSubmitViewModel);
            Assert.IsEmpty(viewModel.Items);
        }

        [TestMethod]
        public void Add_InsertsAtCorrectIndex()
        {
            // Arrange
            var viewModel = new ToDoListViewModel();
            viewModel.Add(new ToDoItem("jedan", ToDoPriorities.High));
            viewModel.Add(new ToDoItem("tri", ToDoPriorities.Low));
            var item = new ToDoItem("dva", ToDoPriorities.Medium);

            // Act
            viewModel.Add(item);

            // Assert
            Assert.AreSame(item, viewModel.Items[1]);
        }

        [TestMethod]
        public void Add_SequenceOfItems_KeepsPriorityOrder()
        {
            // Arrange
            var viewModel = new ToDoListViewModel();
            var input = new[]
            {
                new ToDoItem("A", ToDoPriorities.Low),
                new ToDoItem("B", ToDoPriorities.High),
                new ToDoItem("C", ToDoPriorities.Medium),
                new ToDoItem("D", ToDoPriorities.High),
                new ToDoItem("E", ToDoPriorities.Low),
                new ToDoItem("F", ToDoPriorities.Medium),
            };

            // Act
            foreach (ToDoItem item in input)
            {
                viewModel.Add(item);
            }

            // Assert
            CollectionAssert.AreEqual(new[] { "B", "D", "C", "F", "A", "E" }, viewModel.Items.Select(i => i.Name).ToArray());
        }

        [TestMethod]
        public void Add_Null_Throws()
        {
            // Arrange
            var viewModel = new ToDoListViewModel();

            // Act + Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => viewModel.Add(null));
        }

        [TestMethod]
        public void SubmitViewModel_Submit_AddsToItems()
        {
            // Arrange
            var viewModel = new ToDoListViewModel();
            ToDoSubmitViewModel form = viewModel.ToDoSubmitViewModel;
            form.ItemName = "Kupiti hleb";
            form.SelectedPriority = ToDoPriorities.Medium;

            // Act
            form.SubmitCommand.Execute(null);

            // Assert
            ToDoItem added = viewModel.Items.Single();
            Assert.AreEqual("Kupiti hleb", added.Name);
            Assert.AreEqual(ToDoPriorities.Medium, added.Priority);
        }
    }
}
