using Assignment.Models;
using Assignment.Services;
using System;
using System.Collections.ObjectModel;

namespace Assignment.ViewModels
{
    /// <summary>
    /// To-Do ekran: lista stavki uređena po prioritetu (levo) i forma za unos (desno).
    /// </summary>
    public class ToDoListViewModel : ViewModelBase
    {
        private readonly ObservableCollection<ToDoItem> _items = new ObservableCollection<ToDoItem>();

        public ToDoListViewModel()
        {
            Items = new ReadOnlyObservableCollection<ToDoItem>(_items);
            ToDoSubmitViewModel = new ToDoSubmitViewModel(Add);
        }

        public ReadOnlyObservableCollection<ToDoItem> Items { get; }

        public ToDoSubmitViewModel ToDoSubmitViewModel { get; }

        /// <summary>Dodaje stavku na mesto određeno pravilom redosleda (<see cref="ToDoOrdering"/>).</summary>
        public void Add(ToDoItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            ToDoOrdering.Insert(_items, item);
        }
    }
}
