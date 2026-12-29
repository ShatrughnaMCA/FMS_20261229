
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PIRReportVM
    {
        public int? AccountHeadId { get; set; }
        public string AccountHeadName { get; set; }
        public int? PrimaryAccountHeadId { get; set; }
        public string PrimaryAccountHeadName { get; set; }
        public int? IntermidiateAccountHeadId { get; set; }
        public string IntermidiateAccountHeadName { get; set; }
        public string Description { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public decimal? DebitAmount { get; set; }
        public decimal? CreditAmount { get; set; }
    }

    public partial class USPDivisionalDetailPIReportVM
    {
        public int FinancialYearId { get; set; }
        public string FinancialYearCode { get; set; }
        public int PrimaryBudgetId { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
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
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
    }

    public class USPDepartmentByHeadPIReportVM
    {
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public string ReceiptSubHead { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
    }

    public class USPDepartmentMasterPIReportVM
    {
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
    }
}
