using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetClosureVM
    {
        public int ClosureYear { get; set; }
        public System.DateTime? ClosureDate { get; set; }

        public bool? ClosureStatus { get; set; }
    }

    public class BudgetClosureReportVM
    {
        public Nullable<int> FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
        public string ClosureStatus { get; set; }
        public Nullable<bool> IsBudgetClosed { get; set; }
        public Nullable<DateTime> ClosureDate { get; set; }
        public Nullable<decimal> FyReceiptBudget { get; set; }
        public Nullable<decimal> TotalReceiptAmount { get; set; }
        public Nullable<decimal> OutstandingReceipt { get; set; }
        public Nullable<decimal> FyPaymentBudget { get; set; }
        public Nullable<decimal> ApprovedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
    }
}
