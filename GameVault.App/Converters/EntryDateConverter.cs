using System.Globalization;

namespace GameVault.App.Converters
{
    /// <summary>
    /// Shows when a progress entry was written: "Vandaag, 16:42", "Gisteren, 21:10" or "12 dec, 20:35".
    /// </summary>
    public class EntryDateConverter : IValueConverter
    {
        private static readonly CultureInfo Dutch = CultureInfo.GetCultureInfo("nl-BE");

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is not DateTime date)
            {
                return string.Empty;
            }

            var local = date.ToLocalTime();
            var time = local.ToString("HH:mm", Dutch);

            if(local.Date == DateTime.Today)
            {
                return $"Vandaag, {time}";
            }

            if (local.Date == DateTime.Today.AddDays(-1))
            {
                return $"Gisteren, {time}";
            }

            if (local.Year == DateTime.Today.Year)
            {
                return $"{local.ToString("d MMM", Dutch)}, {time}";
            }

            return $"{local.ToString("d MMM yyyy", Dutch)}, {time}";
        }

        // Only used to show a date, never to read one
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}