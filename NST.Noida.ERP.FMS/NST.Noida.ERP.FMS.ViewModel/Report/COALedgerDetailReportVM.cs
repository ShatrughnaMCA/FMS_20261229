using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public partial class COALedgerDetailReportVM
    {
        public string AccountCategory { get; set; }
        public string AccountCategoryCode { get; set; }
        public string AccountHead { get; set; }
        public string AccountHeadCode { get; set; }
        public string PrimaryAccount { get; set; }
        public string PriamryAccountCode { get; set; }
        public string IntermediateAccount { get; set; }
        public string IntermediateAccountCode { get; set; }
        public string DivisionalAccount { get; set; }
        public string DivisionalAccountCode { get; set; }
    }
}
