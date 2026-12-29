
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class GSTPayableReportVM
    {
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public int PyVoucherCode { get; set; }
        public string PyVoucherNo { get; set; }
        public Nullable<System.DateTime> PyVoucherDate { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public string GSTRate { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public string PartyName { get; set; }
        public string GSTNo { get; set; }
        public string PAN { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> TOTAL { get; set; }
    }
}
