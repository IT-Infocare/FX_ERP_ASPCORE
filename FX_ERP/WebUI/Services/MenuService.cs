using SimpleBankReceiptApp.Domain.Interfaces;
using SimpleBankReceiptApp.Domain.Models;
using SimpleBankReceiptApp.Domain.ViewModels;

namespace WebUI.Services
{
    /// <summary>
    /// Service for building hierarchical menu structure
    /// </summary>
    public class MenuService
    {
        private readonly IMenuRepository _menuRepository;

        public MenuService(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        /// <summary>
        /// Gets hierarchical menu structure for a role
        /// </summary>
        public async Task<List<MenuViewModel>> GetMenuHierarchyAsync(int? roleId = null)
        {
            // Get all menus (filtered by role if specified)
            IEnumerable<Menu> menus;
            
            if (roleId.HasValue)
            {
                menus = await _menuRepository.GetMenusByRoleAsync(roleId.Value);
            }
            else
            {
                menus = await _menuRepository.GetAllMenusAsync();
            }

            // Convert to view models
            var menuViewModels = menus.Select(m => new MenuViewModel
            {
                MenuId = m.MenuId,
                MenuCode = m.MenuCode,
                MenuName = m.MenuName,
                MenuNameAr = m.MenuNameAr,
                ParentMenuId = m.ParentMenuId,
                Controller = m.Controller,
                Action = m.Action,
                Icon = m.Icon,
                DisplayOrder = m.DisplayOrder,
                Url = m.Url,
                MenuType = m.MenuType,
                CssClass = m.CssClass
            }).ToList();

            // Build hierarchy
            return BuildMenuHierarchy(menuViewModels);
        }

        /// <summary>
        /// Builds hierarchical menu structure from flat list
        /// </summary>
        private List<MenuViewModel> BuildMenuHierarchy(List<MenuViewModel> allMenus)
        {
            // Get root menus (no parent)
            var rootMenus = allMenus
                .Where(m => m.ParentMenuId == null)
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.MenuName)
                .ToList();

            // Build hierarchy recursively
            foreach (var menu in rootMenus)
            {
                menu.SubMenus = GetSubMenus(menu.MenuId, allMenus);
                menu.HasSubMenus = menu.SubMenus.Any();
            }

            return rootMenus;
        }

        /// <summary>
        /// Recursively gets sub-menus
        /// </summary>
        private List<MenuViewModel> GetSubMenus(int parentMenuId, List<MenuViewModel> allMenus)
        {
            var subMenus = allMenus
                .Where(m => m.ParentMenuId == parentMenuId)
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.MenuName)
                .ToList();

            foreach (var menu in subMenus)
            {
                menu.SubMenus = GetSubMenus(menu.MenuId, allMenus);
                menu.HasSubMenus = menu.SubMenus.Any();
            }

            return subMenus;
        }

        /// <summary>
        /// Gets menu breadcrumb trail
        /// </summary>
        public async Task<List<MenuViewModel>> GetBreadcrumbAsync(string menuCode)
        {
            var breadcrumb = new List<MenuViewModel>();
            var menu = await _menuRepository.GetMenuByCodeAsync(menuCode);

            while (menu != null)
            {
                breadcrumb.Insert(0, new MenuViewModel
                {
                    MenuId = menu.MenuId,
                    MenuCode = menu.MenuCode,
                    MenuName = menu.MenuName,
                    Controller = menu.Controller,
                    Action = menu.Action
                });

                if (menu.ParentMenuId.HasValue)
                {
                    menu = await _menuRepository.GetMenuByIdAsync(menu.ParentMenuId.Value);
                }
                else
                {
                    break;
                }
            }

            return breadcrumb;
        }
    }
}
