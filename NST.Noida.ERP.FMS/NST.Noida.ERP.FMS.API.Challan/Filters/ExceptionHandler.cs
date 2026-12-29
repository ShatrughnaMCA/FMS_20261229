using log4net;
using System;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.API.Challan.Filters
{
    public class HttpWebApiExceptionAttribute : ExceptionFilterAttribute
    {
        private static readonly ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            var controllerName = actionExecutedContext.ActionContext.ControllerContext.ControllerDescriptor.ControllerName;
            var actionName = actionExecutedContext.ActionContext.ActionDescriptor.ActionName;
            string exceptionMessage = string.Empty;
            if (actionExecutedContext.Exception != null)
            {
                exceptionMessage = actionExecutedContext.Exception.Message;
                log.Error(controllerName + "/" + actionName + "/Exception: " + exceptionMessage);
                LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            }

            //if (actionExecutedContext.Exception == null)
            //{
            //    exceptionMessage = actionExecutedContext.Exception.Message;
            //    log.Error("Exception Handler: " + exceptionMessage);
            //}
            //else
            //{
            //    exceptionMessage = actionExecutedContext.Exception.Message;
            //    log.Error(controllerName + "/" + actionName + "/Exception: " + exceptionMessage);
            //    LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            //}

            //We can log this exception message to the file or database. 
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("An unhandled exception was thrown by service."),
                ReasonPhrase = "Internal Server Error.Please Contact your Administrator."
            };
            actionExecutedContext.Response = response;
        }
        private void LogError(string sControllerName, string sActionName, string sExceptionMessage, Exception exception, HttpRequestMessage Request)
        {
            string sMessage = "Error Notification: Controller " + sControllerName + " for Action " + sActionName + " - ";
            log.Error(sMessage, exception);
        }
    }
    public class CustomExceptionFilter : ExceptionFilterAttribute
    {
        private static readonly ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            //var controllerName = (string)actionExecutedContext.Request.GetRouteData().Values["controller"]; 
            //var actionName = (string)actionExecutedContext.RouteData.Values["action"];
            //var UserName = filterContext.HttpContext.User.Identity.Name;
            var controllerName = actionExecutedContext.ActionContext.ControllerContext.ControllerDescriptor.ControllerName;
            var actionName = actionExecutedContext.ActionContext.ActionDescriptor.ActionName;
            string exceptionMessage = string.Empty;
            if (actionExecutedContext.Exception == null)
            {
                exceptionMessage = actionExecutedContext.Exception.Message;
                log.Error("Exception Handler: " + exceptionMessage);
                //LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            }
            else
            {
                exceptionMessage = actionExecutedContext.Exception.Message;
                log.Error(controllerName+"/"+actionName+"/Exception Handler: "+ exceptionMessage);
                LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            }
            //We can log this exception message to the file or database. 
            //LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("An unhandled exception was thrown by service."),  
                    ReasonPhrase = "Internal Server Error.Please Contact your Administrator."
            };
            actionExecutedContext.Response = response;

            //// if the request is AJAX return JSON else view.
            //if (actionExecutedContext.ActionContext.Request.Headers[]== "XMLHttpRequest")//Headers["X-Requested-With"] == "XMLHttpRequest")
            //{
            //    actionExecutedContext.Result = new JsonResult
            //    {
            //        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
            //        Data = new
            //        {
            //            error = true,
            //            message = actionExecutedContext.Exception.Message
            //        }
            //    };
            //}
            //else
            //{
            //    var model = new HandleErrorInfo(actionExecutedContext.Exception, controllerName, actionName);

            //    actionExecutedContext.Result = new ViewResult
            //    {
            //        ViewName = View,
            //        MasterName = Master,
            //        ViewData = new ViewDataDictionary(model),
            //        TempData = filterContext.Controller.TempData
            //    };
            //}


            //// log the error 
            //LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);

            ////actionExecutedContext.ExceptionHandled = true;
            //actionExecutedContext.Response.Dispose();
            ////actionExecutedContext.Response.StatusCode = 500;

            ////actionExecutedContext.Response.TryGetContentValue() = true;
        }
        private void LogError(string sControllerName, string sActionName, string sExceptionMessage, Exception exception, HttpRequestMessage Request)
        {
            string sMessage = "Error Notification: Controller " + sControllerName + " for Action " + sActionName + " - ";
            //string sResult = GetRequestData(Request);
            log.Error(sMessage, exception);
            //EmailNotification(sMessage, sResult, exception);
        }
        //private string GetRequestData(HttpRequestMessage Request)
        //{
        //    string sResult = string.Empty;
        //    string sFormKeysValues = string.Empty;
        //    string sFormValues = string.Empty;

        //    int nFormVariable = Request.Form.Count;
        //    int nQueryVariable = Request.QueryString.Count;

        //    for (int ncount = 0; ncount < nFormVariable; ncount++)
        //    {
        //        sFormKeysValues += Request.Form.AllKeys[ncount] + " :- " + Request.Form[ncount] + Environment.NewLine;
        //    }

        //    for (int ncount = 0; ncount < nQueryVariable; ncount++)
        //    {
        //        sFormKeysValues += Request.QueryString.AllKeys[ncount] + " :- " + Request.QueryString[ncount] + Environment.NewLine;
        //    }

        //    sResult = sFormKeysValues;


        //    return sResult;
        //}
    }
}
