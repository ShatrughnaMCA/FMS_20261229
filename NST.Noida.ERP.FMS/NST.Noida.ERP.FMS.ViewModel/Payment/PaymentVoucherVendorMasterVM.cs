
using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentVoucherVendorMasterVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public System.DateTime? VoucherDate { get; set; }
        public int? VendorCompanyCode { get; set; }
        public int? VendorCode { get; set; }
        public int? BankCode { get; set; }
        public string ChequeNumber { get; set; }
        public System.DateTime? ChequeDate { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedDate { get; set; }
        public int? PartyId { get; set; }
        public int? LedgerId { get; set; }
        public int? ModeOfPaymentCode { get; set; }
        public int? BranchLedgerCode { get; set; }
        public int? BranchCode { get; set; }
        public string UniqueTransactionNumber { get; set; }
        public bool? IsDispatch { get; set; }
        public int? LockID { get; set; }
        public string FinancialYearCode { get; set; }

        public string VendorName { get; set; }
        public string PartyCode { get; set; }
        public string Address { get; set; }
        public string AccountNo { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string PaymentBankName { get; set; }
        public string PaymentBranchName { get; set; }
        public string ModeOfPaymentName { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountPaid { get; set; }

        public int ExpenseVoucherCode { get; set; }
        public Nullable<DateTime> FromDate { get; set; }
        public Nullable<DateTime> ToDate { get; set; }
        public string Reason { get; set; }
        public string ReturnType { get; set; }

        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<DateTime> BankClearanceDate { get; set; }
        public string Narration { get; set; }
        public string RTGSLockId { get; set; }

        public BankMasterVM BankMaster { get; set; }
        public BranchMasterVM BranchMaster { get; set; }
        public PartyMasterVM PartyMaster { get; set; }
        public List<PaymentVoucherVendorDetailsVM> PaymentVoucherVendorDetails { get; set; }
    }

    public class PaymentVoucherMasterVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> VendorCompanyCode { get; set; }
        public Nullable<int> VendorCode { get; set; }
        public Nullable<int> BankId { get; set; }//
        public string BankCode { get; set; }//
        public string ChequeNumber { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public Nullable<int> BranchLedgerCode { get; set; }
        public Nullable<int> BranchId { get; set; }//
        public string TransactionRefNo { get; set; }//
        public Nullable<bool> IsDispatched { get; set; }//
        public Nullable<int> LockId { get; set; }//
        public string FinancialYearCode { get; set; }
        public Nullable<int> StatusId { get; set; }//
        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<System.DateTime> BankClearanceDate { get; set; }
        public string Narration { get; set; }

        //
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string PartyAddress { get; set; }
        public string AccountNo { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
      
        public string Status { get; set; }
        public string PaymentMode { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public string AmountInWords { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }

        public int? ReturnTypeId { get; set; }
        public string ReturnType { get; set; }
        public string ActionType { get; set; }
        public string Message { get; set; }
    }

    public class ReversePaymentVoucherVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> ExpVoucherCode { get; set; }
        public Nullable<int> PyVoucherCode { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> ChallanNo { get; set; }
        public Nullable<int> DrPartyId { get; set; }
        public string DrPartyName { get; set; }
        public string DrPartyCode { get; set; }
        public Nullable<int> DrBankId { get; set; }
        public Nullable<int> DrBranchId { get; set; }
        public string DrBankCode { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string ChequeNo { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<int> LockId { get; set; }
        public Nullable<int> CrPartyId { get; set; }
        public string CrPartyName { get; set; }
        public string CrPartyCode { get; set; }
        public Nullable<int> CrBankId { get; set; }
        public Nullable<int> CrBranchId { get; set; }
        public string CrBankCode { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string TransactionRefNo { get; set; }
        public Nullable<System.DateTime> TransactionDate { get; set; }
        public Nullable<decimal> DbAmount { get; set; }
        public Nullable<decimal> CrAmount { get; set; }
        public string Description { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string Narration { get; set; }
    }

    public class PaymentVoucherReversalVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TDSAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string Description { get; set; }
        public Nullable<int> ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<int> PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<int> ReVoucherCode { get; set; }
        public string ReVoucherNo { get; set; }
        public string ChequeNo { get; set; }
        public string LockId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public string ApproverRemarks { get; set; }
        public string ReferenceNo { get; set; }
        public Nullable<int> DivisionRegisterNo { get; set; }
        public Nullable<int> CentralAccountRegNo { get; set; }
        public string FinancialYear { get; set; }
        public string Narration { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public string Department { get; set; }
        public string Division { get; set; }
        public string LedgerName { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public string Status { get; set; }
        public string Approver { get; set; }
        public string Message { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }
}
