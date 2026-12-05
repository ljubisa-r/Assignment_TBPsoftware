using System;
using System.Globalization;
using System.Windows.Media;
using Assignment.Converters;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class PriorityToBrushConverterTests
    {
        private static object Convert(object value)
        {
            return new PriorityToBrushConverter().Convert(value, typeof(Brush), null, CultureInfo.InvariantCulture);
        }

        private static Color ColorByName(string name)
        {
            return (Color)ColorConverter.ConvertFromString(name);
        }

        [TestMethod]
        [DataRow(1, "Red")]
        [DataRow(2, "Yellow")]
        [DataRow(3, "Green")]
        public void Convert_ForPriority_ReturnsExpectedColor(int priority, string expectedColorName)
        {
            // Arrange
            Color expected = ColorByName(expectedColorName);

            // Act
            object result = Convert(priority);

            // Assert
            var brush = result as SolidColorBrush;
            Assert.IsNotNull(brush);
            Assert.AreEqual(expected, brush.Color);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(4)]
        [DataRow(null)]
        [DataRow("1")]
        public void Convert_ForUnknownPriority_ReturnsTransparent(object value)
        {
            // Act
            object result = Convert(value);

            // Assert
            var brush = result as SolidColorBrush;
            Assert.IsNotNull(brush);
            Assert.AreEqual(Colors.Transparent, brush.Color);
        }

        [TestMethod]
        public void ConvertBack_Throws()
        {
            // Arrange
            var converter = new PriorityToBrushConverter();

            // Act + Assert
            Assert.ThrowsExactly<NotSupportedException>(
                () => converter.ConvertBack(Brushes.Red, typeof(int), null, CultureInfo.InvariantCulture));
        }
    }
}
