using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class AccountLedgerVM
    {
        public int CategoryTypeId { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string DivisionalAccount { get; set; }
        public Decimal OpeningBalance { get; set; }
        public string Description { get; set; }
        public int AccountHeadId { get; set; }
        public int PrimaryAccountId { get; set; }
        public int IntermediateAccountId { get; set; }
        public int DivisionalAccountId { get; set; }
    }

    public class ChartOfAccountAddVM
    {
        public int CategoryTypeId { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string DivisionalAccount { get; set; }
        public Decimal OpeningBalance { get; set; }
        public string Description { get; set; }
        public int AccountHeadId { get; set; }
        public int PrimaryAccountId { get; set; }
        public int IntermediateAccountId { get; set; }
        public int DivisionalAccountId { get; set; }
    }
}
