using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace NST.Noida.ERP.FMS.Repository.Payment.History
{
    public interface IExpenseVoucherHistoryRepository : IFMSRepository<ExpenseVoucherHistory>
    {
        ExpenseVoucherHistory AddVoucherHistory(int RoleID,
              int VoucherCode,
              string VoucherType,
              Nullable<int> Status,
              string EntryType, string Remark, DateTime? CreatedOn, Nullable<int> CreatedBy);

        ExpenseVoucherHistory SaveVoucherHistory(int RoleID,
           int VoucherCode,
           string VoucherType,
           Nullable<int> Status,
           string EntryType, string Remark, DateTime? CreatedOn, Nullable<int> CreatedBy);
    }
}

