using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.FMS.ViewModel;

namespace NST.Noida.ERP.FMS.API.Repository
{
    public interface ICommonApiRepository
    {
        List<ApiBankViewModel> GetBankDropDownList(ApiBankViewModel model);
        List<ApiReceiptMasterModel> GetReceiptMasterDropDownList(ApiReceiptMasterModel model);
        List<ApiReceiptHeadModel> GetReceiptHeadDropDownList(ApiReceiptHeadModel model);
    }
}
