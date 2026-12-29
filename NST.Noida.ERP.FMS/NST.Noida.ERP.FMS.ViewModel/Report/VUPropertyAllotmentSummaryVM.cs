using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class VUPropertyAllotmentSummaryVM
    {
        public int RegistrationId { get; set; }
        public int PropertyId { get; set; }
        public Nullable<System.DateTime> AllotmentDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public int SectorId { get; set; }
        public string SectorName { get; set; }
        public int BlockId { get; set; }
        public string BlockName { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public string Gender { get; set; }
        public string AllotteeName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string AllotteeAddress { get; set; }
        public Nullable<System.DateTime> LeaseDeedDate { get; set; }
        public Nullable<System.DateTime> PossessionDate { get; set; }
        public Nullable<System.DateTime> FunctionalDate { get; set; }
    }

    public class VUGeneralPropertySummaryVM
    {
        public int Id { get; set; }
        public int RegistrationId { get; set; }
        public Nullable<int> PropertyId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public string VendingZone { get; set; }
        public string FormNo { get; set; }
        public Nullable<int> ControlNo { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string AadharNo { get; set; }
        public string AddressI { get; set; }
        public string AddressII { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string Sector { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string Unit { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public string Category { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }
        public string PropertyType { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
        public Nullable<decimal> TotalArea { get; set; }
        public string Gender { get; set; }
        public string PartyType { get; set; }
        public Nullable<System.DateTime> AllotmentDate { get; set; }
        public Nullable<System.DateTime> LeaseStartDate { get; set; }
        public Nullable<System.DateTime> LeaseEndDate { get; set; }
        public Nullable<System.DateTime> PossessionDate { get; set; }
    }
}
