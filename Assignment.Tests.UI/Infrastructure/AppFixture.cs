using System;
using System.Diagnostics;
using System.IO;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>
    /// Pokreće Assignment.exe (build iste konfiguracije kao testovi) sa bržim tajmerima i gasi ga posle testa.
    /// Svaki test dobija novu instancu aplikacije.
    /// </summary>
    internal sealed class AppFixture : IDisposable
    {
        /// <summary>Interval otkucaja Loaders thread-ova u UI testovima: thread od 10–50 otkucaja traje 1–5 s.</summary>
        public const int TickMilliseconds = 100;

        public const string WindowTitle = "TBP Software";

        private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(5);

        private readonly Application _application;
        private readonly UIA3Automation _automation;
        private bool _isDisposed;

        private AppFixture(Application application, UIA3Automation automation, Window mainWindow)
        {
            _application = application;
            _automation = automation;
            MainWindow = mainWindow;
        }

        public Window MainWindow { get; }

        public bool HasExited => _application.HasExited;

        public static AppFixture Launch()
        {
            DpiAwareness.EnsureProcessIsDpiAware();
            string exePath = FindExecutable();
            var startInfo = new ProcessStartInfo(exePath, $"--tick-ms={TickMilliseconds}")
            {
                WorkingDirectory = Path.GetDirectoryName(exePath),
                UseShellExecute = false,
            };

            Application application = Application.Launch(startInfo);
            var automation = new UIA3Automation();
            try
            {
                Window window = UiWait.ForValue(
                    () => application.GetMainWindow(automation, TimeSpan.FromMilliseconds(200)),
                    "glavni prozor aplikacije se nije pojavio");
                UiWait.Until(() => window.Title == WindowTitle, $"naslov prozora nije '{WindowTitle}'");
                window.SetForeground();
                return new AppFixture(application, automation, window);
            }
            catch
            {
                Stop(application);
                automation.Dispose();
                application.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            Stop(_application);
            _automation.Dispose();
            _application.Dispose();
        }

        /// <summary>Zatvara prozor kao korisnik; ako se proces ne ugasi za nekoliko sekundi, ubija ga.</summary>
        private static void Stop(Application application)
        {
            if (application.HasExited)
            {
                return;
            }

            try
            {
                application.Close();
            }
            catch (Exception)
            {
                // Prozor je možda već zatvoren; ispod se proverava da li je proces stvarno ugašen.
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            while (!application.HasExited && stopwatch.Elapsed < CloseTimeout)
            {
                System.Threading.Tasks.Task.Delay(UiWait.PollInterval).Wait();
            }

            if (!application.HasExited)
            {
                application.Kill();
            }
        }

        private static string FindExecutable()
        {
            // Testovi se izvršavaju iz Assignment.Tests.UI\bin\<Konfiguracija>\net48\.
            var testOutput = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
            string configuration = testOutput.Parent?.Name ?? "Debug";

            DirectoryInfo directory = testOutput;
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Assignment.sln")))
            {
                directory = directory.Parent;
            }

            if (directory == null)
            {
                throw new AssertFailedException($"Assignment.sln nije pronađen iznad foldera '{testOutput.FullName}'.");
            }

            string exePath = Path.Combine(directory.FullName, "Assignment", "bin", configuration, "Assignment.exe");
            if (!File.Exists(exePath))
            {
                throw new AssertFailedException(
                    $"Aplikacija nije build-ovana: '{exePath}' ne postoji. " +
                    $"Pokreni 'msbuild Assignment.sln -restore -p:RestorePackagesConfig=true -p:Configuration={configuration}' pre UI testova.");
            }

            return exePath;
        }
    }
}
