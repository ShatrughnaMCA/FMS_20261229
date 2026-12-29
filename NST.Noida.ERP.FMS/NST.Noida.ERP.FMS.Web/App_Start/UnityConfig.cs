using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.Service.UnityExtension;
using System.Web.Mvc;
using Unity;
using Unity.Mvc5;

namespace NST.Noida.ERP.FMS.Web
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();

            //container.AddNewExtension<UnityExtensionService>(); 
            container.RegisterType<ISessionProvider, SessionProvider>();
            container.RegisterType<IFMSLoginService, FMSLoginService>();
            container.AddNewExtension<FMSUnityContainerExtension>();
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}