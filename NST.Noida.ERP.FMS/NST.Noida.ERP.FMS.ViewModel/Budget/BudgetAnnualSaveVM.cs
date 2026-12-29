
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetAnnualSaveVM
    {
        public PrimaryBudgetVM PrimaryBudgetVM { get; set; }
        public List<BudgetDetailVM> BudgetDetailVMs { get; set; }
    }
}
