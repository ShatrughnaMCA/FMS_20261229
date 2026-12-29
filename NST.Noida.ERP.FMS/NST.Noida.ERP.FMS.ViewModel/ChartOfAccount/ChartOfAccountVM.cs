using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ChartOfAccountVM
    {
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string AccountLedegerCode { get; set; }
        public int AccountHeadId { get; set; }
        public int AccountTypeId { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public int PrimaryAccountId { get; set; }
        public int IntemediateAccountId { get; set; }

        public decimal AmountDebit { get; set; }
        public decimal AmountCredit { get; set; }
        public decimal ClosingBalance { get; set; }
        public int ChildCount { get; set; }
    }
    public class ChartOfAccountGridVM
    {
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string AccountLedegerCode { get; set; }
        public int accountHeadId { get; set; }
        public int AccountTypeId { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public int PrimaryAccountId { get; set; }
        public int IntemediateAccountId { get; set; }

        public decimal AmountDebit { get; set; }
        public decimal AmountCredit { get; set; }
        public decimal ClosingBalance { get; set; }
        public int ChildCount { get; set; }
    }

    public class LedgerAccountViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<int> LedgerTypeId { get; set; }
        public string LedgerType { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public string AccountCategory { get; set; }
        public Nullable<int> AccountTypeId { get; set; }
        public string AccountType { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; } //2
        public string PrimaryAccount { get; set; }
        public Nullable<int> IntermediateAccountId { get; set; } //3
        public string IntermediateAccount { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; } //4
        public string DivisionalAccount { get; set; }
        public string LedgerCode { get; set; }
        public string AccountLedgerCode { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public string Description { get; set; }
        public string ReferenceType { get; set; }
        public string Message { get; set; }
        public Nullable<int> UserRefId { get; set; } 
    }
}
