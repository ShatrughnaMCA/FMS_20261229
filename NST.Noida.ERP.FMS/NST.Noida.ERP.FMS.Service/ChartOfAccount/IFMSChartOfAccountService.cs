using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSChartOfAccountService: IFMSService
    {
        usp_mapLedger_Result Callusp_mapLedger(object[] parameters);
        List<ChartOfAccountGridVM> CallUSP_COADetails(object[] parameters);
    }
}
