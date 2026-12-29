
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public partial class PrimaryBudgetAllocationDetailVM_old
    {
        public int Id { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntermediateAccountId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> TypeId { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public Nullable<int> FinancialYearId { get; set; }

        public Nullable<int> IsVillageVal { get; set; }
        public Nullable<bool> IsVillage { get { if (IsVillageVal == 0) return false; else return true; } }
        public Nullable<int> Sector_VillageId { get; set; }
        public Nullable<int> VillageId { get { if (IsVillageVal == 1) return Sector_VillageId; else return null; } }
        public Nullable<int> SectorId { get { if (IsVillageVal == 0) return Sector_VillageId; else return null; } }
        public Nullable<int> WorkCircleId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> CutoffBudget { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<int> ProjectCategoryId { get; set; }
        public string ProjectCategoryName { get; set; }

        public bool IsVisible { get; set; }
        public string AccountCategory { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string WorkCircle { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string Project { get; set; }
        public string ProjectType { get; set; }
        public string LegacyAccountCode { get; set; }

        public string Sector_VillageName { get; set; }
        public string DepartmentName { get; set; }
        public string ProjectTypeName { get; set; }
        public string FinancialYearCode { get; set; }
        public string BudgetType { get; set; }

        public decimal? BudgetBalanceAmountSUM { get; set; }
        public decimal? BudgetAmountSUM { get; set; }
        public decimal? FYBudgetAmount { get; set; }
        public decimal? WorkCodeProposedBudget { get; set; }
        public decimal? WorkCodeBudgetAmount { get; set; }
        public decimal? WorkCodeBudgetExpense { get; set; }
        public decimal? WorkCodeBudgetBalance { get; set; }
        public decimal? WorkCodeEstimatedBudgetExpense { get; set; }
        public decimal? WorkCodeEstimatedBudgetBalance { get; set; }

        public Nullable<bool> IsChargableAccount { get; set; }
        public Nullable<bool> IsWorkCircleExist { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
    }

    public partial class PrimaryBudgetAllocationDetailGridVM
    {
        public int Id { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> TypeId { get; set; }

        public Nullable<int> WorkCircleId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public Nullable<int> ProjectTypeId { get; set; }

        public bool IsVisible { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string WorkCircle { get; set; }
        public string WorkCode { get; set; }
        public string Project { get; set; }

        public string DepartmentName { get; set; }
        public string ProjectTypeName { get; set; }

        public decimal? BudgetBalanceAmountSUM { get; set; }
        public decimal? BudgetAmountSUM { get; set; }

        public int LedgerId { get; set; }
        public int CategoryId { get; set; }
    }

    public partial class PrimaryBudgetEstimationDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> TypeId { get; set; }

        public Nullable<int> WorkCircleId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public bool IsVisible { get; set; }
        public string WorkCircle { get; set; }
        public string WorkCode { get; set; }
        public string DepartmentName { get; set; }
        public string ProjectTypeName { get; set; }
        public decimal? BudgetBalanceAmountSUM { get; set; }
        public decimal? BudgetAmountSUM { get; set; }
    }
    
    public partial class ImportBudgetVM
    {
        public string WorkCode { get; set; }
        public string BudgetAmount { get; set; }
        public string SheetName { get; set; }
    }

    public  class ImportBudgetErrorVM
    {
        public string WorkCode { get; set; }
        public string BudgetAmount { get; set; }
        public string WorkCircle { get; set; }

        public string WorkCodeValidated { get; set; }
        public string WorkCircleValidated { get; set; }
        public string BudgetAmountValidated { get; set; }
        public string ValidatedRecordExist { get; set; }
        public string Status { get; set; }
    }

    public class BudgetAllocationDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> BudgetId { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> ProposedAmount { get; set; }
        public Nullable<decimal> ApprovedAmount { get; set; }
        public Nullable<decimal> RevisedAmount { get; set; }
        public Nullable<decimal> CutoffAmount { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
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

        public Nullable<int> FinancialYearId { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public string BudgetType { get; set; }
        public string LegacyAccountCode { get; set; }
        public string WorkAccountCode { get; set; }
        public string BudgetAccountCode { get; set; }
        public string Approver { get; set; }
        public string ApproverLevel { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public string ActionType { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public string ReturnType { get; set; }
        public Nullable<int> FilterTypeId { get; set; }
        public string FilterType { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public Nullable<decimal> WorkCodeBudget { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
        public Nullable<decimal> EstimatedExpense { get; set; }
        public Nullable<decimal> EstimatedBalance { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }
}
