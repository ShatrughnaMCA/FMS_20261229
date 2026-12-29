using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class DepartmentBudgetReportVM
    {
        public Nullable<int> DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public Nullable<decimal> Budget { get; set; }
        public Nullable<decimal> BalanceBudget { get; set; }
    }
}
