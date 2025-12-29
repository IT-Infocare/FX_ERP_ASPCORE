using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain.Models;
using SimpleBankReceiptApp.Domain.ViewModels;
using WebUI.Services;

namespace WebUI.Controllers
{
    public class UserManagementController : Controller
    {
        private readonly UserManagementService _userService;

        public UserManagementController(UserManagementService userService)
        {
            _userService = userService;
        }

        // GET: UserManagement/Users
        public async Task<IActionResult> Users(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            try
            {
                var result = await _userService.GetPagedUsersAsync(pageNumber, pageSize, searchTerm, sortColumn, sortDirection);
                ViewBag.SearchTerm = searchTerm;
                ViewBag.SortColumn = sortColumn;
                ViewBag.SortDirection = sortDirection;
                return View(result);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading users: {ex.Message}";
                return View(new PagedResult<UserViewModel> { Data = new List<UserViewModel>() });
            }
        }

        // GET: UserManagement/CreateUser
        public async Task<IActionResult> CreateUser()
        {
            try
            {
                var viewModel = new UserFormViewModel
                {
                    Roles = await _userService.GetAllRolesAsync(),
                    Employees = await _userService.GetAllEmployeesAsync(),
                    UserCompanies = await _userService.GetAllCompaniesAsync()
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading form: {ex.Message}";
                return RedirectToAction(nameof(Users));
            }
        }

        // POST: UserManagement/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(UserFormViewModel model)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    var errors = string.Join(" | ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));
                    TempData["Error"] = $"Validation failed: {errors}";

                    model.Roles = await _userService.GetAllRolesAsync();
                    model.Employees = await _userService.GetAllEmployeesAsync();
                    if (model.UserCompanies == null || !model.UserCompanies.Any())
                    {
                        model.UserCompanies = await _userService.GetAllCompaniesAsync();
                    }
                    return View(model);
                }

                var user = new UserMaster
                {
                    UU_ID = model.UU_ID,
                    UU_NAME = model.UU_NAME,
                    UU_PASSWORD = model.UU_PASSWORD,
                    UU_UR_ID = model.UU_UR_ID,
                    UU_EM_ID = model.UU_EM_ID,
                    Employee = new Employee { EM_EMP_NAME_ENG = model.EM_EMP_NAME_ENG },
                    CREATED_BY = User.Identity?.Name ?? "System",
                    IS_DELETED = false,
                    UserCompanies = (model.UserCompanies ?? new List<UserCompanyViewModel>())
                        .Where(uc => uc.IsSelected)
                        .Select(uc => new UserCompany
                        {
                            COMP_CODE = uc.COMP_CODE,
                            UC_UR_ID = uc.SelectedRoleId
                        }).ToList()
                };

                var result = await _userService.CreateUserAsync(user);
                if (result)
                {
                    TempData["Success"] = "User created successfully";
                    return RedirectToAction(nameof(Users));
                }

