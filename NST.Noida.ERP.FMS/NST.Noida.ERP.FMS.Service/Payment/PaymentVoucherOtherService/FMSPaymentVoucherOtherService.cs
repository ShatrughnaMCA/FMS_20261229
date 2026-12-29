using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;
using System.Linq;
using static NST.Noida.ERP.FMS.ViewModel.DNSModuleNames;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSPaymentVoucherOtherService : FMSService, IFMSPaymentVoucherOtherService
    {
        private IFMSSetupService _fmsSetupService;
        public FMSPaymentVoucherOtherService(IFMSSetupService fMSSetupService)
        {
            _fmsSetupService = fMSSetupService;
        }

        public PaymentVoucherOtherVM CreatePaymentVoucherOther(PaymentVoucherOtherVM paymentVoucherOtherVM, int userId)
        {
            #region Get Voucher Number By Module
            //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.PaymentCode);
            //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            //{
            //    paymentVoucherOtherVM.PaymentVoucherOtherMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
            //    documentNumberingScheme.DocCurrNo++;
            //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
            //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
            //}

            var _NumenclatureInfo = _fmsSetupService.GetNamingConventionCodeByModuleName(ERPDocument.PAYMENT_VOUCHER);
            if (_NumenclatureInfo != null && !string.IsNullOrEmpty(_NumenclatureInfo.DocumentNo))
            {
                paymentVoucherOtherVM.PaymentVoucherOtherMasterVM.VoucherNumber = _NumenclatureInfo.DocumentNo;
            }
            #endregion

            var paymentVoucherOtherMaster = mapper.Map<PaymentVoucherOtherMaster>(paymentVoucherOtherVM.PaymentVoucherOtherMasterVM);
            // expenseMaster.ExpenseVoucherDetails = _mapper.Map<List<ExpenseVoucherDetail>>(expenseVoucherVM.ExpenseVou


            paymentVoucherOtherMaster.PaymentVoucherOtherDetails = mapper.Map<List<PaymentVoucherOtherDetail>>(paymentVoucherOtherVM.PaymentVoucherOtherDetailsVM);
            _fMSUnitOfWork.PaymentVoucherOtherRepository.CreatePaymentVoucherOther(paymentVoucherOtherMaster);
            _fMSUnitOfWork.Save();

            paymentVoucherOtherVM.PaymentVoucherOtherMasterVM = mapper.Map<PaymentVoucherOtherMasterVM>(paymentVoucherOtherMaster);
            paymentVoucherOtherVM.PaymentVoucherOtherDetailsVM = mapper.Map<List<PaymentVoucherOtherDetailsVM>>(paymentVoucherOtherMaster.PaymentVoucherOtherDetails);

            return paymentVoucherOtherVM;
        }
        public PaymentVoucherOtherVM GetPaymentVoucherOther(int VoucherCode)
        {
            var paymentVoucherOtherVM = new PaymentVoucherOtherVM();
            var paymentVoucherOther = _fMSUnitOfWork.PaymentVoucherOtherRepository.GetByOptions(x => x.VoucherCode == VoucherCode, "PaymentVoucherOtherDetails");
            if (paymentVoucherOther != null)
            {
                paymentVoucherOtherVM.PaymentVoucherOtherMasterVM = mapper.Map<PaymentVoucherOtherMasterVM>(paymentVoucherOther);
                var data = _fMSUnitOfWork.PaymentVoucherOtherRepository.GetPaymentVoucherOtherDetail(paymentVoucherOther.PaymentVoucherOtherDetails.ToList());
                paymentVoucherOtherVM.PaymentVoucherOtherDetailsVM = mapper.Map<List<PaymentVoucherOtherDetailsVM>>(data);
            }
            return paymentVoucherOtherVM;
        }

        public List<PaymentVoucherOtherMasterVM> GetAllPaymentVoucherOtherNum()
        {
            return mapper.Map<List<PaymentVoucherOtherMasterVM>>(_fMSUnitOfWork.PaymentVoucherOtherRepository.GetAll(x => x.IsActive == true, y => y.OrderByDescending(z => z.VoucherCode)));
        }

    }
}
