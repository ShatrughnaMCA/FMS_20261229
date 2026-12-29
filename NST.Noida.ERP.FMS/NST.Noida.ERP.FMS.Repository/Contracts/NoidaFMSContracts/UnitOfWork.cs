using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Budget;
using NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers;
using System;
using System.Collections;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

namespace NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts
{
    public abstract class UnitOfWork : IDisposable
    {
        public readonly DbContext _context;
        public readonly IFMSRepositoryProvider _repositoryProvider;
        public readonly DbContext DbEntityContext;
        public UnitOfWork(DbContext context)
        {
            _context = context;
            DbEntityContext = context;

            if (_repositoryProvider == null)
            {
                _repositoryProvider = new FMSRepositoryProvider();
            }

            _repositoryProvider.DbContext = _context;
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        #region IDisposable

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_context != null)
                {
                    _context.Dispose();
                }
            }
        }

        #endregion

        public IFMSRepository<T> GetGenericRepository<T>() where T : class
        {
            return _repositoryProvider.GetGenericRepository<T>();
        }

        public T GetCustomRepository<T>() where T : class
        {
            return _repositoryProvider.GetCustomRepository<T>();
        }

        public DbSet<T> DbSetRepository<T>() where T : class
        {
            DbSet<T> dbSet = _context.Set<T>();
            return dbSet;
        }

         

        public IQueryable<Object> ExecuteNonDbSetStoredProcedure(string storedProcedureName, Object[] parameters=null) 
        {
            if(parameters != null && parameters.Any())
            {
                var parameterNames = new string[parameters.Length];
                for (int i = 0; i < parameters.Length; i++)
                {
                    parameterNames[i] = parameters[i].ToString();
                }
                //var result = _context.Database.SqlQuery(string.Format("EXEC {0} {1}", storedProcedureName, string.Join(",", parameterNames), parameters));
                var result = _context.Database.SqlQuery<Object>(string.Format("EXEC {0} {1}", storedProcedureName, parameterNames));
                var data = result.AsQueryable<Object>();
                return result.AsQueryable<Object>();
            }
            else
            {
                var result = _context.Database.SqlQuery<Object>(string.Format("EXEC {0}", storedProcedureName));
                return result.AsQueryable<Object>();
            }
        }

        public System.Data.Common.DbConnection ADODbConnection()
        {
            var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ERPDbADOConnection"].ConnectionString);
            return connection;
        }
    }
}
