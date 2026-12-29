using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetEstimationGridDataVM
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

        public int? ApproverL1Id { get; set; }
        public int? ApproverL2Id { get; set; }
        public int? ApproverL3Id { get; set; }
        public int? ApproverL4Id { get; set; }
        public string ApproverL1Name { get; set; }
        public string ApproverL2Name { get; set; }
        public string ApproverL3Name { get; set; }
        public string ApproverL4Name { get; set; }
        public int? ApproverL1Status { get; set; }
        public int? ApproverL2Status { get; set; }
        public int? ApproverL3Status { get; set; }
        public int? ApproverL4Status { get; set; }
        public string ApproverL1Remark { get; set; }
        public string ApproverL2Remark { get; set; }
        public string ApproverL3Remark { get; set; }
        public string ApproverL4Remark { get; set; }

        public int? LastApproverId { get; set; }
        public string LastApproverName { get; set; }
        public int? LastApproverStatus { get; set; }
        public string LastApproverRemark { get; set; }

        public bool IsPreviousBudgetAdded { get; set; }
    }
}
