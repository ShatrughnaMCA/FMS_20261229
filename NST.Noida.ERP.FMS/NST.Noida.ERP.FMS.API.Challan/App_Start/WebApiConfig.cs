
using NST.Noida.ERP.FMS.API.Challan.Filters;
using NST.Noida.ERP.FMS.API.Repository;
using System.Web.Http;
using Unity;

namespace NST.Noida.ERP.FMS.API.Challan
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            var Container = new UnityContainer();
            Container.RegisterType<IChallanRepository, ChallanRepository>();
            Container.RegisterType<IPaymentApiRepository, PaymentApiRepository>();
            Container.RegisterType<ICommonApiRepository, CommonApiRepository>();
            config.DependencyResolver = new UnityResolver(Container);
            config.Filters.Add(new CustomExceptionFilter());
            config.Filters.Add(new HttpWebApiExceptionAttribute());
            //Container.RegisterWebApiControllers(GlobalConfiguration.Configuration);
            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
