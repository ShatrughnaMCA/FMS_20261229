using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.Reporting.WebForms;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.Web.Models;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class PaymentController : BaseController
    {
        private readonly IFMSExpenseVoucherService _fMSExpenseVoucherService;
        private readonly IFMSChartOfAccountService _fMSChartOfAccount;
        private readonly IFMSJournalVoucherService _fMSJournalVoucherService;
        private readonly IFMSCashVoucherService _fMSCashVoucherService;
        private readonly IFMSPaymentVoucherOtherService _fMSPaymentVoucherOtherService;
        private readonly IFMSPaymentVoucherVendorService _fMSPaymentVoucherVendorService;
        private readonly ICommonService _commonService;
        private readonly IFMSSetupService _fMSSetup;


        public PaymentController(IFMSExpenseVoucherService fMSExpenseVoucherService, IFMSSetupService fMSSetup, ICommonService commonService,
            IFMSChartOfAccountService fMSChartOfAccount,
            IFMSJournalVoucherService fMSJournalVoucherService,
            IFMSPaymentVoucherOtherService fMSPaymentVoucherOtherService,
            IFMSPaymentVoucherVendorService iFMSPaymentVoucherVendorService,
            IFMSCashVoucherService fMSCashVoucherService,
            ISessionProvider sessionProvider) : base(sessionProvider)
        {
            this._fMSExpenseVoucherService = fMSExpenseVoucherService;
            this._fMSJournalVoucherService = fMSJournalVoucherService;
            this._fMSPaymentVoucherOtherService = fMSPaymentVoucherOtherService;
            this._fMSPaymentVoucherVendorService = iFMSPaymentVoucherVendorService;
            this._fMSChartOfAccount = fMSChartOfAccount; this._fMSSetup = fMSSetup;
            this._commonService = commonService;
            this._fMSCashVoucherService = fMSCashVoucherService;
        }

        public ActionResult Index()
        {
            return View();
        }

        #region   ############################# ExpenseVoucher #################################

        public ActionResult AddExpenseVoucher(int? BookingId)
        {
            if (BookingId > 0) { ViewBag.Booking_Id = BookingId; }
            return View();
        }

        public ActionResult UpdateExpenseVoucher()
        {
            return View();
        }

        public ActionResult AddBookingExpenseVoucher(int? BookingId, string EntryType)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (BookingId > 0)
            {
                ViewBag.Booking_Id = BookingId;
                ViewBag.UserName = user.UserName;
                ViewBag.UserId = user.UserID;
                ViewBag.EntryType = EntryType;
            }
            return View("AddExpenseVoucherTest");
        }

        public ActionResult ProjectExpense()
        {
            return View();
        }

        public ActionResult ManageCash()
        {
            return View();
        }

        public ActionResult CashV(int? id)
        {
            ViewBag.VoucherCode = id;
            return View();
        }
        public ActionResult CashInfo()
        {
            return View();
        }

        public ActionResult ManagePaymentVoucher()
        {
            var user = _sessionProvider.SessionCurrentUserDetail;

            //var data = _fMSSetup.GetAllData().Where(x => x.RoleID == user.RoleId).FirstOrDefault();
            ////var xx = _fMSExpenseVoucherService.getAllParentVoucherNumber((int)user.RoleId);
            //if (user != null)
            //{
            //    ViewBag.UserId = user.UserID;
            //    ViewBag.UserName = user.UserName;

            //    if (data != null)
            //    {
            //        ViewBag.Type = user.RoleType;
            //        ViewBag.FromAmountAuthorize = data.FromAmount;
            //        ViewBag.ToAmountAuthorize = data.ToAmount;
            //    }
            //    else
            //    {
            //        ViewBag.Type = user.RoleType;
            //        ViewBag.FromAmountAuthorize = 0;
            //        ViewBag.ToAmountAuthorize = 0;
            //    }
            //}
            ExpenseVoucherMasterVM obj = new ExpenseVoucherMasterVM();
            return View(obj);
        }

        public ActionResult ManageExVouchers()
        {
            return View();
        }

        public ActionResult ManageExpenseVoucher()
        {
            var user = _sessionProvider.SessionCurrentUserDetail;

            //var data = _fMSSetup.GetAllData().Where(x => x.RoleID == user.RoleId).FirstOrDefault();
            ////var xx = _fMSExpenseVoucherService.getAllParentVoucherNumber((int)user.RoleId);
            //if (user != null)
            //{
            //    ViewBag.UserId = user.UserID;
            //    ViewBag.UserName = user.UserName;

            //    if (data != null)
            //    {
            //        ViewBag.Type = user.RoleType;
            //        ViewBag.FromAmountAuthorize = data.FromAmount;
            //        ViewBag.ToAmountAuthorize = data.ToAmount;
            //    }
            //    else
            //    {
            //        ViewBag.Type = user.RoleType;
            //        ViewBag.FromAmountAuthorize = 0;
            //        ViewBag.ToAmountAuthorize = 0;
            //    }
            //}
            ExpenseVoucherMasterVM obj = new ExpenseVoucherMasterVM();
            return View(obj);
        }

        public ActionResult CentralAccount(int? id)
        {
            return View();
        }

        public ActionResult ExpenseVoucher(int? Id, string flag)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (Id > 0)
            {
                ViewBag.ExpenseId = Id;
                ViewBag.EntryType = flag;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }
        public ActionResult ExpenseVoucherII(int? Id, string flag)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (Id > 0)
            {
                ViewBag.ExpenseId = Id;
                ViewBag.EntryType = flag;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }

        public ActionResult ExpVoucher(int? Id, string flag)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (Id > 0)
            {
                ViewBag.ExpenseId = Id;
                ViewBag.EntryType = flag;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }

        public ActionResult ExpVoucherDetail(int? id)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (id > 0)
            {
                ViewBag.VoucherCode = id;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }

        public ActionResult ExpenseVoucherDetail(int? Id, string flag)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (Id > 0)
            {
                ViewBag.ExpenseId = Id;
                ViewBag.EntryType = flag;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }

        public ActionResult GetAllExpenseVoucherDetails([DataSourceRequest]DataSourceRequest request, string VoucherNumber, DateTime? VoucherDate, int? VendorId)
        {
            //var data = _fMSExpenseVoucherService.GetAllExpenseVoucherDetails(VoucherNumber, VoucherDate, VendorId, (int) _sessionProvider.SessionCurrentUserDetail.RoleId).ToDataSourceResult(request);
            var data = _fMSExpenseVoucherService.GetExpenseVoucherDetailsAsDataSource(request, new ExpenseVoucherMasterVM { VoucherDate = VoucherDate, ContractorVendorCode = VendorId, RoleId = _sessionProvider.SessionCurrentUserDetail.RoleId });
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        //added by skumar
        public ActionResult GetExpenseVoucherDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetExpenseVoucherListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ReadExpenseVoucherDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            var data = _fMSExpenseVoucherService.ReadExpenseVoucherDetailsAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPaymentVoucherMasterAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var data = _fMSPaymentVoucherVendorService.GetPaymentVoucherMasterAsDataSource(request, voucher);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPaymentVoucherDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var data = _fMSPaymentVoucherVendorService.GetPaymentVoucherDetailsAsDataSource(request, voucher);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetExpenseVoucherDetailByPaymentVoucherAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var data = _fMSPaymentVoucherVendorService.GetExpenseVoucherDetailByPaymentVoucherAsDataSource(request, voucher);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetVoucherDeductionDetailByExpenseVoucherAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var data = _fMSPaymentVoucherVendorService.GetVoucherDeductionDetailByExpenseVoucherAsDataSource(request, voucher);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Edit(int? Id)
        {
            if (Id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExpenseVoucherVM expenseVoucher = new ExpenseVoucherVM();
            expenseVoucher = this._fMSExpenseVoucherService.GetExpenseVoucher(Convert.ToInt32(Id), (int)_sessionProvider.SessionCurrentUserDetail.RoleId);
            if (expenseVoucher != null)
            {
                return View("ExpenseVoucher", expenseVoucher);// View(expenseVoucher);
            }
            else
            {
                return RedirectToAction("ExpenseVoucherIndex");
            }
        }
        public JsonResult GetExpenseVoucherByReferenceNumber(string ReferenceNumber)
        {
            var data = _fMSExpenseVoucherService.GetExpenseVoucherByRefrenceNumber(ReferenceNumber);
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetByReferenceNumberFMS(string ReferenceNumber)
        {
            var result = false;
            var data = _fMSExpenseVoucherService.GetByReferenceNumberFMS(ReferenceNumber);
            if (data == null)
                result = true;
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CreateExpenseVoucher(ExpenseVoucherVM expenseVoucher)
        {
            #region Check Current Year
            var isCurrentYear = CommonController.IsCurrentYear(new List<DateTime> { Convert.ToDateTime(expenseVoucher.ExpenseVoucherMasterVM.VoucherDate) });
            if (!isCurrentYear) return Json(isCurrentYear, JsonRequestBehavior.AllowGet);
            #endregion
            expenseVoucher = _fMSExpenseVoucherService.CreateExpenseVoucher(expenseVoucher, _sessionProvider.SessionCurrentUserDetail.UserID, (int)_sessionProvider.SessionCurrentUserDetail.RoleId);
            return Json(expenseVoucher, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveExpenseVoucherStatusAction(ExpenseVoucherVM expenseVoucher)
        {
            expenseVoucher = _fMSExpenseVoucherService.SaveExpenseVoucherStatusAction(expenseVoucher);
            return Json(expenseVoucher,JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveExpenseVoucher(ExpenseVoucherViewModel voucher)
        {
            voucher = _fMSExpenseVoucherService.SaveExpenseVoucher(voucher);
            var _Info = new ERPActionInformationVM
            {
                ActionType = "Expense Voucher Creation",
                ActionName = "CreateExpenseVoucher",
                ControllerName = "Payment",
                Description = "Expense Voucher Created",
                ReferenceId = voucher.ExpenseVoucherMasterVM.VoucherCode,
                ReferenceNo = voucher.ExpenseVoucherMasterVM.VoucherNumber
            };

            var sinfo = _commonService.SaveERPActionInformation(_Info);

            return Json(voucher, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveExpenseVoucherStatus(ExpenseVoucherViewModel voucher)
        {
            voucher = _fMSExpenseVoucherService.SaveExpenseVoucherStatus(voucher);
            return Json(voucher, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CreateExpenseVoucherII(ExpenseVoucherVM expenseVoucher)
        {
            expenseVoucher = _fMSExpenseVoucherService.CreateExpenseVoucherII(expenseVoucher);

            var _Info = new ERPActionInformationVM
            {
                ActionType = "Expense Voucher Creation",
                ActionName = "CreateExpenseVoucher",
                ControllerName = "Payment",
                Description = "Expense Voucher Created",
                ReferenceId = expenseVoucher.ExpenseVoucherMasterVM.VoucherCode,
                ReferenceNo = expenseVoucher.ExpenseVoucherMasterVM.VoucherNumber
            };

            var sinfo = _commonService.SaveERPActionInformation(_Info);

            return Json(expenseVoucher, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucher(int VoucherCode)
        {
            var data = _fMSExpenseVoucherService.GetExpenseVoucher(VoucherCode, (int)_sessionProvider.SessionCurrentUserDetail.RoleId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucherDetailByVoucherCode(int VoucherCode)
        {
            ExpenseVoucherVM data = _fMSExpenseVoucherService.GetExpenseVoucherDetailByVoucherCode(VoucherCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountSubHead(int ServiceCode)
        {
            object[] parameters = { ServiceCode };
            var data = _fMSExpenseVoucherService.GetAccountSubHead(parameters);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllExpenseVoucherNum()
        {
            var data = _fMSExpenseVoucherService.GetAllExpenseVoucherNum();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDepartmentDropDown()
        {
            var data = _fMSExpenseVoucherService.GetDepartmentDropDown();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetSubDepartmentListByDept(int? DepartmentId)
        {
            var data = _fMSExpenseVoucherService.GetSubDepartmentListByDept(DepartmentId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorCodeDropDown(int DepartmentId, bool IsProject)
        {
            var data = _fMSExpenseVoucherService.GetWorCodeDropDown(DepartmentId, IsProject);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAccountCodeDropDown(int? WorkCodeId)
        {
            var data = new System.Collections.Generic.List<ViewModel.ConfigurationVM>();
            if (WorkCodeId != null)
            {
                data = _fMSExpenseVoucherService.GetAccountCodeDropDown((int)WorkCodeId);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAccountCodeDropDownWithoutWorkCode()
        {
            var data = new System.Collections.Generic.List<ViewModel.ConfigurationVM>();
            int? WorkCodeId = null;
            if (WorkCodeId == null)
            {
                data = _fMSExpenseVoucherService.GetAccountCodeDropDown(WorkCodeId);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllSavedVendor()
        {
            var data = _fMSExpenseVoucherService.GetAllSavedVendor();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region  ############################# JournalVoucher #################################

        public ActionResult ManageJournalVoucher()
        {
            JournalVoucherMasterVM obj = new JournalVoucherMasterVM();
            return View(obj);
        }
        public ActionResult JournalVoucher(int? Id, string flag) //int? flag = 0
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (Id > 0)
            {
                ViewBag.JournalVoucherCode = Id;
                ViewBag.EntryType = flag;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }
        public ActionResult EditJournalVoucher(int? Id)
        {
            if (Id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            JournalVoucherVM journalvoucher = new JournalVoucherVM();
            journalvoucher = this._fMSJournalVoucherService.GetJournalVoucher(Convert.ToInt32(Id));
            if (journalvoucher != null)
            {
                return View("JournalVoucher", journalvoucher);
            }
            else
            {
                return RedirectToAction("ExpenseVoucherIndex");
            }
        }

        public JsonResult GetJournalVoucher(int VoucherCode)
        {
            var data = _fMSJournalVoucherService.GetJournalVoucher(VoucherCode);
            data.BankBranchVM = _fMSJournalVoucherService.GetAll<BankBranchNameListVM, BranchMaster>(xc => (bool)xc.IsActive).OrderBy(x => x.BranchName).ToList();//_ReceiptService.GetBankBranchMasterDetail();
            data.ModeOfPaymentVM = _fMSJournalVoucherService.GetAll<ConfigurationVM, Configuration>(xc => xc.ConfigType == "ModeOfPayment" && (xc.ConfigText == FMSConstant.PAYMENT_MODE_CHEQUE || xc.ConfigText == FMSConstant.PAYMENT_MODE_CASH || xc.ConfigText == FMSConstant.PAYMENT_MODE_RTGS)).OrderBy(x => x.ConfigText).ToList();
            data.PartyMasterVM = _fMSJournalVoucherService.GetAll<PartyMasterVM, PartyMaster>(xc => xc.IsActive == true && (xc.PartyTypeId == FMSConstant.PARTY_TYPE_VENDOR || xc.PartyTypeId == FMSConstant.PARTY_TYPE_CONTRACTOR)).OrderBy(x => x.PartyName).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // Here AccountCode would be get from Chat of Account controller(method : GetIntermediateDropDown) by passing Id 
        public JsonResult CreateJournalVoucher(JournalVoucherVM journalVoucher)
        {
            if (ModelState.IsValid)
            {
                journalVoucher = _fMSJournalVoucherService.CreateJournalVoucher(journalVoucher, _sessionProvider.SessionCurrentUserDetail.UserID);
                return Json(journalVoucher, JsonRequestBehavior.AllowGet);
            }
            return Json(ModelState, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ReverseEntryVoucher(int VoucherCode)
        {
            JournalVoucherVM journalVoucher = new JournalVoucherVM();
            if (ModelState.IsValid)
            {
                journalVoucher = _fMSJournalVoucherService.ReverseEntryVoucher(VoucherCode, _sessionProvider.SessionCurrentUserDetail.UserID);
                return Json(journalVoucher, JsonRequestBehavior.AllowGet);
            }
            return Json(ModelState, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAllJournalVoucherDetails([DataSourceRequest]DataSourceRequest request, JournalVoucherMasterVM jvm)
        {
            //var data = _fMSJournalVoucherService.GetAllJournalVoucherDetails(VoucherNumber, VoucherDate).ToDataSourceResult(request);
            var data = _fMSJournalVoucherService.GetJournalVoucherEntriesAsDataSouce(request, jvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetJournalVoucherMasterDataAsDataSource([DataSourceRequest]DataSourceRequest request, JournalVoucherViewModel jvm)
        {
            DataSourceResult data = _fMSJournalVoucherService.GetJournalVoucherMasterDataAsDataSource(request, jvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategoryAndHeadId(int branchId)
        {
            dynamic IdParts = new ExpandoObject();
            var LedgerId = _fMSJournalVoucherService.GetByOptions<BankBranchNameListVM, BranchMaster>(xc => xc.branchId == branchId).BranchLedgerId;
            var data = _fMSChartOfAccount.GetByOptions<COALedgerDetailVM, COALedgerDetail>(xc => xc.LedgerId == LedgerId);
            IdParts.CategoryId = data.AccountCategoryId;
            IdParts.HeadId = LedgerId;
            string dataHeads = Newtonsoft.Json.JsonConvert.SerializeObject(IdParts);
            return Json(dataHeads, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMOPCategoryAndHeadId()
        {
            dynamic IdParts = new ExpandoObject();
            var LedgerId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CashInHandId"]);
            var data = _fMSChartOfAccount.GetByOptions<COALedgerDetailVM, COALedgerDetail>(xc => xc.LedgerId == LedgerId);
            IdParts.CategoryId = data.AccountCategoryId;
            IdParts.HeadId = LedgerId;
            string dataHeads = Newtonsoft.Json.JsonConvert.SerializeObject(IdParts);
            return Json(dataHeads, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region  ############################# Payment Voucher Vendor #########################
        public JsonResult CreatePaymentVoucherVendor(PaymentVoucherVendorSaveVM paymentVoucherVendorVM)
        {
            if (ModelState.IsValid)
            {
                var data = _fMSPaymentVoucherVendorService.CreatePaymentVoucherVendor(paymentVoucherVendorVM, _sessionProvider.SessionCurrentUserDetail.UserID);
                var _Info = new ERPActionInformationVM
                {
                    ActionType = "Payment Voucher Creation",
                    ActionName = "CreateExpenseVoucher",
                    ControllerName = "Payment",
                    Description = "Payment Voucher Created",
                    ReferenceId = data.PaymentVoucherVendorMasterVM.VoucherCode,
                    ReferenceNo = data.PaymentVoucherVendorMasterVM.VoucherNumber
                };

                var sinfo = _commonService.SaveERPActionInformation(_Info);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            return Json(ModelState, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetVendorPaymentVoucher()
        {
            var data = _fMSPaymentVoucherVendorService.GetPaymentVoucherVendor();
            data.BankBranchVM = _fMSJournalVoucherService.GetAll<BankBranchNameListVM, BranchMaster>(xc => (bool)xc.IsActive).OrderBy(x => x.BranchName).ToList();//_ReceiptService.GetBankBranchMasterDetail();
            data.ModeOfPaymentVM = _fMSJournalVoucherService.GetAll<ConfigurationVM, Configuration>(xc => xc.ConfigType == "ModeOfPayment" && (xc.ConfigText == FMSConstant.PAYMENT_MODE_DD || xc.ConfigText == FMSConstant.PAYMENT_MODE_CHEQUE || xc.ConfigText == FMSConstant.PAYMENT_MODE_RTGS)).OrderBy(x => x.ConfigText).ToList();//_ReceiptService.GetBankBranchMasterDetail();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyDetailsByPartyId(int? partyId)
        {
            var data = _fMSPaymentVoucherVendorService.GetPartyDetailsByPartyId(partyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPaymentPartyDetails([DataSourceRequest] DataSourceRequest request)
        {
            var dataPartyList = _fMSPaymentVoucherVendorService.GetContractorDetails(request);
            return Json(dataPartyList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPartyDetailForPaymentAsDataSource([DataSourceRequest] DataSourceRequest request, PartyMasterVM party)
        {
            var dataPartyList = _fMSPaymentVoucherVendorService.GetPartyDetailForPaymentAsDataSource(request, party);
            return Json(dataPartyList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPartyDetailForPaymentHistoryAsDataSource([DataSourceRequest] DataSourceRequest request, PartyMasterVM party)
        {
            var dataPartyList = _fMSPaymentVoucherVendorService.GetPartyDetailForPaymentHistoryAsDataSource(request, party);
            return Json(dataPartyList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllVendor()
        {
            //var data = _fMSPaymentVoucherVendorService.GetAllVendor();
            //return Json(data, JsonRequestBehavior.AllowGet);
            return null;
        }

        public JsonResult GetProject(int WorkCode)
        {
            //dynamic ProjectData = new List<ExpandoObject>();
            //var data = _fMSExpenseVoucherService.GetProject(WorkCode);
            //foreach (var item in data)
            //{
            //    dynamic Project = new ExpandoObject();
            //    Project.pro_ProjectId = item.pro_ProjectId;
            //    Project.pro_Name = item.pro_Name;
            //    ProjectData.Add(Project);
            //}
            //string ProjectResultData = Newtonsoft.Json.JsonConvert.SerializeObject(ProjectData);

            //return Json(ProjectResultData, JsonRequestBehavior.AllowGet);
            return null;
        }

        public JsonResult GetProjectBalance(int WorkCode, int? ProjectId, int? DepartId)
        {
            dynamic ProjectData = new List<ExpandoObject>();
            decimal result = decimal.Zero;
            if (ProjectId == null)
            {
                ProjectId = 0;
            }
            if (DepartId == null)
            {
                DepartId = 0;
            }
            var data = _fMSExpenseVoucherService.GetProjectBalance(WorkCode, (int)ProjectId);
            if (ProjectId == null || ProjectId == 0)
            {
                foreach (var item in data)
                {
                    if (item.DepartmentId == DepartId)
                    {
                        //result += (decimal)item.BudgetAmount;
                        result = (decimal)item.WorkCodeBudgetBalance;
                    }
                }
            }
            else
            {
                foreach (var item in data)
                {
                    if (item.ProjectId == ProjectId && item.DepartmentId == DepartId)
                    {
                        // result += (decimal)item.BudgetAmount;
                        result += (decimal)item.ProjectBudgetBalance;
                    }
                    else
                    {
                        result = (decimal)item.WorkCodeBudgetBalance;
                    }
                }
            }

            string ProjectResultData = Newtonsoft.Json.JsonConvert.SerializeObject(result);

            return Json(ProjectResultData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentDetail(int VendorCode)
        {
            return Json(_fMSPaymentVoucherVendorService.GetPaymentDetail(VendorCode), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentDetailByParty(PaymentVoucherVendorMasterVM pvvm)
        {
            List<PaymentVoucherVendorDetailsVM> payment = _fMSPaymentVoucherVendorService.GetPaymentDetailByParty(pvvm);
            return Json(payment, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentVoucherVendorDetails(int ExpenseVoucherNumber)
        {
            var data = _fMSPaymentVoucherVendorService.GetPaymentVoucherVendorDetail(ExpenseVoucherNumber);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region  ############################# PaymentVoucher #################################
        public ActionResult PaymentVoucher()
        {
            return View();
        }

        public ActionResult PayExpenseVoucher()
        {
            return View();
        }

        public ActionResult PaymentVoucherReport()
        {
            return View();
        }

        public ActionResult VoucherReport()
        {
            return View();
        }
        public JsonResult GetAllPaymentVoucherOtherNum()
        {
            var data = _fMSPaymentVoucherOtherService.GetAllPaymentVoucherOtherNum();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetAllPaymentVoucherOther([DataSourceRequest]DataSourceRequest request)
        {
            var data = _fMSPaymentVoucherOtherService.GetAllPaymentVoucherOtherNum().ToDataSourceResult(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CreatePaymentVoucherOther(PaymentVoucherOtherVM paymentVoucherOther)
        {
            if (ModelState.IsValid)
            {
                paymentVoucherOther = _fMSPaymentVoucherOtherService.CreatePaymentVoucherOther(paymentVoucherOther, _sessionProvider.SessionCurrentUserDetail.UserID);
                return Json(paymentVoucherOther, JsonRequestBehavior.AllowGet);
            }
            return Json(ModelState, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPaymentVoucherOther(int VoucherCode)
        {
            var data = _fMSPaymentVoucherOtherService.GetPaymentVoucherOther(VoucherCode);
            data.BankNameListVM = _fMSPaymentVoucherOtherService.GetAll<BankNameListVM, BankMaster>(xc => (bool)xc.IsActive);
            data.BankBranchVM = _fMSPaymentVoucherOtherService.GetAll<BankBranchNameListVM, BranchMaster>(xc => (bool)xc.IsActive && xc.BranchLedgerId != null);
            data.COALedgerDetailVM = _fMSChartOfAccount.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountCategoryId != null && x.AccountHeadId == null); // && x.AccountCategoryId ==5
            //var getVendorAll = _fMSPaymentVoucherVendorService.GetAllVendor();
            //data.ContractorVM = getVendorAll;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllHeadDropDown()
        {
            var AccountHead = _fMSChartOfAccount.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountCategoryId != null && x.AccountHeadId == null && x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_EXPENSE);

            return Json(AccountHead, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region ############################# Vocher RTGS [Lock Generation] ##################
        public ActionResult ManageChequeDispatch()
        {
            return View();
        }

        public ActionResult ChequeDispatch(int Id)
        {
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult ChequeDispatched(int Id)
        {
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult LockVouchers()
        {
            return View();
        }

        public ActionResult ManageLockedVouchers(int? Id)
        {
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult ManageChequeIssueRTGSDispatch()
        {
            return View();
        }

        public ActionResult BankWiseRTGS()
        {
            return View();
        }

        public ActionResult ViewChequeIssueRTGSDispatch(int Id)
        {
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult RTGSV()
        {
            //ViewBag.Id = Id;
            return View();
        }

        public ActionResult DispatchChequeIssuedForRTGS(int Id)
        {
            ViewBag.Id = Id;
            return View();
        }

        public ActionResult AddRemoveVouchers(int? Id)
        {
            ViewBag.Id = Id;
            return View();
        }

        public JsonResult GetAllLockIds()
        {
            return Json(_fMSPaymentVoucherVendorService.GetAllLockIds(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllPaymentVoucherVendorMasters(int bankId, int branchId)
        {
            var bankWiseRTGSVM = new BankWiseRTGSVM { BankId = bankId, BranchId = branchId };
            return Json(_fMSPaymentVoucherVendorService.GetPaymentDetailsByBank(bankWiseRTGSVM), JsonRequestBehavior.AllowGet);
        }

        public ActionResult UpdateChequeIssueRTGSDispatch(BankWiseRTGSVM bankWiseRTGSVM)
        {
            var data = _fMSPaymentVoucherVendorService.UpdateChequeIssueRTGSDispatch(bankWiseRTGSVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetChequeIssueRTGSDispatch([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fMSPaymentVoucherVendorService.GetChequeIssueRTGSDispatch(request);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetRTGSChequeDispatchAsDataSource([DataSourceRequest] DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var data = _fMSPaymentVoucherVendorService.GetRTGSChequeDispatchAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPaymentDispatchDataAsDataSource([DataSourceRequest] DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var data = _fMSPaymentVoucherVendorService.GetPaymentDispatchDataAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetChequeIssueRTGSDispatchByID(int Id)
        {
            var data = _fMSPaymentVoucherVendorService.GetChequeIssueRTGSDispatchByID(Id);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentDetailsByBank(int bankId, int branchId, DateTime fromDate, DateTime toDate)
        {
            var bankWiseRTGSVM = new BankWiseRTGSVM { BankId = bankId, BranchId = branchId, FromDate = fromDate, ToDate = toDate };
            var data = _fMSPaymentVoucherVendorService.GetPaymentDetailsByBank(bankWiseRTGSVM);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GenerateLockIdForVouchers(List<PaymentVoucherVendorMasterVM> paymentVoucherVendorMasterLst)
        {
            var data = _fMSPaymentVoucherVendorService.GenerateLockIdForVouchers(paymentVoucherVendorMasterLst, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateChequePaymentVouchers(BankWiseRTGSVM bankWiseRTGSVM)
        {
            var data = _fMSPaymentVoucherVendorService.UpdateChequePaymentVouchers(bankWiseRTGSVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateChequeRTGSDispatchData(List<PaymentVoucherVendorMasterVM> PaymentVoucherVendorMastersVM)
        {
            var data = _fMSPaymentVoucherVendorService.UpdateChequeRTGSDispatchData(PaymentVoucherVendorMastersVM, _sessionProvider.SessionCurrentUserDetail.UserID); ;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion

        public JsonResult GetWorkCodeListByPartyId(DropDownVM ddvm)
        {
            List<DropDownVM> list = _fMSExpenseVoucherService.GetWorkCodeListByPartyId(ddvm);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetExpensePartyDetailsAsDataSource([DataSourceRequest] DataSourceRequest request, PartyMasterVM pmvm)
        {
            //var id = pmvm.PartyId;
            //var dataPartyList = _fMSExpenseVoucherService.GetAll<PartyMasterVM, PartyMaster>(x => x.IsActive == true && (x.PartyTypeId == (int)PartyTypeIds.Contractor || x.PartyTypeId == (int)PartyTypeIds.Vendor) && (id==0 || x.PartyId==id));
            //return Json(dataPartyList.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            var list = _fMSExpenseVoucherService.GetExpensePartyDetailsAsDataSource(request, pmvm);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPartyCodeDetailsAsDataSource([DataSourceRequest] DataSourceRequest request, PartyMasterVM pmvm)
        {
            var list = _fMSExpenseVoucherService.GetPartyCodeDetailsAsDataSource(request, pmvm);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInvoiceDropDownListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult result = _fMSExpenseVoucherService.GetInvoiceDropDownListAsDataSource(request,model);
            return Json(result,JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInvoiceDetailInfoByInvoiceCode(ExpenseVoucherViewModel model)
        {
            model = _fMSExpenseVoucherService.GetInvoiceDetailInfoByInvoiceCode(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetDocumentList([DataSourceRequest]DataSourceRequest request, string docType, int? Id)
        {
            var data = _fMSExpenseVoucherService.GetDocumentList(request, docType, Id);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBookingDetailsById(int? bookingId)
        {
            //var data = _fMSExpenseVoucherService.GetBookingDetailsById(bookingId);
            //return Json(data, JsonRequestBehavior.AllowGet);
            return null;
        }
        public ActionResult GetBookingList([DataSourceRequest]DataSourceRequest request)
        {
            //var booking = _fMSExpenseVoucherService.GetBookingList(request);
            //return Json(booking, JsonRequestBehavior.AllowGet);
            return null;
        }
        public ActionResult GetBookingInvoiceList([DataSourceRequest]DataSourceRequest request, int? bookingId)
        {
            //var booking = _fMSExpenseVoucherService.GetBookingInvoiceList(request, bookingId);
            //return Json(booking, JsonRequestBehavior.AllowGet);
            return null;
        }
        public ActionResult GetInvoiceDetails(int? invoiceId)
        {
            //var booking = _fMSExpenseVoucherService.GetInvoiceDetails(invoiceId);
            //return Json(booking, JsonRequestBehavior.AllowGet);
            return null;
        }
        public ActionResult GetInvoiceOtherDeductionDetails(int? invoiceId)
        {
            //var booking = _fMSExpenseVoucherService.GetInvoiceOtherDeductionDetails(invoiceId);
            //return Json(booking, JsonRequestBehavior.AllowGet);
            return null;
        }

        public ActionResult GetExpenseDeductionList(int? ExpId)
        {
            var booking = _fMSExpenseVoucherService.GetExpenseDeductionList(ExpId);
            return Json(booking, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetOtherDeductionTypeList()
        {
            var booking = _fMSSetup.GetOtherDeductionTypeList();
            return Json(booking, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveExpenseVoucherByBookingId(ExpenseVoucherDeductionVM model)
        {
            //#region Check Current Year
            ////model.VoucherDate = DateTime.Now;
            //var isCurrentYear = CommonController.IsCurrentYear(new List<DateTime> { Convert.ToDateTime(model.VoucherDate) });
            //if (!isCurrentYear) return Json(isCurrentYear, JsonRequestBehavior.AllowGet);
            //#endregion
            //try
            //{

            //    var flag = ReturnType.None;
            //    ExpenseVoucherVM mergeExpense = null;
            //    if (model.VoucherCode > 0)
            //    {
            //        flag = _fMSExpenseVoucherService.UpdateBookingExpenseVoucher(model, _sessionProvider.SessionCurrentUserDetail.UserID, _sessionProvider.SessionCurrentUserDetail.RoleId);
            //    }
            //    else
            //    {
            //        flag = _fMSExpenseVoucherService.MergeExpenseVoucher(model, _sessionProvider.SessionCurrentUserDetail.UserID, _sessionProvider.SessionCurrentUserDetail.RoleId);
            //    }
            //    return Json(flag, JsonRequestBehavior.AllowGet);
            //}
            //catch (Exception ex)
            //{
            //    throw (ex);
            //}
            return null;
        }
        public ActionResult GetBookingWorkCodeList([DataSourceRequest]DataSourceRequest request, int? bookingId)
        {
            //var booking = _fMSExpenseVoucherService.GetBookingWorkCodeList(request, bookingId);
            //return Json(booking, JsonRequestBehavior.AllowGet);
            return null;
        }
        public JsonResult GetWorkCircleDropDownList()
        {
            var list = _fMSExpenseVoucherService.GetWorkCircleDropDownList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorCodeDropDownBySubDept(int? workCircleId)
        {
            var data = _fMSExpenseVoucherService.GetWorCodeDropDownBySubDept(workCircleId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorkCodeBudgetBalance(int? workcodeId)
        {
            var data = _fMSExpenseVoucherService.GetWorkCodeBudgetBalance(workcodeId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ViewExpenseVoucher(int? VoucherCode)
        {
            var expense = new ExpenseVoucherVM();
            var data = _fMSExpenseVoucherService.ViewExpenseVoucher(VoucherCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Voucher(int? Id, string flag)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (Id > 0)
            {
                ViewBag.ExpenseId = Id;
                ViewBag.EntryType = flag;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }
        //public ActionResult ExpenseVoucher(int? Id, string flag)
        //{
        //    var user = _sessionProvider.SessionCurrentUserDetail;
        //    if (Id > 0)
        //    {
        //        ViewBag.ExpenseId = Id;
        //        ViewBag.EntryType = flag;
        //        ViewBag.UserId = user.UserID;
        //        ViewBag.UserName = user.UserName;
        //    }
        //    return View();
        //}
        public ActionResult EditVoucher(int? id)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (id > 0)
            {
                ViewBag.VoucherCode = id;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }
        public ActionResult VoucherDetail(int? id)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (id > 0)
            {
                ViewBag.VoucherCode = id;
                ViewBag.UserId = user.UserID;
                ViewBag.UserName = user.UserName;
            }
            return View();
        }

        public ActionResult ManageInvoice()
        {
            return View();
        }

        public ActionResult Invoice(int? id)
        {
            if(id != null && id > 0)
            {
                ViewBag.InvoiceId = id;
            }
            return View();
        }

        public ActionResult InvoiceV(int? id)
        {
            if (id != null && id > 0)
            {
                ViewBag.InvoiceId = id;
                return View();
            }
            else
            {
                return RedirectToAction("Invoice");
            }
        }

        public ActionResult GetDropDownLockIdListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownVM ddvm)
        {
            var booking = _fMSPaymentVoucherVendorService.GetDropDownLockIdListAsDataSource(request, ddvm);
            return Json(booking, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownDepartmentListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownVM ddvm)
        {
            var data = _fMSExpenseVoucherService.GetDropDownDepartmentListAsDataSource(request, ddvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDropDownDivisionListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownVM ddvm)
        {
            var data = _fMSExpenseVoucherService.GetDropDownDivisionListAsDataSource(request, ddvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownPartyMasterListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownVM ddvm)
        {
            var data = _fMSExpenseVoucherService.GetDropDownPartyMasterListAsDataSource(request, ddvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownWorkCodeListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownVM ddvm)
        {
            var data = _fMSExpenseVoucherService.GetDropDownWorkCodeListAsDataSource(request, ddvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveRTGSChequeStatusInfo(RTGSPaymentViewModel model)
        {
            ResponseViewModel _response = _fMSPaymentVoucherVendorService.SaveRTGSChequeStatusInfo(model);
            return Json(_response, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownPaymentVoucherListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownVM ddvm)
        {
            var data = _fMSPaymentVoucherVendorService.GetDropDownPaymentVoucherListAsDataSource(request, ddvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaidVoucherReportListByIdAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            var data = _fMSPaymentVoucherVendorService.GetPaidVoucherReportListByIdAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInfoDetailAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectInfoViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetProjectInfoDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDeductionDetailAsDataSource([DataSourceRequest]DataSourceRequest request, DeductionViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetDeductionDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountCodeDetailAsDataSource([DataSourceRequest]DataSourceRequest request, AccountCodeViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetAccountCodeDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTaxDeductionCodeAsDataSource([DataSourceRequest]DataSourceRequest request, AccountCodeViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetTaxDeductionCodeAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownExpenseVoucherAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetDropDownExpenseVoucherAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownExVoucherDetailAsDataSource([DataSourceRequest]DataSourceRequest request, ExpenseVoucherDetailsVM model)
        {
            var data = _fMSExpenseVoucherService.GetDropDownExVoucherDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownPartyMasterAsDataSource([DataSourceRequest]DataSourceRequest request, PartyMasterVM model)
        {
            var data = _fMSExpenseVoucherService.GetDropDownPartyMasterAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownCOALedgerDetailAsDataSource([DataSourceRequest]DataSourceRequest request, COALedgerDetailVM model)
        {
            var data = _fMSExpenseVoucherService.GetDropDownCOALedgerDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownDepartmentDivisionAsDataSource([DataSourceRequest]DataSourceRequest request, WorkCircleMasterVM model)
        {
            var data = _fMSExpenseVoucherService.GetDropDownDepartmentDivisionAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDropDownProjectByIdAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectInfoViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetDropDownProjectByIdAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownAccountHeadAsDataSource([DataSourceRequest]DataSourceRequest request, AccountCodeViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetDropDownAccountHeadAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownAccountHeadAsList(AccountCodeViewModel model)
        {
            List<AccountCodeViewModel> data = _fMSExpenseVoucherService.GetDropDownAccountHeadAsList(model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDropDownAccountHeadAsListWithoutWC(AccountCodeViewModel model)
        {
            List<AccountCodeViewModel> data = _fMSExpenseVoucherService.GetDropDownAccountHeadAsListWithoutWC(model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDropDownIncomeTaxTypeAsList(AccountCodeViewModel model)
        {
            List<AccountCodeViewModel> data = _fMSExpenseVoucherService.GetDropDownIncomeTaxTypeAsList(model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDropDownDeductionTypeAsList(AccountCodeViewModel model)
        {
            List<AccountCodeViewModel> data = _fMSExpenseVoucherService.GetDropDownDeductionTypeAsList(model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManagePartyChequeDispatch()
        {
            return View();
        }

        public ActionResult ManageAuthorityChequeDispatch()
        {
            return View();
        }

        public ActionResult GetPartyChequeDispatchAsDataSource([DataSourceRequest] DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var data = _fMSPaymentVoucherVendorService.GetPartyChequeDispatchAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentVoucherDetailByVoucherCode(ChequeDispatchViewModel model)
        {
            ChequeDispatchViewModel data = _fMSPaymentVoucherVendorService.GetPartyChequeDetailById(model);
            //var amt = Utility.ConvertNumberIntoWords((Int64)_amount);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucherDataByVoucherCode(ExpenseVoucherViewModel voucher)
        {
            var data = _fMSExpenseVoucherService.GetExpenseVoucherDataByVoucherCode(voucher);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PaymentVoucherOrderwise()
        {
            return View();
        }

        public ActionResult GetExpenseVoucherList([DataSourceRequest] DataSourceRequest request)
        {
            var expList = _fMSPaymentVoucherVendorService.GetExpenseVoucherList(request);
            return Json(expList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentDetailByExpId(int? ExpId)
        {
            return Json(_fMSPaymentVoucherVendorService.GetPaymentDetailByExpId(ExpId), JsonRequestBehavior.AllowGet);
        }
        public void DownloadPdf(string rdlcFileName, string fileName, ReportDataSource rdpReportModel)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();
                viewer.LocalReport.Refresh();
                var ReportPath = Server.MapPath(@"\Reports\") + rdlcFileName;
                viewer.LocalReport.ReportPath = ReportPath;
                viewer.LocalReport.DataSources.Add(rdpReportModel);
                viewer.LocalReport.EnableHyperlinks = true;
                viewer.LocalReport.DisplayName = fileName;

                byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                HttpContext.Response.Buffer = true;
                HttpContext.Response.Clear();
                HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + fileName + ".pdf");
                HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public ActionResult DownloadNoidaRTGSChequeUsingRDLC(int? Id)
        {
            var chequelist = new List<ChequeDispatchViewModel>();
            ChequeDispatchViewModel cheque = new ChequeDispatchViewModel
            {
                ID = Id.Value
            };
            cheque = _fMSPaymentVoucherVendorService.GetDispatchedChequeDataById(cheque);
            chequelist.Add(cheque);
            ReportDataSource datasource = new ReportDataSource("AuthorityChequePrint", chequelist);
            DownloadPdf(RDLCReportName.NoidaAuthorityCheque, "NoidaRTGSCheque", datasource);
            //ReportDataSource datasource = new ReportDataSource("ChequeDispatchDataSet", chequelist);
            //DownloadPdf(RDLCReportName.AuthorityChequePrint, "NoidaRTGSCheque", datasource);
            return null;
        }

        public ActionResult DownloadDispatchedChequeUsingRDLC(int? Id)
        {
            var chequelist = new List<ChequeDispatchViewModel>();
            ChequeDispatchViewModel cheque = new ChequeDispatchViewModel
            {
                ID = Id.Value
            };
            cheque = _fMSPaymentVoucherVendorService.GetDispatchedChequeDataById(cheque);
            chequelist.Add(cheque);
            ReportDataSource datasource = new ReportDataSource("ChequeDispatchDataSet", chequelist);
            DownloadPdf(RDLCReportName.AuthorityChequePrint,"NoidaRTGSCheque", datasource);
            return null;
        }

        public JsonResult GetBankListAsDataSource([DataSourceRequest] DataSourceRequest request, BankMasterVM model)
        {
            DataSourceResult banklist = _fMSPaymentVoucherVendorService.GetBankListAsDataSource(request,model);
            return Json(banklist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBanksBranchListAsDataSource([DataSourceRequest] DataSourceRequest request, BranchMasterVM model)
        {
            DataSourceResult banklist = _fMSPaymentVoucherVendorService.GetBanksBranchListAsDataSource(request, model);
            return Json(banklist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePaymentVoucherData(PaymentVoucherViewModel model)
        {
            if (ModelState.IsValid)
            {
                model = _fMSPaymentVoucherVendorService.SavePaymentVoucherData(model);
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            return Json(ModelState, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Cancel_RegenerateCheque(PaymentVoucherVendorMasterVM model)
        {
            model = _fMSPaymentVoucherVendorService.Cancel_RegenerateCheque(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPaymentDispatchMasterDetail(PaymentVoucherViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.GetPaymentDispatchMasterDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpVoucherListForPaymentByType(PaymentVoucherViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.GetExpVoucherListForPaymentByType(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetExpenseVoucherHistoryAsDataSource([DataSourceRequest] DataSourceRequest request, PaymentVoucherViewModel model)
        {
            DataSourceResult voucherhistory = _fMSPaymentVoucherVendorService.GetExpenseVoucherHistoryAsDataSource(request, model);
            return Json(voucherhistory, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetPaymentVoucherVendorDetails(int ExpenseVoucherNumber)
        //{
        //    var data = _fMSPaymentVoucherVendorService.GetPaymentVoucherVendorDetail(ExpenseVoucherNumber);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}
        public JsonResult GetPaidPaymentVoucherDetails(PaymentVoucherViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.GetPaidPaymentVoucherDetails(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SavePaymentDispatchVouchers(PaymentVoucherViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.SavePaymentDispatchVouchers(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentVouchersForDispatch(PaymentVoucherViewModel model)
        {
            //var bankWiseRTGSVM = new BankWiseRTGSVM { BankId = bankId, BranchId = branchId, FromDate = fromDate, ToDate = toDate };
            model = _fMSPaymentVoucherVendorService.GetPaymentVouchersForDispatch(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYearList(FinancialYearVM fyvm)
        {
            List<FinancialYearVM> fylist = _fMSExpenseVoucherService.GetFinancialYearList(fyvm);
            return Json(fylist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult WorkCodeExpenseDetail()
        {
            return View();
        }

        public JsonResult GetExpenseDetailByWorkCodeAsDataSource([DataSourceRequest] DataSourceRequest request, VoucherMasterViewModel model)
        {
            DataSourceResult list = _fMSPaymentVoucherVendorService.GetExpenseDetailByWorkCodeAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetExpenseVoucherVenderDetailsByVoucherCode([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            var data = _fMSExpenseVoucherService.GetExpenseVoucherVenderDetailsByVoucherCode(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VoucherHistory()
        {
            return View();
        }

        public ActionResult CancelCheque()
        {
            return View();
        }
        public ActionResult UpdateInfo()
        {
            return View();
        }

        public ActionResult ChangeRequest()
        {
            return View();
        }

        public JsonResult GetChequeListByTypeAsDataSource([DataSourceRequest]DataSourceRequest request, ChequeDispatchViewModel model)
        {
            DataSourceResult data = _fMSPaymentVoucherVendorService.GetChequeListByTypeAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveChequeCancellationInfo(ChequeDispatchViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.SaveChequeCancellationInfo(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetChangeRequestTypeAsDataSource([DataSourceRequest]DataSourceRequest request, ChangeRequestViewModel model)
        {
            DataSourceResult data = _fMSPaymentVoucherVendorService.GetChangeRequestTypeAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveChangeRequest(ChangeRequestViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.SaveChangeRequest(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLockedVoucherListAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            DataSourceResult data = _fMSPaymentVoucherVendorService.GetLockedVoucherListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPaymentVoucherListForRTGSLockAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            DataSourceResult data = _fMSPaymentVoucherVendorService.GetPaymentVoucherListForRTGSLockAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentVoucherListByLockIdAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel model)
        {
            DataSourceResult data = _fMSPaymentVoucherVendorService.GetPaymentVoucherListByLockIdAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateLockedPaymentVouchers(List<VoucherMasterViewModel> vouchers)
        {
            ActionResponseVM data = _fMSPaymentVoucherVendorService.UpdateLockedPaymentVouchers(vouchers);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UpdatePaymentVoucher()
        {
            return View();
        }

        public JsonResult GetPaymentVoucherListAsDataSource([DataSourceRequest] DataSourceRequest request, VoucherMasterViewModel model)
        {
            DataSourceResult voucherlist = _fMSPaymentVoucherVendorService.GetPaymentVoucherListAsDataSource(request, model);
            return Json(voucherlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdatePaymentVoucherMasterDetail(List<VoucherMasterViewModel> vouchers)
        {
            ActionResponseVM data = _fMSPaymentVoucherVendorService.UpdatePaymentVoucherMasterDetail(vouchers);
            foreach (var item in vouchers)
            {
                var _Info = new ERPActionInformationVM
                {
                    ActionType = "Payment Voucher Modification",
                    ActionName = "UpdatePaymentVoucherMasterDetail",
                    ControllerName = "Payment",
                    Description = "Payment Voucher Modified",
                    ReferenceId = item.VoucherCode,
                    ReferenceNo = item.VoucherNumber
                };

                var sinfo = _commonService.SaveERPActionInformation(_Info);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateExpenseVoucherMasterDetail(List<VoucherMasterViewModel> vouchers)
        {
            ActionResponseVM data = _fMSExpenseVoucherService.UpdateExpenseVoucherMasterDetail(vouchers);
            foreach(var item in vouchers)
            {
                var _Info = new ERPActionInformationVM
                {
                    ActionType = "Expense Voucher Modification",
                    ActionName = "UpdateExpenseVoucherMasterDetail",
                    ControllerName = "Payment",
                    Description = "Expense Voucher Modified",
                    ReferenceId = item.VoucherCode,
                    ReferenceNo = item.VoucherNumber
                };

                var sinfo = _commonService.SaveERPActionInformation(_Info);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ContractBond()
        {
            return View();
        }

        public ActionResult UpdateContractBond()
        {
            return View();
        }

        public ActionResult ManageContractBond()
        {
            return View();
        }

        public JsonResult GetContractBondsAsDataSource([DataSourceRequest] DataSourceRequest request, ContractBondViewModel model)
        {
            DataSourceResult voucherlist = _fMSPaymentVoucherVendorService.GetContractBondsAsDataSource(request, model);
            return Json(voucherlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveContractBond(ContractBondViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.SaveContractBond(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateContractBondDetail(List<ContractBondViewModel> bondlist)
        {
            int flag = _fMSPaymentVoucherVendorService.UpdateContractBondDetail(bondlist);
            return Json(flag, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CAReport()
        {
            return View();
        }

        public JsonResult GetPaymentReportForCAAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fMSPaymentVoucherVendorService.GetPaymentReportForCAAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentVoucherByTypeAsDataSource([DataSourceRequest] DataSourceRequest request, VoucherMasterViewModel model)
        {
            DataSourceResult voucherlist = _fMSPaymentVoucherVendorService.GetPaymentVoucherByTypeAsDataSource(request, model);
            return Json(voucherlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PrintExpVoucher()
        {
            return View();
        }

        public JsonResult GetExpenseVoucherDataForVoucherPrint(ExpenseVoucherViewModel voucher)
        {
            ExpenseVoucherViewModel data = _fMSExpenseVoucherService.GetExpenseVoucherDataForVoucherPrint(voucher);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDeductionTypeListAsDataSource([DataSourceRequest] DataSourceRequest request, AccountCodeViewModel model)
        {
            DataSourceResult data = _fMSExpenseVoucherService.GetDeductionTypeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeListAsDataSource([DataSourceRequest] DataSourceRequest request, WorkCodeVM model)
        {
            DataSourceResult data = _fMSExpenseVoucherService.GetWorkCodeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Cancellation()
        {
            return View();
        }

        public JsonResult SaveCancellationDetail(List<VoucherMasterViewModel> vouchers)
        {
            ActionResponseVM data = _fMSPaymentVoucherVendorService.SaveCancellationDetail(vouchers);
            foreach (var item in vouchers)
            {
                var _Info = new ERPActionInformationVM
                {
                    ActionType = "Payment Voucher Modification",
                    ActionName = "SaveCancellationDetail",
                    ControllerName = "Payment",
                    Description = "Payment Voucher Modified/Cancelled",
                    ReferenceId = item.VoucherCode,
                    ReferenceNo = item.VoucherNumber
                };

                var sinfo = _commonService.SaveERPActionInformation(_Info);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucherDeductionListAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherMasterViewModel vouchers)
        {
            DataSourceResult result = _fMSExpenseVoucherService.GetExpenseVoucherDeductionListAsDataSource(request, vouchers);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveExpenseVoucherDeduction(List<DeductionViewModel> deductions)
        {
            ActionResponseVM data = _fMSPaymentVoucherVendorService.SaveExpenseVoucherDeduction(deductions);
            foreach (var item in deductions)
            {
                var _Info = new ERPActionInformationVM
                {
                    ActionType = "Expense Voucher Modification",
                    ActionName = "SaveExpenseVoucherDeduction",
                    ControllerName = "Payment",
                    Description = "Expense Voucher Deduction Changes",
                    ReferenceId = item.ExpenseVoucherId,
                    ReferenceNo = item.DeductionName
                };

                var sinfo = _commonService.SaveERPActionInformation(_Info);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageCashVoucher()
        {
            return View();
        }

        public ActionResult CashVoucher()
        {
            return View();
        }

        public JsonResult GetCashVoucherDetailAsDataSource([DataSourceRequest]DataSourceRequest request, CashVoucherViewModel vouchers)
        {
            DataSourceResult result = _fMSCashVoucherService.GetCashVoucherDetailAsDataSource(request, vouchers);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCashPaymentDetailAsDataSource([DataSourceRequest]DataSourceRequest request, CashVoucherViewModel vouchers)
        {
            DataSourceResult result = _fMSCashVoucherService.GetCashPaymentDetailAsDataSource(request, vouchers);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveCashVoucher(CashVoucherMasterVM voucher)
        {
            voucher = _fMSCashVoucherService.SaveCashVoucherDetail(voucher);
            return Json(voucher, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateCashPaymentAndBalance(CashVoucherViewModel voucher)
        {
            voucher = _fMSCashVoucherService.UpdateCashPaymentAndBalance(voucher);
            return Json(voucher, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectPartyDetailAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ProjectPartyDetailVM model)
        {
            DataSourceResult result = _fMSExpenseVoucherService.GetProjectPartyDetailAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPartyDetailsForExpenseVoucherAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ProjectPartyDetailVM model)
        {
            DataSourceResult result = _fMSExpenseVoucherService.GetPartyDetailsForExpenseVoucherAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectWorkCodeBudgetDetailAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ExpenseVoucherWorkDetailsRelationVM model)
        {
            DataSourceResult result = _fMSExpenseVoucherService.GetProjectWorkCodeBudgetDetailAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucherMasterByVoucherCode(int VoucherCode)
        {
            ExpenseVoucherMasterVM _VoucherMaster = _fMSExpenseVoucherService.GetExpenseVoucherMasterByVoucherCode(VoucherCode);
            return Json(_VoucherMaster, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucherMasterDetailByVoucherCode(int VoucherCode)
        {
            List<ExpenseVoucherDetailsVM> _VoucherDetail = _fMSExpenseVoucherService.GetExpenseVoucherMasterDetailByVoucherCode(VoucherCode);
            return Json(_VoucherDetail, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetExpenseVoucherOrderDetailByVoucherCode(int VoucherCode)
        {
            List<ExpenseVoucherOrderDetailVM> _OrderDetail = _fMSExpenseVoucherService.GetExpenseVoucherOrderDetailByVoucherCode(VoucherCode);
            return Json(_OrderDetail, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucherWorkCodeDetailRelationByVoucherCode(int VoucherCode)
        {
            List<ExpenseVoucherWorkCodeVM> _WorkCodeRelation = _fMSExpenseVoucherService.GetExpenseVoucherWorkCodeDetailRelationByVoucherCode(VoucherCode);
            return Json(_WorkCodeRelation, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetExpenseVoucherDeductionsByVoucherCode(int VoucherCode)
        {
            List<ExpenseDeductionVM> _Deductions = _fMSExpenseVoucherService.GetExpenseVoucherDeductionsByVoucherCode(VoucherCode);
            return Json(_Deductions, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExpenseVoucherRefundsByVoucherCode(int VoucherCode)
        {
            ExpenseVoucherRefundDetailVM _Refund = _fMSExpenseVoucherService.GetExpenseVoucherRefundsByVoucherCode(VoucherCode);
            return Json(_Refund, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveExpenseVoucherMasterStatus(ExpenseVoucherMasterVM model)
        {
            ExpenseVoucherMasterVM _VoucherMaster = _fMSExpenseVoucherService.SaveExpenseVoucherMasterStatus(model);
            return Json(_VoucherMaster, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeListForExpenseVoucherAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ExpenseVoucherWorkDetailsRelationVM model)
        {
            DataSourceResult result = _fMSExpenseVoucherService.GetWorkCodeListForExpenseVoucherAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetRTGSLockIdListAsDataSource([DataSourceRequest] DataSourceRequest request, RTGSPaymentViewModel model)
        {
            var data = _fMSPaymentVoucherVendorService.GetRTGSLockIdListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageRTGS()
        {
            return View();
        }
        public ActionResult RTGS()
        {
            return View();
        }
        public ActionResult RTGSDetail(int Id)
        {
            ViewBag.Id = Id;
            return View();
        }
        public ActionResult LockedRTGS()
        {
            return View();
        }

        public ActionResult GetRTGSPaymentVoucherAsDataSource([DataSourceRequest]DataSourceRequest request, PaymentVoucherMasterVM model)
        {
            DataSourceResult data = _fMSPaymentVoucherVendorService.GetRTGSPaymentVoucherAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveRTGSChequeDetail(RTGSPaymentViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.SaveRTGSChequeDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveRTGSPaymentTransactionReferenceNo(List<PaymentVoucherMasterVM> list)
        {
            ActionResponseVM model = _fMSPaymentVoucherVendorService.SaveRTGSPaymentTransactionReferenceNo(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentVouchersForRTGSLock([DataSourceRequest]DataSourceRequest request, PaymentVoucherMasterVM model)
        {
            DataSourceResult data = _fMSPaymentVoucherVendorService.GetPaymentVouchersForRTGSLock(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LockRTGSPaymentVouchersList(List<PaymentVoucherMasterVM> list)
        {
            ActionResponseVM model = _fMSPaymentVoucherVendorService.LockRTGSPaymentVouchersList(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveLockedPyVoucherList(List<PaymentVoucherMasterVM> list)
        {
            ResponseViewModel model = _fMSPaymentVoucherVendorService.SaveLockedPyVoucherList(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageWorkSupplyOrder()
        {
            return View();
        }

        public ActionResult WorkSupplyOrder()
        {
            return View();
        }

        public ActionResult ManageProjectInvoice()
        {
            return View();
        }

        public JsonResult GetWorkSupplyOrderDetailAsDataSource([DataSourceRequest]DataSourceRequest request, WorkSupplyOrderViewModel model)
        {
            DataSourceResult data = _fMSExpenseVoucherService.GetWorkSupplyOrderDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInvoiceDetailAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectInvoiceViewModel model)
        {
            DataSourceResult data = _fMSExpenseVoucherService.GetProjectInvoiceDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveWorkSupplyOrder(WorkSupplyOrderViewModel model, HttpPostedFileBase TenderDocument, HttpPostedFileBase BOQDocument, HttpPostedFileBase OrderDocument)
        {
            model = _fMSExpenseVoucherService.SaveWorkSupplyOrder(model, TenderDocument, BOQDocument, OrderDocument);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPMSConfigurationMasterAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult data = _commonService.GetPMSConfigurationMasterAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFMSConfigurationAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult data = _commonService.GetFMSConfigurationAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateWorkSupplyOrder(WorkSupplyOrderViewModel model)
        {
            model = _fMSExpenseVoucherService.ValidateWorkSupplyOrder(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetVoucherInvoiceMasterAsDataSource([DataSourceRequest]DataSourceRequest request, VoucherInvoiceMasterVM model)
        {
            DataSourceResult data = _fMSExpenseVoucherService.GetVoucherInvoiceMasterAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveVoucherInvoiceMaster(VoucherInvoiceMasterVM model, HttpPostedFileBase billDocument)
        {
            model = _fMSExpenseVoucherService.SaveVoucherInvoiceMaster(model, billDocument);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetVoucherInvoiceMasterById(VoucherInvoiceMasterVM model)
        {
            model = _fMSExpenseVoucherService.GetVoucherInvoiceMasterById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePartyChequeStatus(ChequeDispatchViewModel model)
        {
            model = _fMSPaymentVoucherVendorService.SavePartyChequeStatus(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult LandInvoice()
        {
            return View();
        }

        public ActionResult LandInvoiceV(int? id)
        {
            if (id != null && id > 0)
            {
                ViewBag.InvoiceId = id;
                return View();
            }
            else
            {
                return RedirectToAction("LandInvoice");
            }
        }

        public ActionResult ManagePyReversal()
        {
            return View();
        }
        public ActionResult PyReversal()
        {
            return View();
        }
        public ActionResult PyReversalE(int id)
        {
            ViewBag.VoucherCode = id;
            return View();
        }
        public ActionResult PyReversalV(int id)
        {
            ViewBag.VoucherCode = id;
            return View();
        }

        public JsonResult GetReversalPaymentVoucherAsDataSource([DataSourceRequest]DataSourceRequest request, PaymentVoucherReversalVM model)
        {
            DataSourceResult data = _fMSExpenseVoucherService.GetReversalPaymentVoucherAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePaymentVoucherReversal(PaymentVoucherReversalVM model)
        {
            model = _fMSExpenseVoucherService.SavePaymentVoucherReversal(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentReversalInfoByVoucherCode(PaymentVoucherReversalVM model)
        {
            model = _fMSExpenseVoucherService.GetPaymentReversalInfoByVoucherCode(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentVoucherDetailForReversalByVoucherCode(PaymentVoucherReversalVM model)
        {
            model = _fMSExpenseVoucherService.GetPaymentVoucherDetailForReversalByVoucherCode(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTDSTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, TDSTypeMasterVM model)
        {
            DataSourceResult data = _fMSExpenseVoucherService.GetTDSTypeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}