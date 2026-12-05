using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Assignment.Models;
using Assignment.Services;
using Assignment.Tests.Integration.Infrastructure;
using Assignment.ViewModels;
using Caliburn.Micro;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Integration.Loaders
{
    /// <summary>
    /// <see cref="LoadersViewModel"/> sa pravim <see cref="ThreadWorker"/>-ima i pravim <see cref="TimerTicker"/>-ima (20 ms),
    /// pokrenut kroz Caliburn životni ciklus (aktivacija), a ugašen u <see cref="Cleanup"/>, tako da nijedan thread ne nadživi test.
    /// </summary>
    [TestClass]
    [TestCategory("Integration")]
    public class LoadersIntegrationTests
    {
        private const double ProgressDelta = 0.001;

        private readonly List<TimerTicker> _tickers = new List<TimerTicker>();
        private readonly List<IDeactivate> _screens = new List<IDeactivate>();
        private readonly List<LoadersViewModel> _loaders = new List<LoadersViewModel>();

        [TestCleanup]
        public async Task Cleanup()
        {
            foreach (IDeactivate screen in _screens)
            {
                await screen.DeactivateAsync(true);
            }

            foreach (LoadersViewModel loaders in _loaders)
            {
                loaders.Dispose();
            }

            // Svaki ticker mora biti zaustavljen; inače bi njegova nit radila i posle testa.
            foreach (TimerTicker ticker in _tickers)
            {
                Assert.IsFalse(ticker.IsRunning, "ticker radi i posle zatvaranja ekrana");
            }
        }

        [TestMethod]
        public async Task Loaders_WithRealTimers_ProgressIncreasesOverTime()
        {
            // Arrange
            LoadersViewModel loaders = CreateLoaders(IntegrationTestSettings.RunningDuration);
            Assert.IsTrue(loaders.Threads.All(t => t.Progress == 0));

            // Act
            await ActivateAsync(loaders);

            // Assert
            WaitHelper.WaitUntil(
                () => loaders.Threads.All(t => t.Elapsed >= 3),
                "nisu svi thread-ovi napredovali za bar 3 otkucaja");
            double[] snapshot = loaders.Threads.Select(t => t.Progress).ToArray();
            WaitHelper.WaitUntil(
                () => loaders.Threads.Select((t, i) => t.Progress > snapshot[i]).All(advanced => advanced),
                "napredak nije nastavio da raste");
            Assert.IsGreaterThan(0.0, loaders.TotalProgress);
        }

        [TestMethod]
        public async Task Loaders_CancelledThread_StopsProgressing()
        {
            // Arrange
            LoadersViewModel loaders = CreateLoaders(IntegrationTestSettings.RunningDuration);
            ThreadWorker cancelled = loaders.Threads[0];
            ThreadWorker running = loaders.Threads[1];
            await ActivateAsync(loaders);
            WaitHelper.WaitUntil(() => cancelled.Elapsed >= 2, "thread 1 nije krenuo");

            // Act
            Assert.IsTrue(loaders.CancelCommand.CanExecute(cancelled));
            loaders.CancelCommand.Execute(cancelled);
            double cancelledProgress = cancelled.Progress;
            int runningAtCancel = running.Elapsed;

            // Assert
            WaitHelper.WaitUntil(
                () => running.Elapsed >= runningAtCancel + 3,
                "thread 2 nije napredovao za još 3 otkucaja");
            Assert.AreEqual(cancelledProgress, cancelled.Progress, ProgressDelta);
            Assert.IsFalse(cancelled.IsActive);
            Assert.IsFalse(loaders.CancelCommand.CanExecute(cancelled));
            Assert.IsTrue(running.IsActive);
        }

        [TestMethod]
        public async Task Loaders_TotalProgress_UpdatesWhileRunningAndAfterCancel()
        {
            // Arrange
            LoadersViewModel loaders = CreateLoaders(IntegrationTestSettings.RunningDuration);
            int totalProgressNotifications = 0;
            loaders.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(LoadersViewModel.TotalProgress))
                {
                    Interlocked.Increment(ref totalProgressNotifications);
                }
            };
            ThreadWorker cancelled = loaders.Threads[0];

            // Act
            await ActivateAsync(loaders);
            WaitHelper.WaitUntil(
                () => Volatile.Read(ref totalProgressNotifications) >= 3,
                "TotalProgress nije javio promenu dok thread-ovi rade");
            loaders.CancelCommand.Execute(cancelled);
            double cancelledProgress = cancelled.Progress;

            // Assert
            // Preostala dva thread-a se završe (100%), pa je prosek aktivnih tačno 100,
            // dok bi prosek sa otkazanim thread-om bio manji.
            WaitHelper.WaitUntil(
                () => loaders.Threads.Where(t => t.IsActive).All(t => t.IsCompleted),
                "aktivni thread-ovi se nisu završili");
            double expected = loaders.Threads.Where(t => t.IsActive).Average(t => t.Progress);
            Assert.AreEqual(expected, loaders.TotalProgress, ProgressDelta);
            Assert.AreEqual(ThreadWorker.MaxProgress, loaders.TotalProgress, ProgressDelta);
            Assert.IsLessThan(ThreadWorker.MaxProgress, cancelledProgress);
            Assert.AreEqual(cancelledProgress, cancelled.Progress, ProgressDelta);
        }

        [TestMethod]
        public async Task Loaders_AllThreads_ReachHundredPercent()
        {
            // Arrange
            LoadersViewModel loaders = CreateLoaders(IntegrationTestSettings.TestDuration);

            // Act
            await ActivateAsync(loaders);

            // Assert
            WaitHelper.WaitUntil(
                () => loaders.Threads.All(t => t.IsCompleted),
                "nisu se svi thread-ovi završili");
            WaitHelper.WaitUntil(
                () => _tickers.All(t => !t.IsRunning),
                "ticker-i se nisu zaustavili posle završetka");
            foreach (ThreadWorker worker in loaders.Threads)
            {
                Assert.AreEqual(ThreadWorker.MaxProgress, worker.Progress, ProgressDelta);
                Assert.AreEqual(IntegrationTestSettings.TestDuration, worker.Elapsed);
                Assert.IsTrue(worker.IsActive);
            }

            Assert.AreEqual(ThreadWorker.MaxProgress, loaders.TotalProgress, ProgressDelta);
        }

        [TestMethod]
        public async Task Loaders_AllCancelled_TotalProgressIsZero()
        {
            // Arrange
            LoadersViewModel loaders = CreateLoaders(IntegrationTestSettings.RunningDuration);
            await ActivateAsync(loaders);
            WaitHelper.WaitUntil(() => loaders.TotalProgress > 0, "thread-ovi nisu krenuli");

            // Act
            foreach (ThreadWorker worker in loaders.Threads)
            {
                loaders.CancelCommand.Execute(worker);
            }

            // Assert
            Assert.AreEqual(0.0, loaders.TotalProgress, ProgressDelta);
            WaitHelper.WaitUntil(() => _tickers.All(t => !t.IsRunning), "ticker-i se nisu zaustavili posle cancel-a");
            Assert.IsTrue(loaders.Threads.All(t => !t.IsActive));
        }

        [TestMethod]
        public async Task Shell_SwitchingToToDoAndBack_LoadersKeepRunning()
        {
            // Arrange
            LoadersViewModel loaders = CreateLoaders(IntegrationTestSettings.RunningDuration);
            var toDoList = new ToDoListViewModel();
            var shell = new ShellViewModel(loaders, toDoList);
            _screens.Insert(0, shell);
            await ((IActivate)shell).ActivateAsync();
            shell.LoadersCommand.Execute(null);
            ThreadWorker worker = loaders.Threads[0];
            WaitHelper.WaitUntil(() => worker.Elapsed >= 2, "thread nije krenuo na Loaders ekranu");

            // Act
            shell.ToDoListCommand.Execute(null);
            int elapsedAtSwitch = worker.Elapsed;
            WaitHelper.WaitUntil(
                () => worker.Elapsed >= elapsedAtSwitch + 3,
                "thread ne napreduje dok je prikazana To-Do lista");
            shell.LoadersCommand.Execute(null);
            int elapsedAtReturn = worker.Elapsed;

            // Assert
            Assert.AreSame(loaders, shell.ActiveItem);
            Assert.IsTrue(loaders.IsActive);
            Assert.IsGreaterThan(elapsedAtSwitch, elapsedAtReturn);
            WaitHelper.WaitUntil(
                () => worker.Elapsed > elapsedAtReturn,
                "thread ne napreduje posle povratka na Loaders");
        }

        private LoadersViewModel CreateLoaders(int duration)
        {
            var loaders = new LoadersViewModel(new FixedRandomProvider(duration), CreateTicker);
            _loaders.Add(loaders);
            return loaders;
        }

        private ITicker CreateTicker()
        {
            var ticker = new TimerTicker(IntegrationTestSettings.TestTickInterval);
            _tickers.Add(ticker);
            return ticker;
        }

        private async Task ActivateAsync(LoadersViewModel loaders)
        {
            _screens.Add(loaders);
            await ((IActivate)loaders).ActivateAsync();
        }
    }
}
