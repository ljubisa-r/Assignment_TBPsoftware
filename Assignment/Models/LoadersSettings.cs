using System;

namespace Assignment.Models
{
    /// <summary>
    /// Konstante Loaders ekrana iz zahteva zadatka, na jednom mestu.
    /// </summary>
    public static class LoadersSettings
    {
        public const int ThreadCount = 3;

        public const int MinDurationSeconds = 10;

        public const int MaxDurationSeconds = 50;

        public static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(1);

        /// <summary>
        /// Gornja granica za <see cref="Services.IRandomProvider.Next"/> je ekskluzivna,
        /// pa je +1 potrebno da bi i 50 sekundi bilo moguće.
        /// </summary>
        public const int MaxDurationExclusive = MaxDurationSeconds + 1;
    }
}
