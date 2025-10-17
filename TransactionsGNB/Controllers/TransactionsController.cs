using Microsoft.AspNetCore.Mvc;

using TransactionsGNB.Services;

namespace TransactionsGNB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        // GET: Obtener todas las transacciones
        [HttpGet]
        public IActionResult GetAll()
        {
            var txs = _transactionService.GetAllTransactions();
            return Ok(txs);
        }

        // GET: api/transactions/{sku} obtener transacciones por codigo SKU
        [HttpGet("{sku}")]
        public IActionResult GetBySku(string sku)
        {
            var txsEur = _transactionService.GetTransactionsInEurBySku(sku);
            if (txsEur == null || txsEur.Count == 0)
                return NotFound(new { message = $"No transactions found for SKU '{sku}'" });
            var total = _transactionService.GetTotalEurBySku(sku);
            return Ok(new
            {
                sku,
                transactions = txsEur,
                totalEur = total
            });
        }
    }
}