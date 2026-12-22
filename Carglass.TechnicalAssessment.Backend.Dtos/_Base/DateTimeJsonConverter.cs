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
    /// <summary>
    /// The date and time format string.
    /// </summary>
    public const string Format = "yyyy-MM-dd HH:mm:ss";

    /// <summary>
    /// Reads a JSON date string and converts it to a <see cref="T:System.DateTime"/>.
    /// </summary>
    /// <param name="reader">The reader from which to read the date.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">The serializer options used by the converter.</param>
    /// <returns>The date parsed from the JSON string.</returns>
    /// <exception cref="JsonException">The JSON date string does not match the configured format or a supported round-trip format.</exception>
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

    /// <summary>
    /// Writes a DateTime value as a JSON string using the configured format and invariant culture.
    /// </summary>
    /// <param name="writer">The UTF-8 JSON writer.</param>
    /// <param name="value">The DateTime value to write.</param>
    /// <param name="options">The options controlling JSON serialization.</param>
    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}
