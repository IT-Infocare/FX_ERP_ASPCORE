using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankReceiptApp.Domain.RoleAssign
{
    public class UserRoleRightsDTO
    {
        public int? RR_ID { get; set; }
        public int? UM_ID { get; set; }
        public string? UM_SHORT_DESC { get; set; }
        public int? MF_ID { get; set; }
        public string? MF_NAME { get; set; }

        public string? TR_ACCESS { get; set; }
        public string? TR_ALLOW_ALL { get; set; }
        public string? TR_ALLOW_ADD { get; set; }
        public string? TR_ALLOW_EDIT { get; set; }
        public string? TR_ALLOW_DELETE { get; set; }
        public string? TR_ALLOW_AUTHORISE { get; set; }
        public string? TR_ALLOW_PRINT { get; set; }
        public string? TR_ALLOW_POST { get; set; }
    }
}
