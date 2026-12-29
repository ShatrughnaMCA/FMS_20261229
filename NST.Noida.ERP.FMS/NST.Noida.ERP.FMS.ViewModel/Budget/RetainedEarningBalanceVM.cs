using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class RetainedEarningBalanceVM
    {
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
    }
}
