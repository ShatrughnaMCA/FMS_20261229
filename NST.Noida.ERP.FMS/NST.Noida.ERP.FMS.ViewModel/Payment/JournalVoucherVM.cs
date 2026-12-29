
using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class JournalVoucherVM
    {
        public JournalVoucherMasterVM JournalVoucherMasterVM { get; set; }
        public List<JournalVoucherDetailsVM> JournalVoucherDetailsVM { get; set; }
        public List<COALedgerDetailVM> COALedgerDetailVM { get; set; }
        public List<JournalVoucherMasterVM> JournalVoucherNumbers { get; set; }
        public List<BankNameListVM> BankNameListVM { get; set; }
        public List<BankBranchNameListVM> BankBranchVM { get; set; }
        public List<ConfigurationVM> ModeOfPaymentVM { get; set; }
        public List<PartyMasterVM> PartyMasterVM { get; set; }
    }

    public class JournalVoucherViewModel
    {
        public int VoucherCode { get; set; }
        public Nullable<int> VendorId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> ModeOfPaymentCode { get; set; }
        public Nullable<int> ReferenceVoucherCode { get; set; }
        public Nullable<int> IsApproved { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<int> IsChildCreated { get; set; }
        public Nullable<int> RegisterReferenceNo { get; set; }
        
        public string VoucherNumber { get; set; }
        public string Division { get; set; }
        public string WorkCode { get; set; }
        public string LedgerName { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string Description { get; set; }
        public string JVMasterDescription { get; set; }
        public string JVDetailDescription { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string ModeOfPayment { get; set; }
        public string TypeEntry { get; set; }
        public string Remarks { get; set; }
        public string EntryType { get; set; }
        public string FinancialYearCode { get; set; }
        public string ModeOfPaymentDetail { get; set; }
        
        public Nullable<bool> IsActive { get; set; }

        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<decimal> TotalDebit { get; set; }
        public Nullable<decimal> TotalCredit { get; set; }
    }
}
