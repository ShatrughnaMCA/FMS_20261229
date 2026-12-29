using NST.Noida.ERP.FMS.Common.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.CustomFilters
{
    public class CustomActionFilter : ActionFilterAttribute
    {
        protected ISessionProvider _sessionProvider;
        public CustomActionFilter()
        {
            this._sessionProvider = new SessionProvider();
        }
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            if (_sessionProvider.SessionCurrentUserDetail != null)
                filterContext.Controller.ViewBag.UserName = _sessionProvider.SessionCurrentUserDetail.UserName;
        }
    }
}