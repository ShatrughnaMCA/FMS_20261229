using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System.Collections.Generic;
using System.Linq;

//using NST.Noida.ERP.FMS.ViewModel.Payment;

namespace NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherVendorRepository
{
    public interface IFMSPaymentVoucherVendorRepository : IFMSRepository<PaymentVoucherVendorMaster>
    {
        void CreatePaymentVoucherVendor(PaymentVoucherVendorMaster paymentVoucherVendor, int userId, int departmentid);
        IQueryable<ExpenseVoucherMaster> GetPaymentDetail(int VendorCode);
        IQueryable<dynamic> GetPaymentVoucherVendorDetails(int ExpenseVoucherNumber);
        //IQueryable<Contractor> GetAllVendorInExpenseVoucher1();
        DataSourceResult GetContractorDetails(DataSourceRequest request);
        void SaveChequeIssueRTGSDispatch(ChequeIssueRTGSDispatch chequeIssueRTGSDispatch, int userId);
        void SavePaymentVendorVoucherMaster(PaymentVoucherVendorMaster paymentVoucherVendorMaster, int userId);
        IQueryable<PartyMaster> GetAllVendorInExpenseVoucher();
        IQueryable<PartyMaster> GetPartyDetailsByPartyId(int? partyId);

        void SavePaymentVoucherData(PaymentVoucherVendorMaster paymentVoucherVendor, int departmentid);
    }
}
