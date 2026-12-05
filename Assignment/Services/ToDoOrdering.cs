using Assignment.Models;
using System;
using System.Collections.Generic;

namespace Assignment.Services
{
    /// <summary>
    /// Pravilo redosleda To-Do stavki: nova stavka ide odmah iza poslednje stavke
    /// čiji je prioritet manji ili jednak njenom (1 iza poslednje 1, a ispred prve 2; 2 iza poslednje 2,
    /// a ispred prve 3; 3 na kraj). Stavke istog prioriteta ostaju u redosledu dodavanja.
    /// </summary>
    public static class ToDoOrdering
    {
        /// <summary>Vraća indeks na koji treba ubaciti stavku sa datim prioritetom.</summary>
        public static int GetInsertIndex(IReadOnlyList<ToDoItem> items, int priority)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            if (!ToDoPriorities.IsValid(priority))
            {
                throw new ArgumentOutOfRangeException(nameof(priority), priority,
                    $"Prioritet mora biti između {ToDoPriorities.Min} i {ToDoPriorities.Max}.");
            }

            return FindInsertIndex(items.Count, i => items[i].Priority, priority);
        }

        /// <summary>Ubacuje stavku na mesto određeno pravilom i vraća indeks na koji je ubačena.</summary>
        public static int Insert(IList<ToDoItem> items, ToDoItem item)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            int index = FindInsertIndex(items.Count, i => items[i].Priority, item.Priority);
            items.Insert(index, item);
            return index;
        }

        private static int FindInsertIndex(int count, Func<int, int> priorityAt, int priority)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                if (priorityAt(i) <= priority)
                {
                    return i + 1;
                }
            }

            return 0;
        }
    }
}
