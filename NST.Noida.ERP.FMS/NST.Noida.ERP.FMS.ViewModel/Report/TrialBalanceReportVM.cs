
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class TrialBalanceReportVM
    {
    }

    public class TrialBalanceLedgerWiseVM
    {
        public int GLCODE { get; set; }
        public string SHORTNAME { get; set; }
        public string ACCOUNTNAME { get; set; }
        public decimal? DEBITCREDIT { get; set; }
    }

    public class TrialBalanceAcGroupWiseVM
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int ASGId { get; set; }
        public string ASGDesc { get; set; }
        public int GlCode { get; set; }
        public string ShortName { get; set; }
        public string AccountName { get; set; }
        public int SLId { get; set; }
        public string SLShortName { get; set; }
        public string SLAccountName { get; set; }
        public decimal? DebitCredit { get; set; }
    }

}
