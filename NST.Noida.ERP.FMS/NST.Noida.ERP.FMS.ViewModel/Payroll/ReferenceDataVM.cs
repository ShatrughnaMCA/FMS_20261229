using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class ReferenceDataVM
    {
        public string ReferenceNumber { get; set; }
        public Nullable<DateTime> ReferenceDate { get; set; }
        public Nullable<DateTime> ReferenceStartDate { get; set; }
        public Nullable<DateTime> ReferenceEndDate { get; set; }
    }
}
