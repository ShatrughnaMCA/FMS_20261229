using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class USPPaymentChecklistReportVM
    {
        public string FinancialYearCode { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNumber { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNumber { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public string BankAccountCode { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string ContractBondNo { get; set; }
        public string ContractWorkName { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public decimal TDS { get; set; }
        public decimal LabourCess { get; set; }
        public decimal Security { get; set; }
        public decimal CGSTTDS { get; set; }
        public decimal SGSTTDS { get; set; }
        public decimal IGSTTDS { get; set; }
        public decimal Withheld { get; set; }
        public decimal PermanentDeduction { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
    }

    public class USPCentralAccountPaymentReportVM
    {
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyBankName { get; set; }
        public string PartyAccountNo { get; set; }
        public string PartyPAN { get; set; }
        public string PartyGSTNo { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentRefNo { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<decimal> GST { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> Deduction { get; set; }
        public string PaymentBankCode { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string PaymentCode { get; set; }
        public Nullable<int> DivisionRegNo { get; set; }
        public Nullable<int> CentralAcRegNo { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string FYCode { get; set; }
    }

    public class USPPaymentDeductionReportVM
    {
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyBankName { get; set; }
        public string PartyAccountNo { get; set; }
        public string PartyPAN { get; set; }
        public string PartyGSTNo { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<decimal> GST { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> TotalDeduction { get; set; }
        public Nullable<int> DeductionTypeId { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public string DeductionType { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<int> DivisionRegNo { get; set; }
        public Nullable<int> CentralAcRegNo { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string FYCode { get; set; }
    }
}
