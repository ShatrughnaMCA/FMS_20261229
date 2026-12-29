
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class AccountClosureVM
    {
        public int AccountClosureId { get; set; }
        public int ClosureYearId { get; set; }
        public System.DateTime ClosureIntiatedDate { get; set; }
        public System.DateTime? ClosureDate { get; set; }
        public bool? IsApproved { get; set; }
        public int? ApprovedBy { get; set; }
        public string Comment { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }

        public string ClosureStatus { get; set; }
        public string ClosureMsg { get; set; }
    }
}
