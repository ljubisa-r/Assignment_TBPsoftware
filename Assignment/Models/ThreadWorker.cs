using Assignment.Services;
using System;
using System.ComponentModel;

namespace Assignment.Models
{
    /// <summary>
    /// Jedan „thread“ sa Loaders ekrana. Napredak se računa iz Duration i Elapsed,
    /// a Elapsed povećava ticker (svake sekunde u aplikaciji, ručno u testovima).
    /// </summary>
    public class ThreadWorker : INotifyPropertyChanged, IDisposable
    {
        public const double MaxProgress = 100.0;

        private readonly object _sync = new object();
        private readonly ITicker _ticker;
        private int _duration;
        private int _elapsed;
        private bool _isActive = true;
        private bool _isStarted;
        private bool _isDisposed;

        public ThreadWorker(int id, int duration, ITicker ticker)
        {
            if (duration < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(duration), duration, "Duration ne može biti negativan.");
            }

            _ticker = ticker ?? throw new ArgumentNullException(nameof(ticker));
            Id = id;
            _duration = duration;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public int Id { get; }

        /// <summary>Ukupno trajanje u sekundama (broj otkucaja).</summary>
        public int Duration
        {
            get { lock (_sync) { return _duration; } }
            set
            {
                lock (_sync)
                {
                    _duration = value;
                }

                OnPropertyChanged(nameof(Duration));
                OnProgressChanged();
            }
        }

        /// <summary>Broj proteklih sekundi (otkucaja).</summary>
        public int Elapsed
        {
            get { lock (_sync) { return _elapsed; } }
            set
            {
                lock (_sync)
                {
                    _elapsed = value;
                }

                OnPropertyChanged(nameof(Elapsed));
                OnProgressChanged();
            }
        }

        /// <summary>Napredak u procentima, ograničen na 0–100; 0 kada je Duration 0.</summary>
        public double Progress
        {
            get
            {
                lock (_sync)
                {
                    return CalculateProgress(_elapsed, _duration);
                }
            }
        }

        /// <summary>True dok se ne pozove <see cref="Cancel"/>.</summary>
        public bool IsActive
        {
            get { lock (_sync) { return _isActive; } }
        }

        public bool IsCompleted
        {
            get { lock (_sync) { return _elapsed >= _duration; } }
        }

        /// <summary>Pokreće ticker. Ne radi ništa ako je thread već pokrenut, otkazan ili završen.</summary>
        public void Start()
        {
            lock (_sync)
            {
                if (_isStarted || _isDisposed || !_isActive || _elapsed >= _duration)
                {
                    return;
                }

                _isStarted = true;
            }

            _ticker.Tick += OnTickerTick;
            _ticker.Start();
        }

        /// <summary>Jedan korak napretka: Elapsed++ samo ako je thread aktivan i nije završen.</summary>
        public void Tick()
        {
            bool changed = false;
            bool completed;

            lock (_sync)
            {
                if (_isActive && _elapsed < _duration)
                {
                    _elapsed++;
                    changed = true;
                }

                completed = _elapsed >= _duration;
            }

            if (changed)
            {
                OnPropertyChanged(nameof(Elapsed));
                OnProgressChanged();
            }

            if (completed)
            {
                _ticker.Stop();
            }
        }

        /// <summary>Zaustavlja thread. Može se pozvati više puta.</summary>
        public void Cancel()
        {
            bool wasActive;

            lock (_sync)
            {
                wasActive = _isActive;
                _isActive = false;
            }

            _ticker.Stop();

            if (wasActive)
            {
                OnPropertyChanged(nameof(IsActive));
            }
        }

        public void Dispose()
        {
            lock (_sync)
            {
                if (_isDisposed)
                {
                    return;
                }

                _isDisposed = true;
            }

            _ticker.Tick -= OnTickerTick;
            _ticker.Stop();
            _ticker.Dispose();
        }

        private static double CalculateProgress(int elapsed, int duration)
        {
            if (duration <= 0)
            {
                return 0;
            }

            double progress = (double)elapsed / duration * MaxProgress;
            return Math.Max(0, Math.Min(MaxProgress, progress));
        }

        private void OnTickerTick(object sender, EventArgs e)
        {
            Tick();
        }

        private void OnProgressChanged()
        {
            OnPropertyChanged(nameof(Progress));
            OnPropertyChanged(nameof(IsCompleted));
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
