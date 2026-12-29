using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaPIMSImplementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Repository.Helpers
{
    public static class FactoryUnitOfWork
    {
        public static UnitOfWork Build(UnitOfWorkTypes unitOfWorkTypes)
        {
            switch (unitOfWorkTypes)
            {
                case UnitOfWorkTypes.FMS:
                    return new FMSUnitOfWork();
                case UnitOfWorkTypes.PIMS:
                    return new PIMSUnitOfWork();
                default:
                    return new FMSUnitOfWork();
            }
        }
    }
}
