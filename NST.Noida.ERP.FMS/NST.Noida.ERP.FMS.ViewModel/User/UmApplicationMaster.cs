using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.User
{
    public partial class UmApplicationMasterVM
    {
        public UmApplicationMasterVM()
        {
            this.UmMenuMasters = new HashSet<UmMenuMasterVM>();
            this.UmRoleAppTrans = new HashSet<UmRoleAppTranVM>();
            this.UmRoleMasterTrans = new HashSet<UmRoleMasterTranVM>();
        }

        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationUrl { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual ICollection<UmMenuMasterVM> UmMenuMasters { get; set; }
        public virtual ICollection<UmRoleAppTranVM> UmRoleAppTrans { get; set; }
        public virtual ICollection<UmRoleMasterTranVM> UmRoleMasterTrans { get; set; }
    }
}
