
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;


namespace NST.Noida.ERP.FMS.Service
{
    public class FMSBudgetService : FMSService, IFMSBudgetService
    {
        private readonly int _FC_UserId = Convert.ToInt16(ConfigurationManager.AppSettings["FCUserId"]);
        private ICommonService _commonService;
        private IFMSSetupService _fmsSetupService;
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSBudgetService(ICommonService commonService, IFMSSetupService fMSSetupService)
        {
            _commonService = commonService;
            _fmsSetupService = fMSSetupService;
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }

        #region Annual Budget
        public BudgetAnnualSaveVM CreateAnnualBudget(BudgetAnnualSaveVM budgetAnnualVM, int userId)
        {
            var primaryBudget = mapper.Map<PrimaryBudget>(budgetAnnualVM.PrimaryBudgetVM);
            //primaryBudget.BudgetDetails = mapper.Map<List<BudgetDetail>>(budgetAnnualVM.BudgetDetailVMs);
            _fMSUnitOfWork.BudgetRepository.CreateAnnualBudget(primaryBudget, userId);
            _fMSUnitOfWork.Save();
            budgetAnnualVM.PrimaryBudgetVM = mapper.Map<PrimaryBudgetVM>(primaryBudget);
            //budgetAnnualVM.BudgetDetailVMs = mapper.Map<List<BudgetDetailVM>>(primaryBudget.BudgetDetails);
            return budgetAnnualVM;
        }

        public BudgetAnnualGetVM GetAnnualBudget(int FinancialYearId)
        {
            var budgetAnnualVM = new BudgetAnnualGetVM();
            //var primaryBudget = _fMSUnitOfWork.BudgetRepository.GetByOptions(x => x.FinancialYearId == FinancialYearId, "BudgetDetails");
            //if (primaryBudget != null)
            //{
            //    budgetAnnualVM.PrimaryBudgetVM = mapper.Map<PrimaryBudgetVM>(primaryBudget);
            //    //budgetAnnualVM.BudgetDetailVMs = mapper.Map<List<BudgetDetailVM>>(primaryBudget.BudgetDetails);
            //}
            //budgetAnnualVM.BudgetSources = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ConfigurationRepository.GetAll(x => x.ConfigType == DropDownItems.BudgetSource.ToString()));
            //budgetAnnualVM.BudgetFundingCostTypes = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ConfigurationRepository.GetAll(x => x.ConfigType == DropDownItems.BudgetFundingCostType.ToString()));
            //budgetAnnualVM.FinancialYears = mapper.Map<List<FinancialYearVM>>(_fMSUnitOfWork.FinancialYearRepository.GetAll());
            //budgetAnnualVM.FinancialYear = budgetAnnualVM.FinancialYears.FirstOrDefault(x => x.Id == FinancialYearId);
            //object[] parameters = { };
            //string spQuery = "[FMS].[usp_GetRetainedEarningBalance]";
            //budgetAnnualVM.RetainedEarningVMs = mapper.Map<List<RetainedEarningBalanceVM>>(_fMSUnitOfWork.usp_GetRetainedEarningBalance_ResultRepository.ExecuteQuery(spQuery, parameters));
            //var currentDate = System.DateTime.Today.Date;
            //if (currentDate >= budgetAnnualVM.FinancialYear.FYStartDate && currentDate <= budgetAnnualVM.FinancialYear.FYEndDate)
            //{
            //    budgetAnnualVM.IsTodayInCurrentFinancial = true;
            //}
            //else
            //{
            //    budgetAnnualVM.IsTodayInCurrentFinancial = false;
            //}

            var budgetDetail = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetDetail>().Where(b => b.FinancialYearId == FinancialYearId).ToList();
            if(budgetDetail != null)
            {
                budgetAnnualVM.BudgetDetailList = mapper.Map<List<PrimaryBudgetDetailVM>>(budgetDetail);
            }

            return budgetAnnualVM;
        }
        #endregion

