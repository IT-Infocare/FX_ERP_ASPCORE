using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankReceiptApp.Domain.RoleAssign
{
    public class UserRoleRightsTypeDTO
    {
       // public string? UM_SHORT_DESC { get; set; }
        public int? UM_ID { get; set; }
        public int? MF_ID { get; set; }

        public bool TR_ACCESS { get; set; }
        public bool TR_ALLOW_ALL { get; set; }
        public bool TR_ALLOW_ADD { get; set; }
        public bool TR_ALLOW_EDIT { get; set; }
        public bool TR_ALLOW_DELETE { get; set; }
        public bool TR_ALLOW_AUTHORISE { get; set; }
        public bool TR_ALLOW_PRINT { get; set; }
        public bool TR_ALLOW_POST { get; set; }
    }
}
