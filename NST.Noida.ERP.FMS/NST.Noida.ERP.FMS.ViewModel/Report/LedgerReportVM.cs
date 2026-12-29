using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class LedgerReportVM
    {
        public Nullable<System.DateTime> vdate { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public int GlCode { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public string narration { get; set; }
        public string vno { get; set; }
    }
}
