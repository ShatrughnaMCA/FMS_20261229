using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class USP_TDSPaymentReportCAVM
    {
        public Nullable<int> SNo { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public string PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public string BondType { get; set; }
        public string BondNo { get; set; }
        public string ExVDescription { get; set; }
        public string PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public Nullable<decimal> TAXABLE_AMOUNT { get; set; }
        public Nullable<decimal> NET_PAYABLE { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> TOTAL_GST { get; set; }
        public Nullable<decimal> TOTAL_TDS { get; set; }
        public Nullable<decimal> TOTAL_DEDUCTION { get; set; }
        public Nullable<decimal> GROSS_AMOUNT { get; set; }
        public decimal WITHHELD { get; set; }
        public decimal PERMANENT { get; set; }
        public decimal LABOUR_CESS { get; set; }
        public decimal SECURITY { get; set; }
        public decimal CGST_TDS { get; set; }
        public decimal SGST_TDS { get; set; }
        public decimal IGST_TDS { get; set; }
        public decimal ADV_CPF { get; set; }
        public decimal BENOVALENT { get; set; }
        public decimal CPF { get; set; }
        public decimal CPF_ADVANCE { get; set; }
        public decimal DA_CPF { get; set; }
        public decimal DEFECT_TE_REPORT { get; set; }
        public decimal FORFEITED_ADVANCE { get; set; }
        public decimal GLIS { get; set; }
        public decimal GPF { get; set; }
        public decimal HRR { get; set; }
        public decimal LIC { get; set; }
        public decimal MED_ADVANCE { get; set; }
        public decimal MISC_DEDUCTION { get; set; }
        public decimal PENALTY { get; set; }
        public decimal RECOVERY_OF_TDS { get; set; }
        public decimal ROYALTY { get; set; }
        public decimal TRANSPORTATION { get; set; }
        public decimal VCPF { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string PaymentMode { get; set; }
        public string PyChequeNo { get; set; }
        public string RTGSChequeNo { get; set; }
        public string RTGSLockId { get; set; }
        public string PyAmount { get; set; }
        public Nullable<decimal> PyTotalAmount { get; set; }
        public string PyPaidAmount { get; set; }
        public Nullable<decimal> PyTotalPaid { get; set; }
        public string PyBankCode { get; set; }
        public string PyBankName { get; set; }
        public string PyBranchAddress { get; set; }
        public string PyAccountNo { get; set; }
        public string FinancialYear { get; set; }
    }

    public class GST_TDS_PaymentCAVM
    {
        public Nullable<int> SNO { get; set; }
        public int DIVISIONID { get; set; }
        public string DIVISION { get; set; }
        public Nullable<decimal> GROSS_AMOUNT { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> TOTAL_GST { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> NET_PAYABLE { get; set; }
        public Nullable<decimal> TOTAL_DEDUCTION { get; set; }
        public Nullable<decimal> CGST_TDS { get; set; }
        public Nullable<decimal> SGST_TDS { get; set; }
        public Nullable<decimal> IGST_TDS { get; set; }
        public Nullable<decimal> TOTAL_GST_TDS { get; set; }
        public Nullable<decimal> LABOUR_CESS { get; set; }
        public Nullable<decimal> SECURITY { get; set; }
        public Nullable<decimal> WITHHELD { get; set; }
        public Nullable<decimal> PERMANENT { get; set; }
        public Nullable<decimal> MISCELLANEOUS { get; set; }
        public Nullable<decimal> OTHER_DEDUCTION { get; set; }
    }

    public class USP_DivisionalFinancialReportVM
    {
        public Nullable<long> SNO { get; set; }
        public int DIVISIONID { get; set; }
        public string DIVISION { get; set; }
        public string ACCOUNTHEAD { get; set; }
        public Nullable<decimal> DEBIT { get; set; }
        public Nullable<decimal> CREDIT { get; set; }
        public Nullable<decimal> GROSS_AMOUNT { get; set; }
        public Nullable<decimal> PAYABLE_AMOUNT { get; set; }
    }

    public class USP_ExVoucherTransactionVM
    {
        public Nullable<long> SNo { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public string AccountHead { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
    }

    public class USP_GST_TDSPaymentReportVM
    {
        public Nullable<int> SNo { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public string PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public string BondType { get; set; }
        public string BondNo { get; set; }
        public string ExV_Description { get; set; }
        public string PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public Nullable<decimal> TAXABLE_AMOUNT { get; set; }
        public Nullable<decimal> NET_PAYABLE { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> TOTAL_GST { get; set; }
        public Nullable<decimal> TOTAL_TDS { get; set; }
        public Nullable<decimal> TOTAL_DEDUCTION { get; set; }
        public Nullable<decimal> GROSS_AMOUNT { get; set; }
        public decimal CGST_TDS { get; set; }
        public decimal SGST_TDS { get; set; }
        public decimal IGST_TDS { get; set; }
        public decimal TOTAL_GST_TDS { get; set; }
        public decimal LABOUR_CESS { get; set; }
        public decimal SECURITY { get; set; }
        public decimal WITHHELD { get; set; }
        public decimal PERMANENT { get; set; }
        public decimal MISCELLANEOUS { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string PaymentMode { get; set; }
        public string PyChequeNo { get; set; }
        public string RTGSChequeNo { get; set; }
        public string RTGSLockId { get; set; }
        public string PyAmount { get; set; }
        public Nullable<decimal> PyTotalAmount { get; set; }
        public string PyPaidAmount { get; set; }
        public Nullable<decimal> PyTotalPaid { get; set; }
        public string PyBankCode { get; set; }
        public string PyBankName { get; set; }
        public string PyBranchAddress { get; set; }
        public string PyAccountNo { get; set; }
        public string FinancialYear { get; set; }
    }

    public class USP_PyVoucherTransactionVM
    {
        public Nullable<long> SNo { get; set; }
        public Nullable<int> ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> PyPartyId { get; set; }
        public string PyChequeNo { get; set; }
        public Nullable<System.DateTime> PyChequeDate { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<decimal> PyVoucherAmount { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<System.DateTime> PaymentDueDate { get; set; }
        public Nullable<decimal> PyDueAmount { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string BankCode { get; set; }
        public Nullable<int> PyLockId { get; set; }
        public string RcLockId { get; set; }
        public string RcVoucherNo { get; set; }
        public string RcChequeNo { get; set; }
        public Nullable<decimal> RcChequeAmount { get; set; }
        public Nullable<System.DateTime> RcChequeDate { get; set; }
        public Nullable<bool> IsRcDispatched { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> DvRegisterNo { get; set; }
        public Nullable<int> CaRegisterNo { get; set; }
    }

    public class USP_RTGSPaymentDetailVM
    {
        public int Id { get; set; }
        public string RTGS_VoucherNo { get; set; }
        public Nullable<System.DateTime> RTGS_VoucherDate { get; set; }
        public string RTGS_LockId { get; set; }
        public string RTGS_ChequeNo { get; set; }
        public Nullable<decimal> RTGS_ChequeAmount { get; set; }
        public Nullable<System.DateTime> RTGS_ChequeDate { get; set; }
        public Nullable<bool> Is_RTGS_Dispatched { get; set; }
        public string RTGS_Description { get; set; }
        public Nullable<System.DateTime> RTGS_ModifiedOn { get; set; }
        public Nullable<bool> Is_RTGS_ChequePrinted { get; set; }
        public Nullable<System.DateTime> RTGS_ChequePrintDate { get; set; }
        public Nullable<int> PayModeId { get; set; }
        public Nullable<int> PayForTypeId { get; set; }
        public Nullable<int> RTGS_StatusId { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string BankCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> PyLockId { get; set; }
        public Nullable<bool> IsPyDispatched { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<System.DateTime> BankClearanceDate { get; set; }
        public string PyTransactionRefNo { get; set; }
        public Nullable<int> PyStatusId { get; set; }
        public Nullable<decimal> PyAmount { get; set; }
        public Nullable<decimal> PyPaidAmount { get; set; }
        public string AmountInWords { get; set; }
        public string UTRNo { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<int> PyPartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string PartyAddressI { get; set; }
        public string PartyAddressII { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string PartyBankName { get; set; }
        public string PartyBankBranch { get; set; }
        public string PartyIFSC { get; set; }
        public string PartyAccountNo { get; set; }
        public string FinancialYearCode { get; set; }
    }

    public class USP_ProjectPaymentSummaryReportVM
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string ProjectName { get; set; }
        public string ContractBond { get; set; }
        public Nullable<decimal> TenderAmount { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> NITAmount { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> RevisedBondAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public Nullable<decimal> SecurityAmount { get; set; }
        public Nullable<decimal> WithheldAmount { get; set; }
        public Nullable<decimal> Permanent { get; set; }
        public Nullable<decimal> Miscellaneous { get; set; }
        public Nullable<decimal> Penalty { get; set; }
        public Nullable<decimal> ClosureAmount { get; set; }
        public Nullable<decimal> TotalUptoDateAmount { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
    }

    public class USP_WorkSupplyOrderSummaryReportVM
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public string OrderType { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> VarationAmount { get; set; }
        public Nullable<decimal> OrderAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public Nullable<decimal> EPFAmount { get; set; }
        public Nullable<decimal> ESIAmount { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
    }

    public class USP_BudgetDivisionalReportVM
    {
        public int PrimaryBudgetId { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
    }

    public class USP_PropertyLedgerSummaryVM
    {
        public Nullable<int> RegistrationId { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string Allottee { get; set; }
        public string GSTNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public string ReceiptNo { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public string LedgerHead { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public string Description { get; set; }
    }

    public class USP_ReceiptDetailReportByAmountVM
    {
        public Nullable<int> SNo { get; set; }
        public int ReceiptId { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public string ChallanId { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<decimal> ReceiptAmount { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public string Applicant { get; set; }
        public string PropertyNo { get; set; }
        public string GSTNo { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public int BranchId { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountNo { get; set; }
        public string BankReferenceNo { get; set; }
        public string ReceiptMode { get; set; }
    }

    public class USP_BudgetTypePaymentReportVM
    {
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetType { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
    }

    public class USP_DivisionalBudgetTypePaymentVM
    {
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetType { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
    }

    public class USP_DivisionalWorkCodeBudgetTypePaymentVM
    {
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetType { get; set; }
        public Nullable<int> WorkId { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public decimal BudgetExpense { get; set; }
    }

    public class USP_OutsourcingPaymentSummaryVM
    {
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
    }

    public class USP_OutsourcingPaymentReportVM
    {
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
    }

    public class USP_RTGSSummaryReportVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public string LockId { get; set; }
        public string ChequeNo { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<bool> IsDispatched { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public Nullable<System.DateTime> PaymentDate { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string FinancialYear { get; set; }
    }

    public class USP_ChequeSummaryReportVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public string LockId { get; set; }
        public string ChequeNo { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<bool> IsDispatched { get; set; }
        public Nullable<System.DateTime> PaymentDate { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<System.DateTime> BankClearanceDate { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public int BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string FinancialYear { get; set; }
    }

    public class USP_TDSPayableReportVM
    {
        public Nullable<int> SNo { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public string BondType { get; set; }
        public string BondNo { get; set; }
        public string ExV_Description { get; set; }
        public string PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public Nullable<decimal> TAXABLE_AMOUNT { get; set; }
        public Nullable<decimal> TOTAL_GST { get; set; }
        public Nullable<decimal> TOTAL_TDS { get; set; }
        public Nullable<decimal> GROSS_AMOUNT { get; set; }
        public Nullable<decimal> NET_PAYABLE { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public decimal CGST_TDS { get; set; }
        public decimal SGST_TDS { get; set; }
        public decimal IGST_TDS { get; set; }
        public decimal TOTAL_GST_TDS { get; set; }
        public decimal LABOUR_CESS { get; set; }
        public string FinancialYear { get; set; }
    }

    public class USP_GSTPaymentReportVM
    {
        public Nullable<int> SNo { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public string BondType { get; set; }
        public string BondNo { get; set; }
        public string ExV_Description { get; set; }
        public string PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public Nullable<decimal> TAXABLE_AMOUNT { get; set; }
        public Nullable<decimal> TOTAL_GST { get; set; }
        public Nullable<decimal> TOTAL_TDS { get; set; }
        public Nullable<decimal> GROSS_AMOUNT { get; set; }
        public Nullable<decimal> NET_PAYABLE { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public decimal CGST_TDS { get; set; }
        public decimal SGST_TDS { get; set; }
        public decimal IGST_TDS { get; set; }
        public decimal TOTAL_GST_TDS { get; set; }
        public decimal LABOUR_CESS { get; set; }
        public string FinancialYear { get; set; }
        public string InvoiceCode { get; set; }
    }

    public class USP_GSTChallanReceiptVM
    {
        public string ChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string Sector { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string Applicant { get; set; }
        public string Address { get; set; }
        public string GSTNo { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public string BankRefNo { get; set; }
        public string Description { get; set; }
    }

    public class USP_TDS_SummaryReportVM
    {
        public Nullable<int> DivisionId { get; set; }
        public string DivisionName { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> C192A { get; set; }
        public Nullable<decimal> C194A { get; set; }
        public Nullable<decimal> C194C { get; set; }
        public Nullable<decimal> C194H { get; set; }
        public Nullable<decimal> C194I { get; set; }
        public Nullable<decimal> C194J { get; set; }
        public Nullable<decimal> C194Q { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> CGST_TDS { get; set; }
        public Nullable<decimal> SGST_TDS { get; set; }
        public Nullable<decimal> IGST_TDS { get; set; }
        public Nullable<decimal> LABOUR_CESS { get; set; }
    }

    public class USP_AdministrativeExpenseReportVM
    {
        public string FinancialYear { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNumber { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNumber { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public string BankAccountCode { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string ContractBondNo { get; set; }
        public string Description { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> ExGrossAmount { get; set; }
        public Nullable<decimal> PyGrossAmount { get; set; }
        public Nullable<decimal> PyAmount { get; set; }
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public string OrderType { get; set; }
        public Nullable<int> BillNo { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public string InvoiceCode { get; set; }
        public Nullable<int> DvRegisterNo { get; set; }
        public Nullable<int> CARegisterNo { get; set; }
        public string ChequeCode { get; set; }
    }

    public class USP_AdministrativeExpenseSummaryReportVM
    {
        public Nullable<int> SNo { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> ExGrossAmount { get; set; }
        public Nullable<decimal> PyGrossAmount { get; set; }
        public Nullable<decimal> PyAmount { get; set; }
        public Nullable<int> Total { get; set; }
    }

    public class USP_ChallanStatusReportVM
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<int> RefTypeId { get; set; }
        public string ReferenceType { get; set; }
        public Nullable<int> TotalChallan { get; set; }
        public Nullable<int> PaidChallan { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<int> NotPaidChallan { get; set; }
        public Nullable<decimal> NotPaidAmount { get; set; }
    }
}
