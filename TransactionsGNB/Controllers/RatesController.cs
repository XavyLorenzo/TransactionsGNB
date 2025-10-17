using Microsoft.AspNetCore.Mvc;

using TransactionsGNB.Services;

namespace TransactionsGNB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatesController : ControllerBase
    {
        private readonly IRateService _rateService;

        public RatesController(IRateService rateService)
        {
            _rateService = rateService;
        }

        // GET: Obtener todas las Rates
        [HttpGet]
        public IActionResult GetAll()
        {
            var rates = _rateService.GetAllRates();
            return Ok(rates);
        }
    }
}