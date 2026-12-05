using Assignment.Models;
using System;
using System.Globalization;

namespace Assignment
{
    /// <summary>
    /// Opcije iz komandne linije. Jedina opcija je <c>--tick-ms=N</c>: interval otkucaja Loaders thread-ova u milisekundama,
    /// da bi UI testovi mogli da rade sa bržim tajmerima. Bez opcije (ili sa neispravnom vrednošću) važi
    /// <see cref="LoadersSettings.TickInterval"/> (1 s), pa se aplikacija ponaša kako zadatak traži.
    /// </summary>
    public sealed class AppOptions
    {
        public const string TickMsPrefix = "--tick-ms=";

        private AppOptions(TimeSpan tickInterval)
        {
            TickInterval = tickInterval;
        }

        public static AppOptions Default { get; } = new AppOptions(LoadersSettings.TickInterval);

        public TimeSpan TickInterval { get; }

        /// <summary>Čita opcije iz argumenata (bez imena programa). Nepoznati argumenti se ignorišu.</summary>
        public static AppOptions Parse(string[] args)
        {
            if (args == null)
            {
                return Default;
            }

            foreach (string arg in args)
            {
                if (arg == null || !arg.StartsWith(TickMsPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string value = arg.Substring(TickMsPrefix.Length);
                if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int milliseconds) && milliseconds > 0)
                {
                    return new AppOptions(TimeSpan.FromMilliseconds(milliseconds));
                }
            }

            return Default;
        }
    }
}
