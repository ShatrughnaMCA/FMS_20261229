
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class WorkCodeBudgetTransferReportVM
    {
        public int? DepartmentId { get; set; }
        public int WorkCircleId { get; set; }
        public string Workcircle { get; set; }
        public int? WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string TransferNarration { get; set; }
        public System.DateTime? TransferDate { get; set; }
        public string WorkCodeDescription { get; set; }
        public decimal? CreditAmount { get; set; }
        public decimal? DebitAmount { get; set; }
    }
}
