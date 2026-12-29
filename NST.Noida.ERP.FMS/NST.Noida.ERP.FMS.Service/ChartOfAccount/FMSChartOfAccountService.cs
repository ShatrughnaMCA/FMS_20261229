using AutoMapper;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSChartOfAccountService : FMSService,IFMSChartOfAccountService
    {
        public usp_mapLedger_Result Callusp_mapLedger(object[] parameters)
        {
            string spQuery = "[FMS].[usp_mapLedger] {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}";
            return _fMSUnitOfWork.usp_mapLedger_ResultRepository.ExecuteQuerySingle(spQuery, parameters);
        }

        public List<ChartOfAccountGridVM> CallUSP_COADetails(object[] parameters)
        {
            string spQuery = "[FMS].[USP_COADetails] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USP_COADetails_ResultRepository.ExecuteQuery(spQuery, parameters).ToList();
            return mapper.Map<List<ChartOfAccountGridVM>>(data);
        }
    }
}
