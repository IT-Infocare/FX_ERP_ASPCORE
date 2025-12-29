using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly BankReceiptRepository _repository;

        public AccountsController(BankReceiptRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Accounts
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string acType = "0", [FromQuery] int compCode = 161)
        {
            var accounts = await _repository.GetAccountsAsync(acType, compCode);
            return Ok(accounts);
        }

        [HttpGet("grid")]
        public async Task<IActionResult> GetAllGridAccountCodes([FromQuery] int compCode = 161)
        {
            var accounts = await _repository.GetGridAccountsAsync(compCode);
            return Ok(accounts);
        }
    }
}
