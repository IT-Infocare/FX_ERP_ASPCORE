using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain.RoleAssign;
using System.Net.Http;

namespace WebUI.Controllers
{
    public class RolePermissionController : Controller
    {
        private readonly HttpClient _httpClient;

        public RolePermissionController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("BankApiClient");
        }

        public IActionResult RoleBasedFormAccess(int roleId, string roleName)
        {
            ViewBag.RoleId = roleId;
            ViewBag.RoleName = roleName;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetUserRights(int roleId, int compCode)
        {
            var apiUrl = $"RolePermissionAssign/GetUserRights?roleId={roleId}&compCode={compCode}";

            var response = await _httpClient.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
                return BadRequest("API call failed");

            var data = await response.Content.ReadFromJsonAsync<object>();

            return Json(data);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Save()
        {
            var apiUrl = "RolePermissionAssign/SaveRoleRights";

            // Read the raw JSON from the request body
            using var reader = new StreamReader(Request.Body);
            var json = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(json))
            {
                return BadRequest("Empty payload");
            }

            // Forward the raw JSON to the API
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return BadRequest($"API Error: {errorContent}");
            }

            return Ok(new { message = "Permissions saved successfully" });
        }

    }
}
