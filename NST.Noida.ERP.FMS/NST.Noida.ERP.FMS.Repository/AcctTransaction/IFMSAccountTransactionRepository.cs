using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Repository.AcctTransaction
{
    public interface IFMSAccountTransactionRepository : IFMSRepository<AccountTransaction>
    {
        IQueryable<AccountTransaction> GetAllAccountTransaction();

        AccountTransaction CreateAccountTransaction(string VNo,
           int GlCode,
           Nullable<decimal> Credit,
           Nullable<decimal> Debit,
           string Description, int departmentId, Nullable<int> PartyId,
               string TransactionType);

        AccountTransaction CreateAccountTransaction(int Id,
            string VNo,
            Nullable<System.DateTime> VDate,
            string CrCode,
            decimal CrRate,
            int GlCode,
            Nullable<decimal> DrAmt,
            Nullable<decimal> CrAmt,
            Nullable<decimal> LocalDrAmt,
            Nullable<decimal> LocalCrAmt,
            string Narration,
            string Remarks,
            string Source,
            Nullable<int> SNO,
            Nullable<int> CbCode,
            Nullable<int> CreatedById,
            Nullable<int> ReferenceId,
            Nullable<int> FYId,
            Nullable<System.DateTime> DueDate,
            Nullable<int> SlCode,
            Nullable<int> BranchId,
            string VMiti,
            string AgentCode,
            Nullable<bool> IsActive, int departmentId, Nullable<int> PartyId,
              string   TransactionType);

        List<AccountTransaction> CreateExpenseVoucherTransaction(ExpenseVoucherMaster expvoucher);
        List<AccountTransaction> CreatePaymentVoucherTransaction(PaymentVoucherVendorMaster expvoucher);
        List<AccountTransaction> CreateJournalVoucherTransaction(JournalVoucherMaster expvoucher);
    }
}
