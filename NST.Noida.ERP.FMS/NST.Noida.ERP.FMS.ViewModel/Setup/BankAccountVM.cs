
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BankAccountVM
    {
        public string Bank_NameId { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string Branch_NameId { get; set; }
        public string AccountNum { get; set; }
        public string IFSCCode { get; set; }
        public string Bank_BranchCode { get; set; }
        public bool IsActive { get; set; }
    }

    public class BankLedgerIds
    {
        public int AccountCategoryId { get; set; }
        public int AccountHeadId { get; set; }
        public int PrimaryAccountId { get; set; }
        public int IntermediateId { get; set; }
    }
}
