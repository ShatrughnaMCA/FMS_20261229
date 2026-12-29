using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class ReferenceEditDataVM
    {
        public int EmployeeId { get; set; }
        public string OldReferenceNum { get; set; }
        public string NewReferenceNum { get; set; }
        public DateTime ReferenceDate { get; set; }
    }
}
