using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class CashVoucherViewModel
    {
        public int ID { get; set; }
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Description { get; set; }
        public string RefVoucherCode { get; set; }
        public Nullable<int> AccountCategoryCode { get; set; }
        public Nullable<int> AccountHeadCode { get; set; }
        public Nullable<int> AccountCode { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> VendorCode { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> RegisterNo { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }

        public string Division { get; set; }
        public string AccountCategory { get; set; }
        public string AccountHead { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string VendorName { get; set; }
        public string ApproverName { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public Nullable<bool> IsActiveM { get; set; }
        public Nullable<bool> IsActiveD { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public string ActionType { get; set; }
        public string Message { get; set; }
    }

    public class CashVoucherMasterVM
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CashVoucherMasterVM()
        {
            this.CashVoucherDetails = new List<CashVoucherDetailVM>();
        }

        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Description { get; set; }
        public string RefVoucherCode { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> RegisterNo { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }

        public List<CashVoucherDetailVM> CashVoucherDetails { get; set; }
    }

    public class CashVoucherDetailVM
    {
        public int ID { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> AccountCategoryCode { get; set; }
        public Nullable<int> AccountHeadCode { get; set; }
        public Nullable<int> AccountCode { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> VendorCode { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }
}
