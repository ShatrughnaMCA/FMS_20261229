using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ChangeRequestViewModel
    {
        public Nullable<long> Id { get; set; }
        public Nullable<int> RequestId { get; set; }
        public Nullable<int> RequestTypeId { get; set; }
        public Nullable<int> Priority { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> RequestRefId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> RequestorId { get; set; }
        public Nullable<int> ApproverId { get; set; }

        public string RequestType { get; set; }
        public string Description { get; set; }
        public string RequestRefNo { get; set; }
        public string RequestNotes { get; set; }
        public string MachineName { get; set; }
        public string IPConfig { get; set; }
        public string RequestorNotes { get; set; }
        public string ApproverNotes { get; set; }
        public string Remarks { get; set; }
        public string FinancialYearCode { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string Requestor { get; set; }

        public Nullable<bool> IsActive { get; set; }

        public Nullable<System.DateTime> RequestDate { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
    }
}
