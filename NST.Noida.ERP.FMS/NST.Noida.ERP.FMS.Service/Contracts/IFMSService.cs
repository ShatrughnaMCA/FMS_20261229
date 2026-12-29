using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace NST.Noida.ERP.FMS.Service.Contracts
{
    public interface IFMSService : IDisposable
    {
        List<M> GetAll<M, T>(Expression<Func<T, bool>> filter = null,
                      Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
                      string includeProperties = "") where M : class where T : class;
        IQueryable<M> GetAllAsIQueryable<M, T>(Expression<Func<T, bool>> filter = null,
                     Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
                     string includeProperties = "") where M : class where T : class;

        IQueryable<M> GetKendoGrid<M, T>(Expression<Func<T, bool>> filter = null, string includeProperties = "") where M : class where T : class;
        M GetById<M, T>(int id) where M : class where T : class;

        M GetByOptions<M, T>(Expression<Func<T, bool>> predicate, string includeProperties = "") where M : class where T : class;

        M Add<M, T>(M toAdd, int userId) where M : class where T : class;

        M Update<M, T>(M toUpdate, int userId) where M : class where T : class;

        void Delete<M, T>(int id);

        void Delete<M, T>(M entity);

        void Save();

        List<M> GetAllPIMS<M, T>(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "") where M : class where T : class;

        IQueryable<M> GetKendoGridPIMS<M, T>(Expression<Func<T, bool>> filter = null, string includeProperties = "") where M : class where T : class;
        IQueryable<T> GetData<T>(Expression<Func<T, bool>> filter = null, string includeProperties = "") where T : class;
        IQueryable<T> GetDataFMS<T>(Expression<Func<T, bool>> filter = null, string includeProperties = "") where T : class;
    }
}
