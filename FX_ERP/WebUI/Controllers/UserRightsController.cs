using Microsoft.AspNetCore.Mvc;
using WebUI.Services;
using SimpleBankReceiptApp.Domain.Models;

namespace WebUI.Controllers
{
    public class UserRightsController : Controller
    {
        private readonly UserRightsService _service;

        public UserRightsController(UserRightsService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SearchUsers(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            var result = await _service.SearchUsersAsync(pageNumber, pageSize, searchTerm, sortColumn, sortDirection);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserCompanies(int userId)
        {
            var result = await _service.GetUserCompaniesAsync(userId);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetModuleRights(int ucId, int roleId, int compCode)
        {
            var result = await _service.GetModuleRightsAsync(ucId, roleId, compCode);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserRoleName(int userId, int compCode)
        {
            var result = await _service.GetUserRoleInfoAsync(userId, compCode);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> SaveRights([FromBody] List<UserAccessRight> data)
        {
            if (data == null || !data.Any())
            {
                return Json(new { success = false, message = "No data to save." });
            }

            var success = await _service.SaveRightsAsync(data);
            return Json(new { success = success, message = success ? "Rights saved successfully." : "Failed to save rights." });
        }
    }
}
