namespace SimpleBankReceiptApp.Domain.Models
{
    /// <summary>
    /// Represents a menu item in the application
    /// </summary>
    public class Menu
    {
        public int MenuId { get; set; }
        public string MenuCode { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
        public string MenuNameAr { get; set; } = string.Empty;
        public int? ParentMenuId { get; set; }
        public string? Controller { get; set; }
        public string? Action { get; set; }
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public string? Url { get; set; }
        public string MenuType { get; set; } = "Item"; // Item, Heading, Divider
        public string? CssClass { get; set; }
        
        // Navigation properties
        public Menu? ParentMenu { get; set; }
        public ICollection<Menu> SubMenus { get; set; } = new List<Menu>();
        
        // For role-based access
        public ICollection<MenuRole> MenuRoles { get; set; } = new List<MenuRole>();
    }

    /// <summary>
    /// Maps menus to roles for access control
    /// </summary>
    public class MenuRole
    {
        public int MenuRoleId { get; set; }
        public int MenuId { get; set; }
        public int RoleId { get; set; }
        public bool CanView { get; set; }
        public bool CanEdit { get; set; }
        
        // Navigation properties
        public Menu Menu { get; set; } = null!;
        public UserRole Role { get; set; } = null!;
    }
}
