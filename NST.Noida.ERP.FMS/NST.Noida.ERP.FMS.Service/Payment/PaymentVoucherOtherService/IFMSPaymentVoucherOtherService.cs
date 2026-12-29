using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSPaymentVoucherOtherService : IFMSService
    {
        PaymentVoucherOtherVM CreatePaymentVoucherOther(PaymentVoucherOtherVM paymentVoucherOtherVM, int userId);
        PaymentVoucherOtherVM GetPaymentVoucherOther(int VoucherCode);
        List<PaymentVoucherOtherMasterVM> GetAllPaymentVoucherOtherNum();
    }
}
