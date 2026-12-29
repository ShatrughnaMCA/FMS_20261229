using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NST.Noida.ERP.FMS.Repository.Payment.History
{
    public class ExpenseVoucherHistoryRepository : FMSRepository<ExpenseVoucherHistory>, IExpenseVoucherHistoryRepository
    {
        public ExpenseVoucherHistoryRepository(DbContext context) : base(context) { }
        #region History
        public ExpenseVoucherHistory AddVoucherHistory(int RoleID,
           int VoucherCode,
           string VoucherType,
           Nullable<int> Status,
           string EntryType, string Remark, DateTime? CreatedOn, Nullable<int> CreatedBy )
        {
            return SaveVoucherHistory(
               RoleID,
               VoucherCode,
               VoucherType,
               Status,
               EntryType,
               Remark, CreatedOn,
               CreatedBy
               );
        }
        public ExpenseVoucherHistory SaveVoucherHistory(int RoleID,
           int VoucherCode,
           string VoucherType,
           Nullable<int> Status,
           string EntryType, string Remark, DateTime? CreatedOn, Nullable<int> CreatedBy)
        {
            var accountTransaction = new ExpenseVoucherHistory
            {
                RoleID = RoleID,
                VoucherCode = VoucherCode,
                VoucherType = VoucherType,
                Status = Status,
                EntryType = EntryType,
                Remark = Remark,
                CreatedOn = CreatedOn,
                CreatedBy = CreatedBy
            };
            return accountTransaction;

        }
        #endregion
    }
}
