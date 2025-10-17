using System.Collections.Generic;
using TransactionsGNB.Models;

namespace TransactionsGNB.Services
{
    public interface ITransactionService
    {
        List<Transaction> GetAllTransactions();
        List<TransactionEUR> GetTransactionsInEurBySku(string sku);
        decimal? GetTotalEurBySku(string sku);
    }
}