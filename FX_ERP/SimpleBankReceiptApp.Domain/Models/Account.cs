namespace SimpleBankReceiptApp.Domain.Models
{
    public class Account
    {
        public int ChId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string NameEng { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
    }
}
