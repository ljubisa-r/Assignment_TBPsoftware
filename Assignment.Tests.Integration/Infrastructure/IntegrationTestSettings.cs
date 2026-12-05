using System;

namespace Assignment.Tests.Integration.Infrastructure
{
    /// <summary>
    /// Vremenske konstante integracionih testova na jednom mestu.
    /// Zadatak dozvoljava skraćen interval, pa thread „traje“ desetine otkucaja od po 20 ms umesto desetina sekundi.
    /// </summary>
    internal static class IntegrationTestSettings
    {
        /// <summary>Interval pravog <c>TimerTicker</c>-a u testovima (u aplikaciji je 1 s).</summary>
        public static readonly TimeSpan TestTickInterval = TimeSpan.FromMilliseconds(20);

        /// <summary>Kratko trajanje (broj otkucaja) za testove koji čekaju da se thread završi: ~200 ms.</summary>
        public const int TestDuration = 10;

        /// <summary>
        /// Duže trajanje za testove kojima thread mora da radi dok se proverava (cancel, prebacivanje ekrana): ~1 s.
        /// Jednako najvećem trajanju iz zadatka (50).
        /// </summary>
        public const int RunningDuration = 50;

        /// <summary>Gornja granica čekanja na uslov; uslov je obično ispunjen za nekoliko otkucaja.</summary>
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(5);
    }
}
