namespace SimpleBankReceiptApp.Domain.Models
{
    public class GridParams
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortColumn { get; set; } = "Id";
        public string SortDirection { get; set; } = "desc";
        public string? SearchTerm { get; set; }
    }
}
