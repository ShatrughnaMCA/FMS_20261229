using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class BasicDetailsData77VM
    {
        public int BasicId { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<System.DateTime> PayDateValue { get; set; }
        public Nullable<decimal> BasicPayDr { get; set; }
        public Nullable<decimal> BasicPayDu { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<bool> IsLocked { get; set; }
    }
}
