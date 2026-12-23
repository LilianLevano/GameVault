using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GameVault.Api.Data
{
    /// <summary>
    /// Marks every date read from the database as UTC, so the JSON always ends with "Z"
    /// </summary>
    public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        date => date,
        date => DateTime.SpecifyKind(date, DateTimeKind.Utc));
}
