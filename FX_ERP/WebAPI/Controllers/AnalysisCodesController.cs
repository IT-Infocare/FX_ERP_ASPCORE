using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisCodesController : ControllerBase
    {
        private readonly BankReceiptRepository _repository;

        public AnalysisCodesController(BankReceiptRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int compCode = 161)
        {
            var codes = await _repository.GetAnalysisCodesAsync(compCode);
            return Ok(codes);
        }
    }
}
