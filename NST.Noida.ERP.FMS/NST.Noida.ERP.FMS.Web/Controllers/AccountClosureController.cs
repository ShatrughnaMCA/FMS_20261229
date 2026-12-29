using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class AccountClosureController : BaseController
    {
        IFMSAccountClosureService _fmsAccountClosureService = null;
        public AccountClosureController(IFMSAccountClosureService fmsAccountClosureService,
            ISessionProvider sessionProvider) : base(sessionProvider)
        {
            this._fmsAccountClosureService = fmsAccountClosureService;
        }

        // GET: AccountClosure
        public ActionResult Index()
        {
            var accountClosure = new AccountClosureVM();
            var data = CheckAccountClosureStatus();
            if (data != null)
            {
                accountClosure.ClosureStatus = data.Status;
                if (data.Status == FMSConstant.CLOSURE_STATUS_INITIATED || data.Status == FMSConstant.CLOSURE_STATUS_CLOSED)
                {
                    var closureData = _fmsAccountClosureService.GetByOptions<AccountClosureVM, AccountClosure>(m => m.FinancialYear.FYStartDate.Year == DateTime.Now.Year);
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

        [NonAction]
        public ActionResponseVM CheckAccountClosureStatus()
        {
            int dateTimeYear = DateTime.Now.Year; //current Year
            var data = _fmsAccountClosureService.CheckAccountClosureStatus(dateTimeYear);
            return data;
        }

        public JsonResult GetAccountClosureDetails()
        {
            var data = _fmsAccountClosureService.GetByOptions<AccountClosureVM, AccountClosure>(m => m.FinancialYear.FYStartDate.Year == DateTime.Now.Year);
            return Json(data != null ? data : new AccountClosureVM(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InitiateAccountClosureProcess()
        {
            int dateTimeYear = DateTime.Now.Year; //current Year
            AccountClosureVM data = _fmsAccountClosureService.InitiateAccountClosureProcess(dateTimeYear, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountClosureData()
        {
            object[] parameters = { 1, null, null, null, null, null, null };
            var data = _fmsAccountClosureService.GetAccountClosureAccounts(parameters);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveVerifiedAccounts(List<AccountClosureTransVM> accountClosureTransVM)
        {
            var data = _fmsAccountClosureService.SaveVerifiedAccounts(accountClosureTransVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SubmitAccountClosure(AccountClosureVM accountClosureVM)
        {
            var data = _fmsAccountClosureService.SubmitAccountClosure(accountClosureVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return RedirectToAction("Index");
        }
    }
}