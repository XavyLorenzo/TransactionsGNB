using System.Text.Json.Serialization;

namespace TransactionsGNB.Models
{
    public class Rate
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        [JsonPropertyName("rate")]
        [JsonConverter(typeof(FlexibleDecimalConverter))]
        public decimal RateValue { get; set; }
    }
}