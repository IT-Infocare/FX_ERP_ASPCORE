using Dapper;
using Microsoft.Data.SqlClient;
using SimpleBankReceiptApp.Domain.Interfaces;
using SimpleBankReceiptApp.Domain.Models;
using System.Data;

namespace WebAPI.Repositories
{
    /// <summary>
    /// Repository implementation for User Management
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        #region User Operations

        public async Task<IEnumerable<UserMaster>> GetAllUsersAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            
            var users = await connection.QueryAsync<UserMaster, Employee, UserRole, UserMaster>(
                "SP_US_GET_ALL_USERS",
                (user, employee, role) =>
                {
                    user.Employee = employee;
                    if (role != null)
                    {
                        role.US_RoleId = role.UR_ID;
                        // Ensure RoleName is populated if UR_NAME was returned
                        if (string.IsNullOrEmpty(role.RoleName)) role.RoleName = role.UR_NAME;
                    }
                    user.UserRole = role;
                    return user;
                },
                commandType: CommandType.StoredProcedure,
                splitOn: "EM_ID,UR_ID"
            );

            return users;
        }

        public async Task<PagedResult<UserMaster>> GetPagedUsersAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            using var connection = new SqlConnection(_connectionString);
            
            using var multi = await connection.QueryMultipleAsync(
                "SP_US_GET_PAGED_USERS",
                new { 
                    PageNumber = pageNumber, 
                    PageSize = pageSize, 
                    SearchTerm = searchTerm,
                    SortColumn = sortColumn,
                    SortDirection = sortDirection
                },
                commandType: CommandType.StoredProcedure
            );

            var totalCount = await multi.ReadFirstAsync<int>();
            var users = multi.Read<UserMaster, Employee, UserRole, UserMaster>(
                (user, employee, role) =>
                {
                    user.Employee = employee;
                    if (role != null)
                    {
                        role.US_RoleId = role.UR_ID;
                        if (string.IsNullOrEmpty(role.RoleName)) role.RoleName = role.UR_NAME;
                    }
                    user.UserRole = role;
                    return user;
                },
                splitOn: "EM_ID,UR_ID"
            ).ToList();

            return new PagedResult<UserMaster>
            {
                Data = users,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<UserMaster?> GetUserByIdAsync(int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            using var multi = await connection.QueryMultipleAsync(
                "SP_US_GET_USER_BY_ID", 
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );
            
            var user = multi.Read<UserMaster, Employee, UserRole, UserMaster>(
                (user, employee, role) =>
                {
                    user.Employee = employee;
                    if (role != null) role.US_RoleId = role.UR_ID;
                    user.UserRole = role;
                    return user;
                },
                splitOn: "EM_ID,UR_ID"
            ).FirstOrDefault();

            if (user != null)
            {
                user.UserCompanies = multi.Read<UserCompany, Company, UserRole, UserCompany>(
                    (uc, company, role) =>
                    {
                        uc.Company = company;
                        if (role != null) role.US_RoleId = role.UR_ID;
                        uc.UserRole = role;
                        return uc;
                    },
                    splitOn: "COMP_CODE,UR_ID"
                ).ToList();
            }

            return user;
        }

        public async Task<UserMaster?> GetUserByNameAsync(string userName)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<UserMaster>(
                "SP_US_GET_USER_BY_NAME", 
                new { UserName = userName },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<int> CreateUserAsync(UserMaster user)
        {
            using var connection = new SqlConnection(_connectionString);
            
            // Prepare company data as JSON
            var companyJson = System.Text.Json.JsonSerializer.Serialize(
                user.UserCompanies.Select(uc => new { 
                    COMP_CODE = uc.COMP_CODE, 
                    UR_ID = uc.UC_UR_ID 
                })
            );

            var parameters = new {
                UU_ID = 0,
                UU_NAME = user.UU_NAME,
                UU_PASSWORD = user.UU_PASSWORD,
                UU_UR_ID = user.UU_UR_ID,
                EM_EMP_NAME_ENG = user.Employee?.EM_EMP_NAME_ENG ?? "",
                ActionBy = user.CREATED_BY ?? "System",
                CompanyData = companyJson
            };

            var newUserId = await connection.ExecuteScalarAsync<int>(
                "SP_US_SAVE_USER", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );

            return newUserId;
        }

        public async Task<bool> UpdateUserAsync(UserMaster user)
        {
            using var connection = new SqlConnection(_connectionString);
            
            // Prepare company data as JSON
            var companyJson = System.Text.Json.JsonSerializer.Serialize(
                user.UserCompanies.Select(uc => new { 
                    COMP_CODE = uc.COMP_CODE, 
                    UR_ID = uc.UC_UR_ID 
                })
            );

            var parameters = new {
                UU_ID = user.UU_ID,
                UU_NAME = user.UU_NAME,
                UU_PASSWORD = user.UU_PASSWORD ?? "",
                UU_UR_ID = user.UU_UR_ID,
                EM_EMP_NAME_ENG = user.Employee?.EM_EMP_NAME_ENG ?? "",
                ActionBy = user.LAST_EDITED_BY?.ToString() ?? "System",
                CompanyData = companyJson
            };

            var result = await connection.ExecuteAsync(
                "SP_US_SAVE_USER", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );

            return result != 0;
        }
        public async Task<bool> DeleteUserAsync(int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var rowsAffected = await connection.ExecuteAsync(
                "SP_US_DELETE_USER", 
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );
            return rowsAffected != 0;
        }

        #endregion

        #region Employee Operations

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Employee>(
                "SP_EM_GET_ALL_EMPLOYEES",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<PagedResult<Employee>> GetPagedEmployeesAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            using var connection = new SqlConnection(_connectionString);
            
            using var multi = await connection.QueryMultipleAsync(
                "SP_EM_GET_PAGED_EMPLOYEES",
                new { 
                    PageNumber = pageNumber, 
                    PageSize = pageSize, 
                    SearchTerm = searchTerm,
                    SortColumn = sortColumn,
                    SortDirection = sortDirection
                },
                commandType: CommandType.StoredProcedure
            );

            var totalCount = await multi.ReadFirstAsync<int>();
            var employees = await multi.ReadAsync<Employee>();

            return new PagedResult<Employee>
            {
                Data = employees.ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Employee>(
                "SP_EM_GET_EMPLOYEE_BY_ID", 
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<int> CreateEmployeeAsync(Employee employee)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new {
                EM_ID = 0,
                EM_EMP_NAME_ENG = employee.EM_EMP_NAME_ENG,
                EM_EMP_NAME_ARB = employee.EM_EMP_NAME_ARB,
               // EM_UU_ID = employee.EM_UU_ID,
                ActionBy = employee.CREATED_BY
            };

            return await connection.ExecuteScalarAsync<int>(
                "SP_EM_SAVE_EMPLOYEE", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new {
                EM_ID = employee.EM_ID,
                EM_EMP_NAME_ENG = employee.EM_EMP_NAME_ENG,
                EM_EMP_NAME_ARB = employee.EM_EMP_NAME_ARB,
                EM_UU_ID = employee.EM_UU_ID,
                ActionBy = (int?)null // TODO: Pass action by
            };

            var id = await connection.ExecuteScalarAsync<int>(
                "SP_EM_SAVE_EMPLOYEE", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
            return id == employee.EM_ID;
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            using var connection = new SqlConnection(_connectionString);
            var rowsAffected = await connection.ExecuteAsync(
                "SP_EM_DELETE_EMPLOYEE", 
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure
            );
            return rowsAffected != 0;
        }

        #endregion

        #region Role Operations

        public async Task<IEnumerable<UserRole>> GetAllRolesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<UserRole>(
                "SP_UR_GET_ALL_ROLES",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<UserRole?> GetRoleByIdAsync(int roleId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<UserRole>(
                "SP_UR_GET_ROLE_BY_ID", 
                new { RoleId = roleId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<int> CreateRoleAsync(UserRole role)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new {
                UR_ID = 0,
                UR_NAME = role.UR_NAME,
                ActionBy = role.CREATED_BY
            };

            return await connection.ExecuteScalarAsync<int>(
                "SP_UR_SAVE_ROLE", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> UpdateRoleAsync(UserRole role)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new {
                UR_ID = role.UR_ID,
                UR_NAME = role.UR_NAME,
                ActionBy = role.LAST_EDITED_BY?.ToString()
            };

            var result = await connection.ExecuteAsync(
                "SP_UR_SAVE_ROLE", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
            return result != 0;
        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            using var connection = new SqlConnection(_connectionString);
            var rowsAffected = await connection.ExecuteAsync(
                "SP_UR_DELETE_ROLE", 
                new { RoleId = roleId },
                commandType: CommandType.StoredProcedure
            );
            return rowsAffected != 0;
        }

        #endregion

        #region Company Operations

        public async Task<IEnumerable<Company>> GetAllCompaniesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Company>(
                "SP_AD_GET_ALL_COMPANIES",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<UserCompany>> GetUserCompaniesAsync(int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<UserCompany, Company, UserRole, UserCompany>(
                "SP_UC_GET_USER_COMPANIES",
                (uc, company, role) =>
                {
                    uc.Company = company;
                    if (role != null) role.US_RoleId = role.UR_ID;
                    uc.UserRole = role;
                    return uc;
                },
                new { UserId = userId },
                splitOn: "COMP_CODE,UR_ID",
                commandType: CommandType.StoredProcedure
            );
        }

        #endregion
    }
}
