using System;
//using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
//using System.Web.Http.Filters;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.CustomFilters
{
    public class LogActionAttribute : ActionFilterAttribute
    { 
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controller = filterContext.RequestContext.RouteData.Values.ContainsKey("Controller") ? filterContext.RequestContext.RouteData.Values["Controller"].ToString() : null;
            var action = filterContext.RequestContext.RouteData.Values.ContainsKey("Action") ? filterContext.RequestContext.RouteData.Values["Action"].ToString() : null;
            var area = filterContext.RequestContext.RouteData.DataTokens.ContainsKey("Area") ? filterContext.RequestContext.RouteData.DataTokens["Area"].ToString() : null;
            //var user = filterContext.RequestContext.HttpContext.User.Identity.GetUserId();
            var user = filterContext.RequestContext.HttpContext.User.Identity.Name;
            //Task.Run(() => Generic().AreaActionLog(user, area, controller, action));
           
            log4net.LogManager.GetLogger(typeof(Controllers.BaseController)).Info(user+" "+area+" "+controller+" "+action);
            //log4net.LogManager.GetLogger(GetType()).Info(user + " " + area + " " + controller + " " + action);
            base.OnActionExecuting(filterContext);
        }

        //private object Generic()
        //{
        //    throw new NotImplementedException();
        //}
    }
}