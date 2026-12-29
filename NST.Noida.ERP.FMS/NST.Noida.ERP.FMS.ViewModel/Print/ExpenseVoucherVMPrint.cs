
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ExpenseVoucherVMPrint
    {
        
        public ExpenseVoucherMasterVM ExpenseVoucherMasterVM { get; set; }
        public List<ExpenseVoucherDetailsVM> ExpenseVoucherDetailsVM { get; set; }
        public List<ExpenseVoucherWorkDetailsRelationVM> ExpenseVoucherWorkDetailsRelationVM { get; set; }
        public List<PaymentTermMasterVM> PaymentTermMasterVM { get; set; }
        public List<PartyMasterVM> ContractorVM { get; set; }
        public PartyMasterVM VendorDetail { get; set; }
        public List<WorkCodeVM> WorkCodeVM { get; set; }
        public List<ConfigurationVM> AccountCodeDropDownVM = new List<ConfigurationVM>();
        public List<TDSCategoryAVM> TDSVM = new List<TDSCategoryAVM>();
        public ExpenseVoucherMasterVM InvoiceMaster { get; set; }
        public List<ExpenseVoucherDetailsVM> InvoiceDetailValue { get; set; }
        public List<ExpenseVoucherWorkDetailsRelationVM> InvoiceWorkDetailsRelation { get; set; }
        public List<PaymentAccountTransactionVM> PaymentAccountTransactionVM { get; set; }
        public List<ExpenseVoucherHistoryVM> expenseVoucherHistoryVM { get; set; }
    }
}
