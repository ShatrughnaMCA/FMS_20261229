using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.API.Repository
{
    public interface IChallanRepository
    {
        ChallanViewModel GetChallanByChallanId(string challanId, string bankId, decimal? Amount);
        ReceiptIncomeVM AddReceiptVoucher(ReceiptIncomeVM receiptDetails);
        ReceiptIncomeVM CreateJalPaymentReceiptVoucher(ReceiptIncomeVM receiptDetails);
        FinancialYearVM GetFYData();
        ActionResponseVM ValidateBank(string challanId, string bankId);
        ActionResponseVM DepositeDemandDraft(ReceiptIncomeVM receiptDetails);
        ActionResponseVM ValidateDemandDraft(ReceiptIncomeVM receiptDetails);
        ActionResponseVM ClearDemandDraft(ReceiptIncomeVM receiptDetails);
        PaymentModeVM GetPaymentModeDetails(string userId, string paymentReceiveType);
        List<string> GetPaymentModeList(string user);
        ActionResponseVM ValidatePaymentMode(int? PaymentMode, string challanNo);
        ChallanViewModel CreateChallan(ChallanViewModel challanModel);
        ChallanViewModel GetChallanTemplate(string challanNo);
        ChallanViewModel CreateJalChallan(ChallanViewModel challanModel);
        List<ApiBankViewModel> GetBankListForChallan(ApiBankViewModel model);
        List<ReceiptChallanVM> GetPaidChallanInfoByRegistrationId(ReceiptChallanVM model);
        List<ReceiptChallanVM> GetChallanReceiptByChallanId(ReceiptChallanVM model);
        string GetGeneratedChallanByChallanId(ReceiptChallanVM model);
        ApiResponseVM CreateAuthorityChallan(ChallanViewModel challanVM);
        List<ApiChallanReceiptModel> GetDivisionalChallanReceipt(ApiChallanReceiptModel model);
        ActionResponseVM ValidateChallanReceiptBank(ReceiptIncomeVM receiptDetails);
        ReceiptIncomeVM SaveChallanReceiptDetail(ReceiptIncomeVM receiptDetails);
        ActionResponseVM SaveDemandDraftChallanDetail(ReceiptIncomeVM receiptDetails);
        List<string> GetDDAndChequePaymentModeList(string user);
        ApiResponseVM GetChallanValidityStatus(ApiResponseVM model);
    }
}
