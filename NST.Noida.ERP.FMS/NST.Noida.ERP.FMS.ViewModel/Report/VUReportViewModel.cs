using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class VUPaymentVoucherSummaryVM
    {
        public string FinancialYear { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public Nullable<decimal> TotalTDS { get; set; }
        public Nullable<decimal> TotalGST { get; set; }
        public Nullable<decimal> TotalDeduction { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsExActive { get; set; }
        public Nullable<int> IsExApproved { get; set; }
        public string ProjectName { get; set; }
        public string ContractBond { get; set; }
        public int BondTypeId { get; set; }
        public string BondType { get; set; }
        public Nullable<int> PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> PyBankId { get; set; }
        public string PyBankName { get; set; }
        public Nullable<int> PyPartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<bool> IsPyDispatched { get; set; }
        public string PyChequeNo { get; set; }
        public Nullable<System.DateTime> PyChequeDate { get; set; }
        public Nullable<int> RTGS_Id { get; set; }
        public string LockId { get; set; }
        public Nullable<decimal> RTGS_Amount { get; set; }
        public string RTGS_ChequeNo { get; set; }
        public Nullable<System.DateTime> RTGS_ChequeDate { get; set; }
        public Nullable<bool> IsRTGS_Dispatched { get; set; }
        public Nullable<bool> IsRTGS_ChequePrinted { get; set; }
        public Nullable<System.DateTime> RTGS_VoucherDate { get; set; }
        public Nullable<System.DateTime> RTGS_Modified { get; set; }
        public string ExUserName { get; set; }
        public string ExUserFullName { get; set; }
        public string PyUserName { get; set; }
        public string PyUserFullName { get; set; }
        public Nullable<int> PyPendency { get; set; }
        public Nullable<int> PayDelayed { get; set; }
        public string PayStatus { get; set; }
        public string PayChequeNo { get; set; }
        public Nullable<System.DateTime> PaymentDate { get; set; }
    }

    public class VUWorkCodePMSBudgetBalanceVM
    {
        public int FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
        public int PrimaryBudgetId { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public string PrimaryAccount { get; set; }
        public Nullable<int> LedgerAccountId { get; set; }
        public string LedgerAccount { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetType { get; set; }
        public int WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> ApprovedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> EstimatedBudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBudgetBalance { get; set; }
        public Nullable<decimal> PMSBookingBudgetBalance { get; set; }
    }

    public class VUWorkCodeBudgetBalanceVM
    {
        public int FinancialYearId { get; set; }
        public string FinancialYearCode { get; set; }
        public int PrimaryBudgetId { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public string AccountHead { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public string PrimaryAccount { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntermediateAccountId { get; set; }
        public string IntermediateAccount { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; }
        public string DivisionalAccount { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetType { get; set; }
        public int WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public decimal BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> EstimatedBudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBudgetBalance { get; set; }
    }
}
