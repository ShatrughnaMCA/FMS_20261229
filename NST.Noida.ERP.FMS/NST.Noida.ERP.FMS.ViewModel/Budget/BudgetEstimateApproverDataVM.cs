using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetEstimateApproverDataVM
    {
        public int? PrimaryBudgetId { get; set; }
        public int? WorkCircleId { get; set; }
        public string WorkCircle { get; set; }
        public int? NoOfWorkCode { get; set; }
        public Nullable<decimal> TotalBudgetAmount { get; set; }
        public string workCode { get; set; }
        public int? WorkId { get; set; }
        public string DepartmentName { get; set; }
        public int? DepartmentId { get; set; }
        public int? BudgetId { get; set; }
        public decimal? BudgetAmount { get; set; }
        public int? TypeId { get; set; }
        public string TypeName { get; set; }
        public bool? IsChecked { get; set; }

        public bool? IsPreviousBudgetAdded { get; set; }
        public bool? IsPreviousBudgetAddedChecked { get; set; }
    }
}
