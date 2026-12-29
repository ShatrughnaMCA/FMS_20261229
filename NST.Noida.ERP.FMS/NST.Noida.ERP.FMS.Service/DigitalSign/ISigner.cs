using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service.DigitalSign
{
    public interface ISigner : IFMSService
    {
        SignatureVM SignatureDetails(int Approver, string id, string YearId);
    }
}
