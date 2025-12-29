using SimpleBankReceiptApp.Domain.Models;
using SimpleBankReceiptApp.Domain.ViewModels;
using System.Net.Http.Json;

namespace WebUI.Services
{
    /// <summary>
    /// Service for user management operations
    /// </summary>
    public class UserManagementService
    {
        private readonly HttpClient _httpClient;

        public UserManagementService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("BankApiClient");
        }

        #region User Operations

        public async Task<List<UserViewModel>> GetAllUsersAsync()
        {
            var users = await _httpClient.GetFromJsonAsync<List<UserMaster>>("Users");
            return MapToViewModel(users);
        }

        public async Task<PagedResult<UserViewModel>> GetPagedUsersAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            var url = $"Users/paged?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(searchTerm))
            {
                url += $"&searchTerm={Uri.EscapeDataString(searchTerm)}";
            }
            if (!string.IsNullOrEmpty(sortColumn))
            {
                url += $"&sortColumn={Uri.EscapeDataString(sortColumn)}";
            }
            if (!string.IsNullOrEmpty(sortDirection))
            {
                url += $"&sortDirection={Uri.EscapeDataString(sortDirection)}";
            }

            var pagedResult = await _httpClient.GetFromJsonAsync<PagedResult<UserMaster>>(url);
            
            if (pagedResult == null) return new PagedResult<UserViewModel>();

