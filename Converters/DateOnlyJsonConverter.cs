using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;

namespace Panjab_HCB.Converters
{
    public class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        private const string DateFormat = "dd/MM/yyyy";

        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();
            if (string.IsNullOrWhiteSpace(dateString))
            {
                throw new JsonException("Date value cannot be null or empty");
            }

            // Try multiple formats for flexibility
            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
            
            if (DateOnly.TryParseExact(dateString, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }

            throw new JsonException($"Unable to parse '{dateString}' as a date. Expected format: dd/MM/yyyy");
        }

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }
    }

    public class NullableDateOnlyJsonConverter : JsonConverter<DateOnly?>
    {
        private const string DateFormat = "dd/MM/yyyy";

        public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();
            if (string.IsNullOrWhiteSpace(dateString))
            {
                return null;
            }

            // Try multiple formats for flexibility
            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
            
            if (DateOnly.TryParseExact(dateString, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }

            throw new JsonException($"Unable to parse '{dateString}' as a date. Expected format: dd/MM/yyyy");
        }

        public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                writer.WriteStringValue(value.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }

    public class DateTimeJsonConverter : JsonConverter<DateTime>
    {
        private const string DateTimeFormat = "dd/MM/yyyy HH:mm:ss";
        private const string DateFormat = "dd/MM/yyyy";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();
            if (string.IsNullOrWhiteSpace(dateString))
            {
                throw new JsonException("DateTime value cannot be null or empty");
            }

            // Try multiple formats for flexibility
            string[] formats = { 
                "dd/MM/yyyy HH:mm:ss", 
                "dd/MM/yyyy", 
                "dd-MM-yyyy HH:mm:ss",
                "dd-MM-yyyy",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-dd",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss.fffZ"
            };
            
            if (DateTime.TryParseExact(dateString, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
            {
                return dateTime;
            }

            throw new JsonException($"Unable to parse '{dateString}' as a DateTime. Expected format: dd/MM/yyyy or dd/MM/yyyy HH:mm:ss");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            // If time component is midnight, only write date
            if (value.TimeOfDay == TimeSpan.Zero)
            {
                writer.WriteStringValue(value.ToString(DateFormat, CultureInfo.InvariantCulture));
            }
            else
            {
                writer.WriteStringValue(value.ToString(DateTimeFormat, CultureInfo.InvariantCulture));
            }
        }
    }

    public class NullableDateTimeJsonConverter : JsonConverter<DateTime?>
    {
        private const string DateTimeFormat = "dd/MM/yyyy HH:mm:ss";
        private const string DateFormat = "dd/MM/yyyy";

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();
            if (string.IsNullOrWhiteSpace(dateString))
            {
                return null;
            }

            // Try multiple formats for flexibility
            string[] formats = { 
                "dd/MM/yyyy HH:mm:ss", 
                "dd/MM/yyyy", 
                "dd-MM-yyyy HH:mm:ss",
                "dd-MM-yyyy",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-dd",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss.fffZ"
            };
            
            if (DateTime.TryParseExact(dateString, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
            {
                return dateTime;
            }

            throw new JsonException($"Unable to parse '{dateString}' as a DateTime. Expected format: dd/MM/yyyy or dd/MM/yyyy HH:mm:ss");
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                // If time component is midnight, only write date
                if (value.Value.TimeOfDay == TimeSpan.Zero)
                {
                    writer.WriteStringValue(value.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
                }
                else
                {
                    writer.WriteStringValue(value.Value.ToString(DateTimeFormat, CultureInfo.InvariantCulture));
                }
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }
}
