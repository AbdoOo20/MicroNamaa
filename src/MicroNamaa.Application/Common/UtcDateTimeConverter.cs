using System.Globalization;

using System.Text.Json;

using System.Text.Json.Serialization;

namespace MicroNamaa.Application.Common;

/// <summary>
/// Every date is stored in UTC, but SQL Server gives it back without a time zone. This writes it with "Z" so the frontend
/// converts it to the user's time, and reads a date without a zone as UTC.
/// </summary>
public sealed class UtcDateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetDateTime();

        return value.Kind switch
        {
            DateTimeKind.Local => value.ToUniversalTime(),

            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),

            _ => value
        };
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        var utc = value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        writer.WriteStringValue(utc.ToString("yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'", CultureInfo.InvariantCulture));
    }
}
