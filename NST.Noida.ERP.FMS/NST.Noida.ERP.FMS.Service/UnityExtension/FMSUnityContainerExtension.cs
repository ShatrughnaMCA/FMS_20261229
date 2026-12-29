using AutoMapper;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Repository;
using NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers;
using NST.Noida.ERP.FMS.Service.Challan;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.Service.DigitalSign;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.Service.Payroll;
using NST.Noida.ERP.FMS.Service.PIMSServices;
using Unity;
using Unity.Extension;

namespace NST.Noida.ERP.FMS.Service.UnityExtension
{
    public class FMSUnityContainerExtension : UnityContainerExtension
    {
        protected override void Initialize()
        {
            //AutoMapper
            var mapper = AutoMapperConfiguration.InitializeAutoMapper().CreateMapper();
            Container.RegisterInstance<IMapper>(mapper);
            //HttpClient
            Container.RegisterType<IHttpClientHelper, HttpClientHelper>();

            Container.RegisterType<IFMSService, FMSService>();
            Container.RegisterType<IPIMSService, PIMSService>();
            Container.RegisterSingleton<Factory>();
            Container.RegisterType<IFMSRepositoryProvider, FMSRepositoryProvider>();
            //Container.RegisterType<UnitOfWork, FMSUnitOfWork>();
            Container.RegisterType<IFMSBudgetService, FMSBudgetService>();
            Container.RegisterType<IFMSChartOfAccountService, FMSChartOfAccountService>();
            Container.RegisterType<IFMSAccountService, FMSAccountService>();
            Container.RegisterType<IReceiptRepository, ReceiptRepository>();
            Container.RegisterType<IPIMSDepartmentMstService, PIMSDepartmentMstService>();
            //Container.RegisterType<IReceiptService, ReceiptService>();

            Container.RegisterType<IFMSExpenseVoucherService, FMSExpenseVoucherService>();
            Container.RegisterType<IFMSJournalVoucherService, FMSJournalVoucherService>();
            Container.RegisterType<IFMSPaymentVoucherOtherService, FMSPaymentVoucherOtherService>();
            Container.RegisterType<IFMSPaymentVoucherVendorService, FMSPaymentVoucherVendorService>();
            Container.RegisterType<IFMSSetupService, FMSSetupService>();
            Container.RegisterType<IAddOrUpdateHelper, AddOrUpdateHelper>();
            Container.RegisterType<IFMSReportService, FMSReportService>();
            Container.RegisterType<IFMSPayrollService, FMSPayrollService>();
            Container.RegisterType<ICommonService, CommonService>();
            Container.RegisterType<IFMSAccountClosureService, FMSAccountClosureService>();
            Container.RegisterType<ISigner, Signer>();
            Container.RegisterType<IFMSChallanService, FMSChallanService>();
            Container.RegisterType<IFMSCashVoucherService, FMSCashVoucherService>();
        }
    }
}
