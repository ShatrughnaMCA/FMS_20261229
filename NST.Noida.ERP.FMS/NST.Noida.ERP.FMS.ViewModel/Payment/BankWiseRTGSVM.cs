using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BankWiseRTGSVM
    {
        public int ID { get; set; }
        public string VoucherNumber { get; set; }
        public string LockID { get; set; }
        public string ChequeNumber { get; set; }
        public decimal? ChequeAmount { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public int? BranchId { get; set; }
        public bool? IsDispatch { get; set; }
        public string Description { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public string ChequeContent { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> PayModeId { get; set; }
        public Nullable<int> PayForTypeId { get; set; }
        public string PartyCode { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string FinancialYearCode { get; set; }
        public int? BankId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public BankBranchNameListVM BranchMaster { get; set; }
        public List<PaymentVoucherVendorMasterVM> PaymentVoucherVendorMasters { get; set; }
    }

    public class ChequeIssueRTGSDispatchVM
    {
        public int ID { get; set; }
        public string VoucherNumber { get; set; }
        public string LockID { get; set; }
        public string ChequeNumber { get; set; }
        public Nullable<decimal> ChequeAmount { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<bool> IsDispatch { get; set; }
        public string Description { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public string ChequeContent { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> PayModeId { get; set; }
        public Nullable<int> PayForTypeId { get; set; }
        public string PartyCode { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string FinancialYearCode { get; set; }
        public int? BankId { get; set; }
        public Nullable<int> DispatchNo { get; set; }
        public Nullable<System.DateTime> DispatchDate { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<System.DateTime> BankClearanceDate { get; set; }

        public Nullable<System.DateTime> FromDate { get; set; }
        public Nullable<System.DateTime> ToDate { get; set; }

        public BankBranchNameListVM BranchMaster { get; set; }
        public List<PaymentVoucherVendorMasterVM> PaymentVoucherVendorMasters { get; set; }
    }

    public class ChequeDispatchViewModel
    {
        public int ID { get; set; }
        public Nullable<int> ExVoucherCode { get; set; }
        public Nullable<int> PyVoucherCode { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> PayModeId { get; set; }
        public Nullable<int> PayForTypeId { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> RtgsChequeId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> BankCode { get; set; }
        public Nullable<int> BranchCode { get; set; }
        public Nullable<int> BranchLedgerCode { get; set; }

        public string VoucherNumber { get; set; }
        public string PyVoucherNo { get; set; }
        public string ExVoucherNo { get; set; }
        public string LockID { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string ChequeNumber { get; set; }
        public string CancelledChequeNo { get; set; }
        public string BankReferenceNo { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public string ChequeContent { get; set; }
        public string AmountInWords { get; set; }
        public string ApproverI { get; set; }
        public string ApproverII { get; set; }
        public string PayMode { get; set; }
        public string PayForType { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string FinancialYearCode { get; set; }
        public string ChequeType { get; set; }
        public string RequestorNotes { get; set; }
        public string ApproverNotes { get; set; }
        public string BankBranchCode { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string Division { get; set; }
        public string Narration { get; set; }
        public string FirstAuth { get; set; }
        public string SecondAuth { get; set; }
        public string ActionType { get; set; }
        public string Message { get; set; }

        public Nullable<decimal> ChequeAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }

        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<System.DateTime> CancelledChequeDate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<System.DateTime> FromDate { get; set; }
        public Nullable<System.DateTime> ToDate { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public Nullable<System.DateTime> DispatchDate { get; set; }
        public Nullable<System.DateTime> RequestDate { get; set; }
        public Nullable<System.DateTime> BankClearanceDate { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }

        public Nullable<bool> IsDispatch { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }

        public List<int?> IdList { get; set; }
        public List<ChequeDispatchViewModel> ChequeList { get; set; }
        public BankBranchNameListVM BranchMaster { get; set; }
        public List<PaymentVoucherVendorMasterVM> PaymentVoucherVendorMasters { get; set; }
    }

    public class RTGSPaymentViewModel
    {
        public int Id { get; set; }
        public string RTGS_VoucherNo { get; set; }
        public string RTGS_LockId { get; set; }
        public string RTGS_ChequeNo { get; set; }
        public Nullable<decimal> RTGS_ChequeAmount { get; set; }
        public Nullable<DateTime> RTGS_ChequeDate { get; set; }
      
        public Nullable<bool> Is_RTGS_Dispatched { get; set; }
        public string RTGS_Description { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public string ChequeContent { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> PayModeId { get; set; }
        public Nullable<int> PayForTypeId { get; set; }
        public string PartyCode { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> DispatchNo { get; set; }
        public Nullable<System.DateTime> DispatchDate { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<System.DateTime> BankClearanceDate { get; set; }
        public string FinancialYearCode { get; set; }

        public int? BankId { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public int? ActionTypeId { get; set; }
        public string ActionType { get; set; }
        public string Message { get; set; }
        public string AmountInWords { get; set; }
    }

    //API Payment
    public class RTGSPaymentApiModel
    {
        public int Id { get; set; }
        public string VoucherNo { get; set; }
        public string LockId { get; set; }
        public string ChequeNo { get; set; }
        public Nullable<decimal> ChequeAmount { get; set; }
        public string AmountInWords { get; set; }
        public Nullable<DateTime> ChequeDate { get; set; }
        public int? BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public Nullable<int> PaymentModeId { get; set; }    
        public string PaymentMode { get; set; }
        public string Message { get; set; }
        public string FinancialYearCode { get; set; }
       
        public List<PartyPaymentApiModel> PartyPaymentVoucherList { get; set; }
    }

    public class PartyPaymentApiModel
    {
        public int VoucherCode { get; set; }
        public string VoucherNo { get; set; }
        public System.DateTime? VoucherDate { get; set; }
        public int? RTGSId { get; set; }
        public int? PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public decimal? Amount { get; set; }
        public string AmountInWords { get; set; }
        public string UTRNo { get; set; }
        public System.DateTime? PaymentDate { get; set; }
        public bool? IsPaidByBank { get; set; }
        public string Message { get; set; }
        public string FinancialYearCode { get; set; }
    }
}
