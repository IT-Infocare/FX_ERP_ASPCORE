using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankReceiptApp.Domain.Models
{
    /// <summary>
    /// Employee entity - maps to US_EMPLOYEE table
    /// </summary>
    public class Employee
    {
        public int EM_ID { get; set; }
        public string EM_EMP_NAME_ENG { get; set; } = string.Empty;
        public string? EM_EMP_NAME_ARB { get; set; }
        public int? CREATED_BY { get; set; }
        public int? IS_DELETED { get; set; }
        public DateTime? CREATED_ON { get; set; }
        public int? EM_UU_ID { get; set; }
    }
}
