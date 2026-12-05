using System;

namespace Assignment.Models
{
    /// <summary>
    /// Jedna To-Do stavka. Nepromenljiva: ime i prioritet se zadaju samo u konstruktoru.
    /// </summary>
    public sealed class ToDoItem
    {
        public ToDoItem(string name, int priority)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Ime stavke ne može biti prazno.", nameof(name));
            }

            if (!ToDoPriorities.IsValid(priority))
            {
                throw new ArgumentOutOfRangeException(nameof(priority), priority,
                    $"Prioritet mora biti između {ToDoPriorities.Min} i {ToDoPriorities.Max}.");
            }

            Name = name;
            Priority = priority;
        }

        public string Name { get; }

        public int Priority { get; }

        public override string ToString() => $"{Name} ({Priority})";
    }
}
