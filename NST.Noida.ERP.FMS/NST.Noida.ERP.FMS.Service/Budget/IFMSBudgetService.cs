using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;
using System.Web;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSBudgetService : IFMSService
    {
        #region Annual Budget
        BudgetAnnualSaveVM CreateAnnualBudget(BudgetAnnualSaveVM budgetAnnualVM, int userId);
        BudgetAnnualGetVM GetAnnualBudget(int FinancialYearId);
        BudgetAllocationGetVM GetBudgetAllocation(int FinancialYearId, int UserId, int RoleId);
        //List<MasterDataConfigVM> GetProjectTypeOnCategory(int ProjectCategory);
        List<ConfigurationVM> GetVillSectorFlagForDropDown(int DepartmentId, int ProjectCategoryId);
        List<ConfigurationVM> GetVillSectorDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue);
        List<ConfigurationVM> GetWorkCircleDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue, int SectorVillage);
        //WorkCodeSaveResultVM AddWorkCode(WorkCodeVM workCode);
        List<WorkCodeVM> GetAllWorkCodeDropDown(int DepartmentId);
        List<ConfigurationVM> GetProjectCodeDropDown(string WorkCode);
        List<BudgetAllocationDetailVM> GetBudgetAllocationGridData();
        ActionResponseVM SaveBudgetAllocationData(BudgetAllocationDetailVM budgetAllocationVM, int userId);
        //PrimaryBudgetAllocationDetailGridVM GetBudgetDataById(int BudgetId);
        //List<PrimaryBudgetAllocationDetailGridVM> SearchBudgetAllocation(BudgetAllocationDetailVM budgetAllocationVM);

        List<WorkCodeVM> GetAllWorkCodeDropDownByWorkCircleId(int workCircleId);
        List<WorkCodeVM> GetAllWorkCodeDropDownByDepartmentId(int departmentId);

        List<WorkCodeBugetDetailVM> GetWorkCodeBudgetBalanceByDepartmentId(object[] parameters);
        DataSourceResult SearchAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM budgetAllocationVM);

        #endregion

        #region Budget Allocation
        List<PaymentAccountHeadVM> GetAccountHeadsByLedgerId(object[] parameters);
        #endregion

        #region Budget Transfer

        List<WorkCodeVM> GetAllWorkCodeDropDownByAccountHead(int accountHeadId);

        BudgetTransferVM GetAllBudgetDetailsByWorkCode(object[] parameters);
        BudgetHeadAccountViewModel GetPrimaryAnnualBudgetById(BudgetHeadAccountViewModel model);
        ResponseViewModel SaveTransferBudgetDetails(List<BudgetTransferMstVM> workCodeBudgetTransfer, int userId);

        //List<MasterDataConfigVM> GetProjectCategoryDropDown();

        #endregion

        #region Budget Estimation
        bool IsBudgetClosedForFinancialYear(int financialYear);

        List<ConfigurationVM> GetWorkCircleDropDown(int DepartmentId, int UserID);

        List<WorkCodeVM> GetAllWorkCodeDropDownByCircleId(int WorkCircleId);

        ActionResponseVM SaveBudgetEstimationData(BudgetAllocationDetailVM budgetEstimationVM, int UserId);

        //BudgetAllocationGetVM GetBudgetEstimationData(int FinancialYearId, int userId, int RoleId);

        //PrimaryBudgetEstimationDetailVM GetBudgetEstimateDataById(int BudgetId);

        //List<PrimaryBudgetEstimationDetailVM> GetBudgetEstimateDataListById(int BudgetId);

        //bool SendForNextApproval(BudgetEstimateRemarkStatusVM budgetRemarkDataVM, int UserId);

        //DataSourceResult GetAllBudgetEstimationDetails(DataSourceRequest request, PrimaryBudgetEstimationDetailVM budgetEstimationVM, int userId);

        //bool BudgetSentForApproval(List<BudgetEstimationGridDataVM> budgetDataForApproval, int UserId);

        //List<BudgetEstimateApproverDataVM> GetBudgetApproverData(int UserId, int FinancialYearId, int DepartmentId, int WorkCircleId);
        BudgetAllocationDetailVM GetBudgetAllocationDataById(BudgetAllocationDetailVM data);
        //List<BudgetEstimateApproverDataVM> GetApproverWorkCircleData(int WorkCircleId, int UserId);
        #endregion

        #region Budget Closed
        bool? GetIfBudgetClosed(int financialYear);
        
        bool InitiateBudgetClosureProcess(string financialYear, int UserId);

        DataSourceResult GetBudgetClosureReportAsDataSource(DataSourceRequest request, BudgetMasterVM model);

        bool CloseBudgetClosureProcess(int financialYear, int UserId);
        List<ImportBudgetErrorVM> ImportBulkBudgetData(IEnumerable<HttpPostedFileBase> uploadFile);
        List<DropDownVM> GetConfigurationListByType(DropDownVM ddvm);
        DataSourceResult GetPrimaryAnnualBudgetListAsDataSource(DataSourceRequest request, PrimaryAnnualBudgetViewModel model);
        BudgetAllocationDetailVM GetBudgetDetailsById(BudgetAllocationDetailVM model);
        PrimaryAnnualBudgetViewModel SavePrimaryAnnualBudget(PrimaryAnnualBudgetViewModel model);
        List<DropDownVM> GetDepartmentListByType(DropDownVM ddvm);
        List<FinancialYearVM> GetFinancialYearList(DropDownVM ddvm);
        FinancialYearVM GetFinancialYearDetailById(DropDownVM ddvm);
        DataSourceResult GetAuthorityBudgetProjectTypeListAsDataSource(DataSourceRequest request, DropDownVM model);
        DataSourceResult GetAuthorityBudgetByProjectTypeAsDataSource(DataSourceRequest request, BudgetHeadAccountViewModel model);
        BudgetHeadAccountViewModel SaveAuthorityBudgetByProjectType(BudgetHeadAccountViewModel model);
        DataSourceResult GetBudgetSummaryListAsDataSource(DataSourceRequest request, BudgetSummaryViewModel model);
        DataSourceResult GetAccountTypeListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetAccountCategoryListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetWorkCodeListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetFinancialYearListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetAccountLedgerListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetBudgetMasterDataAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        BudgetMasterVM SaveBudgetMasterData(BudgetMasterVM budget);
        DataSourceResult GetBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetBudgetAccountTypeAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetBudgetAccountHeadAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetPrimaryBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetIntermediateBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetDivisionalBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetSourceBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        BudgetAccountDetailsVM SaveBudgetAccountDetails(BudgetAccountDetailsVM model);
        DataSourceResult GetPrimaryBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetIntermediateBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetDivisionalBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetSourceBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model);
        DataSourceResult GetAnnualBudgetMasterDataAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        BudgetSummaryViewModel SaveBudgetSummaryDetail(BudgetSummaryViewModel model);
        DataSourceResult GetProjectTypeListAsDataSource(DataSourceRequest request, ProjectViewModel model);
        DataSourceResult GetProjectCodeDetailListAsDataSource(DataSourceRequest request, ProjectViewModel model);
        ResponseViewModel SaveBudgetAllocationDetail(List<BudgetAllocationDetailVM> list);
        DataSourceResult ReadAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM model);
        DataSourceResult GetBudgetAllocatedWorkCodeListAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetTransferedBudgetAsDataSource(DataSourceRequest request, BudgetTransferViewModel model);
        VUWorkCodeBudgetBalanceVM GetWorkCodeBudgetInformationById(int workcodeId);
        DataSourceResult GetBudgetAllocationDetailsAsDataSource(DataSourceRequest request, BudgetMasterViewModel model);
        DataSourceResult GetBudgetTypeMasterAsDataSource(DataSourceRequest request, BudgetTypeViewModel model);
        DataSourceResult GetAllocatedBudgetAsDataSource(DataSourceRequest request,BudgetAllocationDetailVM model);
        BudgetMasterViewModel GetAllocatedBudgetDetailById(BudgetMasterViewModel model);
        DataSourceResult GetBudgetBalanceReportAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetTransferedBudgetReferenceNoAsDataSource(DataSourceRequest request, BudgetTransferViewModel model);
        DataSourceResult GetUSPBudgetBalanceReportAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetBudgetEstimationDetailAsDataSource(DataSourceRequest request, BudgetEstimationDetailVM model);
        ResponseViewModel SaveBudgetEstimationDetail(List<BudgetEstimationDetailVM> estimationList);
        ResponseViewModel SaveBudgetAllotment(List<BudgetAllocationDetailVM> list);
        BudgetClosureReportVM GetBudgetClosureReport(BudgetClosureReportVM model);

        #endregion
    }
}