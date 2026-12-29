using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ExpenseVoucherMasterVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public Nullable<int> ContractorVendorCode { get; set; }
        public Nullable<int> PaymentTerm { get; set; }
        public string InvoicePDFPath { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public Nullable<double> AmountII { get; set; }
        public Nullable<double> NetPayableII { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> IsApproved { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public string Remarks { get; set; }
        public string ReferenceNumber { get; set; }
        public string ContractorVendorName { get; set; }

        public Nullable<int> PartyId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> ProjectID { get; set; }

        public string Department { get; set; }
        public string SubDepartment { get; set; }
        public string PaymentType { get; set; }
        public Nullable<int> ReferenceVoucherCode { get; set; }
        public string EntryType { get; set; }

        public Nullable<int> IsChildCreated { get; set; }
        public string TypeEntry { get; set; }
        public bool IsPayment { get; set; }
        public string IsPaid { get; set; }
         
        public string TaxApplicableType { get; set; }

        public string ProjectType { get; set; }

        public Nullable<int> IsParentHaveChild { get; set; }

        public Nullable<int> BookingId { get; set; }
        public Nullable<decimal> Security { get; set; }
        public Nullable<decimal> MiscellaneousDeposit { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<decimal> OtherDeductionOrRecoveryAmount { get; set; }

        public Nullable<double> CGSTOutput { get; set; }
        public Nullable<double> SGSTOutput { get; set; }
        public Nullable<double> IGSTOutput { get; set; }

        public Nullable<int> RoleId { get; set; }
        public Nullable<int> RoleAllowForApprove { get; set; }
        public Nullable<bool> IsLastApprover { get; set; }
        public string AllStatusHistory { get; set; }

        public Nullable<bool> IsWorkCode { get; set; }

        public Nullable<bool> IsVoucherGenerated { get; set; }

        public Nullable<int> SubDepartmentId { get; set; }
        public Nullable<decimal> TDSTotal { get; set; }
        public Nullable<decimal> OtherDeductionTotal { get; set; }
        public Nullable<int> VoucherTypeId { get; set; }
        public Nullable<int> ProjectOrderTypeId { get; set; }
        public string FYCode { get; set; }
        public Nullable<int> DivisionRegisterNo { get; set; }
        public Nullable<int> CentralAccountRegisterNo { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> TotalGST { get; set; }
        public string Narration { get; set; }
        public string VoucherType { get; set; }
    }

    public class VoucherMasterViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> ExVoucherCode { get; set; }
        public Nullable<int> PyVoucherCode { get; set; }
        public Nullable<int> DivisionCode { get; set; }
        public Nullable<int> ExVoucherStatusId { get; set; }
        public Nullable<int> ExVoucherApproverId { get; set; }
        public Nullable<int> PyVoucherStatusId { get; set; }
        public Nullable<int> PyVoucherApproverId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public Nullable<int> ContractorVendorCode { get; set; }
        public Nullable<int> VendorCompanyCode { get; set; }
        public Nullable<int> VendorCode { get; set; }
        public Nullable<int> BankCode { get; set; }
        public Nullable<int> PaymentTerm { get; set; }
        public Nullable<int> IsApproved { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> LedgerCode { get; set; }
        public Nullable<int> ProjectId { get; set; }
        //public Nullable<int> IsParentHaveChild { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> ReferenceVoucherCode { get; set; }
        //public Nullable<int> IsChildCreated { get; set; }
        public Nullable<int> RoleId { get; set; }
        //public Nullable<int> RoleAllowForApprove { get; set; }
        public Nullable<int> BookingId { get; set; }
        public Nullable<int> SubDepartmentId { get; set; }
        public Nullable<int> ModeOfPaymentCode { get; set; }
        public Nullable<int> BranchLedgerCode { get; set; }
        public Nullable<int> BranchCode { get; set; }
        public Nullable<int> LockId { get; set; }
        public Nullable<int> PaymentStatusId { get; set; }
        public Nullable<int> AccountHeadCode { get; set; }
        public Nullable<int> ITSectionCode { get; set; }
        public Nullable<int> DeductionId { get; set; }
        public Nullable<int> ApprovalStatusId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        //public Nullable<int> WorkCode { get; set; }
        public Nullable<int> VoucherTypeId { get; set; }
        public Nullable<int> ProjectOrderTypeId { get; set; }
        public Nullable<int> RefereceVoucherCode { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> PayStatusId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> PayForTypeId { get; set; }
        public Nullable<int> DivisionRegisterNo { get; set; }
        public Nullable<int> CentralAccountRegisterNo { get; set; }
        public Nullable<int> UserRefId { get; set; }

        public string VoucherNumber { get; set; }
        public string ExVoucherNumber { get; set; }
        public string PyVoucherNumber { get; set; }
        public string PyVoucherLockId { get; set; }
        public string ChequeNumber { get; set; }
        public string Remarks { get; set; }
        public string ReferenceNumber { get; set; }
        public string ContractorVendorName { get; set; }
        public string VendorName { get; set; }
        public string Department { get; set; }
        public string SubDepartment { get; set; }
        public string EntryType { get; set; }
        public string TypeEntry { get; set; }
        public string InvoicePDFPath { get; set; }
        public string Description { get; set; }
        public string IsPaid { get; set; }
        public string TaxApplicableType { get; set; }
        public string ProjectType { get; set; }
        public string DivisionName { get; set; }
        public string ExVoucherStatus { get; set; }
        public string ExVoucherApprover { get; set; }
        public string PyVoucherStatus { get; set; }
        public string PyVoucherApprover { get; set; }
        public string AllStatusHistory { get; set; }
        public string UniqueTransactionNumber { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string LedgerName { get; set; }
        public string DeductionName { get; set; }
        public string Reason { get; set; }
        public string AmountInWords { get; set; }
        public string WorkCodeText { get; set; }
        public string WorkCodeName { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string PartyCode { get; set; }
        public string AccountHeadName { get; set; }
        public string FinancialYearCode { get; set; }
        public string PaymentMode { get; set; }
        public string RTGSLockId { get; set; }
        public string ChequeContent { get; set; }
        public string AccountNo { get; set; }
        public string PartyName { get; set; }
        public string Narration { get; set; }
        public string WorkName { get; set; }
        public string ContractBondNo { get; set; }
        public string PartyBankName { get; set; }
        public string PartyBankBranchAddress { get; set; }
        public string PartyBankIFSCCode { get; set; }
        public string PartyBankAccountNo { get; set; }
        public string PartyGSTNo { get; set; }
        public string PartyPAN { get; set; }
        public string VoucherType { get; set; }
        public string OrderType { get; set; }
        public string Approver { get; set; }
        public string UserName { get; set; }

        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<System.DateTime> PaymentDueDate { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }

        public bool IsPayment { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsLastApprover { get; set; }
        public Nullable<bool> IsWorkCode { get; set; }
        public Nullable<bool> IsVoucherGenerated { get; set; }
        public Nullable<bool> IsDispatched { get; set; }
        public Nullable<bool> IsPartialPaid { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }

        public Nullable<decimal> Security { get; set; }
        public Nullable<decimal> MiscellaneousDeposit { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<decimal> OtherDeductionOrRecoveryAmount { get; set; }
        public Nullable<decimal> TDSTotal { get; set; }
        public Nullable<decimal> OtherDeductionTotal { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<decimal> DueAmount { get; set; }
        public Nullable<decimal> CGSTAmount { get; set; }
        public Nullable<decimal> SGSTAmount { get; set; }
        public Nullable<decimal> IGSTAmount { get; set; }
        public Nullable<decimal> TDSAmount { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public Nullable<decimal> TotalDeduction { get; set; }
        public Nullable<decimal> ChequeAmount { get; set; }
        public Nullable<decimal> TotalGST { get; set; }

        public Nullable<double> AmountII { get; set; }
        public Nullable<double> NetPayableII { get; set; }
        public Nullable<double> CGSTOutput { get; set; }
        public Nullable<double> SGSTOutput { get; set; }
        public Nullable<double> IGSTOutput { get; set; }
       
        public List<ExpenseTransactionVM> TransactionList { get; set; }
    }

    public class ProjectInfoViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> ContractorCode { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<int> ProjectCategoryId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectJobCode { get; set; }
        public string ProjectDuration { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public string FinancialYear { get; set; }
        public string Address { get; set; }
        public string WorkCode { get; set; }
        public string BondNo { get; set; }
        public string ContractBondNo { get; set; }


        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<System.DateTime> TenderDate { get; set; }
        public Nullable<System.DateTime> ClosureDate { get; set; }

        public Nullable<decimal> EstimatedCost { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> ContractorBondAmount { get; set; }
        public Nullable<decimal> ClosureAmount { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }

        public string EngineerName { get; set; }
        public string AssistantEngineer { get; set; }
        public string JuniorEngineer { get; set; }
       
        public Nullable<bool> IsApproved { get; set; }

    }

    public class AccountCodeViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ExpenseVoucherId { get; set; }
        public Nullable<int> AccountCode { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> IncomeTaxId { get; set; }
        public Nullable<int> DeductionId { get; set; }
        public Nullable<int> DeductionMasterId { get; set; }
        public Nullable<int> SectionId { get; set; }

        public string AccountLedgerCode { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string WorkCode { get; set; }
        public string Department { get; set; }
        public string DivisionName { get; set; }
        public string LedgerName { get; set; }
        public string SectionCode { get; set; }
        public string SectionName { get; set; }
        public string ITSectionName { get; set; }
        public string NatureOfPayment { get; set; }
        public string DeductionName { get; set; }
        public string DeductionType { get; set; }
        public string ReasonForDeduction { get; set; }
        public string Description { get; set; }

        public Nullable<decimal> TDSRate { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
    }

    public class ExpenseTransactionVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> VoucherId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public string VoucherNumber { get; set; }
        public string AccountHead { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
    }

    public class TDSTypeMasterVM
    {
        public int Id { get; set; }
        public int SectionId { get; set; }
        public string SectionCode { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> TDSRate { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }
}
