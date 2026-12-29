using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class WorkCircleMasterVM
    {
        public int WorkCircleCode { get; set; }
        public string WorkCircle { get; set; }
        public Nullable<int> ProjectCategory { get; set; }
        public Nullable<int> ProjectType { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> PIMSDeptId { get; set; }
        public DepartmentMasterVM DepartmentMaster { get; set; }
        public List<WorkCircleDetailsVM> WorkCircleDetails_PMS { get; set; }

        public bool isVisible { get; set; }
        public bool IsTaskCollapsable { get; set; }
    }
}
