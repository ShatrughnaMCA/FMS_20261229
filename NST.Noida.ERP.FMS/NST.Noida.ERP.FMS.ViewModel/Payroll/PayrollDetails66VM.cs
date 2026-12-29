using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class PayrollDetails66VM
    {
        public int PayrollId { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<System.DateTime> PayrollDate { get; set; }
        public Nullable<decimal> DARateSixDr { get; set; }
        public Nullable<decimal> BasicPaySixDr { get; set; }
        public Nullable<decimal> GPAmountSixDr { get; set; }
        public Nullable<decimal> HRAAmountSixDr { get; set; }
        public Nullable<decimal> CCAAmountSixDr { get; set; }
        public Nullable<decimal> GrossPaySixDr { get; set; }
        public Nullable<decimal> DARateSixDu { get; set; }
        public Nullable<decimal> BasicPaySixDu { get; set; }
        public Nullable<decimal> GPAmountSixDu { get; set; }
        public Nullable<decimal> HRAAmountSixDu { get; set; }
        public Nullable<decimal> CCAAmountSixDu { get; set; }
        public Nullable<decimal> GrossPaySixDu { get; set; }
        public Nullable<decimal> GrossPayDifference { get; set; }
        public Nullable<decimal> CPFDeduction { get; set; }
        public Nullable<decimal> NetBeforeTaxes { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<System.DateTime> ReferenceDate { get; set; }
    }
}
