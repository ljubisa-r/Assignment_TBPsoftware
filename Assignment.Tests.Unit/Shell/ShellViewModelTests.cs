using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assignment.ViewModels;
using Caliburn.Micro;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Shell
{
    [TestClass]
    [TestCategory("Unit")]
    public class ShellViewModelTests
    {
        [TestMethod]
        public void ActivateLoadersView_WhenCalled_SetsActiveItemToLoaders()
        {
            // Arrange
            var loaders = new LoadersViewModel();
            var shell = new ShellViewModel(loaders, new ToDoListViewModel());

            // Act
            shell.ActivateLoadersView(null);

            // Assert
            Assert.AreSame(loaders, shell.ActiveItem);
        }

        [TestMethod]
        public void ActivateToDoList_WhenCalled_SetsActiveItemToToDoList()
        {
            // Arrange
            var toDoList = new ToDoListViewModel();
            var shell = new ShellViewModel(new LoadersViewModel(), toDoList);

            // Act
            shell.ActivateToDoList(null);

            // Assert
            Assert.AreSame(toDoList, shell.ActiveItem);
        }

        [TestMethod]
        public void ActivateLoadersView_CalledTwice_ReusesSameInstance()
        {
            // Arrange
            var shell = new ShellViewModel();

            // Act
            shell.ActivateLoadersView(null);
            object first = shell.ActiveItem;
            shell.ActivateLoadersView(null);
            object second = shell.ActiveItem;

            // Assert
            Assert.IsInstanceOfType<LoadersViewModel>(first);
            Assert.AreSame(first, second);
        }

        [TestMethod]
        public void SwitchingBetweenViews_KeepsToDoListInstance()
        {
            // Arrange
            var shell = new ShellViewModel();

            // Act
            shell.ActivateLoadersView(null);
            shell.ActivateToDoList(null);
            object firstToDo = shell.ActiveItem;
            shell.ActivateLoadersView(null);
            shell.ActivateToDoList(null);
            object secondToDo = shell.ActiveItem;

            // Assert
            Assert.IsInstanceOfType<ToDoListViewModel>(firstToDo);
            Assert.AreSame(firstToDo, secondToDo);
        }

        [TestMethod]
        public async Task SwitchingViews_DeactivatesPreviousScreenWithoutClosingIt()
        {
            // Arrange
            var loaders = new LoadersViewModel();
            var shell = new ShellViewModel(loaders, new ToDoListViewModel());
            await ((IActivate)shell).ActivateAsync();
            shell.ActivateLoadersView(null);
            var deactivations = new List<DeactivationEventArgs>();
            loaders.Deactivated += (sender, e) =>
            {
                deactivations.Add(e);
                return Task.CompletedTask;
            };

            // Act
            shell.ActivateToDoList(null);

            // Assert
            // Prethodni ekran se samo deaktivira (ne zatvara), pa zadržava stanje i pozadinski rad.
            Assert.HasCount(1, deactivations);
            Assert.IsFalse(deactivations[0].WasClosed);
            Assert.IsFalse(loaders.IsActive);
        }
        [TestMethod]
        [DataRow(true, false, "loadersViewModel")]
        [DataRow(false, true, "toDoListViewModel")]
        public void Constructor_WhenDependencyIsNull_Throws(bool loadersIsNull, bool toDoListIsNull, string expectedParamName)
        {
            // Arrange
            LoadersViewModel loaders = loadersIsNull ? null : new LoadersViewModel();
            ToDoListViewModel toDoList = toDoListIsNull ? null : new ToDoListViewModel();

            // Act + Assert
            ArgumentNullException exception = Assert.ThrowsExactly<ArgumentNullException>(() => new ShellViewModel(loaders, toDoList));
            Assert.AreEqual(expectedParamName, exception.ParamName);
        }
    }
}
