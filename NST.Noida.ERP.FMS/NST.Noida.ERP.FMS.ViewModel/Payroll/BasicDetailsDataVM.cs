using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class BasicDetailsDataVM
    {
        public int BasicId { get; set; }
        public int EmployeeId { get; set; }
        public Nullable<System.DateTime> PayDateValue { get; set; }
        public Nullable<decimal> BasicSixPay { get; set; }
        public Nullable<decimal> GPAmountSix { get; set; }
        public Nullable<decimal> BasicSevenPay { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<bool> IsLocked { get; set; }
    }
}
