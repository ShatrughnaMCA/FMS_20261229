using Kendo.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
//using NST.Noida.ERP.FMS.ViewModel;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class SetupController : BaseController
    {
        private readonly IFMSSetupService _fMSSetup;
        public SetupController(IFMSSetupService fMSSetup,
            ISessionProvider sessionProvider) : base(sessionProvider)
        {
            this._fMSSetup = fMSSetup;
        }

        public ActionResult Index()
        {
            return View();
        }

        #region Document Numbering Scheme

        public ActionResult DocumentNumberingScheme()
        {
            return View();
        }

        public ActionResult DocumentNomenclature()
        {
            return View();
        }

        public ActionResult GetDocumentNumberingSchemeData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<DocumentNumberingSchemeVM, DocumentNumberingScheme>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetNomenclatureInfoListAsDataSource([DataSourceRequest] DataSourceRequest request, NomenclatureViewModel dnvm)
        {
            DataSourceResult data = _fMSSetup.GetNomenclatureInfoListAsDataSource(request, dnvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AddEditDocumentNumberingScheme(int? id)
        {
            var _dnsDetails = _fMSSetup.GetByOptions<DocumentNumberingSchemeVM, DocumentNumberingScheme>(doc => doc.Id == id);
            if (_dnsDetails != null)
            {
                var IsVoucherUsed = _fMSSetup.GetByOptions<ViewModel.AccountTransactionVM, AccountTransaction>(x => x.VNo.Contains(_dnsDetails.DocPrefix));
                if (IsVoucherUsed != null)
                {
                    TempData["errorMsg"] = "DNS for this id used in system.";
                    return RedirectToAction("DocumentNumberingScheme");
                }
                if (id > 0) { ViewBag.DocumentId = id; }
            }
            return View();
        }

        public JsonResult GetDocumentNumberingSchemeById(int id)
        {
            if (id > 0)
            {
                var data = _fMSSetup.GetById<DocumentNumberingSchemeVM, DocumentNumberingScheme>(id);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDocumentNumberingSchemeDropDown()
        {
            var data = _fMSSetup.GetDocumentNumberingSchemeDropDown();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPaymentType()
        {
            var data = _fMSSetup.GetPaymentType();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTempChallanType()
        {
            var data = _fMSSetup.GetTempChallanType();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveDocumentNumberingScheme(DocumentNumberingSchemeVM documentNumberingSchemeVM)
        {
            #region default value for DNS (as per discussion with testing team)
            documentNumberingSchemeVM.DocNumFill = false;
            documentNumberingSchemeVM.DocCharFill = "0";
            documentNumberingSchemeVM.DocTotalLen = 30;
            #endregion

            var data = _fMSSetup.SaveDocumentNumberingScheme(documentNumberingSchemeVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Bank and Branch

        public ActionResult ManageBankAccount()
        {
            return View();
        }
        public ActionResult BankAccount(int? id)
        {
            ViewBag.AccountId = id;
            return View();
        }

        public ActionResult GetBankData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<BankMasterVM, BankMaster>().Where(b=>b.IsActive==true).ToDataSourceResult(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBankListAsDataSource([DataSourceRequest] DataSourceRequest request, BankAccountViewModel model)
        {
            var data = _fMSSetup.GetBankListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBranchAccountListAsDataSource([DataSourceRequest] DataSourceRequest request, BankAccountViewModel model)
        {
            var data = _fMSSetup.GetBranchAccountListAsDataSource(request,model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBankAccountData(BankAccountVM bankAccountDataVM)
        {
            var data = _fMSSetup.SaveBankAccountData(bankAccountDataVM, MapBankLedgerIds(), _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetBranchDetailListByBankId([DataSourceRequest] DataSourceRequest request, int Id)
        {
            if (Id > 0)
            {
                if (request.Filters != null)
                {
                    var filter = new FilterDescriptor { Member = "bankId", Value = Id };
                    request.Filters.Add(filter);
                }
                else
                {
                    var details = _fMSSetup.GetAll<BranchMasterVM, BranchMaster>(x => x.bankId == Id);
                    return Json(details, JsonRequestBehavior.AllowGet);
                }
            }
            var data = _fMSSetup.GetKendoGrid<BranchMasterVM, BranchMaster>();
            var lst = new List<BranchMasterVM>();
            foreach (var x in data)
            {
                var pp = new BranchMasterVM();
                pp.ActiveInactiveStatus = x.IsActive == true ? "Active" : "InActive";

                pp.bankId = x.bankId;
                pp.branchId = x.branchId;
                pp.branchName = x.branchName;
                pp.accountNumber = x.accountNumber;
                pp.IFSCcode = x.IFSCcode;
                pp.IsActive = x.IsActive;
                pp.CreatedBy = x.CreatedBy;
                pp.CreatedOn = x.CreatedOn;
                pp.ModifiedBy = x.ModifiedBy;
                pp.ModifiedOn = x.ModifiedOn;
                pp.Bank_BranchCode = x.Bank_BranchCode;
                pp.BranchLedgerId = x.BranchLedgerId;


                lst.Add(pp);
            }
            //var xx = data.ToDataSourceResult(request);
            return Json(lst.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetBankAccountListAsDataSource([DataSourceRequest] DataSourceRequest request,BankAccountViewModel model)
        {
            DataSourceResult data = _fMSSetup.GetBankAccountListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBankAccountInformation(BankAccountViewModel model)
        {
            model = _fMSSetup.SaveBankAccountInformation(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        private BankLedgerIds MapBankLedgerIds()
        {
            var bankLedgerIds = new BankLedgerIds
            {
                AccountCategoryId = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["BankLedgerAccountCategoryId"]) ? Convert.ToInt32(ConfigurationManager.AppSettings["BankLedgerAccountCategoryId"].ToString()) : 0,
                AccountHeadId = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["BankLedgerAccountHeadId"]) ? Convert.ToInt32(ConfigurationManager.AppSettings["BankLedgerAccountHeadId"].ToString()) : 0,
                PrimaryAccountId = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["BankLedgerPrimaryAccountId"]) ? Convert.ToInt32(ConfigurationManager.AppSettings["BankLedgerPrimaryAccountId"].ToString()) : 0,
                IntermediateId = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["BankLedgerIntermediateId"]) ? Convert.ToInt32(ConfigurationManager.AppSettings["BankLedgerIntermediateId"].ToString()) : 0
            };
            return bankLedgerIds;
        }

        #endregion

        #region Party Matser

        public ActionResult ManagePartyMaster()
        {
            return View();
        }

        public ActionResult Party(int? id)
        {
            if (id > 0) { ViewBag.PartyId = id; }
            return View();
        }

        public ActionResult PartyMaster(int? id)
        {
            if (id > 0) { ViewBag.PartyId = id; }
            return View();
        }

        public ActionResult AddEditParty(int? id)
        {
            if (id > 0) { ViewBag.PartyId = id; }
            return View();
        }

        public ActionResult GetPartyData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<PartyMasterVM, PartyMaster>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveParty(PartyMasterVM partyVM)
        {
            var data = _fMSSetup.SaveParty(partyVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyById(int id)
        {
            if (id > 0)
            {
                var data = _fMSSetup.GetPartyById(id);
                //if (data.COALedgerDetail == null) data.COALedgerDetail = new COALedgerDetailVM();
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyInfoDetailById(PartyViewModel model)
        {
            var data = _fMSSetup.GetPartyInfoDetailById(model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion        

        #region Manage Work Circle

        public ActionResult ManageWorkCircle()
        {
            return View();
        }
        
        public ActionResult AddEditWorkCircle(int? Id)
        {
            if (Id > 0) { ViewBag.WorkCircleId = Id; }
            return View();
        }

        public ActionResult ManageDivision()
        {
            return View();
        }
        public ActionResult Division(int? Id)
        {
            if (Id > 0) { ViewBag.DivisionId = Id; }
            return View();
        }

        public JsonResult GetWorkCircleDropDown()
        {
            //var workCircleDD = _fMSSetup.GetWorkCircleDropDown();
            //return Json(workCircleDD, JsonRequestBehavior.AllowGet);
            return null;
        }
        public JsonResult AddWorkCircle(WorkCircleVM workCircleVM)
        {
            //var result = _fMSSetup.AddWorkCircle(workCircleVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return null;
        }

        public JsonResult SaveWorkCircleDetails(List<WorkCircleMasterVM> workCircleMasterList)
        {
            //var result = _fMSSetup.SaveWorkCircleDetails(workCircleMasterList, _sessionProvider.SessionCurrentUserDetail.UserID);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return null;
        }

        public ActionResult GetAllWorkCodeData([DataSourceRequest] DataSourceRequest request)
        {
            //var data = _fMSSetup.GetKendoGrid<WorkCircleMasterVM, WorkCircleMaster_PMS>();
            //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            return null;
        }

        public JsonResult GetWorkCircleSectorVillage(int? ProjectCategory, int? WorkCircleId)
        {
            //var workCircleDD = _fMSSetup.GetWorkCircleSectorVillage(ProjectCategory, WorkCircleId);
            //return Json(workCircleDD, JsonRequestBehavior.AllowGet);
            return null;
        }

        public JsonResult GetWorkCircleByWorkCircleId(int? WorkCircleId)
        {
            //var workCircleDD = _fMSSetup.GetWorkCircleByWorkCircleId(WorkCircleId);
            //return Json(workCircleDD, JsonRequestBehavior.AllowGet);
            return null;
        }

        public ActionResult GetWorkCircleDetailListByWorkCircleCodeId([DataSourceRequest] DataSourceRequest request, int Id)
        {
            //var details = _fMSSetup.GetKendoGrid<WorkCircleDetailsVM, WorkCircleDetails_PMS>(x => x.WorkCircleCode == Id);
            //return Json(details.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            return null;
        }

        #endregion

        #region Financial Year

        public ActionResult FinancialYear()
        {
            //return View("_FinancialYear");
            return View();
        }

        public ActionResult GetFinancialYearLoad([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<FinancialYearVM, FinancialYear>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult AddEditFinancialYear(int? id)
        {
            if (id > 0) { ViewBag.DocumentId = id; }

            return View();
        }

        public JsonResult SaveFinancialYear(FinancialYearVM financialYearVM)
        {
            //  var dataOlds = _fMSSetup.GetAll<FinancialYearVM, FinancialYear>();
            var dataOld = new FinancialYearVM();
            //if (dataOlds.Count > 0)
            //{
            //    dataOld = dataOlds.Where(xc => xc.Id == financialYearVM.Id).FirstOrDefault();
            //}
            var data = _fMSSetup.SaveFinancialYear(financialYearVM, dataOld, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYear(int id)
        {
            if (id > 0)
            {
                var data = _fMSSetup.GetById<FinancialYearVM, FinancialYear>(id);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Work Code

        public ActionResult ManageWorkCode()
        {
            return View();
        }
        public ActionResult WorkCode(int? Id)
        {
            if (Id > 0) { ViewBag.WorkCodeId = Id; }
            return View();
        }
        public ActionResult WorkCodeInfo(int? Id)
        {
            if (Id > 0) { ViewBag.WorkCodeId = Id; }
            return View();
        }
        public ActionResult AddEditWorkCode(int? Id)
        {
            if (Id > 0) { ViewBag.WorkCodeId = Id; }
            return View();
        }

        public ActionResult ManageAccountWorkCode()
        {
            return View();
        }

        public ActionResult WorkCodeLedgerMapping()
        {
            return View();
        }

        

        public ActionResult GetWorkCodeData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetWorkCodeData(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeByWorkCodeId(int? workCodeId)
        {
            var result = _fMSSetup.GetWorkCodeByWorkCodeId(workCodeId);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorkCodeInfoDetailById(int? Id)
        {
            WorkCodeViewModel result = _fMSSetup.GetWorkCodeInfoDetailById(Id);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveWorkCode(WorkCodeVM workCodeVM)
        {
            var result = _fMSSetup.SaveWorkCode(workCodeVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveWorkCodeInfo(WorkCodeViewModel model)
        {
            ActionResponseVM result = _fMSSetup.SaveWorkCodeInfo(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCirclebyDepartmentId(int departmentId)
        {
            //var result = _fMSSetup.GetWorkCirclebyDepartmentId(departmentId);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return null;
        }
        #endregion        

        #region Dashboard Charts

        public JsonResult GetDashboardCharts(DashboardParameterVM dashboardParameterVM)
        {
            object[] parameters = { dashboardParameterVM.FinancialYearId, dashboardParameterVM.FromDate, dashboardParameterVM.ToDate };
            var result = _fMSSetup.GetDashboardCharts(parameters);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Sector
        public ActionResult ManageSector()
        {
            return View();
        }

        public ActionResult AddEditSector(int? id)
        {
            if (id > 0) { ViewBag.SectorId = id; }
            return View();
        }

        public ActionResult GetSectorData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<SectorVM, SectorMaster>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveSectorData(SectorVM sectorDataVM)
        {
            if (sectorDataVM.NewSectorName != "" && sectorDataVM.NewSectorName != null)
            {
                sectorDataVM.SectorName = sectorDataVM.NewSectorName;
            }
            var data = _fMSSetup.SaveSectorData(sectorDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Block
        public ActionResult ManageBlock()
        {
            return View();
        }

        public ActionResult AddEditBlock(int? id)
        {
            if (id > 0) { ViewBag.BlockId = id; }
            return View();
        }

        public ActionResult GetBlockData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<BlockVM, BlockMaster>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBlockData(BlockVM BlockDataVM)
        {
            if (BlockDataVM.NewBlockName != "" && BlockDataVM.NewBlockName != null)
            {
                BlockDataVM.BlockName = BlockDataVM.NewBlockName;
            }
            var data = _fMSSetup.SaveBlockData(BlockDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Payroll

        #region DA Rates Entry 66
        public ActionResult DARatesMaster66()
        {
            return View();
        }

        public JsonResult SaveDARateData66(DARateMaster66VM DARateDataVal)
        {
            var data = _fMSSetup.SaveDARateData66(DARateDataVal, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDARatesData66([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<DARateMaster66VM, DARateMaster66>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Gross Pay Payout Entry 66
        public ActionResult ManageGrossPay66()
        {
            return View();
        }

        public JsonResult SaveGrossPayData66(GrossPayMaster66VM GrosspayDataVal)
        {
            var data = _fMSSetup.SaveGrossPayData66(GrosspayDataVal, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetGrossPayData66([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<GrossPayMaster66VM, GrossPayPayout66>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region DA Rates Entry 67
        public ActionResult DARatesMaster()
        {
            return View();
        }

        public JsonResult SaveDARateData(DARateMasterVM DARateDataVal)
        {
            var data = _fMSSetup.SaveDARateData(DARateDataVal, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDARatesData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetKendoGrid<DARateMasterVM, DARateMaster>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #endregion

        #region Role Configuration
        public ActionResult MapRoleAppovalAmount(string Id, String RoleID)
        {
            ViewBag.RoleID = RoleID;
            ViewBag.id = Id;
            return View();
        }
        public JsonResult GetRoleID([DataSourceRequest]DataSourceRequest request)
        {
            //var data = _fMSSetup.GetRoleData(ERPApplication.FINANCIAL_MANAGEMENT_SYSTEM).ToDataSourceResult(request);
            var data = _fMSSetup.GetRoleData(FMSConstant.FMS_APPLICATION_ID).ToDataSourceResult(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllData([DataSourceRequest]DataSourceRequest request)
        {
            var data = _fMSSetup.GetAllData(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveUserAmountMapping(ConfigureRoleVM UserData)
        {
            //var data = _fMSSetup.SaveUserAmountMapping(UserData, _sessionProvider.SessionCurrentUserDetail.UserID);
            //return Json(data, JsonRequestBehavior.AllowGet);
            return null;
        }
        public JsonResult GetConfigureRoleById(ConfigureRoleVM configureRole)
        {
            //var data = _fMSSetup.GetConfigureRoleById(configureRole);
            //return Json(data, JsonRequestBehavior.AllowGet);
            return null;
        }
        #endregion

        #region  Common Methods

        public JsonResult GetDepartmentDD()
        {
            var result = _fMSSetup.DepartmentList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllWorkCircle()
        {
            //var result = _fMSSetup.GetAllWorkCircle();
            //return Json(result, JsonRequestBehavior.AllowGet);
            return null;
        }

        public JsonResult GetAccountCategoryDropDown()
        {
            var result = _fMSSetup.GetAccountCategoryDropDown();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllHeadDropDown(int? accountCategoryId)
        {
            var result = _fMSSetup.GetAllHeadDropDown(accountCategoryId);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPrimaryDropDown(int? accountHeadId)
        {
            var result = _fMSSetup.GetPrimaryDropDown(accountHeadId);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYearDropDown()
        {
            var result = _fMSSetup.GetFinancialYearDropDown();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetBankDetails()
        {
            var BankMaster = _fMSSetup.GetAll<BankMasterVM, BankMaster>(x => x.IsActive == true);
            return Json(BankMaster, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkAccountCodeDD(int? accountHeadId)
        {
            var result = _fMSSetup.GetWorkAccountCode(accountHeadId);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion        

        #region User WorkCircle Mapping
        public ActionResult ManageUserWorkCircle()
        {
            return View();
        }

        public JsonResult GetUserData()
        {
            var ApplicationId = _sessionProvider.SessionCurrentUserDetail.ApplicationMaster[0].ApplicationId;
            var data = _fMSSetup.GetUserData(ApplicationId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCircleData()
        {
            var data = _fMSSetup.GetWorkCircleData();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetUserWorkCircleData([DataSourceRequest] DataSourceRequest request)
        {
            //var ApplicationId = _sessionProvider.SessionCurrentUserDetail.ApplicationMaster[0].ApplicationId;
            //var data = _fMSSetup.GetUserWorkCircleData(ApplicationId);
            //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            return null;
        }

        public JsonResult SaveUserWorkCircleData(UserWorkCircleMasterVM userWorkCirlceData)
        {
            var data = _fMSSetup.SaveUserWorkCircleData(userWorkCirlceData, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Fixed Asset Depriciation
        public ActionResult FADericiationEntry()
        {
            return View();
        }

        public JsonResult GetFixedAssetData()
        {
            var details = _fMSSetup.GetAll<AssetReceivableDetailVM, AssetReceivableDetail>();
            return Json(details, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetFixedAssetDepData([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSSetup.GetFixedAssetDepData();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveFADepriciationData(AssetReceivableMasterVM assetReceivableMasterVM)
        {
            var data = _fMSSetup.SaveFADepriciationData(assetReceivableMasterVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Receipt Head/Subhead
        
        public ActionResult ManageHeadSubHead()
        {
            return View();
        }

        public ActionResult ManageReceiptHead()
        {
            return View();
        }
        public ActionResult ReceiptHead()
        {
            return View();
        }

        public ActionResult ReceiptHeadMaster()
        {
            return View();
        }
        public ActionResult GSTReceipt()
        {
            return View();
        }

        public JsonResult GetAllReceiptHead([DataSourceRequest]DataSourceRequest request)
        {
            var list = _fMSSetup.GetAllReceiptHead(request);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptSubHeadByHeadId([DataSourceRequest]DataSourceRequest request, int? Id)
        {
            var list = _fMSSetup.GetReceiptSubHeadByHeadId(request, Id);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        #endregion

        [AllowAnonymous]
        [HttpPost]
        public JsonResult SaveClientRequestData(ClientServiceViewModel model, HttpPostedFileBase idfile, HttpPostedFileBase propertyfile)
        {
            model = _fMSSetup.SaveClientRequestData(model, idfile, propertyfile);
            return Json(model,JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageClientRequest()
        {
            return View();
        }

        public JsonResult GetClientRequestListAsDataSource([DataSourceRequest] DataSourceRequest request, ClientServiceViewModel model)
        {
            var data = _fMSSetup.GetClientRequestListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetPropertyCategory()
        {
            var propertyCategory = _fMSSetup.GetPropertyCategory();
            return Json(propertyCategory, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetPropertyType(int Category_UID)
        {
            var propertyType = _fMSSetup.GetPropertyType(Category_UID);
            return Json(propertyType, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult Dashboard()
        {
            return View();
        }

        [AllowAnonymous]
        public JsonResult GetERPCommonReport([DataSourceRequest] DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            var data = _fMSSetup.GetERPCommonReport(request,model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetERPCommonDetailReportByCount([DataSourceRequest] DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            var data = _fMSSetup.GetERPCommonDetailReportByCount(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetAllProjectsReportTotalCount([DataSourceRequest]DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            var list = _fMSSetup.GetAllProjectsReportTotalCount(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetProjectReportByWorkCircle([DataSourceRequest]DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            var list = _fMSSetup.GetProjectReportByWorkCircle(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetWorkCodeListAsDataSource([DataSourceRequest] DataSourceRequest request, WorkCodeViewModel wcvm)
        {
            DataSourceResult data = _fMSSetup.GetWorkCodeListAsDataSource(request, wcvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAccountLedgerListAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerDetailViewModel ldvm)
        {
            DataSourceResult data = _fMSSetup.GetAccountLedgerListAsDataSource(request, ldvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveWorkcodeLedgerMapping(WorkCodeViewModel model)
        {
            model = _fMSSetup.SaveWorkcodeLedgerMapping(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageAccountLedger()
        {
            return View();
        }
        public ActionResult AccountLedger()
        {
            return View();
        }

        public ActionResult Ledger(int? id)
        {
            if(id != null && id > 0)
            {
                ViewBag.LedgerId = id;
            }
            return View();
        }

        public JsonResult GetAccountLedgerByTypeAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerDetailViewModel ldvm)
        {
            DataSourceResult data = _fMSSetup.GetAccountLedgerByTypeAsDataSource(request, ldvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReportType([DataSourceRequest]DataSourceRequest request)
        {
            var data = _fMSSetup.GetReportType(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyType([DataSourceRequest]DataSourceRequest request)
        {
            var data = _fMSSetup.GetPartyType(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTaxType([DataSourceRequest]DataSourceRequest request)
        {
            var data = _fMSSetup.GetTaxType(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageRequestType()
        {
            return View();
        }

        public ActionResult ManageConfiguration()
        {
            return View();
        }

        public JsonResult GetRequestTypeAsDataSource([DataSourceRequest]DataSourceRequest request, ChangeRequestViewModel crvm)
        {
            DataSourceResult data = _fMSSetup.GetRequestTypeAsDataSource(request,crvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetConfigurationTypeAsDataSource([DataSourceRequest]DataSourceRequest request, ConfigurationViewModel cvm)
        {
            DataSourceResult data = _fMSSetup.GetConfigurationTypeAsDataSource(request, cvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetConfigurationsListAsDataSource([DataSourceRequest]DataSourceRequest request, ConfigurationViewModel cvm)
        {
            DataSourceResult data = _fMSSetup.GetConfigurationsListAsDataSource(request, cvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRequestModuleTypeAsDataSource([DataSourceRequest]DataSourceRequest request, ChangeRequestViewModel crvm)
        {
            DataSourceResult data = _fMSSetup.GetRequestModuleTypeAsDataSource(request, crvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountCategoryAsDataSource([DataSourceRequest]DataSourceRequest request, AccountViewModel avm)
        {
            DataSourceResult dsr = _fMSSetup.GetAccountCategoryAsDataSource(request, avm);
            return Json(dsr, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLedgerAccountDetailAsDataSource([DataSourceRequest]DataSourceRequest request, AccountViewModel avm)
        {
            DataSourceResult dsr = _fMSSetup.GetLedgerAccountDetailAsDataSource(request, avm);
            return Json(dsr, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptHeadAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptHeadViewModel model)
        {
            DataSourceResult list = _fMSSetup.GetReceiptHeadAsDataSource(request,model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptSubHeadAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptHeadViewModel model)
        {
            DataSourceResult list = _fMSSetup.GetReceiptSubHeadAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ManagePropertySector()
        {
            return View();
        }
        public ActionResult ManagePropertyBlock()
        {
            return View();
        }
        public ActionResult GetMappedPropertySectorAsDataSource([DataSourceRequest] DataSourceRequest request, VUPropertySectorVM model)
        {
            DataSourceResult data = _fMSSetup.GetMappedPropertySectorAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetMappedPropertyBlockAsDataSource([DataSourceRequest] DataSourceRequest request, VUPropertyBlockVM model)
        {
            DataSourceResult data = _fMSSetup.GetMappedPropertyBlockAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetTypeMasterAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetTypeViewModel model)
        {
            DataSourceResult data = _fMSSetup.GetBudgetTypeMasterAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDivisionListAsDataSource([DataSourceRequest]DataSourceRequest request, DivisionMasterVM model)
        {
            DataSourceResult data = _fMSSetup.GetDivisionListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDivisionAreaListAsDataSource([DataSourceRequest]DataSourceRequest request, DivisionAreaMasterVM model)
        {
            DataSourceResult data = _fMSSetup.GetDivisionAreaListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartmentListAsDataSource([DataSourceRequest]DataSourceRequest request, DepartmentMasterVM model)
        {
            DataSourceResult data = _fMSSetup.GetDepartmentListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveDivisionDetail(DivisionMasterVM model)
        {
            model = _fMSSetup.SaveDivisionDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveDivisionAreaList(List<DivisionAreaMasterVM> arealist)
        {
            String result = _fMSSetup.SaveDivisionAreaList(arealist);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSectorListAsDataSource([DataSourceRequest]DataSourceRequest request, SectorVM model)
        {
            DataSourceResult data = _fMSSetup.GetSectorListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetVillageListAsDataSource([DataSourceRequest]DataSourceRequest request, VillageVM model)
        {
            DataSourceResult data = _fMSSetup.GetVillageListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetDivisionUserAsDataSource([DataSourceRequest] DataSourceRequest request,UserWorkCircleMasterVM model)
        {
            //var ApplicationId = _sessionProvider.SessionCurrentUserDetail.ApplicationMaster[0].ApplicationId;
            DataSourceResult data = _fMSSetup.GetDivisionUserAsDataSource(request,model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPartyListAsDataSource([DataSourceRequest] DataSourceRequest request, PartyMasterVM model)
        {
            DataSourceResult data = _fMSSetup.GetPartyListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePartyMaster(PartyMasterVM model)
        {
            model = _fMSSetup.SavePartyMaster(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveReceiptHead(ReceiptHeadViewModel model)
        {
            model = _fMSSetup.SaveReceiptHead(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageEmployee()
        {
            return View();
        }
        public ActionResult Employee(int? id)
        {
            ViewBag.EmployeeRefId = id;
            return View();
        }

        public ActionResult EmployeeDetail(int? id)
        {
            if(id != null || id > 0)
            {
                ViewBag.EmployeeRefId = id;
                return View();
            }
            else
            {
                return RedirectToAction("Employee");
            }
        }

        public ActionResult GetEmployeeDetailsAsDataSource([DataSourceRequest] DataSourceRequest request, EmployeeMasterVM model)
        {
            DataSourceResult data = _fMSSetup.GetEmployeeDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetEmployeeDesignationListAsDataSource([DataSourceRequest] DataSourceRequest request, EmployeeDesignationVM model)
        {
            DataSourceResult data = _fMSSetup.GetEmployeeDesignationListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveEmployeeBasicInfo(EmployeeBasicInfoVM model)
        {
            model = _fMSSetup.SaveEmployeeBasicInfo(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveEmployeeWorkProfile(List<EmployeeWorkProfileVM> list)
        {
            ActionResponseVM model = _fMSSetup.SaveEmployeeWorkProfile(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveEmployeePayscale(List<EmployeePayscaleVM> list)
        {
            ActionResponseVM model = _fMSSetup.SaveEmployeePayscale(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetEmployeeWorkProfileAsDataSource([DataSourceRequest] DataSourceRequest request, EmployeeWorkProfileVM model)
        {
            DataSourceResult data = _fMSSetup.GetEmployeeWorkProfileAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetEmployeePayscaleInfoAsDataSource([DataSourceRequest] DataSourceRequest request, EmployeePayscaleVM model)
        {
            DataSourceResult data = _fMSSetup.GetEmployeePayscaleInfoAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptHeadMasterAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptHeadMasterVM model)
        {
            DataSourceResult list = _fMSSetup.GetReceiptHeadMasterAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetReceiptGSTEnablementAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptGSTEnablementVM model)
        {
            DataSourceResult list = _fMSSetup.GetReceiptGSTEnablementAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult EnableReceiptHeadByDepartment(List<ReceiptHeadMasterVM> list)
        {
            ActionResponseVM model = _fMSSetup.EnableReceiptHeadByDepartment(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult EnableGSTonReceiptHeadByDepartment(List<ReceiptGSTEnablementVM> list)
        {
            ActionResponseVM model = _fMSSetup.EnableGSTonReceiptHeadByDepartment(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageNomenclature()
        {
            return View();
        }

        public ActionResult Nomenclature(int? id)
        {
            if(id != null && id > 0)
            {
                ViewBag.NomenclatureId = id;
            }
            return View();
        }

        public JsonResult SaveNomenclatureInfoDetail(List<NomenclatureViewModel> list)
        {
            ResponseViewModel model = _fMSSetup.SaveNomenclatureInfoDetail(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetNomenclatureInfoDetailById(NomenclatureViewModel model)
        {
            model = _fMSSetup.GetNomenclatureInfoDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveNomenclatureInfo(NomenclatureViewModel model)
        {
            ResponseViewModel _response = _fMSSetup.SaveNomenclatureInfo(model);
            return Json(_response, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPrimaryBudgetTypeAsDataSource([DataSourceRequest]DataSourceRequest request, BudgetTypeViewModel model)
        {
            DataSourceResult data = _fMSSetup.GetPrimaryBudgetTypeAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLedgerAccountTypeAsDataSource([DataSourceRequest]DataSourceRequest request, AccountViewModel avm)
        {
            DataSourceResult dsr = _fMSSetup.GetLedgerAccountTypeAsDataSource(request, avm);
            return Json(dsr, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveLedgerAccountInformation(AccountViewModel model)
        {
            model = _fMSSetup.SaveLedgerAccountInformation(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLedgerAccountDetailByLedgerId(AccountViewModel model)
        {
            model = _fMSSetup.GetLedgerAccountDetailByLedgerId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountHeadAsDataSource([DataSourceRequest]DataSourceRequest request, AccountViewModel avm)
        {
            DataSourceResult dsr = _fMSSetup.GetAccountHeadAsDataSource(request, avm);
            return Json(dsr, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPrimaryAccountAsDataSource([DataSourceRequest]DataSourceRequest request, AccountViewModel avm)
        {
            DataSourceResult dsr = _fMSSetup.GetPrimaryAccountAsDataSource(request, avm);
            return Json(dsr, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetIntermediateAccountAsDataSource([DataSourceRequest]DataSourceRequest request, AccountViewModel avm)
        {
            DataSourceResult dsr = _fMSSetup.GetIntermediateAccountAsDataSource(request, avm);
            return Json(dsr, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDivisionalAccountAsDataSource([DataSourceRequest]DataSourceRequest request, AccountViewModel avm)
        {
            DataSourceResult dsr = _fMSSetup.GetDivisionalAccountAsDataSource(request, avm);
            return Json(dsr, JsonRequestBehavior.AllowGet);
        }
    }
}