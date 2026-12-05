using Assignment.Commands;
using Assignment.Models;
using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace Assignment.ViewModels
{
    /// <summary>
    /// Forma za unos To-Do stavke. Ne zna za listu: gotovu stavku predaje callback-u iz konstruktora.
    /// </summary>
    public class ToDoSubmitViewModel : ViewModelBase
    {
        /// <summary>Vrednost <see cref="SelectedPriority"/> kad prioritet nije izabran.</summary>
        public const int NoPriority = 0;

        private readonly Action<ToDoItem> _onSubmit;
        private readonly RelayCommand _submitCommand;
        private string _itemName;
        private int _selectedPriority = NoPriority;

        public ToDoSubmitViewModel(Action<ToDoItem> onSubmit)
        {
            _onSubmit = onSubmit ?? throw new ArgumentNullException(nameof(onSubmit));
            _submitCommand = new RelayCommand(SubmitItem, CanSubmitItem);
        }

        public string ItemName
        {
            get => _itemName;
            set
            {
                _itemName = value;
                OnPropertyChanged(nameof(ItemName));
                _submitCommand.RaiseCanExecuteChanged();
            }
        }

        public int SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                _selectedPriority = value;
                OnPropertyChanged(nameof(SelectedPriority));
                _submitCommand.RaiseCanExecuteChanged();
            }
        }

        public IReadOnlyList<int> Priorities => ToDoPriorities.All;

        public ICommand SubmitCommand => _submitCommand;

        private bool CanSubmitItem(object parameter)
        {
            return !string.IsNullOrWhiteSpace(ItemName) && ToDoPriorities.IsValid(SelectedPriority);
        }

        private void SubmitItem(object parameter)
        {
            if (!CanSubmitItem(parameter))
            {
                return;
            }

            _onSubmit(new ToDoItem(ItemName.Trim(), SelectedPriority));

            // Ime se prazni za sledeći unos; prioritet ostaje izabran (brži unos više stavki istog prioriteta).
            ItemName = string.Empty;
        }
    }
}
