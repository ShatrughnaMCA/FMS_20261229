using System;
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PropertyLedgerReportVM
    {
        public string RegId { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string Sector { get; set; }
        public string ApplicantName { get; set; }
        public string DepositorName { get; set; }
        public string DepositHead { get; set; }
        public string ReceiptNumber { get; set; }
        public string ChallanNumber { get; set; }
        public DateTime? DepositDate { get; set; }
        public decimal? AmountPaid { get; set; }
        public int? BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountNumber { get; set; }
        public string Remarks { get; set; }
        public string PropertyNumber { get; set; }
    }

    public class CustomerLedgerDetailsVM
    {
        public int? PartyId { get; set; }
        public int? SectorId { get; set; }
        public string Sector { get; set; }
        public int? BlockId { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNumber { get; set; }
        public int? RegId { get; set; }
        public string VoucherNumber { get; set; }
        public System.DateTime? VoucherDate { get; set; }
        public int GlCode { get; set; }
        public decimal? DebitAmount { get; set; }
        public decimal? CreditAmount { get; set; }
        public string AccountLedegerCode { get; set; }
        public int? AccountCategoryId { get; set; }
        public int AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public string AccountDescription { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public decimal? BalanceAmount { get; set; }
        public string UF1 { get; set; }
        public string UF2 { get; set; }
        public string ModeOfPayment { get; set; }
    }

    public class USP_PropertyLedgerDetailVM
    {
        public Nullable<int> RID { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string Allottee { get; set; }
        public string GSTNo { get; set; }
        public string Department { get; set; }
        public string ReceiptNo { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public string LedgerHead { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public string Description { get; set; }
    }

    public class USP_GeneralPropertyLedgerVM
    {
        public Nullable<int> RegistrationId { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string Applicant { get; set; }
        public string GSTNo { get; set; }
        public string Department { get; set; }
        public string ReceiptNo { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public string LedgerHead { get; set; }
        public string ReceiptType { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public string Description { get; set; }
    }
}
