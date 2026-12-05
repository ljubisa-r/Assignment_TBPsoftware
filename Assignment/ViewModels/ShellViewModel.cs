using Assignment.Commands;
using Caliburn.Micro;
using System;
using System.Windows.Input;

namespace Assignment.ViewModels
{
    public class ShellViewModel : Conductor<object>.Collection.OneActive
    {
        // Jedna instanca po ekranu: prebacivanje ne pravi nove ViewModel-e,
        // pa se stanje čuva i thread-ovi Loaders ekrana se ne umnožavaju.
        // OneActive pri prebacivanju samo deaktivira prethodni ekran (ne zatvara ga),
        // pa Loaders thread-ovi rade i dok je prikazana To-Do lista; zatvaraju se tek sa aplikacijom.
        private readonly LoadersViewModel _loadersViewModel;
        private readonly ToDoListViewModel _toDoListViewModel;

        public ICommand LoadersCommand { get; set; }
        public ICommand ToDoListCommand { get; set; }

        public ShellViewModel()
            : this(new LoadersViewModel(), new ToDoListViewModel())
        {
        }

        public ShellViewModel(LoadersViewModel loadersViewModel, ToDoListViewModel toDoListViewModel)
        {
            _loadersViewModel = loadersViewModel ?? throw new ArgumentNullException(nameof(loadersViewModel));
            _toDoListViewModel = toDoListViewModel ?? throw new ArgumentNullException(nameof(toDoListViewModel));
            Initialize();
        }

        private void Initialize()
        {
            LoadersCommand = new RelayCommand(ActivateLoadersView);
            ToDoListCommand = new RelayCommand(ActivateToDoList);
        }

        public void ActivateLoadersView(object obj)
        {
            ActiveItem = _loadersViewModel;
        }

        public void ActivateToDoList(object obj)
        {
            ActiveItem = _toDoListViewModel;
        }
    }
}
