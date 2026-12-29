using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class WorkCodeVM
    {
        public int WorkId { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCodeDescription { get; set; }
        public string WorkAccountCode { get; set; }
        public Nullable<int> WorkDepartmentId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LegacyAccountCode { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public string WorkType { get; set; }
        public string CodeOwner { get; set; }

        public Nullable<decimal> WorkCodeBudget { get; set; }
        public Nullable<decimal> WorkCodeBudgetBalance { get; set; }
        public Nullable<decimal> ExpenseAmount { get; set; }
        public Nullable<decimal> ApprovedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBalance { get; set; }
        public Nullable<decimal> EstimatedExpense { get; set; }
        public string ProjectName { get; set; }
     
        public COALedgerDetailVM COALedgerDetail { get; set; }
        //public WorkCircleMasterVM WorkCircleMaster_PMS { get; set; }
        public DepartmentMasterVM DepartmentMaster { get; set; }
    }

    public class WorkCodeViewModel
    {
        public int WorkId { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkAccountCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> WorkDepartmentId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LegacyAccountCode { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public string WorkType { get; set; }
        public string CodeOwner { get; set; }

        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BudgetId { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public Nullable<int> BudgetTypeRefId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<bool> IsBudgetAllocated { get; set; }
        public Nullable<decimal> WorkCodeBudget { get; set; }
        public Nullable<decimal> ExpenseAmount { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public string ProjectName { get; set; }
        public Nullable<int> LedgerTypeId { get; set; }
        public string LedgerType { get; set; }
        public string LedgerName { get; set; }
        public string Department { get; set; }
        public string WorkDepartment { get; set; }
        public string Division { get; set; }
        public string FinancialYearCode { get; set; }
        public string WorkCodeType { get; set; }
        public string BudgetType { get; set; }
        public string DivisionCode { get; set; }
        public string PrefixCode { get; set; }
        public string PrimaryCode { get; set; }
        public string DerivedCode { get; set; }
        public string SuffixCode { get; set; }
        public string BudgetCode { get; set; }
        public string ConfigCode { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }
}
