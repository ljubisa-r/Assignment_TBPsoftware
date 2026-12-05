using Assignment.Commands;
using Assignment.Models;
using Assignment.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Assignment.ViewModels
{
    /// <summary>
    /// Loaders ekran: tri thread-a sa nasumičnim trajanjem i ukupnim napretkom aktivnih thread-ova.
    /// Thread-ovi se prave u konstruktoru, a pokreću pri prvoj aktivaciji ekrana (OnInitializeAsync),
    /// pa prebacivanje na drugi ekran i nazad ne pokreće ih ponovo.
    /// </summary>
    public class LoadersViewModel : ViewModelBase, IDisposable
    {
        private readonly IReadOnlyList<ThreadWorker> _threads;
        private readonly RelayCommand _cancelCommand;
        private bool _isDisposed;

        public LoadersViewModel()
            : this(new SystemRandomProvider(), () => new TimerTicker(LoadersSettings.TickInterval))
        {
        }

        public LoadersViewModel(IRandomProvider randomProvider, Func<ITicker> tickerFactory)
        {
            if (randomProvider == null)
            {
                throw new ArgumentNullException(nameof(randomProvider));
            }

            if (tickerFactory == null)
            {
                throw new ArgumentNullException(nameof(tickerFactory));
            }

            _threads = ThreadWorkerFactory.CreateWorkers(LoadersSettings.ThreadCount, randomProvider, tickerFactory);
            foreach (ThreadWorker worker in _threads)
            {
                worker.PropertyChanged += OnWorkerPropertyChanged;
            }

            _cancelCommand = new RelayCommand(CancelThread, CanCancelThread);
        }

        public IReadOnlyList<ThreadWorker> Threads => _threads;

        /// <summary>
        /// Prosek napretka aktivnih (ne-cancelovanih) thread-ova; 0 kada nijedan nije aktivan.
        /// Završen thread (100%) se i dalje računa kao aktivan.
        /// </summary>
        public double TotalProgress
        {
            get
            {
                List<double> activeProgress = _threads
                    .Where(worker => worker.IsActive)
                    .Select(worker => worker.Progress)
                    .ToList();

                return activeProgress.Count == 0 ? 0 : activeProgress.Average();
            }
        }

        /// <summary>Parametar je <see cref="ThreadWorker"/> koji se otkazuje.</summary>
        public ICommand CancelCommand => _cancelCommand;

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            foreach (ThreadWorker worker in _threads)
            {
                worker.PropertyChanged -= OnWorkerPropertyChanged;
                worker.Dispose();
            }
        }

        protected override Task OnInitializeAsync(CancellationToken cancellationToken)
        {
            foreach (ThreadWorker worker in _threads)
            {
                worker.Start();
            }

            return base.OnInitializeAsync(cancellationToken);
        }

        protected override Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)
        {
            // Pri običnom prebacivanju ekrana thread-ovi nastavljaju; gase se tek kad se ekran zatvara.
            if (close)
            {
                Dispose();
            }

            return base.OnDeactivateAsync(close, cancellationToken);
        }

        private static bool CanCancelThread(object parameter)
        {
            return parameter is ThreadWorker worker && worker.IsActive;
        }

        private void CancelThread(object parameter)
        {
            if (parameter is ThreadWorker worker)
            {
                worker.Cancel();
                _cancelCommand.RaiseCanExecuteChanged();
            }
        }

        private void OnWorkerPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ThreadWorker.Progress) || e.PropertyName == nameof(ThreadWorker.IsActive))
            {
                OnPropertyChanged(nameof(TotalProgress));
            }
        }
    }
}
