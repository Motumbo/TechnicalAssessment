using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Carglass.TechnicalAssessment.Backend.Dtos._Base;

/// <summary>
/// Serializa fechas con el formato "yyyy-MM-dd HH:mm:ss" del contrato de la API.
/// Al leer acepta también ISO 8601 ("2019-01-09T14:26:17").
/// </summary>
public class DateTimeJsonConverter : JsonConverter<DateTime>
{
    public const string Format = "yyyy-MM-dd HH:mm:ss";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();

        if (DateTime.TryParseExact(value, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
        {
            return exact;
        }

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var iso))
        {
            return iso;
        }

        throw new JsonException($"La fecha '{value}' no tiene el formato esperado '{Format}'.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}
