namespace SimpleBankReceiptApp.Domain.ViewModels
{
    /// <summary>
    /// View model for User Management
    /// </summary>
    public class UserViewModel
    {
        public int UU_ID { get; set; }
        public string UU_NAME { get; set; } = string.Empty;
        public string UU_PASSWORD { get; set; } = string.Empty;
        public int UU_EM_ID { get; set; }
        public int UU_UR_ID { get; set; }
        public DateTime? UU_PWD_CREATEDTIME { get; set; }
        public DateTime? CREATED_ON { get; set; }
        public string? CREATED_BY { get; set; }
        public DateTime? LAST_EDITED_ON { get; set; }
        public int? LAST_EDITED_BY { get; set; }
        public bool? IS_DELETED { get; set; }

        // Display properties
        public string? EmployeeName { get; set; }
        public string? RoleName { get; set; }
    }

    /// <summary>
    /// View model for creating/editing users
    /// </summary>
    public class UserFormViewModel
    {
        public int UU_ID { get; set; }
        public string UU_NAME { get; set; } = string.Empty;
        public string UU_PASSWORD { get; set; } = string.Empty;
        public int UU_EM_ID { get; set; }
        public int UU_UR_ID { get; set; }
        public string EM_EMP_NAME_ENG { get; set; } = string.Empty;

        // Dropdown lists
        public List<RoleViewModel> Roles { get; set; } = new();
        public List<EmployeeViewModel> Employees { get; set; } = new();
        public List<UserCompanyViewModel> UserCompanies { get; set; } = new();
    }

    /// <summary>
    /// View model for User-Company relationship
    /// </summary>
    public class UserCompanyViewModel
    {
        public int COMP_CODE { get; set; }
        public string COMP_NAME_EN { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
        public int SelectedRoleId { get; set; }
    }

    /// <summary>
    /// View model for Employee
    /// </summary>
    public class EmployeeViewModel
    {
        public int EM_ID { get; set; }
        public string EM_EMP_NAME_ENG { get; set; } = string.Empty;
        public string? EM_EMP_NAME_ARB { get; set; }
        public int? CREATED_BY { get; set; }
        public int? IS_DELETED { get; set; }
        public DateTime? CREATED_ON { get; set; }
        public int? EM_UU_ID { get; set; }
        public string? UserName { get; set; }
    }

    /// <summary>
    /// View model for Role
    /// </summary>
    public class RoleViewModel
    {
        public int UR_ID { get; set; }
        public string? UR_NAME { get; set; }
        public DateTime? CREATED_ON { get; set; }
        public string? CREATED_BY { get; set; }
        public DateTime? LAST_EDITED_ON { get; set; }
        public int? LAST_EDITED_BY { get; set; }
        public bool? IS_DELETED { get; set; }
    }
}
