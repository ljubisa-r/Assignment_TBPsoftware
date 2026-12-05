using System.Collections.Generic;
using Assignment.Services;

namespace Assignment.Tests.Unit.Fakes
{
    /// <summary>
    /// Vraća unapred zadate vrednosti redom (ukrug) i pamti opseg sa kojim je pozvan.
    /// </summary>
    public sealed class FakeRandomProvider : IRandomProvider
    {
        private readonly int[] _values;
        private int _index;

        public FakeRandomProvider(params int[] values)
        {
            _values = values;
        }

        public List<int> RequestedMinimums { get; } = new List<int>();

        public List<int> RequestedMaximums { get; } = new List<int>();

        public int Next(int minInclusive, int maxExclusive)
        {
            RequestedMinimums.Add(minInclusive);
            RequestedMaximums.Add(maxExclusive);

            int value = _values[_index % _values.Length];
            _index++;
            return value;
        }
    }
}
