using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TemplateMachine.Converters
{
    public class IntToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 1. 处理 bool 类型
            if (value is bool boolValue)
            {
                return boolValue ? Brushes.Green : Brushes.Red;
            }

            // 2. 处理 short 类型
            if (value is short intValue)
            {
                return intValue switch
                {
                    1 => Brushes.Green,
                    2 => Brushes.Red,
                    _ => Brushes.Gray,
                };
            }

            // 3. 兼容 int 类型
            if (value is int regularIntValue)
            {
                return regularIntValue switch
                {
                    1 => Brushes.Green,
                    2 => Brushes.Red,
                    3 => Brushes.Gray,
                    _ => Brushes.Transparent
                };
            }

            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
