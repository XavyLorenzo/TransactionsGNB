namespace TransactionsGNB.Models
{
    public class TransactionEUR
    {
        public string Sku { get; set; } = string.Empty;
        public decimal? OriginalAmount { get; set; }
        public string OriginalCurrency { get; set; } = string.Empty;
        public decimal? Eur { get; set; }
        public bool ConversionError { get; set; }
    }
}