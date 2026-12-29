using log4net;
using Newtonsoft.Json;
using NST.Noida.ERP.FMS.API.Challan.Filters;
using NST.Noida.ERP.FMS.API.Repository;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http;

namespace NST.Noida.ERP.FMS.API.Challan.Controllers
{
    [Authorize]
    [CustomExceptionFilter]
    public class ReceiptController : ApiController
    {
        private readonly string key = ConfigurationManager.AppSettings["BANK_API_KEY"].ToString();
        private readonly string salt = ConfigurationManager.AppSettings["BANK_API_SALT"].ToString();
        private readonly List<string> _NOIDA_ADMIN = new List<string> { "ADMIN", "NOIDA_JAL", "PLANNING", "COMPLETION" };
        private readonly IChallanRepository _challanRepository;
        private readonly ICommonApiRepository _commonRepository;
        //Log
        private static readonly ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public ReceiptController(IChallanRepository challanRepository, ICommonApiRepository commonRepository)
        {
            _challanRepository = challanRepository;
            _commonRepository = commonRepository;
        }

        private string GetClaims()
        {
            var identity = User.Identity as ClaimsIdentity;
            return identity.Name;
        }

        private ApiResponseVM GetChallanInfoApiResponse(int? code, string message, string BankId, string ChallanNo, decimal? Amount, string OF1, string OF2, string OF3)
        {
            ApiResponseVM validationResponse = new ApiResponseVM
            {
                StatusCode = code,
                StatusMessage = message,
                BankId = BankId,
                OF3 = OF3,
                OF2 = OF2,
                OF1 = OF1,
                Amount = Amount,
                ChallanNo = ChallanNo
            };
            return validationResponse;
        }

        //private ReturnStatusCode GetStatus(string message, int code, string Voucher, string OF1, string OF2, string OF3, string BankTransactionNo, string ChallanNo)
        //{
        //    ReturnStatusCode returnStatus = new ReturnStatusCode
        //    {
        //        StatusCode = code,
        //        StatusMessage = message,
        //        VoucherNumber = Voucher,
        //        OF3 = OF3,
        //        OF2 = OF2,
        //        OF1 = OF1,
        //        BankTransactionNo = BankTransactionNo,
        //        ChallanNo = ChallanNo
        //    };
        //    return returnStatus;
        //}

        private ApiResponseVM GenerateApiResponse(string message, int code, string Voucher, string OF1, string OF2, string OF3, string BankTransactionNo, string ChallanNo)
        {
            ApiResponseVM _apiResponse = new ApiResponseVM
            {
                StatusCode = code,
                StatusMessage = message,
                VoucherNumber = Voucher,
                OF3 = OF3,
                OF2 = OF2,
                OF1 = OF1,
                BankTransactionNo = BankTransactionNo,
                ChallanNo = ChallanNo
            };
            return _apiResponse;
        }

        private ApiResponseVM GenerateChallanApiResponse(ChallanViewModel model)
        {
            var data = new ApiResponseVM
            {
                ChallanNo = model.Challan_Id,
                ChallanContent = model.HtmlContent,
                StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                StatusMessage = string.IsNullOrEmpty(model.DisplayType) ? "CHALLAN CREATED SUCCESSFULLY." : "SUCCESS",
                Message = string.IsNullOrEmpty(model.DisplayType) ? "CHALLAN CREATED SUCCESSFULLY." : "SUCCESS",
                Status = "SUCCESS"
            };
            return data;
        }

        private ApiResponseVM GetChallanValidityStatus(ApiResponseVM model)
        {
            model = _challanRepository.GetChallanValidityStatus(model);
            return model;
        }

        //[HttpGet]
        //[HttpPost]
        //[ActionName("GetChallanDetails")]
        //[Route("api/Receipt/GetChallanDetails")]
        //public HttpResponseMessage GetChallanDetails(string challanId, string BankId, decimal? Amount, string OF1, string OF2, string OF3)
        //{
        //    var user = GetClaims();
        //    var message = string.Empty;
        //    log.Info("USER: " + user + ", Action: GetChallanDetails");

        //    if (BankId == null || BankId == "")
        //    {
        //        message = message + ", " + "BankId: " + ValidationMessages.API_BlankData;
        //        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, OF3, "", "");
        //        //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, OF3, "", ""));
        //        log.Info("response: " + JsonConvert.SerializeObject(_apiResponse));
        //        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //    }
        //    else
        //    {
        //        if (user.ToLower() == BankId.ToLower())
        //        {
        //            if (challanId == null || challanId == "")
        //            {
        //                message = "ChallanId: " + ValidationMessages.API_BlankData;
        //                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, OF3, "", "");
        //                //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, OF3, "", ""));
        //                log.Info("response: " + JsonConvert.SerializeObject(_apiResponse));
        //                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //            }
        //            else
        //            {
        //                var validate = _challanRepository.ValidateBank(challanId, BankId);
        //                if (validate.Status == ErrorStatus.Active)
        //                {
        //                    ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
        //                    {
        //                        ChallanNo = challanId,
        //                        ChallanAmount = Amount,
        //                        RecieptType = "GetChallan"
        //                    };
        //                    var details = _challanRepository.ValidateDemandDraft(receiptDetails);  //1st sep (doubt)
        //                    if (details.Status == ErrorStatus.Active)
        //                    {
        //                        var challandata = _challanRepository.GetChallanByChallanId(challanId, BankId, Amount);
        //                        //var status = GetStatus(validate.Message, Convert.ToInt32(HttpStatusCode.OK), "", OF1, OF2, OF3, "", "");
        //                        if (challandata != null)
        //                        {
        //                            ChallanVM challan = new ChallanVM
        //                            {
        //                                Challan_Id = challandata.Challan_Id,
        //                                IFSCCode = challandata.IFSCCode,
        //                                Sector_Name = challandata.Sector_Name,
        //                                Block_Name = challandata.Block_Name,
        //                                Plot_No = challandata.Plot_No,
        //                                Account_Number = challandata.Account_Number,
        //                                BankName = challandata.BankName,
        //                                BranchName = challandata.BranchName,
        //                                Allotee = challandata.Allottee,
        //                                Department = challandata.Department,
        //                                ChallanDate = String.Format("{0:dd-MM-yyyy}", challandata.Generate_Date),
        //                                ChallanAmount = challandata.TotalAmount.ToString(),
        //                                RegistrationId = challandata.Rid.ToString(),
        //                                OF1 = OF1,
        //                                OF2 = OF2,
        //                                OF3 = challandata.PaymentMode,
        //                                StatusCode = Convert.ToInt32(HttpStatusCode.OK), //status.StatusCode,
        //                                StatusMessage = validate.Message, //status.StatusMessage
        //                            };
        //                            if (challandata.TotalAmount == Amount)
        //                            {
        //                                log.Info("_response: " + JsonConvert.SerializeObject(challan));
        //                                return Request.CreateResponse(HttpStatusCode.OK, challan);
        //                            }
        //                            else
        //                            {
        //                                message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", ""));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", "");
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            message = "Challan: " + ValidationMessages.API_NotFound;
        //                            //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", ""));
        //                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", "");
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        message = details.Message;
        //                        //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF3, OF2, OF3, "", ""));
        //                        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", "");
        //                        log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                    }
        //                }
        //                else
        //                {
        //                    message = validate.Message;
        //                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF3, OF2, OF3, "", ""));
        //                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", "");
        //                    log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            message = ValidationMessages.API_Unauthorized;
        //            //return Request.CreateResponse(HttpStatusCode.Unauthorized, GetStatus(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", OF1, OF2, OF3, "", ""));
        //            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", OF1, OF2, OF3, "", "");
        //            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //        }
        //    }
        //}

        //[HttpPost]
        //[ActionName("AddReceiptVoucher")]
        //[Route("api/Receipt/AddReceiptVoucher")]
        //public HttpResponseMessage AddReceiptVoucher(DateTime? ClearanceDate, DateTime? DepositeDate, string BankTransactionNo, string ChallanNo, string PaymentMode, string User, decimal? Amount, int? Status, string OF1, string OF2)
        //{
        //    var user = GetClaims();
        //    log.Info("USER: " + user + ", Action: AddReceiptVoucher");
        //    ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
        //    {
        //        ClearanceDate = ClearanceDate,
        //        DepositeDate = DepositeDate,
        //        SourceReferenceNo = BankTransactionNo,
        //        ChallanNo = ChallanNo,
        //        PaymentReceiveType = PaymentMode.ToUpper(),
        //        UserId = User,
        //        BankId = User,
        //        ChallanAmount = Amount,
        //        PaymentStatus = Status,
        //        PaymentList = _challanRepository.GetPaymentModeList(User),
        //        OF1 = OF1,
        //        OF2 = OF2
        //    };
        //    log.Info("Request Info: " + JsonConvert.SerializeObject(receiptDetails));
        //    if (!string.IsNullOrEmpty(receiptDetails.PaymentReceiveType) && !string.IsNullOrEmpty(receiptDetails.UserId))
        //    {
        //        var paymentModeDetails = _challanRepository.GetPaymentModeDetails(receiptDetails.UserId, receiptDetails.PaymentReceiveType);
        //        if (paymentModeDetails != null && paymentModeDetails.StatusCode == 200)
        //        {
        //            receiptDetails.PaymentReceiveType = paymentModeDetails.PaymentMode1;
        //            receiptDetails.PaymentReceiveTypeId = paymentModeDetails.PaymentMode_ConfigId;
        //            receiptDetails.ModeType = paymentModeDetails.ModeType;
        //        }
        //        else
        //        {
        //            var msg = "Payment Mode: " + ValidationMessages.API_InvalidEntry;
        //            //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(msg, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //            var _apiResponse = GenerateApiResponse(msg, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //        }
        //    }
        //    var message = ValidateIncomingDetails(receiptDetails);
        //    if (!string.IsNullOrEmpty(message))
        //    {
        //        //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //        log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //    }
        //    else
        //    {
        //        //var user = GetClaims();
        //        if (receiptDetails.UserId == null || receiptDetails.UserId == "")
        //        {
        //            message = "User: " + ValidationMessages.API_BlankData;
        //            //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //        }
        //        else
        //        {
        //            if (user.ToLower() == receiptDetails.UserId.ToLower())
        //            {
        //                var validate = _challanRepository.ValidateBank(receiptDetails.ChallanNo, receiptDetails.UserId);
        //                if (validate.Status == ErrorStatus.Active)
        //                {
        //                    //var validatePaymentMode = _challanRepository.ValidatePaymentMode(receiptDetails.ModeType, receiptDetails.ChallanNo);
        //                    //if (validatePaymentMode.Status == ErrorStatus.Active)
        //                    //{
        //                    //deposite demand draft
        //                    if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Pending)
        //                    {
        //                        var data = _challanRepository.DepositeDemandDraft(receiptDetails);
        //                        if (data.Status == ErrorStatus.Active)
        //                        {
        //                            //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                        else
        //                        {
        //                            //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                    }
        //                    //Cancel demand draft
        //                    else if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Cancel)
        //                    {
        //                        var data = _challanRepository.ClearDemandDraft(receiptDetails);
        //                        if (data.Status == ErrorStatus.Active)
        //                        {
        //                            //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                        else
        //                        {
        //                            //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                    }
        //                    //clear demand draft && create receipt
        //                    else if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Clear)
        //                    {
        //                        var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
        //                        if (challandata.ReturnType == ReturnType.Success)
        //                        {
        //                            var clearDD = _challanRepository.ClearDemandDraft(receiptDetails);
        //                            if (clearDD.Status == ErrorStatus.Active)
        //                            {
        //                                clearDD.Message = clearDD.Message + ", " + "Receipt: " + ValidationMessages.API_Success;
        //                                //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                            else
        //                            {   //1st sep
        //                                clearDD.Message = "Receipt: " + ValidationMessages.API_Success;
        //                                //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                ////return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(clearDD.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, ""));
        //                                var _apiResponse = GenerateApiResponse(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                        }
        //                        else if (challandata.ReturnType == ReturnType.Duplicate)
        //                        {
        //                            message = "Bank Transaction No: Duplicate.";
        //                            //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                        else if (challandata.ReturnType == ReturnType.Mismatch)
        //                        {
        //                            message = "Amount: " + ValidationMessages.API_Mismatch;
        //                            //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                        else
        //                        {
        //                            message = "Challan Number: " + ValidationMessages.API_DuplicateReceipt;
        //                            //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                    }
        //                    //create receipt
        //                    else
        //                    {
        //                        if (receiptDetails.PaymentList.Contains(receiptDetails.PaymentReceiveType) && receiptDetails.PaymentReceiveType != ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Clear)
        //                        {
        //                            var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
        //                            if (challandata.ReturnType == ReturnType.Success)
        //                            {
        //                                message = "Receipt: " + ValidationMessages.API_Success;
        //                                //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                            else if (challandata.ReturnType == ReturnType.Duplicate)
        //                            {
        //                                message = "Bank Transaction No: Duplicate.";
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                            else if (challandata.ReturnType == ReturnType.Mismatch)
        //                            {
        //                                message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                            else
        //                            {
        //                                message = "challan Number: " + ValidationMessages.API_DuplicateReceipt;
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            message = "Payment Mode/status: " + ValidationMessages.API_InvalidEntry;
        //                            //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    message = validate.Message;
        //                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                    log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                }
        //            }
        //            else
        //            {
        //                //return Request.CreateResponse(HttpStatusCode.Unauthorized, GetStatus(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", OF1, OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //            }
        //        }
        //    }
        //}

