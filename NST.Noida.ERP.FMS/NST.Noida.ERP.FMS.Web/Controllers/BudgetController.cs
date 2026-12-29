using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.Reporting.WebForms;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class BudgetController : BaseController
    {
        private readonly int _Current_FY_Id = Convert.ToInt16(ConfigurationManager.AppSettings["Current_FY_Id"]);
        private readonly int _FC_UserId = Convert.ToInt16(ConfigurationManager.AppSettings["FCUserId"]);
        private readonly IFMSBudgetService _fMSBudgetService;

        public BudgetController(IFMSBudgetService fMSBudgetService,
            ISessionProvider sessionProvider) : base(sessionProvider)
        {
            this._fMSBudgetService = fMSBudgetService;
        }
        // GET: Budget
        public ActionResult Index()
        {
            var UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            ViewBag.ApproverId = UserId;
            ViewBag.AdminId = FMSConstant.ERP_ADMIN_ID; //(int)BudgetEstimateApproverIds.AdminId;
            return View("Index");
        }

        #region Annual Budget
        [HttpGet]
        public ActionResult Annual()
        {
            var data = _fMSBudgetService.GetAnnualBudget(this._Current_FY_Id);
            return View("Annual", data);
        }

        public ActionResult Summary()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Annual(BudgetAnnualSaveVM budgetAnnualVM)
        {
            if (ModelState.IsValid)
            {
                budgetAnnualVM = _fMSBudgetService.CreateAnnualBudget(budgetAnnualVM, _sessionProvider.SessionCurrentUserDetail.UserID);
                return Json(budgetAnnualVM, JsonRequestBehavior.AllowGet);
            }
            return Json(ModelState, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PrimaryBudget()
        {
            return View();
        }

        public ActionResult Proposal()
        {
            return View();
        }

        public ActionResult ProposalDetail()
        {
            return View();
        }

        public ActionResult ManageProposal()
        {
            return View();
        }
        public ActionResult PartA()
        {
            return View();
        }

        public ActionResult PrimaryBudgetDetail(int? departmentId, int? configId)
        {
            var model = new BudgetHeadAccountViewModel();
            model.DepartmentId = departmentId;
            model.Department_Config_Id = configId;
            model = _fMSBudgetService.GetPrimaryAnnualBudgetById(model);
            ViewBag.DepartmentId = model.DepartmentId;
            ViewBag.Department = model.Department;
            ViewBag.DepartmentConfigId = model.Department_Config_Id;
            ViewBag.DepartmentConfig = model.DepartmentConfig;
            return View();
        }

        public ActionResult SecondaryBudget()
        {
            return View();
        }

        public JsonResult GetAnnualBudget(int FinancialYearId)
        {
            if (FinancialYearId == 0)
                FinancialYearId = this._Current_FY_Id;
            var data = _fMSBudgetService.GetAnnualBudget(FinancialYearId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult ManageAllocation(int? yearId)
        {
            TempData["YearId"] = yearId;
            ViewBag.YearId = TempData["YearId"];
            return View();
        }

        [HttpGet]
        public ActionResult AllocationGrid(int? yearId)
        {
            TempData["YearId"] = yearId;
            ViewBag.YearId = TempData["YearId"];
            return View();
        }

        public ActionResult AllocationSummary()
        {
            return View();
        }
        public ActionResult ChartOfAccount()
        {
            return View();
        }

        public ActionResult Allotment()
        {
            return View();
        }

        public ActionResult Manage()
        {
            return View();
        }

        public ActionResult AllocationByDepartment(int? departmentId, int? configId, int? fy)
        {
            var data = new BudgetAllocationDetailVM();
            data.DepartmentId = departmentId;
            data.DivisionId = configId;
            data.FinancialYearId = fy;
            //data.PrimaryBudgetId = fy;
            data = _fMSBudgetService.GetBudgetAllocationDataById(data);
            ViewBag.DepartmentId = data.DepartmentId;
            ViewBag.Department = data.Department;
            ViewBag.WorkCircleId = data.DivisionId;
            ViewBag.WorkCircle = data.Division;
            //ViewBag.IsWorkCircleExist = data.IsWorkCircleExist;
            ViewBag.FYId = data.FinancialYearId;
            ViewBag.YearId = 2;
            return View();
        }

        public ActionResult Allocation(int? yearId)
        {
            ViewBag.RoleId = _sessionProvider.SessionCurrentUserDetail.RoleId;
            TempData["YearId"] = yearId;
            ViewBag.YearId = TempData["YearId"];
            return View();
        }

        public ActionResult AllocationDetail(int id, int YearId)
        {
            var model = new BudgetAllocationDetailVM();
            model.Id = id;
            model.FinancialYearId = YearId;
            model = _fMSBudgetService.GetBudgetDetailsById(model);
            TempData["YearId"] = YearId.ToString();
            ViewBag.YearId = YearId.ToString();
            ViewBag.RefId = id;
            return View();
        }

        public JsonResult GetBudgetDetailsById(BudgetAllocationDetailVM model)
        {
            model = _fMSBudgetService.GetBudgetDetailsById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Edit(int id, int YearId)
        {
            var model = new BudgetAllocationDetailVM();
            model.Id = id;
            model.FinancialYearId = YearId;
            model = _fMSBudgetService.GetBudgetDetailsById(model);
            TempData["YearId"] = YearId.ToString();
            ViewBag.YearId = YearId.ToString();
            ViewBag.BudgetGridId = id;
            return View("Allocation");
        }

        #region Budget Allocation
        public JsonResult GetBudgetAllocationData(int FinancialYearId)
        {
            if (FinancialYearId == 0)
                FinancialYearId = this._Current_FY_Id;
            var data =_fMSBudgetService.GetBudgetAllocation(FinancialYearId, _sessionProvider.SessionCurrentUserDetail.UserID, (int)_sessionProvider.SessionCurrentUserDetail.RoleId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetProjectTypeDropDown(int ProjectCategory)
        //{
        //    var data = _fMSBudgetService.GetProjectTypeOnCategory(ProjectCategory);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        //public JsonResult GetProjectCategoryDropDown()
        //{
        //    var data = _fMSBudgetService.GetProjectCategoryDropDown();
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult GetVillSectorFlagForDropDown(int DepartmentId, int ProjectCategoryId)
        {
            var data = _fMSBudgetService.GetVillSectorFlagForDropDown(DepartmentId, ProjectCategoryId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetVillSectorDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue)
        {
            var data = _fMSBudgetService.GetVillSectorDropDown(DepartmentId, ProjectCategoryId, VillSectorValue);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCircleDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue, int SectorVillage)
        {
            var data = _fMSBudgetService.GetWorkCircleDropDown(DepartmentId, ProjectCategoryId, VillSectorValue, SectorVillage);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorkCircleDropDownByDepartment(int DepartmentId)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            var data = _fMSBudgetService.GetWorkCircleDropDown(DepartmentId, user.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public JsonResult SaveWorkCodeData(WorkCodeVM workCode)
        //{
        //    var data = _fMSBudgetService.AddWorkCode(workCode);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult GetAllWorkCodeDropDown(int DepartmentId)
        {
            var data = _fMSBudgetService.GetAllWorkCodeDropDown(DepartmentId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllWorkCodeDropDownByWorkCircleId(int workCircleId)
        {
            var data = _fMSBudgetService.GetAllWorkCodeDropDownByWorkCircleId(workCircleId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllWorkCodeDropDownByDepartmentId(int departmentId)
        {

            var data = _fMSBudgetService.GetAllWorkCodeDropDownByDepartmentId(departmentId);
            return new JsonResult()
            {
                ContentEncoding = Encoding.Default,
                ContentType = "application/json",
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = int.MaxValue
            };
        }

        public JsonResult GetProjectCodeDropDown(string WorkCode)
        {
            var data = _fMSBudgetService.GetProjectCodeDropDown(WorkCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetAllocationGridData()
        {
            var data = _fMSBudgetService.GetBudgetAllocationGridData();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBudgetAllocationData(BudgetAllocationDetailVM budgetAllocationVM)
        {
            var data = _fMSBudgetService.SaveBudgetAllocationData(budgetAllocationVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetBudgetDataById(int BudgetId)
        //{
        //    var data = _fMSBudgetService.GetBudgetDataById(BudgetId);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        //public JsonResult SearchBudgetAllocation(BudgetAllocationDetailVM budgetAllocationVM)
        //{
        //    var data = _fMSBudgetService.SearchBudgetAllocation(budgetAllocationVM);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult SearchAllocatedBudgetAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAllocationDetailVM budgetAllocationVM)
        {
            var data = _fMSBudgetService.SearchAllocatedBudgetAsDataSource(request, budgetAllocationVM);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeBudgetBalanceByDepartmentId(int departmentId, int financialYearId)
        {
            object[] parameters = { departmentId, financialYearId };
            var data = _fMSBudgetService.GetWorkCodeBudgetBalanceByDepartmentId(parameters); ;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountHeadsByLedgerId(int categoryId, int LedgerId)
        {
            object[] parameters = { categoryId, LedgerId };
            var data = _fMSBudgetService.GetAccountHeadsByLedgerId(parameters); ;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Budget Transfer

        public ActionResult ManageTransfer()
        {
            ViewBag.FinancialYearId = this._Current_FY_Id;
            return View();
        }

        public ActionResult Transfer()
        {
            ViewBag.FinancialYearId = this._Current_FY_Id;
            return View();
        }

        public ActionResult TransferP()
        {
            ViewBag.FinancialYearId = this._Current_FY_Id;
            return View();
        }

        public ActionResult BudgetTransfer()
        {
            ViewBag.FinancialYearId = this._Current_FY_Id;
            return View();
        }

        public JsonResult GetAllWorkCodeDropDownByAccountHead(int accountHeadId)
        {
            var data = _fMSBudgetService.GetAllWorkCodeDropDownByAccountHead(accountHeadId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllBudgetDetailsByWorkCode(int workcode)
        {
            object[] parameters = { workcode };
            var data = _fMSBudgetService.GetAllBudgetDetailsByWorkCode(parameters);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveTransferBudgetDetails(List<BudgetTransferMstVM> workCodeBudgetTransfer)
        {
            var data = _fMSBudgetService.SaveTransferBudgetDetails(workCodeBudgetTransfer, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Budget Estimation
        public ActionResult ManageEstimation(int? yearId)
        {
            TempData["YearId"] = yearId;
            ViewBag.YearId = TempData["YearId"];
            return View();
        }
        public ActionResult Estimation(int? yearId)
        {
            TempData["YearId"] = yearId;
            ViewBag.YearId = TempData["YearId"];
            return View();
        }


        [HttpGet]
        public ActionResult BudgetEstimateGrid(int? yearId)
        {
            var UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            TempData["YearId"] = yearId;
            ViewBag.YearId = TempData["YearId"];
            ViewBag.ApproverId = UserId;
            ViewBag.Approver1 = FMSConstant.APPROVER_LEVEL_1; //(int)BudgetEstimateApproverIds.ApproverL1;
            ViewBag.Approver2 = FMSConstant.APPROVER_LEVEL_2; // (int)BudgetEstimateApproverIds.ApproverL2;
            ViewBag.Approver3 = FMSConstant.APPROVER_LEVEL_3; // (int)BudgetEstimateApproverIds.ApproverL3;
            ViewBag.Approver4 = FMSConstant.APPROVER_LEVEL_4; // (int)BudgetEstimateApproverIds.ApproverL4;
            ViewBag.Approver5 = FMSConstant.APPROVER_LEVEL_5; // (int)BudgetEstimateApproverIds.ApproverL5;
            ViewBag.AdminId = FMSConstant.ERP_ADMIN_ID; // (int)BudgetEstimateApproverIds.AdminId;
            ViewBag.approveStatus = FMSConstant.APPROVER_APPROVED; //(int)BudgetEstimateApprovalStatus.Approved;
            ViewBag.rejectStatus = FMSConstant.APPROVER_REJECTED; // (int)BudgetEstimateApprovalStatus.Rejected;
            ViewBag.waitStatus = FMSConstant.APPROVER_WAITING; // (int)BudgetEstimateApprovalStatus.WaitingForApproval;
            ViewBag.UserName = _sessionProvider.SessionCurrentUserDetail.UserName;
            ViewBag.RoleId = _sessionProvider.SessionCurrentUserDetail.RoleId;
            var financialYear = DateTime.Now.Year;
            var IsClosed = _fMSBudgetService.IsBudgetClosedForFinancialYear(financialYear);
            ViewBag.IsClosed = IsClosed;


            return View();
        }

        public ActionResult BudgetEstimate(int? yearId)
        {
            TempData["YearId"] = yearId;
            ViewBag.YearId = TempData["YearId"];
            return View();
        }

        public ActionResult EditEstimate(int id, int YearId)
        {
            var UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            TempData["YearId"] = YearId.ToString();
            ViewBag.YearId = YearId.ToString();
            ViewBag.BudgetGridId = id;
            ViewBag.ApproverId = UserId;
            ViewBag.Approver1 = FMSConstant.APPROVER_LEVEL_1; //(int)BudgetEstimateApproverIds.ApproverL1;
            ViewBag.Approver2 = FMSConstant.APPROVER_LEVEL_2; //(int)BudgetEstimateApproverIds.ApproverL2;
            ViewBag.Approver3 = FMSConstant.APPROVER_LEVEL_3; //(int)BudgetEstimateApproverIds.ApproverL3;
            ViewBag.Approver4 = FMSConstant.APPROVER_LEVEL_4; //(int)BudgetEstimateApproverIds.ApproverL4;
            ViewBag.Approver5 = FMSConstant.APPROVER_LEVEL_5;
            ViewBag.UserName = _sessionProvider.SessionCurrentUserDetail.UserName;

            return View("BudgetEstimate");
        }

        public JsonResult GetAllWorkCodeDropDownByCircleId(int WorkCircleId)
        {
            var data = _fMSBudgetService.GetAllWorkCodeDropDownByCircleId(WorkCircleId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBudgetEstimationData(BudgetAllocationDetailVM primaryBudgetEstimateVM)
        {
            var data = _fMSBudgetService.SaveBudgetEstimationData(primaryBudgetEstimateVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetBudgetEstimationData(int FinancialYearId)
        //{
        //    if (FinancialYearId == 0)
        //        FinancialYearId = this._Current_FY_Id;
        //    var data = _fMSBudgetService.GetBudgetEstimationData(FinancialYearId, _sessionProvider.SessionCurrentUserDetail.UserID, (int)_sessionProvider.SessionCurrentUserDetail.RoleId);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        //public JsonResult GetBudgetEstimateDataById(int BudgetId)
        //{
        //    var data = _fMSBudgetService.GetBudgetEstimateDataById(BudgetId);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        //public JsonResult SendForNextApproval(BudgetEstimateRemarkStatusVM budgetRemarkDataVM)
        //{
        //    var data = _fMSBudgetService.SendForNextApproval(budgetRemarkDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult GetAllBudgetEstimationDetails([DataSourceRequest]DataSourceRequest request, PrimaryBudgetEstimationDetailVM budgetEstimationVM)
        //{
        //    var data = _fMSBudgetService.GetAllBudgetEstimationDetails(request, budgetEstimationVM, _sessionProvider.SessionCurrentUserDetail.UserID);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult BudgetSentForApproval(List<BudgetEstimationGridDataVM> budgetDataForApproval)
        //{
        //    //var data = _fMSBudgetService.BudgetSentForApproval(budgetDataForApproval, _sessionProvider.SessionCurrentUserDetail.UserID);
        //    //return Json(data, JsonRequestBehavior.AllowGet);
        //    return null;
        //}

        //public ActionResult GetBudgetApproverData([DataSourceRequest] DataSourceRequest request, int FinancialYearId, int DepartmentId, int WorkCircleId)
        //{
        //    //if (FinancialYearId == 0)
        //    //    FinancialYearId = this._Current_FY_Id;
        //    //var data = _fMSBudgetService.GetBudgetApproverData(_sessionProvider.SessionCurrentUserDetail.UserID, FinancialYearId, DepartmentId, WorkCircleId);
        //    //return Json(data.ToDataSourceResult(request));
        //    return null;
        //}

        //public ActionResult GetApproverWorkCircleData(int WorkCircleId, [DataSourceRequest] DataSourceRequest request)
        //{
        //    //var data = _fMSBudgetService.GetApproverWorkCircleData(WorkCircleId, _sessionProvider.SessionCurrentUserDetail.UserID);
        //    //return Json(data.ToDataSourceResult(request));
        //    return null;
        //}

        public ActionResult GetBudgetEstimationDetailAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetEstimationDetailVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetEstimationDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBudgetEstimationDetail(List<BudgetEstimationDetailVM> estimationList)
        {
            ResponseViewModel data = _fMSBudgetService.SaveBudgetEstimationDetail(estimationList);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #region Budget Closure
        public ActionResult BudgetClosure()
        {
            //var budgetClosure = new BudgetClosureVM();

            //int financialYear = DateTime.Now.Month > 3 ? DateTime.Now.Year : (DateTime.Now.Year - 1);
            //var IsBudgetClosed = _fMSBudgetService.GetIfBudgetClosed(financialYear);

            //budgetClosure.ClosureStatus = IsBudgetClosed;
            //budgetClosure.ClosureYear = financialYear;
            //budgetClosure.ClosureDate = _fMSBudgetService.GetByOptions<PrimaryBudget, PrimaryBudget>(x => x.FinancialYear.FYStartDate.Year == financialYear).ClosureDate;
            //return View(budgetClosure);
            return View();
        }

        public ActionResult InitiateBudgetClosureProcess(string fy)
        {
            int financialYear = DateTime.Now.Year;
            var data = _fMSBudgetService.InitiateBudgetClosureProcess(fy, _sessionProvider.SessionCurrentUserDetail.UserID);

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetBudgetClosureReportAsDataSource([DataSourceRequest] DataSourceRequest request, BudgetMasterVM model)
        {
            var data = _fMSBudgetService.GetBudgetClosureReportAsDataSource(request, model);
            return Json(data,JsonRequestBehavior.AllowGet);
        }

        public ActionResult CloseBudgetClosureProcess()
        {
            int financialYear = DateTime.Now.Year;
            var data = _fMSBudgetService.CloseBudgetClosureProcess(financialYear, _sessionProvider.SessionCurrentUserDetail.UserID);

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetWorkCodePreviousYearBalanceBudget(int WorkCode)
        {
            //var data = _fMSBudgetService.GetAllBudgetClosureDetails();
            //decimal value = 0;
            //if (data.Count != 0)
            //    foreach (var item in data)
            //    {
            //        if (item.WorkCodeId == WorkCode)
            //        {
            //            value = item.BudgetRemaining;
            //            break;
            //        }
            //    }
            //return Json(value, JsonRequestBehavior.AllowGet);
            return null;
        }
        #endregion

        #region Budget Upload

        public JsonResult ImportBulkBudgetData(IEnumerable<System.Web.HttpPostedFileBase> uploadFile)
        {
            //List<ImportBudgetVM> budgetAllocation = new List<ImportBudgetVM>();
            var data = new List<ImportBudgetErrorVM>();
            if (uploadFile != null)
            {
                data = _fMSBudgetService.ImportBulkBudgetData(uploadFile);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion

        public JsonResult GetConfigurationListByType(DropDownVM ddvm)
        {
            List<DropDownVM> data = _fMSBudgetService.GetConfigurationListByType(ddvm);
            return Json(data,JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPrimaryAnnualBudgetListAsDataSource([DataSourceRequest]DataSourceRequest request, PrimaryAnnualBudgetViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetPrimaryAnnualBudgetListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePrimaryAnnualBudget(PrimaryAnnualBudgetViewModel model)
        {
            model = _fMSBudgetService.SavePrimaryAnnualBudget(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartmentListByType(DropDownVM ddvm)
        {
            List<DropDownVM> data = _fMSBudgetService.GetDepartmentListByType(ddvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYearList(DropDownVM ddvm)
        {
            List<FinancialYearVM> data = _fMSBudgetService.GetFinancialYearList(ddvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYearDetailById(DropDownVM ddvm)
        {
            FinancialYearVM FYdata = _fMSBudgetService.GetFinancialYearDetailById(ddvm);
            return Json(FYdata, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAuthorityBudgetProjectTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetAuthorityBudgetProjectTypeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAuthorityBudgetByProjectTypeAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetHeadAccountViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetAuthorityBudgetByProjectTypeAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveAuthorityBudgetByProjectType(BudgetHeadAccountViewModel model)
        {
            model = _fMSBudgetService.SaveAuthorityBudgetByProjectType(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetSummaryListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetSummaryViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetSummaryListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetAccountTypeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountCategoryListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetAccountCategoryListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetWorkCodeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetAllocatedWorkCodeListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetAllocatedWorkCodeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYearListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetFinancialYearListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountLedgerListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetAccountLedgerListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartmentListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetDepartmentListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDivisionListAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetDivisionListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBudgetMasterDataAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetMasterDataAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAnnualBudgetMasterDataAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetAnnualBudgetMasterDataAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveBudgetMasterData(BudgetMasterVM budget)
        {
            budget = _fMSBudgetService.SaveBudgetMasterData(budget);
            return Json(budget, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetAccountTypeAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetAccountTypeAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetAccountDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetAccountDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPrimaryBudgetAccountDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetPrimaryBudgetAccountDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetIntermediateBudgetAccountDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetIntermediateBudgetAccountDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDivisionalBudgetAccountDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetDivisionalBudgetAccountDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetSourceBudgetAccountDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetSourceBudgetAccountDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetBudgetAccountHeadAsDataSource([DataSourceRequest] DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            //object[] parametersAll = { AccountCategoryId, null, null, null };
            //var categoryData = _fMSChartOfAccount.CallUSP_COADetails(parametersAll);
            //foreach (var item in categoryData)
            //{
            //    object[] parameters = { null, item.LedgerId, null, null };
            //    var noOfChild = _fMSChartOfAccount.CallUSP_COADetails(parameters).Count();
            //    item.ChildCount = noOfChild;
            //}
            //return Json(categoryData.ToDataSourceResult(request));
            DataSourceResult data = _fMSBudgetService.GetBudgetAccountHeadAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPrimaryBudgetAccountAsDataSource([DataSourceRequest] DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetPrimaryBudgetAccountAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetIntermediateBudgetAccountAsDataSource([DataSourceRequest] DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetIntermediateBudgetAccountAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDivisionalBudgetAccountAsDataSource([DataSourceRequest] DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetDivisionalBudgetAccountAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetSourceBudgetAccountAsDataSource([DataSourceRequest] DataSourceRequest request, BudgetAccountDetailsVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetSourceBudgetAccountAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBudgetAccountDetails(BudgetAccountDetailsVM model)
        {
            model = _fMSBudgetService.SaveBudgetAccountDetails(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBudgetSummaryDetail(BudgetSummaryViewModel model)
        {
            model = _fMSBudgetService.SaveBudgetSummaryDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetProjectTypeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectCodeDetailListAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetProjectCodeDetailListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBudgetAllocationDetail(List<BudgetAllocationDetailVM> list)
        {
            ResponseViewModel model = _fMSBudgetService.SaveBudgetAllocationDetail(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ReadAllocatedBudgetAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAllocationDetailVM model)
        {
            DataSourceResult data = _fMSBudgetService.ReadAllocatedBudgetAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTransferedBudgetAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetTransferViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetTransferedBudgetAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeBudgetInformationById(int workcode)
        {
            //object[] parameters = { workcode };
            var data = _fMSBudgetService.GetWorkCodeBudgetInformationById(workcode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetAllocationDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetAllocationDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageType()
        {
            return View();
        }

        public JsonResult GetBudgetTypeMasterAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetTypeViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetBudgetTypeMasterAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllocatedBudgetAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetAllocationDetailVM model)
        {
            DataSourceResult data = _fMSBudgetService.GetAllocatedBudgetAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllocatedBudgetDetailById(BudgetMasterViewModel model)
        {
            model = _fMSBudgetService.GetAllocatedBudgetDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult WorkCodeExpenseDetail(int? workcodeid, string workcode)
        {
            ViewBag.WorkCodeId = workcodeid;
            ViewBag.WorkCode = workcode;
            return View();
        }

        public JsonResult GetBudgetBalanceReportAsDataSource([DataSourceRequest] DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult deductionlist = _fMSBudgetService.GetBudgetBalanceReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTransferedBudgetReferenceNoAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetTransferViewModel model)
        {
            DataSourceResult data = _fMSBudgetService.GetTransferedBudgetReferenceNoAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BudgetBalance()
        {
            return View();
        }

        public JsonResult GetUSPBudgetBalanceReportAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetMasterVM model)
        {
            DataSourceResult deductionlist = _fMSBudgetService.GetUSPBudgetBalanceReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBudgetAllotment(List<BudgetAllocationDetailVM> list)
        {
            ResponseViewModel model  = _fMSBudgetService.SaveBudgetAllotment(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetBudgetClosureReport(BudgetClosureReportVM model)
        {
            BudgetClosureReportVM data = _fMSBudgetService.GetBudgetClosureReport(model);
            return Json(data,JsonRequestBehavior.AllowGet);
        }
    }
}