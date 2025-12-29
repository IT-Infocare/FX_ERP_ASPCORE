using System.ComponentModel.DataAnnotations;

namespace SimpleBankReceiptApp.Domain.Models
{
    public class UserPopupSearchResult
    {
        public int EM_ID { get; set; }
        public string EM_EMP_NAME_ENG { get; set; }
        public string EM_EMP_NAME_ARB { get; set; }
        public int UU_ID { get; set; }
        public int UU_UR_ID { get; set; }
        public int TotalCount { get; set; }
    }

    public class UserCompanyDto
    {
        public int UU_ID { get; set; }
        public string COMP_NAME_EN { get; set; }
        public int COMP_CODE { get; set; }
    }

    public class RightsGridRow
    {
        public int RR_ID { get; set; }
        public int UM_ID { get; set; }
        public string UM_SHORT_DESC { get; set; }
        public int MF_ID { get; set; }
        public string MF_NAME { get; set; }
        public int RR_MF_ID { get; set; } // Role ID passed or actual MF ID? SP returns TRUE_RR_MF_ID as alias but let's check mapping
        
        public bool TR_ACCESS { get; set; }
        public bool TR_ALLOW_ADD { get; set; }
        public bool TR_ALLOW_EDIT { get; set; }
        public bool TR_ALLOW_DELETE { get; set; }
        public bool TR_ALLOW_AUTHORISE { get; set; }
        public bool TR_ALLOW_PRINT { get; set; }
        public bool TR_ALLOW_POST { get; set; }
        public bool TR_ALLOW_ALL { get; set; }
    }

    public class RightsGridRequest
    {
        public int RoleId { get; set; }
        public int CompCode { get; set; }
    }

    public class UserRoleInfo
    {
        public int UC_ID { get; set; }
        public string UR_NAME { get; set; }
        public int UR_ID { get; set; }
    }

    public class UserAccessRight
    {
        public int? UA_ID { get; set; }
        public int UA_UC_ID { get; set; }
        public int UA_UR_ID { get; set; }
        public int UA_UM_ID { get; set; }
        public int UA_MF_ID { get; set; }
        public bool UA_ACCESS { get; set; }
        public bool UA_ALLOW_ADD { get; set; }
        public bool UA_ALLOW_EDIT { get; set; }
        public bool UA_ALLOW_DELETE { get; set; }
        public bool UA_ALLOW_PRINT { get; set; }
        public bool UA_ALLOW_POST { get; set; }
        public bool UA_ALLOW_ALL { get; set; }
        public bool UA_ALLOW_AUTHORISE { get; set; }
        public int COMP_CODE { get; set; }
    }
}
