using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class WorkCodeSaveResultVM
    {
        public List<WorkCodeVM> workCodeList { get; set; }
        public bool IsSaved { get; set; }
    }
}
