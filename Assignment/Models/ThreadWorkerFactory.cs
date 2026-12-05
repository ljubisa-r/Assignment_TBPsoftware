using Assignment.Services;
using System;
using System.Collections.Generic;

namespace Assignment.Models
{
    /// <summary>
    /// Pravi thread-ove za Loaders ekran: svaki dobija nasumično trajanje
    /// između <see cref="LoadersSettings.MinDurationSeconds"/> i <see cref="LoadersSettings.MaxDurationSeconds"/> (uključivo)
    /// i sopstveni ticker.
    /// </summary>
    public static class ThreadWorkerFactory
    {
        public static IReadOnlyList<ThreadWorker> CreateWorkers(int count, IRandomProvider randomProvider, Func<ITicker> tickerFactory)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Broj thread-ova ne može biti negativan.");
            }

            if (randomProvider == null)
            {
                throw new ArgumentNullException(nameof(randomProvider));
            }

            if (tickerFactory == null)
            {
                throw new ArgumentNullException(nameof(tickerFactory));
            }

            var workers = new List<ThreadWorker>(count);
            for (int id = 1; id <= count; id++)
            {
                int duration = randomProvider.Next(LoadersSettings.MinDurationSeconds, LoadersSettings.MaxDurationExclusive);
                workers.Add(new ThreadWorker(id, duration, tickerFactory()));
            }

            return workers.AsReadOnly();
        }
    }
}
