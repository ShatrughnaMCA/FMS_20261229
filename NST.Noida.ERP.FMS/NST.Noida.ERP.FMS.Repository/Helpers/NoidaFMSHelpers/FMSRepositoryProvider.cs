using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers
{
    public class FMSRepositoryProvider : IFMSRepositoryProvider
    {
        public DbContext DbContext { get; set; }

        private readonly Factory _factory;
        protected Dictionary<Type, object> Repositories { get; private set; }

        public FMSRepositoryProvider()
        {
            _factory = new Factory();
            Repositories = new Dictionary<Type, object>();
        }

        public IFMSRepository<T> GetGenericRepository<T>() where T : class
        {
            var repositoryFactoryForEntityTypeDelegate = _factory.GetRepositoryFactoryForEntityType<T>();
            return GetCustomRepository<IFMSRepository<T>>(repositoryFactoryForEntityTypeDelegate);
        }

        public virtual T GetCustomRepository<T>(Func<DbContext, object> factory = null)
            where T : class
        {
			Repositories.TryGetValue(typeof(T), out var repository);
			if (repository != null)
            {
                return (T)repository;
            }
            return CreateRepository<T>(factory, DbContext);
        }

        private T CreateRepository<T>(Func<DbContext, object> factory, DbContext dbContext)
        {
            Func<DbContext, object> repositoryFactory;
            if (factory != null)
            {
                repositoryFactory = factory;
            }
            else
            {
                repositoryFactory = _factory.GetRepositoryFactoryFromCache<T>();
            }
            if (repositoryFactory == null)
            {
                throw new NotSupportedException(typeof(T).FullName);
            }
            var repository = (T)repositoryFactory(dbContext);
            Repositories[typeof(T)] = repository;
            return repository;
        }

    }
}
