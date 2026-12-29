using Kendo.Mvc.UI;
using Newtonsoft.Json.Linq;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.PIMS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class CommonController : Controller //BaseController
    {
        protected ISessionProvider _sessionProvider;
        private ICommonService _commonService { get; }

        public CommonController(ICommonService commonService, ISessionProvider sessionProvider)
        {
            _commonService = commonService;
            _sessionProvider = sessionProvider;
        }
        // GET: Common
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Check current year for date value
        /// </summary>
        /// <param name="dateValue"></param>
        /// <returns>true or false</returns>
        public static bool IsCurrentYear(List<DateTime> dateValueList)
        {
            var flag = true;
            //foreach (var dateValue in dateValueList)
            //{
            //    //if (dateValue.Year != DateTime.Now.Year) return flag = false;
            //    var vmonth = DateTime.Now.Month;
            //    if (dateValue.Month < (vmonth - 1) || dateValue.Date > (DateTime.Now.Date))
            //    {
            //        return flag = false;
            //    }
            //}
            return flag;
        }

        [HttpPost]
        public JsonResult UploadDataFiles(int parentId, string folderName)
        {
            string documentPath = string.Empty;
            var files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];
                if (file.FileName != "")
                {
                    if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId)))
                    {
                        Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId));
                    }

                    string extension = Path.GetExtension(file.FileName);
                    var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + parentId + "/" + file.FileName);
                    file.SaveAs(fileSavePath);
                }

            }
            return Json(documentPath, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetUmDepartmentUserData()
        {
            var userId = _sessionProvider.SessionCurrentUserDetail.UserID;
            var departmentMaster = _commonService.GetUmDepartmentUserData(userId);
            return Json(departmentMaster, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult ClientService()
        {
            return View();
        }

        [AllowAnonymous]
        public JsonResult GetDropDownListByTypeAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM ddvm)
        {
            var ddl = _commonService.GetDropDownListByTypeAsDataSource(request, ddvm);
            return Json(ddl,JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetUserListByTypeAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM ddvm)
        {
            var ddl = _commonService.GetUserListByTypeAsDataSource(request, ddvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetUserDetailByRefId(int refid)
        {
            var user = _commonService.GetUserDetailByRefId(refid);
            return Json(user, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetUserDetailByUsername(string username)
        {
            var user = _commonService.GetUserDetailByUsername(username);
            return Json(user, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetFinanialYearListAsDataSource([DataSourceRequest]DataSourceRequest request, FinancialYearVM fyvm)
        {
            DataSourceResult ddl = _commonService.GetFinanialYearListAsDataSource(request, fyvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetFinancialYearListAsDataSource([DataSourceRequest]DataSourceRequest request, FinancialYearVM fyvm)
        {
            DataSourceResult ddl = _commonService.GetFinanialYearListAsDataSource(request, fyvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetDepartmentListAsDataSource([DataSourceRequest]DataSourceRequest request, DepartmentDivisionVM ddvm)
        {
            DataSourceResult ddl = _commonService.GetDepartmentListAsDataSource(request, ddvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetDivisionListAsDataSource([DataSourceRequest]DataSourceRequest request, DepartmentDivisionVM ddvm)
        {
            DataSourceResult ddl = _commonService.GetDivisionListAsDataSource(request, ddvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetChangeRequestTypeAsDataSource([DataSourceRequest]DataSourceRequest request, ChangeRequestViewModel ddvm)
        {
            DataSourceResult ddl = _commonService.GetChangeRequestTypeAsDataSource(request, ddvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetWorkcodeListAsDataSource([DataSourceRequest]DataSourceRequest request, WorkCodeViewModel wcvm)
        {
            DataSourceResult ddl = _commonService.GetWorkcodeListAsDataSource(request, wcvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBankListAsDataSource([DataSourceRequest]DataSourceRequest request, BankViewModel bvm)
        {
            DataSourceResult ddl = _commonService.GetBankListAsDataSource(request, bvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBanksBranchListAsDataSource([DataSourceRequest]DataSourceRequest request, BankViewModel bvm)
        {
            DataSourceResult ddl = _commonService.GetBanksBranchListAsDataSource(request, bvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetChallanReceiptHeadAsDataSource([DataSourceRequest]DataSourceRequest request)
        {
            DataSourceResult list = _commonService.GetChallanReceiptHeadAsDataSource(request);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetChallanReceiptSubHeadAsDataSource([DataSourceRequest]DataSourceRequest request, int? id)
        {
            DataSourceResult list = _commonService.GetChallanReceiptSubHeadAsDataSource(request, id);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetRegistrationIdListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _commonService.GetRegistrationIdListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        private ReceiptChallanViewModel GetJalConsumerDetailsByWebService(ReceiptChallanViewModel model)
        {
            if (!string.IsNullOrEmpty(model.ConsumerNumber) && model.RegistrationId != null && model.RegistrationId > 0)
            {
                JALWebServiceReference.Bill_Details billDetails = new JALWebServiceReference.Bill_Details();
                var jsonString = billDetails.BillDetailsJSON(model.ConsumerNumber);
                if (jsonString != "Record is not Avaliable .")
                {
                    JArray jsonArr = JArray.Parse(jsonString);
                    var item = jsonArr[0];
                    var dept = (string)item["CON_TP"];
                    model.Department = dept;
                    model.ChallanId = (string)item["CHALLAN_NO"];
                    model.Allottee = (string)item["NAME"];
                    model.Sector = (string)item["SECTOR"];
                    model.Block = (string)item["BLK_NO"];
                    model.PlotNo = (string)item["FLAT_PLOT_NO"];
                    model.WaterCharges = Convert.ToDecimal((string)item["BILL_AMOUNT"]);
                    model.ArrearCharges = Convert.ToDecimal((string)item["AREAR"]);
                    model.ArrearInterest = Convert.ToDecimal((string)item["AREAR_INT"]);
                    model.BillPeriod = (string)item["BILL_FROM_DATE"] + " UPTO " +  (string)item["BILL_UPTO_DATE"];

                    //model.CessTax = Convert.ToDecimal((string)item["CESS_AMT"]);
                    //model.StrBillStartDate = (string)item["BILL_FROM_DATE"];
                    //model.StrBillEndDate = (string)item["BILL_UPTO_DATE"];

                    //model.StartDate = Convert.ToDateTime((string)item["BILL_FROM_DATE"]);

                    //model.IsDuesExist = true; // if dues is greater than zero
                    //model.IsJalDuesPaid = false; //if dues is greater than zero
                    //model.IsClientExist = true;
                }
                else
                {
                    //model.IsClientExist = false; //Record is not Avaliable .
                    //model.IsDuesExist = false; // if dues is zero
                    //model.IsJalDuesPaid = true; //if dues is zero
                }
            }

            return model;
        }

        [AllowAnonymous]
        public JsonResult GetApplicantDetailForChallanById(ReceiptChallanViewModel model)
        {
            if (model.ChallanTypeId == 2)
            {
                //model = GetJalConsumerDetailsByWebService(model);
                //model = _commonService.GetApplicantDetailForChallanById(model);
            }
            else
            {
                model = _commonService.GetApplicantDetailForChallanById(model);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveAndGenerateChallan(ReceiptChallanViewModel model)
        {
            model = _commonService.SaveAndGenerateChallan(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetAccountsOfficerListAsDataSource([DataSourceRequest]DataSourceRequest request, UserViewModel model)
        {
            DataSourceResult list = _commonService.GetAccountsOfficerListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult GetERPUserListAsDataSource([DataSourceRequest]DataSourceRequest request, UserViewModel model)
        {
            DataSourceResult list = _commonService.GetERPUserListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBankApiUserListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM ddlvm)
        {
            DataSourceResult data = _commonService.GetBankApiUserListAsDataSource(request, ddlvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetSectorListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM ddlvm)
        {
            DataSourceResult data = _commonService.GetSectorListAsDataSource(request, ddlvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBlockListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM ddlvm)
        {
            DataSourceResult data = _commonService.GetBlockListAsDataSource(request, ddlvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetApiPaymentModeListAsDataSource([DataSourceRequest]DataSourceRequest request, PaymentModeVM model)
        {
            DataSourceResult data = _commonService.GetApiPaymentModeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetVendingZoneListAsDataSource([DataSourceRequest]DataSourceRequest request, DepartmentDivisionVM ddvm)
        {
            DataSourceResult ddl = _commonService.GetVendingZoneListAsDataSource(request, ddvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetApproverListAsDataSource([DataSourceRequest]DataSourceRequest request, VUApplicationUserVM ddvm)
        {
            DataSourceResult ddl = _commonService.GetApproverListAsDataSource(request, ddvm);
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetPropertyTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM ddlvm)
        {
            DataSourceResult data = _commonService.GetPropertyTypeListAsDataSource(request, ddlvm);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountLedgerListByType(AccountViewModel model)
        {
            List<AccountViewModel> list = _commonService.GetAccountLedgerListByType(model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFMSConfigurationListAsDataSource([DataSourceRequest]DataSourceRequest request, ConfigurationViewModel model)
        {
            DataSourceResult data = _commonService.GetFMSConfigurationListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPMSConfigurationListAsDataSource([DataSourceRequest]DataSourceRequest request, ConfigurationViewModel model)
        {
            DataSourceResult data = _commonService.GetPMSConfigurationListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}