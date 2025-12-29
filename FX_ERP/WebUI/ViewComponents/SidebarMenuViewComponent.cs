using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain.ViewModels;
using WebUI.Services;

namespace WebUI.ViewComponents
{
    /// <summary>
    /// View Component for rendering dynamic sidebar menu
    /// </summary>
    public class SidebarMenuViewComponent : ViewComponent
    {
        private readonly MenuService _menuService;

        public SidebarMenuViewComponent(MenuService menuService)
        {
            _menuService = menuService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // ========================================
            // TEMPORARY: Show ALL menus (no role filtering)
            // This bypasses the stored procedure issue
            // ========================================
            
            // Always pass null to show ALL menus
            int? roleId = null;
            
            // Get hierarchical menu structure (all menus)
            var menus = await _menuService.GetMenuHierarchyAsync(roleId);
            
            return View(menus);
        }
    }
}
