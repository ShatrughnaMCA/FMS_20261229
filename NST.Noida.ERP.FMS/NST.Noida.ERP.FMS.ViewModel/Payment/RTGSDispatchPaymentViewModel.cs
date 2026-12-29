using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class RTGSDispatchPaymentViewModel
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
        public string Message { get; set; }
    }

    public class RTGSDispatchMasterVM
    {
        public int Id { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public string LockId { get; set; }
        public string ChequeNumber { get; set; }
        public Nullable<decimal> ChequeAmount { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<bool> IsDispatched { get; set; }
        public Nullable<System.DateTime> DispatchDate { get; set; }
        public Nullable<int> DispatchNo { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public string ChequeContent { get; set; }
        public string Description { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string AmountInWords { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<System.DateTime> BankClearanceDate { get; set; }

        public string BankName { get; set; }
        public string BankCode { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
    }

    public class RTGSDispatchExtensionVM
    {
        public int Id { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public string LockId { get; set; }
        public Nullable<int> ApproverLevelId { get; set; }
        public string VirtualChequeNo { get; set; }
        public Nullable<System.DateTime> VirtualChequeDate { get; set; }
        public Nullable<decimal> ChequeAmount { get; set; }
        public Nullable<int> ApproverI { get; set; }
        public Nullable<System.DateTime> ApprovalIDate { get; set; }
        public Nullable<int> ApproveII { get; set; }
        public Nullable<System.DateTime> ApprovalIIDate { get; set; }
        public Nullable<int> ApproverIII { get; set; }
        public Nullable<System.DateTime> ApprovalIIIDate { get; set; }
        public Nullable<int> ApproverIV { get; set; }
        public Nullable<System.DateTime> ApprovalIVDate { get; set; }
        public Nullable<int> ApproverV { get; set; }
        public Nullable<System.DateTime> ApprovalVDate { get; set; }
        public string ApproverComment { get; set; }
        public Nullable<bool> IsDispatched { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }
        public string BankComment { get; set; }
        public Nullable<System.DateTime> BankPaymentDate { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApprovedLevelId { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }
}
