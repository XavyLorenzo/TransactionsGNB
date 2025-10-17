using Microsoft.Extensions.DependencyInjection;
using TransactionsGNB.Data;
using TransactionsGNB.Services;

namespace TransactionsGNB
{
    public static class DependencyInjection
    {
        public static void AddTransServices(this IServiceCollection services)
        {
            services.AddSingleton<DataProvider>();
            services.AddSingleton<IRateService>(provider =>
            {
                var data = provider.GetRequiredService<DataProvider>();
                return new RateService(data.GetRates());
            });
            services.AddSingleton<ITransactionService>(provider =>
            {
                var data = provider.GetRequiredService<DataProvider>();
                var rateService = provider.GetRequiredService<IRateService>();
                return new TransactionService(data.GetTransactions(), rateService);
            });
        }
    }
}