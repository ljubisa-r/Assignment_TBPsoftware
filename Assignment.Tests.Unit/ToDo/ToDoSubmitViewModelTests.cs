using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Threading;
using Assignment.Models;
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoSubmitViewModelTests
    {
        private List<ToDoItem> _submitted;

        [TestInitialize]
        public void Initialize()
        {
            _submitted = new List<ToDoItem>();
        }

        private ToDoSubmitViewModel CreateViewModel()
        {
            return new ToDoSubmitViewModel(item => _submitted.Add(item));
        }

        [TestMethod]
        public void Priorities_OnInitialization_ContainsOneTwoThree()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();

            // Act
            int[] priorities = viewModel.Priorities.ToArray();

            // Assert
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, priorities);
        }

        [TestMethod]
        public void ItemName_WhenSet_RaisesPropertyChangedForItemName()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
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
            ToDoSubmitViewModel viewModel = CreateViewModel();
            var raised = new List<string>();
            viewModel.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

            // Act
            viewModel.SelectedPriority = 2;

            // Assert
            Assert.AreEqual(2, viewModel.SelectedPriority);
            CollectionAssert.Contains(raised, nameof(ToDoSubmitViewModel.SelectedPriority));
        }

        [TestMethod]
        public void Submit_WithNameAndPriority_PublishesItemWithSameValues()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = "Kupiti hleb";
            viewModel.SelectedPriority = ToDoPriorities.Medium;

            // Act
            viewModel.SubmitCommand.Execute(null);

            // Assert
            Assert.HasCount(1, _submitted);
            Assert.AreEqual("Kupiti hleb", _submitted[0].Name);
            Assert.AreEqual(ToDoPriorities.Medium, _submitted[0].Priority);
        }

        [TestMethod]
        public void Submit_TrimsName()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = "  Kupiti hleb  ";
            viewModel.SelectedPriority = ToDoPriorities.High;

            // Act
            viewModel.SubmitCommand.Execute(null);

            // Assert
            Assert.AreEqual("Kupiti hleb", _submitted.Single().Name);
        }

        [TestMethod]
        public void Submit_AfterSuccess_ClearsName()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = "Kupiti hleb";
            viewModel.SelectedPriority = ToDoPriorities.High;

            // Act
            viewModel.SubmitCommand.Execute(null);

            // Assert
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ItemName));
        }

        [TestMethod]
        public void Submit_AfterSuccess_KeepsSelectedPriority()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = "Kupiti hleb";
            viewModel.SelectedPriority = ToDoPriorities.Low;

            // Act
            viewModel.SubmitCommand.Execute(null);

            // Assert
            Assert.AreEqual(ToDoPriorities.Low, viewModel.SelectedPriority);
        }

        [TestMethod]
        public void Submit_WhenCannotExecute_DoesNothing()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = "Kupiti hleb";

            // Act
            viewModel.SubmitCommand.Execute(null);

            // Assert
            Assert.IsEmpty(_submitted);
            Assert.AreEqual("Kupiti hleb", viewModel.ItemName);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("  ")]
        public void CanSubmit_WhenNameEmptyOrWhitespace_ReturnsFalse(string name)
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = name;
            viewModel.SelectedPriority = ToDoPriorities.High;

            // Act
            bool result = viewModel.SubmitCommand.CanExecute(null);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CanSubmit_WhenPriorityNotSelected_ReturnsFalse()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = "Kupiti hleb";

            // Act
            bool result = viewModel.SubmitCommand.CanExecute(null);

            // Assert
            Assert.AreEqual(ToDoSubmitViewModel.NoPriority, viewModel.SelectedPriority);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CanSubmit_WithNameAndPriority_ReturnsTrue()
        {
            // Arrange
            ToDoSubmitViewModel viewModel = CreateViewModel();
            viewModel.ItemName = "Kupiti hleb";
            viewModel.SelectedPriority = ToDoPriorities.Medium;

            // Act
            bool result = viewModel.SubmitCommand.CanExecute(null);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ChangingName_RaisesCanExecuteChanged()
        {
            // Arrange
            // CanExecuteChanged ide preko WPF CommandManager-a (kroz Dispatcher tekuće niti),
            // pa test sinhrono obrađuje red Dispatcher-a, bez čekanja i Sleep-a.
            ToDoSubmitViewModel viewModel = CreateViewModel();
            int raisedCount = 0;
            EventHandler handler = (sender, e) => raisedCount++;
            viewModel.SubmitCommand.CanExecuteChanged += handler;

            try
            {
                // Act
                viewModel.ItemName = "Kupiti hleb";
                Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { }));

                // Assert
                Assert.IsTrue(raisedCount > 0, "CanExecuteChanged nije podignut.");
            }
            finally
            {
                viewModel.SubmitCommand.CanExecuteChanged -= handler;
            }
        }

        [TestMethod]
        public void Constructor_WhenCallbackIsNull_Throws()
        {
            // Act + Assert
            ArgumentNullException exception = Assert.ThrowsExactly<ArgumentNullException>(() => new ToDoSubmitViewModel(null));
            Assert.AreEqual("onSubmit", exception.ParamName);
        }
    }
}
