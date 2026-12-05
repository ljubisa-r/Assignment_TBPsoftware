using System.Collections.Generic;
using Assignment.Models;
using Assignment.Tests.Unit.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Loaders
{
    // Ovi testovi proveravaju logiku jednog thread-a (klasa ThreadWorker).
    //
    // ThreadWorker ima:
    //   - int Duration  — ukupno vreme izvrsavanja u sekundama
    //   - int Elapsed   — koliko sekundi je proslo
    //   - double Progress — izracunati property: (Elapsed / Duration) * 100, ogranicen na 0–100
    //   - bool IsActive — true sve dok se ne pozove Cancel()
    //   - void Cancel() — zaustavlja thread
    //
    // Tajming je odvojen (ITicker), pa testovi koriste FakeTicker i ne pokrecu prave thread-ove.

    [TestClass]
    [TestCategory("Unit")]
    public class ThreadWorkerTests
    {
        private const double Delta = 1e-9;

        private static ThreadWorker CreateWorker(int duration, FakeTicker ticker = null)
        {
            return new ThreadWorker(1, duration, ticker ?? new FakeTicker());
        }

        [TestMethod]
        public void Progress_WhenElapsedIsHalfOfDuration_Returns50()
        {
            // Arrange
            // Kreiraj ThreadWorker sa Duration = 50 i postavi Elapsed = 25
            ThreadWorker worker = CreateWorker(50);
            worker.Elapsed = 25;

            // Act
            // Uzmi vrednost Progress-a
            double result = worker.Progress;

            // Assert
            // Ocekujemo da je progress tacno 50%
            Assert.AreEqual(50.0, result, Delta);
        }

        [TestMethod]
        public void Progress_WhenCompleted_Returns100()
        {
            // Arrange
            // Kreiraj ThreadWorker sa Duration = 30 i postavi Elapsed = 30
            ThreadWorker worker = CreateWorker(30);
            worker.Elapsed = 30;

            // Act
            double result = worker.Progress;

            // Assert
            // Ocekujemo 100%
            Assert.AreEqual(100.0, result, Delta);
        }

        [TestMethod]
        public void Cancel_WhenCalled_SetsIsActiveToFalse()
        {
            // Arrange
            // Kreiraj ThreadWorker
            ThreadWorker worker = CreateWorker(30);

            // Act
            // Pozovi Cancel()
            worker.Cancel();

            // Assert
            // Nakon Cancel(), IsActive treba biti false
            Assert.IsFalse(worker.IsActive);
        }

        [TestMethod]
        [DataRow(50, 0, 0.0)]
        [DataRow(50, 25, 50.0)]
        [DataRow(30, 30, 100.0)]
        [DataRow(40, 10, 25.0)]
        public void Progress_ForVariousElapsed_ReturnsExpected(int duration, int elapsed, double expected)
        {
            // Arrange
            ThreadWorker worker = CreateWorker(duration);
            worker.Elapsed = elapsed;

            // Act
            double result = worker.Progress;

            // Assert
            Assert.AreEqual(expected, result, Delta);
        }

        [TestMethod]
        public void Progress_WhenElapsedExceedsDuration_IsClampedTo100()
        {
            // Arrange
            ThreadWorker worker = CreateWorker(20);
            worker.Elapsed = 35;

            // Act
            double result = worker.Progress;

            // Assert
            Assert.AreEqual(ThreadWorker.MaxProgress, result, Delta);
        }

        [TestMethod]
        public void Progress_WhenDurationIsZero_ReturnsZero()
        {
            // Arrange
            ThreadWorker worker = CreateWorker(0);

            // Act
            double result = worker.Progress;

            // Assert
            Assert.AreEqual(0.0, result, Delta);
        }

        [TestMethod]
        public void Tick_WhenActive_IncrementsElapsed()
        {
            // Arrange
            ThreadWorker worker = CreateWorker(10);
            worker.Elapsed = 3;

            // Act
            worker.Tick();

            // Assert
            Assert.AreEqual(4, worker.Elapsed);
        }

        [TestMethod]
        public void Tick_WhenCancelled_DoesNotChangeElapsed()
        {
            // Arrange
            ThreadWorker worker = CreateWorker(10);
            worker.Elapsed = 3;
            worker.Cancel();

            // Act
            worker.Tick();

            // Assert
            Assert.AreEqual(3, worker.Elapsed);
        }

        [TestMethod]
        public void Tick_WhenCompleted_DoesNotExceedDuration()
        {
            // Arrange
            ThreadWorker worker = CreateWorker(10);
            worker.Elapsed = 10;

            // Act
            worker.Tick();

            // Assert
            Assert.AreEqual(10, worker.Elapsed);
            Assert.IsTrue(worker.IsCompleted);
        }

        [TestMethod]
        public void Elapsed_WhenChanged_RaisesPropertyChangedForProgress()
        {
            // Arrange
            ThreadWorker worker = CreateWorker(10);
            var raised = new List<string>();
            worker.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

            // Act
            worker.Elapsed = 5;

            // Assert
            CollectionAssert.Contains(raised, nameof(ThreadWorker.Elapsed));
            CollectionAssert.Contains(raised, nameof(ThreadWorker.Progress));
        }

        [TestMethod]
        public void Cancel_WhenCalledTwice_DoesNotThrow()
        {
            // Arrange
            ThreadWorker worker = CreateWorker(10);
            var raised = new List<string>();
            worker.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

            // Act
            worker.Cancel();
            worker.Cancel();

            // Assert
            Assert.IsFalse(worker.IsActive);
            Assert.AreEqual(1, raised.FindAll(name => name == nameof(ThreadWorker.IsActive)).Count);
        }

        [TestMethod]
        public void Cancel_StopsTicker()
        {
            // Arrange
            var ticker = new FakeTicker();
            ThreadWorker worker = CreateWorker(10, ticker);
            worker.Start();

            // Act
            worker.Cancel();

            // Assert
            Assert.IsFalse(ticker.IsRunning);
        }
    }
}
