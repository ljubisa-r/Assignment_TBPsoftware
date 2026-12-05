using System;
using System.Collections.Generic;
using System.Linq;
using Assignment.Models;
using Assignment.Services;
using Assignment.Tests.Unit.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Loaders
{
    [TestClass]
    [TestCategory("Unit")]
    public class ThreadWorkerFactoryTests
    {
        [TestMethod]
        public void CreateWorkers_UsesRandomDurationWithinRange()
        {
            // Arrange
            var random = new FakeRandomProvider(10, 50, 30);

            // Act
            ThreadWorkerFactory.CreateWorkers(LoadersSettings.ThreadCount, random, () => new FakeTicker());

            // Assert
            // Opseg 10–50 uključivo: Random.Next ima ekskluzivnu gornju granicu, pa se traži Next(10, 51).
            Assert.HasCount(LoadersSettings.ThreadCount, random.RequestedMinimums);
            Assert.IsTrue(random.RequestedMinimums.All(min => min == 10));
            Assert.IsTrue(random.RequestedMaximums.All(max => max == 51));
        }

        [TestMethod]
        public void CreateWorkers_DurationsComeFromRandomProvider()
        {
            // Arrange
            var random = new FakeRandomProvider(10, 50, 30);

            // Act
            IReadOnlyList<ThreadWorker> workers = ThreadWorkerFactory.CreateWorkers(3, random, () => new FakeTicker());

            // Assert
            CollectionAssert.AreEqual(new[] { 10, 50, 30 }, workers.Select(w => w.Duration).ToArray());
        }

        [TestMethod]
        public void CreateWorkers_AssignsIdsFromOneAndSeparateTickers()
        {
            // Arrange
            var tickers = new List<FakeTicker>();
            Func<ITicker> tickerFactory = () =>
            {
                var ticker = new FakeTicker();
                tickers.Add(ticker);
                return ticker;
            };

            // Act
            IReadOnlyList<ThreadWorker> workers = ThreadWorkerFactory.CreateWorkers(3, new FakeRandomProvider(20), tickerFactory);

            // Assert
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, workers.Select(w => w.Id).ToArray());
            Assert.HasCount(3, tickers.Distinct().ToList());
        }
    }
}
