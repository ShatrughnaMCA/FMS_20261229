using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class BasicEmployeeGridDataVM
    {
        public List<BasicDetailsDataVM> BasicDetailsDataVal {get; set;}
        public List<PayrollDetailsVM> PayrollDetailsVal { get; set; }
        public PayrollReferenceEndDateVM PayrollReferenceEndDateVal { get; set; }
        public bool IsDataAfterExist { get; set; }
    }
}
