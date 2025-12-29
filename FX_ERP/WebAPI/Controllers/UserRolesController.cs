using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain.Models;
using WebAPI.Interface;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRolesController : ControllerBase
    {
        private readonly IUserRoleRepository _repo;
        public UserRolesController(IUserRoleRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _repo.GetAllAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var role = await _repo.GetByIdAsync(id);
            if (role == null) return NotFound();
            return Ok(role);
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserRole role)
        {
            if (string.IsNullOrWhiteSpace(role.RoleName))
                return BadRequest("RoleName is required");

            var newId = await _repo.CreateAsync(role);
            role.US_RoleId = newId;
            return CreatedAtAction(nameof(Get), new { id = newId }, role);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserRole role)
        {
            if (id != role.US_RoleId) return BadRequest();
            var success = await _repo.UpdateAsync(role);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _repo.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null,
    [FromQuery] string? sortColumn = null,
    [FromQuery] string? sortDirection = null)
        {
            var paged = await _repo.GetPagedAsync(pageNumber, pageSize, search, sortColumn, sortDirection);
            return Ok(paged);
        }



    }
}