                TempData["Error"] = "Failed to create user";
                model.Roles = await _userService.GetAllRolesAsync();
                model.Employees = await _userService.GetAllEmployeesAsync();
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating user: {ex.Message}";
                model.Roles = await _userService.GetAllRolesAsync();
                model.Employees = await _userService.GetAllEmployeesAsync();
                if (model.UserCompanies == null || !model.UserCompanies.Any())
                {
                    model.UserCompanies = await _userService.GetAllCompaniesAsync();
                }
                return View(model);
            }
        }

        // GET: UserManagement/EditUser/5
        public async Task<IActionResult> EditUser(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id) ?? throw new Exception("User not found");
                var allCompanies = await _userService.GetAllCompaniesAsync();

                // Map user companies
                foreach (var company in allCompanies)
                {
                    var userComp = user.UserCompanies?.FirstOrDefault(uc => uc.COMP_CODE == company.COMP_CODE);
                    if (userComp != null)
                    {
                        company.IsSelected = true;
                        company.SelectedRoleId = userComp.UC_UR_ID;
                    }
                }
                
                var viewModel = new UserFormViewModel
                {
                    UU_ID = user.UU_ID,
                    UU_NAME = user.UU_NAME,
                    UU_PASSWORD = user.UU_PASSWORD,
                    UU_EM_ID = user.UU_EM_ID,
                    UU_UR_ID = user.UU_UR_ID,
                    EM_EMP_NAME_ENG = user.Employee?.EM_EMP_NAME_ENG ?? string.Empty,
                    Roles = await _userService.GetAllRolesAsync(),
                    Employees = await _userService.GetAllEmployeesAsync(),
                    UserCompanies = allCompanies
                };

                return View("CreateUser", viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading user: {ex.Message}";
                return RedirectToAction(nameof(Users));
            }
        }

        // POST: UserManagement/EditUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(int id, UserFormViewModel model)
        {
            try
            {
                if (id != model.UU_ID)
                {
                    TempData["Error"] = "Invalid user ID";
                    return RedirectToAction(nameof(Users));
                }

                if (!ModelState.IsValid)
                {
                    var errors = string.Join(" | ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));
                    TempData["Error"] = $"Validation failed: {errors}";

                    model.Roles = await _userService.GetAllRolesAsync();
                    model.Employees = await _userService.GetAllEmployeesAsync();
                    if (model.UserCompanies == null || !model.UserCompanies.Any())
                    {
                        model.UserCompanies = await _userService.GetAllCompaniesAsync();
                    }
                    return View("CreateUser", model);
                }

                var existingUser = await _userService.GetUserByIdAsync(id) ?? throw new Exception("User not found");

                var user = new UserMaster
                {
                    UU_ID = model.UU_ID,
                    UU_NAME = model.UU_NAME,
                    UU_PASSWORD = string.IsNullOrWhiteSpace(model.UU_PASSWORD) ? existingUser.UU_PASSWORD : model.UU_PASSWORD,
                    UU_EM_ID = model.UU_EM_ID, // Added this line
                    UU_UR_ID = model.UU_UR_ID,
                    Employee = new Employee { EM_EMP_NAME_ENG = model.EM_EMP_NAME_ENG }, // Added this line
                    LAST_EDITED_BY = 1, // TODO: Get from identity
                    UserCompanies = (model.UserCompanies ?? new List<UserCompanyViewModel>())
                        .Where(uc => uc.IsSelected)
                        .Select(uc => new UserCompany
                        {
                            UC_UU_ID = model.UU_ID,
                            COMP_CODE = uc.COMP_CODE,
                            UC_UR_ID = uc.SelectedRoleId
                        }).ToList()
                };

                var result = await _userService.UpdateUserAsync(user);
                if (result)
                {
                    TempData["Success"] = "User updated successfully";
                    return RedirectToAction(nameof(Users));
                }

                TempData["Error"] = "Failed to update user";
                model.Roles = await _userService.GetAllRolesAsync();
                model.Employees = await _userService.GetAllEmployeesAsync();
                if (model.UserCompanies == null || !model.UserCompanies.Any())
                {
                    model.UserCompanies = await _userService.GetAllCompaniesAsync();
                }
                return View("CreateUser", model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating user: {ex.Message}";
                model.Roles = await _userService.GetAllRolesAsync();
                model.Employees = await _userService.GetAllEmployeesAsync();
                if (model.UserCompanies == null || !model.UserCompanies.Any())
                {
                    model.UserCompanies = await _userService.GetAllCompaniesAsync();
                }
                return View("CreateUser", model);
            }
        }

        // POST: UserManagement/DeleteUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(id);
                if (result)
                {
                    TempData["Success"] = "User deleted successfully";
                }
                else
                {
                    TempData["Error"] = "Failed to delete user";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting user: {ex.Message}";
            }

            return RedirectToAction(nameof(Users));
        }
        // GET: UserManagement/Action
        public IActionResult Action(int userId, int roleId)
        {
            ViewBag.UserId = userId;
            ViewBag.RoleId = roleId;
            return View();
        }
    }
}
