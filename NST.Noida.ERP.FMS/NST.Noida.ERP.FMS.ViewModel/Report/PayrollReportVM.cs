using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PayrollReportVM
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

        public Nullable<int> EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }
}
