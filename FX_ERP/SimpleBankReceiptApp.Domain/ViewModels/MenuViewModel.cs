namespace SimpleBankReceiptApp.Domain.ViewModels
{
    /// <summary>
    /// View model for rendering menu items in the UI
    /// </summary>
    public class MenuViewModel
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
        public string? Url { get; set; }
        public string MenuType { get; set; } = "Item";
        public string? CssClass { get; set; }
        public bool HasSubMenus { get; set; }
        public List<MenuViewModel> SubMenus { get; set; } = new List<MenuViewModel>();
        
        // For rendering
        public string CollapseId => $"collapse{MenuCode}";
        public string IconClass => Icon ?? "fas fa-fw fa-folder";
        public bool IsHeading => MenuType == "Heading";
        public bool IsDivider => MenuType == "Divider";
        public bool IsItem => MenuType == "Item";
    }
}
