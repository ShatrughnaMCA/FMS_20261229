
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;

namespace NST.Noida.ERP.FMS.Repository.AcctClosure
{
    public interface IFMSAccountClosureRepository : IFMSRepository<AccountClosure>
    {
        void SaveAccountClosure(AccountClosure accountClosure, int userId);
        void SaveAccountClosureTrans(AccountClosureTran accountClosure, int userId);
        void SaveFinancialYearOpeningBalance(FinancialYearOpeningBalance financialYearOpeningBalance, int userId);
    }
}
