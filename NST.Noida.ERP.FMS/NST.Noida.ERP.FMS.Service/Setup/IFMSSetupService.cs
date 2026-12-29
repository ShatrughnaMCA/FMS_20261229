
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System.Collections.Generic;
using System.Web;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSSetupService : IFMSService
    {
        #region Document Numbering Scheme

        DocumentNumberingSchemeVM GetDocumentNumberingSchemeDropDown();

        DocumentNumberingSchemeVM SaveDocumentNumberingScheme(DocumentNumberingSchemeVM documentNumberingSchemeVM, int userId);

        DocumentNumberingSchemeVM GetDocumentNumberByModuleName(string ModuleName);

        DocumentNumberingSchemeVM GetVoucherNumberByModuleName(string moduleName, string voucherCode);

        void UpdateDocumentNumberingScheme(DocumentNumberingSchemeVM documentNumberingSchemeVM, int userId);

        #endregion

        #region Party Master

        PartyViewModel GetPartyInfoDetailById(PartyViewModel model);

        PartyMasterVM SaveParty(PartyMasterVM PartyMasterVM, int userId);

        PartyMasterVM GetPartyById(int id);

        #endregion

        #region Bank and Branch
        DataSourceResult GetBankListAsDataSource(DataSourceRequest request, BankAccountViewModel model);
        DataSourceResult GetBranchAccountListAsDataSource(DataSourceRequest request, BankAccountViewModel model);
        ActionResponseVM SaveBankAccountData(BankAccountVM bankAccountDataVM, BankLedgerIds bankLedgerIds, int UserId);
        #endregion        

        #region Work Circle

        //WorkCircleVM GetWorkCircleDropDown();
        //ErrorVM AddWorkCircle(WorkCircleVM workCircleVM, int UserId);
        //WorkCircleVM SaveWorkCircleDetails(List<WorkCircleMasterVM> workCircleMasterList, int UserId);
        DataSourceResult GetAllWorkCodeData(DataSourceRequest request);
        //WorkCircleVM GetWorkCircleSectorVillage(int? ProjectCategory, int? WorkCircleId);
        //WorkCircleVM GetWorkCircleByWorkCircleId(int? WorkCircleId);
        DataSourceResult GetNomenclatureInfoListAsDataSource(DataSourceRequest request, NomenclatureViewModel dnvm);
        //WorkCircleDetailsVM GetWorkCircleDetailListByWorkCircleCodeId(int? WorkCircleId);
        #endregion

        #region Financial Year

        FinancialYearVM SaveFinancialYear(FinancialYearVM financialYear, FinancialYearVM curFinancialYear, int userId);

        #endregion

        #region Work Code

        WorkCodeVM GetWorkCodeByWorkCodeId(int? workCodeId);
        ActionResponseVM SaveWorkCode(WorkCodeVM workCodeVM, int userId);
        //List<WorkCircleMasterVM> GetWorkCirclebyDepartmentId(int departmentId);
        DataSourceResult GetWorkCodeData(DataSourceRequest request);

        #endregion

        #region Dashboard Charts
        List<DashboardVM> GetDashboardCharts(object[] parameters);
        #endregion

        #region Payroll

        #region D.A. Rate
        bool SaveDARateData(DARateMasterVM DARateValData, int UserId);
        #endregion

        #region D.A. Rate 66
        bool SaveDARateData66(DARateMaster66VM DARateValDataVM, int UserId);
        #endregion

        #region Gross Pay Payout
        bool SaveGrossPayData66(GrossPayMaster66VM GrosspayDataValVM, int UserId);
        List<ConfigurationVM> GetPaymentType();
        #endregion

        #endregion

        #region Sector & Block

        bool SaveSectorData(SectorVM sectorDataVM, int UserId);
        List<DropDownVM> GetTempChallanType();
        bool SaveBlockData(BlockVM BlockDataVM, int UserId);

        #endregion

        #region Role Management

        //bool SaveUserAmountMapping(ConfigureRoleVM UserDataVM, int UserId);

        DataSourceResult GetAllData(DataSourceRequest request);

        //ConfigureRoleVM GetConfigureRoleById(ConfigureRoleVM configureRoleVM);

        //List<ConfigureRoleVM> GetAllData();

        //List<UserAmountMasterVM> GetAllRoleID();

        #endregion

        #region Auto Function
        DocumentNumberingSchemeVM GetDocumentNumberByModuleNameAutofunction(string ModuleName, ref int CurrentNumbers);
        #endregion Autofucntion

        #region Private Methods

        List<DepartmentMasterVM> DepartmentList();
        //List<WorkCircleMasterVM> GetAllWorkCircle();
        List<COACategoryMasterVM> GetAccountCategoryDropDown();
        List<COALedgerDetailVM> GetAllHeadDropDown(int? accountCategoryId);
        List<COALedgerDetailVM> GetPrimaryDropDown(int? accountHeadId);
        List<FinancialYearVM> GetFinancialYearDropDown();
        List<PaymentAccountHeadVM> GetWorkAccountCode(int? accountHeadId);

        #endregion

        #region User WorkCircle Mapping
        List<UmUserMasterVM> GetUserData(int ApplicationId);

        List<ConfigurationVM> GetWorkCircleData();

        //List<UserWorkCircleMasterVM> GetUserWorkCircleData(int ApplicationId);

        bool SaveUserWorkCircleData(UserWorkCircleMasterVM userWorkCirlceData, int UserId);
        #endregion
        List<UserAmountMasterVM> GetRoleData(int ApplicationId);

        #region Fixed Asset Depriciation
        List<AssetReceivableMasterVM> GetFixedAssetDepData();

        bool SaveFADepriciationData(AssetReceivableMasterVM assetReceivableMasterVM, int UserId);

        #endregion

        #region Head/Subhead

        DataSourceResult GetAllReceiptHead(DataSourceRequest request);
        DataSourceResult GetReceiptSubHeadByHeadId(DataSourceRequest request, int? id);

        #endregion

        ClientServiceViewModel SaveClientRequestData(ClientServiceViewModel model, HttpPostedFileBase idfile, HttpPostedFileBase propertyfile);
        DataSourceResult GetClientRequestListAsDataSource(DataSourceRequest request, ClientServiceViewModel model);
        List<CategoryMasterVM> GetPropertyCategory();
        List<PropertyTypeVM> GetPropertyType(int category_UID);
        List<ConfigurationVM> GetOtherDeductionTypeList();
        DataSourceResult GetERPCommonReport(DataSourceRequest request, ERPDashboardCommonParameterVM model);
        DataSourceResult GetERPCommonDetailReportByCount(DataSourceRequest request, ERPDashboardCommonParameterVM model);
        DataSourceResult GetAllProjectsReportTotalCount(DataSourceRequest request, ERPDashboardCommonParameterVM model);
        DataSourceResult GetProjectReportByWorkCircle(DataSourceRequest request, ERPDashboardCommonParameterVM model);
        DataSourceResult GetWorkCodeListAsDataSource(DataSourceRequest request, WorkCodeViewModel wcvm);
        DataSourceResult GetAccountLedgerListAsDataSource(DataSourceRequest request, LedgerDetailViewModel ldvm);
        WorkCodeViewModel SaveWorkcodeLedgerMapping(WorkCodeViewModel model);
        DataSourceResult GetAccountLedgerByTypeAsDataSource(DataSourceRequest request, LedgerDetailViewModel ldvm);
        DataSourceResult GetReportType(DataSourceRequest request);
        DataSourceResult GetTaxType(DataSourceRequest request);
        DataSourceResult GetPartyType(DataSourceRequest request);
        DataSourceResult GetRequestTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel crvm);
        DataSourceResult GetConfigurationTypeAsDataSource(DataSourceRequest request, ConfigurationViewModel cvm);
        DataSourceResult GetConfigurationsListAsDataSource(DataSourceRequest request, ConfigurationViewModel cvm);
        DataSourceResult GetRequestModuleTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel crvm);
        DataSourceResult GetBankAccountListAsDataSource(DataSourceRequest request, BankAccountViewModel model);
        DataSourceResult GetAccountCategoryAsDataSource(DataSourceRequest request, AccountViewModel avm);
        DataSourceResult GetLedgerAccountDetailAsDataSource(DataSourceRequest request, AccountViewModel avm);
        BankAccountViewModel SaveBankAccountInformation(BankAccountViewModel model);
        DataSourceResult GetReceiptHeadAsDataSource(DataSourceRequest request, ReceiptHeadViewModel model);
        DataSourceResult GetReceiptSubHeadAsDataSource(DataSourceRequest request, ReceiptHeadViewModel model);
        DataSourceResult GetMappedPropertySectorAsDataSource(DataSourceRequest request, VUPropertySectorVM model);
        DataSourceResult GetMappedPropertyBlockAsDataSource(DataSourceRequest request, VUPropertyBlockVM model);
        DataSourceResult GetBudgetTypeMasterAsDataSource(DataSourceRequest request, BudgetTypeViewModel model);
        DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DivisionMasterVM model);
        DataSourceResult GetDivisionAreaListAsDataSource(DataSourceRequest request, DivisionAreaMasterVM model);
        DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, DepartmentMasterVM model);
        DivisionMasterVM SaveDivisionDetail(DivisionMasterVM model);
        string SaveDivisionAreaList(List<DivisionAreaMasterVM> listvm);
        DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, SectorVM model);
        DataSourceResult GetVillageListAsDataSource(DataSourceRequest request, VillageVM model);
        DataSourceResult GetDivisionUserAsDataSource(DataSourceRequest request, UserWorkCircleMasterVM model);
        DataSourceResult GetPartyListAsDataSource(DataSourceRequest request, PartyMasterVM model);
        PartyMasterVM SavePartyMaster(PartyMasterVM partyVM);
        ReceiptHeadViewModel SaveReceiptHead(ReceiptHeadViewModel model);
        DataSourceResult GetEmployeeDetailsAsDataSource(DataSourceRequest request, EmployeeMasterVM model);
        EmployeeBasicInfoVM SaveEmployeeBasicInfo(EmployeeBasicInfoVM model);
        ActionResponseVM SaveEmployeeWorkProfile(List<EmployeeWorkProfileVM> list);
        ActionResponseVM SaveEmployeePayscale(List<EmployeePayscaleVM> list);
        DataSourceResult GetEmployeeDesignationListAsDataSource(DataSourceRequest request, EmployeeDesignationVM model);
        DataSourceResult GetEmployeeWorkProfileAsDataSource(DataSourceRequest request, EmployeeWorkProfileVM model);
        DataSourceResult GetEmployeePayscaleInfoAsDataSource(DataSourceRequest request, EmployeePayscaleVM model);
        DataSourceResult GetReceiptHeadMasterAsDataSource(DataSourceRequest request, ReceiptHeadMasterVM model);
        DataSourceResult GetReceiptGSTEnablementAsDataSource(DataSourceRequest request, ReceiptGSTEnablementVM model);
        ActionResponseVM EnableReceiptHeadByDepartment(List<ReceiptHeadMasterVM> list);
        ActionResponseVM EnableGSTonReceiptHeadByDepartment(List<ReceiptGSTEnablementVM> list);
        ResponseViewModel SaveNomenclatureInfoDetail(List<NomenclatureViewModel> list);
        NomenclatureViewModel GetNomenclatureInfoDetailById(NomenclatureViewModel model);
        ResponseViewModel SaveNomenclatureInfo(NomenclatureViewModel model);
        NomenclatureViewModel GetDocumentCodeByModuleName(string oRDER_INVOICE);
        NomenclatureViewModel GetNamingConventionCodeByModuleName(string moduleName);
        DataSourceResult GetPrimaryBudgetTypeAsDataSource(DataSourceRequest request, BudgetTypeViewModel model);
        ActionResponseVM SaveWorkCodeInfo(WorkCodeViewModel model);
        WorkCodeViewModel GetWorkCodeInfoDetailById(int? id);
        DataSourceResult GetLedgerAccountTypeAsDataSource(DataSourceRequest request, AccountViewModel avm);
        AccountViewModel SaveLedgerAccountInformation(AccountViewModel model);
        AccountViewModel GetLedgerAccountDetailByLedgerId(AccountViewModel model);
        DataSourceResult GetAccountHeadAsDataSource(DataSourceRequest request, AccountViewModel avm);
        DataSourceResult GetPrimaryAccountAsDataSource(DataSourceRequest request, AccountViewModel avm);
        DataSourceResult GetIntermediateAccountAsDataSource(DataSourceRequest request, AccountViewModel avm);
        DataSourceResult GetDivisionalAccountAsDataSource(DataSourceRequest request, AccountViewModel avm);
    }
}
