
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetAnnualGetVM : BudgetGetVMBase
    {
        public PrimaryBudgetVM PrimaryBudgetVM { get; set; }
        public List<BudgetDetailVM> BudgetDetailVMs { get; set; }
        public List<PrimaryBudgetDetailVM> BudgetDetailList { get; set; }
        public List<FinancialYearVM> FinancialYears { get; set; }
        public List<ConfigurationVM> BudgetSources { get; set; }
        public List<ConfigurationVM> BudgetFundingCostTypes { get; set; }

        public List<RetainedEarningBalanceVM> RetainedEarningVMs { get; set; }

        public bool IsTodayInCurrentFinancial { get; set; }
    }
}
