using Microsoft.Data.SqlClient;
using SimpleBankReceiptApp.Domain.Models;
using System.Data;
using Dapper;
using WebAPI.Interface;
namespace WebAPI.Data
{
    public class UserRoleRepository :IUserRoleRepository
    {
        private readonly string _connectionString;

        public UserRoleRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);

        public async Task<IEnumerable<UserRole>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            return await connection.QueryAsync<UserRole>("SELECT  UR_ID   AS US_RoleId, UR_NAME AS RoleName FROM US_USER_ROLE ORDER BY UR_ID DESC");
        }

        public async Task<UserRole?> GetByIdAsync(int id)
        {
            using var conn = CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<UserRole>(
                "SELECT   UR_ID   AS US_RoleId,   UR_NAME AS RoleName,    UR_DESC AS Description FROM US_USER_ROLE WHERE UR_ID = @Id",
                new { Id = id });
        }

        public async Task<int> CreateAsync(UserRole role)
        {
            using var conn = CreateConnection();
            var sql = "INSERT INTO US_USER_ROLE (UR_NAME, UR_DESC, CREATED_ON) VALUES (@RoleName,@Description,GETDATE() ); SELECT CAST(SCOPE_IDENTITY() as int);";
            int newId = await conn.ExecuteScalarAsync<int>(sql, new { role.RoleName, role.Description });
            return newId;
        }

        public async Task<bool> UpdateAsync(UserRole role)
        {
            using var conn = CreateConnection();
            var sql = "UPDATE US_USER_ROLE SET UR_NAME = @RoleName,UR_DESC=@Description WHERE UR_ID = @US_RoleId";
            int affected = await conn.ExecuteAsync(sql, role);
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = CreateConnection();
            var sql = "DELETE FROM US_USER_ROLE WHERE UR_ID = @Id";
            int affected = await conn.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
        public async Task<PagedResult<UserRole>> GetPagedAsync(int pageNumber,
       int pageSize,string? search = null,string? sortColumn = null,string? sortDirection = null)
        {
            using var conn = CreateConnection();

            // Build WHERE clause if search text provided
            string where = "";
            if (!string.IsNullOrWhiteSpace(search))
            {
                where = "WHERE UR_NAME LIKE @Search ";
            }

            // Determine ORDER BY clause — default to primary key
            var orderBy = !string.IsNullOrWhiteSpace(sortColumn) ? sortColumn : "UR_ID";
            var direction = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase)
                            ? "DESC" : "ASC";

            // Calculate offset
            int offset = (pageNumber - 1) * pageSize;

            // Compose SQL: first select page data, then count total
            string sql = $@"
            SELECT UR_ID  AS US_RoleId  , UR_NAME AS RoleName, UR_DESC AS Description
            FROM US_USER_ROLE
            {where}
            ORDER BY {orderBy} {direction}
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(*) FROM US_USER_ROLE
            {where};
        ";

            using var multi = await conn.QueryMultipleAsync(sql, new
            {
                Search = $"%{search}%",
                Offset = offset,
                PageSize = pageSize
            });

            var items = await multi.ReadAsync<UserRole>();
            var total = await multi.ReadFirstAsync<int>();

            return new PagedResult<UserRole>
            {
                Data = items.ToList(),
                TotalCount = total
            };
        }

    }
}
