using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Assignment.Tests.UI.Infrastructure;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace Assignment.Tests.UI.Pages
{
    /// <summary>To-Do ekran: lista stavki (levo) i forma za unos (desno).</summary>
    internal sealed class ToDoPage : PageBase
    {
        public const string ListId = "ToDoList";

        public ToDoPage(Window window)
            : base(window)
        {
        }

        public bool IsSubmitEnabled => SubmitButton.IsEnabled;

        public string NameText => NameInput.Text;

        /// <summary>Tekst izabranog prioriteta (preko SelectionPattern-a, bez otvaranja liste).</summary>
        public string SelectedPriority => PriorityCombo.Patterns.Selection.Pattern.Selection.Value.FirstOrDefault()?.Name;

        private TextBox NameInput => Require("TaskNameInput").AsTextBox();

        private ComboBox PriorityCombo => Require("PriorityCombo").AsComboBox();

        private Button SubmitButton => Require("SubmitButton").AsButton();

        public void TypeName(string name)
        {
            TextBox input = NameInput;
            input.Text = name;
            UiWait.Until(() => NameInput.Text == name, $"polje za ime nije preuzelo '{name}'");
        }

        public void SelectPriority(int priority)
        {
            // Direktno preko UIA pattern-a: otvori listu, izaberi stavku, zatvori listu.
            // FlaUI ComboBox.Select() posle svakog otvaranja/zatvaranja čeka animaciju, pa je ~5 puta sporiji.
            string text = priority.ToString();
            ComboBox combo = PriorityCombo;
            combo.Patterns.ExpandCollapse.Pattern.Expand();
            AutomationElement item = UiWait.ForValue(
                () => combo.FindFirstDescendant(cf => cf.ByControlType(ControlType.ListItem).And(cf.ByName(text))),
                $"prioritet {priority} nije ponuđen u listi");
            item.Patterns.SelectionItem.Pattern.Select();
            combo.Patterns.ExpandCollapse.Pattern.Collapse();
            UiWait.Until(() => SelectedPriority == text, $"prioritet {priority} nije izabran");
        }

        public void Submit()
        {
            SubmitButton.Invoke();
        }

        /// <summary>Unosi stavku kao korisnik: ime, prioritet, Submit; čeka da se stavka pojavi u listi.</summary>
        public void AddItem(string name, int priority)
        {
            int countBefore = GetItems().Count;
            TypeName(name);
            SelectPriority(priority);
            UiWait.Until(() => IsSubmitEnabled, $"Submit nije omogućen za '{name}'/{priority}");
            Submit();
            UiWait.Until(() => GetItems().Count == countBefore + 1, $"stavka '{name}' se nije pojavila u listi");
        }

        /// <summary>Stavke onim redom kojim su prikazane.</summary>
        public IReadOnlyList<ToDoEntry> GetItems()
        {
            return ListItems().Select(ReadEntry).ToList();
        }

        /// <summary>
        /// Boja pozadine stavke, očitana sa slike prozora (UIA ne izlaže pozadinu).
        /// Slika se pravi preko PrintWindow, pa je tačna i kad prozor delimično prekriva drugi prozor.
        /// Uzima se tačka na sredini stavke, između imena (levo) i prioriteta (desno).
        /// </summary>
        public Color GetItemBackground(int index)
        {
            Rectangle item = ListItems()[index].BoundingRectangle;
            using (Bitmap bitmap = WindowCapture.Capture(Window.Properties.NativeWindowHandle.Value, out Rectangle window))
            {
                int x = item.Left + (item.Width / 2) - window.Left;
                int y = item.Top + (item.Height / 2) - window.Top;
                return bitmap.GetPixel(x, y);
            }
        }

        private AutomationElement[] ListItems()
        {
            return Require(ListId).FindAllChildren(cf => cf.ByControlType(ControlType.ListItem));
        }

        private static ToDoEntry ReadEntry(AutomationElement item)
        {
            string name = item.FindFirstDescendant(cf => cf.ByAutomationId("ToDoItem_Name"))?.Name;
            string priority = item.FindFirstDescendant(cf => cf.ByAutomationId("ToDoItem_Priority"))?.Name;
            return new ToDoEntry(name, priority);
        }
    }

    /// <summary>Jedna prikazana stavka: ime i tekst prioriteta (npr. „P1“).</summary>
    internal sealed class ToDoEntry
    {
        public ToDoEntry(string name, string priority)
        {
            Name = name;
            Priority = priority;
        }

        public string Name { get; }

        public string Priority { get; }

        public override string ToString() => $"{Name}/{Priority}";
    }
}
