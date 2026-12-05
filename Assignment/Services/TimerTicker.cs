using System;
using System.Threading;
using System.Threading.Tasks;

namespace Assignment.Services
{
    /// <summary>
    /// Pravi ticker: na sopstvenoj pozadinskoj niti okida <see cref="Tick"/> na svaki interval.
    /// Između otkucaja čeka na WaitHandle CancellationToken-a, pa <see cref="Stop"/> prekida čekanje odmah
    /// (bez Thread.Sleep i Thread.Abort).
    /// </summary>
    public sealed class TimerTicker : ITicker
    {
        public static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(1);

        private readonly object _sync = new object();
        private CancellationTokenSource _cancellation;
        private bool _isDisposed;

        public TimerTicker()
            : this(DefaultInterval)
        {
        }

        public TimerTicker(TimeSpan interval)
        {
            if (interval <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(interval), interval, "Interval mora biti veći od nule.");
            }

            Interval = interval;
        }

        public event EventHandler Tick;

        public TimeSpan Interval { get; }

        public bool IsRunning
        {
            get { lock (_sync) { return _cancellation != null; } }
        }

        public void Start()
        {
            CancellationTokenSource cancellation;

            lock (_sync)
            {
                if (_isDisposed)
                {
                    throw new ObjectDisposedException(nameof(TimerTicker));
                }

                if (_cancellation != null)
                {
                    return;
                }

                cancellation = new CancellationTokenSource();
                _cancellation = cancellation;
            }

            Task.Factory.StartNew(
                () => Run(cancellation),
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default);
        }

        public void Stop()
        {
            CancellationTokenSource cancellation;

            lock (_sync)
            {
                cancellation = _cancellation;
                _cancellation = null;
            }

            // Samo Cancel: CancellationTokenSource oslobađa petlja kad izađe,
            // jer Stop može biti pozvan i iz samog Tick handler-a (na niti petlje).
            cancellation?.Cancel();
        }

        public void Dispose()
        {
            lock (_sync)
            {
                _isDisposed = true;
            }

            Stop();
        }

        private void Run(CancellationTokenSource cancellation)
        {
            try
            {
                WaitHandle stopSignal = cancellation.Token.WaitHandle;
                while (!stopSignal.WaitOne(Interval))
                {
                    Tick?.Invoke(this, EventArgs.Empty);
                }
            }
            finally
            {
                cancellation.Dispose();
            }
        }
    }
}
