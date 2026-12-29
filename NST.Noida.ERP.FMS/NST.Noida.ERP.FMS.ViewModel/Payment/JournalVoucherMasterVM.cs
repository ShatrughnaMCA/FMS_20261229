using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class JournalVoucherMasterVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string Description { get; set; }
        public Nullable<int> Status { get; set; }

        public Nullable<int> CreatedBy { get; set; }

        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }

        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public Nullable<int> ModeOfPaymentCode { get; set; }
        public string ModeOfPaymentDetail { get; set; }
        public Nullable<int> ReferenceVoucherCode { get; set; }

        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string ModeOfPayment { get; set; }

        public string TypeEntry { get; set; }
        public Nullable<int> IsApproved { get; set; }
        public Nullable<int> ApprovedBy { get; set; } 
        public string Remarks { get; set; }
        public int IsChildCreated { get; set; }
        public string EntryType { get; set; }

        public Nullable<int> VendorCode { get; set; }
        public string VendorName { get; set; }

        public Nullable<int> DivisionId { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public string FinancialYearCode { get; set; }
        public string Division { get; set; }
        public Nullable<int> RegisterReferenceNo { get; set; }

        public Nullable<decimal> TotalDebit { get; set; }
        public Nullable<decimal> TotalCredit { get; set; }
    }
}
