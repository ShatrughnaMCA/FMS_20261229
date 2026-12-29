using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class BasicEmployeeGridData77VM
    {
        public List<BasicDetailsData77VM> BasicDetailsDataVal { get; set; }
        public List<PayrollDetails77VM> PayrollDetailsVal { get; set; }
        public PayrollReferenceEndDateVM PayrollReferenceEndDateVal { get; set; }
        public bool IsDataAfterExist { get; set; }
    }
}
