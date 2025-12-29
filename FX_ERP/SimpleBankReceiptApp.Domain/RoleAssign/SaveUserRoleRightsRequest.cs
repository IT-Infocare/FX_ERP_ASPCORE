using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankReceiptApp.Domain.RoleAssign
{
    public class SaveUserRoleRightsRequest
    {
        public int RoleId { get; set; }
        public int CreatedBy { get; set; }

        public List<UserRoleRightsTypeDTO> rights { get; set; } = new();
    }
}
