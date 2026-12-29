using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Budget;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Repository.Implementations.NoidaPIMSImplementations
{
    public class PIMSUnitOfWork : UnitOfWork
    {
        public PIMSUnitOfWork() : base(new NoidaMigrationUatEntities())
        {

        }

        public IFMSRepository<UmUserDepartmentTran> PIMSUserDepartmentRepository
        {
            get { return GetGenericRepository<UmUserDepartmentTran>(); }
        }

        public IFMSRepository<UmUserMaster> PIMSUserMasterRepository
        {
            get { return GetGenericRepository<UmUserMaster>(); }
        }

        public IFMSRepository<UmRoleAppTran> PIMSRoleAppTranRepository
        {
            get { return GetGenericRepository<UmRoleAppTran>(); }
        }

        public IFMSRepository<UmUserMasterRole> PIMSUserMasterRoleTranRepository
        {
            get { return GetGenericRepository<UmUserMasterRole>(); }
        }
        public IFMSRepository<UmRoleMasterTran> PIMSUmRoleMasterTranTranRepository
        {
            get { return GetGenericRepository<UmRoleMasterTran>(); }
        }
        public IFMSRepository<PropertyDuesVM> Sp_DuesCalculationHistory_Repository
        {
            get { return GetGenericRepository<PropertyDuesVM>(); }
        }
        public IFMSRepository<PropertyDuesVM> Sp_LeaseRentDuesCalculationTillDate_Repository
        {
            get { return GetGenericRepository<PropertyDuesVM>(); }
        }
    }
}
