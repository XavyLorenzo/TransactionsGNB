using System.Collections.Generic;
using TransactionsGNB.Models;

namespace TransactionsGNB.Services
{
    public interface IRateService
    {
        decimal? GetConversionRateToEur(string fromCurrency);
        List<Rate> GetAllRates();
    }
}