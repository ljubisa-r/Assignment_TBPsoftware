using Assignment.Tests.UI.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Tests
{
    [TestClass]
    [TestCategory("UI")]
    public class StartupAndNavigationTests : UiTestBase
    {
        [TestMethod]
        public void App_OnStart_ShowsBothButtons()
        {
            // Arrange & Act: aplikacija je pokrenuta u TestInitialize

            // Assert
            Assert.AreEqual(AppFixture.WindowTitle, Shell.Title);
            Assert.AreEqual("Loaders", Shell.LoadersButton.Name);
            Assert.AreEqual("To-Do List", Shell.ToDoListButton.Name);
            Assert.IsTrue(Shell.LoadersButton.IsEnabled);
            Assert.IsTrue(Shell.ToDoListButton.IsEnabled);
            Assert.IsFalse(Shell.IsLoadersShown);
            Assert.IsFalse(Shell.IsToDoShown);
        }

        [TestMethod]
        public void ClickLoaders_ShowsLoadersView()
        {
            // Arrange & Act
            Shell.OpenLoaders();

            // Assert
            Assert.IsTrue(Shell.IsLoadersShown);
            Assert.IsFalse(Shell.IsToDoShown);
        }

        [TestMethod]
        public void ClickToDo_ShowsToDoView()
        {
            // Arrange & Act
            Shell.OpenToDo();

            // Assert
            Assert.IsTrue(Shell.IsToDoShown);
            Assert.IsFalse(Shell.IsLoadersShown);
        }

        [TestMethod]
        public void Switching_BackAndForth_ShowsCorrectView()
        {
            // Arrange
            Shell.OpenLoaders();

            // Act & Assert: OpenX čeka da se prikaže tačno traženi ekran
            Shell.OpenToDo();
            Shell.OpenLoaders();
            Shell.OpenToDo();

            Assert.IsTrue(Shell.IsToDoShown);
            Assert.IsFalse(Shell.IsLoadersShown);
            Assert.IsFalse(App.HasExited);
        }
    }
}
