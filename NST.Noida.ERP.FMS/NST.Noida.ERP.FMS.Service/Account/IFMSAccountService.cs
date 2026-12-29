using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSAccountService: IFMSService
    {
        usp_mapLedger_Result SaveUSPAccountLedgerMapping(object[] parameters);
        List<ChartOfAccountGridVM> GetUSPChartOfAccountDetails(object[] parameters);

        List<AccountClosureTransVM> GetAccountClosureAccounts(object[] parameters);
        ActionResponseVM SaveVerifiedAccounts(List<AccountClosureTransVM> accountClosureTransVM, int UserId);
        bool SubmitAccountClosure(AccountClosureVM accountClosureVM, int UserId);
        ActionResponseVM CheckAccountClosureStatus(int dateTimeYear);
        AccountClosureVM InitiateAccountClosureProcess(int dateTimeYear, int UserId);
        DataSourceResult GetAccountCategoryAsDataSource(DataSourceRequest request, LedgerAccountViewModel model);
        DataSourceResult GetLedgerAccountTypeAsDataSource(DataSourceRequest request, LedgerAccountViewModel model);
        DataSourceResult GetPrimaryAccountAsDataSource(DataSourceRequest request, LedgerAccountViewModel model);
        DataSourceResult GetIntermediateAccountAsDataSource(DataSourceRequest request, LedgerAccountViewModel model);
        DataSourceResult GetDivisionalAccountAsDataSource(DataSourceRequest request, LedgerAccountViewModel model);
        DataSourceResult GetLedgerAccountDetailAsDataSource(DataSourceRequest request, LedgerAccountViewModel model);
        LedgerAccountViewModel SaveLedgerAccountDetail(LedgerAccountViewModel model);
        DataSourceResult GetAccountHeadAsDataSource(DataSourceRequest request, LedgerAccountViewModel model);
    }
}
