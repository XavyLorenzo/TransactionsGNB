using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TransactionsGNB.Models
{
    public class FlexibleStringConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            //Conversion a decimal por si entra un string o un number
            if (reader.TokenType == JsonTokenType.String)
                return reader.GetString();
            if (reader.TokenType == JsonTokenType.Number)
                return reader.GetDecimal().ToString(System.Globalization.CultureInfo.InvariantCulture);
            throw new JsonException($"Unexpected token {reader.TokenType} when parsing a string.");
        }
        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}