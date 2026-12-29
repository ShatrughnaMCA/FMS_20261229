
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetReportVM
    {
        public string WorkCode { get; set; }
        public string WorkHead { get; set; }
        public decimal? BudgetAmount { get; set; }
        public decimal? ActualAmount { get; set; }
        public decimal? Variance { get; set; }
    }

    public class SPBudgetSummaryVM
    {
        public Nullable<long> SNo { get; set; }
        public string FinancialYearCode { get; set; }
        public int FinancialYearId { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
    }

    public class USPBudgetSummaryReportVM
    {
        public int FinancialYearId { get; set; }
        public string FinancialYearCode { get; set; }
        public int PrimaryBudgetId { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetType { get; set; }
        public int WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public decimal BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public decimal EstimatedBudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBudgetBalance { get; set; }
    }
}
