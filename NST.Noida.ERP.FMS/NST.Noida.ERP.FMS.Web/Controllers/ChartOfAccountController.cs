using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class ChartOfAccountController : BaseController
    {
        private readonly IFMSChartOfAccountService _fMSChartOfAccount;

        public ChartOfAccountController(IFMSChartOfAccountService fMSChartOfAccount,
            ISessionProvider sessionProvider) : base(sessionProvider)
        {

            this._fMSChartOfAccount = fMSChartOfAccount;
        }
        // GET: ChartOfAccount
        public ActionResult ChartOfAccount()
        {
            return View();
        }

        public string Dummy()
        {
            object[] parameters = { 1, "", 1, "", 3, "Building in Noida Sec 60 to 900 ", 0, "", 0 };
            var data = _fMSChartOfAccount.Callusp_mapLedger(parameters);
            return data.IsSuccess.ToString();
        }


        #region grid Data Fetch 
        public ActionResult GetAccountCategoryData([DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, null, null, null };
            var categoryData = _fMSChartOfAccount.CallUSP_COADetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { item.LedgerId, null, null, null };
                var noOfChild = _fMSChartOfAccount.CallUSP_COADetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetAccountHeadData(int AccountCategoryId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { AccountCategoryId, null, null, null };
            var categoryData = _fMSChartOfAccount.CallUSP_COADetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { null, item.LedgerId, null, null };
                var noOfChild = _fMSChartOfAccount.CallUSP_COADetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetPrimaryAccountData(int AccountCategoryId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, AccountCategoryId, null, null };
            var categoryData = _fMSChartOfAccount.CallUSP_COADetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { null, null, item.LedgerId, null };
                var noOfChild = _fMSChartOfAccount.CallUSP_COADetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetIntermediateAccountData(int AccountHeadId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, null, AccountHeadId, null };
            var categoryData = _fMSChartOfAccount.CallUSP_COADetails(parametersAll);
            foreach (var item in categoryData)
            {
                object[] parameters = { null, null, null, item.LedgerId };
                var noOfChild = _fMSChartOfAccount.CallUSP_COADetails(parameters).Count();
                item.ChildCount = noOfChild;
            }
            return Json(categoryData.ToDataSourceResult(request));
        }

        public ActionResult GetDivisionalAccountData(int PrimaryAccountId, [DataSourceRequest] DataSourceRequest request)
        {
            object[] parametersAll = { null, null, null, PrimaryAccountId };
            var categoryData = _fMSChartOfAccount.CallUSP_COADetails(parametersAll);
            return Json(categoryData.ToDataSourceResult(request));
        }
        #endregion

        #region Drop Down Data Fetch
        [HttpGet]
        public JsonResult GetAccountCategoryDropDown()
        {
            return Json(_fMSChartOfAccount.GetAll<COACategoryMasterVM, COACategoryMaster>(), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetAllHeadDropDown(int? CategoryId)
        {
            var AccountHead = new List<COALedgerDetailVM>();
            if (CategoryId != null)
                AccountHead = _fMSChartOfAccount.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountCategoryId == CategoryId && x.AccountHeadId == null);

            return Json(AccountHead, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetHeadDropDown(string CategoryId)
        {
            var catID = Convert.ToInt32(CategoryId);
            var AccountHead = _fMSChartOfAccount.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountCategoryId == catID && x.AccountHeadId == null);

            return Json(AccountHead, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPrimaryDropDown(string PrimaryId)
        {
            var AccountPrimary = new List<COALedgerDetailVM>();
            if (PrimaryId != "")
            {
                var primID = Convert.ToInt32(PrimaryId);
                AccountPrimary = _fMSChartOfAccount.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountHeadId == primID && x.PrimaryAccountId == null);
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
                AccountIntermediate = _fMSChartOfAccount.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.PrimaryAccountId == interID && x.IntemediateAccountId == null);
            }
            return Json(AccountIntermediate, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDivisionalDropDown(string DivisionId)
        {
            var DivID = Convert.ToInt32(DivisionId);
            var AccountDivision = _fMSChartOfAccount.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.IntemediateAccountId == DivID && x.DivisionalAccountId == null);

            return Json(AccountDivision, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Save Chart of Account
        [HttpPost]
        public JsonResult SaveChartOfAccountData(ChartOfAccountAddVM accountChartData)
        {
            var data = new usp_mapLedger_Result();
            int n;
            var accountCategoryId = accountChartData.CategoryTypeId;

            var AccountHead = "";
            var AccountHeadId = 0;
            bool isNumeric1 = int.TryParse(accountChartData.AccountHead, out n);
            if (isNumeric1)
                AccountHeadId = n;
            else if (accountChartData.AccountHead == null)
            { }
            else
                AccountHead = accountChartData.AccountHead;

            var primaryAccount = "";
            var primaryAccountId = 0;
            bool isNumeric2 = int.TryParse(accountChartData.PrimaryAccount, out n);
            if (isNumeric2)
                primaryAccountId = n;
            else if (accountChartData.PrimaryAccount == null)
            { }
            else
                primaryAccount = accountChartData.PrimaryAccount;

            var intermediate = "";
            var intermediateId = 0;
            bool isNumeric3 = int.TryParse(accountChartData.IntermediateAccount, out n);
            if (isNumeric3)
                intermediateId = n;
            else if (accountChartData.IntermediateAccount == null)
            { }
            else
                intermediate = accountChartData.IntermediateAccount;

            var divisionalAccount = "";
            var divisionalAccountId = 0;
            bool isNumeric = int.TryParse(accountChartData.DivisionalAccount, out n);
            if (isNumeric)
                divisionalAccountId = n;
            else if (accountChartData.DivisionalAccount == null)
            { }
            else
                divisionalAccount = accountChartData.DivisionalAccount;

            var OpeningBalance = accountChartData.OpeningBalance;

            var description = accountChartData.Description;

            object[] parameters = { accountCategoryId, AccountHead, AccountHeadId, primaryAccount, primaryAccountId, intermediate, intermediateId, divisionalAccount, divisionalAccountId, OpeningBalance, description };

            if (AccountHead == "" && primaryAccount == "" && intermediate == "" && divisionalAccount == "")
            {
                data.IsSuccess = 0;
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var dataResult = _fMSChartOfAccount.Callusp_mapLedger(parameters);
                return Json(dataResult, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
    }
}