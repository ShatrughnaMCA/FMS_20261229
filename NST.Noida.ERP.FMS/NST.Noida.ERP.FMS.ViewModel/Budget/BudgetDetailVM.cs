using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public Nullable<int> SourceId { get; set; }
        public decimal FundingAmount { get; set; }
        public int FundingCostTypeId { get; set; }
        public decimal FundingCost { get; set; }

        public string SourceName { get; set; }
        public decimal TotalBudgetfromSource
        {
            get
            {
                if (FundingCostTypeId == 6)
                    return FundingAmount - FundingCost;
                else
                    return FundingAmount - ((FundingAmount * FundingCost) / 100);
            }
        }
       
        
    }
}
