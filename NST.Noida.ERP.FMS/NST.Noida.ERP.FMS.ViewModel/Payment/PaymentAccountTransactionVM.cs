using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentAccountTransactionVM
    {
        public int AccountID { get; set; }
        public string AccontName { get; set; }
        public decimal? Credit { get; set; }
        public decimal? Debit { get; set; }
        public decimal? ModifiedCredit { get; set; }
        public decimal? ModifiedDebit { get; set; }
        public string Remark { get; set; }
    }
}
