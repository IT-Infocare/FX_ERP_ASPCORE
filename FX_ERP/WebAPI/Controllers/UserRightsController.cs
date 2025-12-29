using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain.Interfaces;
using SimpleBankReceiptApp.Domain.Models;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRightsController : ControllerBase
    {
        private readonly IUserRightsRepository _repository;

        public UserRightsController(IUserRightsRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("users")]
        public async Task<ActionResult<PagedResult<UserPopupSearchResult>>> SearchUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortColumn = null,
            [FromQuery] string? sortDirection = null)
        {
            try
            {
                var result = await _repository.SearchUsersForRightsAsync(pageNumber, pageSize, searchTerm, sortColumn, sortDirection);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("companies/{userId}")]
        public async Task<ActionResult<IEnumerable<UserCompanyDto>>> GetUserCompanies(int userId)
        {
            try
            {
                var result = await _repository.GetUserCompaniesAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("grid")]
        public async Task<ActionResult<IEnumerable<RightsGridRow>>> GetModuleRights([FromQuery] int ucId, [FromQuery] int roleId, [FromQuery] int compCode)
        {
            try
            {
                var result = await _repository.GetModuleRightsAsync(ucId, roleId, compCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("rolename")]
        public async Task<ActionResult<UserRoleInfo>> GetRoleName([FromQuery] int userId, [FromQuery] int compCode)
        {
            try
            {
                var result = await _repository.GetUserRoleInfoAsync(userId, compCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("save")]
        public async Task<ActionResult> SaveRights([FromBody] List<UserAccessRight> rights)
        {
            try
            {
                if (rights == null || !rights.Any())
                    return BadRequest("No rights data provided");

                await _repository.SaveUserAccessRightsAsync(rights);
                return Ok(new { success = true, message = "Rights saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
