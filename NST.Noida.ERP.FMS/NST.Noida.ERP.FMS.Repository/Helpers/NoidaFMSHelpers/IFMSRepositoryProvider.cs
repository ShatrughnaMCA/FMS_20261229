using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System;
using System.Data.Entity;

namespace NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers
{
    public interface IFMSRepositoryProvider
    {
        DbContext DbContext { get; set; }

        IFMSRepository<T> GetGenericRepository<T>() where T : class;

        T GetCustomRepository<T>(Func<DbContext, object> factory = null) where T : class;
    }
}

