using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class PayrollDetails77VM
    {
        public int PayrollId { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<System.DateTime> PayrollDate { get; set; }
        public Nullable<decimal> DARateDr { get; set; }
        public Nullable<decimal> BasicPayDr { get; set; }
        public Nullable<decimal> DAAmountDr { get; set; }
        public Nullable<decimal> GrossPayDr { get; set; }
        public Nullable<decimal> DARateDu { get; set; }
        public Nullable<decimal> BasicPayDu { get; set; }
        public Nullable<decimal> DAAmountDu { get; set; }
        public Nullable<decimal> GrossPayDu { get; set; }
        public Nullable<decimal> GrossPayDifference { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<System.DateTime> ReferenceDate { get; set; }
    }
}
