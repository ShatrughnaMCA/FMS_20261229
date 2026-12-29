using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class PayrollCreateDataVM
    {
        public List<BasicDetailsDataVM> basicDetailsDataVM { get; set; }
        public PayrollSaveDataVM payrollDataVM { get; set; }
        public ReferenceEditDataVM referenceEditDataVM { get; set; }
        public EmpIncomeTaxVM empIncomeTaxVM { get; set; }
    }
}
