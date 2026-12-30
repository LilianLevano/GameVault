using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace GameVault.App.Converters
{
    /// <summary>
    /// Show a UTC date of the API as a short Dutch date in the time zoner of the phone
    /// </summary>
    public class ShortDateConverter : IValueConverter
    {
        private static readonly CultureInfo Dutch = CultureInfo.GetCultureInfo("nl-BE");

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is DateTime date)
            {
                return date.ToLocalTime().ToString("d MMM yyyy", Dutch);
              
            }

            return string.Empty;
        }
        
        // Only used to show a date, never to read one
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
    }
}
