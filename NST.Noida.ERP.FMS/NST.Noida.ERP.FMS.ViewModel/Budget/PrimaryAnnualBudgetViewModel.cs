using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PrimaryAnnualBudgetViewModel
    {
        public int Id { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DeptConfigId { get; set; }
        public string DeptConfiguration { get; set; }
        public Nullable<int> ProposedAmount { get; set; }
        public Nullable<int> RevisedAmount { get; set; }
        public string AmountRef { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public Nullable<int> BudgetAmount { get; set; }
        public string Department { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public string BudgetType { get; set; }
    }

    public class AuthorityProjectViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> RefId { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string Description { get; set; }
    }

    public class BudgetHeadAccountViewModel
    {
        public int Id { get; set; }
        public Nullable<int> SuperAccountRefId { get; set; }
        public Nullable<int> HeadAccountId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> Department_Config_Id { get; set; }
        public Nullable<int> AuthorityProject_RefId { get; set; }
        public string HeadAccount { get; set; }
        public string HeadAccountCode { get; set; }
        public string WorkCode { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }

        public string Department { get; set; }
        public string BudgetProject { get; set; }
        public string DepartmentConfig { get; set; }
        public string AmountRef { get; set; }

        public int ReturnTypeId { get; set; }
    }

    public class BudgetSummaryViewModel
    {
        public int Id { get; set; }
        public Nullable<int> BudgetId { get; set; }
        public Nullable<int> FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<decimal> ProposedAmount { get; set; }
        public Nullable<decimal> RevisedAmount { get; set; }
        public Nullable<decimal> ExpenseAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
        public string INRRef { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string AmountRef { get; set; }
        public string Department { get; set; }
        public string BudgetType { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
    }
}
