
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class WorkCircleVM
    { 
        public WorkCircleMasterVM WorkCircleMasterVM { get; set; }
        public List<WorkCircleDetailsVM> WorkCircleDetailsVM { get; set; }

        public virtual List<SectorVM> Sector { get; set; }
        public virtual List<VillageVM> Village { get; set; }
        public virtual List<DepartmentMasterVM> DepartmentList { get; set; }
    }
}
