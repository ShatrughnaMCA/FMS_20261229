
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class AccountClosureTransVM
    {
        public int AccountClosureTransId { get; set; }
        public int? AccountClosureId { get; set; }
        public int? AccountId { get; set; }
        public bool? IsVerified { get; set; }
        public string Comment { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }
       
        public string ScheduleNumber { get; set; }
        public string PrimaryAccount { get; set; }
        public string AccountHead { get; set; }
        public decimal? LedgerAmount { get; set; }
        public int PrimaryAccountId { get; set; }
    }
}
