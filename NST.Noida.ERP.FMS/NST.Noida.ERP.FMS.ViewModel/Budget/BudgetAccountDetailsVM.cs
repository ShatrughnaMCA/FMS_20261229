using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetAccountDetailsVM
    {
        public int Id { get; set; }
        public Nullable<int> AccountId { get; set; }
        public Nullable<int> ActionAccountId { get; set; }
        public Nullable<int> AccountTypeId { get; set; }
        public Nullable<int> AccountTypeRefId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntermediateAccountId { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; }
        public Nullable<int> SourceAccountId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }

        public string AccountType { get; set; }
        public string AccountName { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string IntermediateAccount { get; set; }
        public string DivisionalAccount { get; set; }
        public string SourceAccount { get; set; }
        public string AccountCode { get; set; }
        public string LogicalDigit { get; set; }
        public string LedgerCode { get; set; }
        public string AccountLedgerCode { get; set; }
        public string Description { get; set; }
        public string AccountDescription { get; set; }
        public string ReturnType { get; set; }
        public string ActionType { get; set; }
        public string Message { get; set; }
    }
}