            return new PagedResult<UserViewModel>
            {
                Data = MapToViewModel(pagedResult.Data),
                TotalCount = pagedResult.TotalCount,
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize
            };
        }

        private List<UserViewModel> MapToViewModel(IEnumerable<UserMaster>? users)
        {
            return users?.Select(u => new UserViewModel
            {
                UU_ID = u.UU_ID,
                UU_NAME = u.UU_NAME,
                UU_PASSWORD = u.UU_PASSWORD,
                UU_EM_ID = u.UU_EM_ID,
                UU_UR_ID = u.UU_UR_ID,
                UU_PWD_CREATEDTIME = u.UU_PWD_CREATEDTIME,
                CREATED_ON = u.CREATED_ON,
                CREATED_BY = u.CREATED_BY,
                LAST_EDITED_ON = u.LAST_EDITED_ON,
                LAST_EDITED_BY = u.LAST_EDITED_BY,
                IS_DELETED = u.IS_DELETED,
                EmployeeName = u.Employee?.EM_EMP_NAME_ENG ?? "N/A",
                RoleName = u.UserRole?.RoleName ?? u.UserRole?.UR_NAME ?? "N/A"
            }).ToList() ?? new List<UserViewModel>();
        }

        public async Task<UserMaster?> GetUserByIdAsync(int userId)
        {
            return await _httpClient.GetFromJsonAsync<UserMaster>($"Users/{userId}");
        }

        public async Task<bool> CreateUserAsync(UserMaster user)
        {
            var response = await _httpClient.PostAsJsonAsync("Users", user);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {error}");
            }
            return true;
        }

        public async Task<bool> UpdateUserAsync(UserMaster user)
        {
            var response = await _httpClient.PutAsJsonAsync($"Users/{user.UU_ID}", user);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {error}");
            }
            return true;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var response = await _httpClient.DeleteAsync($"Users/{userId}");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {error}");
            }
            return true;
        }

        #endregion

        #region Employee Operations

        public async Task<List<EmployeeViewModel>> GetAllEmployeesAsync()
        {
            var employees = await _httpClient.GetFromJsonAsync<List<Employee>>("Employees");
            return employees?.Select(e => new EmployeeViewModel
            {
                EM_ID = e.EM_ID,
                EM_EMP_NAME_ENG = e.EM_EMP_NAME_ENG,
                EM_EMP_NAME_ARB = e.EM_EMP_NAME_ARB,
                CREATED_BY = e.CREATED_BY,
                IS_DELETED = e.IS_DELETED,
                CREATED_ON = e.CREATED_ON,
                EM_UU_ID = e.EM_UU_ID
            }).ToList() ?? new List<EmployeeViewModel>();
        }

        public async Task<PagedResult<EmployeeViewModel>> GetPagedEmployeesAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            var url = $"Employees/paged?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(searchTerm))
            {
                url += $"&searchTerm={Uri.EscapeDataString(searchTerm)}";
            }
            if (!string.IsNullOrEmpty(sortColumn))
            {
                url += $"&sortColumn={Uri.EscapeDataString(sortColumn)}";
            }
            if (!string.IsNullOrEmpty(sortDirection))
            {
                url += $"&sortDirection={Uri.EscapeDataString(sortDirection)}";
            }

            var pagedResult = await _httpClient.GetFromJsonAsync<PagedResult<Employee>>(url);
            
            if (pagedResult == null) return new PagedResult<EmployeeViewModel>();

            return new PagedResult<EmployeeViewModel>
            {
                Data = pagedResult.Data.Select(e => new EmployeeViewModel
                {
                    EM_ID = e.EM_ID,
                    EM_EMP_NAME_ENG = e.EM_EMP_NAME_ENG,
                    EM_EMP_NAME_ARB = e.EM_EMP_NAME_ARB,
                    EM_UU_ID = e.EM_UU_ID,
                    CREATED_ON = e.CREATED_ON
                }).ToList(),
                TotalCount = pagedResult.TotalCount,
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize
            };
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            return await _httpClient.GetFromJsonAsync<Employee>($"Employees/{employeeId}");
        }

        public async Task<bool> CreateEmployeeAsync(Employee employee)
        {
            var response = await _httpClient.PostAsJsonAsync("Employees", employee);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            var response = await _httpClient.PutAsJsonAsync($"Employees/{employee.EM_ID}", employee);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            var response = await _httpClient.DeleteAsync($"Employees/{employeeId}");
            return response.IsSuccessStatusCode;
        }

        #endregion

        #region Role Operations

        public async Task<List<RoleViewModel>> GetAllRolesAsync()
        {
            var roles = await _httpClient.GetFromJsonAsync<List<UserRole>>("Roles");
            return roles?.Select(r => new RoleViewModel
            {
                UR_ID = r.UR_ID,
                UR_NAME = !string.IsNullOrEmpty(r.UR_NAME) ? r.UR_NAME : r.RoleName,
                CREATED_ON = r.CREATED_ON,
                CREATED_BY = r.CREATED_BY,
                LAST_EDITED_ON = r.LAST_EDITED_ON,
                LAST_EDITED_BY = r.LAST_EDITED_BY,
                IS_DELETED = r.IS_DELETED
            }).ToList() ?? new List<RoleViewModel>();
        }

        public async Task<UserRole?> GetRoleByIdAsync(int roleId)
        {
            return await _httpClient.GetFromJsonAsync<UserRole>($"Roles/{roleId}");
        }

        public async Task<bool> CreateRoleAsync(UserRole role)
        {
            var response = await _httpClient.PostAsJsonAsync("Roles", role);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateRoleAsync(UserRole role)
        {
            var response = await _httpClient.PutAsJsonAsync($"Roles/{role.US_RoleId}", role);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            var response = await _httpClient.DeleteAsync($"Roles/{roleId}");
            return response.IsSuccessStatusCode;
        }

        #endregion

        #region Company Operations

        public async Task<List<UserCompanyViewModel>> GetAllCompaniesAsync()
        {
            var companies = await _httpClient.GetFromJsonAsync<List<Company>>("Users/companies");
            return companies?.Select(c => new UserCompanyViewModel
            {
                COMP_CODE = c.COMP_CODE,
                COMP_NAME_EN = c.COMP_NAME_EN,
                IsSelected = false,
                SelectedRoleId = 0
            }).ToList() ?? new List<UserCompanyViewModel>();
        }

        #endregion
    }
}
