using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.PMSModel;
//using NST.Noida.ERP.FMS.ViewModel.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NST.Noida.ERP.FMS.Repository.Payment.ExpenseVoucherRepository
{
    public interface IFMSExpenseVoucherRepository : IFMSRepository<ExpenseVoucherMaster>
    {
        void CreateVoucherHistory(List<ExpenseVoucherHistory> voucherHistory, int userId);
        //void CreateVoucherHistory(VoucherApprovalHistory voucherHistory, int userId);
        void CreateExpenseVoucher(ExpenseVoucherMaster expenseVoucher, int userId, bool? lastApprover, string EntryType);
        ExpenseVoucherMaster SaveExpenseVoucher(ExpenseVoucherMaster expenseVoucher);
        //void CreateExpenseVoucher(ExpenseVoucherMaster expenseVoucher, int userId, string EntryType);
        List<dynamic> ExpenseVoucherDetailGetName(List<ExpenseVoucherDetail> expenseVoucherDetails);
        List<Configuration> GetAccountCodeByWorkCode(int? WorkCodeId);
        List<Configuration> GetAllSavedVendor();
        List<dynamic> ExpenseVoucherGetVendorName(List<ExpenseVoucherMaster> expenseVoucher);
        //IQueryable<AccountTransaction> GetAllAccountTransaction();

        List<dynamic> GetAccountTransactionDetails(string VoucherNumber);

        //List<dynamic> GetContractorDetails();
        IQueryable<dynamic> ExpenseVoucherGet(int VendorCode);
        ExpenseVoucherMaster IsReferenceKeyExists(string referencenumber);
        //void CreateExpenseVoucherByBookingId(ExpenseVoucherMaster expenseVoucher, List<BookingInvoiceDeduction> deduction, List<BookingInvoiceOtherDeduction> otherDeduction, int userId, bool? lastApprover, string EntryType);
        //bool RemoveInvoiceOtherDeduction(List<BookingInvoiceOtherDeductionVM> otherDeducList);
        bool RemoveExpenseVoucherDetails(List<ExpenseVoucherDetail> voucherDetails);
        void CreateExpenseVoucherTransaction(ExpenseVoucherMaster expenseMaster);
    }
}
