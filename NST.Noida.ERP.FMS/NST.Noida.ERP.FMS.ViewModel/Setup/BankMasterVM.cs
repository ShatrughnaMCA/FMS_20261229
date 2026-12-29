using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BankMasterVM
    {
        public int bankId { get; set; }
        public string bankName { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string BankType { get; set; }
        public Nullable<bool> Is_Online { get; set; }
        public Nullable<bool> Is_Offline { get; set; }
        public Nullable<bool> Is_NGT { get; set; }
        public string BranchType { get; set; }

        public virtual ICollection<BranchMasterVM> BranchMasters { get; set; }
    }

    public class BankAccountViewModel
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
        
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public string ActionType { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }

}
