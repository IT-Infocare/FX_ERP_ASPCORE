using Microsoft.AspNetCore.Http;
using SimpleBankReceiptApp.Domain.Models;
using System.Text.Json.Serialization;

namespace SimpleBankReceiptApp.Domain.Accounts
{
    public class BankReceiptViewModel
    {
        public BankReceiptHead Head { get; set; } = new();
        public List<BankReceiptDetail> Details { get; set; } = new();

        [JsonIgnore]
        public IFormFile? DocFile { get; set; }

        [JsonIgnore]
        public IEnumerable<Account>? Accounts { get; set; }

        [JsonIgnore]
        public IEnumerable<ProfitCentre>? ProfitCentres { get; set; }

        [JsonIgnore]
        public IEnumerable<AnalysisCode>? AnalysisCodes { get; set; }
    }

    //public class BankReceiptViewModel
    //{
    //    public BankReceiptHead Head { get; set; } = new();
    //    public List<BankReceiptDetail> Details { get; set; } = new();
    //    public IFormFile? DocFile { get; set; }

    //    // For Dropdowns
    //    public IEnumerable<Account>? Accounts { get; set; }
    //    public IEnumerable<ProfitCentre>? ProfitCentres { get; set; }
    //    public IEnumerable<AnalysisCode>? AnalysisCodes { get; set; }
    //}
}
