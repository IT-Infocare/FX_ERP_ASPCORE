using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class UserRolesUiController : Controller
    {
        //private readonly string _apiBaseUrl;
        private readonly string _apiBaseUrl = "https://localhost:7039/api"; // Update with your API URL

        public UserRolesUiController(IConfiguration configuration)
        {
            //_apiBaseUrl = configuration.GetValue<string>("BankApiClient");
        }// GET: /UserRolesUi
        public IActionResult UserRole()
        {
            ViewBag.ApiBaseUrl = _apiBaseUrl;
            return View();
        }
    }
}
