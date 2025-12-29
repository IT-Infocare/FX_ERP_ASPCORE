using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SimpleBankReceiptApp.Domain.Interfaces;
using SimpleBankReceiptApp.Domain.Models;
using System.Data;

namespace WebUI.Data.Repositories
{
    /// <summary>
    /// Repository implementation for menu operations
    /// </summary>
    public class MenuRepository : IMenuRepository
    {
        private readonly string _connectionString;

        public MenuRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<IEnumerable<Menu>> GetAllMenusAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                SELECT 
                    MenuId, MenuCode, MenuName, MenuNameAr, ParentMenuId,
                    Controller, Action, Icon, DisplayOrder, IsActive,
                    Url, MenuType, CssClass
                FROM AC_MENU
                WHERE IsActive = 1
                ORDER BY DisplayOrder, MenuName";

            return await connection.QueryAsync<Menu>(sql);
        }

        public async Task<IEnumerable<Menu>> GetMenusByRoleAsync(int roleId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var parameters = new DynamicParameters();
            parameters.Add("@RoleId", roleId);
            parameters.Add("@IsActive", 1);

            return await connection.QueryAsync<Menu>(
                "SP_GET_MENU_BY_ROLE",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Menu?> GetMenuByIdAsync(int menuId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                SELECT 
                    MenuId, MenuCode, MenuName, MenuNameAr, ParentMenuId,
                    Controller, Action, Icon, DisplayOrder, IsActive,
                    Url, MenuType, CssClass
                FROM AC_MENU
                WHERE MenuId = @MenuId";

            return await connection.QueryFirstOrDefaultAsync<Menu>(sql, new { MenuId = menuId });
        }

        public async Task<Menu?> GetMenuByCodeAsync(string menuCode)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                SELECT 
                    MenuId, MenuCode, MenuName, MenuNameAr, ParentMenuId,
                    Controller, Action, Icon, DisplayOrder, IsActive,
                    Url, MenuType, CssClass
                FROM AC_MENU
                WHERE MenuCode = @MenuCode";

            return await connection.QueryFirstOrDefaultAsync<Menu>(sql, new { MenuCode = menuCode });
        }

        public async Task<IEnumerable<Menu>> GetRootMenusAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                SELECT 
                    MenuId, MenuCode, MenuName, MenuNameAr, ParentMenuId,
                    Controller, Action, Icon, DisplayOrder, IsActive,
                    Url, MenuType, CssClass
                FROM AC_MENU
                WHERE ParentMenuId IS NULL AND IsActive = 1
                ORDER BY DisplayOrder, MenuName";

            return await connection.QueryAsync<Menu>(sql);
        }

        public async Task<IEnumerable<Menu>> GetSubMenusAsync(int parentMenuId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                SELECT 
                    MenuId, MenuCode, MenuName, MenuNameAr, ParentMenuId,
                    Controller, Action, Icon, DisplayOrder, IsActive,
                    Url, MenuType, CssClass
                FROM AC_MENU
                WHERE ParentMenuId = @ParentMenuId AND IsActive = 1
                ORDER BY DisplayOrder, MenuName";

            return await connection.QueryAsync<Menu>(sql, new { ParentMenuId = parentMenuId });
        }

        public async Task<int> CreateMenuAsync(Menu menu)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                INSERT INTO AC_MENU (
                    MenuCode, MenuName, MenuNameAr, ParentMenuId,
                    Controller, Action, Icon, DisplayOrder, IsActive,
                    Url, MenuType, CssClass, CreatedDate
                )
                VALUES (
                    @MenuCode, @MenuName, @MenuNameAr, @ParentMenuId,
                    @Controller, @Action, @Icon, @DisplayOrder, @IsActive,
                    @Url, @MenuType, @CssClass, GETDATE()
                );
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.ExecuteScalarAsync<int>(sql, menu);
        }

        public async Task<bool> UpdateMenuAsync(Menu menu)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                UPDATE AC_MENU
                SET MenuCode = @MenuCode,
                    MenuName = @MenuName,
                    MenuNameAr = @MenuNameAr,
                    ParentMenuId = @ParentMenuId,
                    Controller = @Controller,
                    Action = @Action,
                    Icon = @Icon,
                    DisplayOrder = @DisplayOrder,
                    IsActive = @IsActive,
                    Url = @Url,
                    MenuType = @MenuType,
                    CssClass = @CssClass,
                    ModifiedDate = GETDATE()
                WHERE MenuId = @MenuId";

            var rowsAffected = await connection.ExecuteAsync(sql, menu);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteMenuAsync(int menuId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "DELETE FROM AC_MENU WHERE MenuId = @MenuId";
            var rowsAffected = await connection.ExecuteAsync(sql, new { MenuId = menuId });
            return rowsAffected > 0;
        }

        public async Task<bool> AssignMenuToRoleAsync(int menuId, int roleId, bool canView, bool canEdit)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                IF NOT EXISTS (SELECT 1 FROM AC_MENU_ROLE WHERE MenuId = @MenuId AND RoleId = @RoleId)
                BEGIN
                    INSERT INTO AC_MENU_ROLE (MenuId, RoleId, CanView, CanEdit, CreatedDate)
                    VALUES (@MenuId, @RoleId, @CanView, @CanEdit, GETDATE())
                END
                ELSE
                BEGIN
                    UPDATE AC_MENU_ROLE
                    SET CanView = @CanView, CanEdit = @CanEdit
                    WHERE MenuId = @MenuId AND RoleId = @RoleId
                END";

            var rowsAffected = await connection.ExecuteAsync(sql, new
            {
                MenuId = menuId,
                RoleId = roleId,
                CanView = canView,
                CanEdit = canEdit
            });

            return rowsAffected > 0;
        }

        public async Task<bool> RemoveMenuFromRoleAsync(int menuId, int roleId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "DELETE FROM AC_MENU_ROLE WHERE MenuId = @MenuId AND RoleId = @RoleId";
            var rowsAffected = await connection.ExecuteAsync(sql, new { MenuId = menuId, RoleId = roleId });
            return rowsAffected > 0;
        }
    }
}
