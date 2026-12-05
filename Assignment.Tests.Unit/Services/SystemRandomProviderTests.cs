using Assignment.Models;
using Assignment.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Services
{
    [TestClass]
    [TestCategory("Unit")]
    public class SystemRandomProviderTests
    {
        private const int Seed = 12345;
        private const int CallCount = 1000;

        [TestMethod]
        public void SystemRandomProvider_ManyCalls_StaysWithin10And50()
        {
            // Arrange
            // Fiksni seed: isti niz brojeva pri svakom pokretanju.
            var random = new SystemRandomProvider(Seed);
            int min = int.MaxValue;
            int max = int.MinValue;

            // Act
            for (int i = 0; i < CallCount; i++)
            {
                int value = random.Next(LoadersSettings.MinDurationSeconds, LoadersSettings.MaxDurationExclusive);
                min = System.Math.Min(min, value);
                max = System.Math.Max(max, value);
            }

            // Assert
            // Svi brojevi su u opsegu, a 1000 poziva pogađa i obe granice.
            Assert.AreEqual(LoadersSettings.MinDurationSeconds, min);
            Assert.AreEqual(LoadersSettings.MaxDurationSeconds, max);
        }
    }
}
