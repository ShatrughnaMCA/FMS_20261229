using NST.Noida.ERP.FMS.Common.Enums;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers
{
    public class AddOrUpdateHelper : IAddOrUpdateHelper
    {
        public void Added(DbContext _context, object inputObject, int UserID)
        {
            Type type = inputObject.GetType();

            System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.CreatedBy.ToString());
            propertyInfo.SetValue(inputObject, UserID, null);

            propertyInfo = type.GetProperty(EnumAddOrUpdate.CreatedOn.ToString());
            propertyInfo.SetValue(inputObject, DateTime.Now, null);

            _context.Entry(inputObject).State = EntityState.Added;
            _context.Entry(inputObject).Property(EnumAddOrUpdate.ModifiedBy.ToString()).IsModified = false;
            _context.Entry(inputObject).Property(EnumAddOrUpdate.ModifiedOn.ToString()).IsModified = false;
        }

        public void Modified(DbContext _context, object inputObject, int UserID)
        {
            Type type = inputObject.GetType();

            System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.ModifiedBy.ToString());
            propertyInfo.SetValue(inputObject, UserID, null);

            propertyInfo = type.GetProperty(EnumAddOrUpdate.ModifiedOn.ToString());
            propertyInfo.SetValue(inputObject, DateTime.Now, null);

            _context.Entry(inputObject).State = EntityState.Modified;
            _context.Entry(inputObject).Property(EnumAddOrUpdate.CreatedBy.ToString()).IsModified = false;
            _context.Entry(inputObject).Property(EnumAddOrUpdate.CreatedOn.ToString()).IsModified = false;
        }

        public void ModifiedLMS(DbContext _context, object inputObject)
        {
            Type type = inputObject.GetType();

            System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.LastPaymentDate.ToString());
            propertyInfo.SetValue(inputObject, null, null);
            
                
                propertyInfo = type.GetProperty(EnumAddOrUpdate.LastPaymentDate.ToString());
            propertyInfo.SetValue(inputObject, DateTime.Now, null);
            _context.Entry(inputObject).State = EntityState.Modified;
        }

        public void Deleted(DbContext _context, object inputObject)
        {
            Type type = inputObject.GetType();

            _context.Entry(inputObject).State = EntityState.Deleted;
        }

        public void AddChallan(DbContext _context, object inputObject, int UserID)
        {
            Type type = inputObject.GetType();

            System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.Created_By.ToString());
            propertyInfo.SetValue(inputObject, UserID, null);

            propertyInfo = type.GetProperty(EnumAddOrUpdate.Created_Date.ToString());
            propertyInfo.SetValue(inputObject, DateTime.Now, null);

            _context.Entry(inputObject).State = EntityState.Added;
            _context.Entry(inputObject).Property(EnumAddOrUpdate.Modified_By.ToString()).IsModified = false;
            _context.Entry(inputObject).Property(EnumAddOrUpdate.Modified_Date.ToString()).IsModified = false;
        }

        public void AddChallanRange<T>(DbContext _context, IEnumerable<T> challanRange, int userId) where T : class
        {
            Type type = challanRange.GetType();
            System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.Created_By.ToString());
            propertyInfo.SetValue(challanRange, userId, null);

            propertyInfo = type.GetProperty(EnumAddOrUpdate.Created_Date.ToString());
            propertyInfo.SetValue(challanRange, DateTime.Now, null);

            _context.Entry(challanRange).State = EntityState.Added;
            _context.Entry(challanRange).Property(EnumAddOrUpdate.Modified_By.ToString()).IsModified = false;
            _context.Entry(challanRange).Property(EnumAddOrUpdate.Modified_Date.ToString()).IsModified = false;
        }
    }
}
