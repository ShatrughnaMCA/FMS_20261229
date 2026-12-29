using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class BasicDetailsData66VM
    {
        public int BasicId { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<System.DateTime> PayDateValue { get; set; }
        public Nullable<decimal> BasicSixPayDr { get; set; }
        public Nullable<int> GPAmountIdDr { get; set; }
        public Nullable<decimal> GPAmountDr { get; set; }
        public Nullable<decimal> HRAAmountDr { get; set; }
        public Nullable<decimal> CCAAmountDr { get; set; }
        public Nullable<decimal> BasicSixPayDu { get; set; }
        public Nullable<int> GPAmountIdDu { get; set; }
        public Nullable<decimal> GPAmountDu { get; set; }
        public Nullable<decimal> HRAAmountDu { get; set; }
        public Nullable<decimal> CCAAmountDu { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<bool> IsLocked { get; set; }
    }
}
