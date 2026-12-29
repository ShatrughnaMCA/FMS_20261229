using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetMasterVM
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> BudgetId { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> AccountLedgerId { get; set; }
        public string WorkCode { get; set; }
        public string AccountCode { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<decimal> SecondLastYearProposed { get; set; }
        public Nullable<decimal> SecondLastYearRevised { get; set; }
        public Nullable<decimal> SecondLastYearExpense { get; set; }
        public Nullable<decimal> LastYearProposed { get; set; }
        public Nullable<decimal> LastYearApproved { get; set; }
        public Nullable<decimal> LastYearRevised { get; set; }
        public Nullable<decimal> LastYearCutoff { get; set; }
        public Nullable<decimal> LastYearBudget { get; set; }
        public Nullable<decimal> LastYearExpense { get; set; }
        public Nullable<decimal> CurrentYearProposed { get; set; }
        public Nullable<decimal> CurrentYearRevised { get; set; }
        public Nullable<decimal> CurrentYearExpense { get; set; }
        public Nullable<decimal> NextYearProposed { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }

        public Nullable<int> FinancialYearId { get; set; }
        public Nullable<int> AccountTypeId { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<int> FilterTypeId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }

        public string BudgetType { get; set; }
        public string WorkCodeDescription { get; set; }
        public string AccountType { get; set; }
        public string AccountCategory { get; set; }
        public string AccountHead { get; set; }
        public string AccountDescription { get; set; }
        public string AccountLedger { get; set; }
        public string LedgerCode { get; set; }
        public string LedgerName { get; set; }
        public string Department { get; set; }
        public string DepartmentType { get; set; }
        public string Division { get; set; }
        public string ExFinancialYear { get; set; }

        public string ActionType { get; set; }
        public string FilterType { get; set; }
        public string ReturnType { get; set; }
        public string Message { get; set; }
       
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<decimal> WorkCodeProposedBudget { get; set; }
        public Nullable<decimal> WorkCodeBudgetAmount { get; set; }
        public Nullable<decimal> WorkCodeBalanceAmount { get; set; }
        public Nullable<decimal> WorkCodeExpenseAmount { get; set; }
        public Nullable<decimal> EstimatedBudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBudgetBalance { get; set; }
        public Nullable<decimal> WorkCodeCutOffBudget { get; set; }

        public Nullable<bool> IsWorkCircle { get; set; }
        public Nullable<bool> IsCurrentFinancialYear { get; set; }
        public Nullable<bool> IsBudgetAllocated { get; set; }

        public Nullable<System.DateTime> FinancialYearStartDate { get; set; }
        public Nullable<System.DateTime> FinancialYearEndDate { get; set; }
    }

    public class USPBudgetBalanceReportVM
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
        public decimal EstimatedBudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBudgetBalance { get; set; }
    }

}
