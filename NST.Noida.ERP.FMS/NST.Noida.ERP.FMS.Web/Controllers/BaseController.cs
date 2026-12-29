using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Web.CustomFilters;
using System.Web.Mvc;
using NST.Noida.ERP.FMS.Web.Helpers;
using System.Configuration;
using System;

namespace NST.Noida.ERP.FMS.Web.Controllers
{    
    //[CustomAuthenticationFilter]
    //[CustomExceptionFilter]
    //[CustomActionFilter]
    //[AuthorizationExtension]
    [SessionExpireFilter]
    [LogAction]
    [WebMvcException]
    public class BaseController : Controller
    {
        public readonly string _Current_FY = ConfigurationManager.AppSettings["Current_FinancialYear"].ToString();
        public readonly int _Current_FY_Id = Convert.ToInt16(ConfigurationManager.AppSettings["Current_FY_Id"]);

        protected ISessionProvider _sessionProvider;
        public BaseController(ISessionProvider sessionProvider)
        {
            this._sessionProvider = sessionProvider;
            ViewBag.Current_FY = _Current_FY;
            ViewBag.Current_FY_Id = _Current_FY_Id;
        }
    }
}
