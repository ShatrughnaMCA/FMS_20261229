
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PrimaryBudgetAllocationDetailByIDVM
    {
        public int Id { get; set; }
        public Nullable<int> PrimaryBudgetId { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntermediateAccountId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> TypeId { get; set; }

        public Nullable<int> IsVillageVal { get { if (IsVillage == true) return 1; else return 0; } }
        public Nullable<bool> IsVillage { get; set; }
        public Nullable<int> Sector_VillageId { get { if (IsVillage == true) return VillageId; else return SectorId; } }
        public Nullable<int> VillageId { get; set; }
        public Nullable<int> SectorId { get; set; }
        public Nullable<int> WorkCircleId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public Nullable<bool> BudgetClosed { get; set; }
        public Nullable<System.DateTime> ClosureDate { get; set; }

        //public List<COALedgerDetailVM> AccountHeadCombo { get; set; }
        //public List<COALedgerDetailVM> PrimaryAccountCombo { get; set; }
        //public List<COALedgerDetailVM> IntermediateAccountCombo { get; set; }
        //public List<MasterDataConfigVM> DepartmentDropDown { get; set; }
        //public List<MasterDataConfigVM> ProjectTypeDropDown { get; set; }
        //public List<ConfigurationVM> Vill_Sect_DropDown { get; set; }
        //public List<ConfigurationVM> WorkCircleDropDown { get; set; }
        //public List<WorkCodeVM> WorkCodeDropDown { get; set; }
        //public List<ConfigurationVM> ProjectCodeDropDown { get; set; }
        //public List<ConfigurationVM> Village_Sector { get; set; }

        public string AccountCategory { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string WorkCircle { get; set; }
        public string WorkCode { get; set; }
        public string Project { get; set; }

        public string Sector_VillageName { get; set; }
        public string DepartmentName { get; set; }
        public string ProjectTypeName { get; set; }
    }
}
