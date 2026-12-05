using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>
    /// Čeka stanje UI-a proverom u kratkim razmacima (nikad fiksna pauza).
    /// Izuzeci tokom provere (element se upravo menja, UIA ga još ne vidi) računaju se kao „još nije“,
    /// a poslednji se navodi u poruci ako vreme istekne.
    /// </summary>
    internal static class UiWait
    {
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);
        public static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(50);

        public static void Until(Func<bool> condition, string failureMessage, TimeSpan? timeout = null)
        {
            ForValue(() => condition() ? (object)true : null, failureMessage, timeout);
        }

        public static T ForValue<T>(Func<T> getValue, string failureMessage, TimeSpan? timeout = null)
            where T : class
        {
            if (getValue == null)
            {
                throw new ArgumentNullException(nameof(getValue));
            }

            TimeSpan limit = timeout ?? DefaultTimeout;
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception lastError = null;

            while (true)
            {
                try
                {
                    T value = getValue();
                    if (value != null)
                    {
                        return value;
                    }
                }
                catch (Exception ex) when (!(ex is AssertFailedException))
                {
                    lastError = ex;
                }

                if (stopwatch.Elapsed >= limit)
                {
                    string error = lastError == null ? string.Empty : $" Poslednja greška: {lastError.GetType().Name}: {lastError.Message}";
                    throw new AssertFailedException(
                        $"{failureMessage} (nije ispunjeno posle {stopwatch.ElapsedMilliseconds} ms, timeout {limit.TotalMilliseconds} ms).{error}");
                }

                Task.Delay(PollInterval).Wait();
            }
        }
    }
}
