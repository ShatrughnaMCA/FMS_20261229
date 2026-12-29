
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BalanceSheetReportVM
    {
        public string AccountHead { get; set; }
        public int? PrimaryAccountId { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string DivisionalAccount { get; set; }
        public string ScheduleNumber { get; set; }
        public decimal? CurrentYearLedgerAmount { get; set; }
        public decimal? CurrentYearGroupAmount { get; set; }
        public decimal? PreviousYearLedgerAmount { get; set; }
        public decimal? PreviousYearGroupAmount { get; set; }
    }
}