        [HttpGet]
        [HttpPost]
        [ActionName("GetChallanDetails")]
        [Route("api/Receipt/GetChallanDetails")]
        public HttpResponseMessage GetChallanDetails(string challanId, string BankId, decimal? Amount, string OF1, string OF2, string OF3)
        {
            var user = GetClaims();
            var message = string.Empty;
            var _headerlog = ": " + user + ",Action: GetChallanDetails, ";
            var _challanRequest = GetChallanInfoApiResponse(null, "", BankId, challanId, Amount, OF1, OF2, OF3);
            log.Info(_headerlog + " request Info: " + JsonConvert.SerializeObject(_challanRequest));

            if (string.IsNullOrEmpty(BankId))
            {
                message = "BankId: " + ValidationMessages.API_BlankData;
                var _apiResponse = GetChallanInfoApiResponse(Convert.ToInt32(HttpStatusCode.ExpectationFailed), message, BankId, challanId,Amount, OF1, OF2, OF3);
                log.Info(_headerlog + "response: " + JsonConvert.SerializeObject(_apiResponse));
                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
            }
            else
            {
                if (user.ToLower() == BankId.ToLower() || _NOIDA_ADMIN.Contains(user.ToUpper()))
                {
                    if (string.IsNullOrEmpty(challanId))
                    {
                        message = "ChallanId: " + ValidationMessages.API_BlankData;
                        //var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, OF3, "", challanId);
                        var _apiResponse = GetChallanInfoApiResponse(Convert.ToInt32(HttpStatusCode.ExpectationFailed), message, BankId, challanId, Amount, OF1, OF2, OF3);
                        log.Info(_headerlog + "response: " + JsonConvert.SerializeObject(_apiResponse));
                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                    }
                    else
                    {
                        ReceiptIncomeVM _challan = new ReceiptIncomeVM
                        {
                            ChallanNo = challanId,
                            ChallanAmount = Amount,
                            BankId = user,
                            RecieptType = "GetChallan"
                        };
                        //var _validation = _challanRepository.ValidateBank(challanId, BankId);
                        var _validation = _challanRepository.ValidateChallanReceiptBank(_challan);
                        if (_validation.StatusCode == 200)
                        {
                            var _ExChallan = _challanRepository.GetChallanByChallanId(challanId, BankId, Amount);
                            if (_ExChallan != null)
                            {
                                ChallanVM challan = new ChallanVM
                                {
                                    Challan_Id = _ExChallan.Challan_Id,
                                    IFSCCode = _ExChallan.IFSCCode,
                                    Sector_Name = _ExChallan.Sector,
                                    Block_Name = _ExChallan.Block,
                                    Plot_No = _ExChallan.Plot_No,
                                    Account_Number = _ExChallan.Account_Number,
                                    BankName = _ExChallan.BankName,
                                    BranchName = _ExChallan.BranchName,
                                    Allotee = _ExChallan.Allottee,
                                    Department = _ExChallan.DepartmentName,
                                    ChallanDate = String.Format("{0:dd-MM-yyyy}", _ExChallan.Generate_Date),
                                    ChallanAmount = _ExChallan.TotalAmount.ToString(),
                                    RegistrationId = _ExChallan.Rid.ToString(),
                                    OF1 = OF1,
                                    OF2 = OF2,
                                    OF3 = _ExChallan.PaymentMode,
                                    StatusCode = Convert.ToInt32(HttpStatusCode.OK),
                                    StatusMessage = "SUCCESS"
                                };
                                if (_ExChallan.TotalAmount == Amount)
                                {
                                    log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(challan));
                                    return Request.CreateResponse(HttpStatusCode.OK, challan);
                                }
                                else
                                {
                                    message = "Amount: " + ValidationMessages.API_Mismatch;
                                    //var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", challanId);
                                    var _apiResponse = GetChallanInfoApiResponse(Convert.ToInt32(HttpStatusCode.NotAcceptable), message, BankId, challanId, Amount, OF1, OF2, OF3);
                                    log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                                }
                            }
                            else
                            {
                                message = "Challan: " + ValidationMessages.API_NotFound;
                                //var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, OF3, "", challanId);
                                var _apiResponse = GetChallanInfoApiResponse(Convert.ToInt32(HttpStatusCode.NotAcceptable), message, BankId, challanId, Amount, OF1, OF2, OF3);
                                log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                            }
                        }
                        else
                        {
                            message = _validation.Message;
                            //var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", OF1, OF2, OF3, "", challanId);
                            var _apiResponse = GetChallanInfoApiResponse(_validation.StatusCode, message, BankId, challanId, Amount, OF1, OF2, OF3);
                            log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                    }
                }
                else
                {
                    message = ValidationMessages.API_Unauthorized;
                    //var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", OF1, OF2, OF3, "", challanId);
                    var _apiResponse = GetChallanInfoApiResponse(Convert.ToInt32(HttpStatusCode.Unauthorized), message, BankId, challanId, Amount, OF1, OF2, OF3);
                    log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                }
            }
        }

