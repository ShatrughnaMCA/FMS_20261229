using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class USP_ProjectStatusReportVM
    {
        public Nullable<long> SNo { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public int TotalProject { get; set; }
        public int ActiveProject { get; set; }
        public int DelayedProject { get; set; }
        public int ClosedProject { get; set; }
        public int PendingProject { get; set; }
        public int DraftProject { get; set; }
        public int InspectedProject { get; set; }
        public int NonInspectedProject { get; set; }
        public int HoldOnProject { get; set; }
        public int CompletedProject { get; set; }
    }

    public class USP_ProjectSummaryReportVM
    {
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public string ProjectName { get; set; }
        public string JobNo { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<System.DateTime> TenderDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<decimal> EstimatedCost { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<System.DateTime> ClosureDate { get; set; }
        public Nullable<decimal> ClosureAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public string EMDTransactionNo { get; set; }
        public Nullable<System.DateTime> EMDDepositDate { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string GSTNo { get; set; }
    }
}
