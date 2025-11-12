using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace SongForge.Converters
{
    /// <summary>
    /// Конвертер для чередования цвета фона
    /// </summary>
    public static class AlternationIndexToBackgroundConverter
    {
        public static class Converter
        {
            public static IValueConverter Instance { get; } = new InnerConverter();

            private class InnerConverter : IValueConverter
            {
                public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
                {
                    if (value is int index)
                    {
                        return index % 2 == 0 ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B3E4F1")) : Brushes.Transparent;
                    }
                    return Brushes.Transparent;
                }

                public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
                {
                    throw new NotImplementedException();
                }
            }
        }
    }
}
