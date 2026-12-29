using MvcSiteMapProvider;
using NST.Noida.ERP.FMS.Common.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NST.Noida.ERP.FMS.Web.SiteMapHelper
{
    public class AuthenticatedVisibilityProvider : SiteMapNodeVisibilityProviderBase
    {
        private readonly ISessionProvider _sessionProvider = new SessionProvider();


        public override bool IsVisible(ISiteMapNode node, IDictionary<string, object> sourceMetadata)
        {
            {
                if (sourceMetadata.ContainsKey("HtmlHelper") &&
                    sourceMetadata["HtmlHelper"].ToString().Equals("MvcSiteMapProvider.Web.Html.MenuHelper"))
                {
                    if (node.Attributes.ContainsKey("visibility") && node.Attributes["visibility"] != null && (string)node.Attributes["visibility"] == "false")
                    {
                        return false;
                    }
                }
                return IsMenuActiveForUser(node);
            }

        }

        public bool IsMenuActiveForUser(ISiteMapNode node)
        {
            var _allMenudIdsForRoleUser = _sessionProvider.SessionCurrentUserDetail;
            if (_allMenudIdsForRoleUser != null)
            {
                List<int> allMenudIdsForRoleUser = _allMenudIdsForRoleUser.MenuMaster.Select(x => x.MenuId).ToList();

                var menuId = Convert.ToInt32(node.Attributes["id"]);
                return allMenudIdsForRoleUser.Contains(menuId);
            }
            return false;

        }
    }
}