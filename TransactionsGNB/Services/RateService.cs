using System.Collections.Generic;
using System.Linq;
using TransactionsGNB.Models;

namespace TransactionsGNB.Services
{
    public class RateService : IRateService
    {
        private readonly List<Rate> _rates;
        public RateService(List<Rate> rates)
        {
            _rates = rates;
        }

        // Encuentra el rate de conversión de una moneda origen a EUR
        public decimal? GetConversionRateToEur(string fromCurrency)
        {
            if (fromCurrency == "EUR") return 1m;
            var visited = new HashSet<string>();
            return FindRate(fromCurrency, "EUR", 1m, visited);
        }

        //Encontrar el rate acumulado
        private decimal? FindRate(string current, string target, decimal acc, HashSet<string> visited)
        {
            if (current == target) return acc;
            visited.Add(current);
            var direct = _rates.FirstOrDefault(r => r.From == current && r.To == target);
            if (direct != null)
                return acc * direct.RateValue;
            foreach (var rate in _rates.Where(r => r.From == current && !visited.Contains(r.To)))
            {
                var result = FindRate(rate.To, target, acc * rate.RateValue, visited);
                if (result != null)
                    return result;
            }
            return null;
        }

        public List<Rate> GetAllRates() => _rates;
    }
}