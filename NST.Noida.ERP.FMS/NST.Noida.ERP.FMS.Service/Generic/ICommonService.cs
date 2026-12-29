using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.PIMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service
{
    public interface ICommonService : IFMSService
    {
        int GetCurrentFYId();
        List<UmUserDepartmentTran> GetUmDepartmentUserData(int UserId);
        DataSourceResult GetDropDownListByTypeAsDataSource(DataSourceRequest request, DropDownListVM ddvm);
        DataSourceResult GetUserListByTypeAsDataSource(DataSourceRequest request, DropDownListVM ddvm);

        UserViewModel GetUserDetailByRefId(int refid);
        UserViewModel GetUserDetailByUsername(string username);
        DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, DepartmentDivisionVM ddvm);
        DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DepartmentDivisionVM ddvm);
        DataSourceResult GetChangeRequestTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel ddvm);
        DataSourceResult GetFinanialYearListAsDataSource(DataSourceRequest request, FinancialYearVM fyvm);
        DataSourceResult GetWorkcodeListAsDataSource(DataSourceRequest request, WorkCodeViewModel wcvm);
        DataSourceResult GetBankListAsDataSource(DataSourceRequest request, BankViewModel bvm);
        DataSourceResult GetBanksBranchListAsDataSource(DataSourceRequest request, BankViewModel bvm);
        DataSourceResult GetChallanReceiptHeadAsDataSource(DataSourceRequest request);
        DataSourceResult GetChallanReceiptSubHeadAsDataSource(DataSourceRequest request, int? id);
        DataSourceResult GetRegistrationIdListAsDataSource(DataSourceRequest request, DropDownListVM model);
        ReceiptChallanViewModel GetApplicantDetailForChallanById(ReceiptChallanViewModel model);
        ReceiptChallanViewModel SaveAndGenerateChallan(ReceiptChallanViewModel model);
        DataSourceResult GetAccountsOfficerListAsDataSource(DataSourceRequest request, UserViewModel model);
        DataSourceResult GetERPUserListAsDataSource(DataSourceRequest request, UserViewModel model);

        ERPActionInformationVM SaveERPActionInformation(ERPActionInformationVM model);
        DataSourceResult GetERPActionInformationAsDataSource(DataSourceRequest request, ERPActionInformationVM model);
        ERPActionInformationVM SaveERPUsersActionInformation(ERPActionInformationVM info);
        DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm);
        DataSourceResult GetBlockListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm);
        DataSourceResult GetBankApiUserListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm);
        DataSourceResult GetApiPaymentModeListAsDataSource(DataSourceRequest request, PaymentModeVM model);
        DataSourceResult GetVendingZoneListAsDataSource(DataSourceRequest request, DepartmentDivisionVM ddvm);
        DataSourceResult GetPMSConfigurationMasterAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetApproverListAsDataSource(DataSourceRequest request, VUApplicationUserVM ddvm);
        DataSourceResult GetFMSConfigurationAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetPropertyTypeListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm);
        List<AccountViewModel> GetAccountLedgerListByType(AccountViewModel model);
        DataSourceResult GetFMSConfigurationListAsDataSource(DataSourceRequest request, ConfigurationViewModel model);
        DataSourceResult GetPMSConfigurationListAsDataSource(DataSourceRequest request, ConfigurationViewModel model);

        NomenclatureViewModel GetNamingConventionCodeByModuleName(string moduleName);
    }
}
