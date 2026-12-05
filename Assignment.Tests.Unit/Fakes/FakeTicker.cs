using System;
using Assignment.Services;

namespace Assignment.Tests.Unit.Fakes
{
    /// <summary>
    /// Ticker bez pravog vremena: test sam okida otkucaj pozivom <see cref="Raise"/>.
    /// </summary>
    public sealed class FakeTicker : ITicker
    {
        public event EventHandler Tick;

        public bool IsRunning { get; private set; }

        public int StartCount { get; private set; }

        public int StopCount { get; private set; }

        public bool IsDisposed { get; private set; }

        public void Start()
        {
            StartCount++;
            IsRunning = true;
        }

        public void Stop()
        {
            StopCount++;
            IsRunning = false;
        }

        public void Dispose()
        {
            IsDisposed = true;
            IsRunning = false;
        }

        /// <summary>Sinhrono okida Tick, kao da je protekao jedan interval.</summary>
        public void Raise()
        {
            Tick?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Okida Tick zadati broj puta.</summary>
        public void Raise(int times)
        {
            for (int i = 0; i < times; i++)
            {
                Raise();
            }
        }
    }
}
