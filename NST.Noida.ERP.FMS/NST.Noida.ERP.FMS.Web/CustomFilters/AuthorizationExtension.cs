using MvcSiteMapProvider;
using NST.Noida.ERP.FMS.Common.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.CustomFilters
{
    public class AuthorizationExtensionAttribute : AuthorizeAttribute
    {
        private readonly ISessionProvider _sessionProvider = new SessionProvider();
        Boolean isAuthorize;
        public AuthorizationExtensionAttribute(Boolean isIgnoreAuthorize = true)
        {
            this.isAuthorize = isIgnoreAuthorize;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var user = _sessionProvider.SessionCurrentUserDetail;
            if (user != null)
            {
                base.OnAuthorization(filterContext);
                if (filterContext == null || filterContext.HttpContext == null)
                    return;
                HttpRequestBase request = filterContext.HttpContext.Request;
                if (request == null)
                    return;

                //don't apply filter to child methods
                if (filterContext.IsChildAction)
                    return;
                string actionName = string.Empty;
                string controllerName = string.Empty;
                if (filterContext.RouteData.Values["controller"] != null &&
                    filterContext.RouteData.Values["action"] != null &&
                    filterContext.RouteData.Values["controller"].ToString().Trim().Length > 0 &&
                    filterContext.RouteData.Values["action"].ToString().Trim().Length > 0)
                {
                    controllerName = filterContext.RouteData.Values["controller"].ToString();
                    actionName = filterContext.RouteData.Values["action"].ToString();
                }
                else
                {
                    return;
                }

                if (user != null)
                {                   
                    var allMenusForRole = user.MenuMaster.ToList();
                }
                if (filterContext.HttpContext.Request.IsAuthenticated)
                {
                    var nodeColl = ChildrenOf(MvcSiteMapProvider.SiteMaps.Current.RootNode);
                    bool unAuthorize = false;
                    if (user.RoleId > 0)
                    {
                        foreach (var node in nodeColl)
                        {
                            //if the controller and action is not part of XML sitemap do not use role based security
                            if (node.Controller.ToLower().Trim() == controllerName.ToLower().Trim() &&
                                node.Action.ToLower().Trim() == actionName.ToLower().Trim())
                            {
                                int id = 0;
                                if (node.Attributes.Count > 0)
                                {
                                    id = Convert.ToInt32(node.Attributes["id"]);
                                }

                                var rightsLst = node.Roles;
                                bool _isView = false;
                                bool _isWrite = false;
                                bool _isDelete = false;

                                var sessionMenuDetails = user.MenuMaster.Where(c => c.MenuId == id).FirstOrDefault();// allMenusForRole.Where(c => c.MenuId == id).FirstOrDefault();
                                unAuthorize = true;

                                if (id == 0) // For Home Action
                                {
                                    unAuthorize = false;
                                    return;
                                }

                                foreach (var item in rightsLst)
                                {
                                    if (item == "V")
                                    {
                                        _isView = true;
                                        if (sessionMenuDetails != null && sessionMenuDetails.IsRead == _isView)
                                        {
                                            unAuthorize = false;
                                            break;
                                        }
                                    }
                                    if (item == "W")
                                    {
                                        _isWrite = true;
                                        if (sessionMenuDetails != null && sessionMenuDetails.IsWrite == _isWrite)
                                        {
                                            unAuthorize = false;
                                            break;
                                        }
                                    }
                                    if (item == "D")
                                    {
                                        _isDelete = true;
                                        if (sessionMenuDetails != null && sessionMenuDetails.Isdelete == _isDelete)
                                        {
                                            unAuthorize = false;
                                            break;
                                        }
                                    }
                                }
                            }
                        }

                        if (unAuthorize)
                        {
                            HandleUnauthorizedRequest(filterContext);
                        }
                    }
                    else
                    {
                        HandleUnauthorizedRequest(filterContext);
                    }
                }
            }
        }

        public IEnumerable<ISiteMapNode> ChildrenOf(ISiteMapNode root)
        {
            yield return root;
            foreach (var c in root.ChildNodes)
                foreach (var cc in (c.ChildNodes))
                    foreach (var ccc in ChildrenOf(cc))
                        yield return ccc;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (_sessionProvider.SessionCurrentUserDetail == null)
            {
                filterContext.Result = new RedirectToRouteResult(new System.Web.Routing.RouteValueDictionary(new { controller = "Home", action = "Index" }));
            }
            else
            {
                filterContext.Result = new RedirectToRouteResult(new System.Web.Routing.RouteValueDictionary(new { controller = "Error", action = "Auth" }));
            }
        }
    }
}