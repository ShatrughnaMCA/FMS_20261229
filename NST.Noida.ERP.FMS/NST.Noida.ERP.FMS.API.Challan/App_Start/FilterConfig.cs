using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.API.Challan
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
