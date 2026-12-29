
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BranchMasterVM
    {
        public Nullable<int> bankId { get; set; }
        public Nullable<int> branchId { get; set; }
        public string branchName { get; set; }
        public string accountNumber { get; set; }
        public string IFSCcode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string Bank_BranchCode { get; set; }
        public Nullable<int> BranchLedgerId { get; set; }
        public string BranchType { get; set; }

        public string Prefix { get; set; }
        public string FixedAccountNumber { get; set; }
        public Nullable<bool> Is_NGT { get; set; }
        public string ActiveInactiveStatus { get; set; }
        public string OnlineChallanText { get; set; }
        public string OfflineChallanText { get; set; }
        public Nullable<bool> IsChallanAccount { get; set; }
        public Nullable<bool> IsDebitAccount { get; set; }
        public Nullable<bool> IsCreditAccount { get; set; }
        public Nullable<bool> IsAccountOffline { get; set; }
        public Nullable<bool> IsAccountOnline { get; set; }
    }
    public class BranchMasterVM_PIMS
    {
        public Nullable<int> bankId { get; set; }
        public int branchId { get; set; }
        public string branchName { get; set; }
        public string accountNumber { get; set; }
        public string IFSCcode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string createdBy { get; set; }
        public Nullable<System.DateTime> createdDate { get; set; }
        public string modifiedBy { get; set; }
        public Nullable<System.DateTime> modifiedDate { get; set; }
    }

    public class ChallanBankAccountVM
    {
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public Nullable<bool> IsBankActive { get; set; }
        public Nullable<bool> IsBranchActive { get; set; }
        public string BankAccountCode { get; set; }
        public Nullable<int> BranchLedgerId { get; set; }
        public string BankType { get; set; }
        public string BranchType { get; set; }
        public string Prefix { get; set; }
        public string FixedAccountNo { get; set; }
        public string ActiveInactiveStatus { get; set; }
        public string OnlineChallanText { get; set; }
        public string OfflineChallanText { get; set; }
        public Nullable<bool> IsNGTAccount { get; set; }
        public Nullable<bool> IsChallanAccount { get; set; }
        public Nullable<bool> IsDebitAccount { get; set; }
        public Nullable<bool> IsCreditAccount { get; set; }
        public Nullable<bool> IsAccountOffline { get; set; }
        public Nullable<bool> IsAccountOnline { get; set; }

        public string Message { get; set; }
    }
}
