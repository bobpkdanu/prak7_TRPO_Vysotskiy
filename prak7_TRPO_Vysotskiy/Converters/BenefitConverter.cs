using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace prak7_TRPO_Vysotskiy.Converters
{
    public class BenefitConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (value == null)
                return "";

            double result = System.Convert.ToDouble(value);

            return (result * 100).ToString("0.##", culture);
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (value == null ||
                string.IsNullOrWhiteSpace(value.ToString()))
                return null;

            if (double.TryParse(
                value.ToString(),
                NumberStyles.Any,
                culture,
                out double result))
            {
                return result / 100;
            }

            return Binding.DoNothing;
        }
    }
}
