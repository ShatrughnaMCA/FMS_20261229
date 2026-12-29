using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ProjectViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> ContractorCode { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<int> ProjectCategoryId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectJobCode { get; set; }
        public string ProjectDuration { get; set; }
        public string Remarks { get; set; }
        public string FinancialYear { get; set; }
        public string Address { get; set; }
        public string WorkCode { get; set; }
        public string ContractBondNo { get; set; }
        public string ProjectType { get; set; }

        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<System.DateTime> TenderDate { get; set; }
        public Nullable<System.DateTime> ClosureDate { get; set; }

        public Nullable<decimal> EstimatedCost { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> ContractorBondAmount { get; set; }
        public Nullable<decimal> ClosureAmount { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }

        public string EngineerName { get; set; }
        public string AssistantEngineer { get; set; }
        public string JuniorEngineer { get; set; }

        public Nullable<bool> IsApproved { get; set; }

    }
}
