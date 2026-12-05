using Assignment.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Assignment.Converters
{
    /// <summary>
    /// Boja To-Do stavke po prioritetu: 1 crvena, 2 žuta, 3 zelena.
    /// Za bilo šta drugo (nepoznat prioritet, null, pogrešan tip) vraća providnu boju.
    /// </summary>
    [ValueConversion(typeof(int), typeof(Brush))]
    public class PriorityToBrushConverter : IValueConverter
    {
        public static readonly Brush UnknownPriorityBrush = Brushes.Transparent;

        private static readonly IReadOnlyDictionary<int, Brush> BrushByPriority = new Dictionary<int, Brush>
        {
            { ToDoPriorities.High, Brushes.Red },
            { ToDoPriorities.Medium, Brushes.Yellow },
            { ToDoPriorities.Low, Brushes.Green },
        };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int priority && BrushByPriority.TryGetValue(priority, out Brush brush))
            {
                return brush;
            }

            return UnknownPriorityBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException($"{nameof(PriorityToBrushConverter)} podržava samo konverziju u jednom smeru.");
        }
    }
}
