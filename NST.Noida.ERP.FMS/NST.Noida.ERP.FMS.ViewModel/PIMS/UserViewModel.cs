
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.PIMS
{
    public class UserViewModel
    {
        public int UserRefId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Password { get; set; }
        public string Comments { get; set; }
        public string UserProfile { get; set; }
        public Nullable<int> UserProfileId { get; set; }
        public Nullable<int> OptionalId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class UserMasterViewModel
    {
        public Nullable<int> UserRefId { get; set; }
        public Nullable<int> RoleId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> ApplicationId { get; set; }
        public Nullable<int> UserProfileId { get; set; }
        public Nullable<int> OptionalId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Password { get; set; }
        public string NewPassword { get; set; }
        public string UserProfile { get; set; }
        public string RoleName { get; set; }
        public string Department { get; set; }
        public string Application { get; set; }
        public string RoleInDepartment { get; set; }
        public string RoleDescription { get; set; }
        public string RoleType { get; set; }
        public string FilterType { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }

        public Nullable<bool> IsActive { get; set; }
       
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public List<UserMasterViewModel> RoleAppUserMappedList { get; set; }
        public List<ApplicationRoleViewModel> ApplicationList { get; set; }
        public List<ApplicationRoleViewModel> RoleList { get; set; }
        public List<DepartmentDivisionVM> DepartmentList { get; set; }
        public List<DepartmentDivisionVM> DivisionList { get; set; }
        public List<ApplicationMenuViewModel> AppRoleMenusList { get; set; }
    }
}
