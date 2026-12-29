using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Repository.Budget
{
    public interface IFMSBudgetRepository : IFMSRepository<PrimaryBudget>
    {
        #region Annual Budget
        void CreateAnnualBudget(PrimaryBudget primaryBudget, int userId);
        List<PMSConfigurationVM> GetProjectTypeOnCategory(int ProjectCategory);
        List<Configuration> GetVillSectorFlagForDropDown(int DepartmentId, int ProjectCategoryId);
        List<Configuration> GetVillSectorDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue);
        List<Configuration> GetWorkCircleDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue, int SectorVillage);
        bool AddWorkCode(WorkCode workCode);
        List<Configuration> GetProjectCodeDropDown(string WorkCode);
        void SaveBudgetAllocationData(PrimaryBudgetAllocationDetail budgetAllocationVM);
        //void SaveBudgetAllocationProjectData(BudgetAllocationProject budgetAllocationProjectVM);
        List<dynamic> PrimaryBudgetAllocteDetailGetName(List<PrimaryBudgetAllocationDetail> budgetDetailAllocateVM);

        DataSourceResult SearchAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM budgetAllocationVM);
        #endregion

        #region Budget Transfer
        List<dynamic> GetAllWorkCodeDropDownByAccountHead(int accountHeadId);
        #endregion

        #region Budget Estimation
        List<Configuration> GetWorkCircleDropDown(int DepartmentId, int UserID);

        void SaveBudgetEstimationData(BudgetEstimationDetail budgetEstimationVM, int UserId);

        List<dynamic> PrimaryBudgetEstimateDetailGetName(List<PrimaryBudgetEstimationDetail> budgetDetailAllocateVM);

        //void SaveBudgetApproverData(BudgetEstimationApproval BudgetApproverData, int UserId);

        #endregion

        #region Budget Closure
        void SavePrimaryBugetInitiateDetails(PrimaryBudget primaryBudget, int UserId);

        #endregion

        #region Budget Upload

        List<ImportBudgetErrorVM> ImportBulkBudgetData(List<ImportBudgetVM> dBlstBudgetData);
        DataSourceResult ReadAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM model);

        #endregion
    }
}
