using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.FMS.ViewModel.PMSModel;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ExpenseVoucherVM
    {
        public Nullable<Boolean> IsInvoiceExist { get; set; }
        public Nullable<Boolean> IsInvoiceGenerated { get; set; }
        public Nullable<Boolean> IsVoucherGenerated { get; set; }

        public ExpenseVoucherMasterVM ExpenseVoucherMasterVM { get; set; } 
        public List<ExpenseVoucherDetailsVM> ExpenseVoucherDetailsVM { get; set; } 
        public List<ExpenseVoucherWorkDetailsRelationVM> ExpenseVoucherWorkDetailsRelationVM { get; set; } 
        public List<PaymentTermMasterVM> PaymentTermMasterVM { get; set; }

        // public List<ContractorVM> ContractorVM { get; set; }
        //public ContractorVM VendorDetail { get; set; }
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

        public List<BookingInvoiceDeductionVm> InvoiceStandardDeduction { get; set; }
        public List<BookingInvoiceOtherDeductionVM> InvoiceOtherDeduction { get; set; }
        public List<ExpenseDeductionVM> ExpenseDeductionVM { get; set; }
        public List<ExpenseVoucherOrderDetailVM> ExpenseOrderDetailVM { get; set; }
        public ExpenseVoucherOrderDetailVM ContractBondVM { get; set; }
        public ExpenseVoucherRefundDetailVM RefundVoucherVM { get; set; }
    }

    public class ExpenseVoucherViewModel
    {
        public int VoucherCode { get; set; }
        public Nullable<int> InvoiceId { get; set; }
        public string InvoiceCode { get; set; }
        public string InvoiceType { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<Boolean> IsInvoiceExist { get; set; }
        public Nullable<Boolean> IsInvoiceGenerated { get; set; }
        public Nullable<Boolean> IsVoucherGenerated { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string Message { get; set; }

        public ExpenseVoucherMasterVM ExpenseVoucherMasterVM { get; set; }
        public ExpenseVoucherDetailsVM ExpenseVoucherDetailVM { get; set; }
        public ExpenseVoucherOrderDetailVM ExpenseVoucherOrderDetailVM { get; set; }
        public ExpenseVoucherWorkCodeVM ExpenseVoucherWorkCodeVM { get; set; }
        public ExpenseVoucherRefundDetailVM ExpenseVoucherRefundDetailVM { get; set; }

        public List<ExpenseDeductionVM> ExpenseVoucherDeductionList { get; set; }
        public List<ExpenseVoucherDetailsVM> ExpenseVoucherDetailList { get; set; }
        public List<ExpenseVoucherOrderDetailVM> ExpenseVoucherOrderDetailList { get; set; }
        public List<ExpenseVoucherWorkDetailsRelationVM> ExpenseVoucherWorkCodeList { get; set; }
        public List<ExpenseVoucherRefundDetailVM> ExpenseVoucherRefundDetailList { get; set; }
        public List<ExpenseVoucherHistoryVM> ExpenseVoucherHistoryList { get; set; }
        public List<ExpenseTransactionVM> TransactionList { get; set; }
    }

    public class ExpenseVoucherDeductionVM
    {
        public List<BookingInvoiceDeductionVm> standDeducList { get; set; }
        public List<BookingInvoiceOtherDeductionVM> otherDeducList { get; set; }
        public int? BookingId { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? TotalBookingDeduction { get; set; }
        public decimal? TotalBookingPayable { get; set; }
        public string Narration { get; set; }
        public DateTime? VoucherDate { get; set; }
        public int? VoucherCode { get; set; }
        public int? VoucherNumber { get; set; }
    }
}
