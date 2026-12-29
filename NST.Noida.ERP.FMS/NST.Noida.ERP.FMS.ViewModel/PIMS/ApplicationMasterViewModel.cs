using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.PIMS
{
    public class ApplicationRoleViewModel
    {
        public Nullable<int> RoleId { get; set; }
        public Nullable<int> ApplicationId { get; set; }
        public string RoleName { get; set; }
        public string RoleType { get; set; }
        public string RoleDescription { get; set; }
        public string RoleInDepartment { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationUrl { get; set; }
        public Nullable<bool> IsRoleActive { get; set; }
        public Nullable<bool> IsApplicationActive { get; set; }
       
        public List<ApplicationMenuViewModel> MenusList { get; set; }
    }
    public class ApplicationMenuViewModel
    {
        public Nullable<int> RoleId { get; set; }
        public Nullable<int> MenuId { get; set; }
        public Nullable<int> MenuPathId { get; set; }
        public Nullable<int> MenuParentId { get; set; }
        public Nullable<int> ApplicationId { get; set; }

        public string MenuName { get; set; }
        public string ParentMenuName { get; set; }
        public string RoleName { get; set; }
        public string ApplicationName { get; set; }
        
        public Nullable<bool> IsMenuActive { get; set; }
        public Nullable<bool> IsRead { get; set; }
        public Nullable<bool> IsWrite { get; set; }
        public Nullable<bool> IsUpdate { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public ApplicationRoleViewModel ApplicationMaster { get; set; }
    }
}
