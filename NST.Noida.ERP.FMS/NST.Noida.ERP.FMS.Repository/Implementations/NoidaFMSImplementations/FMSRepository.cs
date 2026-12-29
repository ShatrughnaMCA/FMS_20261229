using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations
{
    public class FMSRepository<T> : IFMSRepository<T> where T : class
    {
        protected IAddOrUpdateHelper _addOrUpdateHelper;
        protected DbContext _context { get; set; }
        public FMSRepository(DbContext context)
        {
            _context = context;
            _addOrUpdateHelper = new AddOrUpdateHelper();
        }

        public virtual IQueryable<T> GetAll(Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "")
        {
            IQueryable<T> query = _context.Set<T>();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return orderBy(query).AsQueryable();
            }

            return query.AsQueryable<T>();
        }

        public virtual T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        public virtual T GetByOptions(Expression<Func<T, bool>> predicate, string includeProperties = "")
        {
            IQueryable<T> query = _context.Set<T>();
            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }
            return query.Where(predicate).FirstOrDefault();
        }

        public virtual void Add(T toAdd, int userId)
        {
            _addOrUpdateHelper.Added(_context, toAdd, userId);
        }

        public virtual void AddChallan(T challan, int userId)
        {
            _addOrUpdateHelper.AddChallan(_context, challan, userId);
        }

        public void AddChallanRange(IEnumerable<T> challanRange, int userId)
        {
            _addOrUpdateHelper.AddChallanRange(_context, challanRange, userId);
        }

        public virtual void Update(T toUpdate, int userId)
        {
            _addOrUpdateHelper.Modified(_context, toUpdate, userId);
        }

        public virtual void Delete(int id)
        {
            T entity = GetById(id);
            _context.Set<T>().Remove(entity);
        }

        public virtual void Remove(IQueryable<T> entity)
        {
            _context.Set<T>().RemoveRange(entity);
        }

        // Stored Procuders
        public IQueryable<T> ExecuteQuery(string spQuery, object[] parameters)
        {
            return _context.Database.SqlQuery<T>(spQuery, parameters).AsQueryable();
        }

        public T ExecuteQuerySingle(string spQuery, object[] parameters)
        {
            return _context.Database.SqlQuery<T>(spQuery, parameters).FirstOrDefault();
        }

        public int ExecuteCommand(string spQuery, object[] parameters)
        {
            return _context.Database.SqlQuery<int>(spQuery, parameters).FirstOrDefault();
        }
        
        
    }
}
