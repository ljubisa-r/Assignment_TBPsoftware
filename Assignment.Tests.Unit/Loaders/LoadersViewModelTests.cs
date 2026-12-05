using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assignment.Models;
using Assignment.Services;
using Assignment.Tests.Unit.Fakes;
using Assignment.ViewModels;
using Caliburn.Micro;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Loaders
{
    // Ovi testovi proveravaju logiku LoadersViewModel-a.
    //
    // LoadersViewModel ima:
    //   - IReadOnlyList<ThreadWorker> Threads — uvek tacno 3
    //   - double TotalProgress — prosek Progress-a SAMO aktivnih (ne-cancelovanih) thread-ova;
    //                            vraca 0 ako su svi thread-ovi cancelovani
    //
    // ViewModel se pravi sa FakeRandomProvider-om i FakeTicker-ima, pa nema pravih thread-ova.

    [TestClass]
    [TestCategory("Unit")]
    public class LoadersViewModelTests
    {
        private const double Delta = 1e-9;
        private const int TestDuration = 100;

        private List<FakeTicker> _tickers;

        [TestInitialize]
        public void Initialize()
        {
            _tickers = new List<FakeTicker>();
        }

        private LoadersViewModel CreateViewModel()
        {
            return new LoadersViewModel(new FakeRandomProvider(TestDuration), CreateTicker);
        }

        private ITicker CreateTicker()
        {
            var ticker = new FakeTicker();
            _tickers.Add(ticker);
            return ticker;
        }

        /// <summary>Postavlja Duration i Elapsed direktno, tako da su napreci 40%, 60% i 80%.</summary>
        private LoadersViewModel CreateViewModelWithProgress40_60_80()
        {
            LoadersViewModel vm = CreateViewModel();
            SetProgress(vm.Threads[0], 40);
            SetProgress(vm.Threads[1], 60);
            SetProgress(vm.Threads[2], 80);
            return vm;
        }

        private static void SetProgress(ThreadWorker worker, int percent)
        {
            worker.Duration = TestDuration;
            worker.Elapsed = percent;
        }

        [TestMethod]
        public void Threads_OnInitialization_ContainsExactlyThree()
        {
            // Arrange
            // Kreiraj LoadersViewModel
            LoadersViewModel vm = CreateViewModel();

            // Assert
            // Ocekujemo tacno 3 thread-a
            Assert.HasCount(3, vm.Threads);
        }

        [TestMethod]
        public void TotalProgress_WhenOneThreadCancelled_ExcludesCancelledThread()
        {
            // Arrange
            // Kreiraj LoadersViewModel i postavi poznate vrednosti Elapsed-a na sva 3 thread-a
            // tako da im je Progress redom 40%, 60%, 80%
            LoadersViewModel vm = CreateViewModelWithProgress40_60_80();

            // Canceluj prvi thread
            vm.Threads[0].Cancel();

            // Act
            double result = vm.TotalProgress;

            // Assert
            // TotalProgress treba biti prosek preostala dva aktivna thread-a: (60 + 80) / 2 = 70
            Assert.AreEqual(70.0, result, Delta);
        }

        [TestMethod]
        public void TotalProgress_WhenAllThreadsCancelled_ReturnsZero()
        {
            // Arrange
            // Kreiraj LoadersViewModel i canceluj sva 3 thread-a
            LoadersViewModel vm = CreateViewModelWithProgress40_60_80();
            vm.Threads[0].Cancel();
            vm.Threads[1].Cancel();
            vm.Threads[2].Cancel();

            // Act
            double result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(0.0, result, Delta);
        }

        [TestMethod]
        public void TotalProgress_WhenNoThreadCancelled_IsAverageOfAll()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModelWithProgress40_60_80();

            // Act
            double result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(60.0, result, Delta);
        }

        [TestMethod]
        public void TotalProgress_WhenOnlyOneActive_EqualsItsProgress()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModelWithProgress40_60_80();
            vm.Threads[0].Cancel();
            vm.Threads[2].Cancel();

            // Act
            double result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(60.0, result, Delta);
        }

        [TestMethod]
        [DataRow(false, false, false, 60.0)]
        [DataRow(true, false, false, 70.0)]
        [DataRow(false, true, false, 60.0)]
        [DataRow(false, false, true, 50.0)]
        [DataRow(true, true, false, 80.0)]
        [DataRow(true, false, true, 60.0)]
        [DataRow(false, true, true, 40.0)]
        [DataRow(true, true, true, 0.0)]
        public void TotalProgress_ForVariousCancelCombinations_ReturnsExpected(bool cancelFirst, bool cancelSecond, bool cancelThird, double expected)
        {
            // Arrange
            LoadersViewModel vm = CreateViewModelWithProgress40_60_80();
            bool[] cancel = { cancelFirst, cancelSecond, cancelThird };
            for (int i = 0; i < cancel.Length; i++)
            {
                if (cancel[i])
                {
                    vm.Threads[i].Cancel();
                }
            }

            // Act
            double result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(expected, result, Delta);
        }

        [TestMethod]
        public void TotalProgress_WhenThreadCompleted_StillCountsAsActive()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModelWithProgress40_60_80();
            SetProgress(vm.Threads[2], 100);

            // Act
            double result = vm.TotalProgress;

            // Assert
            // Pretpostavka: završen (ne-cancelovan) thread ulazi u prosek sa 100%.
            Assert.AreEqual((40.0 + 60.0 + 100.0) / 3, result, Delta);
        }

        [TestMethod]
        public void TotalProgress_WhenWorkerProgresses_RaisesPropertyChanged()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();
            var raised = new List<string>();
            vm.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

            // Act
            vm.Threads[1].Tick();

            // Assert
            CollectionAssert.Contains(raised, nameof(LoadersViewModel.TotalProgress));
        }

        [TestMethod]
        public void TotalProgress_WhenWorkerCancelled_RaisesPropertyChanged()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();
            var raised = new List<string>();
            vm.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

            // Act
            vm.Threads[0].Cancel();

            // Assert
            CollectionAssert.Contains(raised, nameof(LoadersViewModel.TotalProgress));
        }

        [TestMethod]
        public void CancelCommand_WithThread_CancelsOnlyThatThread()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();

            // Act
            vm.CancelCommand.Execute(vm.Threads[1]);

            // Assert
            CollectionAssert.AreEqual(new[] { true, false, true }, vm.Threads.Select(t => t.IsActive).ToArray());
        }

        [TestMethod]
        public void CancelCommand_CanExecute_FalseForCancelledThread()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();
            vm.Threads[0].Cancel();

            // Act
            bool cancelledCanExecute = vm.CancelCommand.CanExecute(vm.Threads[0]);
            bool activeCanExecute = vm.CancelCommand.CanExecute(vm.Threads[1]);

            // Assert
            Assert.IsFalse(cancelledCanExecute);
            Assert.IsTrue(activeCanExecute);
        }

        [TestMethod]
        public void CancelCommand_CanExecute_FalseForNonThreadParameter()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();

            // Act
            bool result = vm.CancelCommand.CanExecute(null);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        [DataRow(true, false, "randomProvider")]
        [DataRow(false, true, "tickerFactory")]
        public void Constructor_WhenDependencyIsNull_Throws(bool randomIsNull, bool factoryIsNull, string expectedParamName)
        {
            // Arrange
            IRandomProvider random = randomIsNull ? null : new FakeRandomProvider(TestDuration);
            Func<ITicker> factory = factoryIsNull ? null : (Func<ITicker>)CreateTicker;

            // Act + Assert
            ArgumentNullException exception = Assert.ThrowsExactly<ArgumentNullException>(() => new LoadersViewModel(random, factory));
            Assert.AreEqual(expectedParamName, exception.ParamName);
        }

        [TestMethod]
        public void Constructor_DoesNotStartTickers()
        {
            // Arrange + Act
            CreateViewModel();

            // Assert
            Assert.HasCount(3, _tickers);
            Assert.IsTrue(_tickers.All(t => !t.IsRunning));
        }

        [TestMethod]
        public async Task Activate_FirstTime_StartsAllTickers()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();

            // Act
            await ((IActivate)vm).ActivateAsync();

            // Assert
            Assert.IsTrue(_tickers.All(t => t.IsRunning && t.StartCount == 1));
        }

        [TestMethod]
        public async Task Deactivate_WithoutClose_KeepsTickersRunning()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();
            await ((IActivate)vm).ActivateAsync();

            // Act
            await ((IDeactivate)vm).DeactivateAsync(false);
            await ((IActivate)vm).ActivateAsync();

            // Assert
            Assert.IsTrue(_tickers.All(t => t.IsRunning && t.StartCount == 1));
        }

        [TestMethod]
        public async Task Deactivate_WithClose_DisposesTickers()
        {
            // Arrange
            LoadersViewModel vm = CreateViewModel();
            await ((IActivate)vm).ActivateAsync();

            // Act
            await ((IDeactivate)vm).DeactivateAsync(true);

            // Assert
            Assert.IsTrue(_tickers.All(t => !t.IsRunning && t.IsDisposed));
        }
    }
}
