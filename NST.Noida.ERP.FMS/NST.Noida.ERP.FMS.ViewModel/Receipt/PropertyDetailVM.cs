using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PropertyDetailsVM
    {
        public int UID { get; set; }
        public int PropertyID { get; set; }
        public Nullable<decimal> LandRate { get; set; }
        public Nullable<decimal> ActualArea { get; set; }
        public Nullable<decimal> PropertyCost { get; set; }
        public Nullable<int> BlockID { get; set; }
        public Nullable<int> SectorID { get; set; }
        public Nullable<int> FloorID { get; set; }
        public Nullable<int> SchemeID { get; set; }
        public string Unit { get; set; }
        public Nullable<int> StructureID { get; set; }
        public Nullable<bool> IsMultiStore { get; set; }
        public string PropertyLocation { get; set; }
        public string StructureName { get; set; }
    }
    public class PropertyMasterVM
    {
        public int PropertyID { get; set; }
        public Nullable<int> LandUID { get; set; }
        public Nullable<int> UserUID { get; set; }
        public int PropertyUID { get; set; }
        public Nullable<int> CategoryID { get; set; }
        public Nullable<int> PropertyTypeID { get; set; }
        public Nullable<int> StatusID { get; set; }
        public Nullable<int> DepartmentID { get; set; }
        public int? AllocationID { get; set; }

        public string AllocationTo { get; set; }
        public string AllocationStatus { get; set; }
        public string PlotNo { get; set; }
        public Nullable<decimal> Area { get; set; }
        public string Zip { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> ParentProperty_UID { get; set; }
    }

    public class PropertyReportVM
    {
        public int PropertyID { get; set; }
        public Nullable<decimal> ActualArea { get; set; }
        public Nullable<decimal> Area { get; set; }
        public Nullable<int> BlockID { get; set; }
        public Nullable<int> SectorID { get; set; }
        public string Unit { get; set; }
        public Nullable<int> StructureID { get; set; }
        public string PropertyLocation { get; set; }
        public int PropertyUID { get; set; }

        public Nullable<int> PropertyTypeID { get; set; }
        public Nullable<int> StatusID { get; set; }
        public Nullable<int> DepartmentID { get; set; }
        public string PlotNo { get; set; }
        public string Zip { get; set; }
        public Nullable<int> ParentProperty_UID { get; set; }
        public string StatusName { get; set; }
        public string PropertyTypeName { get; set; }
        public int? AllocationID { get; set; }
        public string AllocationTo { get; set; }
        public string AllocationStatus { get; set; }
        public string PhoneNumber { get; set; }
        public Nullable<decimal> TotalRent { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }
    }
    public class JalPropertyServiceVM
    {
        public string CONSUMER_NO { get; set; }
        public string NAME { get; set; }
    }


    public class PropertyViewModel
    {
        public int? Id { get; set; }
        public int? RegistrationId { get; set; }
        public int? PropertyId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public string VendingZone { get; set; }
        public string FormNo { get; set; }
        public Nullable<int> ControlNo { get; set; }
       
        public Nullable<int> SectorId { get; set; }
        public string Sector { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string Unit { get; set; }
        public Nullable<int> StructureId { get; set; }
        public string Structure { get; set; }
        public string Location { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public string Category { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }
        public string PropertyType { get; set; }
        public Nullable<decimal> TotalArea { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }

        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string Gender { get; set; }
        public string PartyType { get; set; }
        public string AddressI { get; set; }
        public string AddressII { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public Nullable<System.DateTime> AllotmentDate { get; set; }
        public Nullable<System.DateTime> LeaseDeedDate { get; set; }
        public Nullable<System.DateTime> LeaseStartDate { get; set; }
        public Nullable<System.DateTime> LeaseEndDate { get; set; }
        public Nullable<System.DateTime> PossessionDate { get; set; }
        public Nullable<System.DateTime> FunctionalDate { get; set; }

    }
}
