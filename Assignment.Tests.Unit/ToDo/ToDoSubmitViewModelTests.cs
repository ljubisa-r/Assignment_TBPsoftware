using System.Collections.Generic;
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoSubmitViewModelTests
    {
        [TestMethod]
        public void Priorities_OnInitialization_ContainsOneTwoThree()
        {
            // Arrange
            var viewModel = new ToDoSubmitViewModel();

            // Act
            List<int> priorities = viewModel.Priorities;

            // Assert
            CollectionAssert.AreEqual(new List<int> { 1, 2, 3 }, priorities);
        }

        [TestMethod]
        public void ItemName_WhenSet_RaisesPropertyChangedForItemName()
        {
            // Arrange
            var viewModel = new ToDoSubmitViewModel();
            var raised = new List<string>();
            viewModel.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

            // Act
            viewModel.ItemName = "Kupiti hleb";

            // Assert
            Assert.AreEqual("Kupiti hleb", viewModel.ItemName);
            CollectionAssert.Contains(raised, nameof(ToDoSubmitViewModel.ItemName));
        }

        [TestMethod]
        public void SelectedPriority_WhenSet_RaisesPropertyChangedForSelectedPriority()
        {
            // Arrange
            var viewModel = new ToDoSubmitViewModel();
            var raised = new List<string>();
            viewModel.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

            // Act
            viewModel.SelectedPriority = 2;

            // Assert
            Assert.AreEqual(2, viewModel.SelectedPriority);
            CollectionAssert.Contains(raised, nameof(ToDoSubmitViewModel.SelectedPriority));
        }
    }
}
