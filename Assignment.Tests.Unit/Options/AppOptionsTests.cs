using System;
using Assignment.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Options
{
    [TestClass]
    [TestCategory("Unit")]
    public class AppOptionsTests
    {
        [TestMethod]
        [DataRow(new string[0], DisplayName = "bez argumenata")]
        [DataRow(new[] { "--tick-ms=0" }, DisplayName = "nula")]
        [DataRow(new[] { "--tick-ms=-5" }, DisplayName = "negativan broj")]
        [DataRow(new[] { "--tick-ms=abc" }, DisplayName = "nije broj")]
        [DataRow(new[] { "--tick-ms=" }, DisplayName = "prazna vrednost")]
        [DataRow(new[] { "--tick-ms=1.5" }, DisplayName = "decimalni broj")]
        [DataRow(new[] { "--tick-ms=99999999999" }, DisplayName = "prevelik broj")]
        [DataRow(new[] { "--other", "tick-ms=50", "--tick-ms" }, DisplayName = "drugi argumenti")]
        public void Parse_WhenTickMsMissingOrInvalid_UsesDefaultInterval(string[] args)
        {
            // Arrange & Act
            AppOptions options = AppOptions.Parse(args);

            // Assert
            Assert.AreEqual(LoadersSettings.TickInterval, options.TickInterval);
        }

        [TestMethod]
        [DataRow(new[] { "--tick-ms=100" }, 100, DisplayName = "jedini argument")]
        [DataRow(new[] { "--other", "--tick-ms=20" }, 20, DisplayName = "posle drugog argumenta")]
        [DataRow(new[] { "--TICK-MS=1" }, 1, DisplayName = "velika slova")]
        public void Parse_WhenTickMsValid_UsesGivenInterval(string[] args, int expectedMilliseconds)
        {
            // Arrange & Act
            AppOptions options = AppOptions.Parse(args);

            // Assert
            Assert.AreEqual(TimeSpan.FromMilliseconds(expectedMilliseconds), options.TickInterval);
        }

        [TestMethod]
        public void Parse_WhenArgsNull_UsesDefaultInterval()
        {
            // Arrange & Act
            AppOptions options = AppOptions.Parse(null);

            // Assert
            Assert.AreSame(AppOptions.Default, options);
            Assert.AreEqual(TimeSpan.FromSeconds(1), options.TickInterval);
        }
    }
}
