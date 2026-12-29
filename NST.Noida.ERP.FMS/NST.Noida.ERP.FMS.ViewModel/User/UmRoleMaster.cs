using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.User
{
    public partial class UmRoleMasterVM
    {
        public UmRoleMasterVM()
        {
            this.UmRoleAppTrans = new HashSet<UmRoleAppTranVM>();
            this.UmRoleMasterTrans = new HashSet<UmRoleMasterTranVM>();
            this.UmUserMasterRoles = new HashSet<UmUserMasterRoleVM>();
        }

        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleType { get; set; }
        public string RoleDescription { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual ICollection<UmRoleAppTranVM> UmRoleAppTrans { get; set; }
        public virtual ICollection<UmRoleMasterTranVM> UmRoleMasterTrans { get; set; }
        public virtual ICollection<UmUserMasterRoleVM> UmUserMasterRoles { get; set; }
    }
}
