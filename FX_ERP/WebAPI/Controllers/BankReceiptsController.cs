using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain;
using SimpleBankReceiptApp.Domain.Models;
using SimpleBankReceiptApp.Domain.Accounts;
using WebAPI.Data;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankReceiptsController : ControllerBase
    {
        private readonly BankReceiptRepository _repository;

        public BankReceiptsController(BankReceiptRepository repository)
        {
            _repository = repository;
        }
        // GET: api/BankReceipts/paged
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] GridParams gridParams)
        {
            var result = await _repository.GetPagedAsync(gridParams);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] GridParams gridParams)
        {
            var results = await _repository.SearchHeadsAsync(
                gridParams.SearchTerm,
                gridParams.PageNumber,
                gridParams.PageSize
            );

            return Ok(results);
        }
        [HttpGet("searchBR")]
        public async Task<IActionResult> SearchBankReceipt([FromQuery] GridParams gridParams)
        {
            var results = await _repository.SearchHeadsAsync(
                gridParams.SearchTerm,
                gridParams.PageNumber,
                gridParams.PageSize
            );

            return Ok(results);
        }
        // GET: api/BankReceipts/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var head = await _repository.GetHeadByIdAsync(id);
            if (head == null)
                return NotFound();
            var details = (await _repository.GetDetailsByHeadIdAsync(id))
                    .Select(d => new {
                        TDT_CH_CODE = d.ChCode,
                        TDT_NARRATION = d.Narration,
                        TDT_DR_AMOUNT = d.DrAmount,
                        TDT_CR_AMOUNT = d.CrAmount,
                        TDT_AM_ID = d.AmId
                    });
            // var details = await _repository.GetDetailsByHeadIdAsync(id);

            return Ok(new { Head = head, Details = details });
        }

        // POST: api/BankReceipts
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BankReceiptViewModel request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { success = false, message = "Invalid request data" });

                var headId = await _repository.CreateTransactionAsync(request.Head, request.Details);
                return Ok(new { Success = true, Id = headId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // PUT: api/BankReceipts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateBankReceiptRequest request)
        {
            try
            {
                request.Head.Id = id;
                await _repository.UpdateTransactionAsync(request.Head, request.Details);
                return Ok(new { Success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // POST: api/BankReceipts/5/confirm
        [HttpPost("{id}/confirm")]
        public async Task<IActionResult> Confirm(int id)
        {
            try
            {
                await _repository.ConfirmAsync(id);
                return Ok(new { Success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }
    }

    public class CreateBankReceiptRequest
    {
        public BankReceiptHead Head { get; set; } = new();
        public List<BankReceiptDetail> Details { get; set; } = new();
    }
}
