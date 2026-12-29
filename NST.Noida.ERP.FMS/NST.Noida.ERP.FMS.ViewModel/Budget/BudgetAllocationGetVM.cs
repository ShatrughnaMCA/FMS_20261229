
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetAllocationGetVM : BudgetGetVMBase
    {
        public PrimaryBudgetVM PrimaryBudgetAllocationVM { get; set; }
        public List<BudgetDetailVM> BudgetDetailVM { get; set; }
        public List<BudgetAllocationDetailVM> PrimaryBudgetAllocationDetailVM { get; set; }
        public List<FinancialYearVM> FinancialYears { get; set; }
        //public List<MasterDataConfigVM> Departments { get; set; }

        public List<DepartmentMasterVM> Departments { get; set; }  // Department Common

        public List<PMSConfigurationVM> ProjectType{ get; set; }
        //public List<MasterDataConfigVM> Villages { get; set; }
        public List<SectorVM> Sectors { get; set; }
        public List<RetainedEarningBalanceVM> RetainedEarningVMs { get; set; }
        public List<PrimaryBudgetAllocationDetailByIDVM> primaryBudgetById { get; set; }
        //public List<ConfigurationVM> PrimaryAccounts { get; set; }
        //public List<ConfigurationVM> IntermediateAcconuts { get; set; }
        //public List<ConfigurationVM> Locations { get; set; }
        //public List<ConfigurationVM> SectorsOrVillages { get; set; }
        //public List<ConfigurationVM> WorkCircles { get; set; }
        //public List<ConfigurationVM> WorkCode { get; set; }
        //public List<ConfigurationVM> ProjectCodes { get; set; }
        public bool IsAllocatedBudgetExist { get; set; }
    }
}
