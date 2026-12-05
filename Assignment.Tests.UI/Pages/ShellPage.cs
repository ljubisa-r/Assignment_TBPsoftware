using FlaUI.Core.AutomationElements;
using Assignment.Tests.UI.Infrastructure;

namespace Assignment.Tests.UI.Pages
{
    /// <summary>Glavni prozor: dva dugmeta za izbor ekrana i prostor u kom se ekran prikazuje.</summary>
    internal sealed class ShellPage : PageBase
    {
        public const string LoadersButtonId = "LoadersButton";
        public const string ToDoListButtonId = "ToDoListButton";

        public ShellPage(Window window)
            : base(window)
        {
        }

        public string Title => Window.Title;

        public Button LoadersButton => Require(LoadersButtonId).AsButton();

        public Button ToDoListButton => Require(ToDoListButtonId).AsButton();

        public bool IsLoadersShown => Find(LoadersPage.TotalProgressId) != null;

        public bool IsToDoShown => Find(ToDoPage.ListId) != null;

        public LoadersPage OpenLoaders()
        {
            LoadersButton.Invoke();
            UiWait.Until(() => IsLoadersShown && !IsToDoShown, "Loaders ekran nije prikazan");
            return new LoadersPage(Window);
        }

        public ToDoPage OpenToDo()
        {
            ToDoListButton.Invoke();
            UiWait.Until(() => IsToDoShown && !IsLoadersShown, "To-Do ekran nije prikazan");
            return new ToDoPage(Window);
        }
    }
}
