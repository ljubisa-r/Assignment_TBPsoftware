using System.Linq;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace Assignment.Tests.UI.Pages
{
    /// <summary>Loaders ekran: po red za svaki thread (traka, procenat, Cancel) i ukupan napredak.</summary>
    internal sealed class LoadersPage : PageBase
    {
        public const string TotalProgressId = "TotalProgress";

        public LoadersPage(Window window)
            : base(window)
        {
        }

        /// <summary>Broj traka napretka thread-ova (bez ukupne).</summary>
        public int ThreadCount => Window
            .FindAllDescendants(cf => cf.ByControlType(ControlType.ProgressBar))
            .Count(bar => bar.AutomationId.StartsWith("ThreadProgress_"));

        /// <summary>Ukupan napredak, sa trake (pun broj, bez zaokruživanja na ceo procenat).</summary>
        public double TotalProgress => Require(TotalProgressId).AsProgressBar().Value;

        public string TotalProgressText => Require("TotalProgressText").Name;

        /// <summary>Napredak thread-a sa trake <c>ThreadProgress_{id}</c>.</summary>
        public double GetThreadProgress(int id) => Require($"ThreadProgress_{id}").AsProgressBar().Value;

        public string GetThreadProgressText(int id) => Require($"ThreadProgressText_{id}").Name;

        public string GetThreadLabel(int id) => Require($"ThreadLabel_{id}").Name;

        public bool IsCancelEnabled(int id) => CancelButton(id).IsEnabled;

        public void Cancel(int id) => CancelButton(id).Invoke();

        private Button CancelButton(int id) => Require($"ThreadCancel_{id}").AsButton();
    }
}
