using System;
using Assignment.Services;

namespace Assignment.Tests.Integration.Infrastructure
{
    /// <summary>
    /// Uvek vraća isto trajanje, da bi test znao koliko otkucaja thread-u treba do kraja.
    /// Vrednost mora biti u traženom opsegu, kao što bi bila i prava slučajna vrednost.
    /// </summary>
    internal sealed class FixedRandomProvider : IRandomProvider
    {
        private readonly int _value;

        public FixedRandomProvider(int value)
        {
            _value = value;
        }

        public int Next(int minInclusive, int maxExclusive)
        {
            if (_value < minInclusive || _value >= maxExclusive)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minInclusive), $"Fiksna vrednost {_value} nije u opsegu [{minInclusive}, {maxExclusive}).");
            }

            return _value;
        }
    }
}
