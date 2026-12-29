using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.FMS.ViewModel;

namespace NST.Noida.ERP.FMS.API.Repository
{
    public interface IPaymentApiRepository
    {
        RTGSPaymentApiModel GetRTGSPartyPayment(RTGSPaymentApiModel model);
        RTGSPaymentApiModel UpdatePartyPaymentUTRNo(RTGSPaymentApiModel model);
        RTGSPaymentApiModel GetDemandDraftPartyPayment(RTGSPaymentApiModel model);
    }
}
