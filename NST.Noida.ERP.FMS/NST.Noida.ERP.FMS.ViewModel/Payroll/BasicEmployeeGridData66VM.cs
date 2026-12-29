using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class BasicEmployeeGridData66VM
    {
        public List<BasicDetailsData66VM> BasicDetailsDataVal { get; set; }
        public List<PayrollDetails66VM> PayrollDetailsVal { get; set; }
        public PayrollReferenceEndDateVM PayrollReferenceEndDateVal { get; set; }
        public bool IsDataAfterExist { get; set; }
    }
}
