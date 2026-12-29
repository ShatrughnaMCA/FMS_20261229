using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class DepartmentMasterVM
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string DeptType { get; set; }
        public string CreationYear { get; set; }
        public Nullable<int> createdBy { get; set; }
        public Nullable<System.DateTime> createdDate { get; set; }
        public Nullable<int> modifiedBy { get; set; }
        public Nullable<System.DateTime> modifiedDate { get; set; }
        public Nullable<bool> IsWorkCircle { get; set; }
        public Nullable<int> PIMS_DepartmentId { get; set; }
        public Nullable<int> CategoryId { get; set; }
    }

    public class DepartmentDivisionVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public Nullable<int> PIMS_DepartmentId { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string DivisionCode { get; set; }
        public string PrefixCode { get; set; }
        public string VendingZone { get; set; }
        public string DepartmentType { get; set; }
        public string CreationYear { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsWorkCircle { get; set; }
    }

    public class DivisionMasterVM
    {
        public int Id { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> PIMSDeptId { get; set; }
        public string DivisionCode { get; set; }
        public string PrefixCode { get; set; }
    }

    public class DivisionAreaMasterVM
    {
        public int Id { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string AreaType { get; set; }
        public Nullable<int> VillageId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public string Division { get; set; }
        public string Sector { get; set; }
        public string Village { get; set; }
    }
}