        [HttpPost]
        [ActionName("AddReceiptVoucher")]
        [Route("api/Receipt/AddReceiptVoucher")]
        public HttpResponseMessage AddReceiptVoucher(DateTime? ClearanceDate, DateTime? DepositeDate, string BankTransactionNo, string ChallanNo, string PaymentMode, string User, decimal? Amount, int? Status, string OF1, string OF2)
        {
            var user = GetClaims();
            var _headerlog = ": " + user + ",Action: AddReceiptVoucher, ";
            string message = string.Empty;
            //log.Info("USER: " + user + ", Action: AddReceiptVoucher");
            var _rdata = new { ClearanceDate = ClearanceDate, DepositeDate = DepositeDate, BankTransactionNo = BankTransactionNo, ChallanNo = ChallanNo, PaymentMode = PaymentMode, User = User, Amount = Amount, Status = Status, OF1 = OF1, OF2 = OF2 };
            log.Info(_headerlog + "Request Info: " + JsonConvert.SerializeObject(_rdata));
            ReceiptIncomeVM _apireceipt = new ReceiptIncomeVM
            {
                ClearanceDate = ClearanceDate,
                DepositeDate = DepositeDate,
                SourceReferenceNo = BankTransactionNo,
                ChallanNo = ChallanNo,
                PaymentReceiveType = PaymentMode.ToUpper(),
                UserId = User,
                BankId = User,
                ChallanAmount = Amount,
                PaymentStatus = Status,
                PaymentList = _challanRepository.GetPaymentModeList(User),
                OF1 = OF1,
                OF2 = OF2
            };
            //log.Info(_headerlog + "Request Info: " + JsonConvert.SerializeObject(_apireceipt));

            var _requestValidation = ValidateApiReceiptDetail(_apireceipt);
            if(_requestValidation.StatusCode == 202) //202 - Accepted
            {
                var _ExReceipt = _challanRepository.ValidateChallanReceiptBank(_apireceipt);
                if(_ExReceipt.StatusCode == 200)
                {
                    List<string> _ChequeDDList = _challanRepository.GetDDAndChequePaymentModeList(user);
                    if (_apireceipt.PaymentStatus == FMSConstant.BANK_PAYMENT_CLEAR)
                    {
                        if (_ChequeDDList.Contains(_apireceipt.PaymentReceiveType))
                        {
                            var clearDD = _challanRepository.ClearDemandDraft(_apireceipt);
                        }

                        var _receiptVoucher = _challanRepository.AddReceiptVoucher(_apireceipt);
                        if (_receiptVoucher.ReturnType == ReturnType.Success)
                        {
                            message = "Receipt: " + ValidationMessages.API_Success;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.OK), _receiptVoucher.VoucherNo, OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                            log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
                        }
                        else if (_receiptVoucher.ReturnType == ReturnType.Duplicate)
                        {
                            message = "Bank Transaction No: Duplicate.";
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                            log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                        else if (_receiptVoucher.ReturnType == ReturnType.Mismatch)
                        {
                            message = "Amount: " + ValidationMessages.API_Mismatch;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                            log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                        else if (_receiptVoucher.ReturnType == ReturnType.Exception)
                        {
                            var _apiResponseEx = GenerateApiResponse(_receiptVoucher.StatusMessage, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                            log.Info(_headerlog + "_responseEX: " + JsonConvert.SerializeObject(_apiResponseEx));

                            message = "Expectation Failed";
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                            log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                        else
                        {
                            message = "challan Number: " + ValidationMessages.API_DuplicateReceipt;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                            log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                    }
                    else
                    {
                        if (_ChequeDDList.Contains(_apireceipt.PaymentReceiveType))
                        {
                            var data = _challanRepository.ClearDemandDraft(_apireceipt);
                            if (data.Status == FMSConstant.STATUS_ACTIVE)
                            {
                                var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                                log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                                return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
                            }
                            else
                            {
                                message = "Payment Mode/status: " + ValidationMessages.API_InvalidEntry;
                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                                log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                            }

                        }
                        else
                        {
                            message = "Payment Mode/status: " + ValidationMessages.API_InvalidEntry;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", OF1, OF2, "", _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                            log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                        }
                    }
                }
                else
                {
                    var _apiResponse = GenerateApiResponse(_ExReceipt.Message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _apireceipt.OF1, _apireceipt.OF2, _apireceipt.OF3, _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                    log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                }
            }
            else
            {
                var _apiResponse = GenerateApiResponse(_requestValidation.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), _apireceipt.VoucherNo, _apireceipt.OF1, _apireceipt.OF2, _apireceipt.OF3, _apireceipt.SourceReferenceNo, _apireceipt.ChallanNo);
                log.Info(_headerlog + "_response: " + JsonConvert.SerializeObject(_apiResponse));
                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
            }
        }

        private string ValidateIncomingDetails(ReceiptIncomeVM _apiReceipt)
        {
            var user = GetClaims();
            var message = string.Empty;
            
            if (string.IsNullOrEmpty(_apiReceipt.UserId))
            {
                return "User: " + ValidationMessages.API_BlankData;
            }
            else if (user.ToLower() != _apiReceipt.UserId.ToLower())
            {
                return "User : " + ValidationMessages.API_Unauthorized;
            }
            else if (string.IsNullOrEmpty(_apiReceipt.ChallanNo))
            {
                return "Challan No : " + ValidationMessages.API_BlankData;
            }
            else if (string.IsNullOrEmpty(_apiReceipt.SourceReferenceNo))
            {
                return "Bank Transaction Number: " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.ChallanAmount == null)
            {
                return "Amount: " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.ClearanceDate == null)
            {
                return "Clearance Date : " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.ClearanceDate > DateTime.Now)
            {
                return "Clearance Date: " + ValidationMessages.API_CurrentDate;
            }
            else if (_apiReceipt.DepositeDate == null)
            {
                return "Deposite Date: " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.DepositeDate > DateTime.Now)
            {
                return "Deposite Date: " + ValidationMessages.API_CurrentDate;
            }
            else if (_apiReceipt.ClearanceDate < _apiReceipt.DepositeDate)
            {
                return "Clearance/Deposite Date: " + ValidationMessages.API_ClearanceDate;
            }
            else if (string.IsNullOrEmpty(_apiReceipt.PaymentReceiveType))
            {
                return "Payment Mode: " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.PaymentStatus == null || _apiReceipt.PaymentStatus <= 0)
            {
                return "Payment Status: " + ValidationMessages.API_BlankData;
            }
            else if (!_apiReceipt.PaymentList.Contains(_apiReceipt.PaymentReceiveType.ToUpperInvariant()))
            {
                return "Payment Mode: " + ValidationMessages.API_InvalidEntry;
            }
            //else if (_apiReceipt.PaymentReceiveType != ReceiptPaymentType.DD && _apiReceipt.PaymentStatus == BankPaymentStatus.PENDING)
            //{
            //    return "Status: " + ValidationMessages.API_InvalidEntry;
            //}
            //else if (_apiReceipt.PaymentReceiveType == ReceiptPaymentType.DD && (_apiReceipt.PaymentStatus == BankPaymentStatus.PENDING || _apiReceipt.PaymentStatus == BankPaymentStatus.Cancel))
            //{
            //    return "Status: " + ValidationMessages.API_InvalidEntry;
            //}
            else
            {
                return null;
            }
        }

        private ActionResponseVM ValidateApiReceiptDetail(ReceiptIncomeVM _receipt)
        {
            var user = GetClaims();
            var message = user + ": ";
            var _validation = new ActionResponseVM();
            var fydata = _challanRepository.GetFYData();
            List<string> _ChequeDDList = _challanRepository.GetDDAndChequePaymentModeList(user); // validation for DD/Cheque
            if (string.IsNullOrEmpty(_receipt.UserId))
            {
                message = message + ", User: " + ValidationMessages.API_BlankData;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (user.ToLower() != _receipt.UserId.ToLower())
            {
                message = ValidationMessages.API_Unauthorized;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (_receipt.ChallanNo == "" || _receipt.ChallanNo == null)
            {
                message = message + ", Challan No : " + ValidationMessages.API_BlankData;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (string.IsNullOrEmpty(_receipt.SourceReferenceNo))
            {
                message = message + "," + "BankTransaction/SourceReference No: " + ValidationMessages.API_BlankData;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (_receipt.ChallanAmount == null)
            {
                message = message + "," + "Amount: " + ValidationMessages.API_BlankData;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (_receipt.DepositeDate == null)
            {
                message = message + "," + "Deposite Date: " + ValidationMessages.API_BlankData;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (_receipt.PaymentStatus == FMSConstant.BANK_PAYMENT_CLEAR) //!_ChequeDDList.Contains(_receipt.PaymentReceiveType.Trim()) 
            {
                if (_receipt.ClearanceDate == null)
                {
                    message = message + ", " + "Clearance Date : " + ValidationMessages.API_BlankData;
                    _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    _validation.StatusId = _receipt.PaymentStatus;
                    _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                    _validation.Message = message;
                    return _validation;
                }
                else if (_receipt.ClearanceDate < _receipt.DepositeDate)
                {
                    message = message + ", Clearance Date: " + ValidationMessages.API_ClearanceDate;
                    _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    _validation.StatusId = _receipt.PaymentStatus;
                    _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                    _validation.Message = message;
                    return _validation;
                }
                else if (DateTime.Now < _receipt.ClearanceDate)
                {
                    message = message + ", Clearance Date: " + ValidationMessages.API_CurrentDate;
                    _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    _validation.StatusId = _receipt.PaymentStatus;
                    _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                    _validation.Message = message;
                    return _validation;
                }
                else
                {
                    _validation.StatusCode = Convert.ToInt32(HttpStatusCode.Accepted);
                    _validation.StatusId = _receipt.PaymentStatus;
                    _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                    _validation.Message = message + "";
                    return _validation;
                }
            }
            else if (_receipt.PaymentStatus == null || _receipt.PaymentStatus <= 0)
            {
                message = message + ", Payment Status: " + ValidationMessages.API_BlankData;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (_receipt.PaymentReceiveType == null || _receipt.PaymentReceiveType == "")
            {
                message = message + "," + "payment Mode: " + ValidationMessages.API_BlankData;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else if (!_receipt.PaymentList.Contains(_receipt.PaymentReceiveType.ToUpperInvariant()))
            {
                message = message + "," + "payment Mode: " + _receipt.PaymentReceiveType + ": " + ValidationMessages.API_InvalidEntry;
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message;
                return _validation;
            }
            else
            {
                _validation.StatusCode = Convert.ToInt32(HttpStatusCode.Accepted);
                _validation.StatusId = _receipt.PaymentStatus;
                _validation.PaymentMode = FMSConstant.RECEIPT_MODE_CRNIF;
                _validation.Message = message + "";
                return _validation;
            }
        }

        //[HttpGet]
        //[HttpPost]
        //[ActionName("GetChallanInfo")]
        //[Route("api/Receipt/GetChallanInfo")]
        //public HttpResponseMessage GetChallanInfo(APIReceiptDetailsVM apiReceiptInfo)
        //{
        //    var user = GetClaims();
        //    log.Info("USER: " + user + ", Action: GetChallanInfo");
        //    log.Info("Request Info: " + JsonConvert.SerializeObject(apiReceiptInfo));
        //    apiReceiptInfo.ChallanNo = string.IsNullOrEmpty(apiReceiptInfo.ChallanNo) ? apiReceiptInfo.challanId : apiReceiptInfo.ChallanNo;
        //    var message = string.Empty;
        //    if (apiReceiptInfo.BankId == null || apiReceiptInfo.BankId == "")
        //    {
        //        message = message + ", " + "BankId: " + ValidationMessages.API_BlankData;
        //        //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", ""));
        //        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, apiReceiptInfo.SourceReferenceNo, apiReceiptInfo.ChallanNo);
        //        log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //    }
        //    else
        //    {
        //        if (user.ToLower() == apiReceiptInfo.BankId.ToLower())
        //        {
        //            if (apiReceiptInfo.challanId == null || apiReceiptInfo.challanId == "")
        //            {
        //                message = "ChallanId: " + ValidationMessages.API_BlankData;
        //                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", ""));
        //                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, apiReceiptInfo.SourceReferenceNo, apiReceiptInfo.ChallanNo);
        //                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //            }
        //            else
        //            {
        //                var validate = _challanRepository.ValidateBank(apiReceiptInfo.challanId, apiReceiptInfo.BankId);
        //                if (validate.Status == ErrorStatus.Active)
        //                {
        //                    ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
        //                    {
        //                        ChallanNo = apiReceiptInfo.challanId,
        //                        ChallanAmount = apiReceiptInfo.Amount,
        //                        BankId = apiReceiptInfo.BankId,
        //                        RecieptType = "GetChallan"
        //                    };
        //                    ActionResponseVM _Validation = _challanRepository.ValidateChallanReceiptBank(receiptDetails);
        //                    var details = _challanRepository.ValidateDemandDraft(receiptDetails);  //1st sep (doubt)
        //                    if (details.Status == ErrorStatus.Active)
        //                    {
        //                        var challandata = _challanRepository.GetChallanByChallanId(apiReceiptInfo.challanId, apiReceiptInfo.BankId, apiReceiptInfo.Amount);
        //                        //var status = GetStatus(validate.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                        var _validationMessage = validate.Message;
        //                        var _STATUS_CODE = Convert.ToInt32(HttpStatusCode.OK);
        //                        if (challandata != null)
        //                        {
        //                            ChallanVM challan = new ChallanVM
        //                            {
        //                                Challan_Id = challandata.Challan_Id,
        //                                IFSCCode = challandata.IFSCCode,
        //                                Sector_Name = challandata.Sector_Name,
        //                                Block_Name = challandata.Block_Name,
        //                                Plot_No = challandata.Plot_No,
        //                                Account_Number = challandata.Account_Number,
        //                                BankName = challandata.BankName,
        //                                BranchName = challandata.BranchName,
        //                                Allotee = challandata.Allottee,
        //                                Department = challandata.Department,
        //                                ChallanDate = String.Format("{0:dd-MM-yyyy}", challandata.Generate_Date),
        //                                ChallanAmount = challandata.TotalAmount.ToString(),
        //                                RegistrationId = challandata.Rid.ToString(),
        //                                OF1 = apiReceiptInfo.OF1,
        //                                OF2 = apiReceiptInfo.OF2,
        //                                //OF3 = apiReceiptInfo.OF3,
        //                                OF3=challandata.PaymentMode,
        //                                StatusCode = _STATUS_CODE,
        //                                StatusMessage = _validationMessage
        //                            };
        //                            if (challandata.TotalAmount == apiReceiptInfo.Amount)
        //                            {
        //                                log.Info("_response: " + JsonConvert.SerializeObject(challan));
        //                                return Request.CreateResponse(HttpStatusCode.OK, challan);
        //                            }
        //                            else
        //                            {
        //                                message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", ""));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, apiReceiptInfo.SourceReferenceNo, apiReceiptInfo.ChallanNo);
        //                                log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            message = "Challan: " + ValidationMessages.API_NotFound;
        //                            //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", ""));
        //                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, apiReceiptInfo.SourceReferenceNo, apiReceiptInfo.ChallanNo);
        //                            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        message = validate.Message;
        //                        //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF3, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", ""));
        //                        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, apiReceiptInfo.SourceReferenceNo, apiReceiptInfo.ChallanNo);
        //                        log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                    }
        //                }
        //                else
        //                {
        //                    message = validate.Message;
        //                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF3, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", ""));
        //                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, apiReceiptInfo.SourceReferenceNo, apiReceiptInfo.ChallanNo);
        //                    log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            message = ValidationMessages.API_Unauthorized;
        //            //return Request.CreateResponse(HttpStatusCode.Unauthorized, GetStatus(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", ""));
        //            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, apiReceiptInfo.SourceReferenceNo, apiReceiptInfo.ChallanNo);
        //            log.Info("_response: " + JsonConvert.SerializeObject(_apiResponse));
        //            return Request.CreateResponse(HttpStatusCode.Unauthorized, _apiResponse);
        //        }
        //    }
        //}

        //[HttpPost]
        //[ActionName("CreateReceiptVoucher")]
        //[Route("api/Receipt/CreateReceiptVoucher")]
        //public HttpResponseMessage CreateReceiptVoucher(APIReceiptDetailsVM apiReceiptDetail)
        //{
        //    var user = GetClaims();
        //    log.Info("USER: " + user + ", Action: CreateReceiptVoucher");
        //    log.Info(user + ": _Request Info: " + JsonConvert.SerializeObject(apiReceiptDetail));
        //    ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
        //    {
        //        ClearanceDate = apiReceiptDetail.ClearanceDate,
        //        DepositeDate = apiReceiptDetail.DepositeDate,
        //        SourceReferenceNo = apiReceiptDetail.BankTransactionNo,
        //        ChallanNo = apiReceiptDetail.ChallanNo,
        //        PaymentReceiveType = apiReceiptDetail.PaymentMode,
        //        UserId = apiReceiptDetail.User,
        //        ChallanAmount = apiReceiptDetail.Amount,
        //        PaymentStatus = apiReceiptDetail.Status,
        //        PaymentList = _challanRepository.GetPaymentModeList(apiReceiptDetail.User),
        //        OF1 = apiReceiptDetail.OF1,
        //        OF2 = apiReceiptDetail.OF2
        //    };
        //    if (!string.IsNullOrEmpty(receiptDetails.PaymentReceiveType) && !string.IsNullOrEmpty(receiptDetails.UserId))
        //    {
        //        var paymentModeDetails = _challanRepository.GetPaymentModeDetails(receiptDetails.UserId, receiptDetails.PaymentReceiveType);
        //        if (paymentModeDetails != null && paymentModeDetails.StatusCode == 200)
        //        {
        //            receiptDetails.PaymentReceiveType = paymentModeDetails.PaymentMode1;
        //            receiptDetails.PaymentReceiveTypeId = paymentModeDetails.PaymentMode_ConfigId;
        //        }
        //        else
        //        {
        //            var message = "Payment Mode: " + ValidationMessages.API_InvalidEntry;
        //            //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(msg, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //            log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //        }
        //    }
        //    if (receiptDetails.ChallanNo == null || receiptDetails.ChallanNo == "")
        //    {
        //        var message = "Challan No: " + ValidationMessages.API_BlankData;
        //        //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(msg, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //        log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //        return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //    }
        //    else
        //    {
        //        var message = ValidateIncomingDetails(receiptDetails);
        //        if (!string.IsNullOrEmpty(message))
        //        {
        //            //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //            log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //        }
        //        else
        //        {
        //            //var user = GetClaims();
        //            if (receiptDetails.UserId == null || receiptDetails.UserId == "")
        //            {
        //                message = "User: " + ValidationMessages.API_BlankData;
        //                //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //            }
        //            else
        //            {
        //                if (user.ToLower() == receiptDetails.UserId.ToLower())
        //                {
        //                    var validate = _challanRepository.ValidateBank(receiptDetails.ChallanNo, receiptDetails.UserId);
        //                    if (validate.Status == ErrorStatus.Active)
        //                    {
        //                        //deposite demand draft
        //                        if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Pending)
        //                        {
        //                            var data = _challanRepository.DepositeDemandDraft(receiptDetails);
        //                            if (data.Status == ErrorStatus.Active)
        //                            {
        //                                //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
        //                            }
        //                            else
        //                            {
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                            }
        //                        }
        //                        //Cancel demand draft
        //                        else if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Cancel)
        //                        {
        //                            var data = _challanRepository.ClearDemandDraft(receiptDetails);
        //                            if (data.Status == ErrorStatus.Active)
        //                            {
        //                                //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
        //                            }
        //                            else
        //                            {
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                            }
        //                        }
        //                        //clear demand draft && create receipt
        //                        else if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Clear)
        //                        {
        //                            //var details = _challanRepository.ValidateDemandDraft(receiptDetails);
        //                            //if (details.Status == ErrorStatus.Active)
        //                            //{
        //                            var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
        //                            if (challandata.ReturnType == ReturnType.Success)
        //                            {
        //                                var clearDD = _challanRepository.ClearDemandDraft(receiptDetails);
        //                                if (clearDD.Status == ErrorStatus.Active)
        //                                {
        //                                    clearDD.Message = clearDD.Message + ", " + "Receipt: " + ValidationMessages.API_Success;
        //                                    //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                    var _apiResponse = GenerateApiResponse(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                    return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
        //                                }
        //                                else
        //                                {   //todo
        //                                    clearDD.Message = "Receipt: " + ValidationMessages.API_Success;
        //                                    //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                    ////return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(clearDD.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, ""));
        //                                    var _apiResponse = GenerateApiResponse(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                    return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
        //                                }
        //                            }
        //                            else if (challandata.ReturnType == ReturnType.Duplicate)
        //                            {
        //                                message = "Bank Transaction No: Duplicate.";
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                            }
        //                            else if (challandata.ReturnType == ReturnType.Mismatch)
        //                            {
        //                                message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                            }
        //                            else
        //                            {
        //                                message = "Challan Number: " + ValidationMessages.API_DuplicateReceipt;
        //                                //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                            }
        //                            //}
        //                            //else
        //                            //{
        //                            //    message = validate.Message;
        //                            //    return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, ""));
        //                            //}
        //                        }
        //                        //create receipt
        //                        else
        //                        {
        //                            if (receiptDetails.PaymentList.Contains(receiptDetails.PaymentReceiveType) && receiptDetails.PaymentReceiveType != ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Clear)
        //                            {
        //                                //&& (receiptDetails.PaymentReceiveType == ReceiptPaymentType.RTGS || receiptDetails.PaymentReceiveType == ReceiptPaymentType.Cash || receiptDetails.PaymentReceiveType == ReceiptPaymentType.NEFT || receiptDetails.PaymentReceiveType == ReceiptPaymentType.IMPS || receiptDetails.PaymentReceiveType == ReceiptPaymentType.Cheque || receiptDetails.PaymentReceiveType == ReceiptPaymentType.FundTransfer)
        //                                var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
        //                                if (challandata.ReturnType == ReturnType.Success)
        //                                {
        //                                    message = "Receipt: " + ValidationMessages.API_Success;
        //                                    //return Request.CreateResponse(HttpStatusCode.OK, GetStatus(message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                    return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
        //                                }
        //                                else if (challandata.ReturnType == ReturnType.Duplicate)
        //                                {
        //                                    message = "Bank Transaction No: Duplicate.";
        //                                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                                }
        //                                else if (challandata.ReturnType == ReturnType.Mismatch)
        //                                {
        //                                    message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                                }
        //                                else
        //                                {
        //                                    message = "challan Number: " + ValidationMessages.API_DuplicateReceipt;
        //                                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                                }
        //                            }
        //                            else
        //                            {
        //                                message = "Payment Mode/status: " + ValidationMessages.API_InvalidEntry;
        //                                //return Request.CreateResponse(HttpStatusCode.ExpectationFailed, GetStatus(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        message = validate.Message;
        //                        //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                        log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
        //                    }
        //                }
        //                else
        //                {
        //                    //return Request.CreateResponse(HttpStatusCode.Unauthorized, GetStatus(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo));
        //                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
        //                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
        //                    return Request.CreateResponse(HttpStatusCode.Unauthorized, _apiResponse);
        //                }
        //            }
        //        }
        //    }
        //}

        [HttpGet]
        [HttpPost]
        [ActionName("GetChallanInfo")]
        [Route("api/Receipt/GetChallanInfo")]
        public HttpResponseMessage GetChallanInfo(APIReceiptDetailsVM _apiChallanInfo)
        {
            var user = GetClaims();
            var _headerlog = ": " + user + ", Action: GetChallanInfo, ";
            var message = string.Empty;
            if (_apiChallanInfo != null)
            {
                log.Info(_headerlog + "Request Info: " + JsonConvert.SerializeObject(_apiChallanInfo));
                _apiChallanInfo.ChallanNo = string.IsNullOrEmpty(_apiChallanInfo.ChallanNo) ? _apiChallanInfo.challanId : _apiChallanInfo.ChallanNo;
               
                if (_apiChallanInfo.BankId == null || _apiChallanInfo.BankId == "")
                {
                    message = message + ", " + "BankId: " + ValidationMessages.API_BlankData;
                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _apiChallanInfo.OF1, _apiChallanInfo.OF2, _apiChallanInfo.OF3, _apiChallanInfo.SourceReferenceNo, _apiChallanInfo.ChallanNo);
                    log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                }
                else if (user.ToLower() != "admin" && user.ToLower() != _apiChallanInfo.BankId.ToLower())//user.ToLower() != _apiChallanInfo.BankId.ToLower()
                {
                    message = ValidationMessages.API_Unauthorized;
                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", _apiChallanInfo.OF1, _apiChallanInfo.OF2, _apiChallanInfo.OF3, _apiChallanInfo.SourceReferenceNo, _apiChallanInfo.ChallanNo);
                    log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, _apiResponse);
                }
                else if (_apiChallanInfo.challanId == null || _apiChallanInfo.challanId == "")
                {
                    message = "ChallanId: " + ValidationMessages.API_BlankData;
                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _apiChallanInfo.OF1, _apiChallanInfo.OF2, _apiChallanInfo.OF3, _apiChallanInfo.SourceReferenceNo, _apiChallanInfo.ChallanNo);
                    log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                }
                else
                {
                    ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
                    {
                        ChallanNo = _apiChallanInfo.challanId,
                        ChallanAmount = _apiChallanInfo.Amount,
                        BankId = _apiChallanInfo.BankId,
                        RecieptType = "GetChallan"
                    };
                    ActionResponseVM _Validation = _challanRepository.ValidateChallanReceiptBank(receiptDetails);
                    if (_Validation.Status == FMSConstant.STATUS_ACTIVE)
                    {
                        var _challanInfo = _challanRepository.GetChallanByChallanId(_apiChallanInfo.challanId, _apiChallanInfo.BankId, _apiChallanInfo.Amount);
                        var _validationMessage = _Validation.Message;
                        var _STATUS_CODE = Convert.ToInt32(HttpStatusCode.OK);
                        if (_challanInfo != null)
                        {
                            ChallanVM _challan = new ChallanVM
                            {
                                Challan_Id = _challanInfo.Challan_Id,
                                IFSCCode = _challanInfo.IFSCCode,
                                Sector_Name = _challanInfo.Sector,
                                Block_Name = _challanInfo.Block,
                                Plot_No = _challanInfo.Plot_No,
                                Account_Number = _challanInfo.Account_Number,
                                BankName = _challanInfo.BankName,
                                BranchName = _challanInfo.BranchName,
                                Allotee = _challanInfo.Allottee,
                                Department = _challanInfo.DepartmentName,
                                ChallanDate = String.Format("{0:dd-MM-yyyy}", _challanInfo.Generate_Date),
                                ChallanAmount = _challanInfo.TotalAmount.ToString(),
                                RegistrationId = _challanInfo.Rid.ToString(),
                                OF1 = _apiChallanInfo.OF1,
                                OF2 = _apiChallanInfo.OF2,
                                //OF3 = _apiChallanInfo.OF3,
                                OF3 = _challanInfo.PaymentMode,
                                StatusCode = _STATUS_CODE,
                                StatusMessage = _validationMessage
                            };

                            log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_challan));
                            return Request.CreateResponse(HttpStatusCode.OK, _challan);
                        }
                        else
                        {
                            message = "Challan: " + ValidationMessages.API_NotFound;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", _apiChallanInfo.OF1, _apiChallanInfo.OF2, _apiChallanInfo.OF3, _apiChallanInfo.SourceReferenceNo, _apiChallanInfo.ChallanNo);
                            log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                        }
                    }
                    else
                    {
                        message = "Message: " + _Validation.Message;
                        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", _apiChallanInfo.OF1, _apiChallanInfo.OF2, _apiChallanInfo.OF3, _apiChallanInfo.SourceReferenceNo, _apiChallanInfo.ChallanNo);
                        log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                    }
                }
            }
            else
            {
                message = "Challan Info : " + "Info data can't null or blank.";
                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), null, null, null, null, null, null);
                log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
            }
            
        }

        [HttpPost]
        [ActionName("CreateReceiptVoucher")]
        [Route("api/Receipt/CreateReceiptVoucher")]
        public HttpResponseMessage CreateReceiptVoucher(APIReceiptDetailsVM apiReceiptDetail)
        {
            var user = GetClaims();
            var _headerlog = ": " + user + ", Action: CreateReceiptVoucher, ";
            if(apiReceiptDetail != null)
            {
                log.Info(_headerlog + ": _Request Info: " + JsonConvert.SerializeObject(apiReceiptDetail));
                ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
                {
                    ClearanceDate = apiReceiptDetail.ClearanceDate,
                    DepositeDate = apiReceiptDetail.DepositeDate,
                    SourceReferenceNo = apiReceiptDetail.BankTransactionNo,
                    ChallanNo = apiReceiptDetail.ChallanNo,
                    PaymentReceiveType = apiReceiptDetail.PaymentMode.ToUpper(),
                    UserId = apiReceiptDetail.User,
                    BankId = apiReceiptDetail.User,
                    ChallanAmount = apiReceiptDetail.Amount,
                    PaymentStatus = apiReceiptDetail.Status,
                    PaymentList = _challanRepository.GetPaymentModeList(apiReceiptDetail.User),
                    OF1 = apiReceiptDetail.OF1,
                    OF2 = apiReceiptDetail.OF2,
                    OF3 = apiReceiptDetail.OF3
                };

                var _validation = ValidateApiReceiptDetail(receiptDetails);
                if (_validation.StatusCode == 202) //HttpStatusCode.Accepted
                {
                    List<string> _ChequeDDList = _challanRepository.GetDDAndChequePaymentModeList(user);
                    if (_validation.StatusId == FMSConstant.BANK_PAYMENT_CLEAR)
                    {
                        var _bankValidation = _challanRepository.ValidateChallanReceiptBank(receiptDetails);//cross bank check for challan
                        if (_bankValidation.StatusCode == 200 && _bankValidation.Message == "SUCCESS")
                        {
                            if (_ChequeDDList.Contains(receiptDetails.PaymentReceiveType))
                            {
                                ActionResponseVM _result = _challanRepository.SaveDemandDraftChallanDetail(receiptDetails);
                            }
                            //var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
                            ReceiptIncomeVM _erpReceipt = _challanRepository.SaveChallanReceiptDetail(receiptDetails);
                            if (_erpReceipt.ReturnType == ReturnType.Success)
                            {
                                var _apiResponse = GenerateApiResponse(_erpReceipt.StatusMessage, Convert.ToInt32(HttpStatusCode.OK), _erpReceipt.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
                            }
                            else
                            {
                                if (_erpReceipt.ReturnType == ReturnType.Failed)
                                {
                                    var _apiResponseEx = GenerateApiResponse(_erpReceipt.StatusMessage, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                    log.Info(_headerlog + ": _responseEx: " + JsonConvert.SerializeObject(_apiResponseEx));

                                    var _apiResponse = GenerateApiResponse(" Expectation Failed", Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                    log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                                }
                                else
                                {
                                    var _apiResponse = GenerateApiResponse(_erpReceipt.StatusMessage, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                    log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                                }
                            }
                        }
                        else
                        {
                            var _apiResponse = GenerateApiResponse(_bankValidation.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                            log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                    }
                    else
                    {
                        ActionResponseVM _result = _challanRepository.SaveDemandDraftChallanDetail(receiptDetails);
                        var _message = _headerlog + ": Payment Mode: " + receiptDetails.PaymentReceiveType + ", " + _result.Message;
                        if (_result.StatusCode == 200)
                        {
                            var _apiResponse = GenerateApiResponse(_message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                            log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
                        }
                        else
                        {
                            var _apiResponse = GenerateApiResponse(_message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                            log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                        }
                    }
                }
                else
                {
                    var _apiResponse = GenerateApiResponse(_validation.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                    log.Info(_headerlog + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                }
            }
            else
            {
                var _apiResponseEx = GenerateApiResponse("Challan receipt data can't be null or blank", Convert.ToInt32(HttpStatusCode.ExpectationFailed), null, null, null, null, null, null);
                log.Info(_headerlog + ": _responseEx: " + JsonConvert.SerializeObject(_apiResponseEx));

                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponseEx);
            }
        }

        [HttpPost]
        [ActionName("CreateJalReceiptVoucher")]
        [Route("api/Receipt/CreateJalReceiptVoucher")]
        public HttpResponseMessage CreateJalReceiptVoucher(APIReceiptDetailsVM apiReceiptDetail)
        {
            var _headerLog = ", Action: CreateJalReceiptVoucher, ";
            log.Info(_headerLog + "JAL Request Info: " + JsonConvert.SerializeObject(apiReceiptDetail));
            ReceiptIncomeVM _receipt = new ReceiptIncomeVM
            {
                ClearanceDate = apiReceiptDetail.ClearanceDate,
                DepositeDate = apiReceiptDetail.DepositeDate,
                SourceReferenceNo = apiReceiptDetail.BankTransactionNo,
                ChallanNo = apiReceiptDetail.ChallanNo,
                PaymentReceiveType = apiReceiptDetail.PaymentMode,
                UserId = apiReceiptDetail.User,
                ChallanAmount = apiReceiptDetail.Amount,
                PaymentStatus = apiReceiptDetail.Status,
                PaymentList = _challanRepository.GetPaymentModeList(apiReceiptDetail.User),
                OF1 = apiReceiptDetail.OF1,
                OF2 = apiReceiptDetail.OF2
            };

            if (_receipt.ChallanNo == null || _receipt.ChallanNo == "")
            {
                var msg = "Challan No: " + ValidationMessages.API_BlankData;
                var _ErrorResponse = GenerateApiResponse(msg, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                log.Info("Request Error: " + JsonConvert.SerializeObject(_ErrorResponse));
                return Request.CreateResponse(HttpStatusCode.NotAcceptable, _ErrorResponse);
            }
            else
            {
                var message = string.Empty;
                var user = GetClaims();
                if (_receipt.UserId == null || _receipt.UserId == "")
                {
                    message = "User: " + ValidationMessages.API_BlankData;
                    var _ErrorResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                    log.Info("Request Error: " + JsonConvert.SerializeObject(_ErrorResponse));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _ErrorResponse);
                }
                else
                {
                    if (user.ToLower() == _receipt.UserId.ToLower())
                    {
                        var challandata = _challanRepository.CreateJalPaymentReceiptVoucher(_receipt);
                        if (challandata.ReturnType == ReturnType.Success)
                        {
                            //GetChallanInfoApiResponse
                            message = "Receipt: " + ValidationMessages.API_Success;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                            return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
                        }
                        else if (challandata.ReturnType == ReturnType.Duplicate)
                        {
                            message = "Bank Transaction No: Duplicate.";
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                        else if (challandata.ReturnType == ReturnType.Mismatch)
                        {
                            message = "Amount: " + ValidationMessages.API_Mismatch;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                        else if (challandata.ReturnType == ReturnType.Exist)
                        {
                            message = "challan Number: " + ValidationMessages.API_DuplicateReceipt;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                        else
                        {
                            message = "Challan Info: " + ValidationMessages.API_InvalidEntry;
                            var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, _apiResponse);
                        }
                    }
                    else
                    {
                        var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo);
                        return Request.CreateResponse(HttpStatusCode.Unauthorized, _apiResponse);
                    }
                }
            }
        }

        #region Create Challan

        [HttpPost]
        [ActionName("CreateChallan")]
        [Route("api/Receipt/CreateChallan")]
        public HttpResponseMessage CreateChallan(ChallanModel challanVM)
        {
            var AppUser = GetClaims();
            log.Info("Create Challan Info: " + JsonConvert.SerializeObject(challanVM));            
            var model = new ChallanViewModel();
            var _response = new ApiResponseVM();
            decimal? Total = 0;
            if (ModelState.IsValid)
            {
                foreach (var item in challanVM.ChallanChargesVM)
                {
                    //Total = Total + item.Amount;
                    if (item.SubheadId == 622 || item.SubheadId == 633 || item.SubheadId == 635 || item.SubheadId == 649)
                    {
                        Total = Total - item.Amount;
                    }
                    else
                    {
                        Total = Total + item.Amount;
                    }
                }
                var duplicates = challanVM.ChallanChargesVM.GroupBy(s => s.SubheadId).Where(g => g.Count() > 1).Count() > 0;
                if (duplicates)
                {
                    _response.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    _response.Message = "ChallanChargesVM: Duplicate charges.";
                    _response.Status = "FAILED";
                    return Request.CreateResponse(HttpStatusCode.BadRequest, _response);
                }
                
                if (Total == challanVM.TotalAmount)
                {
                    model.Address = challanVM.Address;
                    model.Allottee = challanVM.Allottee;
                    model.BankBranchCode = challanVM.BankCode;
                    model.Block = challanVM.BlockName;
                    model.ChallanTypeId = challanVM.ChallanTypeId;
                    model.Department_Id = challanVM.Department_Id;
                    model.Email = challanVM.Email;
                    model.FormNumber = challanVM.FormNumber;
                    model.GST_No = challanVM.GST_No;
                    model.Mobile_No = challanVM.Mobile_No;
                    model.PAN = challanVM.PAN;
                    model.PaymentModeId = challanVM.PaymentModeId;
                    model.Plot_No = challanVM.Plot_No;
                    model.Rid = challanVM.Rid;
                    model.Sector = challanVM.SectorName;
                    model.TotalAmount = challanVM.TotalAmount;
                    model.CategoryTypeId = challanVM.CategoryTypeId;
                    model.AppUser = string.IsNullOrEmpty(challanVM.User) ? AppUser : challanVM.User;
                    //model.ControlNo = challanVM.ControlNo;
                    model.DueDate = DateTime.Now.AddDays(15);
                    model.EventId = challanVM.EventId;
                    model.SchemeId = challanVM.SchemeId;
                    model.UDF01 = challanVM.UDF01;
                    model.UDF02 = challanVM.UDF02;
                    model.UDF03 = challanVM.UDF03;
                    model.UDF04 = challanVM.UDF04;
                    model.UDF05 = challanVM.UDF05;
                    model.UDF06 = challanVM.UDF06;
                    model.UDF07 = challanVM.UDF07;
                    model.UDF08 = challanVM.UDF08;
                    model.UDF09 = challanVM.UDF09;
                    model.UDF10 = challanVM.UDF10;

                    int _CNo; // The converted integer will be stored here

                    bool isConvertible = int.TryParse(challanVM.ControlNo, out _CNo);
                    if (isConvertible)
                    {
                        model.ControlNo = _CNo;
                    }

                    //List<ChallanTranVM> chargelist = new List<ChallanTranVM>();
                    var chargelist = new List<ChallanTransViewModel>();
                    foreach (var item in challanVM.ChallanChargesVM)
                    {
                        var charges = new ChallanTransViewModel();
                        charges.HeadAmount = item.Amount;
                        charges.ReceiptHeadId = item.HeadId;
                        charges.ReceiptSubHeadId = item.SubheadId;
                        charges.RId = model.Rid;
                        chargelist.Add(charges);
                    }
                    
                    model.TransactionHeadList = chargelist;
                    
                    var challandata = _challanRepository.CreateChallan(model);

                    if (challandata.ReturnTypeId == ReturnType.Success)
                    {
                        var data = GenerateChallanApiResponse(challandata);
                        return Request.CreateResponse(HttpStatusCode.OK, data);
                    }
                    else if (challandata.ReturnTypeId == ReturnType.Exist)
                    {
                        _response.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                        _response.Status = "FAILED";
                        _response.StatusMessage = "CHALLAN ALREADY EXIST";
                        _response.Message = "Form Number: Challan has already generated for this form number.";
                        return Request.CreateResponse(HttpStatusCode.BadRequest, _response);
                    }
                    else
                    {
                        _response.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                        _response.Status = "FAILED";
                        _response.StatusMessage = "FAILED TO CREATE CHALLAN";
                        _response.Message = "Failed to create challan, try again";
                        return Request.CreateResponse(HttpStatusCode.BadRequest, _response);
                    }
                }
                else
                {
                    _response.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    _response.Status = "FAILED";
                    _response.StatusMessage = "AMOUNT MISMATCH";
                    _response.Message = "Total Amount: Mismatch";
                    return Request.CreateResponse(HttpStatusCode.BadRequest, _response);
                }
            }
            else
            {
                var errors = ModelState.Select(x => x.Value.Errors).Where(y => y.Count > 0).ToList();
                if (errors.Count > 0)
                {
                    foreach (var item in errors)
                    {
                        foreach (var i in item)
                        {
                            _response.Message = _response.Message != null ? _response.Message + ", " + i.ErrorMessage : i.ErrorMessage;
                        }
                    }
                }
                _response.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                _response.StatusMessage = "INVALID INFORMATION";
                _response.Status = "FAILED";
                return Request.CreateResponse(HttpStatusCode.BadRequest, _response);
            }
        }

        [HttpPost]
        [ActionName("CreatePropertyChallan")]
        [Route("api/Receipt/CreatePropertyChallan")]
        public HttpResponseMessage CreateAuthorityChallan(ApiChallanModel challanVM)
        {
            var AppUser = GetClaims();
            var challanModel = new ChallanViewModel();
            var err = new ApiResponseVM();
            decimal? Total = 0;
            if (ModelState.IsValid)
            {
                foreach (var item in challanVM.ChallanChargesVM)
                {
                    //Total = Total + item.Amount;
                    if (item.SubheadId == 622 || item.SubheadId == 633 || item.SubheadId == 635 || item.SubheadId == 649)
                    {
                        Total = Total - item.Amount;
                    }
                    else
                    {
                        Total = Total + item.Amount;
                    }
                }
                var duplicates = challanVM.ChallanChargesVM.GroupBy(s => s.SubheadId).Where(g => g.Count() > 1).Count() > 0;
                if (duplicates)
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    err.StatusMessage = "ChallanChargesVM: Duplicate charges.";
                    err.Status = "FAILED";
                    err.Message = "DUPLICATE CHAREGES NOT ALLOWED";
                    return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                }

                if (Total == challanVM.TotalAmount)
                {
                    challanModel.Allottee = challanVM.Allottee;
                    challanModel.Address = challanVM.Address;
                    challanModel.Sector = challanVM.SectorName;
                    challanModel.Block = challanVM.BlockName;
                    challanModel.Plot_No = challanVM.Plot_No;
                    challanModel.Mobile_No = challanVM.Mobile_No;
                    challanModel.Email = challanVM.Email;
                    challanModel.PAN = challanVM.PAN;
                    challanModel.GST_No = challanVM.GST_No;
                    //challanModel.ControlNo = challanVM.ControlNo;
                    challanModel.Department_Id = challanVM.Department_Id;
                    challanModel.DivisionId = challanVM.DivisionId;
                    challanModel.Division = challanVM.Division;
                    challanModel.VendingZoneId = challanVM.VendingZoneId;
                    challanModel.VendingZone = challanVM.VendingZone;
                    challanModel.CategoryTypeId = challanVM.CategoryTypeId;
                    challanModel.Rid = challanVM.Rid;
                    challanModel.ChallanTypeId = challanVM.ChallanTypeId;
                    challanModel.FormNumber = challanVM.FormNumber;
                    challanModel.PaymentModeId = challanVM.PaymentModeId;
                    challanModel.BankBranchCode = challanVM.BankCode;
                    challanModel.TotalAmount = challanVM.TotalAmount;
                    challanModel.AppUser = string.IsNullOrEmpty(challanVM.User) ? AppUser : challanVM.User;

                    //challanModel.ControlNo = challanVM.ControlNo;
                    challanModel.EventId = challanVM.EventId;
                    challanModel.SchemeId = challanVM.SchemeId;
                    challanModel.UDF01 = challanVM.UDF01;
                    challanModel.UDF02 = challanVM.UDF02;
                    challanModel.UDF03 = challanVM.UDF03;
                    challanModel.UDF04 = challanVM.UDF04;
                    challanModel.UDF05 = challanVM.UDF05;
                    challanModel.UDF06 = challanVM.UDF06;
                    challanModel.UDF07 = challanVM.UDF07;
                    challanModel.UDF08 = challanVM.UDF08;
                    challanModel.UDF09 = challanVM.UDF09;
                    challanModel.UDF10 = challanVM.UDF10;

                    List<ChallanTransViewModel> chargelist = new List<ChallanTransViewModel>();
                    foreach (var item in challanVM.ChallanChargesVM)
                    {
                        var charges = new ChallanTransViewModel
                        {
                            RId = challanModel.Rid,
                            HeadAmount = item.Amount,
                            ReceiptHeadId = item.HeadId,
                            ReceiptSubHeadId = item.SubheadId,
                            CGST = item.CGST,
                            SGST = item.SGST,
                            IGST = item.IGST,
                            EmployeeId = item.EmployeeId,
                            EmployeeCode = item.EmployeeCode,
                            EmployeeName = item.EmployeeName
                        };
                        chargelist.Add(charges);
                    }
                    challanModel.TransactionHeadList = chargelist;

                    //var challandata = _challanRepository.CreateChallan(challanModel);

                    ApiResponseVM _ReturnTypeModel = _challanRepository.CreateAuthorityChallan(challanModel);
                    
                    return Request.CreateResponse(HttpStatusCode.OK, _ReturnTypeModel);



                    //if (challandata.ReturnType == ReturnType.Success)
                    //{
                    //    var data = GenerateChallanApiResponse(challandata);
                    //    return Request.CreateResponse(HttpStatusCode.OK, data);
                    //}
                    //else if (challandata.ReturnType == ReturnType.Exist)
                    //{
                    //    err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    //    err.Message = "Form Number: Challan has already generated for this form number.";
                    //    return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                    //}
                    //else
                    //{
                    //    err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    //    err.Message = "Failed to create challan, try again";
                    //    return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                    //}
                }
                else
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    err.StatusMessage = "Total Amount: Mismatch";
                    err.Status = "FAILED";
                    err.Message = "TOTAL AMOUNT MISMATCH";
                    return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                }
            }
            else
            {
                var errors = ModelState.Select(x => x.Value.Errors).Where(y => y.Count > 0).ToList();
                if (errors.Count > 0)
                {
                    foreach (var item in errors)
                    {
                        foreach (var i in item)
                        {
                            err.Message = err.Message != null ? err.Message + ", " + i.ErrorMessage : i.ErrorMessage;
                        }
                    }
                }
                err.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                err.Status = "FAILED";
                err.StatusMessage = "INVALID INFORMATION";
                return Request.CreateResponse(HttpStatusCode.BadRequest, err);
            }
        }

        [HttpPost]
        [ActionName("CreateJalChallan")]
        [Route("api/Receipt/CreateJalChallan")]
        public HttpResponseMessage CreateJalChallan(JalChallanModel challanVM)
        {
            var AppUser = GetClaims();
            var _headerlog = ": JAL: Action: CreateJalChallan; ";
            log.Info(_headerlog + "Challan Info: " + JsonConvert.SerializeObject(challanVM));
            var model = new ChallanViewModel();
            var err = new ApiResponseVM();
            decimal? Total = 0;
            if (ModelState.IsValid)
            {
                foreach (var item in challanVM.ChallanChargesVM)
                {
                    if (item.SubheadId == 622 || item.SubheadId == 633 || item.SubheadId == 635 || item.SubheadId == 649)
                    {
                        Total = Total - item.Amount;
                        item.Amount = decimal.Negate(item.Amount.Value);
                    }
                    else
                    {
                        Total = Total + item.Amount;
                    }
                }
                var duplicates = challanVM.ChallanChargesVM.GroupBy(s => s.SubheadId).Where(g => g.Count() > 1).Count() > 0;
                if (duplicates)
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    err.StatusMessage = "DUPLICATE CHARGES";
                    err.Message = "ChallanChargesVM: Duplicate charges.";
                    err.Status = "FAILED";
                    return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                }

                if (Total == challanVM.TotalAmount)
                {
                    model.ChallanTypeId = challanVM.ChallanTypeId == null ? 2 : challanVM.ChallanTypeId;
                    model.Address = challanVM.Address;
                    model.Allottee = challanVM.Allottee;
                    model.BankBranchCode = challanVM.BankCode;
                    model.Block = challanVM.BlockName;
                    model.Department_Id = challanVM.Department_Id;
                    model.Email = challanVM.Email;
                    model.FormNumber = challanVM.ConsumerNo;
                    model.ConsumerNumber = challanVM.ConsumerNo;
                    model.OldChallanId = challanVM.OldChallanId;
                    model.JalChallanId = challanVM.OldChallanId;
                    model.GST_No = challanVM.GST_No;
                    model.Mobile_No = challanVM.Mobile_No;
                    model.PaymentModeId = challanVM.PaymentModeId;
                    model.PAN = challanVM.PAN;
                    model.Plot_No = challanVM.Plot_No;
                    model.Rid = challanVM.Rid;
                    model.Sector = challanVM.SectorName;
                    model.TotalAmount = challanVM.TotalAmount;
                    model.CategoryTypeId = challanVM.CategoryTypeId;
                    model.AppUser = AppUser;
                    model.ChallanType = challanVM.PropertyType;
                    model.PropertyType = challanVM.PropertyType;
                    model.DueDate = challanVM.DueDate;
                    model.PayDueDate = challanVM.DueDate;
                    model.BillPeriod = challanVM.BillPeriod;
                    model.ConnectionType = challanVM.ConnectionType;
                    model.CustomerType = challanVM.CustomerType;

                    List<ChallanTransViewModel> _TransactionList = new List<ChallanTransViewModel>();
                    foreach (var item in challanVM.ChallanChargesVM)
                    {
                        var _transaction = new ChallanTransViewModel();
                        _transaction.HeadAmount = item.Amount;
                        _transaction.ReceiptHeadId = item.HeadId;
                        _transaction.ReceiptSubHeadId = item.SubheadId;
                        _transaction.RId = model.Rid;

                        _TransactionList.Add(_transaction);
                    }
                    model.TransactionHeadList = _TransactionList;
                    var _challan = _challanRepository.CreateJalChallan(model);
                    if (_challan.ReturnTypeId == ReturnType.Success)
                    {
                        var data = GenerateChallanApiResponse(_challan);
                        return Request.CreateResponse(HttpStatusCode.OK, data);
                    }
                    else if (_challan.ReturnTypeId == ReturnType.Exist)
                    {
                        err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                        err.StatusMessage = "DUPLICATE FORM NUMBER.";
                        err.Message = "FORM NUMBER: CHALLAN ALREADY GENERATED FOR THIS FORM NUMBER.";
                        err.Status = "FAILED";
                        return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                    }
                    else
                    {
                        err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                        err.StatusMessage = "PROVIDER RESPONSE FAILED";
                        err.Message = "FAILED TO CREATE CHALLAN, TRY AGAIN";
                        err.Status = "FAILED";
                        return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                    }
                }
                else
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                    err.StatusMessage = "AMOUNT MISMATCH";
                    err.Message = "TOTAL AMOUNT: MISMATCH";
                    err.Message = "FAILED";
                    return Request.CreateResponse(HttpStatusCode.BadRequest, err);
                }
            }
            else
            {
                var errors = ModelState.Select(x => x.Value.Errors).Where(y => y.Count > 0).ToList();
                if (errors.Count > 0)
                {
                    foreach (var item in errors)
                    {
                        foreach (var i in item)
                        {
                            err.Message = err.Message != null ? err.Message + ", " + i.ErrorMessage : i.ErrorMessage;
                        }
                    }
                }
                err.StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
                err.StatusMessage = "REQUIRED FIELD MISSING";
                err.Status = "FAILED";
                return Request.CreateResponse(HttpStatusCode.BadRequest, err);
            }
        }

        //private StatusViewModel GetReturnStatus(ChallanMasterVM model)
        //{
        //    var data = new StatusViewModel();
        //    data.ChallanNo = model.Challan_Id;
        //    data.ChallanContent = model.HtmlContent;
        //    data.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
        //    data.StatusMessage = model.DisplayType == "View" ? "Success" : "Challan Created Successfully";
        //    return data;
        //}

        [HttpGet]
        [ActionName("GetChallanTemplate")] // for Display challan
        [Route("api/Receipt/GetChallanTemplate")]
        public HttpResponseMessage GetChallanTemplate(string ChallanNo, string User)
        {
            var userId = GetClaims();
            //var err = new ErrorVM();
            var err = new ApiResponseVM();
            if (userId.ToLower() == User.ToLower())
            {
                if (ChallanNo.Length >= 9)
                {
                    var challandata = _challanRepository.GetChallanTemplate(ChallanNo);
                    var data = GenerateChallanApiResponse(challandata);
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                }
                else
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    err.Message = "Challan No: " + ValidationMessages.API_InvalidEntry;
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, err);
                }
            }
            else
            {
                err.StatusCode = Convert.ToInt32(HttpStatusCode.Unauthorized);
                err.Message = ValidationMessages.API_Unauthorized;
                return Request.CreateResponse(HttpStatusCode.Unauthorized, err);
            }
        }

        [HttpGet]
        [ActionName("GetBankListForChallan")] // Bank for challan
        [Route("api/Receipt/GetBankListForChallan")]
        public HttpResponseMessage GetBankListForChallan(ApiBankViewModel model)
        {
            var userId = GetClaims();
            log.Info("USER: " + userId + ", Action: GetBankListForChallan");
            List<ApiBankViewModel> _banklist = _challanRepository.GetBankListForChallan(model);
            return Request.CreateResponse(HttpStatusCode.OK, _banklist);
        }
        #endregion

        #region NonBank User access
        [HttpPost]
        [ActionName("CreateChallanReceipt")]
        [Route("api/Receipt/CreateChallanReceipt")]
        public HttpResponseMessage CreateChallanReceipt(DateTime? ClearanceDate, DateTime? DepositeDate, string BankTransactionNo, string ChallanNo, string PaymentMode, string User, decimal? Amount, int? Status, string OF1, string OF2)
        {
            var _headerLog = ",Action: CreateChallanReceipt, ";
            ReceiptIncomeVM _receipt = new ReceiptIncomeVM
            {
                ClearanceDate = ClearanceDate,
                DepositeDate = DepositeDate,
                SourceReferenceNo = BankTransactionNo,
                ChallanNo = ChallanNo,
                PaymentReceiveType = PaymentMode.ToUpper(),
                UserId = User,
                BankId = User,
                ChallanAmount = Amount,
                PaymentStatus = Status,
                OF1 = OF1,
                OF2 = OF2
            };
            
            log.Info(_headerLog + "USER: " + _receipt.UserId + ": _Request Info: " + JsonConvert.SerializeObject(_receipt));

            var message = ValidateNonBankerIncomingChallanReceiptDetail(_receipt);
            if (!string.IsNullOrEmpty(message))
            {
                var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _receipt.OF1, _receipt.OF2, _receipt.OF3, _receipt.SourceReferenceNo, _receipt.ChallanNo);
                log.Info(_headerLog + _receipt.UserId + ": _response error: " + JsonConvert.SerializeObject(_apiResponse));
                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
            }
            else
            {
                var _erpReceipt = _challanRepository.AddReceiptVoucher(_receipt);
                if (_erpReceipt.ReturnType == ReturnType.Success)
                {
                    message = "Receipt: " + ValidationMessages.API_Success;
                    var _apiResponse = GenerateApiResponse(_erpReceipt.StatusMessage, Convert.ToInt32(HttpStatusCode.OK), _erpReceipt.VoucherNo, _erpReceipt.OF1, _erpReceipt.OF2, _erpReceipt.OF3, _erpReceipt.SourceReferenceNo, _erpReceipt.ChallanNo);
                    log.Info(_headerLog + _receipt.UserId + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.OK, _apiResponse);
                }
                else if (_erpReceipt.ReturnType == ReturnType.Duplicate)
                {
                    message = "Bank Transaction No: Duplicate.";
                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo));
                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _receipt.OF1, _receipt.OF2, _receipt.OF3, _receipt.SourceReferenceNo, _receipt.ChallanNo);
                    log.Info(_headerLog + _receipt.UserId + ": _response error: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                }
                else if (_erpReceipt.ReturnType == ReturnType.Mismatch)
                {
                    message = "Amount: " + ValidationMessages.API_Mismatch;
                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo));
                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _receipt.OF1, _receipt.OF2, _receipt.OF3, _receipt.SourceReferenceNo, _receipt.ChallanNo);
                    log.Info(_headerLog + _receipt.UserId + ": _response error: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                }
                else if(_erpReceipt.ReturnType == ReturnType.Exist)
                {
                    message = "challan No: " + ValidationMessages.API_DuplicateReceipt;
                    //return Request.CreateResponse(HttpStatusCode.NotAcceptable, GetStatus(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", OF1, OF2, "", _receipt.SourceReferenceNo, _receipt.ChallanNo));
                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _receipt.OF1, _receipt.OF2, _receipt.OF3, _receipt.SourceReferenceNo, _receipt.ChallanNo);
                    log.Info(_headerLog + _receipt.UserId + ": _response error: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                }
                else
                {
                    message = "Receipt Data: Expectation Failed";
                    var _apiResponse = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", _receipt.OF1, _receipt.OF2, _receipt.OF3, _receipt.SourceReferenceNo, _receipt.ChallanNo);
                    log.Info(_headerLog + _receipt.UserId + ": _response error: " + JsonConvert.SerializeObject(_apiResponse));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, _apiResponse);
                }
            }
        }

        private string ValidateNonBankerIncomingChallanReceiptDetail(ReceiptIncomeVM _apiReceipt)
        {
            if (string.IsNullOrEmpty(_apiReceipt.UserId))
            {
                return "User: " + ValidationMessages.API_BlankData;
            }
            else if (string.IsNullOrEmpty(_apiReceipt.ChallanNo))
            {
                return "Challan No : " + ValidationMessages.API_BlankData;
            }
            else if (string.IsNullOrEmpty(_apiReceipt.SourceReferenceNo))
            {
                return "Bank Transaction Number: " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.ChallanAmount == null)
            {
                return "Amount: " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.ClearanceDate == null)
            {
                return "Clearance Date : " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.ClearanceDate > DateTime.Now)
            {
               return "Clearance Date: " + ValidationMessages.API_CurrentDate;
            }
            else if (_apiReceipt.DepositeDate == null)
            {
                return "Deposite Date: " + ValidationMessages.API_BlankData;
            }
            else if (_apiReceipt.DepositeDate > DateTime.Now)
            {
                return "Deposite Date: " + ValidationMessages.API_CurrentDate;
            }
            else if (_apiReceipt.ClearanceDate < _apiReceipt.DepositeDate)
            {
                return "Clearance/Deposite Date: " + ValidationMessages.API_ClearanceDate;
            }
            else if (string.IsNullOrEmpty(_apiReceipt.PaymentReceiveType))
            {
                return "Payment Mode: " + ValidationMessages.API_BlankData;
            }
            else
            {
                return null;
            }
        }
        #endregion

        [HttpGet]
        [HttpPost]
        [ActionName("GetPaymentInfoByRegistrationId")]
        [Route("api/Receipt/GetPaymentInfoByRegistrationId")]
        public HttpResponseMessage GetPaymentInfoByRegistrationId(ReceiptChallanVM model)
        {
            var userId = GetClaims();
            var err = new ApiResponseVM();
            if (model != null)
            {
                if (model.RegistrationId > 0 && model.DepartmentId > 0)
                {
                    List<ReceiptChallanVM> challandata = _challanRepository.GetPaidChallanInfoByRegistrationId(model);
                    //var data = GenerateChallanApiResponse(challandata);
                    return Request.CreateResponse(HttpStatusCode.OK, challandata);
                }
                else
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    err.Message = "Challan No: " + ValidationMessages.API_InvalidEntry;
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, err);
                }
            }
            else
            {
                err.StatusCode = Convert.ToInt32(HttpStatusCode.Unauthorized);
                err.Message = ValidationMessages.API_Unauthorized;
                return Request.CreateResponse(HttpStatusCode.Unauthorized, err);
            }
        }

        [HttpGet]
        [HttpPost]
        [ActionName("GetChallanReceiptByChallanId")]
        [Route("api/Receipt/GetChallanReceiptByChallanId")]
        public HttpResponseMessage GetChallanReceiptByChallanId(ReceiptChallanVM model)
        {
            var userId = GetClaims();
            var err = new ApiResponseVM();
            log.Info("USER: " + userId + ", Action: GetChallanReceiptByChallanId");
            try
            {
                //var userId = GetClaims();
                if (model != null && !string.IsNullOrEmpty(model.ChallanId) && model.DepartmentId > 0)
                {
                    var paramjson = JsonConvert.SerializeObject(model);
                    log.Info(paramjson);
                    List<ReceiptChallanVM> challandata = _challanRepository.GetChallanReceiptByChallanId(model);
                    if (challandata != null && challandata.Count > 0)
                    {
                        var receiptjson = JsonConvert.SerializeObject(challandata);
                        log.Info(receiptjson);
                        return Request.CreateResponse(HttpStatusCode.OK, challandata);
                    }
                    else
                    {
                        err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                        err.Message = "Challan Id: " + ValidationMessages.API_InvalidEntry;
                        log.Info(err.StatusCode + ": " + err.Message + ", " + "receipt did not updated of this challan: " + model.ChallanId);
                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, err);
                    }
                    //return Request.CreateResponse(HttpStatusCode.OK, challandata);
                }
                else
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    err.Message = "Challan Id: " + ValidationMessages.API_InvalidEntry;
                    log.Info(err.StatusCode + ": " + err.Message);
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, err);
                }
            }
            catch (Exception e)
            {
                log.Error(e.Message);
                err.StatusCode = Convert.ToInt32(HttpStatusCode.Unauthorized);
                err.Message = ValidationMessages.API_Unauthorized;
                log.Info(err.StatusCode + ": " + err.Message + Environment.NewLine);
                return Request.CreateResponse(HttpStatusCode.Unauthorized, err);
            }

        }

