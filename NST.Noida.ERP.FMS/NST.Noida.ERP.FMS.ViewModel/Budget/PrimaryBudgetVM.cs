using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PrimaryBudgetVM
    {
        public int Id { get; set; }
        public string BudgetCode { get; set; }
        public int FinancialYearId { get; set; }
        public decimal OpeningBalance { get; set; }
    }

    public class PrimaryBudgetDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public int FinancialYearId { get; set; }
        public string Description { get; set; }
        public decimal OpeningBalance { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }
}
