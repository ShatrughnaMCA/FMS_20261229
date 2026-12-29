using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.User
{
    public class CurrentUserDetail
    {
        public int UserID { get; set; }
        public int MenuId { get; set; }
        public Nullable<int> RoleId { get; set; }
        public Nullable<int> ApplicationId { get; set; }
        public Nullable<int> OptionalId { get; set; }
        public Nullable<int> UserProfileId { get; set; }

        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string ModifiedBy { get; set; }
        public string CreatedBy { get; set; }
        public string RoleType { get; set; }
        //public string RoleName { get; set; }       
        public string UserProfile { get; set; }

        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public UmRoleMasterVM RoleMaster { get; set; }
        public List<UmRoleMasterVM> MultiRole { get; set; }
        public List<ApplicationMaster> ApplicationMaster { get; set; }
        public List<MenuMaster> MenuMaster { get; set; }
        public List<DepartmentMaster> DepartmentMaster { get; set; }
        public List<int> RequestList { get; set; }
    }
}
