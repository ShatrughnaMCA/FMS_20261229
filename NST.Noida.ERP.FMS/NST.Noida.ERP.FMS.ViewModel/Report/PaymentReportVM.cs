using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ChequeRTGSPaymentVM
    {
        public DateTime? Date { get; set; }
        public string VoucherNumber { get; set; }
        public string PartyCode { get; set; }
        public string IssuedTo { get; set; }
        public string ChqeueRTGSNoNumber { get; set; }
        public string Amount { get; set; }
        public string PaidVia { get; set; }
        public string BankCode { get; set; }
        public string WorkCode { get; set; }
        public string WorkName { get; set; }
        public string UTRNO { get; set; }
        public string RegNo { get; set; }
    }

    public class PaymentReportVM
    {
        public string VoucherNumber { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string GSTNo { get; set; }
        public decimal? TaxableAmount { get; set; }
        public decimal? CGSTAmount { get; set; }
        public decimal? SGSTAmount { get; set; }
        public decimal? IGSTAmount { get; set; }
        public decimal? TDSAmount { get; set; }
        public decimal? GrossAmount { get; set; }
        public DateTime VOucherDate { get; set; }
        public string IFSCCode { get; set; }
        public string PartyAccountNumber { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string PanNumber { get; set; }
        public string TINTANNumber { get; set; }
    }
}
