using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankReceiptApp.Domain.Models
{
    /// <summary>
    /// User Master entity - maps to US_USER_MASTER table
    /// </summary>
    public class UserMaster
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

        // Navigation properties
        public virtual Employee? Employee { get; set; }
        public virtual UserRole? UserRole { get; set; }
        public virtual List<UserCompany> UserCompanies { get; set; } = new();
    }
}
