using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service.AcctTransaction
{
    public interface IFMSAccountTransactionService : IFMSService
    {
        AccountTransaction CreateAccountTransactionByExpenseVoucherDetail(string VNo, ExpenseVoucherDetailsVM expenseVoucherDetailsVM, bool IsDebit = false);
    }
}
