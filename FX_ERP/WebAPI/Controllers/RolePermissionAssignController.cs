using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain.RoleAssign;
using WebAPI.Interface;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolePermissionAssignController : ControllerBase
    {
        private readonly IUserRoleRightsRepository _repo;

        public RolePermissionAssignController(IUserRoleRightsRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("GetUserRights")]
        public IActionResult GetUserRights(int roleId, int compCode)
        {
            var data = _repo.GetUserRights(roleId, compCode);
            return Ok(data);
        }

        [HttpPost("SaveRoleRights")]
        public async Task<IActionResult> SaveRoleRights([FromBody] SaveUserRoleRightsRequest request)
        {
            if (request == null || request.rights == null)
                return BadRequest("Invalid request");
            await _repo.SaveUserRoleRightsAsync(
                request.RoleId,
                request.CreatedBy,
                request.rights);

            return Ok(new { message = "Permissions saved successfully" });
        }
    }
}
