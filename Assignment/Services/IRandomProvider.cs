namespace Assignment.Services
{
    /// <summary>
    /// Izvor slučajnih brojeva, izdvojen da bi testovi mogli da zadaju tačne vrednosti.
    /// </summary>
    public interface IRandomProvider
    {
        /// <summary>Vraća broj iz opsega [minInclusive, maxExclusive), kao <see cref="System.Random.Next(int, int)"/>.</summary>
        int Next(int minInclusive, int maxExclusive);
    }
}
