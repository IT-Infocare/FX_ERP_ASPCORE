using SimpleBankReceiptApp.Domain.Models;

namespace SimpleBankReceiptApp.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for User Management operations
    /// </summary>
    public interface IUserRepository
    {
        // User operations
        Task<IEnumerable<UserMaster>> GetAllUsersAsync();
        Task<PagedResult<UserMaster>> GetPagedUsersAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null);
        Task<UserMaster?> GetUserByIdAsync(int userId);
        Task<UserMaster?> GetUserByNameAsync(string userName);
        Task<int> CreateUserAsync(UserMaster user);
        Task<bool> UpdateUserAsync(UserMaster user);
        Task<bool> DeleteUserAsync(int userId);

        // Employee operations
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<PagedResult<Employee>> GetPagedEmployeesAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null);
        Task<Employee?> GetEmployeeByIdAsync(int employeeId);
        Task<int> CreateEmployeeAsync(Employee employee);
        Task<bool> UpdateEmployeeAsync(Employee employee);
        Task<bool> DeleteEmployeeAsync(int employeeId);

        // Role operations
        Task<IEnumerable<UserRole>> GetAllRolesAsync();
        Task<UserRole?> GetRoleByIdAsync(int roleId);
        Task<int> CreateRoleAsync(UserRole role);
        Task<bool> UpdateRoleAsync(UserRole role);
        Task<bool> DeleteRoleAsync(int roleId);

        // Company operations
        Task<IEnumerable<Company>> GetAllCompaniesAsync();
        Task<IEnumerable<UserCompany>> GetUserCompaniesAsync(int userId);
    }
}
