using System;
using System.Collections.Generic;

namespace SimpleBankReceiptApp.Domain.Models
{
    /// <summary>
    /// User Role entity - maps to US_USER_ROLE table
    /// </summary>
    public class UserRole
    {
        public int UR_ID { get; set; }
        public int US_RoleId { get; set; }
        public string UR_NAME { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;

        public string? Description { get; set; } = string.Empty;
        public DateTime? CREATED_ON { get; set; }
        public string? CREATED_BY { get; set; }
        public DateTime? LAST_EDITED_ON { get; set; }
        public int? LAST_EDITED_BY { get; set; }
        public bool? IS_DELETED { get; set; }
    }
}
