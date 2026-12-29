using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.LMSModel
{
    public class PropertyAllocationVM
    {
        public int Allocation_UID { get; set; }
        public int CustomerUID { get; set; }
        public Nullable<int> CustomerType { get; set; }
        public string FormNumber { get; set; }
        public Nullable<System.DateTime> Lease_StartDate { get; set; }
        public Nullable<System.DateTime> Lease_EndDate { get; set; }
        public Nullable<System.DateTime> AllotmentDate { get; set; }
        public Nullable<System.DateTime> PossessionDate { get; set; }
        public Nullable<System.DateTime> BillingDate { get; set; }
        public string PossessionStatus { get; set; }
        public Nullable<int> Status { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ApproverBy { get; set; }
        public Nullable<System.DateTime> ApproveDate { get; set; }
        public string Remark { get; set; }
        public Nullable<decimal> PastDues { get; set; }

        public Nullable<System.DateTime> InstallmentDate { get; set; }
        public string StatusName { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }
        public Nullable<int> SchemeId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string PossessionStatusName { get; set; }

        public string sApproverBy { get; set; }
    }
}
