using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class PayrollReferenceEndDateVM
    {
        public int ReferenceId { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<System.DateTime> RefEndDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }
}
