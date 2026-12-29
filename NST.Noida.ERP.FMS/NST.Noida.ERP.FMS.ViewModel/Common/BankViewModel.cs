using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BankViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> BranchLedgerId { get; set; }
        public Nullable<int> ReceiptRefId { get; set; }
        public Nullable<int> ChallanTypeId { get; set; }

        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSCcode { get; set; }
        public string BanksBranchCode { get; set; }
        public string BankType { get; set; }
        public string BranchType { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public string FixedAccountNumber { get; set; }
        public string OnlineChallanText { get; set; }
        public string OfflineChallanText { get; set; }
        public string PaymentMode { get; set; }

        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsOnline { get; set; }
        public Nullable<bool> IsOffline { get; set; }
        public Nullable<bool> IsNGT { get; set; }
        public Nullable<bool> IsChallanAccount { get; set; }
        public Nullable<bool> IsDebitAccount { get; set; }
        public Nullable<bool> IsCreditAccount { get; set; }
        public Nullable<bool> IsAccountOffline { get; set; }
        public Nullable<bool> IsAccountOnline { get; set; }

        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }

    public class ApiBankViewModel
    {
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> BranchLedgerId { get; set; }
        
        public string BankName { get; set; }
        public string BankType { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public string BankCode { get; set; }
        public string BranchType { get; set; }
        public string BranchCode { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public string FixedAccountNo { get; set; }
        public string OnlineChallanText { get; set; }
        public string OfflineChallanText { get; set; }
        public Nullable<bool> IsChallanAccount { get; set; }
        public Nullable<bool> IsDebitAccount { get; set; }
        public Nullable<bool> IsCreditAccount { get; set; }
        public Nullable<bool> IsAccountOffline { get; set; }
        public Nullable<bool> IsAccountOnline { get; set; }
    }
}
