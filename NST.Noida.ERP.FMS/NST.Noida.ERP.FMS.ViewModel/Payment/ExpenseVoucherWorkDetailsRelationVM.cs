
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    //public partial class ExpenseVoucherWorkDetailsRelationVM
    //{
    //    public int ID { get; set; }
    //    public Nullable<int> VoucherCode { get; set; }
    //    public Nullable<int> WorkCode { get; set; }
    //    public Nullable<decimal> WorkCodeBudget { get; set; }
    //    public Nullable<decimal> Balance { get; set; }
    //    public Nullable<int> AccountCode { get; set; }
    //    public Nullable<bool> IsActive { get; set; }

    //    public Nullable<bool> Is_Visible { get; set; }

    //    public WorkCodeVM WorkCodeDataVal { get; set; }

    //    public Nullable<int> ProjectID { get; set; }
    //    public Nullable<decimal> ExpenseAmount { get; set; }
    //    public Nullable<int> CreatedBy { get; set; }
    //    public Nullable<System.DateTime> CreatedOn { get; set; }
    //    public Nullable<int> ModifiedBy { get; set; }
    //    public Nullable<System.DateTime> ModifiedOn { get; set; }
    //    public string WorkCodeId { get; set; }
    //    public string WorkCodeDescription { get; set; }
    //}

    public class ExpenseVoucherWorkDetailsRelationVM
    {
        public int ID { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> WorkCode { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> WorkCodeBudget { get; set; }
        public Nullable<decimal> Balance { get; set; }
        public Nullable<int> AccountCode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> Is_Visible { get; set; }
        public Nullable<int> ProjectID { get; set; }
        public Nullable<decimal> ExpenseAmount { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public Nullable<int> DivisionId { get; set; }

        public WorkCodeVM WorkCodeDataVal { get; set; }
    }

    public class ExpenseVoucherWorkCodeVM
    {
        public int ID { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> WorkCode { get; set; }
        public Nullable<decimal> Balance { get; set; }
        public Nullable<int> AccountCode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> ProjectID { get; set; }
        public Nullable<decimal> ExpenseAmount { get; set; }

        public string WorkCodeId { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> WorkCodeBudget { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public decimal BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> EstimatedBudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBudgetBalance { get; set; }
    }
}
