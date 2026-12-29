using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ProjectInvoiceViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string InvoiceNo { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public Nullable<decimal> TotalUptodateAmount { get; set; }
        public Nullable<decimal> LastPaidAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> PermanentDeduction { get; set; }
        public string PermanentDeductionReason { get; set; }
        public Nullable<decimal> WithheldAmount { get; set; }
        public string WithheldReason { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> IsFinalBill { get; set; }
        public Nullable<int> BillNo { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<int> OriginatorId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> RefundTypeId { get; set; }
        public Nullable<decimal> SecurityAmount { get; set; }
        public Nullable<decimal> EMD { get; set; }
        public Nullable<decimal> WithheldRefund { get; set; }
        public string InvoiceCode { get; set; }
        public Nullable<int> InvoiceTypeId { get; set; }

        public string Division { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string BondType { get; set; }
        public string RefundType { get; set; }
        public string InvoiceType { get; set; }
        public string Status { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string Approver { get; set; }
        public string ProjectName { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> CompletionDate { get; set; }
    }

    public class WorkSupplyOrderViewModel
    {
        public int OrderId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public string JobNo { get; set; }
        public string SupplyOrderName { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> OrderAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public Nullable<decimal> EPFAmount { get; set; }
        public Nullable<decimal> ESIAmount { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string ApproverI { get; set; }
        public string ApproverII { get; set; }
        public string ApproverIII { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string Remarks { get; set; }
        public string FinancialYearCode { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string InvoiceCode { get; set; }
        public string SanctionBy { get; set; }
        public string SanctionOfficer { get; set; }
        public string OrderCode { get; set; }
        public Nullable<int> OrderNo { get; set; }
        public Nullable<System.DateTime> SanctionDate { get; set; }
        public string GISurl { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }

        public string Division { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string OrderType { get; set; }
        public string Status { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string Requester { get; set; }
        public string Approver { get; set; }
    }
}
