using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Integration.Infrastructure
{
    /// <summary>Provera samog pomoćnika za čekanje, da greška u njemu ne bi sakrila grešku u testovima koji ga koriste.</summary>
    [TestClass]
    [TestCategory("Integration")]
    public class WaitHelperTests
    {
        [TestMethod]
        public void WaitUntil_WhenConditionBecomesTrue_ReturnsBeforeTimeout()
        {
            // Arrange
            int flag = 0;
            Task.Delay(50).ContinueWith(_ => Interlocked.Exchange(ref flag, 1));
            Stopwatch stopwatch = Stopwatch.StartNew();

            // Act
            WaitHelper.WaitUntil(() => Volatile.Read(ref flag) == 1, TimeSpan.FromSeconds(5), "flag nije postavljen");

            // Assert
            Assert.IsLessThan(TimeSpan.FromSeconds(5), stopwatch.Elapsed);
        }

        [TestMethod]
        public void WaitUntil_WhenTimeoutExpires_ThrowsWithMessage()
        {
            // Arrange
            TimeSpan timeout = TimeSpan.FromMilliseconds(50);

            // Act
            AssertFailedException exception = Assert.ThrowsExactly<AssertFailedException>(
                () => WaitHelper.WaitUntil(() => false, timeout, "uslov nikad nije ispunjen"));

            // Assert
            StringAssert.Contains(exception.Message, "uslov nikad nije ispunjen");
            StringAssert.Contains(exception.Message, "timeout 50 ms");
        }
    }
}
