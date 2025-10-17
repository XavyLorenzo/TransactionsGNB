using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TransactionsGNB.Models
{
    public class FlexibleDecimalConverter : JsonConverter<decimal>
    {
        public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            //control de decimales por si entra un string o un number
            if (reader.TokenType == JsonTokenType.String)
            {
                var str = reader.GetString();
                if (decimal.TryParse(str, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var value))
                    return value;
                throw new JsonException($"Cannot convert '{str}' to decimal.");
            }
            if (reader.TokenType == JsonTokenType.Number)
                return reader.GetDecimal();
            throw new JsonException($"Unexpected token {reader.TokenType} when parsing a decimal.");
        }
        public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }
}