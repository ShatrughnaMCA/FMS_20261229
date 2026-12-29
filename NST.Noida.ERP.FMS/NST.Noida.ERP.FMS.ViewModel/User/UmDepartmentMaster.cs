using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.User
{
    public partial class UmDepartmentMasterVM
    {
        public UmDepartmentMasterVM()
        {
            this.UmUserDepartmentTrans = new HashSet<UmUserDepartmentTranVM>();
        }

        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public Nullable<bool> Status { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual ICollection<UmUserDepartmentTranVM> UmUserDepartmentTrans { get; set; }
    }
}
