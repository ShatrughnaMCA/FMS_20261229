
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BankReportVM
    {
        public string BankId { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string AccountNumber { get; set; }
        public string Address { get; set; }
        public string BranchCode { get; set; }
        public string IFSCcode { get; set; }
        public decimal? Balance { get; set; }
    }

    public partial class USPBankAccountReportVM
    {
        public int BankId { get; set; }
        public string BankName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BankCode { get; set; }
        public string AccountNo { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal DebitAmount { get; set; }
    }

    public partial class USPBankAccountBalanceReportVM
    {
        public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BankBranchCode { get; set; }
        public string AccountNo { get; set; }
        public Nullable<decimal> CapitalAmount { get; set; }
        public Nullable<decimal> BalanceReceiptAmount { get; set; }
        public Nullable<decimal> BalancePaidAmount { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }
    }
}
