using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System.Collections.Generic;
//using NST.Noida.ERP.FMS.ViewModel.Payment;
namespace NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherOtherRepository
{
    public interface IFMSPaymentVoucherOtherRepository : IFMSRepository<PaymentVoucherOtherMaster>
    {
        void CreatePaymentVoucherOther(PaymentVoucherOtherMaster paymentVoucherOtherMaster);
        List<dynamic> GetPaymentVoucherOtherDetail(List<PaymentVoucherOtherDetail> paymentvoucherotherDetailVM);
    }
}
