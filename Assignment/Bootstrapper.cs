using Assignment.Services;
using Assignment.ViewModels;
using Caliburn.Micro;
using System;
using System.Linq;
using System.Windows;

namespace Assignment
{
    public class Bootstrapper : BootstrapperBase
    {
        private readonly AppOptions _options;

        public Bootstrapper()
        {
            // Prvi element je putanja do programa.
            _options = AppOptions.Parse(Environment.GetCommandLineArgs().Skip(1).ToArray());
            Initialize();
        }

        protected override async void OnStartup(object sender, StartupEventArgs e)
        {
            await DisplayRootViewForAsync<ShellViewModel>();
            Application.Current.MainWindow.Title = "TBP Software";
        }

        /// <summary>
        /// Composition root: Shell dobija Loaders ekran čiji ticker-i koriste interval iz <see cref="AppOptions"/>.
        /// Ostale tipove Caliburn pravi kao i ranije.
        /// </summary>
        protected override object GetInstance(Type service, string key)
        {
            if (service == typeof(ShellViewModel))
            {
                TimeSpan tickInterval = _options.TickInterval;
                var loaders = new LoadersViewModel(new SystemRandomProvider(), () => new TimerTicker(tickInterval));
                return new ShellViewModel(loaders, new ToDoListViewModel());
            }

            return base.GetInstance(service, key);
        }
    }
}
