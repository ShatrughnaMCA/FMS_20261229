using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Repository
{
    public interface IReceiptRepository
    {
        void AddReceiptIncome(ReceiptIncome addReceipt, int userId, LedgerCodeVM LedgerCodeVM);
        void AddReceiptHead(ReceiptIncomeDetail addReceiptHead);
        void ReverseReceiptTransaction(string vNo, int userId);
        //List<BankMaster> GetBankMasterDetail();
        //List<BranchMaster> GetBankBranchMasterDetail();
        void CreateReceiptOther(ReceiptIncome receiptDetailAddModelVM);
        void AddReceiptDue(ReceiptDue addReceipt, int userId, LedgerCodeVM LedgerCodeVM, List<PaymentSchedule> paymentSchedule); //, PaymentSchedule paymentSchedule
        void AddDue(List<ReceiptDueDetail> addReceipt, int userId, string VoucherNo, int FYId, int departmentID, int partyID);

        void saveReceiptDue(ReceiptDue addReceipt, int userId);
        int UpdateReceiptDueIfMismatchLMS(object[] parameters);
        void UpdateScheduleData(PaymentSchedule schedule, int userId);
        void SaveReceiptMaster(ReceiptIncome primaryReceipt, int userId);
        void AddReceiptAccountTransaction(ReceiptIncome primaryReceipt, int userId, LedgerCodeVM ledgerCodeVM);
        void SaveReceiptIncomeData(ReceiptIncome primaryReceipt, int userID);
        List<AccountTransaction> GetAccountTransactionList(ReceiptIncome receipt, int userId);
    }
}
