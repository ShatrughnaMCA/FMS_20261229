using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetEstimateRemarkStatusVM
    {
        public List<int> BudgetEstimateIds { get; set; }
        public List<BudgetEstimationGridDataVM> BudgetEstimates { get; set; }
        public int BudgetEstimateId { get; set; }
        public int Status { get; set; }
        public string Remark { get; set; }
    }
}
