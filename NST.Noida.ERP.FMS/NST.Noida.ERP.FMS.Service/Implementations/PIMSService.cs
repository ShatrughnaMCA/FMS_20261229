using AutoMapper;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaPIMSImplementations;
using NST.Noida.ERP.FMS.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Unity.Attributes;

namespace NST.Noida.ERP.FMS.Service.Implementations
{
    public class PIMSService : IPIMSService, IDisposable
    {
        protected PIMSUnitOfWork _pIMSUnitOfWork;
        [Dependency]
        public IMapper mapper { get; set; }
        public PIMSService()
        {
            _pIMSUnitOfWork = new PIMSUnitOfWork();
        }
        public M Add<M, T>(M toAdd, int userId) where M : class where T : class
        {
            var dtoModel = mapper.Map<T>(toAdd);
            _pIMSUnitOfWork.GetGenericRepository<T>().Add(dtoModel, userId);
            Save();
            return mapper.Map<M>(dtoModel);
        }

        public void Delete<M, T>(int id)
        {
            throw new NotImplementedException();
        }

        public void Delete<M, T>(M entity)
        {
            throw new NotImplementedException();
        }

        public List<M> GetAll<M, T>(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "") where M : class where T : class
        {
            var model = _pIMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, orderBy, includeProperties);
            return mapper.Map<List<M>>(model.ToList());
        }

      

        public M GetById<M, T>(int id) where M : class where T : class
        {
            var model = _pIMSUnitOfWork.GetGenericRepository<T>().GetById(id);
            return mapper.Map<M>(model);
        }

        public M GetByOptions<M, T>(Expression<Func<T, bool>> predicate, string includeProperties = "")
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            _pIMSUnitOfWork.Save();
        }

        public M Update<M, T>(M toUpdate, int userId) where M : class where T : class
        {
            var dtoModel = mapper.Map<T>(toUpdate);
            _pIMSUnitOfWork.GetGenericRepository<T>().Update(dtoModel, userId);
            Save();
            return mapper.Map<M>(dtoModel);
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
                if (_pIMSUnitOfWork != null)
                {
                    _pIMSUnitOfWork.Dispose();
                }
            }
        }

        #endregion
    }
}
