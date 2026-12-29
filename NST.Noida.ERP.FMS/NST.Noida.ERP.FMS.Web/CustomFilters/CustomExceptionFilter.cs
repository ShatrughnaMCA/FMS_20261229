using NST.Noida.ERP.FMS.Common.Logging.Log4Net;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace NST.Noida.ERP.FMS.Web.CustomFilters
{
    public class CustomExceptionFilter : FilterAttribute, IExceptionFilter
    {
        private ILogService logService = null;

        public CustomExceptionFilter()
        {
            logService = new LogService();
        }

        public void OnException(ExceptionContext filterContext)
        {
            if (!filterContext.ExceptionHandled)
            {
                var controllerName = (string)filterContext.RouteData.Values["controller"];
                var actionName = (string)filterContext.RouteData.Values["action"];
                var UserName = filterContext.HttpContext.User.Identity.Name;
                if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    filterContext.Result = new JsonResult
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            error = true,
                            message = filterContext.Exception.Message
                        }
                    };
                }
                else
                {
                    var model = new HandleErrorInfo(filterContext.Exception, controllerName, actionName);
                    filterContext.Result = new ViewResult
                    {
                        ViewName = "~/Views/Shared/Error.cshtml",
                        MasterName = "~/Views/Shared/_Layout.cshtml",
                        ViewData = new ViewDataDictionary(model),
                        TempData = filterContext.Controller.TempData
                    };
                }

                // log the error 
                LogError(controllerName, actionName, UserName, filterContext.Exception.Message, filterContext.Exception, filterContext.HttpContext.Request);

                filterContext.ExceptionHandled = true;
            }
        }

        private void LogError(string sControllerName, string sActionName, string sUserName, string sExceptionMessage, Exception exception, HttpRequestBase Request)
        {
            string sMessage = "FMS - Testing team Error Notification for the Controller " + sControllerName + " for Action " + sActionName + " for User " + sUserName + " - ";
            string sResult = GetRequestData(Request);
            logService.LogError(sMessage + sResult, exception);
        }

        private string GetRequestData(HttpRequestBase Request)
        {
            string sResult = string.Empty;
            string sFormKeysValues = string.Empty;
            string sFormValues = string.Empty;

            int nFormVariable = Request.Form.Count;
            int nQueryVariable = Request.QueryString.Count;
            for (int ncount = 0; ncount < nFormVariable; ncount++)
            {
                sFormKeysValues += Request.Form.AllKeys[ncount] + " :- " + Request.Form[ncount] + Environment.NewLine;
            }

            for (int ncount = 0; ncount < nQueryVariable; ncount++)
            {
                sFormKeysValues += Request.QueryString.AllKeys[ncount] + " :- " + Request.QueryString[ncount] + Environment.NewLine;
            }
            sResult = sFormKeysValues;


            return sResult;
        }
    }
}