        [HttpGet]
        [HttpPost]
        [ActionName("GetGeneratedChallanByChallanNo")]
        [Route("api/Receipt/GetGeneratedChallanByChallanNo")]
        public HttpResponseMessage GetGeneratedChallanByChallanNo(ReceiptChallanVM model)
        {
            var err = new ApiResponseVM();
            var userId = GetClaims();

            log.Info("USER: " + userId + ", Action: GetGeneratedChallanByChallanNo");
            try
            {
                //var userId = GetClaims();
                //log.Info("USER: " + userId);
                if (model != null && !string.IsNullOrEmpty(model.ChallanId) && model.DepartmentId > 0)
                {
                    var paramjson = JsonConvert.SerializeObject(model);
                    log.Info(paramjson);
                    model.ChallanNo = Convert.ToInt32(model.ChallanId);
                    string challanContent = _challanRepository.GetGeneratedChallanByChallanId(model);
                    if (!string.IsNullOrEmpty(challanContent))
                    {
                        log.Info("Challan No: " + model.ChallanNo + ", challan template sent successfully.");
                        return Request.CreateResponse(HttpStatusCode.OK, challanContent);
                    }
                    else
                    {
                        //err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                        var message = "Challan No: " + ValidationMessages.API_InvalidEntry;
                        log.Info("Message: " + message + ", " + "challan not found: " + model.ChallanNo);
                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, "Challan Not Found");
                    }
                }
                else
                {
                    err.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    err.Message = "Challan Id: " + ValidationMessages.API_InvalidEntry;
                    log.Info(err.StatusCode + ": " + err.Message);
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, err);
                }
            }
            catch (Exception e)
            {
                var message = ValidationMessages.API_Unauthorized;
                log.Info("Message: " + e.Message + Environment.NewLine);
                log.Error(e.Message);
                log.Error(e.StackTrace);

                return Request.CreateResponse(HttpStatusCode.Unauthorized, "Unauthorized");
            }

        }

        //Encryption Challan Info
        [HttpGet]
        [HttpPost]
        [ActionName("GetNoidaChallanInfo")]
        [Route("api/Receipt/GetNoidaChallanInfo")]
        public HttpResponseMessage GetNoidaChallanInfo(string challanInfo)
        {
            var user = GetClaims();
            var message = string.Empty;
            log.Info("USER: " + user + ", Action: GetNoidaChallanInfo");
            if (!string.IsNullOrEmpty(challanInfo))
            {
                try
                {
                    log.Info("Challan: " + challanInfo);
                    string decryptedtext = Utility.AESDecrypt(challanInfo, key, salt);

                    APIReceiptDetailsVM apiReceiptInfo = JsonConvert.DeserializeObject<APIReceiptDetailsVM>(decryptedtext);
                    log.Info("Noida Challan Info: " + JsonConvert.SerializeObject(apiReceiptInfo));

                    if(user.ToLower() == apiReceiptInfo.BankId.ToLower())
                    {
                        if (apiReceiptInfo.BankId == null || apiReceiptInfo.BankId == "")
                        {
                            message = message + ", " + "BankId: " + ValidationMessages.API_BlankData;
                            ApiResponseVM status = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
                            log.Info("Message: " + JsonConvert.SerializeObject(status));
                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(status), key, salt));
                        }
                        else if (apiReceiptInfo.challanId == null || apiReceiptInfo.challanId == "")
                        {
                            message = "ChallanId: " + ValidationMessages.API_BlankData;
                            ApiResponseVM status = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
                            log.Info("Message: " + JsonConvert.SerializeObject(status));
                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(status), key, salt));
                        }
                        else
                        {
                            ReceiptIncomeVM _apichallan = new ReceiptIncomeVM
                            {
                                ChallanNo = apiReceiptInfo.challanId,
                                ChallanAmount = apiReceiptInfo.Amount,
                                BankId = apiReceiptInfo.BankId,
                                RecieptType = "GetChallan"
                            };

                            var _validation = _challanRepository.ValidateChallanReceiptBank(_apichallan);
                            if(_validation.StatusCode == 200)
                            {
                                var _ExChallan = _challanRepository.GetChallanByChallanId(apiReceiptInfo.challanId, apiReceiptInfo.BankId, apiReceiptInfo.Amount);
                                if (_ExChallan != null)
                                {
                                    ChallanVM challan = new ChallanVM
                                    {
                                        Challan_Id = _ExChallan.Challan_Id,
                                        IFSCCode = _ExChallan.IFSCCode,
                                        Sector_Name = _ExChallan.Sector,
                                        Block_Name = _ExChallan.Block,
                                        Plot_No = _ExChallan.Plot_No,
                                        Account_Number = _ExChallan.Account_Number,
                                        BankName = _ExChallan.BankName,
                                        BranchName = _ExChallan.BranchName,
                                        Allotee = _ExChallan.Allottee,
                                        Department = _ExChallan.DepartmentName,
                                        ChallanDate = String.Format("{0:dd-MM-yyyy}", _ExChallan.Generate_Date),
                                        ChallanAmount = _ExChallan.TotalAmount.ToString(),
                                        RegistrationId = _ExChallan.Rid.ToString(),
                                        OF1 = apiReceiptInfo.OF1,
                                        OF2 = apiReceiptInfo.OF2,
                                        //OF3 = apiReceiptInfo.OF3,
                                        OF3 = _ExChallan.PaymentMode,
                                        StatusCode = 200,
                                        StatusMessage = "SUCCESS"
                                    };
                                    if (_ExChallan.TotalAmount == apiReceiptInfo.Amount)
                                    {
                                        log.Info("Challan: " + JsonConvert.SerializeObject(challan));
                                        return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(challan), key, salt));
                                    }
                                    else
                                    {
                                        message = "Amount: " + ValidationMessages.API_Mismatch;
                                        ApiResponseVM err_mismatch = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
                                        log.Info("Message: " + JsonConvert.SerializeObject(err_mismatch));
                                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_mismatch), key, salt));
                                    }
                                }
                                else
                                {
                                    message = "Challan: " + ValidationMessages.API_NotFound;
                                    ApiResponseVM err_notfound = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
                                    log.Info("Message: " + JsonConvert.SerializeObject(err_notfound));
                                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notfound), key, salt));
                                }
                            }
                            else
                            {
                                message = "Challan: " + ValidationMessages.API_NotFound;
                                ApiResponseVM failedValidation = GenerateApiResponse(_validation.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
                                log.Info("Message: " + JsonConvert.SerializeObject(failedValidation));
                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(failedValidation), key, salt));
                            }
                        }
                    }
                    else
                    {
                        message = ValidationMessages.API_Unauthorized;
                        ApiResponseVM errmsg = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
                        log.Info("Message: " + JsonConvert.SerializeObject(errmsg));
                        return Request.CreateResponse(HttpStatusCode.Unauthorized, Utility.AESEncrypt(JsonConvert.SerializeObject(errmsg), key, salt));
                    }
                }
                catch (Exception e)
                {
                    message = e.Message;
                    ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", "", "", "", "", "");
                    log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
                }
            }
            else
            {
                message = ValidationMessages.API_Unauthorized;
                ApiResponseVM errmsg = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", "", "", "", "", "");
                log.Info("ERROR: " + JsonConvert.SerializeObject(errmsg));
                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(errmsg), key, salt));
            }

        }

        //Encryption Challan Receipt
        [HttpPost]
        [ActionName("CreateNoidaChallanReceipt")]
        [Route("api/Receipt/CreateNoidaChallanReceipt")]
        public HttpResponseMessage CreateNoidaChallanReceipt(string receiptInfo)
        {
            var user = GetClaims();
            //log.Info("USER: " + user + ", Action: CreateNoidaChallanReceipt");
            var _headerLog = ", USER: " + user + ", Action: CreateNoidaChallanReceipt, ";
            string message = string.Empty;
            if (!string.IsNullOrEmpty(receiptInfo))
            {
                try
                {
                    log.Info(_headerLog + "\n EncReceipt: " + receiptInfo);
                    string decryptedtext = Utility.AESDecrypt(receiptInfo, key, salt);
                    APIReceiptDetailsVM apiReceiptDetail = JsonConvert.DeserializeObject<APIReceiptDetailsVM>(decryptedtext);
                    log.Info("Noida Challan Receipt Info: " + JsonConvert.SerializeObject(apiReceiptDetail));
                    ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
                    {
                        ClearanceDate = apiReceiptDetail.ClearanceDate,
                        DepositeDate = apiReceiptDetail.DepositeDate,
                        SourceReferenceNo = apiReceiptDetail.BankTransactionNo,
                        ChallanNo = apiReceiptDetail.ChallanNo,
                        PaymentReceiveType = apiReceiptDetail.PaymentMode.ToUpper(),
                        UserId = apiReceiptDetail.User,
                        BankId = apiReceiptDetail.BankId == null ? apiReceiptDetail.User : apiReceiptDetail.BankId,
                        ChallanAmount = apiReceiptDetail.Amount,
                        PaymentStatus = apiReceiptDetail.Status,
                        PaymentList = _challanRepository.GetPaymentModeList(apiReceiptDetail.User),
                        OF1 = apiReceiptDetail.OF1,
                        OF2 = apiReceiptDetail.OF2
                    };

                    var _validation = ValidateApiReceiptDetail(receiptDetails);
                    if (_validation.StatusCode == 202) //HttpStatusCode.Accepted
                    {
                        List<string> _ChequeDDList = _challanRepository.GetDDAndChequePaymentModeList(receiptDetails.UserId);

                        if (_validation.StatusId == FMSConstant.BANK_PAYMENT_CLEAR)
                        {
                            var _bankValidation = _challanRepository.ValidateChallanReceiptBank(receiptDetails);//cross bank check for challan
                            if (_bankValidation.StatusCode == 200 && _bankValidation.Message == "SUCCESS")
                            {
                                if (_ChequeDDList.Contains(receiptDetails.PaymentReceiveType))
                                {
                                    ActionResponseVM _result = _challanRepository.SaveDemandDraftChallanDetail(receiptDetails);
                                }
                                //var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
                                ReceiptIncomeVM _erpReceipt = _challanRepository.SaveChallanReceiptDetail(receiptDetails);
                                if (_erpReceipt.ReturnType == ReturnType.Success)
                                {
                                    var _apiResponse = GenerateApiResponse(_erpReceipt.StatusMessage, Convert.ToInt32(HttpStatusCode.OK), _erpReceipt.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                    log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                    return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(_apiResponse), key, salt));
                                    // return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(status), key, salt));
                                }
                                else
                                {
                                    if(_erpReceipt.ReturnType == ReturnType.Failed)
                                    {
                                        var _apiResponseEx = GenerateApiResponse(_erpReceipt.StatusMessage, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                        log.Info(user + ": _responseEx: " + JsonConvert.SerializeObject(_apiResponseEx));

                                        var _apiResponse = GenerateApiResponse("Expection Failed", Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                        log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(_apiResponse), key, salt));
                                    }
                                    else
                                    {
                                        var _apiResponse = GenerateApiResponse(_erpReceipt.StatusMessage, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                        log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(_apiResponse), key, salt));
                                    }
                                }
                            }
                            else
                            {
                                var _apiResponse = GenerateApiResponse(_bankValidation.Message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(_apiResponse), key, salt));
                            }
                        }
                        else
                        {
                            ActionResponseVM _result = _challanRepository.SaveDemandDraftChallanDetail(receiptDetails);
                            var _message = user + ": Payment Mode: " + receiptDetails.PaymentReceiveType + ", " + _result.Message;
                            if (_result.StatusCode == 200)
                            {
                                var _apiResponse = GenerateApiResponse(_message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(_apiResponse), key, salt));
                            }
                            else
                            {
                                var _apiResponse = GenerateApiResponse(_message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                                log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(_apiResponse), key, salt));
                            }
                        }
                    }
                    else
                    {
                        var _apiResponse = GenerateApiResponse(_validation.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, apiReceiptDetail.OF3, apiReceiptDetail.SourceReferenceNo, apiReceiptDetail.ChallanNo);
                        log.Info(user + ": _response: " + JsonConvert.SerializeObject(_apiResponse));
                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(_apiResponse), key, salt));
                    }
                }
                catch (Exception e)
                {
                    message = e.Message;
                    ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), receiptInfo.ToString(), "", "", "", "", "");
                    log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
                }
            }
            else
            {
                message = "Receipt Info Not Valid";
                ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), receiptInfo.ToString(), "", "", "", "", "");
                log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
                return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
            }
        }

        ////Encryption Challan Info
        //[HttpGet]
        //[HttpPost]
        //[ActionName("GetNoidaChallanInfo")]
        //[Route("api/Receipt/GetNoidaChallanInfo")]
        //public HttpResponseMessage GetNoidaChallanInfo(string challanInfo)
        //{
        //    var user = GetClaims();
        //    var message = string.Empty;
        //    log.Info("USER: " + user + ", Action: GetNoidaChallanInfo");
        //    if (!string.IsNullOrEmpty(challanInfo))
        //    {
        //        try
        //        {
        //            log.Info("Challan: " + challanInfo);
        //            string decryptedtext = Utility.AESDecrypt(challanInfo, key, salt);

        //            APIReceiptDetailsVM apiReceiptInfo = JsonConvert.DeserializeObject<APIReceiptDetailsVM>(decryptedtext);
        //            log.Info("Noida Challan Info: " + JsonConvert.SerializeObject(apiReceiptInfo));
        //            if (apiReceiptInfo.BankId == null || apiReceiptInfo.BankId == "")
        //            {
        //                message = message + ", " + "BankId: " + ValidationMessages.API_BlankData;
        //                ApiResponseVM status = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                log.Info("Message: " + JsonConvert.SerializeObject(status));
        //                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(status), key, salt));
        //            }
        //            else
        //            {
        //                if (user.ToLower() == apiReceiptInfo.BankId.ToLower())
        //                {
        //                    if (apiReceiptInfo.challanId == null || apiReceiptInfo.challanId == "")
        //                    {
        //                        message = "ChallanId: " + ValidationMessages.API_BlankData;
        //                        ApiResponseVM status = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                        log.Info("Message: " + JsonConvert.SerializeObject(status));
        //                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(status), key, salt));
        //                    }
        //                    else
        //                    {
        //                        var validate = _challanRepository.ValidateBank(apiReceiptInfo.challanId, apiReceiptInfo.BankId);
        //                        if (validate.Status == ErrorStatus.Active)
        //                        {
        //                            ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
        //                            {
        //                                ChallanNo = apiReceiptInfo.challanId,
        //                                ChallanAmount = apiReceiptInfo.Amount,
        //                                RecieptType = "GetChallan"
        //                            };
        //                            var details = _challanRepository.ValidateDemandDraft(receiptDetails);  //1st sep (doubt)
        //                            if (details.Status == ErrorStatus.Active)
        //                            {
        //                                var challandata = _challanRepository.GetChallanByChallanId(apiReceiptInfo.challanId, apiReceiptInfo.BankId, apiReceiptInfo.Amount);
        //                                ApiResponseVM status = GenerateApiResponse(validate.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                                if (challandata != null)
        //                                {
        //                                    ChallanVM challan = new ChallanVM
        //                                    {
        //                                        Challan_Id = challandata.Challan_Id,
        //                                        IFSCCode = challandata.IFSCCode,
        //                                        Sector_Name = challandata.Sector_Name,
        //                                        Block_Name = challandata.Block_Name,
        //                                        Plot_No = challandata.Plot_No,
        //                                        Account_Number = challandata.Account_Number,
        //                                        BankName = challandata.BankName,
        //                                        BranchName = challandata.BranchName,
        //                                        Allotee = challandata.Allottee,
        //                                        Department = challandata.Department,
        //                                        ChallanDate = String.Format("{0:dd-MM-yyyy}", challandata.Generate_Date),
        //                                        ChallanAmount = challandata.TotalAmount.ToString(),
        //                                        RegistrationId = challandata.Rid.ToString(),
        //                                        OF1 = apiReceiptInfo.OF1,
        //                                        OF2 = apiReceiptInfo.OF2,
        //                                        //OF3 = apiReceiptInfo.OF3,
        //                                        OF3 = challandata.PaymentMode,
        //                                        StatusCode = status.StatusCode,
        //                                        StatusMessage = status.StatusMessage
        //                                    };
        //                                    if (challandata.TotalAmount == apiReceiptInfo.Amount)
        //                                    {
        //                                        log.Info("Challan: " + JsonConvert.SerializeObject(challan));
        //                                        return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(challan), key, salt));
        //                                    }
        //                                    else
        //                                    {
        //                                        message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                        ApiResponseVM err_mismatch = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_mismatch));
        //                                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_mismatch), key, salt));
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    message = "Challan: " + ValidationMessages.API_NotFound;
        //                                    ApiResponseVM err_notfound = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                                    log.Info("Message: " + JsonConvert.SerializeObject(err_notfound));
        //                                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notfound), key, salt));
        //                                }
        //                            }
        //                            else
        //                            {
        //                                message = validate.Message;
        //                                ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF3, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                                log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                            }
        //                        }
        //                        else
        //                        {
        //                            message = validate.Message;
        //                            ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptInfo.OF3, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                            log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    message = ValidationMessages.API_Unauthorized;
        //                    ApiResponseVM errmsg = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptInfo.OF1, apiReceiptInfo.OF2, apiReceiptInfo.OF3, "", "");
        //                    log.Info("Message: " + JsonConvert.SerializeObject(errmsg));
        //                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(errmsg), key, salt));
        //                }
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            message = e.Message;
        //            ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", "", "", "", "", "");
        //            log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //            return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //        }
        //    }
        //    else
        //    {
        //        message = ValidationMessages.API_Unauthorized;
        //        ApiResponseVM errmsg = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", "", "", "", "", "");
        //        log.Info("ERROR: " + JsonConvert.SerializeObject(errmsg));
        //        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(errmsg), key, salt));
        //    }

        //}

        ////Encryption Challan Receipt
        //[HttpPost]
        //[ActionName("CreateNoidaChallanReceipt")]
        //[Route("api/Receipt/CreateNoidaChallanReceipt")]
        //public HttpResponseMessage CreateNoidaChallanReceipt(string receiptInfo)
        //{
        //    var user = GetClaims();
        //    log.Info("USER: " + user + ", Action: CreateNoidaChallanReceipt");

        //    string message = string.Empty;
        //    if (!string.IsNullOrEmpty(receiptInfo))
        //    {
        //        try
        //        {
        //            log.Info("\n EncReceipt: " + receiptInfo);
        //            string decryptedtext = Utility.AESDecrypt(receiptInfo, key, salt);
        //            APIReceiptDetailsVM apiReceiptDetail = JsonConvert.DeserializeObject<APIReceiptDetailsVM>(decryptedtext);
        //            log.Info("Noida Challan Receipt Info: " + JsonConvert.SerializeObject(apiReceiptDetail));
        //            ReceiptIncomeVM receiptDetails = new ReceiptIncomeVM
        //            {
        //                ClearanceDate = apiReceiptDetail.ClearanceDate,
        //                DepositeDate = apiReceiptDetail.DepositeDate,
        //                SourceReferenceNo = apiReceiptDetail.BankTransactionNo,
        //                ChallanNo = apiReceiptDetail.ChallanNo,
        //                PaymentReceiveType = apiReceiptDetail.PaymentMode,
        //                UserId = apiReceiptDetail.User,
        //                ChallanAmount = apiReceiptDetail.Amount,
        //                PaymentStatus = apiReceiptDetail.Status,
        //                PaymentList = _challanRepository.GetPaymentModeList(apiReceiptDetail.User),
        //                OF1 = apiReceiptDetail.OF1,
        //                OF2 = apiReceiptDetail.OF2
        //            };
        //            if (!string.IsNullOrEmpty(receiptDetails.PaymentReceiveType) && !string.IsNullOrEmpty(receiptDetails.UserId))
        //            {
        //                var paymentModeDetails = _challanRepository.GetPaymentModeDetails(receiptDetails.UserId, receiptDetails.PaymentReceiveType);
        //                if (paymentModeDetails != null && paymentModeDetails.StatusCode == 200)
        //                {
        //                    receiptDetails.PaymentReceiveType = paymentModeDetails.PaymentMode1;
        //                    receiptDetails.PaymentReceiveTypeId = paymentModeDetails.PaymentMode_ConfigId;
        //                }
        //                else
        //                {
        //                    var msg = "Payment Mode: " + ValidationMessages.API_InvalidEntry;
        //                    ApiResponseVM status = GenerateApiResponse(msg, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                    log.Info("Message: " + JsonConvert.SerializeObject(status));
        //                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(status), key, salt));
        //                }
        //            }
        //            if (receiptDetails.ChallanNo == null || receiptDetails.ChallanNo == "")
        //            {
        //                var msg = "Challan No: " + ValidationMessages.API_BlankData;
        //                ApiResponseVM err_notacceptable = GenerateApiResponse(msg, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //            }
        //            else
        //            {
        //                message = ValidateIncomingDetails(receiptDetails);
        //                if (!string.IsNullOrEmpty(message))
        //                {
        //                    ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                    log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                    return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                }
        //                else
        //                {
        //                    //var user = GetClaims();
        //                    if (receiptDetails.UserId == null || receiptDetails.UserId == "")
        //                    {
        //                        message = "User: " + ValidationMessages.API_BlankData;
        //                        ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                        log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                    }
        //                    else
        //                    {
        //                        if (user.ToLower() == receiptDetails.UserId.ToLower())
        //                        {
        //                            var validate = _challanRepository.ValidateBank(receiptDetails.ChallanNo, receiptDetails.UserId);
        //                            if (validate.Status == ErrorStatus.Active)
        //                            {
        //                                //deposite demand draft
        //                                if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Pending)
        //                                {
        //                                    var data = _challanRepository.DepositeDemandDraft(receiptDetails);
        //                                    if (data.Status == ErrorStatus.Active)
        //                                    {
        //                                        ApiResponseVM err_acceptable = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_acceptable));
        //                                        return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(err_acceptable), key, salt));
        //                                    }
        //                                    else
        //                                    {
        //                                        ApiResponseVM err_notacceptable = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                    }
        //                                }
        //                                //Cancel demand draft
        //                                else if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Cancel)
        //                                {
        //                                    var data = _challanRepository.ClearDemandDraft(receiptDetails);
        //                                    if (data.Status == ErrorStatus.Active)
        //                                    {
        //                                        ApiResponseVM err_acceptable = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_acceptable));
        //                                        return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(err_acceptable), key, salt));
        //                                    }
        //                                    else
        //                                    {
        //                                        ApiResponseVM err_notacceptable = GenerateApiResponse(data.Message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                    }
        //                                }
        //                                //clear demand draft && create receipt
        //                                else if (receiptDetails.PaymentReceiveType == ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Clear)
        //                                {
        //                                    var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
        //                                    if (challandata.ReturnType == ReturnType.Success)
        //                                    {
        //                                        var clearDD = _challanRepository.ClearDemandDraft(receiptDetails);
        //                                        if (clearDD.Status == ErrorStatus.Active)
        //                                        {
        //                                            clearDD.Message = clearDD.Message + ", " + "Receipt: " + ValidationMessages.API_Success;
        //                                            ApiResponseVM err_acceptable = GenerateApiResponse(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                            log.Info("Message: " + JsonConvert.SerializeObject(err_acceptable));
        //                                            return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(err_acceptable), key, salt));
        //                                        }
        //                                        else
        //                                        {   //1st sep
        //                                            clearDD.Message = "Receipt: " + ValidationMessages.API_Success;
        //                                            ApiResponseVM err_acceptable = GenerateApiResponse(clearDD.Message, Convert.ToInt32(HttpStatusCode.OK), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                            log.Info("Message: " + JsonConvert.SerializeObject(err_acceptable));
        //                                            return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(err_acceptable), key, salt));
        //                                        }
        //                                    }
        //                                    else if (challandata.ReturnType == ReturnType.Duplicate)
        //                                    {
        //                                        message = "Bank Transaction No: Duplicate.";
        //                                        ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                    }
        //                                    else if (challandata.ReturnType == ReturnType.Mismatch)
        //                                    {
        //                                        message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                        ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                    }
        //                                    else
        //                                    {
        //                                        message = "Challan Number: " + ValidationMessages.API_DuplicateReceipt;
        //                                        ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                    }

        //                                }
        //                                //create receipt
        //                                else
        //                                {
        //                                    if (receiptDetails.PaymentList.Contains(receiptDetails.PaymentReceiveType) && receiptDetails.PaymentReceiveType != ReceiptPaymentType.DD && receiptDetails.PaymentStatus == BankPaymentStatus.Clear)
        //                                    {
        //                                        var challandata = _challanRepository.AddReceiptVoucher(receiptDetails);
        //                                        if (challandata.ReturnType == ReturnType.Success)
        //                                        {
        //                                            message = "Receipt: " + ValidationMessages.API_Success;
        //                                            ApiResponseVM err_ok = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.OK), challandata.VoucherNo, apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                            log.Info("Message: " + JsonConvert.SerializeObject(err_ok));
        //                                            return Request.CreateResponse(HttpStatusCode.OK, Utility.AESEncrypt(JsonConvert.SerializeObject(err_ok), key, salt));
        //                                        }
        //                                        else if (challandata.ReturnType == ReturnType.Duplicate)
        //                                        {
        //                                            message = "Bank Transaction No: Duplicate.";
        //                                            ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                            log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                        }
        //                                        else if (challandata.ReturnType == ReturnType.Mismatch)
        //                                        {
        //                                            message = "Amount: " + ValidationMessages.API_Mismatch;
        //                                            ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                            log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                        }
        //                                        else
        //                                        {
        //                                            message = "challan Number: " + ValidationMessages.API_DuplicateReceipt;
        //                                            ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                            log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                            return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        message = "Payment Mode/status: " + ValidationMessages.API_InvalidEntry;
        //                                        ApiResponseVM err_failed = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.ExpectationFailed), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                        log.Info("Message: " + JsonConvert.SerializeObject(err_failed));
        //                                        return Request.CreateResponse(HttpStatusCode.ExpectationFailed, Utility.AESEncrypt(JsonConvert.SerializeObject(err_failed), key, salt));
        //                                    }
        //                                }

        //                            }
        //                            else
        //                            {
        //                                message = validate.Message;
        //                                ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                                log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                                return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                            }
        //                        }
        //                        else
        //                        {
        //                            ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.Unauthorized), "", apiReceiptDetail.OF1, apiReceiptDetail.OF2, "", receiptDetails.SourceReferenceNo, receiptDetails.ChallanNo);
        //                            log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //                            return Request.CreateResponse(HttpStatusCode.Unauthorized, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            message = e.Message;
        //            ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), receiptInfo.ToString(), "", "", "", "", "");
        //            log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //            return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //        }
        //    }
        //    else
        //    {
        //        message = "Receipt Info Not Valid";
        //        ApiResponseVM err_notacceptable = GenerateApiResponse(message, Convert.ToInt32(HttpStatusCode.NotAcceptable), receiptInfo.ToString(), "", "", "", "", "");
        //        log.Info("Message: " + JsonConvert.SerializeObject(err_notacceptable));
        //        return Request.CreateResponse(HttpStatusCode.NotAcceptable, Utility.AESEncrypt(JsonConvert.SerializeObject(err_notacceptable), key, salt));
        //    }
        //}

        [HttpGet]
        [ActionName("GetBankDropDownList")]
        [Route("api/Receipt/GetBankDropDownList")]
        public HttpResponseMessage GetBankDropDownList(ApiBankViewModel model)
        {
            var userId = GetClaims();
            log.Info("USER: " + userId + ", Action: GetBankDropDownList");
            List<ApiBankViewModel> _banklist = _commonRepository.GetBankDropDownList(model);
            return Request.CreateResponse(HttpStatusCode.OK, _banklist);
        }

        [HttpGet]
        [ActionName("GetReceiptMasterDropDownList")]
        [Route("api/Receipt/GetReceiptMasterDropDownList")]
        public HttpResponseMessage GetReceiptMasterDropDownList(ApiReceiptMasterModel model)
        {
            var userId = GetClaims();
            log.Info("USER: " + userId + ", Action: GetReceiptMasterDropDownList");
            List<ApiReceiptMasterModel> _receiptlist = _commonRepository.GetReceiptMasterDropDownList(model);
            return Request.CreateResponse(HttpStatusCode.OK, _receiptlist);
        }

        [HttpGet]
        [ActionName("GetReceiptHeadDropDownList")]
        [Route("api/Receipt/GetReceiptHeadDropDownList")]
        public HttpResponseMessage GetReceiptHeadDropDownList(ApiReceiptHeadModel model)
        {
            var userId = GetClaims();
            log.Info("USER: " + userId + ", Action: GetReceiptHeadDropDownList");
            List<ApiReceiptHeadModel> _receiptlist = _commonRepository.GetReceiptHeadDropDownList(model);
            return Request.CreateResponse(HttpStatusCode.OK, _receiptlist);
        }

        [HttpGet]
        [ActionName("GetDivisionalChallanReceipt")]
        [Route("api/Receipt/GetDivisionalChallanReceipt")]
        public HttpResponseMessage GetDivisionalChallanReceipt(ApiChallanReceiptModel model)
        {
            var userId = GetClaims();
            log.Info("USER: " + userId + ", Action: GetDivisionalChallanReceipt");
            List<ApiChallanReceiptModel> _receiptlist = _challanRepository.GetDivisionalChallanReceipt(model);
            return Request.CreateResponse(HttpStatusCode.OK, _receiptlist);
        }
    }
}