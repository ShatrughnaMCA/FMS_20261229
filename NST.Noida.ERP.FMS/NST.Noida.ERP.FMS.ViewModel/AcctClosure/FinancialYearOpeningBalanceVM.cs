namespace NST.Noida.ERP.FMS.ViewModel
{
    public class FinancialYearOpeningBalanceVM
    {
        public int FinancialYearOBId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? AccountTypeId { get; set; }
        public int? AccountHeadId { get; set; }
        public int? PrimaryAccountId { get; set; }
        public string AccountLedgerCode { get; set; }
        public decimal? OpeningBalance { get; set; }
        public decimal? NextYearOpeningBalance { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModefiedOn { get; set; }

        public COALedgerDetailVM COALedgerDetail { get; set; }
        public COALedgerDetailVM COALedgerDetail1 { get; set; }
        public FinancialYearVM FinancialYear { get; set; }
    }
}
