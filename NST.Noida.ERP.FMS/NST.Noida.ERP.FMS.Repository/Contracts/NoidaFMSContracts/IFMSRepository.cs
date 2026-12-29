using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;

namespace NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts
{
    public interface IFMSRepository<T> where T : class
    {
        IQueryable<T> GetAll(Expression<Func<T, bool>> filter = null,
                       Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
                       string includeProperties = "");

        T GetById(int id);

        T GetByOptions(Expression<Func<T, bool>> predicate, string includeProperties = "");

        void Add(T toAdd, int userId);

        void AddChallan(T challan, int userId);

        void AddChallanRange(IEnumerable<T> challanRange, int userId);

        void Update(T toUpdate, int userId);

        void Delete(int id);

        void Remove(IQueryable<T> entity);

        // Stored Procuders
        IQueryable<T> ExecuteQuery(string spQuery, object[] parameters);
        T ExecuteQuerySingle(string spQuery, object[] parameters);
        int ExecuteCommand(string spQuery, object[] parameters);
    }
}
