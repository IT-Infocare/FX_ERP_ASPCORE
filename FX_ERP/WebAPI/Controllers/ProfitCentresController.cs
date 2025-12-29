using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfitCentresController : ControllerBase
    {
        private readonly BankReceiptRepository _repository;

        public ProfitCentresController(BankReceiptRepository repository)
        {
            _repository = repository;
        }

        // GET: api/ProfitCentres?compCode=161
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int compCode = 161)
        {
            var profitCentres = await _repository.GetProfitCentresAsync(compCode);
            return Ok(profitCentres);
        }
    }
}