        #region Budget Allocation
        public BudgetAllocationGetVM GetBudgetAllocation(int FinancialYearId, int userId, int RoleId)
        {
            var budgetAllocationVM = new BudgetAllocationGetVM();
            var primaryBudgetAllocation = _fMSUnitOfWork.BudgetRepository.GetByOptions(x => x.FinancialYearId == FinancialYearId, "BudgetDetails");
            if (primaryBudgetAllocation != null)
            {
                budgetAllocationVM.PrimaryBudgetAllocationVM = mapper.Map<PrimaryBudgetVM>(primaryBudgetAllocation);
                //budgetAllocationVM.BudgetDetailVM = mapper.Map<List<BudgetDetailVM>>(primaryBudgetAllocation.BudgetDetails);
            }
            budgetAllocationVM.FinancialYears = mapper.Map<List<FinancialYearVM>>(_fMSUnitOfWork.FinancialYearRepository.GetAll());
            if (RoleId != FMSConstant.ADMIN_ROLE_ID)
            {
                var PIMSDepartmentListByUserId = _commonService.GetUmDepartmentUserData(userId);
                budgetAllocationVM.Departments = mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true));
                budgetAllocationVM.Departments = budgetAllocationVM.Departments.Where(item => PIMSDepartmentListByUserId.Any(item2 => item2.DepartmentId == item.DepartmentId)).ToList();
            }
            else
            {
                budgetAllocationVM.Departments = mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true));
            }
            //budgetAllocationVM.Villages = mapper.Map<List<MasterDataConfigVM>>(_fMSUnitOfWork.MasterDataRepository.GetAll(x => x.config_MasterDataTypeName == "Project_Village" && x.config_MasterDataId != null));
            //budgetAllocationVM.Sectors = mapper.Map<List<SectorVM>>(_fMSUnitOfWork.SectorRepository.GetAll());
            budgetAllocationVM.FinancialYear = budgetAllocationVM.FinancialYears.FirstOrDefault(x => x.Id == FinancialYearId);
            object[] parameters = { };
            string spQuery = "[FMS].[usp_GetRetainedEarningBalance]";
            budgetAllocationVM.RetainedEarningVMs = mapper.Map<List<RetainedEarningBalanceVM>>(_fMSUnitOfWork.usp_GetRetainedEarningBalance_ResultRepository.ExecuteQuery(spQuery, parameters));
            var data = _fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYearId == FinancialYearId);
            if (data != null)
            {
                var primaryBudgetId = data.Id;
                var _AllocatedBudget = _fMSUnitOfWork.DbSetRepository<PrimaryBudgetAllocationDetail>().Where(a => a.PrimaryBudgetId == primaryBudgetId).FirstOrDefault();
                budgetAllocationVM.IsAllocatedBudgetExist = _AllocatedBudget != null ? true : false;
                //budgetAllocationVM.primaryBudgetById = mapper.Map<List<PrimaryBudgetAllocationDetailByIDVM>>(_fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.PrimaryBudgetId == primaryBudgetId));
            }


            return budgetAllocationVM;
        }
        #endregion

        //public List<MasterDataConfigVM> GetProjectTypeOnCategory(int ProjectCategory)
        //{
        //    //return mapper.Map<List<MasterDataConfigVM>>(_fMSUnitOfWork.BudgetRepository.GetProjectTypeOnCategory(ProjectCategory));

        //    var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>().Where(c => c.ConfigType == "ProjectType")
        //                select new MasterDataConfigVM
        //                {
        //                    config_Id = config.ConfigurationId,
        //                    config_MasterDataValue = config.ConfigText
        //                }).ToList();
        //    return list;
        //}

        //public List<MasterDataConfigVM> GetProjectCategoryDropDown()
        //{
        //    return mapper.Map<List<MasterDataConfigVM>>(_fMSUnitOfWork.MasterDataRepository.GetAll(xc => xc.config_MasterDataTypeName == "Category" && xc.config_MasterDataValue != null));
        //}

        public List<ConfigurationVM> GetVillSectorFlagForDropDown(int DepartmentId, int ProjectCategoryId)
        {
            return mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.BudgetRepository.GetVillSectorFlagForDropDown(DepartmentId, ProjectCategoryId));
        }

        public List<ConfigurationVM> GetVillSectorDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue)
        {
            return mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.BudgetRepository.GetVillSectorDropDown(DepartmentId, ProjectCategoryId, VillSectorValue));
        }

        public List<ConfigurationVM> GetWorkCircleDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue, int SectorVillage)
        {
            return mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.BudgetRepository.GetWorkCircleDropDown(DepartmentId, ProjectCategoryId, VillSectorValue, SectorVillage));
        }

        public List<ConfigurationVM> GetWorkCircleDropDown(int DepartmentId, int UserID)
        {
            return mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.BudgetRepository.GetWorkCircleDropDown(DepartmentId, UserID));
        }

        //public WorkCodeSaveResultVM AddWorkCode(WorkCodeVM workCode)
        //{
        //    var WCdata = new WorkCodeSaveResultVM();
        //    var workCodeVal = mapper.Map<WorkCode>(workCode);
        //    WCdata.IsSaved = _fMSUnitOfWork.BudgetRepository.AddWorkCode(workCodeVal);
        //    _fMSUnitOfWork.Save();
        //    WCdata.workCodeList = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == workCode.WorkDepartmentId && x.IsActive == true));
        //    return WCdata;
        //}

        public List<WorkCodeVM> GetAllWorkCodeDropDown(int DepartmentId)
        {
            return mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == DepartmentId && x.IsActive == true));
        }

        public List<WorkCodeVM> GetAllWorkCodeDropDownByWorkCircleId(int workCircleId)
        {
            return mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == workCircleId && x.IsActive == true));
        }

        public List<WorkCodeVM> GetAllWorkCodeDropDownByDepartmentId(int departmentId)
        {
            return mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.DepartmentId == departmentId && x.IsActive == true));
        }

        public List<ConfigurationVM> GetProjectCodeDropDown(string WorkCode)
        {
            return mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.BudgetRepository.GetProjectCodeDropDown(WorkCode));
        }

        public List<BudgetAllocationDetailVM> GetBudgetAllocationGridData()
        {
            return mapper.Map<List<BudgetAllocationDetailVM>>(_fMSUnitOfWork.BudgetAllocationDetailRepository.GetAll());
        }

        public ActionResponseVM SaveBudgetAllocationData(BudgetAllocationDetailVM budgetAllocationVM, int userId)
        {
            var _error = new ActionResponseVM();
            try
            {
                //if (budgetAllocationVM.IntermediateAccountId != null && budgetAllocationVM.IntermediateAccountId != 0)
                //{
                //    var departmentId = Convert.ToInt32(ConfigurationManager.AppSettings["departmentForChargableAccount"], CultureInfo.InvariantCulture);
                //    var workCodeDetails = new WorkCode();
                //    var primaryBudgetAllocationDetailData = new PrimaryBudgetAllocationDetail();

                //    var ledgerId = budgetAllocationVM.IntermediateAccountId;
                //    var coaDetailById = _fMSUnitOfWork.COALedgerDetailGetDataRepository.GetByOptions(x => x.LedgerId == ledgerId);
                //    workCodeDetails = _fMSUnitOfWork.WorkCodeRepository.GetByOptions(x => x.WorkCodeId == coaDetailById.LedgerName);
                //    if (workCodeDetails == null)
                //    {
                //        workCodeDetails = new WorkCode();
                //        workCodeDetails.WorkCodeId = coaDetailById.AccountLedegerCode;
                //        workCodeDetails.WorkCodeDescription = coaDetailById.LedgerName;
                //        workCodeDetails.WorkAccountCode = coaDetailById.AccountLedegerCode;
                //        workCodeDetails.DepartmentId = departmentId;
                //        workCodeDetails.IsActive = true;
                //        workCodeDetails.LedgerId = coaDetailById.LedgerId;

                //        _fMSUnitOfWork.SetupRepository.SaveWorkCode(workCodeDetails, userId);
                //        _fMSUnitOfWork.Save();
                //    }

                //    primaryBudgetAllocationDetailData.PrimaryBudgetId = budgetAllocationVM.PrimaryBudgetId;
                //    primaryBudgetAllocationDetailData.DepartmentId = departmentId;
                //    primaryBudgetAllocationDetailData.WorkCodeId = workCodeDetails.WorkId;
                //    primaryBudgetAllocationDetailData.BudgetAmount = budgetAllocationVM.BudgetAmount;
                //    primaryBudgetAllocationDetailData.IsActive = true;
                //    primaryBudgetAllocationDetailData.IsChargableAccount = budgetAllocationVM.IsChargableAccount;
                //    _fMSUnitOfWork.BudgetRepository.SaveBudgetAllocationData(primaryBudgetAllocationDetailData);
                //    _fMSUnitOfWork.Save();
                //    _error.Message = ValidationMessages.Saved;
                //    _error.Status = ReturnType.Saved.ToString(CultureInfo.InvariantCulture);
                //}
                //else
                //{

                //    if (budgetAllocationVM.ProjectId == null || budgetAllocationVM.ProjectId == 0)
                //    {
                //        var IsBudgetForWorkCodeAlreadyExists = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetByOptions(xc => xc.WorkCodeId == budgetAllocationVM.WorkCodeId);
                //        if (IsBudgetForWorkCodeAlreadyExists == null)
                //        {
                //            var primaryBudgetAllocation = mapper.Map<PrimaryBudgetAllocationDetail>(budgetAllocationVM);
                //            _fMSUnitOfWork.BudgetRepository.SaveBudgetAllocationData(primaryBudgetAllocation);
                //            _fMSUnitOfWork.Save();

                //            _error.Message = ValidationMessages.Saved;
                //            _error.Status = ReturnType.Saved.ToString();
                //        }
                //        else
                //        {
                //            _error.Message = ValidationMessages.DuplicateData;
                //            _error.Status = ReturnType.Exist.ToString();
                //        }
                //    }
                //    else
                //    {
                //        //if (budgetAllocationVM.BudgetBalanceAmountSUM > 0)
                //        //{
                //        //    var IsBudgetForWorkCodeAlreadyExistsForThisProject = _fMSUnitOfWork.BudgetAllocationProjectRepository.GetByOptions(xc => xc.ProjectId == budgetAllocationVM.ProjectId && xc.WorkCodeId == budgetAllocationVM.WorkCodeId);
                //        //    if (IsBudgetForWorkCodeAlreadyExistsForThisProject == null)
                //        //    {
                //        //        var primaryBudgetAllocationProject = mapper.Map<BudgetAllocationProject>(budgetAllocationVM);
                //        //        _fMSUnitOfWork.BudgetRepository.SaveBudgetAllocationProjectData(primaryBudgetAllocationProject);
                //        //        _fMSUnitOfWork.Save();

                //        //        _error.Message = ValidationMessages.Saved;
                //        //        _error.Status = ReturnType.Saved.ToString();
                //        //    }
                //        //    else
                //        //    {
                //        //        _error.Message = ValidationMessages.DuplicateData;
                //        //        _error.Status = ReturnType.Exist.ToString();
                //        //    }
                //        //}
                //        //else
                //        //{
                //        //    _error.Message = ValidationMessages.WCBudgetBalGTZ;
                //        //    _error.Status = ReturnType.Failure.ToString();
                //        //}
                //        _error.Message = ValidationMessages.WCBudgetBalGTZ;
                //        _error.Status = ReturnType.Failure.ToString();
                //    }
                //}
                return _error;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public PrimaryBudgetAllocationDetailGridVM GetBudgetDataById(int BudgetId)
        //{
        //    //var primaryBudgetAllocationList = new List<BudgetAllocationDetail>();
        //    //var primaryBudgetAllocation = mapper.Map<BudgetAllocationDetail>(_fMSUnitOfWork.BudgetAllocationDetailRepository.GetByOptions(x => x.Id == BudgetId));
        //    //primaryBudgetAllocationList.Add(primaryBudgetAllocation);
        //    //var data = _fMSUnitOfWork.BudgetRepository.PrimaryBudgetAllocteDetailGetName(primaryBudgetAllocationList.ToList());

        //    //var dataVM = mapper.Map<PrimaryBudgetAllocationDetailGridVM>(data[0]);
        //    //var categoryId = dataVM.CategoryId;
        //    //var LedgerId = dataVM.LedgerId;
        //    //object[] parameters = { categoryId, LedgerId };
        //    //var headerValData = GetAccountHeadsByLedgerId(parameters);
        //    //if (headerValData.Count > 0)
        //    //{
        //    //    dataVM.AccountHead = headerValData[0].AccountHead;
        //    //    dataVM.PrimaryAccount = headerValData[0].PrimaryAccount;
        //    //    dataVM.IntermediateAccount = headerValData[0].InterMediateAccount;
        //    //}
        //    //return dataVM;
        //    return null;
        //}

        //public List<PrimaryBudgetAllocationDetailGridVM> SearchBudgetAllocation(BudgetAllocationDetailVM budgetAllocationVM)
        //{
        //    int primaryBudgetId = 0;
        //    var primaryBudgetAllocation = mapper.Map<BudgetAllocationDetail>(budgetAllocationVM);
        //    var primaryBudget = mapper.Map<PrimaryBudgetVM>(_fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYearId == budgetAllocationVM.BudgetId));
        //    if (primaryBudget != null)
        //        primaryBudgetId = primaryBudget.Id;

        //    var primaryBudgetDetailList = _fMSUnitOfWork.BudgetAllocationDetailRepository.GetAll(x => x.BudgetId == primaryBudgetId).ToList();
        //    if (budgetAllocationVM.DepartmentId != null)
        //        primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.DepartmentId == budgetAllocationVM.DepartmentId).ToList();
        //    if (budgetAllocationVM.BudgetTypeId != null)
        //        primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.BudgetTypeId == budgetAllocationVM.BudgetTypeId).ToList();
        //    if (budgetAllocationVM.DivisionId != null)
        //        primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.DivisionId == budgetAllocationVM.DivisionId).ToList();
        //    if (budgetAllocationVM.WorkCodeId != null)
        //        primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.WorkCodeId == budgetAllocationVM.WorkCodeId).ToList();
        //    //if (budgetAllocationVM.ProjectId != null)
        //    //    primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.ProjectId == budgetAllocationVM.ProjectId).ToList();
        //    if (budgetAllocationVM.BudgetAmount != null)
        //        primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.BudgetAmount == budgetAllocationVM.BudgetAmount).ToList();
        //    var data = mapper.Map<List<PrimaryBudgetAllocationDetailGridVM>>(_fMSUnitOfWork.BudgetRepository.PrimaryBudgetAllocteDetailGetName(primaryBudgetDetailList));
        //    if (data != null && data.Count > 0)
        //    {
        //        foreach (var item in data)
        //        {
        //            var categoryId = item.CategoryId;
        //            var LedgerId = item.LedgerId;
        //            object[] parameters = { categoryId, LedgerId };
        //            var headerValData = GetAccountHeadsByLedgerId(parameters);
        //            item.AccountHead = headerValData[0].AccountHead;
        //            item.PrimaryAccount = headerValData[0].PrimaryAccount;
        //            item.IntermediateAccount = headerValData[0].InterMediateAccount;
        //        }
        //    }
        //    return data;
        //}

        public DataSourceResult SearchAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM budgetAllocationVM)
        {
            
            return _fMSUnitOfWork.BudgetRepository.SearchAllocatedBudgetAsDataSource(request, budgetAllocationVM);
        }

        public List<WorkCodeBugetDetailVM> GetWorkCodeBudgetBalanceByDepartmentId(object[] parameters)
        {
            string spQuery = "[FMS].[usp_getWorkCodeBudgetDetails] {0}, {1}"; // Department & Financial Year
            var data = _fMSUnitOfWork.USP_GetWorkCodeBudgetDetails_ResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<WorkCodeBugetDetailVM>>(data);
        }

        public List<PaymentAccountHeadVM> GetAccountHeadsByLedgerId(object[] parameters)
        {
            if ((int)parameters[0] > 0 && (int)parameters[1] > 0)
            {
                string spQuery = "[FMS].[usp_GetPaymentAccountHead] {0}, {1}";
                var data = _fMSUnitOfWork.usp_GetPaymentAccountHead_Result_ResultRepository.ExecuteQuery(spQuery, parameters);
                if (data != null)
                {
                    return mapper.Map<List<PaymentAccountHeadVM>>(data);
                }
                else
                {
                    return new List<PaymentAccountHeadVM>();
                }
            }
            else
            {
                return new List<PaymentAccountHeadVM>();
            }
        }

        #region Budget Transfer

        public List<WorkCodeVM> GetAllWorkCodeDropDownByAccountHead(int accountHeadId)
        {
            return mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.BudgetRepository.GetAllWorkCodeDropDownByAccountHead(accountHeadId));
        }

        public BudgetTransferVM GetAllBudgetDetailsByWorkCode(object[] parameters)
        {
            string spQuery = "[FMS].[Sp_GetWorkCodeWiseBudgetBalance] {0}"; // Work Code
            var data = _fMSUnitOfWork.SpGetWorkCodeWiseBudgetBalanceResultRepository.ExecuteQuery(spQuery, parameters);
            var budgetBalance = mapper.Map<List<BudgetTransferVM>>(data);
            return budgetBalance.FirstOrDefault();
        }

        //public ErrorVM SaveTransferBudgetDetails(List<BudgetTransferMstVM> workCodeBudgetTransfer, int userId)
        //{
        //    try
        //    {
        //        var error = new ErrorVM();
        //        if (workCodeBudgetTransfer != null && workCodeBudgetTransfer.Count() > 0)
        //        {
        //            foreach (var budgetAllocationData in workCodeBudgetTransfer)
        //            {
        //                if (budgetAllocationData.WorkCodeIdSource > 0 && budgetAllocationData.WorkCodeIdDestination > 0 && budgetAllocationData.TransferAmount > 0)
        //                {
        //                    if (budgetAllocationData.WorkCodeIdSource != budgetAllocationData.WorkCodeIdDestination)
        //                    {
        //                        object[] parameters = { budgetAllocationData.WorkCodeIdSource };
        //                        var WorkCodeBudgetBalance = GetAllBudgetDetailsByWorkCode(parameters);

        //                        //var budgetData_Source = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetByOptions(x => x.WorkCodeId == budgetAllocationData.WorkCodeIdSource);
        //                        var budgetData_Source = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetByOptions(x => x.WorkCodeId == budgetAllocationData.WorkCodeIdSource && x.PrimaryBudgetId == budgetAllocationData.PrimaryBudgetId);
        //                        if (WorkCodeBudgetBalance.WorkCodeBudgetBalance <= budgetData_Source.BudgetAmount)
        //                        {
        //                            if (budgetAllocationData.TransferAmount <= budgetData_Source.BudgetAmount)
        //                            {
        //                                if (budgetData_Source != null)
        //                                {
        //                                    budgetData_Source.BudgetAmount = budgetData_Source.BudgetAmount - budgetAllocationData.TransferAmount;
        //                                    _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.Update(budgetData_Source, userId);
        //                                }

        //                                //var budgetData_Destination = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetByOptions(x => x.WorkCodeId == budgetAllocationData.WorkCodeIdDestination);
        //                                var budgetData_Destination = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetByOptions(x => x.WorkCodeId == budgetAllocationData.WorkCodeIdDestination && x.PrimaryBudgetId == budgetAllocationData.PrimaryBudgetId);
        //                                if (budgetData_Destination != null)
        //                                {
        //                                    budgetData_Destination.BudgetAmount = budgetAllocationData.TransferAmount + budgetData_Destination.BudgetAmount;
        //                                    _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.Update(budgetData_Destination, userId);
        //                                }

        //                                #region Get Voucher Number By Module
        //                                var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.WorkCodeBudgetTransferCode);
        //                                if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
        //                                {
        //                                    budgetAllocationData.VoucherNumber = documentNumberingScheme.DocumentNumber;
        //                                    documentNumberingScheme.DocCurrNo++;
        //                                    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
        //                                    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
        //                                }
        //                                #endregion

        //                                var workCodeBudgetData = mapper.Map<BudgetTransferMst>(budgetAllocationData);
        //                                workCodeBudgetData.TransferDate = DateTime.Now;
        //                                _fMSUnitOfWork.WorkCodeBudgetTransferRepository.Add(workCodeBudgetData, userId);

        //                                _fMSUnitOfWork.Save();


        //                                error.Message = ValidationMessages.Saved;
        //                                error.Status = ReturnType.Saved.ToString();
        //                            }
        //                            else
        //                            {
        //                                error.Message = ValidationMessages.TAmountLessThanBAmountSourceDestination;
        //                                error.Status = ReturnType.Failed.ToString();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            error.Message = ValidationMessages.BalanceLessThanBudgetSourceDestination;
        //                            error.Status = ReturnType.Failed.ToString();
        //                        }
        //                    }
        //                    else
        //                    {
        //                        error.Message = ValidationMessages.EqualValidationSourceDestinationWorkcode;
        //                        error.Status = ReturnType.Failed.ToString();
        //                    }
        //                }
        //                else
        //                {
        //                    error.Message = ValidationMessages.BlankValidationSourceDestination;
        //                    error.Status = ReturnType.Failed.ToString();
        //                }
        //            }
        //        }
        //        else
        //        {
        //            error.Message = "no data to update.";
        //            error.Status = ReturnType.Failed.ToString();
        //        }

        //        return error;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

        //public ResponseViewModel SaveTransferBudgetDetails(List<BudgetTransferMstVM> workCodeBudgetTransfer, int userId)
        //{
        //    try
        //    {
        //        var error = new ResponseViewModel();
        //        if (workCodeBudgetTransfer != null && workCodeBudgetTransfer.Count() > 0)
        //        {
        //            foreach (var budgetAllocationData in workCodeBudgetTransfer)
        //            {
        //                //save budget transfer
        //                var workCodeBudgetData = mapper.Map<BudgetTransferMst>(budgetAllocationData);
        //                if(workCodeBudgetData.BudgetAmount != null && workCodeBudgetData.BudgetAmount > 0)
        //                {
        //                    workCodeBudgetData.BudgetAmount = workCodeBudgetData.BudgetAmount / 100000;
        //                }
        //                if (workCodeBudgetData.BalanceAmount != null && workCodeBudgetData.BalanceAmount > 0)
        //                {
        //                    workCodeBudgetData.BalanceAmount = workCodeBudgetData.BalanceAmount / 100000;
        //                }
        //                workCodeBudgetData.TransferDate = DateTime.Now;
        //                _fMSUnitOfWork.WorkCodeBudgetTransferRepository.Add(workCodeBudgetData, userId);

        //                //_fMSUnitOfWork.Save();

        //                //update budget allocation
        //                var fycode = workCodeBudgetTransfer.FirstOrDefault().FinancialYearCode;
        //                var _PrimaryBudgetId = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(p => p.BudgetCode == fycode).Id;
        //                var _ExistingBudget = _fMSUnitOfWork.BudgetAllocationDetailRepository.GetByOptions(x => x.WorkCodeId == budgetAllocationData.WorkCodeId && x.BudgetId == _PrimaryBudgetId && x.IsActive==true);
        //                if(budgetAllocationData.DebitAmount != null && budgetAllocationData.DebitAmount > 0)
        //                {
        //                    _ExistingBudget.BudgetAmount = _ExistingBudget.BudgetAmount - (budgetAllocationData.DebitAmount * 100000);
        //                }
        //                if (budgetAllocationData.CreditAmount != null && budgetAllocationData.CreditAmount > 0)
        //                {
        //                    _ExistingBudget.BudgetAmount = _ExistingBudget.BudgetAmount + (budgetAllocationData.CreditAmount * 100000);
        //                }

        //                _fMSUnitOfWork.BudgetAllocationDetailRepository.Update(_ExistingBudget, userId);

        //                _fMSUnitOfWork.Save();

        //                error.Message = ValidationMessages.Saved;
        //                error.Status = ReturnType.Saved.ToString(CultureInfo.CurrentCulture);
        //            }
        //        }
        //        else
        //        {
        //            error.Message = "no data to update.";
        //            error.Status = ReturnType.Failed.ToString(CultureInfo.CurrentCulture);
        //        }

        //        return error;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

        public ResponseViewModel SaveTransferBudgetDetails(List<BudgetTransferMstVM> budgetTransferList, int userId)
        {
            var _response = new ResponseViewModel();
            try
            {
                if (budgetTransferList != null && budgetTransferList.Count() > 0)
                {
                    foreach (var model in budgetTransferList)
                    {
                        //save budget transfer
                        decimal? _credit = model.CreditAmount == null ? 0 : model.CreditAmount;
                        decimal? _debit = model.DebitAmount == null ? 0 : model.DebitAmount;
                        var _transferedBudget = mapper.Map<BudgetTransferMst>(model);
                        if (_transferedBudget.BudgetAmount != null && _transferedBudget.BudgetAmount > 0)
                        {
                            _transferedBudget.BudgetAmount = _transferedBudget.BudgetAmount / 100000;
                        }
                        if (_transferedBudget.BalanceAmount != null && _transferedBudget.BalanceAmount > 0)
                        {
                            _transferedBudget.BalanceAmount = _transferedBudget.BalanceAmount / 100000;
                        }
                        //to do
                        _transferedBudget.RevisedBudget = ((_transferedBudget.BudgetAmount == null ? 0 : (_transferedBudget.BudgetAmount / 100000)) + _credit - _debit);

                        _transferedBudget.TransferDate = DateTime.Now;
                        _transferedBudget.IsActive = true;
                        _transferedBudget.StatusId = 1;
                        _fMSUnitOfWork.WorkCodeBudgetTransferRepository.Add(_transferedBudget, userId);

                        _fMSUnitOfWork.Save();

                        //update budget allocation
                        var fycode = budgetTransferList.FirstOrDefault().FinancialYearCode;
                        var _PrimaryBudgetId = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(p => p.BudgetCode == fycode).Id;
                        var _ExistingBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().FirstOrDefault(x => x.WorkCodeId == model.WorkCodeId && x.BudgetId == _PrimaryBudgetId && x.IsActive == true);
                        if (model.DebitAmount != null && model.DebitAmount > 0)
                        {
                            _ExistingBudget.BudgetAmount = _ExistingBudget.BudgetAmount - (model.DebitAmount * 100000);
                            _ExistingBudget.RevisedAmount = _ExistingBudget.RevisedAmount - (model.DebitAmount * 100000);
                        }
                        if (model.CreditAmount != null && model.CreditAmount > 0)
                        {
                            _ExistingBudget.BudgetAmount = _ExistingBudget.BudgetAmount + (model.CreditAmount * 100000);
                            _ExistingBudget.RevisedAmount = _ExistingBudget.RevisedAmount + (model.CreditAmount * 100000);
                        }
                        
                        // old budget
                        var _ExistingBudget2 = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>().Where(x => x.WorkCodeId == model.WorkCodeId && x.PrimaryBudgetId == _PrimaryBudgetId && x.IsActive == true).FirstOrDefault();
                        if (model.DebitAmount != null && model.DebitAmount > 0)
                        {
                            _ExistingBudget2.BudgetAmount = _ExistingBudget2.BudgetAmount - (model.DebitAmount * 100000);
                            _ExistingBudget2.RevisedBudget = _ExistingBudget2.RevisedBudget - (model.DebitAmount * 100000);
                        }
                        if (model.CreditAmount != null && model.CreditAmount > 0)
                        {
                            _ExistingBudget2.BudgetAmount = _ExistingBudget2.BudgetAmount + (model.CreditAmount * 100000);
                            _ExistingBudget2.RevisedBudget = _ExistingBudget2.RevisedBudget + (model.CreditAmount * 100000);
                        }

                        _fMSUnitOfWork.DbEntityContext.SaveChanges();

                        _response.Message = "Budget Transfered Successfully.";
                        _response.Status = "SUCCESS";
                    }
                }
                else
                {
                    _response.Message = "No Budget data to update.";
                    _response.Status = "NOTEXIST";
                }

                return _response;
            }
            catch (Exception ex)
            {
                _response.Response = ex.StackTrace;
                _response.Message = "Provider failed to update budget.";
                _response.Status = "ERROR";
                //throw ex;
                return _response;
            }

        }

        #endregion

        #region Budget Estimation
        public bool IsBudgetClosedForFinancialYear(int financialYear)
        {
            var IsClosed = false;
            try
            {
                var primaryBudget = _fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYear.FYStartDate.Year == financialYear);
                if (primaryBudget != null)
                {
                    if (primaryBudget.BudgetClosed != null && primaryBudget.BudgetClosed == true)
                        IsClosed = true;
                }
                return IsClosed;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<WorkCodeVM> GetAllWorkCodeDropDownByCircleId(int WorkCircleId)
        {
            var dataWorkCode = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == WorkCircleId));
            return dataWorkCode;
        }

        public ActionResponseVM SaveBudgetEstimationData(BudgetAllocationDetailVM budgetEstimationVM, int UserId)
        {
            var _error = new ActionResponseVM();
            var IsBudgetForWorkCodeAlreadyExists = _fMSUnitOfWork.BudgetEstimationDetailRepository.GetByOptions(xc => xc.WorkCodeId == budgetEstimationVM.WorkCodeId);
            if (IsBudgetForWorkCodeAlreadyExists == null)
            {
                var primaryBudgetEstimation = mapper.Map<BudgetEstimationDetail>(budgetEstimationVM);
                _fMSUnitOfWork.BudgetRepository.SaveBudgetEstimationData(primaryBudgetEstimation, UserId);
                _fMSUnitOfWork.Save();

                _error.Message = ValidationMessages.Saved;
                _error.Status = ReturnType.Saved.ToString();
            }
            else
            {
                _error.Message = ValidationMessages.DuplicateData;
                _error.Status = ReturnType.Exist.ToString();
            }
            return _error;
        }

        //public BudgetAllocationGetVM GetBudgetEstimationData(int FinancialYearId, int userId, int RoleId)
        //{
        //    //var budgetAllocationVM = new BudgetAllocationGetVM();
        //    //var Approver1 = (int)BudgetEstimateApproverIds.ApproverL1;
        //    //var Approver2 = (int)BudgetEstimateApproverIds.ApproverL2;
        //    //var Approver3 = (int)BudgetEstimateApproverIds.ApproverL3;
        //    //var Approver4 = (int)BudgetEstimateApproverIds.ApproverL4;
        //    //try
        //    //{
        //    //    var primaryBudgetAllocation = _fMSUnitOfWork.BudgetRepository.GetByOptions(x => x.FinancialYearId == FinancialYearId, "BudgetDetails");
        //    //    if (primaryBudgetAllocation != null)
        //    //    {
        //    //        budgetAllocationVM.PrimaryBudgetAllocationVM = mapper.Map<PrimaryBudgetVM>(primaryBudgetAllocation);
        //    //        budgetAllocationVM.BudgetDetailVM = mapper.Map<List<BudgetDetailVM>>(primaryBudgetAllocation.BudgetDetails);
        //    //    }
        //    //    budgetAllocationVM.FinancialYears = mapper.Map<List<FinancialYearVM>>(_fMSUnitOfWork.FinancialYearRepository.GetAll());
        //    //    if (RoleId != (int)AdminRoleId.RoleId)
        //    //    {
        //    //        var PIMSDepartmentListByUserId = _commonService.GetUmDepartmentUserData(userId);
        //    //        budgetAllocationVM.Departments = mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true && x.IsWorkCircle == true));
        //    //        //budgetAllocationVM.Departments = budgetAllocationVM.Departments.Where(item => PIMSDepartmentListByUserId.Any(item2 => item2.DepartmentId == item.DepartmentId)).ToList();
        //    //        budgetAllocationVM.Departments = budgetAllocationVM.Departments.Where(item => PIMSDepartmentListByUserId.Any(item2 => item2.DepartmentId == item.PIMS_DepartmentId)).ToList();
        //    //    }
        //    //    else
        //    //    {
        //    //        budgetAllocationVM.Departments = mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true && x.IsWorkCircle == true));
        //    //    }
        //    //    budgetAllocationVM.FinancialYear = budgetAllocationVM.FinancialYears.FirstOrDefault(x => x.Id == FinancialYearId);
        //    //    object[] parameters = { };
        //    //    string spQuery = "[FMS].[usp_GetRetainedEarningBalance]";
        //    //    budgetAllocationVM.RetainedEarningVMs = mapper.Map<List<RetainedEarningBalanceVM>>(_fMSUnitOfWork.usp_GetRetainedEarningBalance_ResultRepository.ExecuteQuery(spQuery, parameters));
        //    //    var data = _fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYearId == FinancialYearId);
        //    //    if (data != null)
        //    //    {
        //    //        var primaryBudgetId = data.Id;
        //    //        //  budgetAllocationVM.primaryBudgetById = mapper.Map<List<PrimaryBudgetAllocationDetailByIDVM>>(_fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.PrimaryBudgetId == primaryBudgetId));
        //    //        var BUdgetIdsSentForApproval = new List<int>();

        //    //        #region to get budget estimation data based on Approver Id
        //    //        //if (userId == Approver1)
        //    //        //{
        //    //        //    BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level1UserId == userId && x.Level1Status == 3).Select(x => x.BudgetEstimateId));
        //    //        //    budgetAllocationVM.primaryBudgetById = budgetAllocationVM.primaryBudgetById.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //        //}
        //    //        //if (userId == Approver2)
        //    //        //{
        //    //        //    BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level2UserId == userId && x.Level2Status == 3).Select(x => x.BudgetEstimateId));
        //    //        //    budgetAllocationVM.primaryBudgetById = budgetAllocationVM.primaryBudgetById.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //        //}
        //    //        //if (userId == Approver3)
        //    //        //{
        //    //        //    BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level3UserId == userId && x.Level3Status == 3).Select(x => x.BudgetEstimateId));
        //    //        //    budgetAllocationVM.primaryBudgetById = budgetAllocationVM.primaryBudgetById.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //        //}
        //    //        //if (userId == Approver4)
        //    //        //{
        //    //        //    BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level4UserId == userId && x.Level4Status == 3).Select(x => x.BudgetEstimateId));
        //    //        //    budgetAllocationVM.primaryBudgetById = budgetAllocationVM.primaryBudgetById.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //        //}
        //    //        #endregion
        //    //    }
        //    //    return budgetAllocationVM;
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    throw ex;
        //    //}
        //    return null;
        //}

        //public PrimaryBudgetEstimationDetailVM GetBudgetEstimateDataById(int BudgetId)
        //{
        //    var primaryBudgetEstimationList = new List<PrimaryBudgetEstimationDetail>();
        //    var primaryBudgetEstimate = mapper.Map<PrimaryBudgetEstimationDetail>(_fMSUnitOfWork.PrimaryBudgetEstimationDetailRepository.GetByOptions(x => x.Id == BudgetId));
        //    primaryBudgetEstimationList.Add(primaryBudgetEstimate);
        //    var data = _fMSUnitOfWork.BudgetRepository.PrimaryBudgetEstimateDetailGetName(primaryBudgetEstimationList.ToList());

        //    var dataVM = mapper.Map<PrimaryBudgetEstimationDetailVM>(data[0]);
        //    return dataVM;
        //}
        //public List<PrimaryBudgetEstimationDetailVM> GetBudgetEstimateDataListById(int BudgetId)
        //{
        //    var primaryBudgetEstimationList = new List<PrimaryBudgetEstimationDetail>();
        //    var primaryBudgetEstimate = mapper.Map<PrimaryBudgetEstimationDetail>(_fMSUnitOfWork.PrimaryBudgetEstimationDetailRepository.GetByOptions(x => x.Id == BudgetId));
        //    primaryBudgetEstimationList.Add(primaryBudgetEstimate);
        //    var data = _fMSUnitOfWork.BudgetRepository.PrimaryBudgetEstimateDetailGetName(primaryBudgetEstimationList.ToList());

        //    var dataVM = mapper.Map<List<PrimaryBudgetEstimationDetailVM>>(data);
        //    return dataVM;
        //}

        //public bool SendForNextApproval(BudgetEstimateRemarkStatusVM budgetRemarkDataVM, int UserId)
        //{
        //    var IsApproved = true;
        //    //var Approver1 = (int)BudgetEstimateApproverIds.ApproverL1;
        //    //var Approver2 = (int)BudgetEstimateApproverIds.ApproverL2;
        //    //var Approver3 = (int)BudgetEstimateApproverIds.ApproverL3;
        //    //var Approver4 = (int)BudgetEstimateApproverIds.ApproverL4;
        //    //var BudgetApprovalStatus = new BudgetEstimationApproval();

        //    //var BudgetApprovalData = new PrimaryBudgetAllocationDetail();

        //    //foreach (var budget in budgetRemarkDataVM.BudgetEstimates)
        //    //{
        //    //    if (budget.IsPreviousBudgetAdded)
        //    //    {
        //    //        var budgetEstimation = _fMSUnitOfWork.PrimaryBudgetEstimationDetailRepository.GetByOptions(x => x.Id == budget.Id);
        //    //        budgetEstimation.BudgetAmount = budget.BudgetAmount;
        //    //        budgetEstimation.IsPreviousBudgetAdded = budget.IsPreviousBudgetAdded;
        //    //        _fMSUnitOfWork.BudgetRepository.SaveBudgetEstimationData(budgetEstimation, UserId);
        //    //        _fMSUnitOfWork.Save();
        //    //    }
        //    //}

        //    //foreach (var EstimateId in budgetRemarkDataVM.BudgetEstimateIds)
        //    //{
        //    //    if (UserId == Approver1)
        //    //    {
        //    //        BudgetApprovalStatus = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetByOptions(x => x.BudgetEstimateId == EstimateId && x.Level1UserId == UserId);
        //    //        if (BudgetApprovalStatus != null)
        //    //        {
        //    //            BudgetApprovalStatus.Level1Status = budgetRemarkDataVM.Status;
        //    //            BudgetApprovalStatus.Level1Remark = budgetRemarkDataVM.Remark;
        //    //            BudgetApprovalStatus.Level2UserId = Approver2;
        //    //            BudgetApprovalStatus.Level2Status = (int?)BudgetEstimateApprovalStatus.WaitingForApproval;
        //    //        }
        //    //    }
        //    //    else if (UserId == Approver2)
        //    //    {
        //    //        BudgetApprovalStatus = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetByOptions(x => x.BudgetEstimateId == EstimateId && x.Level2UserId == UserId);
        //    //        if (BudgetApprovalStatus != null)
        //    //        {
        //    //            BudgetApprovalStatus.Level2Status = budgetRemarkDataVM.Status;
        //    //            BudgetApprovalStatus.Level2Remark = budgetRemarkDataVM.Remark;
        //    //            BudgetApprovalStatus.Level3UserId = Approver3;
        //    //            BudgetApprovalStatus.Level3Status = (int?)BudgetEstimateApprovalStatus.WaitingForApproval;
        //    //        }
        //    //    }

        //    //    else if (UserId == Approver3)
        //    //    {
        //    //        BudgetApprovalStatus = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetByOptions(x => x.BudgetEstimateId == EstimateId && x.Level3UserId == UserId);
        //    //        if (BudgetApprovalStatus != null)
        //    //        {
        //    //            BudgetApprovalStatus.Level3Status = budgetRemarkDataVM.Status;
        //    //            BudgetApprovalStatus.Level3Remark = budgetRemarkDataVM.Remark;
        //    //            BudgetApprovalStatus.Level4UserId = Approver4;
        //    //            BudgetApprovalStatus.Level4Status = (int?)BudgetEstimateApprovalStatus.WaitingForApproval;
        //    //        }
        //    //    }

        //    //    else if (UserId == Approver4)
        //    //    {
        //    //        BudgetApprovalStatus = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetByOptions(x => x.BudgetEstimateId == EstimateId && x.Level4UserId == UserId);
        //    //        if (BudgetApprovalStatus != null)
        //    //        {
        //    //            BudgetApprovalStatus.Level4Status = budgetRemarkDataVM.Status;
        //    //            BudgetApprovalStatus.Level4Remark = budgetRemarkDataVM.Remark;
        //    //            var BudgetEstimationData = _fMSUnitOfWork.PrimaryBudgetEstimationDetailRepository.GetByOptions(x => x.Id == EstimateId);
        //    //            BudgetApprovalData.PrimaryBudgetId = BudgetEstimationData.PrimaryBudgetId;
        //    //            BudgetApprovalData.DepartmentId = BudgetEstimationData.DepartmentId;
        //    //            BudgetApprovalData.TypeId = BudgetEstimationData.TypeId;
        //    //            BudgetApprovalData.WorkCircleId = BudgetEstimationData.WorkCircleId;
        //    //            BudgetApprovalData.WorkCodeId = BudgetEstimationData.WorkCodeId;
        //    //            BudgetApprovalData.BudgetAmount = BudgetEstimationData.BudgetAmount;
        //    //            _fMSUnitOfWork.BudgetRepository.SaveBudgetAllocationData(BudgetApprovalData);
        //    //            _fMSUnitOfWork.Save();
        //    //        }
        //    //    }
        //    //    _fMSUnitOfWork.BudgetRepository.SaveBudgetApproverData(BudgetApprovalStatus, UserId);
        //    //    _fMSUnitOfWork.Save();
        //    //    IsApproved = true;
        //    //}
        //    return IsApproved;
        //}

        //public DataSourceResult GetAllBudgetEstimationDetails(DataSourceRequest request, PrimaryBudgetEstimationDetailVM budgetEstimationVM, int userId)
        //{
        //    //var Approver1 = (int)BudgetEstimateApproverIds.ApproverL1;
        //    //var Approver2 = (int)BudgetEstimateApproverIds.ApproverL2;
        //    //var Approver3 = (int)BudgetEstimateApproverIds.ApproverL3;
        //    //var Approver4 = (int)BudgetEstimateApproverIds.ApproverL4;

        //    //var BUdgetIdsSentForApproval = new List<int>();

        //    //var BudgetEstimationDetails = _fMSUnitOfWork.PrimaryBudgetEstimationDetailRepository.GetAll().ToList();
        //    //var BudgetApproval = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll();


        //    //try
        //    //{
        //    //    var primaryBudgetDetailList = (from x in BudgetEstimationDetails
        //    //                                   join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on x.WorkCodeId equals wc.WorkId
        //    //                                   join approve in BudgetApproval on x.Id equals approve.BudgetEstimateId into _approve
        //    //                                   from approveOuter in _approve.DefaultIfEmpty()

        //    //                                   select new BudgetEstimationGridDataVM
        //    //                                   {
        //    //                                       Id = x.Id,
        //    //                                       PrimaryBudgetId = x.PrimaryBudgetId,
        //    //                                       IsActive = x.IsActive,
        //    //                                       CreatedOn = x.CreatedOn,
        //    //                                       CreatedBy = x.CreatedBy,
        //    //                                       ModifiedOn = x.ModifiedOn,
        //    //                                       ModifiedBy = x.ModifiedBy,
        //    //                                       IsVisible = false,
        //    //                                       DepartmentId = x.DepartmentId,
        //    //                                       TypeId = x.TypeId,
        //    //                                       WorkCircleId = x.WorkCircleId,
        //    //                                       WorkCodeId = x.WorkCodeId,
        //    //                                       BudgetAmount = x.BudgetAmount,
        //    //                                       WorkCircle = x.WorkCircleMaster_PMS != null ? x.WorkCircleMaster_PMS.WorkCircle : string.Empty,
        //    //                                       //WorkCode = x.WorkCode != null ? x.WorkCode.WorkCodeId : string.Empty,
        //    //                                       WorkCode = wc.WorkCodeId,
        //    //                                       DepartmentName = x.DepartmentMaster.DepartmentName,
        //    //                                       ProjectTypeName = x.MasterDataConfig_PMS != null ? x.MasterDataConfig_PMS.config_MasterDataValue : "",
        //    //                                       BudgetBalanceAmountSUM = 0,
        //    //                                       BudgetAmountSUM = 0,
        //    //                                       ApproverL1Id = approveOuter != null ? approveOuter.Level1UserId : 0,
        //    //                                       ApproverL2Id = approveOuter != null ? approveOuter.Level2UserId : 0,
        //    //                                       ApproverL3Id = approveOuter != null ? approveOuter.Level3UserId : 0,
        //    //                                       ApproverL4Id = approveOuter != null ? approveOuter.Level4UserId : 0,
        //    //                                       ApproverL1Name = "",
        //    //                                       ApproverL2Name = "",
        //    //                                       ApproverL3Name = "",
        //    //                                       ApproverL4Name = "",
        //    //                                       ApproverL1Status = approveOuter != null ? approveOuter.Level1Status : null,
        //    //                                       ApproverL2Status = approveOuter != null ? approveOuter.Level2Status : null,
        //    //                                       ApproverL3Status = approveOuter != null ? approveOuter.Level3Status : null,
        //    //                                       ApproverL4Status = approveOuter != null ? approveOuter.Level4Status : null,
        //    //                                       ApproverL1Remark = approveOuter != null ? approveOuter.Level1Remark : string.Empty,
        //    //                                       ApproverL2Remark = approveOuter != null ? approveOuter.Level2Remark : string.Empty,
        //    //                                       ApproverL3Remark = approveOuter != null ? approveOuter.Level3Remark : string.Empty,
        //    //                                       ApproverL4Remark = approveOuter != null ? approveOuter.Level4Remark : string.Empty

        //    //                                   }).ToList();
        //    //    var PIMSUserMaster = GetKendoGridPIMS<UmUserMasterVM, UmUserMaster>().ToList();
        //    //    PIMSUserMaster = PIMSUserMaster.Where(item => primaryBudgetDetailList.Any(item2 => item2.ApproverL1Id == item.UserRefId || item2.ApproverL2Id == item.UserRefId || item2.ApproverL3Id == item.UserRefId || item2.ApproverL4Id == item.UserRefId)).ToList();
        //    //    foreach (var budget in primaryBudgetDetailList)
        //    //    {
        //    //        if (budget.ApproverL1Id != null && budget.ApproverL1Id != 0)
        //    //            budget.ApproverL1Name = PIMSUserMaster.Where(x => x.UserRefId == budget.ApproverL1Id).Select(x => x.UserName).FirstOrDefault();
        //    //        if (budget.ApproverL2Id != null && budget.ApproverL2Id != 0)
        //    //            budget.ApproverL2Name = PIMSUserMaster.Where(x => x.UserRefId == budget.ApproverL2Id).Select(x => x.UserName).FirstOrDefault();
        //    //        if (budget.ApproverL3Id != null && budget.ApproverL3Id != 0)
        //    //            budget.ApproverL3Name = PIMSUserMaster.Where(x => x.UserRefId == budget.ApproverL3Id).Select(x => x.UserName).FirstOrDefault();
        //    //        if (budget.ApproverL4Id != null && budget.ApproverL4Id != 0)
        //    //            budget.ApproverL4Name = PIMSUserMaster.Where(x => x.UserRefId == budget.ApproverL4Id).Select(x => x.UserName).FirstOrDefault();
        //    //    }

        //    //    #region to get budget estimation data based on Approver Id
        //    //    if (userId == Approver1)
        //    //    {
        //    //        BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level1UserId == userId && x.Level1Status == 3).Select(x => x.BudgetEstimateId));
        //    //        primaryBudgetDetailList = primaryBudgetDetailList.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //    }
        //    //    if (userId == Approver2)
        //    //    {
        //    //        BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level2UserId == userId && x.Level2Status == 3).Select(x => x.BudgetEstimateId));
        //    //        primaryBudgetDetailList = primaryBudgetDetailList.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //    }
        //    //    if (userId == Approver3)
        //    //    {
        //    //        BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level3UserId == userId && x.Level3Status == 3).Select(x => x.BudgetEstimateId));
        //    //        primaryBudgetDetailList = primaryBudgetDetailList.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //    }
        //    //    if (userId == Approver4)
        //    //    {
        //    //        BUdgetIdsSentForApproval = mapper.Map<List<int>>(_fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level4UserId == userId && x.Level4Status == 3).Select(x => x.BudgetEstimateId));
        //    //        primaryBudgetDetailList = primaryBudgetDetailList.Where(item => BUdgetIdsSentForApproval.Any(item2 => item2 == item.Id)).ToList();
        //    //    }
        //    //    #endregion

        //    //    if (budgetEstimationVM != null)
        //    //    {
        //    //        var primaryBudget = mapper.Map<PrimaryBudgetVM>(_fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYearId == budgetEstimationVM.PrimaryBudgetId));
        //    //        if (primaryBudget != null)
        //    //        {
        //    //            var primaryBudgetId = primaryBudget.Id;

        //    //            primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.PrimaryBudgetId == primaryBudgetId).ToList();
        //    //        }
        //    //        else
        //    //        {
        //    //            primaryBudgetDetailList = new List<BudgetEstimationGridDataVM>();
        //    //        }
        //    //        if (budgetEstimationVM.DepartmentId != null)
        //    //            primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.DepartmentId == budgetEstimationVM.DepartmentId).ToList();
        //    //        if (budgetEstimationVM.TypeId != null)
        //    //            primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.TypeId == budgetEstimationVM.TypeId).ToList();
        //    //        if (budgetEstimationVM.WorkCircleId != null)
        //    //            primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.WorkCircleId == budgetEstimationVM.WorkCircleId).ToList();
        //    //        if (budgetEstimationVM.WorkCodeId != null)
        //    //            primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.WorkCodeId == budgetEstimationVM.WorkCodeId).ToList();
        //    //        if (budgetEstimationVM.BudgetAmount != null)
        //    //            primaryBudgetDetailList = primaryBudgetDetailList.Where(x => x.BudgetAmount == budgetEstimationVM.BudgetAmount).ToList();
        //    //    }

        //    //    foreach (var data in primaryBudgetDetailList)
        //    //    {
        //    //        data.LastApproverId = (data.ApproverL4Id != null && data.ApproverL4Id != 0 && data.ApproverL4Status != (int)BudgetEstimateApprovalStatus.WaitingForApproval) ? data.ApproverL4Id : ((data.ApproverL3Id != null && data.ApproverL3Id != 0 && data.ApproverL3Status != (int)BudgetEstimateApprovalStatus.WaitingForApproval) ? data.ApproverL3Id : ((data.ApproverL2Id != null && data.ApproverL2Id != 0 && data.ApproverL2Status != (int)BudgetEstimateApprovalStatus.WaitingForApproval) ? data.ApproverL2Id : ((data.ApproverL1Id != null && data.ApproverL1Id != 0 && data.ApproverL1Status != (int)BudgetEstimateApprovalStatus.WaitingForApproval) ? data.ApproverL1Id : 0)));
        //    //        data.LastApproverStatus = (data.ApproverL4Status == (int)BudgetEstimateApprovalStatus.Approved || data.ApproverL4Status == (int)BudgetEstimateApprovalStatus.Rejected) ? data.ApproverL4Status : ((data.ApproverL3Status == (int)BudgetEstimateApprovalStatus.Approved || data.ApproverL3Status == (int)BudgetEstimateApprovalStatus.Rejected) ? data.ApproverL3Status : ((data.ApproverL2Status == (int)BudgetEstimateApprovalStatus.Approved || data.ApproverL2Status == (int)BudgetEstimateApprovalStatus.Rejected) ? data.ApproverL2Status : ((data.ApproverL1Status == (int)BudgetEstimateApprovalStatus.Approved || data.ApproverL1Status == (int)BudgetEstimateApprovalStatus.Rejected) ? data.ApproverL1Status : data.ApproverL1Status)));
        //    //        data.LastApproverRemark = (!string.IsNullOrEmpty(data.ApproverL4Remark) ? data.ApproverL4Remark : (!string.IsNullOrEmpty(data.ApproverL3Remark) ? data.ApproverL3Remark : (!string.IsNullOrEmpty(data.ApproverL2Remark) ? data.ApproverL2Remark : (!string.IsNullOrEmpty(data.ApproverL1Remark) ? data.ApproverL1Remark : ""))));
        //    //        data.LastApproverName = data.LastApproverId == data.ApproverL4Id ? data.ApproverL4Name : (data.LastApproverId == data.ApproverL3Id ? data.ApproverL3Name : (data.LastApproverId == data.ApproverL2Id ? data.ApproverL2Name : (data.LastApproverId == data.ApproverL1Id ? data.ApproverL1Name : "")));
        //    //    }

        //    //    return primaryBudgetDetailList.ToDataSourceResult(request);
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    throw ex;
        //    //}
        //    return null;
        //}

        //public bool BudgetSentForApproval(List<BudgetEstimationGridDataVM> budgetDataForApproval, int UserId)
        //{
        //    bool result = false;
        //    //try
        //    //{
        //    //    foreach (var budget in budgetDataForApproval)
        //    //    {
        //    //        if (budget.IsPreviousBudgetAdded)
        //    //        {
        //    //            var budgetEstimation = _fMSUnitOfWork.PrimaryBudgetEstimationDetailRepository.GetByOptions(x => x.Id == budget.Id);
        //    //            budgetEstimation.BudgetAmount = budget.BudgetAmount;
        //    //            budgetEstimation.IsPreviousBudgetAdded = budget.IsPreviousBudgetAdded;
        //    //            _fMSUnitOfWork.BudgetRepository.SaveBudgetEstimationData(budgetEstimation, UserId);
        //    //            _fMSUnitOfWork.Save();
        //    //        }
        //    //        var BudgetApproverData = new BudgetEstimationApproval();

        //    //        BudgetApproverData.BudgetEstimateId = budget.Id;
        //    //        BudgetApproverData.Level1UserId = (int?)BudgetEstimateApproverIds.ApproverL1;
        //    //        BudgetApproverData.Level1Status = (int?)BudgetEstimateApprovalStatus.WaitingForApproval;
        //    //        _fMSUnitOfWork.BudgetRepository.SaveBudgetApproverData(BudgetApproverData, UserId);
        //    //        _fMSUnitOfWork.Save();
        //    //        result = true;
        //    //    }
        //    //    return result;
        //    //}
        //    //catch (Exception ex)
        //    //{

        //    //    throw ex;
        //    //}
        //    return result;
        //}

        //public List<BudgetEstimateApproverDataVM> GetBudgetApproverData(int UserId, int FinancialYearId, int DepartmentId, int WorkCircleId)
        //{
        //    //var BudgetEstimationApprovals = new List<BudgetEstimationApproval>();
        //    //var BudgetEstimationData = new List<PrimaryBudgetEstimationDetail>();
        //    //try
        //    //{
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL1)
        //    //        BudgetEstimationApprovals = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level1UserId == UserId && x.Level1Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).ToList();
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL2)
        //    //        BudgetEstimationApprovals = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level2UserId == UserId && x.Level2Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).ToList();
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL3)
        //    //        BudgetEstimationApprovals = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level3UserId == UserId && x.Level3Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).ToList();
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL4)
        //    //        BudgetEstimationApprovals = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level4UserId == UserId && x.Level4Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).ToList();

        //    //    var data = (from approve in BudgetEstimationApprovals
        //    //                group approve.PrimaryBudgetEstimationDetail by approve.PrimaryBudgetEstimationDetail.WorkCircleId into approveG
        //    //                select new BudgetEstimateApproverDataVM
        //    //                {
        //    //                    PrimaryBudgetId = approveG.Select(x => x.PrimaryBudgetId).FirstOrDefault(),
        //    //                    WorkCircleId = approveG.Key,
        //    //                    NoOfWorkCode = approveG.Select(x => x.WorkCircleId).Count(),
        //    //                    WorkCircle = approveG.Select(x => x.WorkCircleMaster_PMS.WorkCircle).FirstOrDefault(),
        //    //                    DepartmentId = approveG.Select(x => x.DepartmentId).FirstOrDefault(),
        //    //                    DepartmentName = approveG.Select(x => x.DepartmentMaster.DepartmentName).FirstOrDefault(),
        //    //                    TotalBudgetAmount = approveG.Sum(x => x.BudgetAmount)

        //    //                }).ToList();

        //    //    var primaryBudget = mapper.Map<PrimaryBudgetVM>(_fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYearId == FinancialYearId));
        //    //    if (primaryBudget != null)
        //    //    {
        //    //        var primaryBudgetId = primaryBudget.Id;

        //    //        data = data.Where(x => x.PrimaryBudgetId == primaryBudgetId).ToList();
        //    //    }
        //    //    else
        //    //    {
        //    //        data = new List<BudgetEstimateApproverDataVM>();
        //    //    }
        //    //    if (DepartmentId != null && DepartmentId != 0)
        //    //        data = data.Where(x => x.DepartmentId == DepartmentId).ToList();
        //    //    if (WorkCircleId != null && WorkCircleId != 0)
        //    //        data = data.Where(x => x.WorkCircleId == WorkCircleId).ToList();

        //    //    return data;
        //    //}
        //    //catch (Exception ex)
        //    //{

        //    //    throw ex;
        //    //}

        //    return null;
        //}

        //public List<BudgetEstimateApproverDataVM> GetApproverWorkCircleData(int WorkCircleId, int UserId)
        //{
        //    var BudgetEstimateIds = new List<Int32?>();
        //    //try
        //    //{
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL1)
        //    //        BudgetEstimateIds = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level1UserId == UserId && x.Level1Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).Select(x => x.BudgetEstimateId).ToList();
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL2)
        //    //        BudgetEstimateIds = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level2UserId == UserId && x.Level2Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).Select(x => x.BudgetEstimateId).ToList();
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL3)
        //    //        BudgetEstimateIds = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level3UserId == UserId && x.Level3Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).Select(x => x.BudgetEstimateId).ToList();
        //    //    if (UserId == (int)BudgetEstimateApproverIds.ApproverL4)
        //    //        BudgetEstimateIds = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll(x => x.Level4UserId == UserId && x.Level4Status == (int)BudgetEstimateApprovalStatus.WaitingForApproval).Select(x => x.BudgetEstimateId).ToList();
        //    //    var primaryBudgetEstimations = _fMSUnitOfWork.PrimaryBudgetEstimationDetailRepository.GetAll().ToList();

        //    //    var data = (from budget in primaryBudgetEstimations
        //    //                join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
        //    //                join id in BudgetEstimateIds on budget.Id equals id
        //    //                where budget.WorkCircleId == WorkCircleId
        //    //                select new BudgetEstimateApproverDataVM
        //    //                {
        //    //                    BudgetId = id,
        //    //                    DepartmentId = budget.DepartmentId,
        //    //                    DepartmentName = budget.DepartmentMaster.DepartmentName,
        //    //                    WorkCircleId = budget.WorkCircleId,
        //    //                    WorkCircle = budget.WorkCircleMaster_PMS.WorkCircle,
        //    //                    WorkId = budget.WorkCodeId,
        //    //                    //workCode = budget.WorkCode.WorkCodeId,
        //    //                    workCode = wcode.WorkCodeId,
        //    //                    TypeId = budget.TypeId == null ? 0 : budget.TypeId,
        //    //                    TypeName = budget.MasterDataConfig_PMS == null ? "---" : budget.MasterDataConfig_PMS.config_MasterDataValue,
        //    //                    BudgetAmount = budget.BudgetAmount,
        //    //                    IsPreviousBudgetAdded = budget.IsPreviousBudgetAdded,
        //    //                    IsPreviousBudgetAddedChecked = budget.IsPreviousBudgetAdded == true ? true : false
        //    //                }).ToList();

        //    //    return data;
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    throw ex;
        //    //}
        //    return null;
        //}
        #endregion

        #region Budget Closure
        public bool? GetIfBudgetClosed(int financialYear)
        {
            bool? IsClosed = null;
            try
            {
                var primaryBudget = _fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYear.FYStartDate.Year == financialYear);
                if (primaryBudget != null)
                {
                    if (primaryBudget.BudgetClosed != null)
                    {
                        if (primaryBudget.BudgetClosed == true)
                            IsClosed = true;
                        else
                            IsClosed = false;
                    }
                }
                return IsClosed;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool InitiateBudgetClosureProcess(string financialYear, int UserId)
        {
            bool IsInitiated = false;
            try
            {
                //var primaryBudget = _fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYear.FYYearCode.Trim() == financialYear.Trim());
                //if (primaryBudget != null)
                //{
                //    primaryBudget.BudgetClosed = true;
                //    primaryBudget.ClosureDate = DateTime.Now;
                //    //_fMSUnitOfWork.BudgetRepository.SavePrimaryBugetInitiateDetails(primaryBudget, UserId);
                //    //_fMSUnitOfWork.Save();
                //    IsInitiated = true;
                //}
                var primaryBudget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(x => x.BudgetCode.Trim() == financialYear.Trim());
                if (primaryBudget != null)
                {
                    primaryBudget.BudgetClosed = true;
                    primaryBudget.ClosureDate = DateTime.Now;
                    primaryBudget.ModifiedBy = _LoginUser.UserID;
                    primaryBudget.ModifiedOn = DateTime.Now;

                    var _BudgetList = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().Where(x => x.FinancialYear.Trim() == financialYear.Trim()).ToList();
                    if(_BudgetList != null && _BudgetList.Count> 0)
                    {
                        _BudgetList.Each(x => x.IsBudgetClosed = false);
                        _BudgetList.Each(x => x.ClosureDate = DateTime.Now);
                    }

                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    IsInitiated = true;
                }
                return IsInitiated;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataSourceResult GetBudgetClosureReportAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            //var financialYear = DateTime.Now.Month > 3 ? DateTime.Today.Year : (DateTime.Now.Year - 1);
            //var primaryBudget = _fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYear.FYStartDate.Year == financialYear);

            //object[] parameters = { primaryBudget.FinancialYearId };
            //string spQuery = "[FMS].[usp_WorkCodeClosureReport] {0}";
            //var WorkCodeBudgetBalance = mapper.Map<List<BudgetClosureDataVM>>(_fMSUnitOfWork.usp_WorkCodeClosureReport_Result_ResultRepository.ExecuteQuery(spQuery, parameters));

            //return WorkCodeBudgetBalance;
            object[] parameters = { model.FinancialYear };
            string spQuery = "[FMS].[USP_BudgetBalanceReport] {0}";
            var data = _fMSUnitOfWork.USP_BudgetBalanceReportRepository.ExecuteQuery(spQuery, parameters);
            var _budgetBalanceReport = mapper.Map<List<USPBudgetBalanceReportVM>>(data);

            var list = (from bgt in _budgetBalanceReport
                        where (model.DivisionId == null || bgt.DivisionId == model.DivisionId)
                        select new BudgetMasterVM
                        {
                            FinancialYearId = bgt.FinancialYearId,
                            FinancialYear = bgt.FinancialYearCode,
                            BudgetId = bgt.PrimaryBudgetId,
                            DepartmentId = bgt.DepartmentId,
                            Department = bgt.Department,
                            DivisionId = bgt.DivisionId,
                            Division = bgt.Division,
                            WorkCodeId = bgt.WorkCodeId,
                            WorkCode = bgt.WorkCode,
                            WorkCodeDescription = bgt.WorkCodeDescription,
                            BudgetType = bgt.BudgetType,
                            BudgetTypeId = bgt.BudgetTypeId,
                            WorkCodeProposedBudget = bgt.ProposedBudget,
                            WorkCodeBudgetAmount = bgt.RevisedBudget,
                            WorkCodeExpenseAmount = bgt.BudgetExpense,
                            WorkCodeBalanceAmount = bgt.BudgetBalance,
                            EstimatedBudgetExpense = bgt.EstimatedBudgetExpense,
                            EstimatedBudgetBalance = bgt.EstimatedBudgetBalance
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }

        public bool CloseBudgetClosureProcess(int financialYear, int UserId)
        {
            bool IsClosed = false;
            try
            {
                var primaryBudget = _fMSUnitOfWork.PrimaryBudgetRepository.GetByOptions(x => x.FinancialYear.FYStartDate.Year == financialYear);
                if (primaryBudget != null)
                {
                    primaryBudget.BudgetClosed = true;
                    primaryBudget.ClosureDate = DateTime.Now;
                    _fMSUnitOfWork.BudgetRepository.SavePrimaryBugetInitiateDetails(primaryBudget, UserId);
                    _fMSUnitOfWork.Save();
                    IsClosed = true;
                }
                return IsClosed;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #endregion

        #region Budget Upload

        public List<ImportBudgetErrorVM> ImportBulkBudgetData(IEnumerable<HttpPostedFileBase> uploadFile)
        {
            //List<ImportBudgetVM> budgetList = new List<ImportBudgetVM>();
            List<ImportBudgetErrorVM> errorList = new List<ImportBudgetErrorVM>();
            List<ImportBudgetVM> budgetList = null;
            foreach (var file in uploadFile)
            {
                using (Stream fileStream = file.InputStream)
                {
                    budgetList = FileUtility.ValidateBudegtExcel(fileStream);
                }

                if (budgetList.Count > 0)
                {
                    errorList = _fMSUnitOfWork.BudgetRepository.ImportBulkBudgetData(budgetList);
                }
            }
            return errorList;
        }

        public List<DropDownVM> GetConfigurationListByType(DropDownVM ddvm)
        {
            //var list = (from config in _fMSUnitOfWork._context.Set<Model.DbContextEntities.FMSEntityDataModel.Configuration>()
            //            where config.RefId == ddvm.RefId
            //            select new DropDownVM
            //            {
            //                Id = config.ConfigurationId,
            //                Text = config.ConfigText,
            //                RefId = config.RefId.Value
            //            }).ToList();
            //return list;
            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                        where config.ConfigType.ToUpper() == ddvm.Type.ToUpper()
                        select new DropDownVM
                        {
                            Id = config.ConfigId.Value,
                            Text = config.ConfigValue,
                            Value = config.ConfigValue,
                            RefId = config.ConfigRefId.Value
                        }).ToList();
            return list;
        }

        public DataSourceResult GetPrimaryAnnualBudgetListAsDataSource(DataSourceRequest request, PrimaryAnnualBudgetViewModel model)
        {
            var list = (from budget in _fMSUnitOfWork._context.Set<PrimaryAnnualBudget>()
                        join dept in _fMSUnitOfWork._context.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                        select new PrimaryAnnualBudgetViewModel
                        {
                            Id = budget.Id,
                            FinancialYearCode = budget.FinancialYearCode,
                            DepartmentId = budget.DepartmentId,
                            Department = dept.DepartmentName,
                            DeptConfigId = budget.DeptConfigId,
                            DeptConfiguration = budget.DeptConfiguration,
                            ProposedAmount = budget.ProposedAmount,
                            RevisedAmount = budget.RevisedAmount,
                            AmountRef = budget.AmountRef,
                            CreatedDate = budget.CreatedDate,
                            ModifiedDate = budget.ModifiedDate
                        });
            return list?.ToDataSourceResult(request);
        }

        public PrimaryAnnualBudgetViewModel SavePrimaryAnnualBudget(PrimaryAnnualBudgetViewModel model)
        {
            var budget = _fMSUnitOfWork._context.Set<PrimaryAnnualBudget>().Where(b => b.DepartmentId == model.DepartmentId && b.DeptConfigId == model.DeptConfigId && b.FinancialYearCode == model.FinancialYearCode).FirstOrDefault();
            if (budget == null)
            {
                budget = new PrimaryAnnualBudget();
                //budget.Id = model.Id;
                budget.FinancialYearCode = model.FinancialYearCode;
                budget.DepartmentId = model.DepartmentId;
                budget.DeptConfigId = model.DeptConfigId;
                budget.DeptConfiguration = model.DeptConfiguration;
                budget.ProposedAmount = model.ProposedAmount;
                budget.RevisedAmount = model.RevisedAmount;
                budget.AmountRef = model.AmountRef;
                budget.IsActive = true;
                budget.CreatedDate = DateTime.Now;
                budget.CreatedBy = model.CreatedBy;
                budget.ModifiedDate = model.ModifiedDate;
                budget.ModifiedBy = model.ModifiedBy;

                _fMSUnitOfWork.DbSetRepository<PrimaryAnnualBudget>().Add(budget);
                _fMSUnitOfWork._context.SaveChanges();

                model.ReturnTypeId = 1;
            }
            else
            {

            }
            return model;
        }

        public List<DropDownVM> GetDepartmentListByType(DropDownVM ddvm)
        {
            //var list = (from dept in _fMSUnitOfWork._context.Set<DepartmentMaster>()
            //            where dept.IsActive==true && dept.IsWorkCircle==true
            //            select new DropDownVM
            //            {
            //                Id = dept.DepartmentId,
            //                Text = dept.DepartmentName
            //            }).ToList();
            var list = (from dept in _fMSUnitOfWork.DbSetRepository<DepartmentMaster>()
                        where dept.IsActive == true && (dept.IsWorkCircle == true || dept.DeptType == "H" || dept.DeptType == "T" || dept.DeptType == "O")
                        select new DropDownVM
                        {
                            Id = dept.DepartmentId,
                            Text = dept.DepartmentName
                        }).ToList();
            return list;
        }

        public List<FinancialYearVM> GetFinancialYearList(DropDownVM ddvm)
        {
            var list = (from fnyr in _fMSUnitOfWork._context.Set<FinancialYear>()
                        //where fnyr.IsActive == true
                        select new FinancialYearVM
                        {
                            Id = fnyr.Id,
                            FYYearCode = fnyr.FYYearCode,
                            FYStartDate = fnyr.FYStartDate,
                            FYEndDate = fnyr.FYEndDate,
                            IsCurrentFinancialYear = fnyr.IsCurrentFinancialYear,
                            NoidaBudgetAmount = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(c=>c.FinancialYearId == fnyr.Id).OpeningBalance,
                            PrimaryBudgetId = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(c => c.FinancialYearId == fnyr.Id).Id
                        }).ToList();
            return list;
        }

        public FinancialYearVM GetFinancialYearDetailById(DropDownVM ddvm)
        {
            var data = (from fnyr in _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>()
                        where fnyr.Id == ddvm.Id && fnyr.IsActive == true
                        select new FinancialYearVM
                        {
                            Id = fnyr.Id,
                            FYYearCode = fnyr.FYYearCode,
                            FYStartDate = fnyr.FYStartDate,
                            FYEndDate = fnyr.FYEndDate,
                            IsCurrentFinancialYear = fnyr.IsCurrentFinancialYear
                        }).FirstOrDefault();
            return data;
        }

        public DataSourceResult GetAuthorityBudgetProjectTypeListAsDataSource(DataSourceRequest request, DropDownVM model)
        {
            var list = (from project in _fMSUnitOfWork.DbEntityContext.Set<AuthorityProjectMst>()
                        where project.IsActive == true && project.ProjectId != null && (model.RefId == 0 || project.DepartmentId == model.RefId)
                        select new DropDownVM
                        {
                            Id = project.ProjectId.Value,
                            Text = project.ProjectName,
                            RefId = project.DepartmentId.Value
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAuthorityBudgetByProjectTypeAsDataSource(DataSourceRequest request, BudgetHeadAccountViewModel model)
        {
            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetHeadAccountMst>()
                        from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().Where(d => d.DepartmentId == budget.DepartmentId).DefaultIfEmpty()
                        from config in _fMSUnitOfWork.DbEntityContext.Set<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>().Where(c => c.ConfigurationId == budget.Department_Config_Id).DefaultIfEmpty()
                        from project in _fMSUnitOfWork.DbEntityContext.Set<AuthorityProjectMst>().Where(p => p.ProjectId == budget.AuthorityProject_RefId).DefaultIfEmpty()
                        where budget.IsActive == true
                        && (model.DepartmentId == null || budget.DepartmentId == model.DepartmentId)
                        && (model.Department_Config_Id == null || budget.Department_Config_Id == model.Department_Config_Id)
                        select new BudgetHeadAccountViewModel
                        {
                            Id = budget.Id,
                            DepartmentId = budget.DepartmentId,
                            Department_Config_Id = budget.Department_Config_Id,
                            AuthorityProject_RefId = budget.AuthorityProject_RefId,
                            HeadAccount = budget.HeadAccount,
                            HeadAccountCode = budget.HeadAccountCode,
                            WorkCode = budget.WorkCode,
                            BudgetAmount = budget.BudgetAmount,
                            FinancialYearCode = budget.FinancialYearCode,
                            IsActive = budget.IsActive,
                            CreatedDate = budget.CreatedDate,
                            Department = dept.DepartmentName,
                            DepartmentConfig = config.ConfigText,
                            BudgetProject = project.ProjectName,
                            AmountRef = "Lakh"
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }

        public BudgetHeadAccountViewModel SaveAuthorityBudgetByProjectType(BudgetHeadAccountViewModel model)
        {
            var budget = _fMSUnitOfWork.DbSetRepository<BudgetHeadAccountMst>().FirstOrDefault(b => b.DepartmentId == model.DepartmentId && b.Department_Config_Id == model.Department_Config_Id && b.AuthorityProject_RefId == model.AuthorityProject_RefId && b.WorkCode == model.WorkCode);
            if (budget == null)
            {
                var _Budget = new BudgetHeadAccountMst();
                _Budget.SuperAccountRefId = model.SuperAccountRefId;
                _Budget.HeadAccountId = model.HeadAccountId;
                _Budget.DepartmentId = model.DepartmentId;
                _Budget.Department_Config_Id = model.Department_Config_Id;
                _Budget.AuthorityProject_RefId = model.AuthorityProject_RefId;
                _Budget.HeadAccount = model.HeadAccount;
                _Budget.HeadAccountCode = model.HeadAccountCode;
                _Budget.WorkCode = model.WorkCode;
                _Budget.BudgetAmount = model.BudgetAmount;
                _Budget.FinancialYearCode = model.FinancialYearCode;
                _Budget.IsActive = true;
                _Budget.CreatedDate = DateTime.Now;

                _fMSUnitOfWork.DbSetRepository<BudgetHeadAccountMst>().Add(_Budget);
                _fMSUnitOfWork.Save();

                model.ReturnTypeId = ReturnType.Saved;
            }
            else
            {
                model.ReturnTypeId = ReturnType.None;
            }

            return model;
        }

        public BudgetHeadAccountViewModel GetPrimaryAnnualBudgetById(BudgetHeadAccountViewModel model)
        {
            var department = _fMSUnitOfWork.DbSetRepository<DepartmentMaster>().Where(d => d.DepartmentId == model.DepartmentId).FirstOrDefault();
            var config = _fMSUnitOfWork.DbSetRepository<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>().Where(c => c.RefId == model.DepartmentId && c.ConfigurationId == model.Department_Config_Id).FirstOrDefault();
            model.Department = department != null ? department.DepartmentName : string.Empty;
            model.DepartmentConfig = config?.ConfigText; //config.ConfigText;
            return model;
        }

        public BudgetAllocationDetailVM GetBudgetAllocationDataById(BudgetAllocationDetailVM data)
        {
            var dept = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().Where(d => d.DepartmentId == data.DepartmentId).FirstOrDefault();
            var wc = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(w => w.DivisionId == data.DivisionId).FirstOrDefault();
            data.Department = dept?.DepartmentName;
            //data.IsWorkCircleExist = dept.IsWorkCircle == true ? true : false;
            data.Division = wc?.DivisionName;
            return data;
        }

        public DataSourceResult GetBudgetSummaryListAsDataSource(DataSourceRequest request, BudgetSummaryViewModel model)
        {
            object[] parameters = { model.FinancialYear };
            string spQuery = "[FMS].[USP_GetBudgetSummary] {0}";
            var data = _fMSUnitOfWork.USP_GetBudgetSummaryRepository.ExecuteQuery(spQuery, parameters);
            var budgetlist = mapper.Map<List<NST.Noida.ERP.FMS.ViewModel.SPBudgetSummaryVM>>(data);

            //var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.Id == model.FinancialYearId);
            //var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetSummary>()
            //            join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
            //            where budget.FinancialYearCode == fy.FYYearCode
            //            select new BudgetSummaryViewModel
            //            {
            //                Id = budget.Id,
            //                FinancialYearCode = budget.FinancialYearCode,
            //                DepartmentId = budget.DepartmentId,
            //                Department = dept.DepartmentName,
            //                DeptConfigId = budget.DeptConfigId,
            //                DeptConfiguration = budget.DeptConfiguration,
            //                ProposedAmount = budget.ProposedAmount,
            //                RevisedAmount = budget.RevisedAmount,
            //                AmountRef = budget.AmountRef,
            //                CreatedDate = budget.CreatedDate,
            //                ModifiedDate = budget.ModifiedDate
            //            });

            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.Id == model.FinancialYearId);
            var list = (from budget in data
                        where budget.FinancialYearCode == fy.FYYearCode
                        select new BudgetSummaryViewModel
                        {
                            Id = (int)budget.SNo,
                            FinancialYearId = budget.FinancialYearId,
                            FinancialYear = budget.FinancialYearCode,
                            DepartmentId = budget.DepartmentId,
                            Department = budget.Department,
                            DivisionId = budget.DivisionId,
                            Division = budget.Division,
                            ProposedAmount = (int)budget.ProposedBudget,
                            RevisedAmount = (int)budget.RevisedBudget,
                            AmountRef = "Lakh",
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now
                        });
            return list?.ToDataSourceResult(request);
        }

        public BudgetAllocationDetailVM GetBudgetDetailsById(BudgetAllocationDetailVM model)
        {
            var budgetdata = _fMSUnitOfWork.DbSetRepository<BudgetAllocationDetail>().FirstOrDefault(b => b.Id == model.Id);
            if (budgetdata != null)
            {
                //var _ProjectInfo = _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>();

                var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>()
                            join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                            join dvsn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on budget.DivisionId equals dvsn.DivisionId
                            join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
                            from config in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().Where(c => c.BudgetTypeId == wcode.WorkCodeTypeId).DefaultIfEmpty()
                            from primb in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().Where(c => c.Id == budget.BudgetId).DefaultIfEmpty()
                            where budget.Id == model.Id
                            select new BudgetAllocationDetailVM
                            {
                                Id = budget.Id,
                                BudgetId = budget.BudgetId,
                                FinancialYearId = primb.FinancialYearId,
                                FinancialYear = budget.FinancialYear,
                                DepartmentId = budget.DepartmentId,
                                Department = dept.DepartmentName,
                                DivisionId = budget.DivisionId,
                                Division = dvsn.DivisionName,
                                WorkCode = wcode.WorkCodeId,
                                WorkCodeId = budget.WorkCodeId,
                                WorkCodeTypeId = wcode.WorkCodeTypeId,
                                LegacyAccountCode = wcode.LegacyAccountCode,
                                WorkCodeDescription = wcode.WorkCodeDescription,
                                WorkAccountCode = wcode.WorkAccountCode,
                                BudgetAccountCode = wcode.WorkAccountCode,
                                BudgetType = config.BudgetTypeName,
                                BudgetTypeId = config.BudgetTypeId,
                                ProposedAmount = budget.ProposedAmount,
                                BudgetAmount = budget.BudgetAmount,
                                CutoffAmount = budget.CutoffAmount,
                                ApprovedAmount = budget.ApprovedAmount,
                                RevisedAmount = budget.RevisedAmount,
                                WorkCodeBudget = budget.BudgetAmount,
                                BudgetExpense = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wcode.WorkId).BudgetExpense,
                                BudgetBalance = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wcode.WorkId).BudgetBalance,
                                EstimatedExpense = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wcode.WorkId).EstimatedBudgetExpense,
                                EstimatedBalance = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wcode.WorkId).EstimatedBudgetBalance
                            }).FirstOrDefault();
                return list;
            }
            else
            {
                return null;
            }
        }

        public DataSourceResult GetAccountTypeListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var list = (from acct in _fMSUnitOfWork.DbEntityContext.Set<Model.DbContextEntities.FMSEntityDataModel.BudgetAccountTypeMst>()
                        select new BudgetMasterVM
                        {
                            Id = acct.Id,
                            AccountTypeId = acct.AccountTypeId,
                            AccountType = acct.AccountType,
                            AccountDescription = acct.AccountDescription,
                            FinancialYear = string.Empty
                        });
            return list?.ToDataSourceResult(request);

            //var list = (from acct in _fMSUnitOfWork.DbEntityContext.Set<Model.DbContextEntities.FMSEntityDataModel.COACategoryMaster>()
            //            select new BudgetMasterVM
            //            {
            //                Id = acct.AccountCategoryId,
            //                AccountCategoryId = acct.AccountCategoryId,
            //                AccountCategoryDescription = acct.AccountCategoryDescription,
            //                FinancialYearCode = string.Empty
            //            });
            //return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAccountCategoryListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var list = (from acct in _fMSUnitOfWork.DbEntityContext.Set<Model.DbContextEntities.FMSEntityDataModel.BudgetAccountDetail>()
                        select new BudgetMasterVM
                        {
                            Id = acct.AccountHeadId.Value,
                            AccountHeadId = acct.AccountHeadId,
                            AccountHead = acct.AccountHead,
                            FinancialYear = string.Empty
                        });
            return list?.ToDataSourceResult(request);

            //var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
            //            where ledger.AccountHeadId == null && (model.AccountCategoryId == null || ledger.AccountCategoryId == model.AccountCategoryId)
            //            select new BudgetMasterVM
            //            {
            //                Id = ledger.LedgerId,
            //                LedgerId = ledger.LedgerId,
            //                LedgerName = ledger.LedgerName,
            //                AccountCategoryId = ledger.AccountCategoryId,
            //                FinancialYearCode = string.Empty
            //            });
            //return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetWorkCodeListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            if (!string.IsNullOrEmpty(model.FinancialYear))
            {
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.FYYearCode.Trim() == model.FinancialYear.Trim());
                var _ExFY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.Id == (_FY.Id - 1)).FYYearCode;

                var list = (from wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                            let btype = _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().FirstOrDefault(b => b.BudgetTypeId == wcode.WorkCodeTypeId)
                            let budgt = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().FirstOrDefault(b =>b.WorkCodeId == wcode.WorkId && b.FinancialYear.Trim() == model.FinancialYear.Trim())
                            let Exbudgt = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().FirstOrDefault(b => b.WorkCodeId == wcode.WorkId && b.FinancialYear.Trim() == _ExFY.Trim())
                            where wcode.WorkType != "DEDUCTION" && wcode.IsActive == true
                            && (model.DepartmentId == null || wcode.DepartmentId == model.DepartmentId)
                            && (model.DivisionId == null || wcode.WorkDepartmentId == model.DivisionId)
                            && (model.BudgetTypeId == null || wcode.WorkCodeTypeId == model.BudgetTypeId)
                            select new BudgetMasterVM
                            {
                                Id = wcode.WorkId,
                                WorkCodeId = wcode.WorkId,
                                WorkCode = wcode.WorkCodeId,
                                DepartmentId = wcode.DepartmentId,
                                WorkCodeDescription = wcode.WorkCodeDescription,
                                AccountCode = wcode.WorkAccountCode,
                                LedgerId = wcode.LedgerId,
                                DivisionId = wcode.WorkDepartmentId,
                                BudgetTypeId = wcode.WorkCodeTypeId,
                                BudgetType = btype == null ? "" : btype.BudgetTypeName,
                                IsBudgetAllocated = budgt != null ? true : false,
                                WorkCodeBudgetAmount = budgt != null ? budgt.ApprovedAmount : 0,
                                FinancialYear = model.FinancialYear,
                                ExFinancialYear = Exbudgt.FinancialYear,
                                LastYearProposed = Exbudgt != null ? Exbudgt.ProposedAmount : 0,
                                LastYearApproved = Exbudgt != null ? Exbudgt.ApprovedAmount : 0,
                                LastYearRevised = Exbudgt != null ? Exbudgt.RevisedAmount : 0,
                                LastYearCutoff = Exbudgt != null ? Exbudgt.CutoffAmount : 0,
                                LastYearBudget = Exbudgt != null ? Exbudgt.BudgetAmount : 0
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
                var _ExFY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.Id == (_FY.Id - 1)).FYYearCode;

                var list = (from wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                            let btype = _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().FirstOrDefault(b => b.BudgetTypeId == wcode.WorkCodeTypeId)
                            let budgt = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().FirstOrDefault(b => b.WorkCodeId == wcode.WorkId && b.FinancialYear.Trim() == _FY.FYYearCode.Trim())
                            let Exbudgt = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().FirstOrDefault(b => b.WorkCodeId == wcode.WorkId && b.FinancialYear.Trim() == _ExFY.Trim())
                            where wcode.WorkType != "DEDUCTION" && wcode.IsActive == true
                            && (model.DepartmentId == null || wcode.DepartmentId == model.DepartmentId)
                            && (model.DivisionId == null || wcode.WorkDepartmentId == model.DivisionId)
                            && (model.BudgetTypeId == null || wcode.WorkCodeTypeId == model.BudgetTypeId)
                            select new BudgetMasterVM
                            {
                                Id = wcode.WorkId,
                                WorkCodeId = wcode.WorkId,
                                WorkCode = wcode.WorkCodeId,
                                DepartmentId = wcode.DepartmentId,
                                WorkCodeDescription = wcode.WorkCodeDescription,
                                AccountCode = wcode.WorkAccountCode,
                                LedgerId = wcode.LedgerId,
                                DivisionId = wcode.WorkDepartmentId,
                                BudgetTypeId = wcode.WorkCodeTypeId,
                                BudgetType = btype == null ? "" : btype.BudgetTypeName,
                                IsBudgetAllocated = budgt != null ? true : false,
                                WorkCodeBudgetAmount = budgt != null ? budgt.ApprovedAmount : 0,
                                FinancialYear = model.FinancialYear,
                                ExFinancialYear = Exbudgt.FinancialYear,
                                LastYearProposed = Exbudgt != null ? Exbudgt.ProposedAmount : 0,
                                LastYearApproved = Exbudgt != null ? Exbudgt.ApprovedAmount : 0,
                                LastYearRevised = Exbudgt != null ? Exbudgt.RevisedAmount : 0,
                                LastYearCutoff = Exbudgt != null ? Exbudgt.CutoffAmount : 0,
                                LastYearBudget = Exbudgt != null ? Exbudgt.BudgetAmount : 0
                            });
                return list?.ToDataSourceResult(request);
            }
            
        }

        public DataSourceResult GetFinancialYearListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var list = (from fy in _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>()
                        join pb in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>() on fy.Id equals pb.FinancialYearId
                       select new BudgetMasterVM {
                           Id = fy.Id,
                           FinancialYear = fy.FYYearCode,
                           FinancialYearId = fy.Id,
                           FinancialYearStartDate = fy.FYStartDate,
                           FinancialYearEndDate = fy.FYEndDate,
                           IsCurrentFinancialYear = fy.IsCurrentFinancialYear,
                           IsActive = fy.IsActive,
                           BudgetId = pb.Id,
                           PrimaryBudgetId = pb.Id,
                           OpeningBalance = pb.OpeningBalance
                       });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAccountLedgerListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where (model.LedgerId == null || ledger.AccountHeadId == model.LedgerId)
                       select new BudgetMasterVM {
                           Id = ledger.LedgerId,
                           LedgerId = ledger.LedgerId,
                           LedgerName = ledger.LedgerName,
                           AccountHeadId = ledger.AccountHeadId,
                           AccountCode = ledger.AccountLedegerCode,
                           FinancialYear = string.Empty
                       });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                       select new BudgetMasterVM
                       {
                           Id = dept.DepartmentId,
                           DepartmentId = dept.DepartmentId,
                           Department = dept.DepartmentName,
                           DepartmentType = dept.DeptType,
                           //PIMS_DepartmentId = dept.PIMS_DepartmentId,
                           IsActive = dept.IsActive,
                           IsWorkCircle = dept.IsWorkCircle,
                           FinancialYear = string.Empty
                       });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                        where (model.DepartmentId == null || dept.DepartmentId == model.DepartmentId)
                        select new BudgetMasterVM
                        {
                            Id = dept.Id,
                            DivisionId = dept.DivisionId,
                            Division = dept.DivisionName,
                            DepartmentId = dept.DepartmentId,
                            FinancialYear = string.Empty
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBudgetMasterDataAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(c => c.IsCurrentFinancialYear == true);
            model.FinancialYear = string.IsNullOrEmpty(model.FinancialYear) ? FY.FYYearCode : model.FinancialYear;
            
            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                        join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on budget.DivisionId equals dvzn.DivisionId
                        join btype in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>() on budget.BudgetTypeId equals btype.BudgetTypeId
                        join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wc.WorkId
                        let aclzr = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x=>x.LedgerId==budget.AccountLedgerId)
                        let lzr = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(y=>y.LedgerId == budget.LedgerId)
                        where budget.FinancialYear == model.FinancialYear 
                        && (model.BudgetTypeId == null || budget.BudgetTypeId == model.BudgetTypeId)
                        && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                        select new BudgetMasterVM
                        {
                            Id = budget.Id,
                            BudgetId = budget.BudgetId,
                            BudgetTypeId = budget.BudgetTypeId,
                            BudgetType = btype.BudgetTypeName,
                            FinancialYear = budget.FinancialYear,
                            DepartmentId = budget.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = budget.DivisionId,
                            Division = dvzn.DivisionName,
                            WorkCodeId = budget.WorkCodeId,
                            WorkCode = wc.WorkCodeId,
                            WorkCodeDescription = wc.WorkCodeDescription,
                            AccountCode = budget.AccountCode,
                            AccountLedgerId = budget.AccountLedgerId,
                            AccountLedger = aclzr != null ? aclzr.LedgerName : "",
                            LedgerId = budget.LedgerId,
                            LedgerName = lzr != null ? lzr.LedgerName : "",
                            SecondLastYearProposed = budget.SecondLastYearProposed,
                            SecondLastYearRevised = budget.SecondLastYearRevised,
                            SecondLastYearExpense = budget.SecondLastYearExpense,
                            LastYearProposed = budget.LastYearProposed,
                            LastYearRevised = budget.LastYearRevised,
                            LastYearExpense = budget.LastYearExpense,
                            CurrentYearProposed = budget.CurrentYearProposed,
                            CurrentYearRevised = budget.CurrentYearRevised,
                            CurrentYearExpense = budget.CurrentYearExpense,
                            NextYearProposed = budget.NextYearProposed,
                            Description = budget.Description,
                            IsActive = budget.IsActive,
                            StatusId = budget.StatusId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAnnualBudgetMasterDataAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            model.FinancialYear = !string.IsNullOrEmpty(model.FinancialYear) ? model.FinancialYear : _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x=>x.IsCurrentFinancialYear==true).FYYearCode;

            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
                        join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on budget.DivisionId equals dvzn.DivisionId
                        join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
                        join bcode in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>() on budget.BudgetTypeId equals bcode.BudgetTypeId
                        //join atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountTypeMst>() on budget.AccountTypeId equals atype.AccountTypeId
                        where budget.FinancialYear == model.FinancialYear 
                         && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                         && (model.BudgetTypeId == null || budget.BudgetTypeId == model.BudgetTypeId)
                        select new BudgetMasterVM
                        {
                            Id = 0,
                            BudgetId = budget.BudgetId,
                            FinancialYear = budget.FinancialYear,
                            DepartmentId = budget.DepartmentId,
                            DivisionId = budget.DivisionId,
                            Division = dvzn.DivisionName,
                            BudgetTypeId = budget.BudgetTypeId,
                            BudgetType = bcode.BudgetTypeName,
                            WorkCodeId = budget.WorkCodeId,
                            AccountLedgerId = budget.AccountLedgerId,
                            WorkCode = wcode.WorkCodeId,
                            WorkCodeDescription = wcode.WorkCodeDescription,
                            LedgerId = budget.LedgerId,
                            //AccountTypeId = _AcTypeList.Key.AccountTypeId,
                            //AccountType = _AcTypeList.Key.AccountType,
                            AccountCode = budget.AccountCode,
                            SecondLastYearProposed = budget.SecondLastYearProposed,
                            SecondLastYearRevised = budget.SecondLastYearRevised,
                            SecondLastYearExpense = budget.SecondLastYearExpense,// 
                            LastYearProposed = budget.LastYearProposed,// 
                            LastYearRevised = budget.LastYearRevised,// 
                            LastYearExpense = budget.LastYearExpense,//
                            CurrentYearProposed = budget.CurrentYearProposed, //
                            CurrentYearRevised = budget.CurrentYearRevised,// 
                            CurrentYearExpense = budget.CurrentYearExpense,// 
                            NextYearProposed = budget.NextYearProposed,
                            IsActive = budget.IsActive,
                            StatusId = budget.StatusId,
                            Description = budget.Description,
                            Remarks = budget.Remarks,
                        });
            return list?.ToDataSourceResult(request);

            //if(model.FilterType == "AccountType")
            //{
            //    var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
            //                join atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountTypeMst>() on budget.AccountTypeId equals atype.AccountTypeId
            //                where budget.FinancialYearCode == model.FinancialYearCode && (model.AccountTypeId == null || budget.AccountTypeId == model.AccountTypeId)
            //                group budget by new { budget.AccountTypeId, atype.AccountType } into _AcTypeList
            //                select new BudgetMasterVM {
            //                    Id = 0,
            //                    AccountTypeId = _AcTypeList.Key.AccountTypeId,
            //                    AccountType = _AcTypeList.Key.AccountType,
            //                    FinancialYearCode = model.FinancialYearCode,
            //                    SecondLastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a=>a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId== _AcTypeList.Key.AccountTypeId).Select(slb=>slb.SecondLastYearBudget ?? 0).Sum(),
            //                    SecondLastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(slr => slr.SecondLastYearReceipt ?? 0).Sum(),
            //                    SecondLastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(sle => sle.SecondLastYearExpense ?? 0).Sum(),
            //                    LastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(lb => lb.LastYearBudget ?? 0).Sum(),
            //                    LastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(lr => lr.LastYearReceipt ?? 0).Sum(),
            //                    LastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(le => le.LastYearExpense ?? 0).Sum(),
            //                    LastYearActualExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(lae => lae.LastYearActualExpense ?? 0).Sum(),
            //                    LastYearActualReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(lar => lar.LastYearActualReceipt ?? 0).Sum(),
            //                    CurrentYearProposedBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountTypeId == _AcTypeList.Key.AccountTypeId).Select(cpb => cpb.CurrentYearProposedBudget ?? 0).Sum(),
            //                });
            //    return list?.ToDataSourceResult(request);
            //}
            //else if (model.FilterType == "AccountHead")
            //{
            //    var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
            //                join accout in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>() on new { budget.AccountHeadId} equals new {accout.AccountHeadId}
            //                where budget.FinancialYearCode == model.FinancialYearCode && budget.AccountTypeId == model.AccountTypeId //&& budget.PrimaryAccountId == null
            //                group budget by new { budget.AccountHeadId, accout.AccountHead } into _AcTypeList
            //                select new BudgetMasterVM
            //                {
            //                    Id = 0,
            //                    AccountTypeId = model.AccountTypeId,
            //                    AccountHeadId = _AcTypeList.Key.AccountHeadId,
            //                    AccountHead = _AcTypeList.Key.AccountHead,
            //                    FinancialYearCode = model.FinancialYearCode,
            //                    SecondLastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(slb => slb.SecondLastYearBudget ?? 0).Sum(),
            //                    SecondLastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(slr => slr.SecondLastYearReceipt ?? 0).Sum(),
            //                    SecondLastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(sle => sle.SecondLastYearExpense ?? 0).Sum(),
            //                    LastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(lb => lb.LastYearBudget ?? 0).Sum(),
            //                    LastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(lr => lr.LastYearReceipt ?? 0).Sum(),
            //                    LastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(le => le.LastYearExpense ?? 0).Sum(),
            //                    LastYearActualExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(lae => lae.LastYearActualExpense ?? 0).Sum(),
            //                    LastYearActualReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(lar => lar.LastYearActualReceipt ?? 0).Sum(),
            //                    CurrentYearProposedBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.AccountHeadId == _AcTypeList.Key.AccountHeadId).Select(cpb => cpb.CurrentYearProposedBudget ?? 0).Sum(),
            //                });
            //    return list?.ToDataSourceResult(request);
            //}
            //else if (model.FilterType == "PrimaryAccount")
            //{
            //    var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
            //                join accout in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>() on budget.PrimaryAccountId equals accout.AccountHeadId
            //                where budget.FinancialYearCode == model.FinancialYearCode && budget.AccountTypeId == model.AccountTypeId
            //                && budget.AccountHeadId == model.AccountHeadId //&& budget.IntermediateAccountId == null
            //                group budget by new { budget.PrimaryAccountId, accout.AccountHead } into _AcTypeList
            //                select new BudgetMasterVM
            //                {
            //                    Id = 0,
            //                    AccountTypeId = model.AccountTypeId,
            //                    AccountHeadId = model.AccountHeadId,
            //                    PrimaryAccountId = _AcTypeList.Key.PrimaryAccountId,
            //                    AccountHead = _AcTypeList.Key.AccountHead,
            //                    FinancialYearCode = model.FinancialYearCode,
            //                    SecondLastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(slb => slb.SecondLastYearBudget ?? 0).Sum(),
            //                    SecondLastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(slr => slr.SecondLastYearReceipt ?? 0).Sum(),
            //                    SecondLastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(sle => sle.SecondLastYearExpense ?? 0).Sum(),
            //                    LastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(lb => lb.LastYearBudget ?? 0).Sum(),
            //                    LastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(lr => lr.LastYearReceipt ?? 0).Sum(),
            //                    LastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(le => le.LastYearExpense ?? 0).Sum(),
            //                    LastYearActualExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(lae => lae.LastYearActualExpense ?? 0).Sum(),
            //                    LastYearActualReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(lar => lar.LastYearActualReceipt ?? 0).Sum(),
            //                    CurrentYearProposedBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.PrimaryAccountId == _AcTypeList.Key.PrimaryAccountId).Select(cpb => cpb.CurrentYearProposedBudget ?? 0).Sum(),
            //                });
            //    return list?.ToDataSourceResult(request);
            //}
            //else if (model.FilterType == "IntermediateAccount")
            //{
            //    var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
            //                join accout in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>() on budget.IntermediateAccountId equals accout.AccountHeadId
            //                where budget.FinancialYearCode == model.FinancialYearCode && budget.AccountTypeId == model.AccountTypeId
            //                && budget.AccountHeadId == model.AccountHeadId && budget.PrimaryAccountId == model.PrimaryAccountId //&& budget.DivisionalAccountId == null
            //                group budget by new { budget.IntermediateAccountId, accout.AccountHead } into _AcTypeList
            //                select new BudgetMasterVM
            //                {
            //                    Id = 0,
            //                    AccountTypeId = model.AccountTypeId,
            //                    AccountHeadId = model.AccountHeadId,
            //                    PrimaryAccountId = model.PrimaryAccountId,
            //                    IntermediateAccountId = _AcTypeList.Key.IntermediateAccountId,
            //                    AccountHead = _AcTypeList.Key.AccountHead,
            //                    FinancialYearCode = model.FinancialYearCode,
            //                    SecondLastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(slb => slb.SecondLastYearBudget ?? 0).Sum(),
            //                    SecondLastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(slr => slr.SecondLastYearReceipt ?? 0).Sum(),
            //                    SecondLastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(sle => sle.SecondLastYearExpense ?? 0).Sum(),
            //                    LastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(lb => lb.LastYearBudget ?? 0).Sum(),
            //                    LastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(lr => lr.LastYearReceipt ?? 0).Sum(),
            //                    LastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(le => le.LastYearExpense ?? 0).Sum(),
            //                    LastYearActualExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(lae => lae.LastYearActualExpense ?? 0).Sum(),
            //                    LastYearActualReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(lar => lar.LastYearActualReceipt ?? 0).Sum(),
            //                    CurrentYearProposedBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.IntermediateAccountId == _AcTypeList.Key.IntermediateAccountId).Select(cpb => cpb.CurrentYearProposedBudget ?? 0).Sum(),
            //                });
            //    return list?.ToDataSourceResult(request);
            //}
            //else if (model.FilterType == "DivisionalAccount")
            //{
            //    var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
            //                join accout in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>() on budget.DivisionalAccountId equals accout.AccountHeadId
            //                where budget.FinancialYearCode == model.FinancialYearCode && budget.AccountTypeId == model.AccountTypeId
            //                && budget.IntermediateAccountId == model.IntermediateAccountId
            //                group budget by new { budget.DivisionalAccountId, accout.AccountHead } into _AcTypeList
            //                select new BudgetMasterVM
            //                {
            //                    Id = 0,
            //                    AccountTypeId = model.AccountTypeId,
            //                    AccountHeadId = model.AccountHeadId,
            //                    PrimaryAccountId = model.PrimaryAccountId,
            //                    IntermediateAccountId = model.IntermediateAccountId,
            //                    DivisionalAccountId = _AcTypeList.Key.DivisionalAccountId,
            //                    AccountHead = _AcTypeList.Key.AccountHead,
            //                    FinancialYearCode = model.FinancialYearCode,
            //                    SecondLastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(slb => slb.SecondLastYearBudget ?? 0).Sum(),
            //                    SecondLastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(slr => slr.SecondLastYearReceipt ?? 0).Sum(),
            //                    SecondLastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(sle => sle.SecondLastYearExpense ?? 0).Sum(),
            //                    LastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(lb => lb.LastYearBudget ?? 0).Sum(),
            //                    LastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(lr => lr.LastYearReceipt ?? 0).Sum(),
            //                    LastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(le => le.LastYearExpense ?? 0).Sum(),
            //                    LastYearActualExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(lae => lae.LastYearActualExpense ?? 0).Sum(),
            //                    LastYearActualReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(lar => lar.LastYearActualReceipt ?? 0).Sum(),
            //                    CurrentYearProposedBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.DivisionalAccountId).Select(cpb => cpb.CurrentYearProposedBudget ?? 0).Sum(),
            //                });
            //    return list?.ToDataSourceResult(request);
            //}
            //else if (model.FilterType == "SourceAccount")
            //{
            //    var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
            //                join accout in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>() on budget.SourceAccountId equals accout.AccountHeadId
            //                where budget.FinancialYearCode == model.FinancialYearCode && budget.AccountTypeId == model.AccountTypeId
            //                && budget.DivisionalAccountId == model.DivisionalAccountId
            //                group budget by new { budget.SourceAccountId, accout.AccountHead } into _AcTypeList
            //                select new BudgetMasterVM
            //                {
            //                    Id = 0,
            //                    AccountTypeId = model.AccountTypeId,
            //                    AccountHeadId = model.AccountHeadId,
            //                    PrimaryAccountId = model.PrimaryAccountId,
            //                    IntermediateAccountId = model.IntermediateAccountId,
            //                    DivisionalAccountId = _AcTypeList.Key.SourceAccountId,
            //                    AccountHead = _AcTypeList.Key.AccountHead,
            //                    FinancialYearCode = model.FinancialYearCode,
            //                    SecondLastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(slb => slb.SecondLastYearBudget ?? 0).Sum(),
            //                    SecondLastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(slr => slr.SecondLastYearReceipt ?? 0).Sum(),
            //                    SecondLastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(sle => sle.SecondLastYearExpense ?? 0).Sum(),
            //                    LastYearBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(lb => lb.LastYearBudget ?? 0).Sum(),
            //                    LastYearReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(lr => lr.LastYearReceipt ?? 0).Sum(),
            //                    LastYearExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(le => le.LastYearExpense ?? 0).Sum(),
            //                    LastYearActualExpense = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(lae => lae.LastYearActualExpense ?? 0).Sum(),
            //                    LastYearActualReceipt = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(lar => lar.LastYearActualReceipt ?? 0).Sum(),
            //                    CurrentYearProposedBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Where(a => a.FinancialYearCode == model.FinancialYearCode && a.DivisionalAccountId == _AcTypeList.Key.SourceAccountId).Select(cpb => cpb.CurrentYearProposedBudget ?? 0).Sum(),
            //                });
            //    return list?.ToDataSourceResult(request);
            //}
            //else
            //{
            //    var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>()
            //                where budget.FinancialYearCode == model.FinancialYearCode && (model.AccountTypeId == null || budget.AccountTypeId == model.AccountTypeId)
            //                select new BudgetMasterVM
            //                {
            //                    Id = budget.Id,
            //                    FinancialYearCode = budget.FinancialYearCode,
            //                    AccountTypeId = budget.AccountTypeId,
            //                    AccountType = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountTypeMst>().FirstOrDefault(c => c.AccountTypeId == budget.AccountTypeId).AccountType,
            //                    AccountCategoryId = budget.AccountHeadId,
            //                    AccountHeadId = budget.AccountHeadId,
            //                    AccountCategoryDescription = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(c => c.AccountHeadId == budget.AccountHeadId).AccountHead,
            //                    AccountHead = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(c => c.AccountHeadId == budget.AccountHeadId).AccountHead,
            //                    PrimaryAccountId = budget.PrimaryAccountId,
            //                    PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(c => c.AccountHeadId == budget.PrimaryAccountId).AccountHead,
            //                    IntermediateAccountId = budget.IntermediateAccountId,
            //                    IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(c => c.AccountHeadId == budget.IntermediateAccountId).AccountHead,
            //                    DivisionalAccountId = budget.PrimaryAccountId,
            //                    DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(c => c.AccountHeadId == budget.DivisionalAccountId).AccountHead,
            //                    SourceAccountId = budget.IntermediateAccountId,
            //                    SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(c => c.AccountHeadId == budget.SourceAccountId).AccountHead,
            //                    Description = budget.Description,
            //                    AccountCode = budget.AccountCode,
            //                    WorkCode = budget.WorkCode,
            //                    LedgerId = budget.LedgerId,
            //                    SecondLastYearBudget = budget.SecondLastYearBudget,
            //                    SecondLastYearReceipt = budget.SecondLastYearReceipt,
            //                    SecondLastYearExpense = budget.SecondLastYearExpense,
            //                    LastYearBudget = budget.LastYearBudget,
            //                    LastYearReceipt = budget.LastYearReceipt,
            //                    LastYearExpense = budget.LastYearExpense,
            //                    LastYearActualExpense = budget.LastYearActualExpense,
            //                    LastYearActualReceipt = budget.LastYearActualReceipt,
            //                    CurrentYearProposedBudget = budget.CurrentYearProposedBudget
            //                });
            //    return list?.ToDataSourceResult(request);
            //}
            //return null;
        }

        public BudgetMasterVM SaveBudgetMasterData(BudgetMasterVM budget)
        {
            if(budget.ActionType == "UPDATE")
            {
                var _ExBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().FirstOrDefault(b => b.Id == budget.Id);
                if(_ExBudget != null)
                {
                    _ExBudget.BudgetId = budget.BudgetId;
                    _ExBudget.BudgetTypeId = budget.BudgetTypeId;
                    _ExBudget.FinancialYear = budget.FinancialYear;
                    _ExBudget.DepartmentId = budget.DepartmentId;
                    _ExBudget.DivisionId = budget.DivisionId;
                    _ExBudget.WorkCodeId = budget.WorkCodeId;
                    _ExBudget.WorkCode = budget.WorkCode;
                    _ExBudget.AccountCode = budget.AccountCode;
                    _ExBudget.AccountLedgerId = budget.AccountLedgerId;
                    _ExBudget.LedgerId = budget.LedgerId;
                    _ExBudget.SecondLastYearProposed = budget.SecondLastYearProposed;
                    _ExBudget.SecondLastYearRevised = budget.SecondLastYearRevised;
                    _ExBudget.SecondLastYearExpense = budget.SecondLastYearExpense;
                    _ExBudget.LastYearProposed = budget.LastYearProposed;
                    _ExBudget.LastYearRevised = budget.LastYearRevised;
                    _ExBudget.LastYearExpense = budget.LastYearExpense;
                    _ExBudget.CurrentYearProposed = budget.CurrentYearProposed;
                    _ExBudget.CurrentYearRevised = budget.CurrentYearRevised;
                    _ExBudget.CurrentYearExpense = budget.CurrentYearExpense;
                    _ExBudget.NextYearProposed = budget.NextYearProposed;
                    _ExBudget.StatusId = budget.StatusId;
                    _ExBudget.Description = budget.Description;
                    _ExBudget.IsActive = true;
                    _ExBudget.ModifiedDate = DateTime.Now;
                    _fMSUnitOfWork.Save();
                    budget.ReturnTypeId = ReturnType.Success;
                    budget.ReturnType = "SUCCESS";
                }
            }
            else
            {
                var bm = new BudgetMaster
                {
                    Id = budget.Id,
                    BudgetId = budget.BudgetId,
                    FinancialYear = budget.FinancialYear,
                    DepartmentId = budget.DepartmentId,
                    DivisionId = budget.DivisionId,
                    BudgetTypeId = budget.BudgetTypeId,
                    WorkCodeId = budget.WorkCodeId,
                    WorkCode = budget.WorkCode,
                    AccountCode = budget.AccountCode,
                    AccountLedgerId = budget.AccountLedgerId,
                    LedgerId = budget.LedgerId,
                    SecondLastYearProposed = budget.SecondLastYearProposed,
                    SecondLastYearRevised = budget.SecondLastYearRevised,
                    SecondLastYearExpense = budget.SecondLastYearExpense,
                    LastYearProposed = budget.LastYearProposed,
                    LastYearRevised = budget.LastYearRevised,
                    LastYearExpense = budget.LastYearExpense,
                    CurrentYearProposed = budget.CurrentYearProposed,
                    CurrentYearRevised = budget.CurrentYearRevised,
                    CurrentYearExpense = budget.CurrentYearExpense,
                    NextYearProposed = budget.NextYearProposed,
                    IsActive = true,
                    StatusId = budget.StatusId,
                    Description = budget.Description,
                    CreatedDate = DateTime.Now
                };
                _fMSUnitOfWork.DbEntityContext.Set<BudgetMaster>().Add(bm);
                _fMSUnitOfWork.Save();
                budget.ReturnTypeId = ReturnType.Success;
                budget.ReturnType = "SUCCESS";
                
            }
            return budget;
        }

        public DataSourceResult GetBudgetAccountTypeAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountTypeMst>()
                        select new BudgetAccountDetailsVM
                        {
                            Id= atype.Id,
                            AccountTypeId = atype.AccountTypeId,
                            AccountType = atype.AccountType,
                            AccountDescription = atype.AccountDescription,
                            AccountCode = atype.AccountCode,
                            LedgerCode = atype.LedgerCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.AccountTypeRefId == model.AccountTypeRefId && atype.PrimaryAccountId == null
                        //&& (model.AccountHeadId == null || atype.AccountHeadId == model.AccountHeadId)
                        //&& (model.PrimaryAccountId == null || atype.PrimaryAccountId == model.PrimaryAccountId)
                        //&& (model.IntermediateAccountId == null || atype.IntermediateAccountId == model.IntermediateAccountId)
                        //&& (model.DivisionalAccountId == null || atype.DivisionalAccountId == model.DivisionalAccountId)
                        //&& (model.SourceAccountId == null || atype.SourceAccountId == model.SourceAccountId)
                        select new BudgetAccountDetailsVM
                       {
                           Id = atype.Id,
                           AccountId = atype.Id,
                           AccountTypeRefId = atype.AccountTypeRefId,
                           AccountHead = atype.AccountHead,
                           AccountHeadId = atype.AccountHeadId,
                           PrimaryAccountId = atype.PrimaryAccountId,
                           PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p=>p.Id==atype.PrimaryAccountId).AccountHead,
                           IntermediateAccountId = atype.IntermediateAccountId,
                           IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                           DivisionalAccountId = atype.DivisionalAccountId,
                           DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                           SourceAccountId = atype.SourceAccountId,
                           SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                           LogicalDigit = atype.LogicalDigit,
                           AccountLedgerCode = atype.AccountLedgerCode,
                           Description = atype.Description
                       });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBudgetAccountHeadAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.AccountTypeRefId == model.AccountTypeRefId && atype.PrimaryAccountId == null
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            //PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            //IntermediateAccountId = atype.IntermediateAccountId,
                            //IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            //DivisionalAccountId = atype.DivisionalAccountId,
                            //DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            //SourceAccountId = atype.SourceAccountId,
                            //SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPrimaryBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.AccountTypeRefId == model.AccountTypeRefId 
                        && atype.PrimaryAccountId == model.AccountHeadId && atype.IntermediateAccountId == null
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            //PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            //IntermediateAccountId = atype.IntermediateAccountId,
                            //IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            //DivisionalAccountId = atype.DivisionalAccountId,
                            //DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            //SourceAccountId = atype.SourceAccountId,
                            //SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetIntermediateBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.AccountTypeRefId == model.AccountTypeRefId
                        && atype.PrimaryAccountId == model.AccountHeadId 
                        && atype.IntermediateAccountId == model.PrimaryAccountId 
                        && atype.DivisionalAccountId == null
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            IntermediateAccountId = atype.IntermediateAccountId,
                            //IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            //DivisionalAccountId = atype.DivisionalAccountId,
                            //DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            //SourceAccountId = atype.SourceAccountId,
                            //SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionalBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.AccountTypeRefId == model.AccountTypeRefId
                        && atype.PrimaryAccountId == model.AccountHeadId 
                        && atype.IntermediateAccountId == model.PrimaryAccountId 
                        && atype.DivisionalAccountId == model.IntermediateAccountId
                        && atype.SourceAccountId == null
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            IntermediateAccountId = atype.IntermediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            DivisionalAccountId = atype.DivisionalAccountId,
                            //DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            //SourceAccountId = atype.SourceAccountId,
                            //SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetSourceBudgetAccountAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.AccountTypeRefId == model.AccountTypeRefId
                        //&& atype.AccountHeadId == model.AccountHeadId
                        && atype.PrimaryAccountId == model.AccountHeadId
                        && atype.IntermediateAccountId == model.PrimaryAccountId
                        && atype.DivisionalAccountId == model.IntermediateAccountId
                        && atype.SourceAccountId == model.DivisionalAccountId
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            IntermediateAccountId = atype.IntermediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            DivisionalAccountId = atype.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            SourceAccountId = atype.SourceAccountId,
                            //SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public BudgetAccountDetailsVM SaveBudgetAccountDetails(BudgetAccountDetailsVM model)
        {
            if(model.ActionType == "UPDATE")
            {
                var _AccountHeadId = model.ActionAccountId == 1 ? model.AccountHeadId : (model.ActionAccountId == 2 ? model.PrimaryAccountId : (model.ActionAccountId == 3 ? model.IntermediateAccountId : (model.ActionAccountId == 4 ? model.DivisionalAccountId : (model.ActionAccountId == 5 ? model.SourceAccountId : 0))));
                var _ExAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().Where(c => c.AccountHeadId == _AccountHeadId).FirstOrDefault();
                if(_ExAccount != null)
                {
                    _ExAccount.AccountHead = model.AccountHead;
                    _ExAccount.LogicalDigit = model.LogicalDigit;
                    _ExAccount.Description = model.Description;

                    _fMSUnitOfWork.Save();
                    model.ReturnTypeId = ReturnType.Saved;
                    model.ReturnType = "SUCCESS";
                    model.Message = "Account Detail Saved Successfully.";
                }
                else
                {
                    model.ReturnTypeId = ReturnType.NotExist;
                    model.ReturnType = "NOTEXIST";
                    model.Message = "This Account Detail doesn't exist.";
                }
            }
            else
            {
                var exdata = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().Where(c => c.AccountHead.Trim() == model.AccountHead.Trim() && c.AccountTypeRefId == model.AccountTypeRefId).ToList();
                if (exdata == null || exdata.Count == 0)
                {
                    var data = new BudgetAccountDetail();
                    data.AccountTypeRefId = model.AccountTypeRefId;
                    data.AccountHead = model.AccountHead;
                    data.AccountHeadId = model.AccountHeadId;
                    data.PrimaryAccountId = model.AccountHeadId;
                    data.IntermediateAccountId = model.PrimaryAccountId;
                    data.DivisionalAccountId = model.IntermediateAccountId;
                    data.SourceAccountId = model.DivisionalAccountId;
                    //data.LogicalDigit = model.LogicalDigit;
                    //data.AccountLedgerCode = model.AccountLedgerCode;
                    data.Description = model.Description;

                    var codeData = GetLogicalDigitAndAccountLedgerCode(model);
                    data.LogicalDigit = codeData.LogicalDigit;
                    data.AccountLedgerCode = codeData.AccountLedgerCode;

                    _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().Add(data);
                    _fMSUnitOfWork.Save();

                    data.AccountHeadId = data.Id;
                    _fMSUnitOfWork.Save();

                    model.ReturnTypeId = ReturnType.Saved;
                    model.ReturnType = "SUCCESS";
                    model.Message = "Account Detail Saved Successfully.";
                }
                else
                {
                    model.ReturnTypeId = ReturnType.Exist;
                    model.ReturnType = "DUPLICATE";
                    model.Message = "Account Detail Allready Exist.";
                }
            }
            
            return model;
        }
        private BudgetAccountDetailsVM GetLogicalDigitAndAccountLedgerCode(BudgetAccountDetailsVM model)
        {
            var exAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().Where(c => c.AccountTypeRefId == model.AccountTypeRefId).ToList();
            var _AccountType = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountTypeMst>().FirstOrDefault(c => c.AccountTypeId == model.AccountTypeRefId);
            string logicalDigit = string.Empty;
            string accountLedgerCode = _AccountType.AccountCode;
            string accountCode = "100";
            int length = _AccountType.AccountCode.Length;
            char[] accountCodeChar = _AccountType.AccountCode.ToCharArray();
            if (model.ActionAccountId == 1)//for account head
            {
                if(exAccount != null && exAccount.Count > 0)
                {
                    var logdigit = exAccount.Where(c=>c.AccountHeadId != null && c.PrimaryAccountId == null).OrderByDescending(o => o.Id).FirstOrDefault().LogicalDigit;
                    logicalDigit = Convert.ToString((Convert.ToInt32(logdigit, CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);
                    logicalDigit = logicalDigit.Length < 3 ? logicalDigit.PadLeft(3, '0') : logicalDigit;
                    //logicalDigit = logdigit.Substring(0, 1) + Convert.ToString((Convert.ToInt32(logdigit.Substring(1), CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);
                }
                else
                {
                    logicalDigit = "001";
                }
                var newCode = accountCodeChar[0] + logicalDigit;
                accountCode = newCode.PadRight(length, '0');
            }
            else if (model.ActionAccountId == 2)//for primary account
            {
                if (exAccount != null && exAccount.Count > 0)
                {
                    //var logdigit = exAccount.Where(c => c.PrimaryAccountId != null && c.IntermediateAccountId == null).OrderByDescending(o => o.Id).FirstOrDefault().LogicalDigit;
                    //logicalDigit = Convert.ToString((Convert.ToInt32(logdigit, CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);
                    //logicalDigit = logicalDigit.Length < 3 ? logicalDigit.PadLeft(3, '0') : logicalDigit;
                    //logicalDigit = logdigit.Substring(0,1) + Convert.ToString((Convert.ToInt32(logdigit.Substring(1), CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);

                    //var pa = exAccount.FirstOrDefault(c => c.PrimaryAccountId == model.AccountHeadId);
                    var pa = exAccount.Where(c => c.PrimaryAccountId == model.AccountHeadId).OrderByDescending(o => o.Id).FirstOrDefault();
                    var npa = exAccount.FirstOrDefault(c => c.AccountHeadId == model.AccountHeadId);
                    if (pa != null)
                    {
                        var logdigit = pa.LogicalDigit;
                        logicalDigit = Convert.ToString((Convert.ToInt32(logdigit, CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);
                        logicalDigit = logicalDigit.Length < 3 ? logicalDigit.PadLeft(3, '0') : logicalDigit;
                        var newCode = pa.AccountLedgerCode.Substring(0, 4) + logicalDigit;
                        accountCode = newCode.PadRight(length, '0');
                    }
                    else
                    {
                        //var npa = exAccount.FirstOrDefault(c => c.AccountHeadId == model.AccountHeadId);
                        logicalDigit = "001";
                        var newCode = npa.AccountLedgerCode.Substring(0, 4) + logicalDigit;
                        accountCode = newCode.PadRight(length, '0');
                    }
                }
                else
                {
                    logicalDigit = "001";
                }
                //var newCode = accountCodeChar[0] + logicalDigit;
                //var newCode = accountLedgerCode.Substring(0,4) + logicalDigit;
                //accountCode = newCode.PadRight(length, '0');
            }
            else if (model.ActionAccountId == 3)//for intermediate account
            {
                if (exAccount != null && exAccount.Count > 0)
                {
                    var pa = exAccount.Where(c => c.IntermediateAccountId == model.PrimaryAccountId).OrderByDescending(o => o.Id).FirstOrDefault();
                    if (pa != null)
                    {
                        var logdigit = pa.LogicalDigit;
                        logicalDigit = Convert.ToString((Convert.ToInt32(logdigit, CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);
                        logicalDigit = logicalDigit.Length < 3 ? logicalDigit.PadLeft(3, '0') : logicalDigit;
                        var newCode = pa.AccountLedgerCode.Substring(0, 7) + logicalDigit;
                        accountCode = newCode.PadRight(10, '0');
                    }
                    else
                    {
                        var npa = exAccount.FirstOrDefault(c => c.AccountHeadId == model.PrimaryAccountId);
                        logicalDigit = "001";
                        var newCode = npa.AccountLedgerCode.Substring(0, 7) + logicalDigit;
                        accountCode = newCode.PadRight(10, '0');
                    }
                }
                else
                {
                    logicalDigit = "001";
                }
            }
            else if (model.ActionAccountId == 4)//Divisional account
            {
                if (exAccount != null && exAccount.Count > 0)
                {
                    var pa = exAccount.Where(c => c.DivisionalAccountId == model.IntermediateAccountId).OrderByDescending(o => o.Id).FirstOrDefault();
                    if (pa != null)
                    {
                        var logdigit = pa.LogicalDigit;
                        logicalDigit = Convert.ToString((Convert.ToInt32(logdigit, CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);
                        logicalDigit = logicalDigit.Length < 3 ? logicalDigit.PadLeft(2, '0') : logicalDigit;
                        var newCode = pa.AccountLedgerCode.Substring(0, 10) + logicalDigit;
                        accountCode = newCode.PadRight(12, '0');
                    }
                    else
                    {
                        logicalDigit = "01";
                        var npa = exAccount.FirstOrDefault(c => c.AccountHeadId == model.IntermediateAccountId);
                        npa.AccountLedgerCode = npa.AccountLedgerCode.Length < 10 ? npa.AccountLedgerCode.PadRight(10, '0') : npa.AccountLedgerCode;
                        var newCode = npa.AccountLedgerCode.Substring(0, 10) + logicalDigit;
                        accountCode = newCode.PadRight(12, '0');
                    }
                }
                else
                {
                    logicalDigit = "01";
                }
            }
            else if (model.ActionAccountId == 5)//source account
            {
                if (exAccount != null && exAccount.Count > 0)
                {
                    var pa = exAccount.Where(c => c.SourceAccountId == model.DivisionalAccountId).OrderByDescending(o => o.Id).FirstOrDefault();
                    if (pa != null)
                    {
                        var logdigit = pa.LogicalDigit;
                        logicalDigit = Convert.ToString((Convert.ToInt32(logdigit, CultureInfo.CurrentCulture) + 1), CultureInfo.CurrentCulture);
                        logicalDigit = logicalDigit.Length < 3 ? logicalDigit.PadLeft(2, '0') : logicalDigit;
                        var newCode = pa.AccountLedgerCode.Substring(0, 12) + logicalDigit;
                        accountCode = newCode.PadRight(14, '0');
                    }
                    else
                    {
                        logicalDigit = "01";
                        var npa = exAccount.FirstOrDefault(c => c.AccountHeadId == model.DivisionalAccountId);
                        npa.AccountLedgerCode = npa.AccountLedgerCode.Length < 12 ? npa.AccountLedgerCode.PadRight(12, '0') : npa.AccountLedgerCode;
                        var newCode = npa.AccountLedgerCode.Substring(0, 12) + logicalDigit;
                        accountCode = newCode.PadRight(14, '0');
                    }
                }
                else
                {
                    logicalDigit = "01";
                }
            }
            model.LogicalDigit = logicalDigit;
            model.AccountLedgerCode = accountCode;
            return model;
        }
        public DataSourceResult GetPrimaryBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.PrimaryAccountId == model.AccountHeadId && atype.IntermediateAccountId == null //&& atype.DivisionalAccountId == null
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            IntermediateAccountId = atype.IntermediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            DivisionalAccountId = atype.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            SourceAccountId = atype.SourceAccountId,
                            SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetIntermediateBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.IntermediateAccountId == model.PrimaryAccountId && atype.DivisionalAccountId == null
                        //&& atype.IntermediateAccountId == model.IntermediateAccountId
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            IntermediateAccountId = atype.IntermediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            DivisionalAccountId = atype.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            SourceAccountId = atype.SourceAccountId,
                            SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionalBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.DivisionalAccountId == model.IntermediateAccountId && atype.SourceAccountId == null
                        //&& (model.DivisionalAccountId == null || atype.DivisionalAccountId == model.DivisionalAccountId)
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            IntermediateAccountId = atype.IntermediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            DivisionalAccountId = atype.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            SourceAccountId = atype.SourceAccountId,
                            SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetSourceBudgetAccountDetailsAsDataSource(DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            var list = (from atype in _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>()
                        where atype.SourceAccountId == model.DivisionalAccountId
                        //&& (model.SourceAccountId == null || atype.SourceAccountId == model.SourceAccountId)
                        select new BudgetAccountDetailsVM
                        {
                            Id = atype.Id,
                            AccountId = atype.Id,
                            AccountTypeRefId = atype.AccountTypeRefId,
                            AccountHead = atype.AccountHead,
                            AccountHeadId = atype.AccountHeadId,
                            PrimaryAccountId = atype.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.PrimaryAccountId).AccountHead,
                            IntermediateAccountId = atype.IntermediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.IntermediateAccountId).AccountHead,
                            DivisionalAccountId = atype.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.DivisionalAccountId).AccountHead,
                            SourceAccountId = atype.SourceAccountId,
                            SourceAccount = _fMSUnitOfWork.DbEntityContext.Set<BudgetAccountDetail>().FirstOrDefault(p => p.Id == atype.SourceAccountId).AccountHead,
                            LogicalDigit = atype.LogicalDigit,
                            AccountLedgerCode = atype.AccountLedgerCode,
                            Description = atype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public BudgetSummaryViewModel SaveBudgetSummaryDetail(BudgetSummaryViewModel model)
        {
            var budget = _fMSUnitOfWork._context.Set<BudgetSummary>().Where(b => b.DepartmentId == model.DepartmentId && b.DivisionId == model.DivisionId && b.FinancialYear == model.FinancialYear).FirstOrDefault();
            if (budget != null)
            {
                //budget.FinancialYearCode = model.FinancialYearCode;
                budget.DepartmentId = model.DepartmentId;
                budget.DivisionId = model.DivisionId;
                budget.Division = model.Division;
                budget.ProposedAmount = model.BudgetType == "Proposed" ? model.ProposedAmount : budget.ProposedAmount;
                budget.RevisedAmount = model.BudgetType == "Revised" ? model.RevisedAmount : budget.RevisedAmount;
                budget.INRRef = model.AmountRef;
                budget.IsActive = true;
                budget.ModifiedDate = DateTime.Now;
                budget.ModifiedBy = _LoginUser.UserID;

                _fMSUnitOfWork._context.SaveChanges();

                model.ReturnTypeId = 1;
            }
            else
            {
                var bs = new BudgetSummary
                {
                    FinancialYear = model.FinancialYear,
                    DepartmentId = model.DepartmentId,
                    DivisionId = model.DivisionId,
                    Division = model.Division,
                    ProposedAmount = model.ProposedAmount,
                    RevisedAmount = model.RevisedAmount,
                    INRRef = model.AmountRef,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = _LoginUser.UserID
                };

                _fMSUnitOfWork.DbSetRepository<BudgetSummary>().Add(bs);
                _fMSUnitOfWork._context.SaveChanges();
                model.ReturnTypeId = 1;
            }
            return model;
        }

        public DataSourceResult GetProjectTypeListAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            //var list = (from project in _fMSUnitOfWork.DbEntityContext.Set<MasterDataConfig_PMS>()
            //            where project.config_MasterDataTypeName=="ProjectType"
            //            select new ProjectViewModel
            //            {
            //                Id = project.config_Id,
            //                ProjectTypeId = project.config_Id,
            //                ProjectName = project.config_MasterDataValue,
            //                ProjectType = project.config_MasterDataTypeName
            //            });
            //return list?.ToDataSourceResult(request);

            var list = (from project in _fMSUnitOfWork.DbEntityContext.Set<PMSConfiguration>()
                        where project.ConfigType.ToUpper() == "PROJECTTYPE"
                        select new ProjectViewModel
                        {
                            Id = project.ConfigId.Value,
                            ProjectTypeId = project.ConfigId,
                            ProjectName = project.ConfigValue,
                            ProjectType = project.ConfigValue
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetProjectCodeDetailListAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            //var list = (from project in _fMSUnitOfWork.DbEntityContext.Set<ProjectInfo>()
            //            where project.pro_status == 1 
            //            && (model.DepartmentId == null || project.pro_Category == model.DepartmentId)
            //            && (model.DivisionId == null || project.CircleCodeUID == model.DivisionId)
            //            && (model.ProjectTypeId == null || project.pro_Type == model.ProjectTypeId)
            //            && (model.WorkCodeId == null || project.WorkCodeId == model.WorkCodeId)
            //            select new ProjectViewModel
            //            {
            //                Id = project.pro_ProjectId,
            //                ProjectId = project.pro_ProjectId,
            //                ProjectName = project.pro_Name,
            //                DepartmentId = project.pro_Category,
            //                ProjectTypeId = project.pro_Type,
            //                DivisionId = project.CircleCodeUID,
            //                WorkCodeId = project.WorkCodeId,
            //                WorkCode = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w=>w.WorkId==project.WorkCodeId).WorkCodeId
            //            });
            var list = (from project in _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>()
                        where project.IsActive == 1
                        && (model.DepartmentId == null || project.DepartmentId == model.DepartmentId)
                        && (model.DivisionId == null || project.DivisionId == model.DivisionId)
                        && (model.ProjectTypeId == null || project.ProjectTypeId == model.ProjectTypeId)
                        && (model.WorkCodeId == null || project.WorkCodeId == model.WorkCodeId)
                        select new ProjectViewModel
                        {
                            Id = project.Id,
                            ProjectId = project.ProjectId,
                            ProjectName = project.ProjectName,
                            ContractBondNo = project.ContractBondNo,
                            DepartmentId = project.DepartmentId,
                            ProjectTypeId = project.ProjectTypeId,
                            DivisionId = project.DivisionId,
                            WorkCodeId = project.WorkCodeId,
                            WorkCode = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == project.WorkCodeId).WorkCodeId
                        });
            return list?.ToDataSourceResult(request);
        }

        public ResponseViewModel SaveBudgetAllocationDetail(List<BudgetAllocationDetailVM> list)
        {
            var _response = new ResponseViewModel();
            if (list != null && list.Count > 0)
            {
                var _budgetList = new List<BudgetAllocationDetail>();
                foreach(var model in list)
                {
                    if (model.WorkCodeId != null && model.WorkCodeId > 0 && !string.IsNullOrEmpty(model.FinancialYear))
                    {
                        var _ExBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().Where(b => b.BudgetId == model.BudgetId && b.WorkCodeId == model.WorkCodeId && b.IsActive == true).FirstOrDefault();

                        if(_ExBudget != null)
                        {
                            _ExBudget.BudgetAmount = model.BudgetAmount;
                            _ExBudget.ModifiedBy = _LoginUser.UserID;
                            _ExBudget.ModifiedOn = DateTime.Now;
                        }
                        else
                        {
                            var budget = new BudgetAllocationDetail
                            {
                                BudgetId = model.BudgetId,
                                FinancialYear = model.FinancialYear,
                                DepartmentId = model.DepartmentId,
                                DivisionId = model.DivisionId,
                                WorkCodeId = model.WorkCodeId,
                                BudgetTypeId = model.BudgetTypeId,
                                ProposedAmount = model.BudgetAmount,
                                ApprovedAmount = model.BudgetAmount,
                                BudgetAmount = model.BudgetAmount,
                                RevisedAmount = model.BudgetAmount,
                                CutoffAmount = model.BudgetAmount,
                                IsActive = true,
                                StatusId = 1,
                                ApproverId = model.ApproverId,
                                ApprovalLevelId = model.ApprovalLevelId,
                                CreatedOn = DateTime.Now,
                                CreatedBy = _LoginUser.UserID,
                                Remarks = model.Remarks
                            };
                            _budgetList.Add(budget);
                        }
                    }
                    
                }
                if (_budgetList.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().AddRange(_budgetList);
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                _response.Status = "SUCCESS";
                _response.Message = "Data saved successfully.";

                int flag = SavePrimaryAllocationBudgetDetail(list);
            }
            
            return _response;
        }

        private int SavePrimaryAllocationBudgetDetail(List<BudgetAllocationDetailVM> list)
        {
            int _responseId = 0;
            if (list != null && list.Count > 0)
            {
                var _budgetList = new List<PrimaryBudgetAllocationDetail>();
                foreach (var model in list)
                {
                    if (model.WorkCodeId != null && model.WorkCodeId > 0 && !string.IsNullOrEmpty(model.FinancialYear))
                    {
                        var _ExBudget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>().Where(b => b.PrimaryBudgetId == model.BudgetId && b.WorkCodeId == model.WorkCodeId && b.IsActive == true).FirstOrDefault();

                        if (_ExBudget != null)
                        {
                            _ExBudget.BudgetAmount = model.BudgetAmount;
                            _ExBudget.ModifiedBy = _LoginUser.UserID;
                            _ExBudget.ModifiedOn = DateTime.Now;
                        }
                        else
                        {
                            var budget = new PrimaryBudgetAllocationDetail
                            {
                                PrimaryBudgetId = model.BudgetId,
                                FinancialYear = model.FinancialYear,
                                DepartmentId = model.DepartmentId,
                                WorkCircleId = model.DivisionId,
                                WorkCodeId = model.WorkCodeId,
                                TypeId = model.BudgetTypeId,
                                ProposedBudget = model.BudgetAmount,
                                BudgetAmount = model.BudgetAmount,
                                RevisedBudget = model.BudgetAmount,
                                CutOffBudget = model.BudgetAmount,
                                IsActive = true,
                                CreatedOn = DateTime.Now,
                                CreatedBy = _LoginUser.UserID,
                                Remarks = model.Remarks
                            };
                            _budgetList.Add(budget);
                        }
                    }

                }
                if (_budgetList.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>().AddRange(_budgetList);
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                _responseId = 1;
            }
            return _responseId;
        }

        public DataSourceResult ReadAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM model)
        {
            return _fMSUnitOfWork.BudgetRepository.ReadAllocatedBudgetAsDataSource(request, model);
        }

        public DataSourceResult GetBudgetAllocatedWorkCodeListAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>()
                        join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
                        where budget.IsActive == true 
                        && (model.BudgetId == null || budget.BudgetId == model.BudgetId)
                        && (model.FinancialYear == null || budget.FinancialYear == model.FinancialYear)
                        && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                        && (model.DepartmentId == null || wcode.DepartmentId == model.DepartmentId)
                        select new BudgetMasterVM
                        {
                            Id = wcode.WorkId,
                            WorkCode = wcode.WorkCodeId,
                            DepartmentId = wcode.DepartmentId,
                            WorkCodeDescription = wcode.WorkCodeDescription,
                            AccountCode = wcode.WorkAccountCode,
                            LedgerId = wcode.LedgerId,
                            DivisionId = wcode.WorkDepartmentId,
                            FinancialYearId = model.FinancialYearId,
                            BudgetId = budget.BudgetId,
                            FinancialYear = budget.FinancialYear
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetTransferedBudgetAsDataSource(DataSourceRequest request, BudgetTransferViewModel model)
        {
            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetTransferMst>()
                        where budget.IsActive == true && budget.FinancialYearCode.Trim() == model.FinancialYearCode.Trim()
                        && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                        && (model.WorkCodeId == null || budget.WorkCodeId == model.WorkCodeId)
                        && (model.ReferenceNo == null || budget.ReferenceNo == model.ReferenceNo)
                        && (model.ApprovalDate == null || budget.ApprovalDate==model.ApprovalDate)
                        select new BudgetTransferViewModel
                        {
                            Id = budget.Id,
                            DivisionId = budget.DivisionId,
                            FinancialYearCode = budget.FinancialYearCode,
                            WorkCodeId = budget.WorkCodeId,
                            WorkCodeName = budget.WorkCode.WorkCodeId,
                            WorkCodeDescription = budget.WorkCode.WorkCodeDescription,
                            BudgetAmount = budget.BudgetAmount,
                            BalanceAmount = budget.BalanceAmount,
                            DebitAmount = budget.DebitAmount,
                            CreditAmount = budget.CreditAmount,
                            TransferDate = budget.TransferDate,
                            Narration = budget.Narration,
                            StatusId = budget.StatusId,
                            IsActive = budget.IsActive,
                            RequestorId = budget.RequestorId,
                            RequestDate = budget.RequestDate,
                            RequestorNotes = budget.RequestorNotes,
                            ApproverId = budget.ApproverId,
                            ApprovalDate = budget.ApprovalDate,
                            ApproverNotes = budget.ApproverNotes,
                            VoucherNumber = budget.VoucherNumber,
                            ReferenceNo = budget.ReferenceNo,
                            RevisedBudget = budget.RevisedBudget
                        });
            return list?.ToDataSourceResult(request);
        }
        
        public VUWorkCodeBudgetBalanceVM GetWorkCodeBudgetInformationById(int workcodeId)
        {
            //string spQuery = "[FMS].[Sp_GetWorkCodeWiseBudgetBalance] {0}"; // Work Code
            //var data = _fMSUnitOfWork.SpGetWorkCodeWiseBudgetBalanceResultRepository.ExecuteQuery(spQuery, parameters);
            //var budgetBalance = mapper.Map<List<BudgetTransferViewModel>>(data);
            //return budgetBalance.FirstOrDefault();
            var _budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(c => c.WorkCodeId == workcodeId);
            var data = mapper.Map<VUWorkCodeBudgetBalanceVM>(_budget);
            return data;
        }

        public DataSourceResult GetBudgetAllocationDetailsAsDataSource(DataSourceRequest request, BudgetMasterViewModel model)
        {
            if (string.IsNullOrEmpty(model.FinancialYearCode))
            {
                model.FinancialYearCode = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsActive == true).FYYearCode;
            }

            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>()
                        join wrcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wrcode.WorkId
                        join btype in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>() on budget.BudgetTypeId equals btype.BudgetTypeId
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                        join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on budget.DivisionId equals dvzn.DivisionId
                        where budget.FinancialYear == model.FinancialYearCode
                            && (model.DepartmentId == null || budget.DepartmentId == model.DepartmentId)
                            && (model.BudgetTypeId == null || btype.BudgetTypeId == model.BudgetTypeId)
                            && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                            && (model.BudgetAmount == null || budget.BudgetAmount == model.BudgetAmount)
                            && (model.WorkCodeId == null || wrcode.WorkId == model.WorkCodeId)
                        select new BudgetMasterViewModel
                        {
                            Id = budget.Id,
                            PrimaryBudgetId = budget.BudgetId,
                            DepartmentId = budget.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = budget.DivisionId,
                            Division = dvzn.DivisionName,
                            WorkCode = wrcode.WorkCodeId,
                            BudgetAmount = budget.BudgetAmount,
                            RevisedAmount = budget.RevisedAmount,
                            IsActive = budget.IsActive,
                            BudgetTypeId = budget.BudgetTypeId,
                            BudgetTypeName = btype.BudgetTypeName,
                            LegacyAccountCode = wrcode.LegacyAccountCode,
                            WorkCodeDescription = wrcode.WorkCodeDescription,
                            FinancialYearCode = budget.FinancialYear,
                            BalanceAmount = _fMSUnitOfWork.DbEntityContext.Set<viewWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrcode.WorkId).WorkCodeActualBudgetbalance,
                            LedgerId = wrcode.LedgerId,
                            LedgerName = wrcode.COALedgerDetail.LedgerName,
                            BudgetType = wrcode.COALedgerDetail.COACategoryMaster.AccountCategoryDescription
                        }).OrderByDescending(o => o.Id);

            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetBudgetTypeMasterAsDataSource(DataSourceRequest request, BudgetTypeViewModel model)
        {
            var list = (from type in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>()
                        select new BudgetTypeViewModel
                        {
                            Id = type.Id,
                            BudgetTypeId = type.BudgetTypeId,
                            BudgetTypeName = type.BudgetTypeName,
                            IsActive = type.IsActive,
                            Description = type.Description,
                            ConfigId = type.ConfigId,
                            RefId = type.RefId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM model)
        {
            if (string.IsNullOrEmpty(model.FinancialYear))
            {
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(x => x.Id == model.FinancialYearId).FirstOrDefault();
                model.FinancialYear = _FY.FYYearCode;
            }

            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>()
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                        join dvsn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on budget.DivisionId equals dvsn.DivisionId
                        join wrkcod in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wrkcod.WorkId
                        join fy in _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>() on budget.FinancialYear.Trim() equals fy.FYYearCode.Trim()
                        from bgtype in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().Where(b=>b.BudgetTypeId==budget.BudgetTypeId).DefaultIfEmpty()
                        where budget.IsActive==true 
                            && (model.FinancialYear == null || budget.FinancialYear.Trim() == model.FinancialYear.Trim())
                            //&& (model.BudgetId == null || budget.BudgetId == model.BudgetId)
                            && (model.BudgetTypeId == null || budget.BudgetTypeId == model.BudgetTypeId)
                            && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                            && (model.BudgetAmount == null || budget.BudgetAmount == model.BudgetAmount)
                            && (model.WorkCodeId == null || wrkcod.WorkId == model.WorkCodeId)
                        select new BudgetAllocationDetailVM
                        {
                            Id = budget.Id,
                            BudgetId = budget.BudgetId,
                            DepartmentId = budget.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = budget.DivisionId,
                            Division = dvsn.DivisionName,
                            WorkCode = wrkcod.WorkCodeId,
                            LegacyAccountCode = wrkcod.LegacyAccountCode,
                            WorkCodeDescription = wrkcod.WorkCodeDescription,
                            BudgetType = bgtype != null ? bgtype.BudgetTypeName : "Special Project Work",
                            BudgetTypeId = bgtype != null ? bgtype.BudgetTypeId : 108,
                            FinancialYearId = fy.Id,
                            FinancialYear = budget.FinancialYear,
                            ApprovedAmount = budget.ApprovedAmount,
                            BudgetAmount = budget.BudgetAmount,
                            RevisedAmount = budget.RevisedAmount,
                            CutoffAmount = budget.CutoffAmount,
                            WorkCodeBudget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).RevisedBudget,
                            BudgetBalance = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).BudgetBalance,
                            EstimatedExpense = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).EstimatedBudgetExpense,
                            EstimatedBalance = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).EstimatedBudgetBalance,
                            LedgerId = wrkcod.LedgerId,
                            LedgerName = wrkcod.COALedgerDetail.LedgerName
                        }).OrderByDescending(o => o.Id);

            return list?.ToDataSourceResult(request);
        }

        public BudgetMasterViewModel GetAllocatedBudgetDetailById(BudgetMasterViewModel model)
        {
            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>()
                        join primb in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>() on budget.BudgetId equals primb.Id
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                        join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on budget.DivisionId equals dvzn.DivisionId
                        join wrkcod in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wrkcod.WorkId
                        let btype = _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().FirstOrDefault(x=>x.BudgetTypeId==budget.BudgetTypeId)
                        let wctype = _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().FirstOrDefault(x => x.BudgetTypeId == wrkcod.WorkCodeTypeId)
                        where budget.IsActive == true 
                        && budget.BudgetId == model.PrimaryBudgetId && budget.WorkCodeId == model.WorkCodeId
                        select new BudgetMasterViewModel
                        {
                            Id = budget.Id,
                            PrimaryBudgetId = budget.BudgetId,
                            BudgetId = budget.BudgetId,
                            DepartmentId = budget.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = budget.DivisionId,
                            Division = dvzn.DivisionName,
                            WorkCodeId = wrkcod.WorkId,
                            WorkCode = wrkcod.WorkCodeId,
                            WorkCodeDescription = wrkcod.WorkCodeDescription,
                            LegacyAccountCode = wrkcod.LegacyAccountCode,
                            WorkAccountCode = wrkcod.WorkAccountCode,
                            BudgetAccountCode = wrkcod.WorkAccountCode,
                            ProposedBudget = budget.ProposedAmount,
                            ApprovedBudget = budget.ApprovedAmount,
                            RevisedBudget = budget.RevisedAmount,
                            CutOffBudget = budget.CutoffAmount,
                            BudgetAmount = budget.BudgetAmount,
                            FinancialYearId = primb.FinancialYearId,
                            FinancialYearCode = budget.FinancialYear,
                            BalanceAmount = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).BudgetBalance,
                            EstimatedExpense = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).EstimatedBudgetExpense,
                            EstimatedBalance = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).EstimatedBudgetExpense,
                            LedgerId = wrkcod.LedgerId,
                            LedgerName = wrkcod.COALedgerDetail.LedgerName,
                            BudgetType = btype.BudgetTypeName,
                            BudgetTypeId = budget.BudgetTypeId
                        }).FirstOrDefault();
            if(list == null)
            {
                list = (from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        join div in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on wc.WorkDepartmentId equals div.DivisionId
                        join dpt in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on wc.DepartmentId equals dpt.DepartmentId
                        let wctype = _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().FirstOrDefault(x => x.BudgetTypeId == wc.WorkCodeTypeId)
                        select new BudgetMasterViewModel
                        {
                            PrimaryBudgetId = model.PrimaryBudgetId,
                            BudgetId = model.BudgetId,
                            DivisionId = div.DivisionId,
                            Division = div.DivisionName,
                            DepartmentId = wc.DepartmentId,
                            Department = dpt.DepartmentName,
                            WorkCodeId = model.WorkCodeId,
                            WorkCode = wc.WorkCodeId,
                            WorkCodeDescription = wc.WorkCodeDescription,
                            LedgerId = wc.LedgerId,
                            LedgerName = wc.COALedgerDetail.LedgerName,
                            BudgetTypeId = wc.WorkCodeTypeId,
                            BudgetType = wctype.BudgetTypeName,
                            WorkAccountCode = wc.WorkAccountCode,
                            BudgetAccountCode = wc.WorkAccountCode,
                            LegacyAccountCode = wc.LegacyAccountCode,
                            ProposedBudget = 0,
                            ApprovedBudget = 0,
                            RevisedBudget = 0,
                            CutOffBudget = 0,
                            BudgetAmount = 0,
                            BalanceAmount = 0,
                            EstimatedExpense = 0,
                            EstimatedBalance = 0,
                            FinancialYearId = model.FinancialYearId,
                            FinancialYearCode = model.FinancialYearCode
                        }).FirstOrDefault();
            }
            return list;
        }

        public DataSourceResult GetBudgetBalanceReportAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            object[] parameters = { model.FinancialYear };
            string spQuery = "[FMS].[USP_BudgetBalanceReport] {0}";
            var data = _fMSUnitOfWork.USP_BudgetBalanceReportRepository.ExecuteQuery(spQuery, parameters);
            var _budgetBalanceReport = mapper.Map<List<USPBudgetBalanceReportVM>>(data);

            var list = (from bgt in _budgetBalanceReport
                        where (model.DivisionId == null || bgt.DivisionId == model.DivisionId)
                        select new BudgetMasterVM
                        {
                            FinancialYearId = bgt.FinancialYearId,
                            FinancialYear = bgt.FinancialYearCode,
                            BudgetId = bgt.PrimaryBudgetId,
                            DepartmentId = bgt.DepartmentId,
                            Department = bgt.Department,
                            DivisionId = bgt.DivisionId,
                            Division = bgt.Division,
                            WorkCodeId = bgt.WorkCodeId,
                            WorkCode = bgt.WorkCode,
                            WorkCodeDescription = bgt.WorkCodeDescription,
                            BudgetType = bgt.BudgetType,
                            BudgetTypeId = bgt.BudgetTypeId,
                            AccountType = bgt.DivisionalAccount,
                            WorkCodeProposedBudget = bgt.ProposedBudget,
                            WorkCodeBudgetAmount = bgt.RevisedBudget,
                            WorkCodeExpenseAmount = bgt.BudgetExpense,
                            WorkCodeBalanceAmount = bgt.BudgetBalance
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetTransferedBudgetReferenceNoAsDataSource(DataSourceRequest request, BudgetTransferViewModel model)
        {
            var list = (from exv in _fMSUnitOfWork.DbEntityContext.Set<BudgetTransferMst>()
                        select new
                        {
                            ReferenceNo = exv.ReferenceNo
                        }).GroupBy(g => new { g.ReferenceNo }).Select(b => new DropDownVM
                        {
                            Text = b.Key.ReferenceNo,
                            Value = b.Key.ReferenceNo
                        }).ToList();

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPBudgetBalanceReportAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            object[] parameters = { model.FinancialYear };
            string spQuery = "[FMS].[USP_BudgetBalanceReport] {0}";
            var data = _fMSUnitOfWork.USP_BudgetBalanceReportRepository.ExecuteQuery(spQuery, parameters);
            var _budgetBalanceReport = mapper.Map<List<USPBudgetBalanceReportVM>>(data);

            var list = (from bgt in _budgetBalanceReport
                        where (model.DivisionId == null || bgt.DivisionId == model.DivisionId)
                        select new BudgetMasterVM
                        {
                            FinancialYearId = bgt.FinancialYearId,
                            FinancialYear = bgt.FinancialYearCode,
                            BudgetId = bgt.PrimaryBudgetId,
                            DepartmentId = bgt.DepartmentId,
                            Department = bgt.Department,
                            DivisionId = bgt.DivisionId,
                            Division = bgt.Division,
                            WorkCodeId = bgt.WorkCodeId,
                            WorkCode = bgt.WorkCode,
                            WorkCodeDescription = bgt.WorkCodeDescription,
                            BudgetType = bgt.BudgetType,
                            BudgetTypeId = bgt.BudgetTypeId,
                            //AccountLedgerId = bgt.AccountHeadId,
                            //AccountHead = bgt.AccountHead,
                            WorkCodeProposedBudget = bgt.ProposedBudget,
                            WorkCodeBudgetAmount = bgt.RevisedBudget,
                            WorkCodeExpenseAmount = bgt.BudgetExpense,
                            WorkCodeBalanceAmount = bgt.BudgetBalance,
                            EstimatedBudgetExpense = bgt.EstimatedBudgetExpense,
                            EstimatedBudgetBalance = bgt.EstimatedBudgetBalance
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBudgetEstimationDetailAsDataSource(DataSourceRequest request, BudgetEstimationDetailVM model)
        {
            var list = (from budget in _fMSUnitOfWork.DbEntityContext.Set<BudgetEstimationDetail>()
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                        join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on budget.DivisionId equals dvzn.DivisionId
                        join wrkcod in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wrkcod.WorkId
                        from bgtype in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().Where(b => b.BudgetTypeId == budget.BudgetTypeId).DefaultIfEmpty()
                        where (model.FinancialYear == null || budget.FinancialYear.Trim() == model.FinancialYear.Trim())
                            && (model.DepartmentId == null || budget.DepartmentId == model.DepartmentId)
                            && (model.BudgetTypeId == null || budget.BudgetTypeId == model.BudgetTypeId)
                            && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                            && (model.WorkCodeId == null || wrkcod.WorkId == model.WorkCodeId)
                        select new BudgetEstimationDetailVM
                        {
                            Id = budget.Id,
                            BudgetId = budget.BudgetId,
                            DepartmentId = budget.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = budget.DivisionId,
                            Division = dvzn.DivisionName,
                            WorkCodeId = budget.WorkCodeId,
                            WorkCode = wrkcod.WorkCodeId,
                            WorkCodeDescription = wrkcod.WorkCodeDescription,
                            LyProposedAmount = budget.LyProposedAmount,
                            LyRevisedAmount = budget.LyRevisedAmount,
                            ProposedAmount = budget.ProposedAmount,
                            RevisedAmount = budget.RevisedAmount,
                            ApprovedAmount = budget.ApprovedAmount,
                            IsActive = budget.IsActive,
                            StatusId = budget.StatusId,
                            FinancialYear = budget.FinancialYear,
                            BudgetTypeId = budget.BudgetTypeId,
                            BudgetType = bgtype.BudgetTypeName,
                            ApprovalDate = budget.ApprovalDate,
                            ApprovalLevelId = budget.ApprovalLevelId,
                            ApproverId = budget.ApproverId,
                            Approver = ""
                        }).OrderByDescending(o => o.Id);

            return list?.ToDataSourceResult(request);
        }

        public ResponseViewModel SaveBudgetEstimationDetail(List<BudgetEstimationDetailVM> estimationList)
        {
            var model = new ResponseViewModel();
            if (estimationList != null && estimationList.Count > 0)
            {
                foreach(var estmation in estimationList)
                {
                    var _ExBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetEstimationDetail>().FirstOrDefault(x => x.WorkCodeId == estmation.WorkCodeId && x.FinancialYear == estmation.FinancialYear);
                    if(_ExBudget != null)
                    {
                        _ExBudget.FinancialYear = estmation.FinancialYear;
                        _ExBudget.DepartmentId = estmation.DepartmentId;
                        _ExBudget.DivisionId = estmation.DivisionId;
                        _ExBudget.WorkCodeId = estmation.WorkCodeId;
                        _ExBudget.ProposedAmount = estmation.ProposedAmount;
                        _ExBudget.RevisedAmount = estmation.RevisedAmount;
                        _ExBudget.LyProposedAmount = estmation.LyProposedAmount;
                        _ExBudget.LyRevisedAmount = estmation.LyRevisedAmount;
                        _ExBudget.BudgetTypeId = estmation.BudgetTypeId;
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                    else
                    {
                        var data = new BudgetEstimationDetail
                        {
                            BudgetId=estmation.BudgetId,
                            FinancialYear = estmation.FinancialYear,
                            DepartmentId = estmation.DepartmentId,
                            DivisionId = estmation.DivisionId,
                            WorkCodeId = estmation.WorkCodeId,
                            ProposedAmount = estmation.ProposedAmount,
                            RevisedAmount = estmation.RevisedAmount,
                            LyProposedAmount = estmation.LyProposedAmount,
                            LyRevisedAmount = estmation.LyRevisedAmount,
                            BudgetTypeId = estmation.BudgetTypeId
                        };
                        _fMSUnitOfWork.DbEntityContext.Set<BudgetEstimationDetail>().Add(data);
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                }
                model.StatusId = 1;
                model.Status = "SUCCESS";
                model.Message = "Data saved successfully.";
            }
            else
            {
                model.StatusId = 0;
                model.Message = "";
            }
            return model;
        }

        public ResponseViewModel SaveBudgetAllotment(List<BudgetAllocationDetailVM> list)
        {
            var _returnModel = new ResponseViewModel();
            
            var _BudgetList = new List<BudgetAllocationDetail>();
            foreach(var model in list)
            {
                var _ExBudget = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().Where(b => b.FinancialYear.Trim() == model.FinancialYear.Trim() && b.WorkCodeId == model.WorkCodeId && b.IsActive == true).FirstOrDefault();
                if (_ExBudget == null)
                {
                    var budget = new BudgetAllocationDetail
                    {
                        BudgetId = model.BudgetId,
                        DepartmentId = model.DepartmentId,
                        DivisionId = model.DivisionId,
                        WorkCodeId = model.WorkCodeId,
                        BudgetTypeId = model.BudgetTypeId,
                        ProposedAmount = model.ProposedAmount,
                        ApprovedAmount = model.ApprovedAmount,
                        BudgetAmount = model.BudgetAmount,
                        RevisedAmount = model.RevisedAmount,
                        CutoffAmount = model.CutoffAmount,
                        IsActive = true,
                        StatusId = 1,
                        Remarks = model.Remarks,
                        FinancialYear = model.FinancialYear,
                        ApproverId = _FC_UserId,
                        Description = model.Description,
                        CreatedOn = DateTime.Now,
                        CreatedBy = _LoginUser.UserID
                    };
                    _BudgetList.Add(budget);
                }
                else
                {
                    _ExBudget.ProposedAmount = model.ProposedAmount;
                    _ExBudget.ApprovedAmount = model.ApprovedAmount;
                    _ExBudget.BudgetAmount = model.BudgetAmount;
                    _ExBudget.RevisedAmount = model.RevisedAmount;
                    _ExBudget.CutoffAmount = model.CutoffAmount;
                    _ExBudget.BudgetTypeId = model.BudgetTypeId == null ? _ExBudget.BudgetTypeId : model.BudgetTypeId;
                    _ExBudget.ModifiedBy = _LoginUser.UserID;
                    _ExBudget.ModifiedOn = DateTime.Now;
                    _ExBudget.Remarks = model.Remarks;
                    _ExBudget.Description = model.Description;
                }
            }

            if(_BudgetList.Count > 0)
            {
                _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().AddRange(_BudgetList);
            }
            //_fMSUnitOfWork.Save();
            _fMSUnitOfWork.DbEntityContext.SaveChanges();

            _returnModel.Status = "SUCCESS";

            UpdatePrimaryAllocationBudgetDetail(list);

            return _returnModel;
        }

        private void UpdatePrimaryAllocationBudgetDetail(List<BudgetAllocationDetailVM> list)
        {
            if (list != null && list.Count > 0)
            {
                var _budgetList = new List<PrimaryBudgetAllocationDetail>();
                foreach (var model in list)
                {
                    if (model.WorkCodeId != null && model.WorkCodeId > 0 && !string.IsNullOrEmpty(model.FinancialYear))
                    {
                        var _ExBudget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>().Where(b => b.PrimaryBudgetId == model.BudgetId && b.WorkCodeId == model.WorkCodeId && b.IsActive == true).FirstOrDefault();

                        if (_ExBudget != null)
                        {
                            _ExBudget.TypeId = model.BudgetTypeId;
                            _ExBudget.ProposedBudget = model.ProposedAmount;
                            _ExBudget.BudgetAmount = model.BudgetAmount;
                            _ExBudget.RevisedBudget = model.RevisedAmount;
                            _ExBudget.CutOffBudget = model.CutoffAmount;
                            _ExBudget.Remarks = model.Remarks;
                            _ExBudget.ModifiedBy = _LoginUser.UserID;
                            _ExBudget.ModifiedOn = DateTime.Now;
                        }
                        else
                        {
                            var budget = new PrimaryBudgetAllocationDetail
                            {
                                PrimaryBudgetId = model.BudgetId,
                                FinancialYear = model.FinancialYear,
                                DepartmentId = model.DepartmentId,
                                WorkCircleId = model.DivisionId,
                                WorkCodeId = model.WorkCodeId,
                                TypeId = model.BudgetTypeId,
                                ProposedBudget = model.ProposedAmount,
                                BudgetAmount = model.BudgetAmount,
                                RevisedBudget = model.RevisedAmount,
                                CutOffBudget = model.CutoffAmount,
                                IsActive = true,
                                CreatedOn = DateTime.Now,
                                CreatedBy = _LoginUser.UserID,
                                Remarks = model.Remarks
                            };
                            _budgetList.Add(budget);
                        }
                    }

                }
                if (_budgetList.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>().AddRange(_budgetList);
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
        }

        public BudgetClosureReportVM GetBudgetClosureReport(BudgetClosureReportVM model)
        {
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.FYYearCode.Trim() == model.FinancialYear.Trim());
            model.FyReceiptBudget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetDetail>().FirstOrDefault(c => c.FinancialYearId == _FY.Id && c.Description.Trim() == "RECEIPT").OpeningBalance;
            model.FyPaymentBudget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetDetail>().FirstOrDefault(c => c.FinancialYearId == _FY.Id && c.Description.Trim() == "EXPENSE").OpeningBalance;
            model.IsBudgetClosed = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(b => b.BudgetCode.Trim() == model.FinancialYear.Trim()).BudgetClosed;
            model.IsBudgetClosed = model.IsBudgetClosed == null ? false : model.IsBudgetClosed;
            model.ClosureStatus = model.IsBudgetClosed == true ? "CLOSED" : "ACTIVE";

            object[] parameters = { model.FinancialYear.Trim() };
            string spQuery = "[FMS].[USP_BudgetBalanceReport] {0}";
            var data = _fMSUnitOfWork.USP_BudgetBalanceReportRepository.ExecuteQuery(spQuery, parameters);
            var _budgetBalanceReport = mapper.Map<List<USPBudgetBalanceReportVM>>(data);
            if(_budgetBalanceReport != null && _budgetBalanceReport.Count > 0)
            {
                model.ApprovedBudget = _budgetBalanceReport.Sum(x => x.ProposedBudget);
                model.RevisedBudget = _budgetBalanceReport.Sum(x => x.RevisedBudget);
                model.BudgetExpense = _budgetBalanceReport.Sum(x => x.BudgetExpense);
                model.BudgetBalance = _budgetBalanceReport.Sum(x => x.BudgetBalance);
            }

            List<int?> HeadList = new List<int?>() { 17, 32, 179, 283 };

            var receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>().Where(x => x.ReceiptSubheadId == 2);

            var rdata = (from ri in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                        join rid in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>() on ri.ReceiptIncomeId equals rid.ReceiptIncomeId
                        where ri.FYCode == _FY.Id && ri.CanEditReceipt != false && rid.IsActive != false && !HeadList.Contains(rid.ReceiptSubheadId)
                        select new
                        {
                            Amount = rid.TaxableAmount
                        }).ToList();
            model.TotalReceiptAmount = rdata.Sum(x=>x.Amount);
            model.FyReceiptBudget = model.FyReceiptBudget == null ? 0 : model.FyReceiptBudget;
            model.OutstandingReceipt = decimal.Subtract((decimal)model.FyReceiptBudget, (decimal)rdata.Sum(x => x.Amount));
            return model;
        }

        #endregion
    }
}
