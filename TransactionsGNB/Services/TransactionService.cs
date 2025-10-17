using System.Collections.Generic;
using System.Linq;
using TransactionsGNB.Models;

namespace TransactionsGNB.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly List<Transaction> _transactions;
        private readonly IRateService _rateService;

        public TransactionService(List<Transaction> transactions, IRateService rateService)
        {
            _transactions = transactions;
            _rateService = rateService;
        }

        public List<Transaction> GetAllTransactions() => _transactions;

        public IRateService GetRateService() => _rateService;

        public List<TransactionEUR> GetTransactionsInEurBySku(string sku)
        {
            var txs = _transactions.Where(t => t.Sku == sku).ToList();
            var result = new List<TransactionEUR>();
            foreach (var tx in txs)
            {
                decimal amount;
                bool parseOk = decimal.TryParse(tx.Amount, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out amount);
                if (!parseOk)
                {
                    result.Add(new TransactionEUR
                    {
                        Sku = tx.Sku,
                        OriginalAmount = null,
                        OriginalCurrency = tx.Currency,
                        Eur = null,
                        ConversionError = true
                    });
                    continue;
                }
                var rate = _rateService.GetConversionRateToEur(tx.Currency);
                if (rate == null)
                {
                    result.Add(new TransactionEUR
                    {
                        Sku = tx.Sku,
                        OriginalAmount = amount,
                        OriginalCurrency = tx.Currency,
                        Eur = null,
                        ConversionError = true
                    });
                    continue;
                }
                var eur = Math.Round(amount * rate.Value, 2, MidpointRounding.ToEven);
                result.Add(new TransactionEUR
                {
                    Sku = tx.Sku,
                    OriginalAmount = amount,
                    OriginalCurrency = tx.Currency,
                    Eur = eur,
                    ConversionError = false
                });
            }
            return result;
        }

        public decimal? GetTotalEurBySku(string sku)
        {
            var txs = GetTransactionsInEurBySku(sku);
            if (!txs.Any(t => t.Eur.HasValue)) return null;
            var total = txs.Where(t => t.Eur.HasValue).Sum(t => t.Eur.Value);
            return Math.Round(total, 2, MidpointRounding.ToEven);
        }
    }
}