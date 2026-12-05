using System;
using Assignment.Models;
using Assignment.Services;
using Assignment.Tests.Unit.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Loaders
{
    // ThreadWorker zajedno sa tickerom. FakeTicker okida otkucaje sinhrono,
    // pa nema pravog vremena ni thread-ova. Pravi TimerTicker se proverava u integracionim testovima.

    [TestClass]
    [TestCategory("Unit")]
    public class ThreadWorkerTickerTests
    {
        private const double Delta = 1e-9;

        [TestMethod]
        public void Worker_OnTick_IncreasesProgress()
        {
            // Arrange
            var ticker = new FakeTicker();
            var worker = new ThreadWorker(1, 10, ticker);
            worker.Start();

            // Act
            ticker.Raise(3);

            // Assert
            Assert.AreEqual(3, worker.Elapsed);
            Assert.AreEqual(30.0, worker.Progress, Delta);
        }

        [TestMethod]
        public void Worker_AfterCancel_IgnoresTicks()
        {
            // Arrange
            var ticker = new FakeTicker();
            var worker = new ThreadWorker(1, 10, ticker);
            worker.Start();
            ticker.Raise(2);

            // Act
            worker.Cancel();
            ticker.Raise(3);

            // Assert
            Assert.AreEqual(2, worker.Elapsed);
            Assert.AreEqual(20.0, worker.Progress, Delta);
        }

        [TestMethod]
        public void Worker_WhenCompleted_StopsTicker()
        {
            // Arrange
            var ticker = new FakeTicker();
            var worker = new ThreadWorker(1, 2, ticker);
            worker.Start();

            // Act
            ticker.Raise(2);

            // Assert
            Assert.IsTrue(worker.IsCompleted);
            Assert.AreEqual(ThreadWorker.MaxProgress, worker.Progress, Delta);
            Assert.IsFalse(ticker.IsRunning);
        }

        [TestMethod]
        public void Worker_BeforeStart_IgnoresTicks()
        {
            // Arrange
            var ticker = new FakeTicker();
            var worker = new ThreadWorker(1, 10, ticker);

            // Act
            ticker.Raise();

            // Assert
            Assert.AreEqual(0, worker.Elapsed);
            Assert.IsFalse(ticker.IsRunning);
        }

        [TestMethod]
        public void Start_CalledTwice_StartsTickerOnce()
        {
            // Arrange
            var ticker = new FakeTicker();
            var worker = new ThreadWorker(1, 10, ticker);

            // Act
            worker.Start();
            worker.Start();
            ticker.Raise();

            // Assert
            Assert.AreEqual(1, ticker.StartCount);
            Assert.AreEqual(1, worker.Elapsed);
        }

        [TestMethod]
        public void Dispose_StopsAndDisposesTicker()
        {
            // Arrange
            var ticker = new FakeTicker();
            var worker = new ThreadWorker(1, 10, ticker);
            worker.Start();

            // Act
            worker.Dispose();
            ticker.Raise();

            // Assert
            Assert.IsTrue(ticker.IsDisposed);
            Assert.AreEqual(0, worker.Elapsed);
        }

        [TestMethod]
        public void TimerTicker_ByDefault_UsesOneSecondInterval()
        {
            // Arrange + Act
            using (var ticker = new TimerTicker())
            {
                // Assert
                Assert.AreEqual(TimeSpan.FromSeconds(1), ticker.Interval);
                Assert.IsFalse(ticker.IsRunning);
            }
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-5)]
        public void TimerTicker_WhenIntervalIsNotPositive_Throws(int milliseconds)
        {
            // Arrange
            TimeSpan interval = TimeSpan.FromMilliseconds(milliseconds);

            // Act + Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new TimerTicker(interval));
        }
    }
}
