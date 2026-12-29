using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PartyLedgerReportVM
    {
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyName { get; set; }
        public string GSTNo { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> GST { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> ESI { get; set; }
        public Nullable<decimal> EPF { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<int> DRegNo { get; set; }
        public Nullable<int> CARegNo { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
    }

    public class USPPartyLedgerReportVM
    {
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyName { get; set; }
        public string GSTNo { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> GST { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> ESI { get; set; }
        public Nullable<decimal> EPF { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public Nullable<int> DRegNo { get; set; }
        public Nullable<int> CARegNo { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
    }

    public class USPPartyLedgerSummaryReportVM
    {
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyName { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> ESI { get; set; }
        public Nullable<decimal> EPF { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
    }
}
