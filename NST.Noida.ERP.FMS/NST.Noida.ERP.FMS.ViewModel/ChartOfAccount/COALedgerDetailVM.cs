using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public partial class COALedgerDetailVM
    {
        public int LedgerId { get; set; }
        public int AccountTypeId { get; set; }
        public string LedgerName { get; set; }
        public string AccountLedegerCode { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntemediateAccountId { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; }
        public string LogicalDigit { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public string Description { get; set; }
        public string ReferenceType { get; set; }
        public string LedgerAccountNo { get; set; }
        public string LedgerCode { get; set; }
        public decimal AmountDebit { get; set; }
        public decimal AmountCredit { get; set; }
        public decimal ClosingBalance { get; set; }
        public int ChildCount { get; set; }
    }

    public class LedgerDetailViewModel
    {
        public int LedgerId { get; set; }
        public int AccountTypeId { get; set; }
        public string LedgerName { get; set; }
        public string AccountLedegerCode { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntemediateAccountId { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; }
        public string LogicalDigit { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public string Description { get; set; }
        public string ReferenceType { get; set; }
        public string LedgerAccountNo { get; set; }
        public string LedgerCode { get; set; }
        public string LegacyAccountCode { get; set; }

        public string AccountType { get; set; }
        public string AccountCategory { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string DivisionalAccount { get; set; }
    }

    public class AccountViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string LedgerCode { get; set; }
        public string LedgerAccountNo { get; set; }
        public Nullable<int> AccountId { get; set; }
        public string AccountName { get; set; }
        public string AccountCode { get; set; }
        public string AccountLedgerCode { get; set; }
        public Nullable<int> AccountTypeId { get; set; }
        public string AccountType { get; set; }
        public string AccountTypeCode { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public string AccountCategory { get; set; }
        public string CategoryCode { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public string AccountHeadCode { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public string PrimaryAccount { get; set; }
        public string PrimaryCode { get; set; }
        public Nullable<int> IntermediateAccountId { get; set; }
        public string IntermediateAccount { get; set; }
        public string IntermediateCode { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; }
        public string DivisionalAccount { get; set; }
        public string DivisionalCode { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
       
        public string LogicalDigit { get; set; }
        public string Description { get; set; }
        public string ReferenceType { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public string ActionType { get; set; }
        public Nullable<int> FilterTypeId { get; set; }
        public string FilterType { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
    }
}
