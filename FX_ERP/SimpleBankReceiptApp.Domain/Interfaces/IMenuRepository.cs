using SimpleBankReceiptApp.Domain.Models;

namespace SimpleBankReceiptApp.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for menu operations
    /// </summary>
    public interface IMenuRepository
    {
        /// <summary>
        /// Gets all active menus
        /// </summary>
        Task<IEnumerable<Menu>> GetAllMenusAsync();
        
        /// <summary>
        /// Gets menus accessible by a specific role
        /// </summary>
        Task<IEnumerable<Menu>> GetMenusByRoleAsync(int roleId);
        
        /// <summary>
        /// Gets menu by ID
        /// </summary>
        Task<Menu?> GetMenuByIdAsync(int menuId);
        
        /// <summary>
        /// Gets menu by code
        /// </summary>
        Task<Menu?> GetMenuByCodeAsync(string menuCode);
        
        /// <summary>
        /// Gets root level menus (no parent)
        /// </summary>
        Task<IEnumerable<Menu>> GetRootMenusAsync();
        
        /// <summary>
        /// Gets sub-menus for a parent menu
        /// </summary>
        Task<IEnumerable<Menu>> GetSubMenusAsync(int parentMenuId);
        
        /// <summary>
        /// Creates a new menu
        /// </summary>
        Task<int> CreateMenuAsync(Menu menu);
        
        /// <summary>
        /// Updates an existing menu
        /// </summary>
        Task<bool> UpdateMenuAsync(Menu menu);
        
        /// <summary>
        /// Deletes a menu
        /// </summary>
        Task<bool> DeleteMenuAsync(int menuId);
        
        /// <summary>
        /// Assigns menu to role
        /// </summary>
        Task<bool> AssignMenuToRoleAsync(int menuId, int roleId, bool canView, bool canEdit);
        
        /// <summary>
        /// Removes menu from role
        /// </summary>
        Task<bool> RemoveMenuFromRoleAsync(int menuId, int roleId);
    }
}
