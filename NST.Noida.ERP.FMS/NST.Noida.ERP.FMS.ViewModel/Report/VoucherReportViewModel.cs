
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class VoucherReportViewModel
    {
        public int? VoucherCode { get; set; }
        public ContractBondViewModel ContractBondVM { get; set; }
        public VoucherInvoiceReportVM VoucherInvoiceVM { get; set; }
        public ReVoucherReportVM ReverseVoucherVM { get; set; }
        public List<PartyViewModel> PartyList { get; set; }
        public List<USP_ExVoucherTransactionVM> ExVoucherTransactionList { get; set; }
        public List<USP_PyVoucherTransactionVM> PyVoucherTransactionList { get; set; }
    }

    public class VoucherInvoiceReportVM
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> InvoiceRefId { get; set; }
        public string InvoiceCode { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<int> ExVoucherId { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<int> PyVoucherId { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public string ReVoucherNo { get; set; }
        public Nullable<int> ReVoucherId { get; set; }
        public Nullable<System.DateTime> ReVoucherDate { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public string BondType { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> WSOrderId { get; set; }
        public string JobNo { get; set; }
        public string WorkRefCode { get; set; }
        public string WorkingBondNo { get; set; }
        public string WorkDescription { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> TDSAmount { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<decimal> UptodateAmount { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<System.DateTime> ExtensionDate { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public Nullable<int> BillNo { get; set; }
        public Nullable<int> OrderNo { get; set; }
        public Nullable<int> DivisionRegisterNo { get; set; }
        public Nullable<int> CentralRegisterNo { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
       
        public string SanctionOfficer { get; set; }
        public string OfficerName { get; set; }
        
    }

    public class ReVoucherReportVM
    {
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TDSAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string Description { get; set; }
        public Nullable<int> ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<int> PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> ReVoucherCode { get; set; }
        public string ReVoucherNo { get; set; }
        public Nullable<System.DateTime> ReVoucherDate { get; set; }
        public string ChequeNo { get; set; }
        public string LockId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public string ApproverRemarks { get; set; }
        public string ReferenceNo { get; set; }
        public Nullable<int> DivisionRegisterNo { get; set; }
        public Nullable<int> CentralAccountRegNo { get; set; }
        public string FinancialYear { get; set; }
        public string Narration { get; set; }
       
        public string Department { get; set; }
        public string Division { get; set; }
        public string LedgerName { get; set; }
        public string Status { get; set; }
        public string Approver { get; set; }
        public string Message { get; set; }
        public Nullable<int> UserRefId { get; set; }

        public Nullable<int> RvPartyId { get; set; }
        public string RvPartyCode { get; set; }
        public string RvPartyName { get; set; }
        public string RvPartyAddress { get; set; }
        public string RvBankName { get; set; }
        public string RvBranchAddress { get; set; }
        public string RvIFSC { get; set; }
        public string RvAccountNo { get; set; }
        public string RvMobileNo { get; set; }
        public string RvEmail { get; set; }
        public string RvPAN { get; set; }
        public string RvGSTNo { get; set; }
    }
}
