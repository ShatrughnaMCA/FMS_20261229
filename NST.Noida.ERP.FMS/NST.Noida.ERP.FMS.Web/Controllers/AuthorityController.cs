using Kendo.Mvc.UI;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json.Linq;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Service.Challan;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.Web.IDBIServiceReference;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class AuthorityController : Controller
    {
        private readonly IFMSChallanService _fMSChallan;
        //private readonly ReceiptController _receiptController;

        protected ISessionProvider _sessionProvider;
        
        public AuthorityController(IFMSChallanService fMSChallan, ISessionProvider sessionProvider)
        {
            this._fMSChallan = fMSChallan;
            //_receiptController = receiptController;
            _sessionProvider = sessionProvider;
        }

        // GET: Challan
        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Challan()
        {
            List<ChallanViewModel> modelList = new List<ChallanViewModel>();
            Session["TempChallanModel"] = modelList;
            return View();
        }

        [AllowAnonymous]
        public ActionResult ExChallan()
        {
            List<ChallanViewModel> modelList = new List<ChallanViewModel>();
            Session["TempChallanModel"] = modelList;
            return View();
        }

        [AllowAnonymous]
        public ActionResult Manage()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult ManageExChallan()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Create()
        {
            List<ChallanViewModel> modelList = new List<ChallanViewModel>();
            Session["TempChallanModel"] = modelList;
            return View();
        }


        [AllowAnonymous]
        public ActionResult Generate()
        {
            List<ChallanViewModel> modelList = new List<ChallanViewModel>();
            Session["TempChallanModel"] = modelList;
            return View();
        }

        [AllowAnonymous]
        public ActionResult CanaraBank()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult SalaryAndBill()
        {
            return View();
        }

        public ActionResult Edit(int? Id)
        {
            if (Id != null && Id > 0)
            {
                ViewBag.ChallanId = Id;
            }
            return View();
        }

        public ActionResult EditChallan(int? Id)
        {
            List<ChallanViewModel> modelList = new List<ChallanViewModel>();
            Session["TempEditChallanModel"] = modelList;
            var model = new ChallanViewModel();
            if (Id > 0)
            {
                model.Challan_Id = Id.ToString();
                model = _fMSChallan.DisplayChallan(model);
                model.RoleId = _sessionProvider.SessionCurrentUserDetail.RoleId;
            }
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult OnlinePayment(int? ChallanId)
        {
            if (ChallanId > 0) { ViewBag.ChallanNumber = ChallanId; }
            return View();
        }

        [AllowAnonymous]
        public ActionResult PaymentReceipt(FormCollection form)
        {
            //{form["udf2"] = BankId} {form["udf3"] = ChallanId}
            var challan = new ChallanViewModel();
            var gateway = new PaymentGateway();
            if (form != null)
            {
                challan.Challan_Id = form["udf3"].ToString();
                challan = _fMSChallan.GetChallanDetailsBYId(challan);
                if (form["udf2"] == "50")
                {
                    //HDFC Bank
                    var payment = gateway.ValidateHDFCPayment(form);
                    challan.IsOnlinePaid = payment.IsOnlinePaid;
                    challan.ReturnTypeId = payment.ReturnTypeId;
                    challan.OnlineTransaction = payment.OnlineTransaction;
                }
                else
                {
                    //Canara Bank
                    var paryment = gateway.ValidateCanaraBankPayment(form);
                }

                if (challan.IsOnlinePaid == true)
                {
                    TempData["Success"] = "Payment completed successfully";
                    ////paidmodel = _onlineService.UpdateChallanOnlinePaymentTransaction(form);
                    ReceiptIncomeViewModel _Receipt = new ReceiptIncomeViewModel();
                    _Receipt.SourceReferenceNo = challan.OnlineTransaction.UDF1;//transactionId
                    _Receipt.ChallanId = challan.OnlineTransaction.UDF3;//challanId
                    _Receipt = _fMSChallan.SaveOnlineReceiptVoucher(_Receipt);

                    return View(challan);
                }
                else if (challan.ReturnTypeId == FMSConstant.RESPONSE_FAILED)
                {
                    TempData["PaymentMessage"] = "Payment request failed";
                    return RedirectToAction("OnlinePayment", "Challan", new { area = "Online" });
                }
                else if (challan.ReturnTypeId == FMSConstant.RESPONSE_MISMATCH)
                {
                    TempData["PaymentMessage"] = "Transaction key did not match";
                    return RedirectToAction("OnlinePayment", "Challan", new { area = "Online" });
                }
                else
                {
                    TempData["PaymentMessage"] = "Error in Transaction";
                    return RedirectToAction("OnlinePayment", "Challan");
                }
            }
            else
            {
                TempData["PaymentMessage"] = "Error in Transaction";
                return RedirectToAction("OnlinePayment", "Challan");
            }
            //return View();
        }

        [AllowAnonymous]
        public ActionResult SearchPropertyForGA()
        {
            return View();
        }

        [AllowAnonymous]
        public JsonResult GetRIdList([DataSourceRequest]DataSourceRequest request)
        {
            var list = _fMSChallan.GetRIdList(request);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetMasterSearchParameter([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            var data = _fMSChallan.GetMasterSearchParameter(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBankListForPayment([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            var list = _fMSChallan.GetBankListForPayment(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBranchListOfBank([DataSourceRequest]DataSourceRequest request, int? bankId)
        {
            var list = _fMSChallan.GetBranchListOfBank(request, bankId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetReceiptHeadList([DataSourceRequest]DataSourceRequest request)
        {
            var list = _fMSChallan.GetReceiptHeadList(request);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetReceiptSubHeadList([DataSourceRequest]DataSourceRequest request, int? id)
        {
            var list = _fMSChallan.GetReceiptSubHeadList(request, id);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetTempChallanCharges([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            if (model.ChallanTypeId == 2)
            {
                model = GetJalConsumerDetailsByWebService(model);
            }
            var list = _fMSChallan.GetTempChallanCharges(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult SaveChallanDetails(ChallanViewModel model)
        {
            if (_sessionProvider.SessionCurrentUserDetail != null)
            {
                model.Created_By = _sessionProvider.SessionCurrentUserDetail.UserID;
            }

            model = _fMSChallan.SaveChallanDetails(model);
            if (model.Bank_Id == 47 && model.Challan_Id != null && model.Challan_Id != "")
            {
                var res = GetIDBIServiceResponse(model);
                WriteToFile(model.Challan_Id + ":--" + Environment.NewLine, model.Challan_Id);
                WriteToFile(res, model.Challan_Id);
                WriteToFile("***********************************************", model.Challan_Id);
                var result = _fMSChallan.SaveIDBIServiceResponse(model, res);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public string GetIDBIServiceResponse(ChallanViewModel model)
        {
            string _responseInfo = string.Empty;
            try
            {
                var size = model.Allottee.Length;
                //IEnumerable<string> s = model.Allottee.Split(32);
                //VanAcct objVanAcct = new VanAcct();//for UAT
                VanAcctService objVanAcct = new VanAcctService(); //for live
                VASBean objVasBean = new VASBean();

                // ignore Exception :- the request was aborted could not create ssl/tls secure channel
                ServicePointManager.ServerCertificateValidationCallback = delegate
                {
                    return true;
                };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls |
                SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                // Compulsory input
                objVasBean.custId = "78890691";
                objVasBean.parentAccNumber = "0109104000309370";
                objVasBean.accTitle = model.Challan_Id;
                objVasBean.virtualAccNumber = model.Account_Number;
                objVasBean.mode = "CRE";
                objVasBean.remitterName = size > 32 ? Enumerable.Range(0, model.Allottee.Length / 32)
                            .Select(i => model.Allottee.Substring(i * 32, 32)).FirstOrDefault() : model.Allottee;
                //optional input
                objVasBean.corpEmailId_1 = string.Empty;
                objVasBean.corpEmailId_2 = string.Empty;
                objVasBean.corpEmailId_3 = string.Empty;
                objVasBean.corpMobNo_1 = string.Empty;
                objVasBean.corpMobNo_2 = string.Empty;
                objVasBean.remitterEmailId_1 = model.Email;
                objVasBean.remitterEmailId_2 = string.Empty;
                objVasBean.remitterEmailId_1 = string.Empty;
                objVasBean.remitterEmailId_2 = string.Empty;
                _responseInfo = objVanAcct.masterDataInsertion(objVasBean);
            }
            catch (Exception e)
            {
                _responseInfo = e.Message;
            }

            return _responseInfo;
        }

        [AllowAnonymous]
        public JsonResult SaveTempChallanCharges(ChallanViewModel model)
        {
            model = _fMSChallan.SaveTempChallanCharges(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetPropertyDetailById(ChallanViewModel model)
        {
            var data = _fMSChallan.GetPropertyDetailById(model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetApplicantDetailForChallanById(ChallanViewModel model)
        {
            if (model.ChallanTypeId == 2)
            {
                model = GetJalConsumerDetailsByWebService(model);
                model = _fMSChallan.GetApplicantDetailForChallanById(model);
            }
            else
            {
                model = _fMSChallan.GetApplicantDetailForChallanById(model);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBankAccountDetailById(ChallanViewModel model)
        {
            BranchMasterVM list = _fMSChallan.GetBankAccountDetailById(model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult CheckChallanSessionDataById(ChallanViewModel model)
        {
            int flag = _fMSChallan.CheckChallanSessionDataById(model);
            return Json(flag, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetEmployeeList([DataSourceRequest]DataSourceRequest request)
        {
            var list = _fMSChallan.GetEmployeeList(request);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetEmployeeDetailsById(int empId)
        {
            EmployeeDetailsVM list = _fMSChallan.GetEmployeeDetailsById(empId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetEmployeeBasicInfoById(int empId)
        {
            EmployeeMasterVM emp = _fMSChallan.GetEmployeeBasicInfoById(empId);
            return Json(emp, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetTotalAmount(decimal? amount)
        {
            decimal total = _fMSChallan.GetTotalAmount(amount);
            return Json(total, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTotalTempChallanAmount(decimal? amount, int? challanId)
        {
            decimal total = _fMSChallan.GetTotalTempChallanAmount(amount, challanId);
            return Json(total, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetTempChallanChargesForEmployee([DataSourceRequest]DataSourceRequest request)
        {
            var list = _fMSChallan.GetTempChallanChargesForEmployee(request);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult SaveTempChallanChargeDetailForEmployee(ChallanViewModel model)
        {
            model = _fMSChallan.SaveTempChallanChargeDetailForEmployee(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult SaveChallanDetailsForEmployee(ChallanViewModel model)
        {
            model = _fMSChallan.SaveChallanDetailsForEmployee(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetRegistrationIdListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            var list = _fMSChallan.GetRegistrationIdListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult UpdateSessionValue()
        {
            var flag = false;
            List<ChallanViewModel> currentDataList = (List<ChallanViewModel>)Session["TempChallanModel"];
            if (currentDataList.Count != 0 || currentDataList != null)
            {
                List<ChallanViewModel> modelList = new List<ChallanViewModel>();
                Session["TempChallanModel"] = modelList;
                flag = true;
            }
            return Json(flag, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult TempCalculationForPartialChallan(ChallanViewModel model)
        {
            model = _fMSChallan.TempCalculationForPartialChallan(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetAllPropertyTypes([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            var list = _fMSChallan.GetAllPropertyTypes(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetAllConfigValuesByTypeName([DataSourceRequest]DataSourceRequest request, string masterParam)
        {
            var list = _fMSChallan.GetAllConfigValuesByTypeName(request, masterParam);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetGeneralAdminPropertyAsDataSource([DataSourceRequest]DataSourceRequest request, PropertyViewModel model)
        {
            //var list = _fMSChallan.GetAllSearchedPropertyData(request, model);
            DataSourceResult list = _fMSChallan.GetGeneralAdminPropertyAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetJALConsumerDetailsById(ChallanViewModel model)
        {
            model = GetJalConsumerDetailsByWebService(model);
            if (model.IsClientExist == true)
            {
                model = _fMSChallan.GetPropertyDetailByConsumerId(model);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        private ChallanViewModel GetJalConsumerDetailsByWebService(ChallanViewModel model)
        {
            if (!string.IsNullOrEmpty(model.ConsumerNumber) && model.Rid != null && model.Rid > 0)
            {
                JALWebServiceReference.Bill_Details billDetails = new JALWebServiceReference.Bill_Details();
                var jsonString = billDetails.BillDetailsJSON(model.ConsumerNumber);
                if (jsonString != "Record is not Avaliable .")
                {
                    JArray jsonArr = JArray.Parse(jsonString);
                    var item = jsonArr[0];
                    var dept = (string)item["CON_TP"];
                    model.DepartmentName = dept;
                    model.Challan_Id = (string)item["CHALLAN_NO"];
                    model.Allottee = (string)item["NAME"];
                    model.Sector = (string)item["SECTOR"];
                    model.Block = (string)item["BLK_NO"];
                    model.Plot_No = (string)item["FLAT_PLOT_NO"];
                    model.WaterCharges = Convert.ToDecimal((string)item["BILL_AMOUNT"]);
                    model.ArrearCharges = Convert.ToDecimal((string)item["AREAR"]);
                    model.ArrearInterest = Convert.ToDecimal((string)item["AREAR_INT"]);
                    model.CessTax = Convert.ToDecimal((string)item["CESS_AMT"]);
                    model.BillStartDate = (string)item["BILL_FROM_DATE"];
                    model.BillEndDate = (string)item["BILL_UPTO_DATE"];
                    model.StartDate = Convert.ToDateTime((string)item["BILL_FROM_DATE"]);

                    model.IsDuesExist = true; // if dues is greater than zero
                    model.IsJalDuesPaid = false; //if dues is greater than zero
                    model.IsClientExist = true;
                }
                else
                {
                    model.IsClientExist = false; //Record is not Avaliable .
                    model.IsDuesExist = false; // if dues is zero
                    model.IsJalDuesPaid = true; //if dues is zero
                }
            }

            return model;
        }
        [AllowAnonymous]
        public JsonResult GetDepartmentList([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            var list = _fMSChallan.GetDepartmentList(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetDivisionListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetDivisionListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetChallanDetailsForDisplay(ChallanViewModel model)
        {
            model = _fMSChallan.DisplayChallan(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetExChallanDetailByChallanId(ChallanViewModel model)
        {
            model = _fMSChallan.GetExChallanDetailByChallanId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetCategoryList([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            var list = _fMSChallan.GetCategoryList(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetPayableAmountListAsDataSource([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            var list = _fMSChallan.GetPayableAmountListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetOnlinePaymentChallanById(ChallanViewModel model)
        {
            model = _fMSChallan.GetOnlinePaymentChallanById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult PayOnlineChallanById(ChallanViewModel model)
        {
            model = _fMSChallan.PayOnlineChallanById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public void PayOnlineChallan(ChallanViewModel model)
        {
            PaymentGateway pg = new PaymentGateway();
            //pg.PayChallanToCanaraBank(model);
            pg.PayChallanToHDFC(model);
        }

        public JsonResult GetChallanDetailsBYId(ChallanViewModel challan)
        {
            challan = _fMSChallan.GetChallanDetailsBYId(challan);
            return null;
        }

        public JsonResult GetChallanChargeDetailsForEdit([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            var list = _fMSChallan.GetChallanChargeDetailsForEdit(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetModifiedChallanChargeDetails([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            var list = _fMSChallan.GetModifiedChallanChargeDetails(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveTempChallanChargesForEdit(ChallanViewModel model)
        {
            model.UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            model.RoleId = _sessionProvider.SessionCurrentUserDetail.RoleId;
            model = _fMSChallan.SaveTempChallanChargesForEdit(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateChallanDetails(ChallanViewModel model)
        {
            model.UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            model = _fMSChallan.UpdateChallanDetails(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveUpdatedChallanForApproval(ChallanViewModel model)
        {
            model.UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            model = _fMSChallan.SaveUpdatedChallanForApproval(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetReceiptHeadListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetReceiptHeadListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetReceiptSubHeadListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetReceiptSubHeadListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult SaveAndGenerateSalaryBillChallan(ReceiptChallanViewModel model)
        {
            model = _fMSChallan.SaveAndGenerateSalaryBillChallan(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult Verify()
        {
            return View();
        }

        [AllowAnonymous]
        public JsonResult VerifyChallanAndReceipt(ReceiptChallanViewModel model)
        {
            model = _fMSChallan.VerifyChallanAndReceipt(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        //[AllowAnonymous]
        public ActionResult NoidaJal()
        {
            return View();
        }

        public JsonResult GetAllReceiptHeadListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetAllReceiptHeadListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBankListForChallanAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetBankListForChallanAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult SaveAndGenerateChallan(ChallanViewModel model)
        {
            //if (_sessionProvider.SessionCurrentUserDetail != null)
            //{
            //    model.Created_By = _sessionProvider.SessionCurrentUserDetail.UserID;
            //}

            model = _fMSChallan.SaveAndGenerateChallan(model);
            //if (model.Bank_Id == 47 && model.Challan_Id != null && model.Challan_Id != "")
            //{
            //    var res = GetIDBIServiceResponse(model);
            //    WriteToFile(model.Challan_Id + ":--" + Environment.NewLine, model.Challan_Id);
            //    WriteToFile(res, model.Challan_Id);
            //    WriteToFile("***********************************************", model.Challan_Id);
            //    var result = _fMSChallan.SaveIDBIServiceResponse(model, res);
            //}
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult DownloadAuthorityChallan(int? challanId)
        {
            if (challanId != null && challanId > 0)
            {
                string _ReportFile = string.Empty;
                string _FileName = string.Empty;

                var challan = new ChallanViewModel { Id = challanId.Value };
                ChallanViewModel model = _fMSChallan.GetDetailsByIdToDownloadChallan(challan);
                _FileName = "ChallanNo_" + model.Challan_Id + ".pdf";
                if (model.Department_Id == 2)
                {
                    _ReportFile = "JalChallan.rdlc";
                }
                else if (model.Department_Id == 4)
                {
                    _ReportFile = "SalaryBillChallan.rdlc";
                }
                else
                {
                    _ReportFile = "PropertyChallan.rdlc";
                }

                ReportParameter _rp_ChallanDate = new ReportParameter("ReportParameter_ChallanDate", model.Generate_Date.Value.ToString("dd-MM-yyyy"));
                ReportParameter _rp_AmountInWords = new ReportParameter("ReportParameter_TotalAmountInWords", model.TotalAmountInWords);
                ReportParameter _rp_ChallanId = new ReportParameter("ReportParameter_ChallanId", model.Challan_Id);
                ReportParameter _rp_Department = new ReportParameter("ReportParameter_Department", model.DepartmentName);
                ReportParameter _rp_PaymentType = new ReportParameter("ReportParameter_PaymentType", model.PaymentType);

                ReportParameter[] reportParameters = new ReportParameter[] { _rp_ChallanDate, _rp_ChallanId, _rp_Department, _rp_AmountInWords, _rp_PaymentType };

                var ChallanList = new List<ChallanViewModel>();
                ChallanList.Add(model);
                ReportDataSource datasource1 = new ReportDataSource("ApplicantInfoDataSet", ChallanList);
                ReportDataSource datasource2 = new ReportDataSource("TransactionInfoDataSet", model.TransactionHeadList);

                try
                {
                    Warning[] warnings;
                    string[] streamIds;
                    string mimeType = string.Empty;
                    string encoding = string.Empty;
                    string extension = string.Empty;
                    ReportViewer viewer = new ReportViewer();
                    viewer.LocalReport.Refresh();
                    var ReportPath = Server.MapPath(@"\Reports\") + _ReportFile;
                    viewer.LocalReport.ReportPath = ReportPath;

                    if (reportParameters != null)
                        viewer.LocalReport.SetParameters(reportParameters);

                    viewer.LocalReport.DataSources.Add(datasource1);
                    viewer.LocalReport.DataSources.Add(datasource2);
                    viewer.LocalReport.EnableHyperlinks = true;

                    byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                    ////Download File
                    HttpContext.Response.Buffer = true;
                    HttpContext.Response.Clear();
                    HttpContext.Response.ContentType = mimeType;
                    HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + _FileName);
                    HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                    HttpContext.Response.Flush(); // send it to the client to download 
                    HttpContext.Response.End();
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
            }

            return null;
        }

        [AllowAnonymous]
        public JsonResult GetReceiptTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetReceiptTypeListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetReceiptHeadMasterAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            //DataSourceResult list1 = _fMSChallan.GetReceiptHeadListAsDataSource(request, model);
            DataSourceResult list = _fMSChallan.GetReceiptHeadMasterAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult GetReceiptGSTEnablementAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetReceiptGSTEnablementAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetGeneralPropertyCategoryAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetGeneralPropertyCategoryAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetVendingZoneListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetVendingZoneListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Property()
        {
            return View();
        }

        public JsonResult GetSectorListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetSectorListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBlockListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetBlockListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPlotListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetPlotListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPropertyInfoByPropertyNo(PropertyViewModel model)
        {
            model = _fMSChallan.GetPropertyInfoByPropertyNo(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        //[AllowAnonymous]
        public JsonResult GetChallanListAsDataSource([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            DataSourceResult list = _fMSChallan.GetChallanListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetChallanInfoDetailById(ChallanViewModel model)
        {
            model = _fMSChallan.GetChallanInfoDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateChallanReceiptDetailById(ChallanViewModel model)
        {
            //model.UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            model = _fMSChallan.UpdateChallanReceiptDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetChallanBankListAsDataSource([DataSourceRequest]DataSourceRequest request, BankViewModel model)
        {
            DataSourceResult list = _fMSChallan.GetChallanBankListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetPropertyTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetPropertyTypeListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetApplicantInfoDetailById(ChallanViewModel model)
        {
            ChallanViewModel data = _fMSChallan.GetApplicantInfoDetailById(model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBankListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetBankListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetBranchListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetBranchListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetReceiptChallanBankAccountAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetReceiptChallanBankAccountAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetReceiptChallanBankAccountDetailById([DataSourceRequest]DataSourceRequest request, ChallanBankAccountVM model)
        {
            ChallanBankAccountVM list = _fMSChallan.GetReceiptChallanBankAccountDetailById(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // to do
        [AllowAnonymous]
        public JsonResult GetExChallanFinancialYearListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownListVM model)
        {
            DataSourceResult list = _fMSChallan.GetExChallanFinancialYearListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetExChallanListAsDataSource([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            DataSourceResult list = _fMSChallan.GetExChallanListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        #region Log 
        private void WriteToFile(string Message, string challanNo)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\IDBILogs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            //string savePath = "C:\\Users\\niharika.sahoo\\Desktop\\PIMS_FMS CHALLAN INTEGRATION\\PMSTest";
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\IDBILogs\\Response_Log_" + challanNo + "_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".txt";
            if (!System.IO.File.Exists(filepath))
            {
                // Create a file to write to.   
                using (StreamWriter sw = System.IO.File.CreateText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
            else
            {
                using (StreamWriter sw = System.IO.File.AppendText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
        }
        #endregion
    }
}