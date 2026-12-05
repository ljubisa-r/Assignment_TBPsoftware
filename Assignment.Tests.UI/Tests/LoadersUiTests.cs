using System;
using System.Linq;
using Assignment.Tests.UI.Infrastructure;
using Assignment.Tests.UI.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Tests
{
    /// <summary>
    /// Loaders ekran u pokrenutoj aplikaciji, sa otkucajem od 100 ms (thread traje 1–5 s).
    /// Vrednosti se čitaju sa traka napretka (ProgressBar), jer tekst prikazuje zaokružen procenat.
    /// </summary>
    [TestClass]
    [TestCategory("UI")]
    public class LoadersUiTests : UiTestBase
    {
        private const double Tolerance = 0.01;
        private static readonly int[] ThreadIds = { 1, 2, 3 };

        [TestMethod]
        public void Loaders_ShowsThreeThreadsWithProgress()
        {
            // Arrange & Act
            LoadersPage loaders = Shell.OpenLoaders();

            // Assert
            Assert.AreEqual(3, loaders.ThreadCount);
            foreach (int id in ThreadIds)
            {
                Assert.AreEqual($"Thread progress {id}", loaders.GetThreadLabel(id));
                StringAssert.EndsWith(loaders.GetThreadProgressText(id), "%");
                Assert.IsTrue(loaders.IsCancelEnabled(id));
            }

            StringAssert.EndsWith(loaders.TotalProgressText, "%");
        }

        [TestMethod]
        public void Loaders_ProgressIncreasesOverTime()
        {
            // Arrange
            LoadersPage loaders = Shell.OpenLoaders();
            double[] start = ThreadIds.Select(loaders.GetThreadProgress).ToArray();

            // Act & Assert
            UiWait.Until(
                () => ThreadIds.All(id => loaders.GetThreadProgress(id) > start[id - 1]),
                "napredak svih thread-ova nije porastao");
            UiWait.Until(() => loaders.TotalProgress > 0, "ukupan napredak nije porastao");
            UiWait.Until(
                () => ThreadIds.All(id => Math.Abs(loaders.GetThreadProgress(id) - 100) < Tolerance),
                "thread-ovi nisu stigli do 100%");
        }

        [TestMethod]
        public void Loaders_Cancel_StopsThatThreadOnly()
        {
            // Arrange
            LoadersPage loaders = Shell.OpenLoaders();

            // Act
            loaders.Cancel(1);
            UiWait.Until(() => !loaders.IsCancelEnabled(1), "Cancel dugme thread-a 1 nije onemogućeno");
            double cancelled = loaders.GetThreadProgress(1);
            double second = loaders.GetThreadProgress(2);
            double third = loaders.GetThreadProgress(3);

            // Assert
            // Ostali thread-ovi napreduju (ili su već završili), a otkazani stoji.
            UiWait.Until(
                () => Advanced(loaders.GetThreadProgress(2), second) && Advanced(loaders.GetThreadProgress(3), third),
                "ostali thread-ovi nisu nastavili");
            Assert.AreEqual(cancelled, loaders.GetThreadProgress(1), Tolerance);
            Assert.IsLessThan(100.0, cancelled);
            Assert.IsTrue(loaders.IsCancelEnabled(2));
            Assert.IsTrue(loaders.IsCancelEnabled(3));
        }

        [TestMethod]
        public void Loaders_TotalProgress_FollowsRules()
        {
            // Arrange
            LoadersPage loaders = Shell.OpenLoaders();

            // Act: otkaži prvi thread, sačekaj da preostala dva završe
            loaders.Cancel(1);
            double cancelled = loaders.GetThreadProgress(1);
            UiWait.Until(
                () => loaders.GetThreadProgress(2) >= 100 - Tolerance && loaders.GetThreadProgress(3) >= 100 - Tolerance,
                "thread-ovi 2 i 3 nisu završili");

            // Assert: ukupno je prosek aktivnih (2 i 3), otkazani se ne računa
            double expected = (loaders.GetThreadProgress(2) + loaders.GetThreadProgress(3)) / 2;
            UiWait.Until(() => Math.Abs(loaders.TotalProgress - expected) < Tolerance, $"ukupno nije {expected}");
            Assert.AreEqual(100.0, loaders.TotalProgress, Tolerance);
            Assert.AreEqual("100%", loaders.TotalProgressText);
            Assert.IsLessThan(100.0, cancelled);

            // Act: otkaži i ostale
            loaders.Cancel(2);
            loaders.Cancel(3);

            // Assert: nijedan aktivan → 0%
            UiWait.Until(() => loaders.TotalProgress < Tolerance, "ukupno nije 0 kad su svi otkazani");
            Assert.AreEqual("0%", loaders.TotalProgressText);
        }

        private static bool Advanced(double current, double before)
        {
            return current > before || current >= 100 - Tolerance;
        }
    }
}
