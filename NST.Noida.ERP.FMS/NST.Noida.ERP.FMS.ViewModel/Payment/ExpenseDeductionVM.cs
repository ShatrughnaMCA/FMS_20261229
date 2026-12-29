using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ExpenseDeductionVM
    {
        public int? DeductionId { get; set; }
        public Nullable<int> ExpenseVoucherId { get; set; }
        public Nullable<int> DeductionMasterId { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public string Reason { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string DeductionName { get; set; }
        public bool Is_Visible { get; set; }
    }

    public class DeductionViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> DeductionId { get; set; }
        public Nullable<int> ExpenseVoucherId { get; set; }
        public Nullable<int> DeductionMasterId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string DeductionName { get; set; }
        public string DeductionType { get; set; }
        public string Reason { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
       
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsVisible { get; set; }

        public string AccountLedgerCode { get; set; }
        public string WorkCode { get; set; }
    }
}
