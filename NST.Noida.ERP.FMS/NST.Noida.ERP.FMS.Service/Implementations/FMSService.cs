using AutoMapper;
using NST.Noida.ERP.FMS.Service.Contracts;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using Unity.Attributes;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaPIMSImplementations;

namespace NST.Noida.ERP.FMS.Service.Implementations
{
    public class FMSService : IFMSService, IDisposable
    {
        private IPIMSService _IPIMSService;
        protected FMSUnitOfWork _fMSUnitOfWork;
        protected PIMSUnitOfWork _pIMSUnitOfWork;

        [Dependency]
        public IMapper mapper { get; set; }
        public FMSService()
        {
            _fMSUnitOfWork = new FMSUnitOfWork();
            _pIMSUnitOfWork = new PIMSUnitOfWork();
        }
        public M Add<M, T>(M toAdd, int userId) where M : class where T : class
        {
            var dtoModel = mapper.Map<T>(toAdd);
            _fMSUnitOfWork.GetGenericRepository<T>().Add(dtoModel, userId);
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
            var model = _fMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, orderBy, includeProperties);
            return mapper.Map<List<M>>(model.ToList());
        }

        public IQueryable<M> GetAllAsIQueryable<M, T>(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
            where M : class
            where T : class
        {
            var model = _fMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, orderBy, includeProperties);
           
            return mapper.ProjectTo<M>(model);
        }

        public IQueryable<M> GetKendoGrid<M, T>(Expression<Func<T, bool>> filter = null, string includeProperties = "") where M : class where T : class
        {
            var model = _fMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, null, includeProperties);
            return mapper.ProjectTo<M>(model);
        }

        public M GetById<M, T>(int id) where M : class where T : class
        {
            var model = _fMSUnitOfWork.GetGenericRepository<T>().GetById(id);
            return mapper.Map<M>(model);
        }

        public M GetByOptions<M, T>(Expression<Func<T, bool>> predicate, string includeProperties = "") where M : class where T : class
        {
            var model = _fMSUnitOfWork.GetGenericRepository<T>().GetByOptions(predicate, includeProperties);
            return mapper.Map<M>(model);
        }

        public void Save()
        {
            _fMSUnitOfWork.Save();
        }

        public M Update<M, T>(M toUpdate, int userId) where M : class where T : class
        {
            var dtoModel = mapper.Map<T>(toUpdate);
            _fMSUnitOfWork.GetGenericRepository<T>().Update(dtoModel, userId);
            return mapper.Map<M>(dtoModel);
        }

        public List<M> GetAllPIMS<M, T>(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "") where M : class where T : class
        {
            var model = _pIMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, orderBy, includeProperties);
            return mapper.Map<List<M>>(model.ToList());
        }

        public IQueryable<M> GetKendoGridPIMS<M, T>(Expression<Func<T, bool>> filter = null, string includeProperties = "") where M : class where T : class
        {
            var model = _pIMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, null, includeProperties);
            return mapper.ProjectTo<M>(model);
        }

        public IQueryable<T> GetData<T>(Expression<Func<T, bool>> filter = null, string includeProperties = "")  where T : class
        {
            var model = _pIMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, null, includeProperties);
            return model.AsQueryable();
        }
        public IQueryable<T> GetDataFMS<T>(Expression<Func<T, bool>> filter = null, string includeProperties = "") where T : class
        {
            var model = _fMSUnitOfWork.GetGenericRepository<T>().GetAll(filter, null, includeProperties);
            return model.AsQueryable();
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
                if (_fMSUnitOfWork != null)
                {
                    _fMSUnitOfWork.Dispose();
                }
            }
        }       

        #endregion
    }
}
