using System;
using System.Collections.Generic;
using System.Threading;
using Assignment.Services;
using Assignment.Tests.Integration.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Integration.Loaders
{
    /// <summary>Pravi <see cref="TimerTicker"/> (pozadinska nit) sa skraćenim intervalom.</summary>
    [TestClass]
    [TestCategory("Integration")]
    public class TimerTickerIntegrationTests
    {
        private readonly List<TimerTicker> _tickers = new List<TimerTicker>();

        [TestCleanup]
        public void Cleanup()
        {
            foreach (TimerTicker ticker in _tickers)
            {
                ticker.Dispose();
            }
        }

        [TestMethod]
        public void TimerTicker_WhenStarted_RaisesTickRepeatedly()
        {
            // Arrange
            TimerTicker ticker = CreateTicker();
            int ticks = 0;
            ticker.Tick += (sender, e) => Interlocked.Increment(ref ticks);

            // Act
            ticker.Start();

            // Assert
            WaitHelper.WaitUntil(() => Volatile.Read(ref ticks) >= 5, "ticker nije otkucao 5 puta");
            Assert.IsTrue(ticker.IsRunning);
        }

        [TestMethod]
        public void TimerTicker_AfterStop_RaisesNoMoreTicks()
        {
            // Arrange
            const int ticksBeforeStop = 3;
            TimerTicker stopped = CreateTicker();
            TimerTicker reference = CreateTicker();
            int stoppedTicks = 0;
            int referenceTicks = 0;

            // Stop se zove iz samog Tick handler-a (na niti tickera), pa sigurno ne postoji otkucaj „u letu“:
            // posle povratka iz handler-a petlja vidi zaustavljanje pre sledećeg čekanja.
            stopped.Tick += (sender, e) =>
            {
                if (Interlocked.Increment(ref stoppedTicks) == ticksBeforeStop)
                {
                    stopped.Stop();
                }
            };
            reference.Tick += (sender, e) => Interlocked.Increment(ref referenceTicks);

            // Act
            stopped.Start();
            reference.Start();
            WaitHelper.WaitUntil(() => !stopped.IsRunning, "ticker se nije zaustavio");
            int referenceAtStop = Volatile.Read(ref referenceTicks);
            WaitHelper.WaitUntil(
                () => Volatile.Read(ref referenceTicks) >= referenceAtStop + 3,
                "referentni ticker nije otkucao još 3 puta");

            // Assert
            Assert.AreEqual(ticksBeforeStop, Volatile.Read(ref stoppedTicks));
            Assert.IsFalse(stopped.IsRunning);
        }

        private TimerTicker CreateTicker()
        {
            var ticker = new TimerTicker(IntegrationTestSettings.TestTickInterval);
            _tickers.Add(ticker);
            return ticker;
        }
    }
}
