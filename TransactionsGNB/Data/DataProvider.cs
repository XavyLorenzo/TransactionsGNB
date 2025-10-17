using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TransactionsGNB.Models;
using TransactionsGNB.Services;

namespace TransactionsGNB.Data
{
    public class DataProvider
    {
        private readonly string _ratesPath = "rates.json";
        private readonly string _transactionsPath = "transactions.json";

        public List<Rate> GetRates()
        {
            if (!File.Exists(_ratesPath)) return new List<Rate>();
            var json = File.ReadAllText(_ratesPath);
            var rates = JsonSerializer.Deserialize<List<Rate>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return rates ?? new List<Rate>();
        }

        public List<Transaction> GetTransactions()
        {
            if (!File.Exists(_transactionsPath)) return new List<Transaction>();
            var json = File.ReadAllText(_transactionsPath);
            var txs = JsonSerializer.Deserialize<List<Transaction>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return txs ?? new List<Transaction>();
        }
    }
}