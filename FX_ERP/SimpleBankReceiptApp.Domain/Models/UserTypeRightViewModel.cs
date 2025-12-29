using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankReceiptApp.Domain.Models
{
    public class US_ROLE_RIGHTS
    {

        public int RR_ID { get; set; }              
        public int? RR_UR_ID { get; set; }          
        public int? RR_UM_ID { get; set; }          
        public int? RR_MF_ID { get; set; }          
        public int? RR_ACCESS { get; set; }        
        public int? RR_ALLOW_ADD { get; set; }      
        public int? RR_ALLOW_EDIT { get; set; }     
        public int? RR_ALLOW_DELETE { get; set; }   
        public int? RR_ALLOW_PRINT { get; set; }   
        public int? RR_ALLOW_POST { get; set; }     
        public int? RR_ALLOW_ALL { get; set; }      
        public int? RR_ALLOW_AUTHORISE { get; set; } 

        public DateTime? CREATED_ON { get; set; }   // Created timestamp (nullable)
        public int? CREATED_BY { get; set; }        // Created by user ID (nullable)
        public DateTime? LAST_EDITED_ON { get; set; } // Last edited timestamp (nullable)
        public int? LAST_EDITED_BY { get; set; }    // Last edited by user ID (nullable)
        public int? IS_DELETED { get; set; }        // Soft delete flag (nullable)
    }

}

