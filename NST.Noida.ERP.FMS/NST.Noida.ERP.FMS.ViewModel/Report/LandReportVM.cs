using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class LandReportVM
    {
    }

    public class USPLandChecklistReportVM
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
        public Nullable<decimal> NetPayable { get; set; }
        public Nullable<decimal> AmountPaid { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
    }

    public class USPLandChecklistSummaryReportVM
    {
        public string FinancialYearCode { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNumber { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public decimal TDS { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public Nullable<int> TotalParty { get; set; }
        public string PartyNameList { get; set; }
        public string PartyCodeList { get; set; }
        public Nullable<int> TPV { get; set; }
        public string PyVoucherCodeList { get; set; }
        public string PyVoucherNoList { get; set; }
        public string PyAmountList { get; set; }
    }
}
