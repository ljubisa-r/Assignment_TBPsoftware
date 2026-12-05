using Assignment.Tests.UI.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>Zajednički početak i kraj UI testa: nova instanca aplikacije po testu, gašenje i kad test padne.</summary>
    public abstract class UiTestBase
    {
        public TestContext TestContext { get; set; }

        internal AppFixture App { get; private set; }

        internal ShellPage Shell { get; private set; }

        [TestInitialize]
        public void StartApplication()
        {
            App = AppFixture.Launch();
            Shell = new ShellPage(App.MainWindow);
        }

        [TestCleanup]
        public void StopApplication()
        {
            try
            {
                if (App != null && !App.HasExited && TestContext.CurrentTestOutcome != UnitTestOutcome.Passed)
                {
                    FailureArtifacts.Save(TestContext, App.MainWindow);
                }
            }
            finally
            {
                App?.Dispose();
                App = null;
            }
        }
    }
}
