using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Service.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using Kendo.Mvc.UI;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class PayrollController : BaseController
    {
        private readonly IFMSPayrollService _fMSPayroll;
        private string rdlcFolderPath;

        public PayrollController(IFMSPayrollService fMSPayroll, ISessionProvider sessionProvider) : base(sessionProvider)
        {
            this._fMSPayroll = fMSPayroll;
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult ChequeList()
        {
            return View();
        }

        public ActionResult PayrollIndex()
        {
            return View("PayrollIndex");
        }

        #region Payroll Arrears 6-7

        // GET: Payroll
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ViewPayrollByReferenceNo(string ReferenceNum, int EmployeeId, DateTime ReferenceDate)
        {
            ViewBag.ReferenceNum = ReferenceNum;
            ViewBag.EmployeeId = EmployeeId;
            ViewBag.ReferenceDate = ReferenceDate;
            return View();
        }

        public JsonResult GetEmployeeDetailsData()
        {
            var data = _fMSPayroll.GetEmployeeDetailsData();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPayrollDetailsData(PayrollCreateDataVM payrollCreateDataVM)
        {
            var payrollData = new BasicEmployeeGridDataVM();
            if (payrollCreateDataVM.empIncomeTaxVM.EmpIncomeTax > 0)
            {
                _fMSPayroll.SaveEmployeeIncomeTax(payrollCreateDataVM.empIncomeTaxVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            }
            payrollData.BasicDetailsDataVal = _fMSPayroll.SaveBasicPayData(payrollCreateDataVM.basicDetailsDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            payrollData.PayrollDetailsVal = _fMSPayroll.Callusp_AddPayrollDetails(payrollCreateDataVM.payrollDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            if (payrollCreateDataVM.referenceEditDataVM != null)
                _fMSPayroll.UpdateReferenceData(payrollCreateDataVM.referenceEditDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(payrollData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReferenceNumberForEmployee(int EmployeeId)
        {
            var refernceList = _fMSPayroll.GetReferenceNumberForEmployee(EmployeeId);
            return Json(refernceList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeeViewGridData(int EmployeeId, string ReferenceNum)
        {
            var data = _fMSPayroll.GetEmployeeViewGridData(EmployeeId, ReferenceNum);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeeDetailsById(int EmployeeId)
        {
            var data = _fMSPayroll.GetEmployeeDetailsById(EmployeeId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeeGridData(int EmployeeId)
        {
            var data = _fMSPayroll.GetEmployeeGridData(EmployeeId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LockPayrollData(int EmployeeId, string ReferenceNum)
        {
            var data = _fMSPayroll.LockPayrollData(EmployeeId, ReferenceNum, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckRefNumDuplicacy(string ReferenceNum)
        {
            var data = _fMSPayroll.CheckRefNumDuplicacy(ReferenceNum);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Payroll Arrears 6-6

        public ActionResult Index66()
        {
            return View();
        }

        public JsonResult CheckRefNumDuplicacy66(string ReferenceNum)
        {
            var data = _fMSPayroll.CheckRefNumDuplicacy66(ReferenceNum);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPayrollDetails66Data(PayrollCreateData66VM payrollCreateData66VM)
        {
            var payrollData = new BasicEmployeeGridData66VM();
            if (payrollCreateData66VM.empIncomeTaxVM.EmpIncomeTax > 0)
            {
                _fMSPayroll.SaveEmployeeIncomeTax(payrollCreateData66VM.empIncomeTaxVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            }
            payrollData.BasicDetailsDataVal = _fMSPayroll.SaveBasicPayData66(payrollCreateData66VM.basicDetailsDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            payrollData.PayrollDetailsVal = _fMSPayroll.Callusp_AddPayrollDetails66(payrollCreateData66VM.payrollDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            if (payrollCreateData66VM.referenceEditDataVM != null)
                _fMSPayroll.UpdateReferenceData66(payrollCreateData66VM.referenceEditDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(payrollData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReferenceNumberForEmployee66(int EmployeeId)
        {
            var refernceList = _fMSPayroll.GetReferenceNumberForEmployee66(EmployeeId);
            return Json(refernceList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewPayrollByReferenceNo66(string ReferenceNum, int EmployeeId, DateTime ReferenceDate)
        {
            ViewBag.ReferenceNum = ReferenceNum;
            ViewBag.EmployeeId = EmployeeId;
            ViewBag.ReferenceDate = ReferenceDate;
            return View();
        }

        public JsonResult LockPayrollData66(int EmployeeId, string ReferenceNum)
        {
            var data = _fMSPayroll.LockPayrollData66(EmployeeId, ReferenceNum, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeeViewGridData66(int EmployeeId, string ReferenceNum)
        {
            var data = _fMSPayroll.GetEmployeeViewGridData66(EmployeeId, ReferenceNum);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Payroll Arrears 7-7

        public ActionResult Index77()
        {
            return View();
        }

        public JsonResult CheckRefNumDuplicacy77(string ReferenceNum)
        {
            var data = _fMSPayroll.CheckRefNumDuplicacy77(ReferenceNum);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPayrollDetails77Data(PayrollCreateData77VM payrollCreateData77VM)
        {
            var payrollData = new BasicEmployeeGridData77VM();
            if (payrollCreateData77VM.empIncomeTaxVM.EmpIncomeTax > 0)
            {
                _fMSPayroll.SaveEmployeeIncomeTax(payrollCreateData77VM.empIncomeTaxVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            }
            payrollData.BasicDetailsDataVal = _fMSPayroll.SaveBasicPayData77(payrollCreateData77VM.basicDetailsDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            payrollData.PayrollDetailsVal = _fMSPayroll.Callusp_AddPayrollDetails77(payrollCreateData77VM.payrollDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            if (payrollCreateData77VM.referenceEditDataVM != null)
                _fMSPayroll.UpdateReferenceData77(payrollCreateData77VM.referenceEditDataVM, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(payrollData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReferenceNumberForEmployee77(int EmployeeId)
        {
            var refernceList = _fMSPayroll.GetReferenceNumberForEmployee77(EmployeeId);
            return Json(refernceList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewPayrollByReferenceNo77(string ReferenceNum, int EmployeeId, DateTime ReferenceDate)
        {
            ViewBag.ReferenceNum = ReferenceNum;
            ViewBag.EmployeeId = EmployeeId;
            ViewBag.ReferenceDate = ReferenceDate;
            return View();
        }

        public JsonResult LockPayrollData77(int EmployeeId, string ReferenceNum)
        {
            var data = _fMSPayroll.LockPayrollData77(EmployeeId, ReferenceNum, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeeViewGridData77(int EmployeeId, string ReferenceNum)
        {
            var data = _fMSPayroll.GetEmployeeViewGridData77(EmployeeId, ReferenceNum);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}