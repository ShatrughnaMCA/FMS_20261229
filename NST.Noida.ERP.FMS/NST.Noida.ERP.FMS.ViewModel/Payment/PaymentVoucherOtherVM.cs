
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentVoucherOtherVM
    {
        public PaymentVoucherOtherMasterVM PaymentVoucherOtherMasterVM { get; set; }
        public List<PaymentVoucherOtherDetailsVM> PaymentVoucherOtherDetailsVM { get; set; }

        public List<BankNameListVM> BankNameListVM { get; set; }
        public List<BankBranchNameListVM> BankBranchVM { get; set; }
        public List<COALedgerDetailVM> COALedgerDetailVM { get; set; }

        public List<ContractorVM> ContractorVM { get; set; }
    }

    public class VoucherInvoiceMasterVM
    {
        public int Id { get; set; }
        public Nullable<int> InvoiceRefId { get; set; }
        public string InvoiceCode { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string JobNo { get; set; }
        public string WorkRefCode { get; set; }
        public string BondReferenceNo { get; set; }
        public string WorkDescription { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> RevisedAmount { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<System.DateTime> ExtensionDate { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public Nullable<int> BillNo { get; set; }
        public Nullable<int> OrderNo { get; set; }
        public Nullable<int> DivisionRegisterNo { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> OrderId { get; set; }
        public string SanctionOfficer { get; set; }
        public string OfficerName { get; set; }
        public string FinancialYearCode { get; set; }
        public string VoucherCode { get; set; }
        public Nullable<int> VoucherRefId { get; set; }
        public string Narration { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public Nullable<decimal> EMD { get; set; }
        public Nullable<decimal> EPF { get; set; }
        public Nullable<decimal> ESI { get; set; }
        public Nullable<decimal> CommissionRate { get; set; }
        public Nullable<decimal> EmployerCommision { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> EstimatedBalance { get; set; }
        public Nullable<decimal> Compensation { get; set; }
        public Nullable<decimal> Allowance { get; set; }
        public Nullable<decimal> DebitAdjustment { get; set; }
        public Nullable<decimal> CreditAdjustment { get; set; }
        public string AdjustmentRemark { get; set; }
        public Nullable<decimal> TotalPaidAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }

        public Nullable<int> DepartmentId { get; set; }
        public string Division { get; set; }
        public string DivisionCode { get; set; }
        public string BondType { get; set; }
        public string InvoiceRefCode { get; set; }
        public string Status { get; set; }
        public string PartyName { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string Approver { get; set; }
        public Nullable<decimal> ApprovedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        //public Nullable<decimal> BudgetAmount { get; set; }
        //public Nullable<decimal> BudgetBalance { get; set; }
        //public Nullable<decimal> EstimatedBalance { get; set; }
       
        public string Message { get; set; }
        public string ActionType { get; set; }
        public string AmountInWords { get; set; }
        public Nullable<int> UserRefId { get; set; }

        public Nullable<int> ExpVoucherId { get; set; }
        public string ExpVoucherNo { get; set; }
        public Nullable<System.DateTime> ExpVoucherDate { get; set; }

        public List<VoucherInvoicePartyDetailVM> InvoicePartyList { get; set; }
    }

    public class VoucherInvoicePartyDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> InvoiceRefId { get; set; }
        public string InvoiceCode { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public Nullable<decimal> PayAmount { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string AmountInWords { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }
}
