using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using System.Data.Entity;

namespace NST.Noida.ERP.FMS.Repository.AcctClosure
{
    public class FMSAccountClosureRepository : FMSRepository<AccountClosure>, IFMSAccountClosureRepository
    {
        public FMSAccountClosureRepository(DbContext context) : base(context) { }

        public void SaveAccountClosure(AccountClosure accountClosure, int userId)
        {
            if (accountClosure.AccountClosureId != 0)
            {
                _addOrUpdateHelper.Modified(_context, accountClosure, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, accountClosure, userId);
            }
        }

        public void SaveAccountClosureTrans(AccountClosureTran accountClosure, int userId)
        {
            if (accountClosure.AccountClosureId != 0 && accountClosure.AccountClosureTransId != 0)
            {
                _addOrUpdateHelper.Modified(_context, accountClosure, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, accountClosure, userId);
            }
        }

        public void SaveFinancialYearOpeningBalance(FinancialYearOpeningBalance financialYearOpeningBalance, int userId)
        {
            if (financialYearOpeningBalance.FinancialYearOBId != 0)
            {
                _addOrUpdateHelper.Modified(_context, financialYearOpeningBalance, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, financialYearOpeningBalance, userId);
            }
        }
    }
}
