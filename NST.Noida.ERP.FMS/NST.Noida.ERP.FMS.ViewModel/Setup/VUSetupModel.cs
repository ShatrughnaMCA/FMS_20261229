using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class VUPropertyBlockVM
    {
        public int ERP_BlockId { get; set; }
        public string ERP_BlockName { get; set; }
        public Nullable<int> PIMS_BlockId { get; set; }
        public string PIMS_BlockName { get; set; }
    }

    public class VUPropertySectorVM
    {
        public int ERP_SectorId { get; set; }
        public string ERP_SectorName { get; set; }
        public Nullable<int> PIMS_SectorId { get; set; }
        public string PIMS_SectorName { get; set; }
    }

    public class VUApplicationUserVM
    {
        public int UserRefId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string UserProfile { get; set; }
        public Nullable<int> UserProfileId { get; set; }
        public Nullable<int> OptionalId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleType { get; set; }
        public string RoleDescription { get; set; }
        public string RoleInDepartment { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationUrl { get; set; }
    }
}
