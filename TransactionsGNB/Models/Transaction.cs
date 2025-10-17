using System.Text.Json.Serialization;

namespace TransactionsGNB.Models
{
    public class Transaction
    {
        public string Sku { get; set; } = string.Empty;
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Amount { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
    }
}