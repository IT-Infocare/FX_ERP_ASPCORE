using SimpleBankReceiptApp.Domain.Models;

namespace WebAPI.Interface
{
    public interface IUserRoleRepository
    {
        Task<PagedResult<UserRole>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search = null,
        string? sortColumn = null,
        string? sortDirection = null
    );
        Task<IEnumerable<UserRole>> GetAllAsync();
        Task<UserRole?> GetByIdAsync(int id);
        Task<int> CreateAsync(UserRole role);
        Task<bool> UpdateAsync(UserRole role);
        Task<bool> DeleteAsync(int id);
        
    }
}
