using SimpleBankReceiptApp.Domain.Models;

namespace SimpleBankReceiptApp.Domain.Interfaces
{
    public interface IUserRightsRepository
    {
        Task<PagedResult<UserPopupSearchResult>> SearchUsersForRightsAsync(int pageNumber, int pageSize, string? searchTerm = null, string? sortColumn = null, string? sortDirection = null);
        Task<IEnumerable<UserCompanyDto>> GetUserCompaniesAsync(int userId);
        Task<IEnumerable<RightsGridRow>> GetModuleRightsAsync(int ucId, int roleId, int compCode);
        Task<UserRoleInfo?> GetUserRoleInfoAsync(int userId, int compCode);
        Task SaveUserAccessRightsAsync(List<UserAccessRight> rights);
    }
}
