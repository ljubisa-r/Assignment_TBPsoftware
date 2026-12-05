using System.Drawing;
using System.Linq;
using Assignment.Tests.UI.Infrastructure;
using Assignment.Tests.UI.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Tests
{
    [TestClass]
    [TestCategory("UI")]
    public class ToDoUiTests : UiTestBase
    {
        [TestMethod]
        public void ToDo_AddItemsWithDifferentPriorities_DisplaysInCorrectOrder()
        {
            // Arrange
            ToDoPage toDo = Shell.OpenToDo();

            // Act
            toDo.AddItem("A", 3);
            toDo.AddItem("B", 1);
            toDo.AddItem("C", 2);
            toDo.AddItem("D", 1);
            toDo.AddItem("E", 3);
            toDo.AddItem("F", 2);

            // Assert
            CollectionAssert.AreEqual(
                new[] { "B/P1", "D/P1", "C/P2", "F/P2", "A/P3", "E/P3" },
                toDo.GetItems().Select(item => item.ToString()).ToArray());
        }

        [TestMethod]
        public void ToDo_ItemBackground_MatchesPriorityColor()
        {
            // Arrange
            ToDoPage toDo = Shell.OpenToDo();
            toDo.AddItem("Visok", 1);
            toDo.AddItem("Srednji", 2);
            toDo.AddItem("Nizak", 3);

            // Act
            Color high = toDo.GetItemBackground(0);
            Color medium = toDo.GetItemBackground(1);
            Color low = toDo.GetItemBackground(2);

            // Assert: crvena, žuta, zelena (WPF Brushes.Red / Yellow / Green), uz malu toleranciju
            AssertColor(Color.FromArgb(255, 0, 0), high, "P1");
            AssertColor(Color.FromArgb(255, 255, 0), medium, "P2");
            AssertColor(Color.FromArgb(0, 128, 0), low, "P3");
        }

        [TestMethod]
        public void ToDo_SubmitDisabledUntilNameAndPriority()
        {
            // Arrange
            ToDoPage toDo = Shell.OpenToDo();

            // Act & Assert
            Assert.IsFalse(toDo.IsSubmitEnabled, "na početku");

            toDo.TypeName("Kupi hleb");
            Assert.IsFalse(toDo.IsSubmitEnabled, "ime bez prioriteta");

            toDo.SelectPriority(2);
            UiWait.Until(() => toDo.IsSubmitEnabled, "Submit nije omogućen sa imenom i prioritetom");

            toDo.TypeName("   ");
            UiWait.Until(() => !toDo.IsSubmitEnabled, "Submit je omogućen za ime od razmaka");

            toDo.TypeName("Kupi mleko");
            UiWait.Until(() => toDo.IsSubmitEnabled, "Submit nije ponovo omogućen");
            toDo.Submit();

            UiWait.Until(() => toDo.NameText == string.Empty, "ime nije ispražnjeno posle Submit-a");
            Assert.AreEqual("2", toDo.SelectedPriority);
            Assert.IsFalse(toDo.IsSubmitEnabled, "posle Submit-a");
            Assert.AreEqual("Kupi mleko/P2", toDo.GetItems().Single().ToString());
        }

        [TestMethod]
        public void ToDo_ItemsKeptAfterSwitchingViews()
        {
            // Arrange
            ToDoPage toDo = Shell.OpenToDo();
            toDo.AddItem("Druga", 3);
            toDo.AddItem("Prva", 1);
            toDo.TypeName("Neposlata");

            // Act
            Shell.OpenLoaders();
            toDo = Shell.OpenToDo();

            // Assert
            CollectionAssert.AreEqual(
                new[] { "Prva/P1", "Druga/P3" },
                toDo.GetItems().Select(item => item.ToString()).ToArray());
            Assert.AreEqual("Neposlata", toDo.NameText);
        }

        private static void AssertColor(Color expected, Color actual, string label)
        {
            const int tolerance = 10;
            bool matches = System.Math.Abs(expected.R - actual.R) <= tolerance
                && System.Math.Abs(expected.G - actual.G) <= tolerance
                && System.Math.Abs(expected.B - actual.B) <= tolerance;
            Assert.IsTrue(matches, $"{label}: očekivano {expected}, dobijeno {actual}");
        }
    }
}
