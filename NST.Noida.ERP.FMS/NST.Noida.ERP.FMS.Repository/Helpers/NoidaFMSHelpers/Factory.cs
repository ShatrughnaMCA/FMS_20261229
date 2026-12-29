using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.AcctClosure;
using NST.Noida.ERP.FMS.Repository.Budget;
using NST.Noida.ERP.FMS.Repository.Challan;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using NST.Noida.ERP.FMS.Repository.Payment.ExpenseVoucherRepository;
using NST.Noida.ERP.FMS.Repository.Payment.JournalVoucherRepository;
using NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherOtherRepository;
using NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherVendorRepository;
using NST.Noida.ERP.FMS.Repository.Payroll;
using NST.Noida.ERP.FMS.Repository.Setup;
using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers
{
    public class Factory
    {
        private readonly IDictionary<Type, Func<DbContext, object>> _factoryCache;

        public Factory()
        {
            _factoryCache = GetFactories();
        }

        public Func<DbContext, object> GetRepositoryFactoryForEntityType<T>()
            where T : class
        {
            var factory = GetRepositoryFactoryFromCache<T>();
            if (factory != null)
            {
                return factory;
            }

            return DefaultEntityRepositoryFactory<T>();
        }

        public Func<DbContext, object> GetRepositoryFactoryFromCache<T>()
        {
            _factoryCache.TryGetValue(typeof(T), out var factory);
            return factory;
        }

        private IDictionary<Type, Func<DbContext, object>> GetFactories()
        {
            var dic = new Dictionary<Type, Func<DbContext, object>>();
            dic.Add(typeof(IFMSBudgetRepository), context => new FMSBudgetRepository(context));
            dic.Add(typeof(IFMSExpenseVoucherRepository), context => new FMSExpenseVoucherRepository(context));
            dic.Add(typeof(IFMSJournalVoucherRepository), context => new FMSJournalVoucherRepository(context));
            dic.Add(typeof(IFMSPaymentVoucherOtherRepository), context => new FMSPaymentVoucherOtherRepository(context));
            dic.Add(typeof(IFMSPaymentVoucherVendorRepository), context => new FMSPaymentVoucherVendorRepository(context));
            dic.Add(typeof(IFMSSetupRepository), context => new FMSSetupRepository(context));
            dic.Add(typeof(IReceiptRepository), context => new ReceiptRepository(context));
            dic.Add(typeof(IFMSPayrollRepository), context => new FMSPayrollRepository(context));
            dic.Add(typeof(IFMSAccountClosureRepository), context => new FMSAccountClosureRepository(context));
            dic.Add(typeof(IFMSChallanRepository), context => new FMSChallanRepository(context));
            //Add Extended and Custom Repositories here
            return dic;
        }

        private Func<DbContext, object> DefaultEntityRepositoryFactory<T>() where T : class
        {
            return dbContext => new FMSRepository<T>(dbContext);
        }
    }
}
