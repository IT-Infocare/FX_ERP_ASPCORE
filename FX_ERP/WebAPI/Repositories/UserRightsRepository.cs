using Dapper;
using Microsoft.Data.SqlClient;
using SimpleBankReceiptApp.Domain.Interfaces;
using SimpleBankReceiptApp.Domain.Models;
using System.Data;

namespace WebAPI.Repositories
{
    public class UserRightsRepository : IUserRightsRepository
    {
        private readonly string _connectionString;

        public UserRightsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<PagedResult<UserPopupSearchResult>> SearchUsersForRightsAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var parameters = new {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            };

            var results = await connection.QueryAsync<UserPopupSearchResult>(
                "SP_US_SEARCH_USERS_POPUP",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var list = results.ToList();
            var totalCount = list.FirstOrDefault()?.TotalCount ?? 0;

            return new PagedResult<UserPopupSearchResult>
            {
                Data = list,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<UserCompanyDto>> GetUserCompaniesAsync(int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<UserCompanyDto>(
                "SP_UC_GET_COMPANIES_BY_USERID",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<RightsGridRow>> GetModuleRightsAsync(int ucId, int roleId, int compCode)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<RightsGridRow>(
                "SP_GET_USER_OR_ROLE_RIGHTS",
                new { UC_ID = ucId, UR_ID = roleId, COMP_CODE = compCode },
                commandType: CommandType.StoredProcedure
            );
        }
        public async Task<UserRoleInfo?> GetUserRoleInfoAsync(int userId, int compCode)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<UserRoleInfo>(
                "SP_GET_USERROLENAMEBYUSERID",
                new { UC_UU_ID = userId, COMP_CODE = compCode },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task SaveUserAccessRightsAsync(List<UserAccessRight> rights)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            foreach (var right in rights)
            {
                var parameters = new
                {
                    UA_UC_ID = right.UA_UC_ID,
                    UA_UR_ID = right.UA_UR_ID,
                    UA_UM_ID = right.UA_UM_ID,
                    UA_MF_ID = right.UA_MF_ID,
                    UA_ACCESS = right.UA_ACCESS ? 1 : 0,
                    UA_ALLOW_ADD = right.UA_ALLOW_ADD ? 1 : 0,
                    UA_ALLOW_EDIT = right.UA_ALLOW_EDIT ? 1 : 0,
                    UA_ALLOW_DELETE = right.UA_ALLOW_DELETE ? 1 : 0,
                    UA_ALLOW_PRINT = right.UA_ALLOW_PRINT ? 1 : 0,
                    UA_ALLOW_POST = right.UA_ALLOW_POST ? 1 : 0,
                    UA_ALLOW_ALL = right.UA_ALLOW_ALL ? 1 : 0,
                    UA_ALLOW_AUTHORISE = right.UA_ALLOW_AUTHORISE ? 1 : 0,
                    COMP_CODE = right.COMP_CODE
                };

                await connection.ExecuteAsync(
                    "SP_SAVE_USER_ACCESS_RIGHTS",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }
    }
}
