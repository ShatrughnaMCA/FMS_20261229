using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Common;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IFMSAccountService _fmsAccountService;

        public AccountController(IFMSAccountService fMSChartOfAccount, ISessionProvider sessionProvider) : base(sessionProvider)
        {

            this._fmsAccountService = fMSChartOfAccount;
        }
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Home()
        {
            return View();
        }
        public ActionResult Manage()
        {
            return View();
        }

        public ActionResult Closure()
        {
            var accountClosure = new AccountClosureVM();
            var data = CheckAccountClosureStatus();
            if (data != null)
            {
                accountClosure.ClosureStatus = data.Status;
                if (data.Status == FMSConstant.CLOSURE_STATUS_INITIATED || data.Status == FMSConstant.CLOSURE_STATUS_CLOSED)
                {
                    var closureData = _fmsAccountService.GetByOptions<AccountClosureVM, AccountClosure>(m => m.FinancialYear.FYStartDate.Year == DateTime.Now.Year);
                    if (closureData != null)
                    {
                        accountClosure.AccountClosureId = closureData.AccountClosureId;
                        accountClosure.IsApproved = closureData.IsApproved;
                        accountClosure.ClosureIntiatedDate = closureData.ClosureIntiatedDate;
                        accountClosure.ClosureDate = closureData.ClosureDate;
                    }
                }
                accountClosure.ClosureMsg = data.Message;
            }
            return View(accountClosure);
        }

        public ActionResult GetAccountCategoryData([DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, null, null, null };
            var categoryData = _fmsAccountService.GetUSPChartOfAccountDetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { item.LedgerId, null, null, null };
                var noOfChild = _fmsAccountService.GetUSPChartOfAccountDetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetAccountHeadData(int AccountCategoryId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { AccountCategoryId, null, null, null };
            var categoryData = _fmsAccountService.GetUSPChartOfAccountDetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { null, item.LedgerId, null, null };
                var noOfChild = _fmsAccountService.GetUSPChartOfAccountDetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetPrimaryAccountData(int AccountCategoryId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, AccountCategoryId, null, null };
            var categoryData = _fmsAccountService.GetUSPChartOfAccountDetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { null, null, item.LedgerId, null };
                var noOfChild = _fmsAccountService.GetUSPChartOfAccountDetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetIntermediateAccountData(int AccountHeadId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, null, AccountHeadId, null };
            var categoryData = _fmsAccountService.GetUSPChartOfAccountDetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { null, null, null, item.LedgerId };
                var noOfChild = _fmsAccountService.GetUSPChartOfAccountDetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetDivisionalAccountData(int PrimaryAccountId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, null, null, PrimaryAccountId };
            var categoryData = _fmsAccountService.GetUSPChartOfAccountDetails(parametersAll);
            return Json(categoryData.ToDataSourceResult(request));
        }

        //
        [HttpGet]
        public JsonResult GetAccountCategoryDropDown()
        {
            return Json(_fmsAccountService.GetAll<COACategoryMasterVM, COACategoryMaster>(), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetAllHeadDropDown(int? CategoryId)
        {
            var AccountHead = new List<COALedgerDetailVM>();
            if (CategoryId != null)
                AccountHead = _fmsAccountService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountCategoryId == CategoryId && x.AccountHeadId == null);

            return Json(AccountHead, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetHeadDropDown(string CategoryId)
        {
            var catID = Convert.ToInt32(CategoryId);
            var AccountHead = _fmsAccountService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountCategoryId == catID && x.AccountHeadId == null);

            return Json(AccountHead, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPrimaryDropDown(string PrimaryId)
        {
            var AccountPrimary = new List<COALedgerDetailVM>();
            if (PrimaryId != "")
            {
                var primID = Convert.ToInt32(PrimaryId);
                AccountPrimary = _fmsAccountService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountHeadId == primID && x.PrimaryAccountId == null);
            }
            return Json(AccountPrimary, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetIntermediateDropDown(string IntermediateId)
        {
            var AccountIntermediate = new List<COALedgerDetailVM>();
            if (IntermediateId != "")
            {
                var interID = Convert.ToInt32(IntermediateId);
                AccountIntermediate = _fmsAccountService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.PrimaryAccountId == interID && x.IntemediateAccountId == null);
            }
            return Json(AccountIntermediate, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDivisionalDropDown(string DivisionId)
        {
            var DivID = Convert.ToInt32(DivisionId);
            var AccountDivision = _fmsAccountService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.IntemediateAccountId == DivID && x.DivisionalAccountId == null);

            return Json(AccountDivision, JsonRequestBehavior.AllowGet);
        }

        //to do
        [HttpPost]
        public JsonResult SaveChartOfAccountData(AccountLedgerVM model)
        {
            var data = new usp_mapLedger_Result();
            int n;
            var accountCategoryId = model.CategoryTypeId;

            var AccountHead = "";
            var AccountHeadId = 0;
            bool isNumeric1 = int.TryParse(model.AccountHead, out n);
            if (isNumeric1)
                AccountHeadId = n;
            else if (model.AccountHead == null)
            { }
            else
                AccountHead = model.AccountHead;

            var primaryAccount = "";
            var primaryAccountId = 0;
            bool isNumeric2 = int.TryParse(model.PrimaryAccount, out n);
            if (isNumeric2)
                primaryAccountId = n;
            else if (model.PrimaryAccount == null)
            { }
            else
                primaryAccount = model.PrimaryAccount;

            var intermediate = "";
            var intermediateId = 0;
            bool isNumeric3 = int.TryParse(model.IntermediateAccount, out n);
            if (isNumeric3)
                intermediateId = n;
            else if (model.IntermediateAccount == null)
            { }
            else
                intermediate = model.IntermediateAccount;

            var divisionalAccount = "";
            var divisionalAccountId = 0;
            bool isNumeric = int.TryParse(model.DivisionalAccount, out n);
            if (isNumeric)
                divisionalAccountId = n;
            else if (model.DivisionalAccount == null)
            { }
            else
                divisionalAccount = model.DivisionalAccount;

            var OpeningBalance = model.OpeningBalance;

            var description = model.Description;

            object[] parameters = { accountCategoryId, AccountHead, AccountHeadId, primaryAccount, primaryAccountId, intermediate, intermediateId, divisionalAccount, divisionalAccountId, OpeningBalance, description };

            if (AccountHead == "" && primaryAccount == "" && intermediate == "" && divisionalAccount == "")
            {
                data.IsSuccess = 0;
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var dataResult = _fmsAccountService.SaveUSPAccountLedgerMapping(parameters);
                return Json(dataResult, JsonRequestBehavior.AllowGet);
            }
        }

        //to do closure

        [NonAction]
        public ActionResponseVM CheckAccountClosureStatus()
        {
            int dateTimeYear = DateTime.Now.Year; //current Year
            var data = _fmsAccountService.CheckAccountClosureStatus(dateTimeYear);
            return data;
        }

        public JsonResult GetAccountClosureDetails()
        {
            var data = _fmsAccountService.GetByOptions<AccountClosureVM, AccountClosure>(m => m.FinancialYear.FYStartDate.Year == DateTime.Now.Year);
            return Json(data != null ? data : new AccountClosureVM(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InitiateAccountClosureProcess()
        {
            int dateTimeYear = DateTime.Now.Year; //current Year
            AccountClosureVM data = _fmsAccountService.InitiateAccountClosureProcess(dateTimeYear, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountClosureData()
        {
            object[] parameters = { 1, null, null, null, null, null, null };
            var data = _fmsAccountService.GetAccountClosureAccounts(parameters);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveVerifiedAccounts(List<AccountClosureTransVM> accountClosureTransVM)
        {
            var data = _fmsAccountService.SaveVerifiedAccounts(accountClosureTransVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SubmitAccountClosure(AccountClosureVM accountClosureVM)
        {
            var data = _fmsAccountService.SubmitAccountClosure(accountClosureVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return RedirectToAction("Index");
        }
        // to do
        public ActionResult GetAccountCategoryAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerAccountViewModel model)
        {
            DataSourceResult result = _fmsAccountService.GetAccountCategoryAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetLedgerAccountTypeAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerAccountViewModel model)
        {
            DataSourceResult result = _fmsAccountService.GetLedgerAccountTypeAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetPrimaryAccountAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerAccountViewModel model)
        {
            DataSourceResult result = _fmsAccountService.GetPrimaryAccountAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetIntermediateAccountAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerAccountViewModel model)
        {
            DataSourceResult result = _fmsAccountService.GetIntermediateAccountAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetDivisionalAccountAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerAccountViewModel model)
        {
            DataSourceResult result = _fmsAccountService.GetDivisionalAccountAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetLedgerAccountDetailAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerAccountViewModel model)
        {
            DataSourceResult result = _fmsAccountService.GetLedgerAccountDetailAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAccountHeadAsDataSource([DataSourceRequest] DataSourceRequest request, LedgerAccountViewModel model)
        {
            DataSourceResult result = _fmsAccountService.GetAccountHeadAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveLedgerAccountDetail(LedgerAccountViewModel model)
        {
            model = _fmsAccountService.SaveLedgerAccountDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
    }
}