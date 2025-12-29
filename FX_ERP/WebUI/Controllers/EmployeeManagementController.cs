using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain.Models;
using SimpleBankReceiptApp.Domain.ViewModels;
using WebUI.Services;

namespace WebUI.Controllers
{
    public class EmployeeManagementController : Controller
    {
        private readonly UserManagementService _userService;

        public EmployeeManagementController(UserManagementService userService)
        {
            _userService = userService;
        }

        // GET: EmployeeManagement
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            try
            {
                var result = await _userService.GetPagedEmployeesAsync(pageNumber, pageSize, searchTerm, sortColumn, sortDirection);
                ViewBag.SearchTerm = searchTerm;
                ViewBag.SortColumn = sortColumn;
                ViewBag.SortDirection = sortDirection;
                return View(result);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading employees: {ex.Message}";
                return View(new PagedResult<EmployeeViewModel>());
            }
        }

        // GET: EmployeeManagement/Create
        public IActionResult Create()
        {
            return View(new EmployeeViewModel());
        }

        // POST: EmployeeManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var employee = new Employee
                {
                    EM_EMP_NAME_ENG = model.EM_EMP_NAME_ENG,
                    EM_EMP_NAME_ARB = model.EM_EMP_NAME_ARB,
                    CREATED_BY = 1, // TODO: Get from identity if available
                    IS_DELETED = 0
                };

                var result = await _userService.CreateEmployeeAsync(employee);
                if (result)
                {
                    TempData["Success"] = "Employee created successfully";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to create employee";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating employee: {ex.Message}";
                return View(model);
            }
        }

        // GET: EmployeeManagement/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var employee = await _userService.GetEmployeeByIdAsync(id);
                if (employee == null)
                {
                    TempData["Error"] = "Employee not found";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = new EmployeeViewModel
                {
                    EM_ID = employee.EM_ID,
                    EM_EMP_NAME_ENG = employee.EM_EMP_NAME_ENG,
                    EM_EMP_NAME_ARB = employee.EM_EMP_NAME_ARB,
                    CREATED_BY = employee.CREATED_BY,
                    IS_DELETED = employee.IS_DELETED,
                    CREATED_ON = employee.CREATED_ON,
                    EM_UU_ID = employee.EM_UU_ID
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading employee: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: EmployeeManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeViewModel model)
        {
            int id = model.EM_ID;
            try
            {
                if (id != model.EM_ID)
                {
                    TempData["Error"] = "Invalid ID";
                    return RedirectToAction(nameof(Index));
                }

                if (!ModelState.IsValid)
                {
                    return View(model);
                }
                var employee = await _userService.GetEmployeeByIdAsync(id);
                if (employee == null)
                {
                    TempData["Error"] = "Employee not found";
                    return RedirectToAction(nameof(Index));
                }
                employee.EM_EMP_NAME_ENG = model.EM_EMP_NAME_ENG;
                employee.EM_EMP_NAME_ARB = model.EM_EMP_NAME_ARB;
                employee.EM_UU_ID = model.EM_UU_ID;
                employee.EM_ID = model.EM_ID;
                //var employee = new Employee
                //{
                //    EM_ID = model.EM_ID,
                //    EM_EMP_NAME_ENG = model.EM_EMP_NAME_ENG,
                //    EM_EMP_NAME_ARB = model.EM_EMP_NAME_ARB,
                //    EM_UU_ID = model.EM_UU_ID
                //};

                var result = await _userService.UpdateEmployeeAsync(employee);
                if (result)
                {
                    TempData["Success"] = "Employee updated successfully";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to update employee";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating employee: {ex.Message}";
                return View(model);
            }
        }

        // POST: EmployeeManagement/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _userService.DeleteEmployeeAsync(id);
                if (result)
                {
                    TempData["Success"] = "Employee deleted successfully";
                }
                else
                {
                    TempData["Error"] = "Failed to delete employee";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting employee: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
