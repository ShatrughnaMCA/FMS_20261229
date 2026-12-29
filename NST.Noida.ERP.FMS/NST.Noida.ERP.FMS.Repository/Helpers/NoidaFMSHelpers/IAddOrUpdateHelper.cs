using System.Collections.Generic;
using System.Data.Entity;

namespace NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers
{
    public interface IAddOrUpdateHelper
    {
        void Added(DbContext _context, object inputObject, int UserID);
        void AddChallan(DbContext _context, object inputObject, int UserID);
        //void AddChallanRange(DbContext _context, object inputObject, int UserID);
        void Modified(DbContext _context, object inputObject, int UserID);
        void Deleted(DbContext _context, object inputObject);
        void ModifiedLMS(DbContext _context, object inputObject);
        void AddChallanRange<T>(DbContext context, IEnumerable<T> challanRange, int userId) where T : class;
    }
}