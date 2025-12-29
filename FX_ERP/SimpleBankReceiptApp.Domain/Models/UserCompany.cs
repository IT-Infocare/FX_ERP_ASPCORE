namespace SimpleBankReceiptApp.Domain.Models
{
    public class UserCompany
    {
        public int UC_UU_ID { get; set; }
        public int COMP_CODE { get; set; }
        public int UC_UR_ID { get; set; }
        
        // Navigation properties
        public virtual Company? Company { get; set; }
        public virtual UserRole? UserRole { get; set; }
    }
}
