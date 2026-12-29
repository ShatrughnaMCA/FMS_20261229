using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class PayrollSaveDataVM
    {
        public int EmployeeId { get; set; }
        public DateTime EndDate { get; set; }
        public string ReferenceNum { get; set; }
        public Nullable<DateTime> ReferenceDate { get; set; }
    }
}
