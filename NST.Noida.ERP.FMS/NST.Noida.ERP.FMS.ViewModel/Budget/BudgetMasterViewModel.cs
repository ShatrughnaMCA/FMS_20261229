  using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetMasterViewModel
    {
        public int Id { get; set; }
        public Nullable<int> FinancialYearId { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public Nullable<int> BudgetId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string FinancialYearCode { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string LegacyAccountCode { get; set; }
        public string WorkAccountCode { get; set; }
        public string BudgetAccountCode { get; set; }
        public string BudgetTypeName { get; set; }
        public string LedgerName { get; set; }
        public string BudgetType { get; set; }
        public string Remarks { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> ApprovedBudget { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> RevisedAmount { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> CutOffBudget { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
        public Nullable<decimal> EstimatedBalance { get; set; }
        public Nullable<decimal> EstimatedExpense { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsBudgetClosed { get; set; }
        public Nullable<System.DateTime> BudgetClosureDate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }      
    }

    public class BudgetEstimationDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> BudgetId { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> LyProposedAmount { get; set; }
        public Nullable<decimal> LyRevisedAmount { get; set; }
        public Nullable<decimal> ProposedAmount { get; set; }
        public Nullable<decimal> RevisedAmount { get; set; }
        public Nullable<decimal> ApprovedAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<int> ApprovalLevelId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<bool> IsBudgetClosed { get; set; }
        public Nullable<System.DateTime> ClosureDate { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string Department { get; set; }
        public string Division { get; set; }
        public string BudgetType { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string Approver { get; set; }
    }
}
   