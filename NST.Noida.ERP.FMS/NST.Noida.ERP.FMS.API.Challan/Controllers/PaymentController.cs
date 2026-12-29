using log4net;
using Newtonsoft.Json;
using NST.Noida.ERP.FMS.API.Challan.Filters;
using NST.Noida.ERP.FMS.API.Repository;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;

namespace NST.Noida.ERP.FMS.API.Challan.Controllers
{
    [Authorize]
    [CustomExceptionFilter]
    public class PaymentController : ApiController
    {
        private readonly IPaymentApiRepository _paymentRepository;
        //Log
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public PaymentController(IPaymentApiRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        private string GetClaims()
        {
            var identity = User.Identity as ClaimsIdentity;
            return identity.Name;
        }

        private ApiPaymentResponseVM GetApiErrorResponse(string message, int statusCode, string voucherNo, string lockId, string paymentMode, string bankCode, string OF1, string OF2)
        {
            ApiPaymentResponseVM _ApiErrorResponse = new ApiPaymentResponseVM
            {
                StatusCode = statusCode,
                Message = message,
                VoucherNo = voucherNo,
                BankCode = bankCode,
                LockId = lockId,
                PaymentMode = paymentMode,
                OF1 = OF1,
                OF2 = OF2
            };
            return _ApiErrorResponse;
        }

        [HttpGet]
        [HttpPost]
        [ActionName("GetNoidaPartyPayment")] // Bank for challan
        [Route("api/Payment/GetNoidaPartyPayment")]
        public HttpResponseMessage GetNoidaPartyPayment(RTGSPaymentApiModel model)
        {
            var userId = GetClaims();
            _log.Info("USER: " + userId + ", Action: GetNoidaPartyPayment");
            if (model != null && model.BankCode.ToUpper() == userId.ToUpper())
            {
                if (model.PaymentMode == "DD")
                {
                    _log.Info("Request for RTGS Payment: " + JsonConvert.SerializeObject(model));
                    RTGSPaymentApiModel _payment = _paymentRepository.GetDemandDraftPartyPayment(model);
                    return Request.CreateResponse(HttpStatusCode.OK, _payment);
                }
                else
                {
                    if (!string.IsNullOrEmpty(model.LockId))
                    {
                        _log.Info("Request for RTGS Payment: " + JsonConvert.SerializeObject(model));
                        RTGSPaymentApiModel _payment = _paymentRepository.GetRTGSPartyPayment(model);
                        return Request.CreateResponse(HttpStatusCode.OK, _payment);
                    }
                    else
                    {
                        model.Message = "LockId can't be blank or empty.";
                        var _ErrorVM = GetApiErrorResponse(model.Message, Convert.ToInt32(HttpStatusCode.BadRequest), null, model.LockId, model.PaymentMode, model.BankCode, null, null);
                        _log.Info("Request Error: " + JsonConvert.SerializeObject(_ErrorVM));
                        return Request.CreateResponse(HttpStatusCode.BadRequest, _ErrorVM);
                    }
                }
            }
            else
            {
                model.Message = "Bank Code mismatch with This RTGS Bank List.";
                var _ErrorVM = GetApiErrorResponse(model.Message, Convert.ToInt32(HttpStatusCode.BadRequest), model.VoucherNo, model.LockId, model.PaymentMode, model.BankCode, null, null);
                _log.Info("Request Error: " + JsonConvert.SerializeObject(model));
                return Request.CreateResponse(HttpStatusCode.BadRequest, model);
            }
        }

        [HttpPost]
        [ActionName("UpdatePartyPaymentUTRNo")] // Bank for challan
        [Route("api/Payment/UpdatePartyPaymentUTRNo")]
        public HttpResponseMessage UpdatePartyPaymentUTRNo(RTGSPaymentApiModel model)
        {
            var userId = GetClaims();
            _log.Info("USER: " + userId + ", Action: UpdatePartyPaymentUTRNo");
            if(model != null && userId.ToUpper() == model.BankCode.ToUpper())
            {
                if (!string.IsNullOrEmpty(model.PaymentMode))
                {
                    _log.Info("Update Request: " + JsonConvert.SerializeObject(model));
                    RTGSPaymentApiModel _payment = _paymentRepository.UpdatePartyPaymentUTRNo(model);
                    return Request.CreateResponse(HttpStatusCode.OK, _payment);
                }
                else
                {
                    model.Message = "Payment Mode can't be blank or empty.";
                    var _ErrorVM = GetApiErrorResponse(model.Message, Convert.ToInt32(HttpStatusCode.BadRequest), model.VoucherNo, model.LockId, model.PaymentMode, model.BankCode, null, null);
                    _log.Info("Request Error: " + JsonConvert.SerializeObject(_ErrorVM));
                    return Request.CreateResponse(HttpStatusCode.BadRequest, _ErrorVM);
                }
            }
            else
            {
                model.Message = "User Bank Code mismatch with Sent Bank Code.";
                var _ErrorVM = GetApiErrorResponse(model.Message, Convert.ToInt32(HttpStatusCode.BadRequest), model.VoucherNo, model.LockId, model.PaymentMode, model.BankCode, null, null);
                _log.Info("Request Error: " + JsonConvert.SerializeObject(_ErrorVM));
                return Request.CreateResponse(HttpStatusCode.BadRequest, _ErrorVM);
            }
        }
    }
}
