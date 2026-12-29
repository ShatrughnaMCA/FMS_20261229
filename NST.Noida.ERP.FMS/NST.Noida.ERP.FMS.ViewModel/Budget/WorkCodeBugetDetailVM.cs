
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class WorkCodeBugetDetailVM
    {
        public int DepartmentId { get; set; }
        public string AccountHead { get; set; }
        public int AccountHeadId { get; set; }
        public string PrimaryAccount { get; set; }
        public int PrimaryAccountId { get; set; }
        public int IntermediateAcId { get; set; }
        public string IntermediateAccount { get; set; }
        public int WorkCodeId { get; set; }
        public decimal? BudgetAmount { get; set; }
        public decimal? BudgetConsumed { get; set; }
        public decimal? BudgetBalance { get; set; }
    }

    public class ViewDivisionalWorkCodeBudgetBalanceVM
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
    }
}
