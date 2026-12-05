using System;

namespace Assignment.Services
{
    /// <summary>
    /// <see cref="IRandomProvider"/> nad jednom instancom <see cref="Random"/>.
    /// <see cref="Random"/> nije thread-safe, pa je pristup zaključan.
    /// </summary>
    public class SystemRandomProvider : IRandomProvider
    {
        private readonly object _sync = new object();
        private readonly Random _random;

        public SystemRandomProvider()
            : this(new Random())
        {
        }

        public SystemRandomProvider(int seed)
            : this(new Random(seed))
        {
        }

        private SystemRandomProvider(Random random)
        {
            _random = random;
        }

        public int Next(int minInclusive, int maxExclusive)
        {
            lock (_sync)
            {
                return _random.Next(minInclusive, maxExclusive);
            }
        }
    }
}
