using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.ViewModel;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSCashVoucherService
    {
        DataSourceResult GetCashVoucherDetailAsDataSource(DataSourceRequest request, CashVoucherViewModel vouchers);
        CashVoucherMasterVM SaveCashVoucherDetail(CashVoucherMasterVM voucher);
        DataSourceResult GetCashPaymentDetailAsDataSource(DataSourceRequest request, CashVoucherViewModel vouchers);
        CashVoucherViewModel UpdateCashPaymentAndBalance(CashVoucherViewModel voucher);
    }
}
