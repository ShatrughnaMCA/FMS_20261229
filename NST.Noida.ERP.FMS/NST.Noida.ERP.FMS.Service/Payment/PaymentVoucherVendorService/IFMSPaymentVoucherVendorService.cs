using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;
using System.Linq;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSPaymentVoucherVendorService
    {
        PaymentVoucherVendorSaveVM CreatePaymentVoucherVendor(PaymentVoucherVendorSaveVM paymentVoucherVendorVM, int userId);

        List<PaymentVoucherVendorDetailsVM> GetPaymentDetail(int VendorCode);

        PaymentVoucherVendorGetVM GetPaymentVoucherVendor();

        //List<ContractorVM> GetAllVendor();

        PaymentVoucherVendorMasterVM GetPaymentVoucherVendorDetails(int ExpenseVoucherNumber);

        List<PaymentVoucherVendorMasterVM> GetPaymentVoucherVendorDetail(int ExpenseVoucherNumber);

        DataSourceResult GetContractorDetails(DataSourceRequest request);

        List<PaymentVoucherVendorMasterVM> GetPaymentDetailsByBank(BankWiseRTGSVM bankWiseRTGSVM);

        ActionResponseVM GenerateLockIdForVouchers(List<PaymentVoucherVendorMasterVM> paymentVoucherVendorMasterLst, int userId);

        DataSourceResult GetChequeIssueRTGSDispatch(DataSourceRequest request);
        DataSourceResult GetRTGSChequeDispatchAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model);

        BankWiseRTGSVM GetChequeIssueRTGSDispatchByID(int Id);

        ActionResponseVM UpdateChequeIssueRTGSDispatch(BankWiseRTGSVM bankWiseRTGSVM, int userId);

        List<BankWiseRTGSVM> GetAllLockIds();

        ActionResponseVM UpdateChequePaymentVouchers(BankWiseRTGSVM bankWiseRTGSVM, int userId);

        bool UpdateChequeRTGSDispatchData(List<PaymentVoucherVendorMasterVM> PaymentVoucherVendorMastersVM, int userId);
        DataSourceResult GetDropDownLockIdListAsDataSource(DataSourceRequest request, DropDownVM ddvm);
        DataSourceResult GetPaymentVoucherMasterAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher);
        DataSourceResult GetPaymentVoucherDetailsAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher);
        DataSourceResult GetExpenseVoucherDetailByPaymentVoucherAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher);
        DataSourceResult GetVoucherDeductionDetailByExpenseVoucherAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher);
        DataSourceResult GetDropDownPaymentVoucherListAsDataSource(DataSourceRequest request, DropDownVM ddvm);
        DataSourceResult GetPaidVoucherReportListByIdAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        DataSourceResult GetPartyChequeDispatchAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model);
        ChequeDispatchViewModel GetPartyChequeDetailById(ChequeDispatchViewModel model);
        DataSourceResult GetExpenseVoucherList(DataSourceRequest request);
        List<PaymentVoucherVendorDetailsVM> GetPaymentDetailByExpId(int? expId);
        ExpensePartyMasterVM GetPartyDetailsByPartyId(int? partyId);
        ChequeDispatchViewModel GetDispatchedChequeDataById(ChequeDispatchViewModel cheque);
        DataSourceResult GetPartyDetailForPaymentAsDataSource(DataSourceRequest request, PartyMasterVM party);
        DataSourceResult GetBanksBranchListAsDataSource(DataSourceRequest request, BranchMasterVM model);
        DataSourceResult GetBankListAsDataSource(DataSourceRequest request, BankMasterVM model);
        PaymentVoucherViewModel SavePaymentVoucherData(PaymentVoucherViewModel model);
        DataSourceResult GetPaymentDispatchDataAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model);
        PaymentVoucherViewModel GetPaymentDispatchMasterDetail(PaymentVoucherViewModel model);
        PaymentVoucherViewModel GetExpVoucherListForPaymentByType(PaymentVoucherViewModel model);
        PaymentVoucherViewModel GetPaidPaymentVoucherDetails(PaymentVoucherViewModel model);
        PaymentVoucherViewModel SavePaymentDispatchVouchers(PaymentVoucherViewModel model);
        PaymentVoucherViewModel GetPaymentVouchersForDispatch(PaymentVoucherViewModel model);
        DataSourceResult GetExpenseDetailByWorkCodeAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        PaymentVoucherVendorMasterVM Cancel_RegenerateCheque(PaymentVoucherVendorMasterVM model);
        DataSourceResult GetPartyDetailForPaymentHistoryAsDataSource(DataSourceRequest request, PartyMasterVM party);
        DataSourceResult GetExpenseVoucherHistoryAsDataSource(DataSourceRequest request, PaymentVoucherViewModel model);
        DataSourceResult GetChequeListByTypeAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model);
        DataSourceResult GetChangeRequestTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel model);
        ChequeDispatchViewModel SaveChequeCancellationInfo(ChequeDispatchViewModel model);
        ChangeRequestViewModel SaveChangeRequest(ChangeRequestViewModel model);
        DataSourceResult GetLockedVoucherListAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        DataSourceResult GetPaymentVoucherListForRTGSLockAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        DataSourceResult GetPaymentVoucherListByLockIdAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        ActionResponseVM UpdateLockedPaymentVouchers(List<VoucherMasterViewModel> vouchers);
        DataSourceResult GetPaymentVoucherListAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        ActionResponseVM UpdatePaymentVoucherMasterDetail(List<VoucherMasterViewModel> vouchers);
        DataSourceResult GetContractBondsAsDataSource(DataSourceRequest request, ContractBondViewModel model);
        ContractBondViewModel SaveContractBond(ContractBondViewModel model);
        DataSourceResult GetPaymentReportForCAAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetPaymentVoucherByTypeAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        List<PaymentVoucherVendorDetailsVM> GetPaymentDetailByParty(PaymentVoucherVendorMasterVM pvvm);
        int UpdateContractBondDetail(List<ContractBondViewModel> bondlist);
        ActionResponseVM SaveCancellationDetail(List<VoucherMasterViewModel> vouchers);
        ActionResponseVM SaveExpenseVoucherDeduction(List<DeductionViewModel> deductions);
        DataSourceResult GetRTGSLockIdListAsDataSource(DataSourceRequest request, RTGSPaymentViewModel model);
        DataSourceResult GetRTGSPaymentVoucherAsDataSource(DataSourceRequest request, PaymentVoucherMasterVM model);
        RTGSPaymentViewModel SaveRTGSChequeDetail(RTGSPaymentViewModel model);
        ActionResponseVM SaveRTGSPaymentTransactionReferenceNo(List<PaymentVoucherMasterVM> list);
        DataSourceResult GetPaymentVouchersForRTGSLock(DataSourceRequest request, PaymentVoucherMasterVM model);
        ActionResponseVM LockRTGSPaymentVouchersList(List<PaymentVoucherMasterVM> list);
        ChequeDispatchViewModel SavePartyChequeStatus(ChequeDispatchViewModel model);
        ResponseViewModel SaveLockedPyVoucherList(List<PaymentVoucherMasterVM> list);
        ResponseViewModel SaveRTGSChequeStatusInfo(RTGSPaymentViewModel model);
    }
}
