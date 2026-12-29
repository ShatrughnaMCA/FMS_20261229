using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ClientServiceViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> RequestId { get; set; }
        public Nullable<int> RequestTypeId { get; set; }
        public Nullable<int> ServiceId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> SubDepartmentId { get; set; }
        public Nullable<int> PropertyId { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> SectorId { get; set; }
        public Nullable<int> BlockId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ServiceStatusId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        //Added For GA
        public Nullable<int> PropertyTypeId { get; set; }
        public Nullable<int> CategoryId { get; set; }
        //

        public string Department { get; set; }
        public string SubDepartment { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string RegistrationNo { get; set; }
        public string Applicant { get; set; }
        public string AddressI { get; set; }
        public string AddressII { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string ServiceName { get; set; }
        public string ServiceType { get; set; }
        public string Status { get; set; }
        public string ServiceStatus { get; set; }
        public string RequestStatus { get; set; }
        public string Description { get; set; }
        public string Comment { get; set; }
        public string Message { get; set; }
        public string Requestor { get; set; }
        public string Approver { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string IdentityDocument { get; set; }
        public string PropertyDocument { get; set; }
        public string IdentityDocPath { get; set; }
        public string PropertyDocPath { get; set; }


        //Added For GA
        public string PropertyType { get; set; }
        public string Category { get; set; }
        //

        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsUploaded { get; set; }

        public Nullable<DateTime> RequestDate { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public Nullable<DateTime> ApprovalDate { get; set; }

       
    }
    
}
