using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSAccountClosureService : IFMSService
    {
        List<AccountClosureTransVM> GetAccountClosureAccounts(object[] parameters);
        ActionResponseVM SaveVerifiedAccounts(List<AccountClosureTransVM> accountClosureTransVM, int UserId);
        bool SubmitAccountClosure(AccountClosureVM accountClosureVM, int UserId);
        ActionResponseVM CheckAccountClosureStatus(int dateTimeYear);
        AccountClosureVM InitiateAccountClosureProcess(int dateTimeYear, int UserId);
    }
}
