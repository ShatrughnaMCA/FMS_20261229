using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.ViewModel.User;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
//using System.Web.Http.Filters;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Helpers
{
    public class SessionExpireFilterAttribute : ActionFilterAttribute
    {
        private const string sessionKey = "CurrentUserDetail";
        private readonly string _pMISAPIurl = ConfigurationManager.AppSettings["PMISAPIurl"].ToString();
        private readonly string _pMISurl = ConfigurationManager.AppSettings["PMISurl"].ToString();
        private readonly string _pMISurlLogout = ConfigurationManager.AppSettings["PMISurlLogout"].ToString();
        private readonly string _localhostLogin = ConfigurationManager.AppSettings["LocalhostLogin"].ToString();
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext ctx = HttpContext.Current;
            var controllerName = (string)filterContext.RouteData.Values["controller"];
            var actionName = (string)filterContext.RouteData.Values["action"];
            // check if session is supported
            CurrentUserDetail _user = new CurrentUserDetail();
            _user = SessionHelper.Get<CurrentUserDetail>(sessionKey);
            
            if(controllerName == "Home")
            {
                if(actionName == "Index" || actionName == "Login" || actionName == "Closing")
                {

                }
                else
                {
                    if (_user == null)
                    {
                        // check if a new session id was generated
                        //filterContext.Result = new RedirectResult(_localhostLogin);
                        filterContext.Result = new RedirectResult(_pMISurl);
                        return;
                    }
                }
            }
            else
            {
                if (_user == null)
                {
                    // check if a new session id was generated
                    //filterContext.Result = new RedirectResult(_localhostLogin);
                    filterContext.Result = new RedirectResult(_pMISurl);
                    return;
                }
            }
            
            base.OnActionExecuting(filterContext);
        }
    }
}