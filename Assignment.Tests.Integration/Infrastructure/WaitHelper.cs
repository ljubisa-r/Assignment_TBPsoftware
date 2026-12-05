using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Integration.Infrastructure
{
    /// <summary>
    /// Čeka da uslov postane tačan, proveravajući ga u kratkim razmacima.
    /// Test traje onoliko koliko je stvarno potrebno, a ne fiksnu pauzu; timeout je samo zaštita od zaglavljivanja.
    /// </summary>
    internal static class WaitHelper
    {
        public static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(10);

        public static void WaitUntil(Func<bool> condition, TimeSpan timeout, string failureMessage)
        {
            if (condition == null)
            {
                throw new ArgumentNullException(nameof(condition));
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            while (!condition())
            {
                if (stopwatch.Elapsed >= timeout)
                {
                    throw new AssertFailedException(
                        $"{failureMessage} (uslov nije ispunjen posle {stopwatch.ElapsedMilliseconds} ms, timeout {timeout.TotalMilliseconds} ms)");
                }

                Task.Delay(PollInterval).Wait();
            }
        }

        public static void WaitUntil(Func<bool> condition, string failureMessage)
        {
            WaitUntil(condition, IntegrationTestSettings.DefaultTimeout, failureMessage);
        }
    }
}
