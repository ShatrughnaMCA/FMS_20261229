using NST.Noida.ERP.FMS.Common.Helpers;
using System.Configuration;
using System.Net;
using System.Web.Mvc;
using System.Web.Mvc.Filters;
using System.Web.Routing;

namespace NST.Noida.ERP.FMS.Web.CustomFilters
{
    public class CustomAuthenticationFilter : ActionFilterAttribute, IAuthenticationFilter
    {
        private readonly string _pMISurlLogout = ConfigurationManager.AppSettings["PMISurlLogout"].ToString();
        protected ISessionProvider _sessionProvider;
        public CustomAuthenticationFilter()
        {
            this._sessionProvider = new SessionProvider();
        }
        public void OnAuthentication(AuthenticationContext filterContext)
        {
            if (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true)
                || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true))
            {
                return;
            }
            else if (_sessionProvider.SessionCurrentUserDetail == null)
            {
                filterContext.Result = new HttpUnauthorizedResult();
                if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            }
        }

        public void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        {
            if (filterContext.Result == null || filterContext.Result is HttpUnauthorizedResult)
            {

                if (filterContext.HttpContext.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
                {
                    filterContext.Result = new JsonResult
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            error = true,
                            url = _pMISurlLogout
                        }
                    };
                }
                else
                {
                    filterContext.Result = new RedirectResult(_pMISurlLogout);
                }

            }
        }
    }
}