using System.Collections.Generic;

namespace Assignment.Models
{
    /// <summary>
    /// Dozvoljeni prioriteti To-Do stavki (1 je najviši), na jednom mestu.
    /// </summary>
    public static class ToDoPriorities
    {
        public const int High = 1;

        public const int Medium = 2;

        public const int Low = 3;

        public const int Min = High;

        public const int Max = Low;

        public static IReadOnlyList<int> All { get; } = new List<int> { High, Medium, Low }.AsReadOnly();

        public static bool IsValid(int priority)
        {
            return priority >= Min && priority <= Max;
        }
    }
}
