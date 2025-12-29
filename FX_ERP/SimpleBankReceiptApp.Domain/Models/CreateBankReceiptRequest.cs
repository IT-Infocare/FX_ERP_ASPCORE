using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankReceiptApp.Domain.Models
{
    public class CreateBankReceiptRequest
    {
        public BankReceiptHead Head { get; set; }
        public List<BankReceiptDetail> Details { get; set; }
    }
}
