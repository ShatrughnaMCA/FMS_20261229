using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public partial class PrimaryBudgetAllocationVM
    {
        public int Id { get; set; }
        public int FinancialYearId { get; set; }
        public decimal OpeningBalance { get; set; }
        public Nullable<decimal> TotalAvailableBudget { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }
}
