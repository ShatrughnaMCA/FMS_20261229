using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetClosureDataVM
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? WorkCodeId {get; set;}
        public string WorkCode { get; set; }
        public string WorkCodeDescription{ get; set; }
        public decimal BudgetAllocated { get; set; }
        public decimal BudgetConsumed { get; set; }
        public decimal BudgetRemaining { get; set; }

        public Nullable<decimal> BudgetAssigned { get; set; }
        public Nullable<decimal> BudgetAfterAssigning { get; set; }
    }
}
