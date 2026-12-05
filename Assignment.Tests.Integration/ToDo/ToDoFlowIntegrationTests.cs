using System.Linq;
using System.Threading.Tasks;
using Assignment.Models;
using Assignment.Services;
using Assignment.Tests.Integration.Infrastructure;
using Assignment.ViewModels;
using Caliburn.Micro;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Integration.ToDo
{
    /// <summary>
    /// Tok forma → lista: pravi <see cref="ToDoListViewModel"/> sa svojim <see cref="ToDoSubmitViewModel"/>-om.
    /// Test radi kao korisnik: upiše ime, izabere prioritet, proveri da li je dugme omogućeno pa ga „klikne“.
    /// </summary>
    [TestClass]
    [TestCategory("Integration")]
    public class ToDoFlowIntegrationTests
    {
        private LoadersViewModel _loaders;
        private ShellViewModel _shell;

        [TestCleanup]
        public async Task Cleanup()
        {
            if (_shell != null)
            {
                await ((IDeactivate)_shell).DeactivateAsync(true);
            }

            _loaders?.Dispose();
        }

        [TestMethod]
        public void SubmitFlow_MultipleItems_EndUpInListInCorrectOrder()
        {
            // Arrange
            var list = new ToDoListViewModel();

            // Act
            Submit(list.ToDoSubmitViewModel, "A", ToDoPriorities.Low);
            Submit(list.ToDoSubmitViewModel, "B", ToDoPriorities.High);
            Submit(list.ToDoSubmitViewModel, "C", ToDoPriorities.Medium);
            Submit(list.ToDoSubmitViewModel, "D", ToDoPriorities.High);
            Submit(list.ToDoSubmitViewModel, "E", ToDoPriorities.Low);
            Submit(list.ToDoSubmitViewModel, "F", ToDoPriorities.Medium);

            // Assert
            CollectionAssert.AreEqual(
                new[] { "B/1", "D/1", "C/2", "F/2", "A/3", "E/3" },
                list.Items.Select(item => $"{item.Name}/{item.Priority}").ToArray());
        }

        [TestMethod]
        [DataRow("", ToDoPriorities.High, DisplayName = "prazno ime")]
        [DataRow("   ", ToDoPriorities.Medium, DisplayName = "ime od razmaka")]
        [DataRow("Kupi hleb", ToDoSubmitViewModel.NoPriority, DisplayName = "bez prioriteta")]
        public void SubmitFlow_InvalidInput_DoesNotAddItem(string name, int priority)
        {
            // Arrange
            var list = new ToDoListViewModel();
            Submit(list.ToDoSubmitViewModel, "Postojeća", ToDoPriorities.Medium);
            ToDoSubmitViewModel form = list.ToDoSubmitViewModel;

            // Act
            form.ItemName = name;
            form.SelectedPriority = priority;
            bool canSubmit = form.SubmitCommand.CanExecute(null);

            // Assert
            Assert.IsFalse(canSubmit);
            Assert.HasCount(1, list.Items);
            Assert.AreEqual("Postojeća", list.Items[0].Name);
        }

        [TestMethod]
        public void SubmitFlow_AfterSubmit_FormIsReadyForNextItem()
        {
            // Arrange
            var list = new ToDoListViewModel();
            ToDoSubmitViewModel form = list.ToDoSubmitViewModel;

            // Act
            Submit(form, "  Prva  ", ToDoPriorities.Medium);

            // Assert
            Assert.AreEqual(string.Empty, form.ItemName);
            Assert.AreEqual(ToDoPriorities.Medium, form.SelectedPriority);
            Assert.IsFalse(form.SubmitCommand.CanExecute(null));
            Assert.AreEqual("Prva", list.Items[0].Name);

            form.ItemName = "Druga";
            Assert.IsTrue(form.SubmitCommand.CanExecute(null));
            form.SubmitCommand.Execute(null);
            CollectionAssert.AreEqual(new[] { "Prva", "Druga" }, list.Items.Select(item => item.Name).ToArray());
            Assert.IsTrue(list.Items.All(item => item.Priority == ToDoPriorities.Medium));
        }

        [TestMethod]
        public async Task Shell_ToDoItemsSurviveSwitchingViews()
        {
            // Arrange
            _loaders = new LoadersViewModel(
                new FixedRandomProvider(IntegrationTestSettings.RunningDuration),
                () => new TimerTicker(IntegrationTestSettings.TestTickInterval));
            _shell = new ShellViewModel(_loaders, new ToDoListViewModel());
            await ((IActivate)_shell).ActivateAsync();
            _shell.ToDoListCommand.Execute(null);
            var list = (ToDoListViewModel)_shell.ActiveItem;
            Submit(list.ToDoSubmitViewModel, "Druga", ToDoPriorities.Low);
            Submit(list.ToDoSubmitViewModel, "Prva", ToDoPriorities.High);
            list.ToDoSubmitViewModel.ItemName = "Neposlata";

            // Act
            _shell.LoadersCommand.Execute(null);
            _shell.ToDoListCommand.Execute(null);

            // Assert
            Assert.AreSame(list, _shell.ActiveItem);
            CollectionAssert.AreEqual(new[] { "Prva", "Druga" }, list.Items.Select(item => item.Name).ToArray());
            Assert.AreEqual("Neposlata", list.ToDoSubmitViewModel.ItemName);
        }

        private static void Submit(ToDoSubmitViewModel form, string name, int priority)
        {
            form.ItemName = name;
            form.SelectedPriority = priority;
            Assert.IsTrue(form.SubmitCommand.CanExecute(null), $"Submit bi trebalo da bude omogućen za '{name}'/{priority}");
            form.SubmitCommand.Execute(null);
        }
    }
}
