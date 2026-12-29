using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class PayrollDetailsVM
    {
        public int PayrollId { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<System.DateTime> PayrollDate { get; set; }
        public Nullable<decimal> DARateSix { get; set; }
        public Nullable<decimal> DARateSeven { get; set; }
        public Nullable<decimal> BasicPaySix { get; set; }
        public Nullable<decimal> BasicPaySeven { get; set; }
        public Nullable<decimal> GPAmountSix { get; set; }
        public Nullable<decimal> DAAmountSix { get; set; }
        public Nullable<decimal> DAAmountSeven { get; set; }
        public Nullable<decimal> GrossPaySix { get; set; }
        public Nullable<decimal> GrossPaySeven { get; set; }
        public Nullable<decimal> GrossPayDifference { get; set; }
        public Nullable<decimal> CPFDeduction { get; set; }
        public Nullable<decimal> NetBeforeTaxes { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<System.DateTime> ReferenceDate { get; set; }

        public Nullable<bool> IsVisible { get; set; }
    }
}
