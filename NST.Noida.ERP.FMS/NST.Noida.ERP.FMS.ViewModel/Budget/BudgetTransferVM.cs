
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetTransferVM
    {
        public int? PrimaryBudgetId { get; set; }
        public int? AccountCategoryId { get; set; }
        public int? AccountHeadId { get; set; }
        public int? WorkCodeId { get; set; }

        public int? WorkCodeId_Source { get; set; }
        public int? BudgetAmount_Source { get; set; }
        public int? BudgetBalance_Source { get; set; }

        public int? WorkCodeId_Destination { get; set; }
        public int? BudgetAmount_Destination { get; set; }
        public int? BudgetBalance_Destination { get; set; }

        public decimal? BudgetTransferAmount { get; set; }

        public decimal? WorkCodeBudgetBalance { get; set; }
        public decimal? WorkCodeBudgetAmount { get; set; }
        public decimal? WorkCodeTotalExpAmount { get; set; }
        public int WorkCode { get; set; }
        public int? ProjectId { get; set; }
        public int? DepartmentId { get; set; }

        public decimal? ProjectBudget { get; set; }
        public decimal? WorkCodeProjectTotalExpAmount { get; set; }
        public decimal? ProjectBudgetBalance { get; set; }
    }

    public class WorkCodeBudgetVM
    {
        public int Id { get; set; }
        public int? FYYearId { get; set; }
        public string VoucherNumber { get; set; }
        public int? WorkCodeIdSource { get; set; }
        public decimal? WorkCodeBudgetSource { get; set; }
        public decimal? WorkCodeBudgetBalanceSource { get; set; }
        public int? WorkCodeIdDestination { get; set; }
        public decimal? WorkCodeBudgetDestination { get; set; }
        public decimal? WorkCodeBudgetBalanceDestination { get; set; }
        public decimal? TransferAmount { get; set; }
        public System.DateTime? TransferDate { get; set; }
        public string TransferNarration { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public System.DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }

        public string WorkCodeSourceName { get; set; }
        public string WorkCodeDestinationName { get; set; }
        public string FYYearCode { get; set; }

        public int? PrimaryBudgetId { get; set; }

        public FinancialYearVM FinancialYear { get; set; }
        public WorkCodeVM WorkCode { get; set; }
        public WorkCodeVM WorkCode1 { get; set; }
    }

    public class BudgetTransferViewModel
    {
        public int Id { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> RequestorId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string ReferenceNo { get; set; }
        public string VoucherNumber { get; set; }
        public string Narration { get; set; }
        public string Requestor { get; set; }
        public string RequestorNotes { get; set; }
        public string Approver { get; set; }
        public string ApproverNotes { get; set; }
        public string FinancialYearCode { get; set; }
        public string WorkCodeName { get; set; }
        public string WorkCodeDescription { get; set; }

        public Nullable<bool> IsActive { get; set; }

        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }

        public Nullable<System.DateTime> TransferDate { get; set; }
        public Nullable<System.DateTime> RequestDate { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
      
        public WorkCodeVM WorkCode { get; set; }
    }

    public class BudgetTransferMstVM
    {
        public int Id { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public Nullable<System.DateTime> TransferDate { get; set; }
        public string Narration { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> RequestorId { get; set; }
        public Nullable<System.DateTime> RequestDate { get; set; }
        public string RequestorNotes { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverNotes { get; set; }
        public string ReferenceNo { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }

        public virtual WorkCodeVM WorkCode { get; set; }
    }
}
