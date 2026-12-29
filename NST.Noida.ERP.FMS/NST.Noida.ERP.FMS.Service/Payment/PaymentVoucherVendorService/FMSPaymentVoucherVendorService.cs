using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using static NST.Noida.ERP.FMS.ViewModel.DNSModuleNames;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSPaymentVoucherVendorService : FMSService, IFMSPaymentVoucherVendorService
    {
        CultureInfo cultures = new CultureInfo("en-US");
        private IFMSSetupService _fmsSetupService;
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSPaymentVoucherVendorService(IFMSSetupService fMSSetupService)
        {
            _fmsSetupService = fMSSetupService;
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }

        private NomenclatureViewModel GetDocumentNoByModuleName(string moduleName)
        {
            var _document = new NomenclatureViewModel();
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);           
            if (!string.IsNullOrEmpty(moduleName))
            {
                var data = _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().FirstOrDefault(d => d.ModuleName == moduleName);
                //_document = MapperService.AutoMapperGenericsHelper<DocumentNomenclature, DocumentNomenclatureVM>.ConvertToSingleViewEntity(data);
                _document = mapper.Map<NomenclatureInfo, NomenclatureViewModel>(data);
                if (_document != null)
                {
                    if ((_document.CurrentNo) == _document.EndingNo)
                    {
                        _document.Message = "Not Available";
                        return _document;
                    }

                    if (_document != null)
                    {
                        var _documentNo = string.Empty;
                        if (!string.IsNullOrEmpty(data.Prefix))
                        {
                            _documentNo = data.Prefix;
                        }
                        var currentNo = data.CurrentNo.ToString();
                        if (!data.IsNumeric)
                        {
                            if (data.CharacterFill != null)
                            {
                                currentNo = currentNo.PadLeft(data.BodyLength, Convert.ToChar(data.CharacterFill));
                            }
                        }
                        _documentNo += currentNo;
                        if (!string.IsNullOrEmpty(data.Suffix))
                        {
                            _documentNo += data.Suffix;
                        }
                        _document.DocumentNo = _documentNo;
                        _document.Message = "SUCCESS";

                        data.CurrentNo++;
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                    else
                    {
                        _document.Message = "Not Exist"; // no data found
                    }
                }
            }
            else
            {
                _document.DocumentNo = "Invalid Module Name";
            }
            return _document;
        }

        public PaymentVoucherVendorSaveVM CreatePaymentVoucherVendor(PaymentVoucherVendorSaveVM paymentVoucherVendorVM, int userId)
        {
            #region Get Voucher Number By Module
            //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.PaymentCode);
            //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            //{
            //    paymentVoucherVendorVM.PaymentVoucherVendorMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
            //    documentNumberingScheme.DocCurrNo++;
            //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
            //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
            //}
            //_fmsSetupService.GetNamingConventionCodeByModuleName(ERPDocument.EXPENSE_VOUCHER);

            var _NumenclatureInfo = _fmsSetupService.GetNamingConventionCodeByModuleName(ERPDocument.PAYMENT_VOUCHER);
            if (_NumenclatureInfo != null && !string.IsNullOrEmpty(_NumenclatureInfo.DocumentNo))
            {
                paymentVoucherVendorVM.PaymentVoucherVendorMasterVM.VoucherNumber = _NumenclatureInfo.DocumentNo;
            }
            #endregion

            var paymentVoucherVendorMaster = mapper.Map<PaymentVoucherVendorMaster>(paymentVoucherVendorVM.PaymentVoucherVendorMasterVM);
            paymentVoucherVendorMaster.PaymentVoucherVendorDetails = mapper.Map<List<PaymentVoucherVendorDetail>>(paymentVoucherVendorVM.PaymentVoucherVendorDetailsVM);

            var departmentID = paymentVoucherVendorVM.PaymentVoucherVendorDetailsVM.FirstOrDefault().DepartmentID;
            _fMSUnitOfWork.PaymentVoucherVendorRepository.CreatePaymentVoucherVendor(paymentVoucherVendorMaster, userId, (int)departmentID);
            try
            {
                _fMSUnitOfWork.Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }


            paymentVoucherVendorVM.PaymentVoucherVendorMasterVM = mapper.Map<PaymentVoucherVendorMasterVM>(paymentVoucherVendorMaster);
            paymentVoucherVendorVM.PaymentVoucherVendorDetailsVM = mapper.Map<List<PaymentVoucherVendorDetailsVM>>(paymentVoucherVendorMaster.PaymentVoucherVendorDetails);

            if(paymentVoucherVendorMaster.VoucherNumber != null)
            {
                var _totalAmount = paymentVoucherVendorMaster.PaymentVoucherVendorDetails.Sum(x=>x.AmountPaid);
                SavePaymentVoucherPartyDetail(paymentVoucherVendorMaster);
            }

            return paymentVoucherVendorVM;
        }

        private void SavePaymentVoucherPartyDetail(PaymentVoucherVendorMaster paymentVoucherVendorMaster)
        {
            var _totalAmount = paymentVoucherVendorMaster.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid);
            var _party = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(x => x.PartyId == paymentVoucherVendorMaster.VendorCode);
            var _paidParty = new PaymentVoucherPartyDetail {
                VoucherCode = paymentVoucherVendorMaster.VoucherCode,
                VoucherNumber = paymentVoucherVendorMaster.VoucherNumber,
                VoucherDate = paymentVoucherVendorMaster.VoucherDate,
                PartyId = paymentVoucherVendorMaster.VendorCode,
                PartyCode = _party.PartyCode,
                PartyName = _party.PartyName,
                PartyAddress = _party.PartyAddress,
                MobileNo = _party.MobileNo,
                Email = _party.EmailId,
                PAN = _party.PanNo,
                GSTNo = _party.GSTNo,
                BankName = _party.BankName,
                BranchAddress = _party.BranchName,
                IFSC = _party.IFSCode,
                AccountNo = _party.PartyAcno,
                IsActive = true,
                CreatedDate = DateTime.Now,
                CreatedBy = _LoginUser.UserID
            };
            _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherPartyDetail>().Add(_paidParty);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();
        }

        public List<PaymentVoucherVendorDetailsVM> GetPaymentDetail(int VendorCode)// int VendorCode
        {
            var payemnt = _fMSUnitOfWork.PaymentVoucherVendorDetailsRepository.GetAll().ToList();
            var expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherGet(VendorCode));
            var voucherCodeDup = expenseVoucherVM.Where(x => x.ReferenceVoucherCode != null).Select(x => x.ReferenceVoucherCode).ToList();
            var result = (from p in expenseVoucherVM
                          join q in expenseVoucherVM on p.VoucherCode equals q.ReferenceVoucherCode into sd
                          from s in sd.DefaultIfEmpty()
                          select new PaymentVoucherVendorDetailsVM
                          {
                              AmountPaid = payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode) != null ? payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(x => x.AmountPaid) : 0,
                              VoucherCode = p.VoucherCode,
                              DepartmentID = p.DepartmentId,
                              VoucherNumber = p.VoucherNumber,
                              VoucherDate = p.VoucherDate,
                              IsPay = null,
                              Amount = p.NetPayable,
                              Desciprtion = p.Description,
                              IsActive = p.IsActive,
                              PayStatus = payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode) != null ? ((p.NetPayable == payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(x => x.AmountPaid)) ? 1 : 0) : 0,
                              PayStatusView = payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode) != null ? (payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(x => x.AmountPaid) > 0 ? 1 : 0) : 0,
                              ExpenseVoucherCode = p.VoucherCode,
                              IsChildCreated = p.IsParentHaveChild
                          }).Where(x => x.IsChildCreated == 0).Distinct().ToList();

            foreach (var VCode in voucherCodeDup)
            {
                var itemToRemove = result.Where(r => r.VoucherCode == VCode).ToList();
                if (itemToRemove.Count() != 0)
                {
                    foreach (var item in itemToRemove)
                    {
                        result.Remove(item);
                    }
                }
            }

            var query = result.GroupBy(o => new { o.VoucherCode, o.VoucherNumber })
         .Select(o => o.FirstOrDefault()).ToList();

            return query;

        }

        //public List<PaymentVoucherVendorDetailsVM> GetPaymentDetail(int VendorCode)// int VendorCode
        //{
        //    var payemnt = _fMSUnitOfWork.PaymentVoucherVendorDetailsRepository.GetAll().Where(x => x.PaymentVoucherVendorMaster.VendorCode == VendorCode).ToList();
        //    //var expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherGet(VendorCode));
        //    //var voucherCodeDup = expenseVoucherVM.Where(x => x.ReferenceVoucherCode != null).Select(x => x.ReferenceVoucherCode).ToList();
        //    var result = (from p in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
        //                  from pd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(d => d.ExpenseVoucherCode == p.VoucherCode).DefaultIfEmpty()
        //                  where p.ContractorVendorCode == VendorCode && p.IsActive == true
        //                  select new PaymentVoucherVendorDetailsVM
        //                  {
        //                      //AmountPaid = payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode) != null ? payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(x => x.AmountPaid) : 0,
        //                      AmountPaid = pd == null ? 0 : (_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(s => s.AmountPaid)),
        //                      VoucherCode = p.VoucherCode,
        //                      DepartmentID = p.DepartmentId,
        //                      VoucherNumber = p.VoucherNumber,
        //                      VoucherDate = p.VoucherDate,
        //                      IsPay = null,
        //                      Amount = p.NetPayable,
        //                      Desciprtion = p.Description,
        //                      IsActive = p.IsActive,
        //                      //PayStatus = payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode) != null ? ((p.NetPayable == payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(x => x.AmountPaid)) ? 1 : 0) : 0,
        //                      //PayStatusView = payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode) != null ? (payemnt.Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(x => x.AmountPaid) > 0 ? 1 : 0) : 0,

        //                      PayStatus = pd != null ? (p.NetPayable == _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(s => s.AmountPaid) ? 1 : 0) : 0,
        //                      PayStatusView = pd != null ? (_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(s => s.AmountPaid) > 0 ? 1 : 0) : 0,
        //                      ExpenseVoucherCode = p.VoucherCode,
        //                      IsChildCreated = 0
        //                  }).ToList();

        //    if (result != null && result.Count > 0)
        //    {
        //        var itemToRemove = result.Where(r => r.AmountPaid == r.Amount).ToList();
        //        if (itemToRemove.Count > 0)
        //        {
        //            foreach (var item in itemToRemove)
        //            {
        //                result.Remove(item);
        //            }
        //            //result.RemoveRange(itemToRemove);
        //        }
        //    }

        //    var query = result.GroupBy(o => new { o.VoucherCode, o.VoucherNumber }).Select(o => o.FirstOrDefault()).ToList();

        //    return query;
        //}

        public PaymentVoucherVendorMasterVM GetPaymentVoucherVendorDetails(int ExpenseVoucherNumber)
        {
            var GetInvoiceDetails = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetPaymentVoucherVendorDetails(ExpenseVoucherNumber).FirstOrDefault();
            var tempData = mapper.Map<PaymentVoucherVendorMasterVM>(GetInvoiceDetails);
            return tempData;
        }

        public List<PaymentVoucherVendorMasterVM> GetPaymentVoucherVendorDetail(int ExpenseVoucherNumber)
        {
            var GetInvoiceDetails = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetPaymentVoucherVendorDetails(ExpenseVoucherNumber).ToList();
            var tempData = mapper.Map<List<PaymentVoucherVendorMasterVM>>(GetInvoiceDetails);
            return tempData;
        }

        public PaymentVoucherVendorGetVM GetPaymentVoucherVendor()
        {
            var paymentVoucherVendorGetVM = new PaymentVoucherVendorGetVM();

            #region Previous Code when vendor come from PMS

            //paymentVoucherVendorGetVM.ContractorVM = mapper.Map<List<ContractorVM>>(_fMSUnitOfWork.ContractorRepository.GetAll());
            //var contractorVM = new ContractorVM();

            var contractorVM = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetAllVendorInExpenseVoucher().ToList().Distinct();
            paymentVoucherVendorGetVM.ContractorVM = mapper.Map<List<ExpensePartyMasterVM>>(contractorVM);
            #endregion


            paymentVoucherVendorGetVM.BankNameListVM = mapper.Map<List<BankNameListVM>>(_fMSUnitOfWork.BankMasterRepository.GetAll(xc => (bool)xc.IsActive).OrderBy(x => x.bankName));
            return paymentVoucherVendorGetVM;
        }

        public DataSourceResult GetContractorDetailsTest(DataSourceRequest request)
        {
            var contractorVM = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetContractorDetails(request);
            return contractorVM;
        }

        public DataSourceResult GetContractorDetails(DataSourceRequest request)
        {
            var party = GetDataFMS<PartyMaster>();
            var coaLedgerDetails = GetDataFMS<COALedgerDetail>();
            var pexpense = GetDataFMS<ExpenseVoucherMaster>();
            var bankMaster = GetDataFMS<BankMaster>();

            var data = (from p in party
                        join exp in pexpense on p.PartyId equals exp.ContractorVendorCode
                        where p.IsActive == true
                        orderby p.PartyName
                        select new PartyMasterVM
                        {
                            BankId = p.BankId,
                            BankName = p.BankName != null ? p.BankName : string.Empty,
                            BranchName = p.BranchName != null ? p.BranchName : string.Empty,
                            BranchId = p.BranchId,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            EmailId = p.EmailId,
                            GSTNo = p.GSTNo,
                            IFSCode = p.IFSCode,
                            IsActive = p.IsActive,
                            LedgerId = p.LedgerId,
                            LedgerName = p.LedgerName,
                            MobileNo = p.MobileNo,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn,
                            PanNo = p.PanNo,
                            PartyAcno = p.PartyAcno,
                            PartyAddress = p.PartyAddress,
                            CorrespondenceAddress = p.CorrespondenceAddress,
                            PartyId = p.PartyId,
                            PartyName = p.PartyName,
                            PartyTypeId = p.PartyTypeId,
                            PhoneNo = p.PhoneNo,
                            ServiceTaxNo = p.ServiceTaxNo,
                            TinTanNo = p.TinTanNo,
                            PartyCode = p.PartyCode,
                            PartyWithCode = !string.IsNullOrEmpty(p.PartyCode) ? p.PartyName + " - " + p.PartyCode : p.PartyName
                        }).Distinct();
            return data.ToDataSourceResult(request);
        }

        //public List<ContractorVM> GetAllVendor()
        //{
        //    var vendorVM = new List<ContractorVM>();
        //    vendorVM = mapper.Map<List<ContractorVM>>(_fMSUnitOfWork.ContractorRepository.GetAll().Where(xc => xc.con_IsActive == 1));
        //    return vendorVM;
        //}
        public List<ExpensePartyMasterVM> GetAllVendorParty()
        {
            var vendorVM = new List<ExpensePartyMasterVM>();
            vendorVM = mapper.Map<List<ExpensePartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll().Where(xc => xc.IsActive == true));
            return vendorVM;
        }

        #region Lock ID Generation

        public List<PaymentVoucherVendorMasterVM> GetPaymentDetailsByBank(BankWiseRTGSVM bankWiseRTGSVM)
        {
            IQueryable<PaymentVoucherVendorMaster> data;
            if (bankWiseRTGSVM.BankId > 0 && bankWiseRTGSVM.BranchId > 0 && bankWiseRTGSVM.FromDate != null)
            {
                //&& (xc.VoucherDate >= bankWiseRTGSVM.FromDate && xc.VoucherDate <= bankWiseRTGSVM.ToDate)
                data = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetAll(xc => xc.IsActive == true && xc.LockID == null && xc.ModeOfPaymentCode == FMSConstant.RTGS_PAYMENT_ID && xc.BankCode == bankWiseRTGSVM.BankId && xc.BranchCode == bankWiseRTGSVM.BranchId && (xc.VoucherDate >= bankWiseRTGSVM.FromDate && xc.VoucherDate <= bankWiseRTGSVM.ToDate));
            }
            else if (bankWiseRTGSVM.BankId > 0 && bankWiseRTGSVM.BranchId > 0)
            {
                data = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetAll(xc => xc.IsActive == true && (xc.IsDispatch == null || xc.IsDispatch == false) && (xc.LockID == null || xc.LockID == 0) && xc.ModeOfPaymentCode == FMSConstant.RTGS_PAYMENT_ID && xc.BankCode == bankWiseRTGSVM.BankId && xc.BranchCode == bankWiseRTGSVM.BranchId);
            }
            else
            {
                data = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetAll();
            }
            return mapper.Map<List<PaymentVoucherVendorMasterVM>>(data);
        }

        public ActionResponseVM GenerateLockIdForVouchers(List<PaymentVoucherVendorMasterVM> paymentVoucherVendorMasterLst, int userId)
        {
            var _error = new ActionResponseVM();
            var chequeIssueRTGSDispatch = new ChequeIssueRTGSDispatch();

            if (paymentVoucherVendorMasterLst.Count() > 0 && paymentVoucherVendorMasterLst != null)
            {
                var IsHasVoucher = paymentVoucherVendorMasterLst.Where(m => m.IsDispatch == true).ToList();
                if (IsHasVoucher != null && IsHasVoucher.Count() > 0)
                {
                    var totalAmount = IsHasVoucher.Sum(m => m.PaymentVoucherVendorDetails.Sum(xc => xc.AmountPaid));
                    chequeIssueRTGSDispatch.ChequeAmount = totalAmount;
                    if (IsHasVoucher.FirstOrDefault() != null)
                    {
                        chequeIssueRTGSDispatch.BranchId = IsHasVoucher.FirstOrDefault().BranchCode;
                    }
                    // added on 25 june 2021
                    chequeIssueRTGSDispatch.FinancialYearCode = IsHasVoucher.FirstOrDefault().FinancialYearCode;
                    chequeIssueRTGSDispatch.PayModeId = IsHasVoucher.FirstOrDefault().ModeOfPaymentCode;

                    int lockId = CreateLockIdForVouchers(chequeIssueRTGSDispatch, userId);
                    if (lockId > 0)
                    {
                        if (IsHasVoucher != null && IsHasVoucher.Count() > 0)
                        {
                            foreach (var item in IsHasVoucher)
                            {
                                if (item.IsDispatch == true)
                                {
                                    var paymentVoucher = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetByOptions(xc => xc.VoucherCode == item.VoucherCode);

                                    paymentVoucher.IsDispatch = false;
                                    paymentVoucher.LockID = lockId;
                                    paymentVoucher.Status = 2;
                                    _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVendorVoucherMaster(paymentVoucher, userId);
                                    _fMSUnitOfWork.Save();
                                    _error.Status = Convert.ToString(ReturnType.Saved, cultures);//ReturnType.Saved.ToString();
                                    _error.Message = ValidationMessages.Saved;
                                }
                            }
                        }
                    }
                }
                else
                {
                    _error.Status = Convert.ToString(ReturnType.Failed, cultures);// ReturnType.Failed.ToString();
                    _error.Message = "no voucher selected.";
                }
            }
            else
            {
                _error.Status = Convert.ToString(ReturnType.Failed, cultures);// ReturnType.Failed.ToString();
                _error.Message = ValidationMessages.Failed;
            }
            return _error;
        }

        private int CreateLockIdForVouchers(ChequeIssueRTGSDispatch cird, int userId)
        {
            #region Get Voucher Number By Module
            //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ChequeIssueRTGSCode);
            //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            //{
            //    cird.VoucherNumber = documentNumberingScheme.DocumentNumber;
            //    documentNumberingScheme.DocCurrNo++;
            //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
            //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
            //}

            var _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.RTGS_CHEQUE);
            if (_NomenclatureInfo != null && !string.IsNullOrEmpty(_NomenclatureInfo.DocumentNo))
            {
                cird.VoucherNumber = _NomenclatureInfo.DocumentNo;
            }
            #endregion

            int currentNumber = 0;
            var date = DateTime.Now.Date;
            //var pCheque = _fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetAll(x => x.CreatedOn >= date && x.IsDispatch == false).ToList().LastOrDefault();
            //var pCheque = _fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetAll(x => DbFunctions.TruncateTime(x.CreatedOn) == DbFunctions.TruncateTime(date) && x.PayModeId== chequeIssueRTGSDispatch.PayModeId).ToList().LastOrDefault();
            var pCheque = _fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetAll(x => DbFunctions.TruncateTime(x.CreatedOn) == DbFunctions.TruncateTime(date)).ToList().LastOrDefault();
            if (pCheque != null)
            {
                var pre_lockId = pCheque.LockID;
                if (pre_lockId != null && !string.IsNullOrEmpty(pre_lockId)) { currentNumber = Convert.ToInt32(pre_lockId.Split('-')[1], cultures); }
            }

            cird.LockID = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (currentNumber + 1);
            cird.IsDispatch = false;
            cird.StatusId = 1;

            _fMSUnitOfWork.PaymentVoucherVendorRepository.SaveChequeIssueRTGSDispatch(cird, userId);
            _fMSUnitOfWork.Save();

            //int exvcode = expenseMaster.VoucherCode;
            //string vouchercode = Convert.ToString(expenseMaster.VoucherCode, CultureInfo.CurrentCulture);
            //var _DocumentNumberingScheme = _fmsSetupService.GetVoucherNumberByModuleName(DocumentModules.ExpenseVoucherCode, vouchercode);

            // to do
            var _branchMaster = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(b=>b.branchId == cird.BranchId);
            var _rtgs = new RTGSDispatchMaster
            {
                VoucherCode = cird.ID,
                VoucherNumber = cird.VoucherNumber,
                LockId = cird.LockID,
                VoucherDate = DateTime.Now,
                BankId = _branchMaster.bankId,
                BranchId = cird.BranchId,
                ChequeAmount = cird.ChequeAmount,
                StatusId = 1,
                IsDispatched = false,
                FinancialYearCode = cird.FinancialYearCode,
                CreatedBy = _LoginUser.UserID,
                CreatedOn = DateTime.Now
            };
            _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().Add(_rtgs);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();
            //
            return cird.ID;
        }

        public ActionResponseVM UpdateChequeIssueRTGSDispatch(BankWiseRTGSVM bankWiseRTGSVM, int userId)
        {
            var _error = new ActionResponseVM();
            if (bankWiseRTGSVM != null)
            {
                if (bankWiseRTGSVM.PaymentVoucherVendorMasters != null)
                {
                    var chequeDetails = _fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetByOptions(xc => xc.ID == bankWiseRTGSVM.ID);

                    if (chequeDetails != null)
                    {
                        chequeDetails.IsDispatch = true;
                        chequeDetails.ChequeDate = bankWiseRTGSVM.ChequeDate;
                        chequeDetails.ChequePrintDate = bankWiseRTGSVM.ChequeDate;
                        chequeDetails.ChequeNumber = bankWiseRTGSVM.ChequeNumber;
                        chequeDetails.Description = bankWiseRTGSVM.Description;

                        _fMSUnitOfWork.PaymentVoucherVendorRepository.SaveChequeIssueRTGSDispatch(chequeDetails, userId);
                        var flag = SavePaymentVocher(bankWiseRTGSVM.PaymentVoucherVendorMasters, userId);

                        _fMSUnitOfWork.Save();
                        _error.Status = Convert.ToString(ReturnType.Saved, cultures); // ReturnType.Saved.ToString();
                        _error.Message = ValidationMessages.Saved;
                    }

                    var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().FirstOrDefault(r => r.VoucherCode == bankWiseRTGSVM.ID);
                    if(_rtgs != null)
                    {
                        _rtgs.IsDispatched = true;
                        _rtgs.ChequeDate = bankWiseRTGSVM.ChequeDate;
                        _rtgs.ChequePrintDate = bankWiseRTGSVM.ChequeDate;
                        _rtgs.ChequeNumber = bankWiseRTGSVM.ChequeNumber;
                        _rtgs.Description = bankWiseRTGSVM.Description;
                        _rtgs.ModifiedBy = _LoginUser.UserID;
                        _rtgs.ModifiedOn = DateTime.Now;

                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                }
            }
            else
            {
                _error.Status = Convert.ToString(ReturnType.Failed, cultures);// ReturnType.Failed.ToString();
                _error.Message = ValidationMessages.Failed;
            }
            return _error;
        }

        private bool SavePaymentVocher(List<PaymentVoucherVendorMasterVM> paymentVoucherLst, int userId)
        {
            var flag = false;
            foreach (var paymentVoucherVendorMaster in paymentVoucherLst)
            {
                var paymentVoucher = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetByOptions(xc => xc.VoucherCode == paymentVoucherVendorMaster.VoucherCode);
                paymentVoucher.IsDispatch = true;
                _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVendorVoucherMaster(paymentVoucher, userId);
                _fMSUnitOfWork.Save();
                flag = true;
            }
            return flag;
        }

        public DataSourceResult GetChequeIssueRTGSDispatch(DataSourceRequest request)
        {
            try
            {
                var rtgsList = GetKendoGrid<BankWiseRTGSVM, ChequeIssueRTGSDispatch>();
                return rtgsList.ToDataSourceResult(request);
                //return mapper.Map<List<BankWiseRTGSVM>>(_fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetAll());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetRTGSChequeDispatchAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var list = (from cheque in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                        where cheque.PayModeId == 31
                        && (model.FinancialYearCode == null || cheque.FinancialYearCode == model.FinancialYearCode)
                        select new ChequeDispatchViewModel
                        {
                            ID = cheque.ID,
                            VoucherNumber = cheque.VoucherNumber,
                            LockID = cheque.LockID,
                            ChequeNumber = cheque.ChequeNumber,
                            ChequeAmount = cheque.ChequeAmount,
                            ChequeDate = cheque.ChequeDate,
                            BranchId = cheque.BranchId,
                            BankId = cheque.BranchMaster.bankId,
                            BankName = cheque.BranchMaster.BankMaster.bankName,
                            BranchName = cheque.BranchMaster.branchName,
                            IsDispatch = cheque.IsDispatch,
                            Description = cheque.Description,
                            CreatedBy = cheque.CreatedBy,
                            CreatedOn = cheque.CreatedOn,
                            ModifiedBy = cheque.ModifiedBy,
                            ModifiedOn = cheque.ModifiedOn,
                            IsChequePrinted = cheque.IsChequePrinted,
                            ChequeContent = cheque.ChequeContent,
                            ChequePrintDate = cheque.ChequePrintDate,
                            Remarks = cheque.Remarks,
                            PayModeId = cheque.PayModeId,
                            PayMode = cheque.PayModeId != null ? (cheque.PayModeId == 68 ? "CASH" : (cheque.PayModeId == 29 ? "CHEQUE" : "RTGS")) : "RTGS",
                            PayForTypeId = cheque.PayForTypeId,
                            PartyId = cheque.PartyId,
                            PartyCode = cheque.PartyCode
                        });
            return list?.ToDataSourceResult(request);

            //try
            //{
            //    var rtgsList = GetKendoGrid<ChequeDispatchViewModel, ChequeIssueRTGSDispatch>();
            //    return rtgsList.ToDataSourceResult(request);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }

        public BankWiseRTGSVM GetChequeIssueRTGSDispatchByID(int Id)
        {
            return mapper.Map<BankWiseRTGSVM>(_fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetByOptions(xc => xc.ID == Id));
        }

        public List<BankWiseRTGSVM> GetAllLockIdsList()
        {
            var data = _fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetAll(x => x.IsDispatch == false);
            var d2 = mapper.Map<List<BankWiseRTGSVM>>(data);
            return mapper.Map<List<BankWiseRTGSVM>>(data);
            //return mapper.Map<List<BankWiseRTGSVM>>(_fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetAll(x => x.IsDispatch == false));
            //
            //var list = (from data in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
            //            where data.IsDispatch == false
            //            select new BankWiseRTGSVM
            //            {
            //                ID = data.ID,
            //                VoucherNumber = data.VoucherNumber,
            //                LockID = data.LockID,
            //                ChequeNumber = data.ChequeNumber,
            //                ChequeAmount = data.ChequeAmount,
            //                ChequeDate = data.ChequeDate,
            //                BranchId = data.BranchId,
            //                IsDispatch = data.IsDispatch,
            //                Description = data.Description,
            //                CreatedBy = data.CreatedBy,
            //                CreatedOn = data.CreatedOn,
            //                ModifiedBy = data.ModifiedBy,
            //                ModifiedOn = data.ModifiedOn
            //            }).ToList();

            //return list;
        }

        public List<BankWiseRTGSVM> GetAllLockIds()
        {
            var details = GetDataFMS<ChequeIssueRTGSDispatch>();
            //var d2 = mapper.Map<List<BankWiseRTGSVM>>(data);

            var list = (from data in details
                        where data.IsDispatch == false
                        select new BankWiseRTGSVM
                        {
                            ID = data.ID,
                            LockID = data.LockID
                        }).ToList();
            return list;
        }

        public ActionResponseVM UpdateChequePaymentVouchers(BankWiseRTGSVM bankWiseRTGSVM, int userId)
        {
            var _error = new ActionResponseVM();
            if (bankWiseRTGSVM != null)
            {
                if (bankWiseRTGSVM.PaymentVoucherVendorMasters.Count() > 0)
                {
                    decimal? totalAmountCredit = 0;
                    decimal? totalAmountDebit = 0;
                    foreach (var item in bankWiseRTGSVM.PaymentVoucherVendorMasters)
                    {
                        if (item.IsDispatch == null)
                        {
                            if (item.LockID == 0 || item.LockID == null)
                            {
                                var paymentVoucher = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetByOptions(xc => xc.VoucherCode == item.VoucherCode);

                                paymentVoucher.IsDispatch = false;
                                paymentVoucher.LockID = bankWiseRTGSVM.ID;
                                _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVendorVoucherMaster(paymentVoucher, userId);

                                totalAmountCredit = totalAmountCredit + item.PaymentVoucherVendorDetails.Sum(m => m.AmountPaid);
                            }

                            if (item.LockID > 0)
                            {
                                var paymentVoucher = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetByOptions(xc => xc.VoucherCode == item.VoucherCode);

                                paymentVoucher.IsDispatch = null;
                                paymentVoucher.LockID = null;
                                _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVendorVoucherMaster(paymentVoucher, userId);

                                totalAmountDebit = totalAmountDebit + item.PaymentVoucherVendorDetails.Sum(m => m.AmountPaid);
                            }

                            _fMSUnitOfWork.Save();

                        }
                    }

                    if (bankWiseRTGSVM.ID > 0)
                    {
                        var chequeDetails = _fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetByOptions(xc => xc.ID == bankWiseRTGSVM.ID);

                        if (chequeDetails != null)
                        {
                            chequeDetails.ChequeAmount = (chequeDetails.ChequeAmount - totalAmountDebit) + totalAmountCredit;
                            _fMSUnitOfWork.PaymentVoucherVendorRepository.SaveChequeIssueRTGSDispatch(chequeDetails, userId);
                            _fMSUnitOfWork.Save();
                        }
                        else
                        {
                            _error.Status = Convert.ToString(ReturnType.Failed, cultures);  //ReturnType.Failed.ToString();
                            _error.Message = ValidationMessages.Failed;
                        }
                    }
                    else
                    {
                        _error.Status = Convert.ToString(ReturnType.Failed, cultures);  //ReturnType.Failed.ToString();
                        _error.Message = ValidationMessages.Failed;
                    }

                    _error.Status = Convert.ToString(ReturnType.Saved, cultures);  //ReturnType.Saved.ToString();
                    _error.Message = ValidationMessages.Saved;
                }
                else
                {
                    _error.Status = Convert.ToString(ReturnType.Failed, cultures);  //ReturnType.Failed.ToString();
                    _error.Message = ValidationMessages.Failed;
                }
            }
            return _error;
        }

        public bool UpdateChequeRTGSDispatchData(List<PaymentVoucherVendorMasterVM> PaymentVoucherVendorMastersVM, int userId)
        {
            bool IsSaved = false;
            var paymentVoucherVendorMaster = mapper.Map<List<PaymentVoucherVendorMaster>>(PaymentVoucherVendorMastersVM);
            //try
            //{
            foreach (var vendorMaster in PaymentVoucherVendorMastersVM)
            {
                var paymentVoucher = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetByOptions(xc => xc.VoucherCode == vendorMaster.VoucherCode);
                paymentVoucher.UniqueTransactionNumber = vendorMaster.UniqueTransactionNumber;
                _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVendorVoucherMaster(paymentVoucher, userId);
                _fMSUnitOfWork.Save();
                IsSaved = true;
            }
            return IsSaved;
            // }
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }

        public DataSourceResult GetDropDownLockIdListAsDataSource(DataSourceRequest request, DropDownVM ddvm)
        {
            var list = (from data in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                        where data.IsDispatch == true
                        select new DropDownVM
                        {
                            Id = data.ID,
                            Text = data.LockID,
                            Value = data.LockID
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPaymentVoucherMasterAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var list = (from pm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        from pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(p => p.PartyId == pm.PartyId).DefaultIfEmpty()
                        let pd = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(d => d.VoucherCode == pm.VoucherCode)
                        where (voucher.PartyId == null || pm.PartyId == voucher.PartyId)
                        && (voucher.VoucherDate == null || DbFunctions.TruncateTime(pm.VoucherDate) == DbFunctions.TruncateTime(voucher.VoucherDate))
                        && (voucher.FinancialYearCode == null || pm.FinancialYearCode == voucher.FinancialYearCode)
                        orderby pm.VoucherDate descending
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = pm.VoucherCode,
                            VoucherNumber = pm.VoucherNumber,
                            VoucherDate = pm.VoucherDate,
                            VendorCompanyCode = pm.VendorCompanyCode,
                            VendorCode = pm.VendorCode,
                            BankCode = pm.BankCode,
                            ChequeNumber = pm.ChequeNumber,
                            ChequeDate = pm.ChequeDate,
                            PartyId = pm.PartyId,
                            LedgerId = pm.LedgerId,
                            ModeOfPaymentCode = pm.ModeOfPaymentCode,
                            BranchLedgerCode = pm.BranchLedgerCode,
                            BranchCode = pm.BranchCode,
                            UniqueTransactionNumber = pm.UniqueTransactionNumber,
                            IsDispatched = pm.IsDispatch,
                            LockId = pm.LockID,
                            IsActive = pm.IsActive,
                            CreatedBy = pm.CreatedBy,
                            CreatedOn = pm.CreatedOn,
                            ModifiedBy = pm.ModifiedBy,
                            ModifiedOn = pm.ModifiedOn,
                            BankName = pm.BankMaster.bankName,
                            BranchName = pm.BranchMaster.branchName,
                            ContractorVendorName = pt.PartyName,
                            VendorName = pt.PartyName,
                            PaidAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == pm.VoucherCode).Sum(x => x.AmountPaid),
                            DivisionId = pd.ExpenseVoucherMaster.SubDepartmentId,
                            DivisionName = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(z => z.DivisionId == pd.ExpenseVoucherMaster.SubDepartmentId).DivisionName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPaymentVoucherDetailsAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var list = (from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>()
                        join evm in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on pvd.ExpenseVoucherCode equals evm.VoucherCode
                        from dvn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == evm.SubDepartmentId).DefaultIfEmpty()
                        where pvd.VoucherCode == voucher.VoucherCode && pvd.IsActive == true
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = pvd.VoucherCode,
                            VoucherNumber = evm.VoucherNumber,
                            IsActive = pvd.IsActive,
                            CreatedBy = pvd.CreatedBy,
                            CreatedOn = pvd.CreatedOn,
                            ModifiedBy = pvd.ModifiedBy,
                            ModifiedOn = pvd.ModifiedOn,
                            PaymentDueDate = pvd.DueDate,
                            Description = pvd.Desciprtion,
                            PaymentStatusId = pvd.PayStatus,
                            ExVoucherCode = pvd.ExpenseVoucherCode,
                            DepartmentId = evm.DepartmentId,
                            DivisionCode = evm.SubDepartmentId,
                            GrossAmount = evm.GrossAmount,
                            TaxableAmount = evm.Amount,
                            PayableAmount = pvd.Amount,
                            PaidAmount = pvd.AmountPaid,
                            DueAmount = pvd.DueAmount,
                            NetPayable = evm.NetPayable,
                            TDSTotal = evm.TDSTotal,
                            TotalGST = evm.TotalGST,
                            OtherDeductionTotal = evm.OtherDeductionTotal,
                            Security = evm.Security,
                            LabourCess = evm.LabourCess,
                            OtherDeductionOrRecoveryAmount = evm.OtherDeductionOrRecoveryAmount,
                            MiscellaneousDeposit = evm.MiscellaneousDeposit,
                            DivisionName = dvn.DivisionName
                        });
            return list?.ToDataSourceResult(request);
        }

        //public DataSourceResult GetPaymentVoucherDetailsAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher)
        //{
        //    var list = (from pm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
        //                    //join pd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on pm.VoucherCode equals pd.VoucherCode
        //                    //join ev in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on pd.ExpenseVoucherCode equals ev.VoucherCode
        //                from pd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(m=>m.VoucherCode == pm.VoucherCode).DefaultIfEmpty()
        //                from ev in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().Where(d=>d.VoucherCode == pd.ExpenseVoucherCode).DefaultIfEmpty()
        //                from dp in _fMSUnitOfWork.DbEntityContext.Set<WorkCircleMaster_PMS>().Where(d=>d.WorkCircleCode == ev.SubDepartmentId).DefaultIfEmpty()
        //                from pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(p=>p.PartyId==pm.PartyId).DefaultIfEmpty()
        //                where ev.SubDepartmentId != null && (voucher.DivisionCode == null || ev.SubDepartmentId == voucher.DivisionCode)
        //                && (voucher.PartyId == null || pm.PartyId == voucher.PartyId)
        //                && (voucher.VoucherDate == null || DbFunctions.TruncateTime(pm.VoucherDate) == DbFunctions.TruncateTime(voucher.VoucherDate))
        //                select new VoucherMasterViewModel
        //                {
        //                    VoucherCode = pm.VoucherCode,
        //                    VoucherNumber = pm.VoucherNumber,
        //                    VoucherDate = pm.VoucherDate,
        //                    VendorCompanyCode = pm.VendorCompanyCode,
        //                    VendorCode = pm.VendorCode,
        //                    BankCode = pm.BankCode,
        //                    ChequeNumber = pm.ChequeNumber,
        //                    ChequeDate = pm.ChequeDate,
        //                    PartyId = pm.PartyId,
        //                    LedgerId = pm.LedgerId,
        //                    ModeOfPaymentCode = pm.ModeOfPaymentCode,
        //                    BranchLedgerCode = pm.BranchLedgerCode,
        //                    BranchCode = pm.BranchCode,
        //                    UniqueTransactionNumber = pm.UniqueTransactionNumber,
        //                    IsDispatched = pm.IsDispatch,
        //                    LockId = pm.LockID,
        //                    IsActive = pm.IsActive,
        //                    CreatedBy = pm.CreatedBy,
        //                    CreatedOn = pm.CreatedOn,
        //                    ModifiedBy = pm.ModifiedBy,
        //                    ModifiedOn = pm.ModifiedOn,
        //                    PayableAmount = pd.Amount,
        //                    PaidAmount = pd.AmountPaid,
        //                    DueAmount = pd.DueAmount,
        //                    PaymentDueDate = pd.DueDate,
        //                    Description = pd.Desciprtion,
        //                    PaymentStatusId = pd.PayStatus,
        //                    ExVoucherCode = pd.ExpenseVoucherCode,
        //                    ContractorVendorName = pt.PartyName,
        //                    VendorName = pt.PartyName,
        //                    DivisionCode = ev.SubDepartmentId,
        //                    DivisionName = dp.WorkCircle
        //                });
        //    return list?.ToDataSourceResult(request);
        //}

        public DataSourceResult GetExpenseVoucherDetailByPaymentVoucherAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var list = (from evm in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                        join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>() on evm.VoucherCode equals evd.VoucherCode
                        join lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on evd.AccountHeadCode equals lzr.LedgerId
                        where evm.VoucherCode == voucher.ExVoucherCode
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = evm.VoucherCode,
                            VoucherNumber = evm.VoucherNumber,
                            VoucherDate = evm.VoucherDate,
                            ContractorVendorCode = evm.ContractorVendorCode,
                            Description = evm.Description,
                            DepartmentId = evm.DepartmentId,
                            CreatedBy = evm.CreatedBy,
                            CreatedOn = evm.CreatedOn,
                            IsApproved = evm.IsApproved,
                            ApprovedBy = evm.ApprovedBy,
                            PartyId = evm.PartyId,
                            LedgerId = evm.LedgerId,
                            TaxApplicableType = evm.TaxApplicableType,
                            Security = evm.Security,
                            MiscellaneousDeposit = evm.MiscellaneousDeposit,
                            LabourCess = evm.LabourCess,
                            OtherDeductionOrRecoveryAmount = evm.OtherDeductionOrRecoveryAmount,
                            SubDepartmentId = evm.SubDepartmentId,
                            TDSTotal = evm.TDSTotal,
                            TotalGST = evm.TotalGST,
                            OtherDeductionTotal = evm.OtherDeductionTotal,
                            Amount = evd.Amount,
                            TaxableAmount = evm.Amount,
                            NetPayable = evd.PayableAmount,
                            PayableAmount = evd.PayableAmount,
                            GrossAmount = evm.GrossAmount,
                            CGSTAmount = evd.CGST,
                            SGSTAmount = evd.SGST,
                            TDSAmount = evd.TDS,
                            AccountHeadCode = evd.AccountHeadCode,
                            LedgerCode = evd.AccountHeadCode,
                            LedgerName = lzr.LedgerName,
                            ITSectionCode = evd.ITSection
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetVoucherDeductionDetailByExpenseVoucherAsDataSource(DataSourceRequest request, VoucherMasterViewModel voucher)
        {
            var list = (from evm in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                        join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>() on evm.VoucherCode equals evd.ExpenseVoucherId
                        join cfg in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on evd.DeductionMasterId equals cfg.WorkId
                        //join cfg in _fMSUnitOfWork.DbEntityContext.Set<Configuration>() on evd.DeductionMasterId equals cfg.ConfigurationId
                        where evm.VoucherCode == voucher.ExVoucherCode
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = evm.VoucherCode,
                            VoucherNumber = evm.VoucherNumber,
                            DeductionId = evd.DeductionId,
                            DeductionName = cfg.WorkCodeDescription,
                            DeductionAmount = evd.DeductionAmount,
                            Reason = evd.Reason
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownPaymentVoucherListAsDataSource(DataSourceRequest request, DropDownVM ddvm)
        {
            var list = (from pvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        where pvm.IsActive == true //&& pvm.IsDispatch == true 
                        select new DropDownVM
                        {
                            Id = pvm.VoucherCode,
                            Text = pvm.VoucherNumber
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPaidVoucherReportListByIdAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            var list = (from pvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        join pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on pvm.VoucherCode equals pvd.VoucherCode
                        join evm in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on pvd.ExpenseVoucherCode equals evm.VoucherCode
                        join vnd in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on pvm.VendorCode equals vnd.PartyId
                        join dvz in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on evm.SubDepartmentId equals dvz.DivisionId
                        where pvm.IsActive == true && pvd.IsActive == true && pvm.VoucherCode == model.VoucherCode
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = pvm.VoucherCode,
                            VoucherNumber = pvm.VoucherNumber,
                            ExVoucherCode = evm.VoucherCode,
                            ExVoucherNumber = evm.VoucherNumber,
                            VendorName = vnd.PartyName,
                            PartyName = vnd.PartyName,
                            PartyCode = vnd.PartyCode,
                            PaidAmount = pvd.AmountPaid,
                            DivisionId = dvz.DivisionId,
                            DivisionName = dvz.DivisionName
                        }).ToList();
            if (list != null && list.Count > 0)
            {
                decimal? total = 0;
                foreach (var data in list)
                {
                    total = total + data.PaidAmount;
                    data.AmountInWords = NST.Noida.ERP.FMS.Common.Helpers.Utility.ConvertNumberIntoWords((Int64)data.PaidAmount);
                }
                //var lstrow = new VoucherMasterViewModel
                //{
                //    VendorName = "Total Amount",
                //    PaidAmount = total,
                //    AmountInWords = NST.Noida.ERP.FMS.Common.Helpers.Utility.ConvertNumberIntoWords((Int64)total)
                //};
                //list.Add(lstrow);
            }

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPartyChequeDispatchAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var list = (from cheque in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        let pvdtl = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(p => p.VoucherCode == cheque.VoucherCode)
                        let party = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(x=>x.PartyId == cheque.VendorCode)
                        where cheque.ChequeNumber != null
                        && (model.FinancialYearCode == null || cheque.FinancialYearCode == model.FinancialYearCode)
                        && (model.PyVoucherCode == null || cheque.VoucherCode == model.PyVoucherCode)
                        select new ChequeDispatchViewModel
                        {
                            ID = cheque.VoucherCode,
                            PyVoucherCode = cheque.VoucherCode,
                            VoucherNumber = cheque.VoucherNumber,
                            PyVoucherNo = cheque.VoucherNumber,
                            ChequeNumber = cheque.ChequeNumber,
                            ChequeDate = cheque.ChequeDate,
                            BankId = cheque.BankCode,
                            BranchId = cheque.BranchCode,
                            BankName = cheque.BankMaster.bankName,
                            BranchName = cheque.BranchMaster.branchName,
                            IsDispatch = cheque.IsDispatch,
                            BankReferenceNo = cheque.UniqueTransactionNumber,
                            PartyId = cheque.PartyId,
                            PartyCode = party.PartyCode, //cheque.VendorCode.ToString(),
                            PartyName = cheque.PartyMaster.PartyName,
                            PayModeId = cheque.ModeOfPaymentCode,
                            PayMode = cheque.ModeOfPaymentCode == 31 ? "RTGS" : (cheque.ModeOfPaymentCode == 68 ? "CASH" : "CHEQUE"),
                            CreatedBy = cheque.CreatedBy,
                            CreatedOn = cheque.CreatedOn,
                            ModifiedBy = cheque.ModifiedBy,
                            ModifiedOn = cheque.ModifiedOn,
                            PayableAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(c => c.VoucherCode == cheque.VoucherCode).Sum(s => s.Amount),
                            PaidAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(c => c.VoucherCode == cheque.VoucherCode).Sum(s => s.AmountPaid),
                            ChequeAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(c => c.VoucherCode == cheque.VoucherCode).Sum(s => s.AmountPaid),
                            IsChequePrinted = cheque.IsDispatch == true ? true : false,
                            IsActive = cheque.IsActive,
                            Status = cheque.Status,
                            IsPaidByBank = cheque.IsPaidByBank,
                            BankClearanceDate = cheque.BankClearanceDate,
                            Narration = cheque.Narration,
                            DepartmentId = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(x=>x.VoucherCode == pvdtl.ExpenseVoucherCode).DepartmentId,
                            DivisionId = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(x => x.VoucherCode == pvdtl.ExpenseVoucherCode).SubDepartmentId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetExpenseVoucherList(DataSourceRequest request)
        {
            var expense = GetDataFMS<ExpenseVoucherMaster>();

            var data = (from p in expense
                        where p.IsActive == true
                        select new DropDownVM
                        {
                            Id = p.VoucherCode,
                            Text = p.VoucherNumber
                        }).Distinct();
            return data.ToDataSourceResult(request);
        }

        public List<PaymentVoucherVendorDetailsVM> GetPaymentDetailByExpId(int? expId)
        {
            try
            {
                var payemnt = GetDataFMS<vw_PaymentVoucherSummary>();
                var result = (from ord in payemnt
                              where ord.VoucherCode == expId
                              select new PaymentVoucherVendorDetailsVM
                              {
                                  AmountPaid = ord.AmountPaid,
                                  VoucherCode = ord.VoucherCode,
                                  DepartmentID = ord.DepartmentId,
                                  VoucherNumber = ord.VoucherNumber,
                                  VoucherDate = ord.VoucherDate,
                                  IsPay = null,
                                  Amount = ord.Amount,
                                  Desciprtion = ord.Desciprtion,
                                  IsActive = ord.IsActive,
                                  PayStatus = ord.PayStatus,
                                  PayStatusView = ord.PayStatusView,
                                  ExpenseVoucherCode = ord.VoucherCode,
                                  VendorCode = ord.PartyId,
                                  VendorName = ord.PartyName,
                                  OrderId = ord.OrderId
                                  //IsChildCreated = expense.IsParentHaveChild
                              }).ToList();

                //   var query = result.GroupBy(o => new { o.VoucherCode, o.VoucherNumber })
                //.Select(o => o.FirstOrDefault()).ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ExpensePartyMasterVM GetPartyDetailsByPartyId(int? partyId)
        {
            var contractorVM = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetPartyDetailsByPartyId(partyId).FirstOrDefault();
            var result = mapper.Map<ExpensePartyMasterVM>(contractorVM);
            return result;
        }

        public ChequeDispatchViewModel GetPartyChequeDetailById(ChequeDispatchViewModel model)
        {
            var list = (from cheque in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        where cheque.ChequeNumber != null && cheque.VoucherCode == model.PyVoucherCode
                        select new ChequeDispatchViewModel
                        {
                            ID = cheque.VoucherCode,
                            PyVoucherCode = cheque.VoucherCode,
                            VoucherNumber = cheque.VoucherNumber,
                            PyVoucherNo = cheque.VoucherNumber,
                            ChequeNumber = cheque.ChequeNumber,
                            ChequeDate = cheque.ChequeDate,
                            BranchId = cheque.BranchCode,
                            IsDispatch = cheque.IsDispatch,
                            PartyId = cheque.PartyId,
                            PartyCode = cheque.VendorCode.ToString(),
                            PartyName = cheque.PartyMaster.PartyName,
                            CreatedBy = cheque.CreatedBy,
                            CreatedOn = cheque.CreatedOn,
                            ModifiedBy = cheque.ModifiedBy,
                            ModifiedOn = cheque.ModifiedOn,
                            PayableAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(c => c.VoucherCode == cheque.VoucherCode).Sum(s => s.Amount),
                            PaidAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(c => c.VoucherCode == cheque.VoucherCode).Sum(s => s.AmountPaid),
                            ChequeAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(c => c.VoucherCode == cheque.VoucherCode).Sum(s => s.AmountPaid),
                            IsChequePrinted = false,
                            PayModeId = cheque.ModeOfPaymentCode
                        }).FirstOrDefault();
            list.AmountInWords = Utility.ConvertNumberIntoWords((Int64)list.PaidAmount);
            return list;
        }

        public ChequeDispatchViewModel GetDispatchedChequeDataById(ChequeDispatchViewModel cheque)
        {
            decimal? total = 0;
            var discheque = (from chk in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                             where chk.ID == cheque.ID
                             select new ChequeDispatchViewModel
                             {
                                 ID = chk.ID,
                                 VoucherNumber = chk.VoucherNumber,
                                 LockID = chk.LockID,
                                 ChequeAmount = chk.ChequeAmount,
                                 ChequeNumber = chk.ChequeNumber,
                                 ChequeDate = chk.ChequeDate,
                                 IsDispatch = chk.IsDispatch,
                                 IsChequePrinted = chk.IsChequePrinted
                             }).FirstOrDefault();
            if (discheque != null)
            {
                var paymaster = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(p => p.LockID == discheque.ID).ToList();
                if (paymaster.Count > 0)
                {
                    foreach (var master in paymaster)
                    {
                        total = total + _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(d => d.VoucherCode == master.VoucherCode).Sum(s => s.AmountPaid ?? 0);
                    }
                }
                discheque.TotalAmount = total;
                discheque.AmountInWords = Utility.ConvertNumberIntoWords((Int64)total) + " Only";

                if (discheque.TotalAmount > 10000000)
                {
                    discheque.ApproverI = "CFAO";
                    discheque.ApproverII = "FC";
                }
                else
                {
                    discheque.ApproverI = "AO";
                    discheque.ApproverII = "CFAO";
                }
            }
            return discheque;
        }

        public DataSourceResult GetPartyDetailForPaymentAsDataSource(DataSourceRequest request, PartyMasterVM party)
        {
            //var party = GetDataFMS<PartyMaster>();
            //var coaLedgerDetails = GetDataFMS<COALedgerDetail>();
            //var pexpense = GetDataFMS<ExpenseVoucherMaster>();
            //var bankMaster = GetDataFMS<BankMaster>();

            var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                        join evo in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on p.PartyId equals evo.PartyId
                        join exp in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on evo.VoucherCode equals exp.VoucherCode
                        where p.IsActive == true && exp.IsApproved == 1 && (party.PartyTypeId == null || p.PartyTypeId == party.PartyTypeId)
                        orderby p.PartyName
                        select new PartyMasterVM
                        {
                            BankId = p.BankId,
                            BankName = p.BankName != null ? p.BankName : string.Empty,
                            BranchName = p.BranchName != null ? p.BranchName : string.Empty,
                            BranchId = p.BranchId,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            EmailId = p.EmailId,
                            GSTNo = p.GSTNo,
                            IFSCode = p.IFSCode,
                            IsActive = p.IsActive,
                            LedgerId = p.LedgerId,
                            LedgerName = p.LedgerName,
                            MobileNo = p.MobileNo,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn,
                            PanNo = p.PanNo,
                            PartyAcno = p.PartyAcno,
                            PartyAddress = p.PartyAddress,
                            CorrespondenceAddress = p.CorrespondenceAddress,
                            PartyId = p.PartyId,
                            PartyName = p.PartyName,
                            PartyTypeId = p.PartyTypeId,
                            PhoneNo = p.PhoneNo,
                            ServiceTaxNo = p.ServiceTaxNo,
                            TinTanNo = p.TinTanNo,
                            PartyCode = p.PartyCode,
                            PartyWithCode = !string.IsNullOrEmpty(p.PartyCode) ? p.PartyName + " - " + p.PartyCode : p.PartyName
                        }).Distinct();
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetBankListAsDataSource(DataSourceRequest request, BankMasterVM model)
        {
            //var list = _fMSUnitOfWork.DbEntityContext.Set<BankMaster>().Where(b => b.IsActive == true);
            var list = (from bank in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                        where bank.IsActive == true
                        && (model.BankType == null || bank.BankType == model.BankType)
                        && (model.bankId == 0 || bank.bankId == model.bankId)
                        select new BankMasterVM
                        {
                            bankId = bank.bankId,
                            bankName = bank.bankName,
                            IsActive = bank.IsActive,
                            BankType = bank.BankType,
                            Is_Online = bank.Is_Online,
                            Is_Offline = bank.Is_Offline,
                            Is_NGT = bank.Is_NGT
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBanksBranchListAsDataSource(DataSourceRequest request, BranchMasterVM model)
        {
            //var list = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().Where(c => c.bankId == model.bankId && c.IsActive == true);
            var list = (from bank in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>()
                        where bank.bankId == model.bankId && bank.IsActive == true
                        && (model.branchId == null || bank.branchId == model.branchId)
                        select new BranchMasterVM
                        {
                            bankId = bank.bankId,
                            branchId = bank.branchId,
                            branchName = bank.branchName,
                            accountNumber = bank.accountNumber,
                            IFSCcode = bank.IFSCcode,
                            IsActive = bank.IsActive,
                            Bank_BranchCode = bank.Bank_BranchCode,
                            BranchLedgerId = bank.BranchLedgerId,
                            BranchType = bank.BranchType,
                            Prefix = bank.Prefix,
                            FixedAccountNumber = bank.FixedAccountNumber,
                            Is_NGT = bank.Is_NGT,
                            OnlineChallanText = bank.OnlineChallanText,
                            OfflineChallanText = bank.OfflineChallanText
                        });
            return list?.ToDataSourceResult(request);
        }

        public PaymentVoucherViewModel SavePaymentVoucherData(PaymentVoucherViewModel model)
        {
            var _SessionProvider = new SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;

            #region Get Voucher Number By Module
            //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.PaymentCode);
            //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            //{
            //    model.PaymentVoucherVendorMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
            //    documentNumberingScheme.DocCurrNo++;
            //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
            //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, _LoginUser.UserID);
            //}

            var _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.PAYMENT_VOUCHER);
            if (_NomenclatureInfo != null && !string.IsNullOrEmpty(_NomenclatureInfo.DocumentNo))
            {
                model.PaymentVoucherVendorMasterVM.VoucherNumber = _NomenclatureInfo.DocumentNo;
            }
            #endregion

            var paymentVoucherVendorMaster = mapper.Map<PaymentVoucherVendorMaster>(model.PaymentVoucherVendorMasterVM);
            paymentVoucherVendorMaster.Status = 6; //Active ---refer to Status_FMS table
            paymentVoucherVendorMaster.PaymentVoucherVendorDetails = mapper.Map<List<PaymentVoucherVendorDetail>>(model.PaymentVoucherVendorDetailsVM);

            var departmentID = model.PaymentVoucherVendorDetailsVM.FirstOrDefault().DepartmentID;
            //_fMSUnitOfWork.PaymentVoucherVendorRepository.CreatePaymentVoucherVendor(paymentVoucherVendorMaster, userId, (int)departmentID);
            _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVoucherData(paymentVoucherVendorMaster, (int)departmentID);
            _fMSUnitOfWork.Save();
            
            //{
            //    int _vcode = paymentVoucherVendorMaster.VoucherCode;
            //    string _voucherCode = Convert.ToString(_vcode, CultureInfo.CurrentCulture);
            //    var _DocumentNumberingVM = _fmsSetupService.GetVoucherNumberByModuleName(DocumentModules.PaymentCode, _voucherCode);

            //    paymentVoucherVendorMaster.VoucherNumber = _DocumentNumberingVM.DocumentNumber;
            //    _fMSUnitOfWork.Save();
            //}

            if (paymentVoucherVendorMaster.ModeOfPaymentCode != 31)
            {
                var _ChequeRTGSDispatch = new ChequeIssueRTGSDispatch();
                var _DispatchMaster = new PaymentDispatchMaster();

                #region Get Voucher Number By Module
                //string moduleType = paymentVoucherVendorMaster.ModeOfPaymentCode == 68 ? DocumentModules.CashPayment : DocumentModules.PartyChequePayment;
                //var VoucherNomenclature = _fmsSetupService.GetDocumentNumberByModuleName(moduleType);
                //if (VoucherNomenclature != null && !string.IsNullOrEmpty(VoucherNomenclature.DocumentNumber))
                //{
                //    _ChequeRTGSDispatch.VoucherNumber = VoucherNomenclature.DocumentNumber;
                //    _DispatchMaster.VoucherNumber = VoucherNomenclature.DocumentNumber;
                //    VoucherNomenclature.DocCurrNo++;
                //    var _DocumentNumberingSchemeVM = mapper.Map<DocumentNumberingScheme>(VoucherNomenclature);
                //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_DocumentNumberingSchemeVM, _LoginUser.UserID);
                //}

                string moduleType = paymentVoucherVendorMaster.ModeOfPaymentCode == 68 ? ERPDocument.CASH_PAYMENT : ERPDocument.PARTY_CHEQUE;
                var VoucherNomenclature = _fmsSetupService.GetDocumentCodeByModuleName(moduleType.ToUpperInvariant());
                if (VoucherNomenclature != null && !string.IsNullOrEmpty(VoucherNomenclature.DocumentNo))
                {
                    _ChequeRTGSDispatch.VoucherNumber = VoucherNomenclature.DocumentNo;
                    _DispatchMaster.VoucherNumber = VoucherNomenclature.DocumentNo;
                }
                #endregion

                int? _payModeId = paymentVoucherVendorMaster.ModeOfPaymentCode;
                int currentNumber = 0;
                var date = DateTime.Now;
                var _DispatchedCheque = _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().Where(x => DbFunctions.TruncateTime(x.CreatedOn) == DbFunctions.TruncateTime(date) && x.PayModeId == _payModeId).OrderByDescending(o => o.Id).FirstOrDefault();
                if (_DispatchedCheque != null)
                {
                    var prevLockId = _DispatchedCheque.LockId;
                    if (prevLockId != null && !string.IsNullOrEmpty(prevLockId))
                    {
                        currentNumber = Convert.ToInt32(prevLockId.Split('-')[1], CultureInfo.CurrentCulture);
                    }
                }
                //_ChequeRTGSDispatch.LockID = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (currentNumber + 1);
                _ChequeRTGSDispatch.LockID = _payModeId.ToString() + ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (currentNumber + 1);
                _ChequeRTGSDispatch.IsDispatch = true;
                _ChequeRTGSDispatch.PayModeId = paymentVoucherVendorMaster.ModeOfPaymentCode;
                _ChequeRTGSDispatch.PayForTypeId = null;
                _ChequeRTGSDispatch.ChequeAmount = paymentVoucherVendorMaster.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid);
                _ChequeRTGSDispatch.ChequeNumber = paymentVoucherVendorMaster.ChequeNumber;
                _ChequeRTGSDispatch.ChequeDate = paymentVoucherVendorMaster.ChequeDate;
                _ChequeRTGSDispatch.BranchId = paymentVoucherVendorMaster.BranchCode;
                _ChequeRTGSDispatch.PartyId = paymentVoucherVendorMaster.PartyId;
                _ChequeRTGSDispatch.PartyCode = model.PaymentVoucherVendorMasterVM.PartyCode;
                _ChequeRTGSDispatch.Description = null;
                _ChequeRTGSDispatch.StatusId = 1;
                _ChequeRTGSDispatch.Remarks = null;
                _ChequeRTGSDispatch.CreatedBy = _UserInfo.UserID;
                _ChequeRTGSDispatch.CreatedOn = DateTime.Now;
                _ChequeRTGSDispatch.FinancialYearCode = paymentVoucherVendorMaster.FinancialYearCode;
                _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().Add(_ChequeRTGSDispatch);

                //_DispatchMaster.LockId = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (currentNumber + 1);
                _DispatchMaster.LockId = _payModeId.ToString() + ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (currentNumber + 1);
                _DispatchMaster.IsDispatched = true;
                _DispatchMaster.PayModeId = paymentVoucherVendorMaster.ModeOfPaymentCode;
                _DispatchMaster.PayForTypeId = null;
                _DispatchMaster.PayAmount = paymentVoucherVendorMaster.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid);
                _DispatchMaster.ChequeNumber = paymentVoucherVendorMaster.ChequeNumber;
                _DispatchMaster.DispatchDate = paymentVoucherVendorMaster.ChequeDate;
                _DispatchMaster.BranchId = paymentVoucherVendorMaster.BranchCode;
                _DispatchMaster.PartyId = paymentVoucherVendorMaster.PartyId;
                _DispatchMaster.PartyCode = model.PaymentVoucherVendorMasterVM.PartyCode;
                _DispatchMaster.Description = null;
                _DispatchMaster.StatusId = 1;
                _DispatchMaster.Remarks = null;
                _DispatchMaster.CreatedBy = _UserInfo.UserID;
                _DispatchMaster.CreatedOn = DateTime.Now;
                _DispatchMaster.FinancialYearCode = paymentVoucherVendorMaster.FinancialYearCode;

                _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().Add(_DispatchMaster);
                _fMSUnitOfWork.Save();

                ////string moduleType = paymentVoucherVendorMaster.ModeOfPaymentCode == 68 ? DocumentModules.CashPayment : DocumentModules.PartyChequePayment;

                int _lockId = _ChequeRTGSDispatch.ID;
                //string _RTGSLockId = Convert.ToString(_DispatchMaster.Id, CultureInfo.CurrentCulture);
                //int lockIdCode = _DispatchMaster.Id;
                //string _LockIdCode = Convert.ToString(_DispatchMaster.Id, CultureInfo.CurrentCulture);

                //var _DocumentVM = _fmsSetupService.GetVoucherNumberByModuleName(moduleType, _LockIdCode);
                //_DispatchMaster.VoucherNumber = _DocumentVM.DocumentNumber;

                //var _DocumentVMR = _fmsSetupService.GetVoucherNumberByModuleName(moduleType, _RTGSLockId);
                //_ChequeRTGSDispatch.VoucherNumber = _DocumentVMR.DocumentNumber;
                //_fMSUnitOfWork.Save();


                //paymentVoucherVendorMaster.LockID = lockIdCode;
                var _vcode = paymentVoucherVendorMaster.VoucherCode;
                var pvvm = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(v => v.VoucherCode == _vcode);
                //pvvm.LockID = lockIdCode;
                pvvm.LockID = _lockId;
                _fMSUnitOfWork.Save();

                model.PaymentDispatchMasterVM = mapper.Map<PaymentDispatchMasterVM>(_DispatchMaster);
            }

            //{
            //    //int lockIdCode = _DispatchMaster.Id;
            //    //string _LockIdCode = Convert.ToString(_DispatchMaster.Id, CultureInfo.CurrentCulture);
            //    //var _DocumentNumberingVM = _fmsSetupService.GetVoucherNumberByModuleName(DocumentModules.ChequeIssueRTGSCode, _LockIdCode);

            //    //_DispatchMaster.VoucherNumber = _DocumentNumberingVM.DocumentNumber;
            //    //_fMSUnitOfWork.Save();
            //}

            model.PaymentVoucherVendorMasterVM = mapper.Map<PaymentVoucherVendorMasterVM>(paymentVoucherVendorMaster);
            model.PaymentVoucherVendorDetailsVM = mapper.Map<List<PaymentVoucherVendorDetailsVM>>(paymentVoucherVendorMaster.PaymentVoucherVendorDetails);
            if (paymentVoucherVendorMaster.VoucherNumber != null)
            {
                //for party detail
                SavePaymentVoucherPartyDetail(paymentVoucherVendorMaster);
            }
            model.ReturnTypeId = 1;
            model.ReturnType = "SUCCESS";
            return model;
        }

        public DataSourceResult GetPaymentDispatchDataAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var list = (from cheque in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                        where model.FinancialYearCode == null || cheque.FinancialYearCode == model.FinancialYearCode
                        select new ChequeDispatchViewModel
                        {
                            ID = cheque.ID,
                            VoucherNumber = cheque.VoucherNumber,
                            LockID = cheque.LockID,
                            PayModeId = cheque.PayModeId,
                            PayForTypeId = cheque.PayForTypeId,
                            ChequeNumber = cheque.ChequeNumber,
                            ChequeAmount = cheque.ChequeAmount,
                            PayableAmount = cheque.ChequeAmount,
                            DispatchDate = cheque.ChequeDate,
                            BranchId = cheque.BranchId,
                            BankId = cheque.BranchMaster.bankId,
                            BankName = cheque.BranchMaster.BankMaster.bankName,
                            BranchName = cheque.BranchMaster.branchName,
                            IsDispatch = cheque.IsDispatch,
                            Description = cheque.Description,
                            CreatedBy = cheque.CreatedBy,
                            CreatedOn = cheque.CreatedOn,
                            ModifiedBy = cheque.ModifiedBy,
                            ModifiedOn = cheque.ModifiedOn,
                            IsChequePrinted = cheque.IsChequePrinted,
                            ChequeContent = cheque.ChequeContent,
                            ChequePrintDate = cheque.ChequePrintDate,
                            Remarks = cheque.Remarks,
                            PayMode = cheque.PayModeId == 31 ? "RTGS" : (cheque.PayModeId == 29 ? "CHEQUE" : (cheque.PayModeId == 68 ? "CASH" : string.Empty)),
                            //PayForType = cheque.PayForTypeId == 27 ? "CONTRATORS" : (cheque.PayForTypeId == 71 ? "VENDOR, SUPPLIER" : (cheque.PayForTypeId == 32 ? "ALLOTTEE,CUSTOMER,DEPOSITOR" : (cheque.PayForTypeId == 28 ? "EMPLOYEE" : string.Empty)))
                            PayForType = cheque.PayForTypeId == 1 ? "CONTRATORS" : (cheque.PayForTypeId == 2 ? "VENDOR, SUPPLIER" : (cheque.PayForTypeId == 3 ? "ALLOTTEE,CUSTOMER,DEPOSITOR" : (cheque.PayForTypeId == 4 ? "EMPLOYEE" : "Other")))
                        });
            return list?.ToDataSourceResult(request);
        }

        public PaymentVoucherViewModel GetPaymentDispatchMasterDetail(PaymentVoucherViewModel model)
        {
            //var dd = mapper.Map<BankWiseRTGSVM>(_fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetByOptions(xc => xc.ID == model.Id));
            var dispatch = (from cheque in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()//PaymentDispatchMaster
                            where cheque.ID == model.Id
                            select new ChequeDispatchViewModel
                            {
                                ID = cheque.ID,
                                VoucherNumber = cheque.VoucherNumber,
                                LockID = cheque.LockID,
                                PayModeId = cheque.PayModeId,
                                PayForTypeId = cheque.PayForTypeId,
                                ChequeNumber = cheque.ChequeNumber,
                                ChequeAmount = cheque.ChequeAmount,
                                PayableAmount = cheque.ChequeAmount,
                                DispatchDate = cheque.ChequeDate,
                                ChequeDate = cheque.ChequeDate,
                                BranchId = cheque.BranchId,
                                BankBranchCode = cheque.BranchMaster.Bank_BranchCode,
                                IsDispatch = cheque.IsDispatch,
                                Description = cheque.Description,
                                CreatedBy = cheque.CreatedBy,
                                CreatedOn = cheque.CreatedOn,
                                ModifiedBy = cheque.ModifiedBy,
                                ModifiedOn = cheque.ModifiedOn,
                                IsChequePrinted = cheque.IsChequePrinted,
                                ChequeContent = cheque.ChequeContent,
                                ChequePrintDate = cheque.ChequePrintDate,
                                Remarks = cheque.Remarks,
                                PayMode = cheque.PayModeId == 31 ? "RTGS" : (cheque.PayModeId == 29 ? "CHEQUE" : (cheque.PayModeId == 68 ? "CASH" : string.Empty)),
                                //PayForType = cheque.PayForTypeId == 27 ? "CONTRATORS" : (cheque.PayForTypeId == 71 ? "VENDOR, SUPPLIER" : (cheque.PayForTypeId == 32 ? "ALLOTTEE,CUSTOMER,DEPOSITOR" : (cheque.PayForTypeId == 28 ? "EMPLOYEE" : string.Empty)))
                                PayForType = cheque.PayForTypeId == 1 ? "CONTRATORS" : (cheque.PayForTypeId == 2 ? "VENDOR, SUPPLIER" : (cheque.PayForTypeId == 3 ? "ALLOTTEE,CUSTOMER,DEPOSITOR" : (cheque.PayForTypeId == 4 ? "EMPLOYEE" : "Other")))
                            }).FirstOrDefault();
            model.ChequeDispatchViewModel = dispatch;
            model.PaymentDispatchMasterVM = mapper.Map<PaymentDispatchMasterVM>(_fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().FirstOrDefault(p => p.Id == dispatch.ID));
            model.PaymentVoucherVendorMasterVM = mapper.Map<PaymentVoucherVendorMasterVM>(_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(p => p.LockID == dispatch.ID));
            model.PaymentVoucherVendorMasterList = mapper.Map<List<PaymentVoucherVendorMasterVM>>(_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(p => p.LockID == dispatch.ID).ToList());
            model.PaymentVoucherVendorDetailsVM = mapper.Map<List<PaymentVoucherVendorDetailsVM>>(_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(d => d.VoucherCode == model.PaymentVoucherVendorMasterVM.VoucherCode).ToList());
            return model;
        }

        public PaymentVoucherViewModel GetExpVoucherListForPaymentByType(PaymentVoucherViewModel model)
        {
            var list = (from exvm in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                        join exvo in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on exvm.VoucherCode equals exvo.VoucherCode
                        //from pymt in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exvm.VoucherCode && p.PartyId == model.PartyId).DefaultIfEmpty()
                        where exvo.PartyId == model.PartyId && (model.FinancialYearCode == null || exvm.FYCode == model.FinancialYearCode)
                        select new PaymentVoucherVendorDetailsVM
                        {
                            ID = exvm.VoucherCode,
                            VoucherCode = exvm.VoucherCode,
                            ExpenseVoucherCode = exvm.VoucherCode,
                            VoucherNumber = exvm.VoucherNumber,
                            DepartmentID = exvm.DepartmentId,
                            VoucherDate = exvm.VoucherDate,
                            IsPay = null,
                            Amount = exvo.PayAmount,
                            //Amount = exvm.NetPayable,
                            Desciprtion = exvm.Description,
                            IsActive = exvm.IsActive,
                            PartyId = exvo.PartyId,
                            VendorCode = model.PartyId,
                            PartyCode = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(p => p.PartyId == exvo.PartyId).PartyCode
                        }).ToList();
            foreach (var vcr in list)
            {
                var pvvd = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == vcr.ExpenseVoucherCode && p.PartyId == vcr.PartyId).ToList();
                if (pvvd != null && pvvd.Count > 0)
                {
                    var paidamount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == vcr.ExpenseVoucherCode && p.PartyId == model.PartyId).Sum(s => s.AmountPaid);
                    vcr.AmountPaid = paidamount;
                    vcr.PayStatus = paidamount == vcr.Amount ? 1 : 0;
                    vcr.PayStatusView = paidamount > 0 ? 1 : 0;
                }
                else
                {
                    vcr.AmountPaid = 0;
                    vcr.PayStatus = 0;
                    vcr.PayStatusView = 0;
                }
            }

            model.PaymentVoucherVendorDetailsVM = list;

            return model;
        }

        public PaymentVoucherViewModel GetPaidPaymentVoucherDetails(PaymentVoucherViewModel model)
        {

            var data = (from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>()
                        join pvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>() on pvd.VoucherCode equals pvm.VoucherCode
                        join con in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on pvm.VendorCode equals con.PartyId
                        join cnf in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().Where(c => c.ConfigType == "PAYMENT_MODE") on pvm.ModeOfPaymentCode equals cnf.ConfigId
                        //join cnf in _fMSUnitOfWork.DbEntityContext.Set<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>().Where(c => c.ConfigType == "ModeOfPayment") on pvm.ModeOfPaymentCode equals cnf.RefId
                        where pvd.ExpenseVoucherCode == model.VoucherCode
                        select new PaymentVoucherVendorMasterVM
                        {
                            Amount = pvd.Amount.Value,
                            AmountPaid = pvd.AmountPaid.Value,
                            VoucherNumber = pvm.VoucherNumber,
                            VoucherDate = pvm.VoucherDate,
                            BankName = con.BankName ?? string.Empty,
                            BranchName = con.BranchName ?? string.Empty,
                            VendorName = con.PartyName,
                            ChequeDate = pvm.ChequeDate,
                            ChequeNumber = pvm.ModeOfPaymentCode == 31 ? pvm.ChequeIssueRTGSDispatch.ChequeNumber : pvm.ChequeNumber,
                            IsActive = pvm.IsActive,
                            CreatedBy = pvm.CreatedBy,
                            CreatedDate = pvm.CreatedOn,
                            ModifiedBy = pvm.ModifiedBy,
                            ModifiedDate = pvm.ModifiedOn,
                            VoucherCode = pvm.VoucherCode,
                            VendorCompanyCode = pvm.VendorCompanyCode,
                            VendorCode = pvm.VendorCode,
                            BankCode = pvm.BankCode,
                            AccountNo = con.PartyAcno,
                            Address = con.PartyAddress,
                            PartyId = con.PartyId,
                            LedgerId = con.LedgerId,
                            ModeOfPaymentCode = pvm.ModeOfPaymentCode,
                            BranchLedgerCode = pvm.BranchLedgerCode,
                            BranchCode = pvm.BranchCode,
                            PaymentBankName = pvm.BankMaster.bankName != null ? pvm.BankMaster.bankName : string.Empty,
                            PaymentBranchName = pvm.BankMaster.BranchMasters.FirstOrDefault(m => m.branchId == pvm.BranchCode).branchName,
                            ModeOfPaymentName = cnf.ConfigValue,
                            UniqueTransactionNumber = pvm.UniqueTransactionNumber ?? pvm.ChequeIssueRTGSDispatch.LockID,
                            IsDispatch = pvm.IsDispatch,
                            LockID = pvm.LockID,
                            RTGSLockId = pvm.ModeOfPaymentCode == 31 ? pvm.ChequeIssueRTGSDispatch.LockID : pvm.ChequeNumber
                        }).ToList();
            model.PaymentVoucherVendorMasterList = data;
            return model;

            //var GetInvoiceDetails = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetPaidPaymentVoucherDetails(ExpenseVoucherNumber).ToList();
            //var tempData = mapper.Map<List<PaymentVoucherVendorMasterVM>>(GetInvoiceDetails);
            //return tempData;
        }

        public PaymentVoucherViewModel SavePaymentDispatchVouchers(PaymentVoucherViewModel model)
        {
            if (model.ReturnTypeId == 2)
            {
                model = UpdateLockedVouchers(model);
            }
            else
            {
                var _DispatchMaster = new PaymentDispatchMaster();
                var _ChequeRTGSDispatch = new ChequeIssueRTGSDispatch();
                decimal? _totalAmount = 0;
                if (model != null && model.PaymentVoucherVendorMasterList != null && model.PaymentVoucherVendorMasterList.Count() > 0)
                {
                    var _DispatchedVoucherList = model.PaymentVoucherVendorMasterList.Where(m => m.IsDispatch == true).ToList();
                    if (_DispatchedVoucherList != null && _DispatchedVoucherList.Count > 0)
                    {
                        //var totalAmount = _DispatchedVoucherList.Sum(m => m.PaymentVoucherVendorDetails.Sum(xc => xc.AmountPaid));
                        var totalAmount = _DispatchedVoucherList.Sum(m => m.AmountPaid);
                        _totalAmount = totalAmount;
                        _DispatchMaster.PayAmount = totalAmount;
                    }
                    // Generate Lock Id
                    {
                        #region Get Voucher Number By Module
                        //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ChequeIssueRTGSCode);
                        //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
                        //{
                        //    _DispatchMaster.VoucherNumber = documentNumberingScheme.DocumentNumber;
                        //    _ChequeRTGSDispatch.VoucherNumber = documentNumberingScheme.DocumentNumber;
                        //    documentNumberingScheme.DocCurrNo++;
                        //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
                        //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, _LoginUser.UserID);
                        //}

                        var _DocumentInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.RTGS_CHEQUE);
                        if (_DocumentInfo != null && !string.IsNullOrEmpty(_DocumentInfo.DocumentNo))
                        {
                            _DispatchMaster.VoucherNumber = _DocumentInfo.DocumentNo;
                            _ChequeRTGSDispatch.VoucherNumber = _DocumentInfo.DocumentNo;
                        }
                        #endregion

                        int currentNumber = 0;
                        var date = DateTime.Now;
                        var _DispatchedCheque = _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().Where(x => DbFunctions.TruncateTime(x.CreatedOn) == DbFunctions.TruncateTime(date) && x.PayModeId == 31).OrderByDescending(o => o.Id).FirstOrDefault();
                        if (_DispatchedCheque != null)
                        {
                            var prevLockId = _DispatchedCheque.LockId;
                            if (prevLockId != null && !string.IsNullOrEmpty(prevLockId))
                            {
                                currentNumber = Convert.ToInt32(prevLockId.Split('-')[1], CultureInfo.CurrentCulture);
                            }
                        }

                        _ChequeRTGSDispatch.LockID = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (currentNumber + 1);
                        _ChequeRTGSDispatch.IsDispatch = false;
                        _ChequeRTGSDispatch.PayModeId = 31;
                        _ChequeRTGSDispatch.PayForTypeId = null;
                        _ChequeRTGSDispatch.ChequeAmount = _totalAmount;
                        _ChequeRTGSDispatch.ChequeDate = DateTime.Now;
                        _ChequeRTGSDispatch.BranchId = _DispatchedVoucherList[0].BranchCode;
                        _ChequeRTGSDispatch.Description = null;
                        _ChequeRTGSDispatch.StatusId = 1;
                        _ChequeRTGSDispatch.Remarks = null;
                        _ChequeRTGSDispatch.CreatedBy = _LoginUser.UserID;
                        _ChequeRTGSDispatch.CreatedOn = DateTime.Now;
                        _ChequeRTGSDispatch.FinancialYearCode = _DispatchedVoucherList[0].FinancialYearCode;
                        _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().Add(_ChequeRTGSDispatch);

                        _DispatchMaster.LockId = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (currentNumber + 1);
                        _DispatchMaster.IsDispatched = false;
                        _DispatchMaster.PayModeId = 31;
                        _DispatchMaster.PayForTypeId = null;
                        _DispatchMaster.PayAmount = _totalAmount;
                        _DispatchMaster.DispatchDate = DateTime.Now;
                        _DispatchMaster.BranchId = _DispatchedVoucherList[0].BranchCode;
                        _DispatchMaster.Description = null;
                        _DispatchMaster.StatusId = 1;
                        _DispatchMaster.Remarks = null;
                        _DispatchMaster.CreatedBy = _LoginUser.UserID;
                        _DispatchMaster.CreatedOn = DateTime.Now;
                        _DispatchMaster.FinancialYearCode = _DispatchedVoucherList[0].FinancialYearCode;

                        _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().Add(_DispatchMaster);
                        _fMSUnitOfWork.Save();

                        //int lockIdCode = _DispatchMaster.Id;
                        //string _LockIdCode = Convert.ToString(_DispatchMaster.Id, CultureInfo.CurrentCulture);
                        //var _DocumentNumberingVM = _fmsSetupService.GetVoucherNumberByModuleName(DocumentModules.ChequeIssueRTGSCode, _LockIdCode);

                        ////_DispatchMaster.VoucherNumber = _DocumentNumberingVM.DocumentNumber;
                        ////_ChequeRTGSDispatch.VoucherNumber = _DocumentNumberingVM.DocumentNumber;
                        //_fMSUnitOfWork.Save();

                        //foreign key
                        model.LockId = _ChequeRTGSDispatch.LockID;
                        int _lokid = _ChequeRTGSDispatch.ID;
                        _DispatchedVoucherList.ForEach(x => x.LockID = _lokid);

                        //var ddd = mapper.Map<List<PaymentVoucherVendorMaster>>(_DispatchedVoucherList);
                        //_fMSUnitOfWork.DbEntityContext.Entry(ddd).State = EntityState.Modified;
                        var _PaymentMasterList = new List<PaymentVoucherVendorMaster>();
                        foreach (var pvvm in _DispatchedVoucherList)
                        {
                            var _payMaster = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(m => m.VoucherCode == pvvm.VoucherCode);
                            _payMaster.LockID = _lokid;
                            _PaymentMasterList.Add(_payMaster);
                        }
                        _fMSUnitOfWork.Save();

                        //model.ChequeIssueRTGSDispatchVM = mapper.Map<ChequeIssueRTGSDispatchVM>(_ChequeRTGSDispatch);
                        //model.PaymentDispatchMasterVM = mapper.Map<PaymentDispatchMasterVM>(_DispatchMaster);

                        model.ReturnType = "SUCCESS";
                        model.ReturnTypeId = 1;
                    }

                }
            }

            return model;
        }

        private PaymentVoucherViewModel UpdateLockedVouchers(PaymentVoucherViewModel model)
        {
            var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(c => c.ID == model.Id);
            _rtgs.ChequeNumber = model.ChequeIssueRTGSDispatchVM.ChequeNumber;
            _rtgs.ChequeDate = model.ChequeIssueRTGSDispatchVM.ChequeDate;
            _rtgs.IsDispatch = true;
            _fMSUnitOfWork.Save();

            var _PyVouchers = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(c => c.LockID == model.Id).ToList();
            foreach (var pyv in _PyVouchers)
            {
                //pyv.ChequeNumber = model.ChequeIssueRTGSDispatchVM.ChequeNumber;
                //pyv.ChequeDate = model.ChequeIssueRTGSDispatchVM.ChequeDate;
                pyv.IsDispatch = true;
            }
            _fMSUnitOfWork.Save();
            model.ReturnType = "SUCCESS";
            return model;
        }

        public PaymentVoucherViewModel GetPaymentVouchersForDispatch(PaymentVoucherViewModel model)
        {
            var list = (from pvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        where pvm.IsActive == true && pvm.LockID == null && pvm.ModeOfPaymentCode == 31
                        && (model.ModeOfPaymentCode == null || pvm.ModeOfPaymentCode == model.ModeOfPaymentCode)
                        && (model.BankCode == null || pvm.BankCode == model.BankCode)
                        && (model.BranchCode == null || pvm.BranchCode == model.BranchCode)
                        && (model.FromDate == null || DbFunctions.TruncateTime(pvm.VoucherDate) >= DbFunctions.TruncateTime(model.FromDate))
                        && (model.ToDate == null || DbFunctions.TruncateTime(pvm.VoucherDate) <= DbFunctions.TruncateTime(model.ToDate))
                        && (model.FinancialYearCode == null || pvm.FinancialYearCode == model.FinancialYearCode)
                        select new PaymentVoucherVendorMasterVM
                        {
                            VoucherCode = pvm.VoucherCode,
                            VoucherNumber = pvm.VoucherNumber,
                            VoucherDate = pvm.VoucherDate,
                            BankCode = pvm.BankCode,
                            BranchCode = pvm.BranchCode,
                            BankName = pvm.BankMaster.bankName,
                            BranchName = pvm.BranchMaster.branchName,
                            AccountNo = pvm.BranchMaster.accountNumber,
                            IsDispatch = false,
                            IsActive = pvm.IsActive,
                            Amount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode).Sum(s => s.Amount.Value),
                            AmountPaid = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode).Sum(s => s.AmountPaid.Value),
                            PartyId = pvm.VendorCode,
                            FinancialYearCode = pvm.FinancialYearCode,
                            ModeOfPaymentCode = pvm.ModeOfPaymentCode,
                            VendorCode = pvm.VendorCode
                        }).ToList();
            //model.PaymentVoucherVendorMasterList = mapper.Map<List<PaymentVoucherVendorMasterVM>>(list);
            model.PaymentVoucherVendorMasterList = list;
            return model;
        }

        public DataSourceResult GetExpenseDetailByWorkCodeAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            var list = (from exp in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                        join wcr in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>() on exp.VoucherCode equals wcr.VoucherCode
                        join wcd in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on wcr.WorkCode equals wcd.WorkId
                        join pyd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on exp.VoucherCode equals pyd.ExpenseVoucherCode
                        join pym in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>() on pyd.VoucherCode equals pym.VoucherCode
                        join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on pym.VendorCode equals pat.PartyId
                        join dvz in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on wcd.WorkDepartmentId equals dvz.DivisionId
                        from rtgs in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().Where(c => c.ID == pym.LockID).DefaultIfEmpty()
                        where wcr.WorkCode == model.WorkCodeId && exp.FYCode == model.FinancialYearCode
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = exp.VoucherCode,
                            VoucherNumber = exp.VoucherNumber,
                            ExVoucherCode = exp.VoucherCode,
                            ExVoucherNumber = exp.VoucherNumber,
                            PyVoucherCode = pym.VoucherCode,
                            PyVoucherNumber = pym.VoucherNumber,
                            DivisionId = dvz.DivisionId,
                            DivisionName = dvz.DivisionName,
                            WorkCodeId = wcd.WorkId,
                            WorkCodeName = wcd.WorkCodeId,
                            WorkCodeDescription = wcd.WorkCodeDescription,
                            //ChequeNumber = pym.ChequeNumber,
                            ChequeNumber = pym.ModeOfPaymentCode == 31 ? rtgs.LockID : pym.ChequeNumber,
                            GrossAmount = exp.GrossAmount,
                            TaxableAmount = exp.Amount,
                            Amount = exp.Amount,
                            //PaidAmount = exp.IsWorkCode == true ? (wcr.ExpenseAmount != null ? wcr.ExpenseAmount : pyd.AmountPaid) : pyd.AmountPaid,
                            PaidAmount = pyd.AmountPaid,
                            TotalDeduction = exp.OtherDeductionTotal,
                            TDSTotal = exp.TDSTotal,
                            TotalGST = exp.TotalGST,
                            PyVoucherDate = pyd.CreatedOn,
                            PartyId = pat.PartyId,
                            PartyCode = pat.PartyCode,
                            VendorName = pat.PartyName,
                            BranchCode = pym.BranchCode,
                            BranchName = pym.BranchMaster.branchName,
                            BankCode = pym.BankCode,
                            BankName = pym.BankMaster.bankName,
                            PaymentModeId = pym.ModeOfPaymentCode,
                            PaymentMode = pym.ModeOfPaymentCode == 31 ? "RTGS" : (pym.ModeOfPaymentCode == 68 ? "CASH" : "CHEQUE"),
                            FinancialYearCode = exp.FYCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public PaymentVoucherVendorMasterVM Cancel_RegenerateCheque(PaymentVoucherVendorMasterVM model)
        {
            var _SessionProvider = new SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
            //cancel cheque & backup created
            var paymentDetails = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(c => c.VoucherCode == model.VoucherCode);
            var branchDetails = GetDataFMS<BranchMaster>().Where(p => p.branchId == model.BranchCode).FirstOrDefault();
            var logPayment = new PaymentVoucherVendorCancelledCheque
            {
                VoucherCode = paymentDetails.VoucherCode,
                BankCode = paymentDetails.BankCode,
                VoucherNumber = paymentDetails.VoucherNumber,
                VoucherDate = paymentDetails.VoucherDate,
                VendorCompanyCode = paymentDetails.VendorCompanyCode,
                VendorCode = paymentDetails.VendorCode,
                ChequeNumber = paymentDetails.ChequeNumber,
                ChequeDate = paymentDetails.ChequeDate,
                CreatedBy = paymentDetails.CreatedBy,
                CreatedOn = paymentDetails.CreatedOn,
                PartyId = paymentDetails.PartyId,
                LedgerId = paymentDetails.LedgerId,
                ModeOfPaymentCode = paymentDetails.ModeOfPaymentCode,
                BranchLedgerCode = paymentDetails.BranchLedgerCode,
                BranchCode = paymentDetails.BranchCode,
                UniqueTransactionNumber = paymentDetails.UniqueTransactionNumber,
                LockID = paymentDetails.LockID,
                FinancialYearCode = paymentDetails.FinancialYearCode,
                ModifiedChequeNumber = model.ChequeNumber,
                ModifiedChequeDate = model.ChequeDate,
                CancelledBy = _UserInfo.UserID,
                CancelledOn = DateTime.Now,
                ModifiedBranchLedgerCode = branchDetails != null ? branchDetails.BranchLedgerId : null,
                ModifiedBankCode = model.BankCode,
                ModifiedBranchCode = model.BranchCode,
                Reason = model.Reason
            };
            _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorCancelledCheque>().Add(logPayment);
            paymentDetails.ChequeNumber = model.ChequeNumber;
            paymentDetails.ChequeDate = model.ChequeDate;
            paymentDetails.ModifiedOn = DateTime.Now;
            paymentDetails.BranchLedgerCode = branchDetails != null ? branchDetails.BranchLedgerId : null;
            paymentDetails.BranchCode = model.BranchCode;
            paymentDetails.BankCode = model.BankCode;
            paymentDetails.ModifiedBy = _UserInfo.UserID;
            paymentDetails.Status = 3;

            //lockid modification 
            var exChequeRTGSDispatch = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(c => c.ID == paymentDetails.LockID && c.StatusId == 1);
            var exDispatchMaster = _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().FirstOrDefault(c => c.LockId == exChequeRTGSDispatch.LockID && c.StatusId == 1);


            if (exChequeRTGSDispatch != null)
            {
                var _ChequeRTGSDispatch = new ChequeIssueRTGSDispatch
                {
                    BranchId = model.BranchCode,
                    ChequeAmount = exChequeRTGSDispatch.ChequeAmount,
                    ChequeDate = model.ChequeDate,
                    ChequeNumber = model.ChequeNumber,
                    CreatedBy = _UserInfo.UserID,
                    CreatedOn = DateTime.Now,
                    FinancialYearCode = exChequeRTGSDispatch.FinancialYearCode,
                    IsDispatch = exChequeRTGSDispatch.IsDispatch,
                    LockID = exChequeRTGSDispatch.LockID,
                    PartyCode = exChequeRTGSDispatch.PartyCode,
                    PartyId = exChequeRTGSDispatch.PartyId,
                    PayForTypeId = exChequeRTGSDispatch.PayForTypeId,
                    PayModeId = exChequeRTGSDispatch.PayModeId,
                    Remarks = exChequeRTGSDispatch.Remarks,
                    VoucherNumber = exChequeRTGSDispatch.VoucherNumber,
                    StatusId = exChequeRTGSDispatch.StatusId,
                    Description = exChequeRTGSDispatch.Description
                };
                _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().Add(_ChequeRTGSDispatch);
                exChequeRTGSDispatch.StatusId = 0;
                exChequeRTGSDispatch.ModifiedBy = _UserInfo.UserID;
                exChequeRTGSDispatch.ModifiedOn = DateTime.Now;

                //For LockId
                paymentDetails.LockID = _ChequeRTGSDispatch.ID;
            }
            if (exDispatchMaster != null)
            {
                var _DispatchMaster = new PaymentDispatchMaster
                {
                    VoucherNumber = exDispatchMaster.VoucherNumber,
                    LockId = exDispatchMaster.LockId,
                    PayForTypeId = exDispatchMaster.PayForTypeId,
                    PayModeId = exDispatchMaster.PayModeId,
                    ChequeNumber = model.ChequeNumber,
                    PartyCode = exDispatchMaster.PartyCode,
                    PayAmount = exDispatchMaster.PayAmount,
                    DispatchDate = exDispatchMaster.DispatchDate,
                    BranchId = model.BranchCode,
                    IsDispatched = exDispatchMaster.IsDispatched,
                    IsChequePrinted = exDispatchMaster.IsChequePrinted,
                    ChequePrintDate = exDispatchMaster.ChequePrintDate,
                    Description = exDispatchMaster.Description,
                    ChequeContent = exDispatchMaster.ChequeContent,
                    Remarks = exDispatchMaster.Remarks,
                    StatusId = exDispatchMaster.StatusId,
                    CreatedBy = _UserInfo.UserID,
                    CreatedOn = DateTime.Now,
                    PartyId = exDispatchMaster.PartyId,
                    FinancialYearCode = exDispatchMaster.FinancialYearCode
                };
                _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().Add(_DispatchMaster);
                exDispatchMaster.StatusId = 0;
                exDispatchMaster.ModifiedBy = _UserInfo.UserID;
                exDispatchMaster.ModifiedOn = DateTime.Now;
            }

            _fMSUnitOfWork.Save();
            model.ReturnType = "success";

            return model;
        }

        public DataSourceResult GetPartyDetailForPaymentHistoryAsDataSource(DataSourceRequest request, PartyMasterVM party)
        {
            var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                            //join evo in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on p.PartyId equals evo.PartyId
                        join exp in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on p.PartyId equals exp.ContractorVendorCode  //evo.VoucherCode equals exp.VoucherCode
                        where p.IsActive == true && exp.IsApproved == 1 && (party.PartyTypeId == null || p.PartyTypeId == party.PartyTypeId)
                        orderby p.PartyName
                        select new PartyMasterVM
                        {
                            BankId = p.BankId,
                            BankName = p.BankName != null ? p.BankName : string.Empty,
                            BranchName = p.BranchName != null ? p.BranchName : string.Empty,
                            BranchId = p.BranchId,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            EmailId = p.EmailId,
                            GSTNo = p.GSTNo,
                            IFSCode = p.IFSCode,
                            IsActive = p.IsActive,
                            LedgerId = p.LedgerId,
                            LedgerName = p.LedgerName,
                            MobileNo = p.MobileNo,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn,
                            PanNo = p.PanNo,
                            PartyAcno = p.PartyAcno,
                            PartyAddress = p.PartyAddress,
                            CorrespondenceAddress = p.CorrespondenceAddress,
                            PartyId = p.PartyId,
                            PartyName = p.PartyName,
                            PartyTypeId = p.PartyTypeId,
                            PhoneNo = p.PhoneNo,
                            ServiceTaxNo = p.ServiceTaxNo,
                            TinTanNo = p.TinTanNo,
                            PartyCode = p.PartyCode,
                            PartyWithCode = !string.IsNullOrEmpty(p.PartyCode) ? p.PartyName + " - " + p.PartyCode : p.PartyName
                        }).Distinct();
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetExpenseVoucherHistoryAsDataSource(DataSourceRequest request, PaymentVoucherViewModel model)
        {

            var list = (from exvm in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on exvm.DepartmentId equals dept.DepartmentId
                        from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == exvm.SubDepartmentId).DefaultIfEmpty()
                        from pvdl in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exvm.VoucherCode).DefaultIfEmpty()
                        where pvdl != null && exvm.IsActive == true
                        && (model.PartyId == null || exvm.PartyId == model.PartyId)
                        && (model.FinancialYearCode == null || exvm.FYCode == model.FinancialYearCode)
                        && (model.DepartmentId == null || exvm.DepartmentId == model.DepartmentId)
                        && (model.DivisionId == null || exvm.SubDepartmentId == model.DivisionId)
                        && (model.VoucherTypeId == null || exvm.VoucherTypeId == model.VoucherTypeId)
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = exvm.VoucherCode,
                            ExVoucherCode = exvm.VoucherCode,
                            ExVoucherNumber = exvm.VoucherNumber,
                            VoucherNumber = exvm.VoucherNumber,
                            DepartmentId = exvm.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = exvm.SubDepartmentId,
                            DivisionName = dvzn != null ? dvzn.DivisionName : null,
                            VoucherDate = exvm.VoucherDate,
                            NetPayable = exvm.NetPayable,
                            GrossAmount = exvm.GrossAmount,
                            PaidAmount = pvdl != null ? _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exvm.VoucherCode).Sum(s => s.AmountPaid) : 0,
                            IsActive = exvm.IsActive,
                            PartyName = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(p => p.PartyId == exvm.PartyId).PartyName,
                            PartyId = model.PartyId,
                            VendorCode = exvm.ContractorVendorCode,
                            PartyCode = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(p => p.PartyId == exvm.PartyId).PartyCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChequeListByTypeAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model)
        {
            if (model.ChequeType == "RTGS")
            {
                var list = (from chq in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                                //from pay in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(p=>p.LockID == chq.ID).DefaultIfEmpty()
                                //from pdl in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == pay.VoucherCode).DefaultIfEmpty()
                            where chq.ChequeNumber != null
                             && (model.BankId == null || chq.BranchMaster.bankId == model.BankId)
                            && (model.FinancialYearCode == null || chq.FinancialYearCode == model.FinancialYearCode)
                            select new ChequeDispatchViewModel
                            {
                                ID = chq.ID,
                                RtgsChequeId = chq.ID,
                                LockID = chq.LockID,
                                ChequeNumber = chq.ChequeNumber,
                                //ExVoucherCode = pdl.ExpenseVoucherCode,
                                //ExVoucherNo = pdl.ExpenseVoucherMaster.VoucherNumber,
                                ExVoucherCode = chq.ID,
                                ExVoucherNo = chq.VoucherNumber,
                                PyVoucherCode = chq.ID,
                                PyVoucherNo = chq.VoucherNumber,
                                BankId = chq.BranchMaster.bankId,
                                BankName = chq.BranchMaster.BankMaster.bankName,
                                BranchId = chq.BranchId,
                                BranchName = chq.BranchMaster.branchName,
                                BankBranchCode = chq.BranchMaster.Bank_BranchCode,
                                ChequeAmount = chq.ChequeAmount,
                                ChequeDate = chq.ChequeDate
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from chq in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                            from pdl in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == chq.VoucherCode).DefaultIfEmpty()
                            where chq.ChequeNumber != null
                            && (model.BankId == null || chq.BankCode == model.BankId)
                            && (model.FinancialYearCode == null || chq.FinancialYearCode == model.FinancialYearCode)
                            select new ChequeDispatchViewModel
                            {
                                ID = chq.VoucherCode,
                                VoucherNumber = chq.VoucherNumber,
                                //ChequeAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == chq.VoucherCode).Sum(s=>s.Amount),
                                ChequeAmount = pdl.AmountPaid,
                                ChequeNumber = chq.ChequeNumber,
                                ChequeDate = chq.ChequeDate,
                                ExVoucherCode = pdl.ExpenseVoucherCode,
                                ExVoucherNo = pdl.ExpenseVoucherMaster.VoucherNumber,
                                PyVoucherCode = chq.VoucherCode,
                                PyVoucherNo = chq.VoucherNumber,
                                BankId = chq.BranchMaster.bankId,
                                BankName = chq.BranchMaster.BankMaster.bankName,
                                BranchId = chq.BranchCode,
                                BranchName = chq.BranchMaster.branchName,
                                BankBranchCode = chq.BranchMaster.Bank_BranchCode
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetChangeRequestTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel model)
        {
            var list = (from rqtype in _fMSUnitOfWork.DbEntityContext.Set<ChangeRequestType>()
                        where rqtype.RequestType == model.RequestType && rqtype.IsActive == true
                        select new ChangeRequestViewModel
                        {
                            Id = rqtype.Id,
                            RequestTypeId = rqtype.RequestId,
                            RequestType = rqtype.RequestType,
                            Description = rqtype.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public ChequeDispatchViewModel SaveChequeCancellationInfo(ChequeDispatchViewModel model)
        {
            if (model.ChequeType == "RTGS")
            {
                var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(x => x.ChequeNumber == model.CancelledChequeNo);
                if (_rtgs != null)
                {
                    var cheque = new CancelledChequeMaster
                    {
                        FinancialYearCode = model.FinancialYearCode,
                        LockId = _rtgs.ID,
                        PayVoucherCode = _rtgs.VoucherNumber,
                        ModeOfPaymentCode = _rtgs.PayModeId,
                        Amount = _rtgs.ChequeAmount,//0
                        CancelledChequeNo = _rtgs.ChequeNumber, //model.CancelledChequeNo,
                        CancelledChequeDate = _rtgs.ChequeDate, //model.CancelledChequeDate,
                        CancelledChequeBankCode = _rtgs.BranchMaster.Bank_BranchCode,
                        NewChequeNo = model.ChequeNumber,
                        NewChequeDate = model.ChequeDate,
                        IsActive = true,
                        StatusId = 1,
                        RequestorId = _LoginUser.UserID,
                        RequestDate = DateTime.Now,
                        RequestorNotes = model.RequestorNotes
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<CancelledChequeMaster>().Add(cheque);

                    _rtgs.ChequeNumber = model.ChequeNumber;

                    _fMSUnitOfWork.Save();
                    model.Status = 1;
                }
                else
                {
                    model.Status = 0;
                }
            }
            else
            {
                var _partychq = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(x => x.ChequeNumber == model.CancelledChequeNo && x.BankCode == model.BankId && x.FinancialYearCode == model.FinancialYearCode);
                if (_partychq != null)
                {
                    var _paydetail = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(x => x.VoucherCode == _partychq.VoucherCode);
                    var cheque = new CancelledChequeMaster
                    {
                        FinancialYearCode = model.FinancialYearCode,
                        ModeOfPaymentCode = _partychq.ModeOfPaymentCode,
                        ExpVoucherId = _paydetail.ExpenseVoucherMaster.VoucherCode,
                        ExpVoucherCode = _paydetail.ExpenseVoucherMaster.VoucherNumber,
                        PayVoucherId = _partychq.VoucherCode,
                        PayVoucherCode = _partychq.VoucherNumber,
                        PartyId = _paydetail.ExpenseVoucherMaster.PartyId,
                        Amount = _paydetail.AmountPaid,//0
                        CancelledChequeNo = _partychq.ChequeNumber, //model.CancelledChequeNo,
                        CancelledChequeDate = _partychq.ChequeDate, //model.CancelledChequeDate,
                        CancelledChequeBankCode = _partychq.BranchMaster.Bank_BranchCode,
                        NewChequeNo = model.ChequeNumber,
                        NewChequeDate = model.ChequeDate,
                        IsActive = true,
                        StatusId = 1,
                        RequestorId = _LoginUser.UserID,
                        RequestDate = DateTime.Now,
                        RequestorNotes = model.RequestorNotes
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<CancelledChequeMaster>().Add(cheque);



                    _partychq.ChequeNumber = model.ChequeNumber;
                    _partychq.ChequeDate = model.ChequeDate;
                    if (model.BankCode != null && model.BranchCode != null)
                    {
                        var _BankBranch = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(x => x.branchId == model.BranchCode && x.IsActive == true);
                        _partychq.BankCode = model.BankCode;
                        _partychq.BranchCode = model.BranchCode;
                        _partychq.BranchLedgerCode = _BankBranch.BranchLedgerId;
                    }

                    _fMSUnitOfWork.Save();
                    model.Status = 1;
                }
                else
                {
                    model.Status = 0;
                }
            }
            return model;
        }

        public ChangeRequestViewModel SaveChangeRequest(ChangeRequestViewModel model)
        {
            var crdetail = new UserChangeRequest
            {
                DepartmentId = model.DepartmentId,
                DivisionId = model.DivisionId,
                RequestRefId = model.RequestRefId,
                RequestType = model.RequestType,
                RequestRefNo = model.RequestRefNo,
                RequestNotes = model.RequestorNotes,
                RequestorNotes = model.RequestorNotes,
                RequestorId = _LoginUser.UserID,
                RequestDate = DateTime.Now,
                IsActive = true,
                StatusId = 1,
                MachineName = Environment.MachineName,
                IPConfig = Dns.GetHostEntry(Dns.GetHostName()).AddressList[0].ToString(),
                FinancialYearCode = model.FinancialYearCode,
                ApproverId = model.ApproverId,
                ApprovalDate = model.ApprovalDate,
                ApproverNotes = model.ApproverNotes
            };
            _fMSUnitOfWork.DbEntityContext.Set<UserChangeRequest>().Add(crdetail);
            _fMSUnitOfWork.Save();

            return model;
        }

        public DataSourceResult GetLockedVoucherListAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            var list = (from cheque in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                        where cheque.PayModeId == 31 //&& cheque.IsDispatch == false
                        && (model.FinancialYearCode == null || cheque.FinancialYearCode == model.FinancialYearCode)
                        select new VoucherMasterViewModel
                        {
                            Id = cheque.ID,
                            LockId = cheque.ID,
                            VoucherNumber = cheque.VoucherNumber,
                            RTGSLockId = cheque.LockID,
                            ChequeNumber = cheque.ChequeNumber,
                            ChequeAmount = cheque.ChequeAmount,
                            ChequeDate = cheque.ChequeDate,
                            BranchId = cheque.BranchId,
                            BankId = cheque.BranchMaster.bankId,
                            BankCode = cheque.BranchMaster.bankId,
                            BankName = cheque.BranchMaster.BankMaster.bankName,
                            BranchName = cheque.BranchMaster.branchName,
                            IsDispatched = cheque.IsDispatch,
                            Description = cheque.Description,
                            IsChequePrinted = cheque.IsChequePrinted,
                            ChequeContent = cheque.ChequeContent,
                            ChequePrintDate = cheque.ChequePrintDate,
                            Remarks = cheque.Remarks,
                            PaymentModeId = cheque.PayModeId,
                            PaymentMode = cheque.PayModeId != null ? (cheque.PayModeId == 68 ? "CASH" : (cheque.PayModeId == 29 ? "CHEQUE" : "RTGS")) : "RTGS",
                            PayForTypeId = cheque.PayForTypeId,
                            PartyId = cheque.PartyId,
                            PartyCode = cheque.PartyCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPaymentVoucherListForRTGSLockAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            int? bankCode = 0;
            int? branchCode = 0;
            var rtgs = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(r => r.ID == model.LockId);
            if (rtgs != null)
            {
                bankCode = rtgs.BranchMaster.bankId;
                branchCode = rtgs.BranchId;
            }

            var list = (from pm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        from pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(p => p.PartyId == pm.PartyId).DefaultIfEmpty()
                        where pm.IsActive == true && pm.IsDispatch != true && pm.LockID == null && pm.ModeOfPaymentCode == 31
                        && pm.BankCode == bankCode && pm.BranchCode == branchCode
                        && (model.FinancialYearCode == null || pm.FinancialYearCode == model.FinancialYearCode)
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = pm.VoucherCode,
                            VoucherNumber = pm.VoucherNumber,
                            PyVoucherCode = pm.VoucherCode,
                            PyVoucherNumber = pm.VoucherNumber,
                            ExVoucherCode = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(d => d.VoucherCode == pm.VoucherCode).ExpenseVoucherCode,
                            ExVoucherNumber = null,
                            VoucherDate = pm.VoucherDate,
                            PyVoucherDate = pm.VoucherDate,
                            PayableAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(d => d.VoucherCode == pm.VoucherCode).Sum(s => s.AmountPaid),
                            VendorCompanyCode = pm.VendorCompanyCode,
                            VendorCode = pm.VendorCode,
                            BankCode = pm.BankCode,
                            BranchCode = pm.BranchCode,
                            BranchLedgerCode = pm.BranchLedgerCode,
                            BankName = pm.BankMaster.bankName,
                            BranchName = pm.BranchMaster.branchName,
                            ChequeNumber = pm.ChequeNumber,
                            ChequeDate = pm.ChequeDate,
                            PartyId = pm.PartyId,
                            LedgerId = pm.LedgerId,
                            ModeOfPaymentCode = pm.ModeOfPaymentCode,
                            UniqueTransactionNumber = pm.UniqueTransactionNumber,
                            IsDispatched = pm.IsDispatch,
                            LockId = pm.LockID,
                            IsActive = pm.IsActive,
                            ContractorVendorName = pt.PartyName,
                            VendorName = pt.PartyName,
                            PartyCode = pt.PartyCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPaymentVoucherListByLockIdAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            var list = (from pm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        from pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(p => p.PartyId == pm.PartyId).DefaultIfEmpty()
                        where pm.IsActive == true && pm.LockID == model.LockId
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = pm.VoucherCode,
                            VoucherNumber = pm.VoucherNumber,
                            PyVoucherCode = pm.VoucherCode,
                            PyVoucherNumber = pm.VoucherNumber,
                            ExVoucherCode = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(d => d.VoucherCode == pm.VoucherCode).ExpenseVoucherCode,
                            ExVoucherNumber = null,
                            VoucherDate = pm.VoucherDate,
                            PyVoucherDate = pm.VoucherDate,
                            PayableAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(d => d.VoucherCode == pm.VoucherCode).Sum(s => s.AmountPaid),
                            VendorCompanyCode = pm.VendorCompanyCode,
                            VendorCode = pm.VendorCode,
                            BankCode = pm.BankCode,
                            BranchCode = pm.BranchCode,
                            BranchLedgerCode = pm.BranchLedgerCode,
                            BankName = pm.BankMaster.bankName,
                            BranchName = pm.BranchMaster.branchName,
                            ChequeNumber = pm.ChequeNumber,
                            ChequeDate = pm.ChequeDate,
                            PartyId = pm.PartyId,
                            LedgerId = pm.LedgerId,
                            ModeOfPaymentCode = pm.ModeOfPaymentCode,
                            UniqueTransactionNumber = pm.UniqueTransactionNumber,
                            IsDispatched = pm.IsDispatch,
                            IsPayment = pm.IsDispatch == null ? false : true,
                            IsChequePrinted = pm.IsDispatch,
                            LockId = pm.LockID,
                            IsActive = pm.IsActive,
                            ContractorVendorName = pt.PartyName,
                            VendorName = pt.PartyName,
                            PartyCode = pt.PartyCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public ActionResponseVM UpdateLockedPaymentVouchers(List<VoucherMasterViewModel> vouchers)
        {
            var _error = new ActionResponseVM();
            if (vouchers != null && vouchers.Count() > 0)
            {
                var pv = vouchers.FirstOrDefault();
                decimal? totalAmountCredit = 0;
                decimal? totalAmountDebit = 0;
                var flag = vouchers.FirstOrDefault(v => v.LockId != null && v.IsPayment == true).IsChequePrinted;
                foreach (var item in vouchers)
                {
                    if (item.IsDispatched == null)
                    {
                        var _PyVoucher = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(xc => xc.VoucherCode == item.PyVoucherCode);
                        var _PyVoucherDetail = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(xc => xc.VoucherCode == item.PyVoucherCode).ToList();
                        _PyVoucher.IsDispatch = flag;
                        _PyVoucher.LockID = pv.LockId;
                        totalAmountCredit = totalAmountCredit + _PyVoucherDetail.Sum(m => m.AmountPaid);
                    }
                    if (item.IsPayment == false)
                    {
                        var _PyVoucher = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(xc => xc.VoucherCode == item.PyVoucherCode);
                        var _PyVoucherDetail = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(xc => xc.VoucherCode == item.PyVoucherCode).ToList();
                        _PyVoucher.IsDispatch = null;
                        _PyVoucher.LockID = null;
                        totalAmountDebit = totalAmountDebit + _PyVoucherDetail.Sum(m => m.AmountPaid);
                    }
                    _fMSUnitOfWork.Save();
                }

                var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(xc => xc.ID == pv.LockId);
                if (_rtgs != null)
                {
                    _rtgs.ChequeAmount = (_rtgs.ChequeAmount - totalAmountDebit) + totalAmountCredit;
                    _fMSUnitOfWork.Save();
                }

                _error.Status = Convert.ToString(ReturnType.Saved, cultures);  //ReturnType.Saved.ToString();
                _error.Message = ValidationMessages.Saved;
            }
            else
            {
                _error.Status = Convert.ToString(ReturnType.Failed, cultures);  //ReturnType.Failed.ToString();
                _error.Message = ValidationMessages.Failed;
            }
            return _error;
        }

        public DataSourceResult GetPaymentVoucherListAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            var list = (from pvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        where pvm.IsActive == true && pvm.LockID == null
                        && (model.ModeOfPaymentCode == null || pvm.ModeOfPaymentCode == model.ModeOfPaymentCode)
                        && (model.FinancialYearCode == null || pvm.FinancialYearCode == model.FinancialYearCode)
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = pvm.VoucherCode,
                            VoucherNumber = pvm.VoucherNumber,
                            VoucherDate = pvm.VoucherDate,
                            BankCode = pvm.BankCode,
                            BranchCode = pvm.BranchCode,
                            BankName = pvm.BankMaster.bankName,
                            BranchName = pvm.BranchMaster.branchName,
                            AccountNo = pvm.BranchMaster.accountNumber,
                            LedgerId = pvm.LedgerId,
                            BranchLedgerCode = pvm.BranchLedgerCode,
                            IsDispatched = pvm.IsDispatch,
                            IsActive = pvm.IsActive,
                            GrossAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode).Sum(s => s.Amount.Value),
                            PaidAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode).Sum(s => s.AmountPaid.Value),
                            PartyId = pvm.PartyId,
                            PartyName = pvm.PartyMaster.PartyName,
                            PartyCode = pvm.PartyMaster.PartyCode,
                            FinancialYearCode = pvm.FinancialYearCode,
                            ModeOfPaymentCode = pvm.ModeOfPaymentCode,
                            VendorCode = pvm.VendorCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public ActionResponseVM UpdatePaymentVoucherMasterDetail(List<VoucherMasterViewModel> vouchers)
        {
            var rmodel = new ActionResponseVM();
            if (vouchers != null && vouchers.Count > 0)
            {
                foreach (var vcr in vouchers)
                {
                    var _voucher = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(v => v.VoucherCode == vcr.VoucherCode);
                    _voucher.BankCode = vcr.BankCode;
                    _voucher.BranchCode = vcr.BranchCode;
                    _voucher.BranchLedgerCode = vcr.BranchLedgerCode;
                    _voucher.ChequeNumber = vcr.ModeOfPaymentCode == 31 ? null : vcr.ChequeNumber;
                    _voucher.ChequeDate = vcr.ModeOfPaymentCode == 31 ? null : vcr.ChequeDate;
                    _voucher.ModifiedBy = _LoginUser.UserID;
                    _voucher.ModifiedOn = DateTime.Now;
                    _voucher.Narration = vcr.Narration;
                    
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }
                rmodel.Status = "SUCCESS";
            }
            return rmodel;
        }

        public DataSourceResult GetContractBondsAsDataSource(DataSourceRequest request, ContractBondViewModel model)
        {
            var list = (from cb in _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>()
                        join dv in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on cb.DivisionId equals dv.DivisionId
                        from pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(p => p.PartyId == cb.PartyId).DefaultIfEmpty()
                        from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().Where(w => w.WorkId == cb.WorkCodeId).DefaultIfEmpty()
                        let cfg = _fMSUnitOfWork.DbEntityContext.Set<ConfigurationMaster>().FirstOrDefault(c=>c.ConfigType.ToUpper() == "ORDER_TYPE" && c.ConfigId==cb.BondTypeId)
                        where (model.DivisionId == null || cb.DivisionId == model.DivisionId)
                        && (model.WorkCodeId == null || cb.WorkCodeId == model.WorkCodeId)
                        && (model.PartyId == null || cb.PartyId == model.PartyId)
                        && (model.ContractBondNo == null || cb.ContractBondNo == model.ContractBondNo)
                        && (model.BondTypeId == null || cb.BondTypeId == model.BondTypeId)
                        && (model.FinancialYearCode.Trim() == null || cb.FinancialYearCode.Trim() == model.FinancialYearCode.Trim())
                        select new ContractBondViewModel
                        {
                            Id = cb.Id,
                            DivisionId = cb.DivisionId,
                            Division = dv.DivisionName,
                            ProjectId = cb.ProjectId,
                            PartyId = cb.PartyId,
                            PartyCode = cb.PartyCode,
                            PartyName = pt != null ? pt.PartyName : string.Empty,
                            PartyJobNo = cb.PartyJobNo,
                            ContractBondNo = cb.ContractBondNo,
                            WorkName = cb.WorkName,
                            WorkCodeId = cb.WorkCodeId,
                            WorkCode = wc != null ? wc.WorkCodeId : string.Empty,
                            EstimatedAmount = cb.EstimatedAmount,
                            ContractBondAmount = cb.ContractBondAmount,
                            StartDate = cb.StartDate,
                            CompletionDate = cb.CompletionDate,
                            ActualCompletionDate = cb.ActualCompletionDate,
                            TimeExtension = cb.TimeExtension,
                            StatusId = cb.StatusId,
                            IsActive = cb.IsActive,
                            VariationAmount = cb.VariationAmount,
                            BondTypeId = cb.BondTypeId,
                            //BondType = cb.BondTypeId == 1 ? "CONTRACT BOND" : (cb.BondTypeId == 2 ? "WORK ORDER" : cb.BondTypeId == 3 ? "SUPPLY ORDER" : "OTHER"),
                            BondType = cfg != null ? cfg.ConfigValue : "CONTRACT BOND",
                            FinancialYearCode = cb.FinancialYearCode,
                            RevisedBondAmount = cb.RevisedBondAmount,
                            Narration = cb.Narration,
                            InvoiceCode = cb.InvoiceCode,
                            TaxableAmount = cb.TaxableAmount,
                            GSTAmount = cb.GSTAmount,
                            GrossAmount = cb.GrossAmount,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }

        public ContractBondViewModel SaveContractBond(ContractBondViewModel model)
        {
            if(!string.IsNullOrEmpty(model.ActionType) && model.ActionType.ToUpper() == "CHANGESTATUS")
            {
                var _CB = _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>().FirstOrDefault(x => x.Id == model.Id);
                _CB.StatusId = _CB.StatusId == 1 ? 0 : 1;
                _CB.IsActive = _CB.IsActive == true ? false : true;
            }
            else
            {
                var _ExBond = _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>().FirstOrDefault(c => c.Id == model.Id);
                if (_ExBond != null)
                {
                    _ExBond.DivisionId = model.DivisionId;
                    //_ExBond.ProjectId = model.ProjectId;
                    _ExBond.PartyId = model.PartyId;
                    _ExBond.PartyCode = model.PartyCode;
                    _ExBond.PartyJobNo = model.PartyJobNo;
                    _ExBond.ContractBondNo = model.ContractBondNo;
                    _ExBond.WorkName = model.WorkName;
                    _ExBond.WorkCodeId = model.WorkCodeId;
                    _ExBond.EstimatedAmount = model.EstimatedAmount;
                    _ExBond.ContractBondAmount = model.ContractBondAmount;
                    _ExBond.StartDate = model.StartDate;
                    _ExBond.CompletionDate = model.CompletionDate;
                    _ExBond.ActualCompletionDate = model.ActualCompletionDate;
                    _ExBond.TimeExtension = model.TimeExtension;
                }
                else
                {
                    var _ExCB = _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>().Where(x => x.ProjectId != null).OrderByDescending(o => o.ProjectId).FirstOrDefault();
                    var bond = new ContractBondDetail
                    {
                        Id = model.Id,
                        DivisionId = model.DivisionId,
                        ProjectId = (_ExCB.ProjectId + 1), //model.ProjectId,
                        PartyId = model.PartyId,
                        PartyCode = model.PartyCode,
                        PartyJobNo = model.PartyJobNo,
                        ContractBondNo = model.ContractBondNo,
                        WorkName = model.WorkName,
                        WorkCodeId = model.WorkCodeId,
                        EstimatedAmount = model.EstimatedAmount,
                        ContractBondAmount = model.ContractBondAmount,
                        StartDate = model.StartDate,
                        CompletionDate = model.CompletionDate,
                        ActualCompletionDate = model.ActualCompletionDate,
                        TimeExtension = model.TimeExtension,
                        StatusId = 1,
                        IsActive = true,
                        BondTypeId = model.BondTypeId,
                        FinancialYearCode = model.FinancialYearCode,
                        TaxableAmount = model.TaxableAmount,
                        GSTAmount = model.GSTAmount,
                        GrossAmount = model.GrossAmount
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>().Add(bond);

                    var _document = GetDocumentNoByModuleName(ERPDocument.ORDER_INVOICE);
                    var _division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x=>x.DivisionId==model.DivisionId);
                    var _order = new WorkAndSupplyOrderInfo
                    {
                        DepartmentId = _division.DepartmentId,
                        DivisionId = model.DivisionId,
                        WorkCodeId = model.WorkCodeId,
                        OrderTypeId = model.BondTypeId,
                        InvoiceCode = _document.DocumentNo,
                        JobNo = model.PartyJobNo,
                        SupplyOrderName = model.ContractBondNo,
                        Description = model.WorkName,
                        OrderDate = DateTime.Now,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        CompletionDate = model.CompletionDate,
                        EstimatedAmount = model.EstimatedAmount,
                        VariationAmount = model.VariationAmount,
                        OrderAmount = model.ContractBondAmount,
                        //EMDAmount = model.EMDAmount,
                        //EPFAmount = model.EPFAmount,
                        //ESIAmount = model.ESIAmount,
                        PartyId = model.PartyId,
                        ApproverI = _LoginUser.FullName,
                        //ApproverII = model.ApproverII,
                        //ApproverIII = model.ApproverIII,
                        ApproverId = _LoginUser.UserID,
                        ApprovalDate = DateTime.Now,
                        IsActive = 1,
                        StatusId = 1,
                        FinancialYearCode = model.FinancialYearCode,
                        CreatedBy = _LoginUser.UserID.ToString(),
                        CreatedDate = DateTime.Now
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>().Add(_order);
                    bond.InvoiceCode = _document.DocumentNo;
                }
            }
           
            _fMSUnitOfWork.DbEntityContext.SaveChanges();

            model.StatusId = 1;
            return model;
        }

        public DataSourceResult GetPaymentReportForCAAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;

            var data = (from pvvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        join pvvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on pvvm.VoucherCode equals pvvd.VoucherCode
                        join evm in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on pvvd.ExpenseVoucherCode equals evm.VoucherCode
                        join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>() on evm.VoucherCode equals evd.VoucherCode
                        join acl in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on evd.AccountHeadCode equals acl.LedgerId
                        from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().Where(d => d.DepartmentId == evm.DepartmentId).DefaultIfEmpty()
                        from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(x => x.DivisionId == evm.SubDepartmentId).DefaultIfEmpty()
                        let evwdr = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(w => w.VoucherCode == evm.VoucherCode).FirstOrDefault()
                        where pvvm.FinancialYearCode == model.FinancialYearCode && pvvm.IsActive == true
                                 && (model.DivisionId == null || evm.SubDepartmentId == model.DivisionId)
                                 && DbFunctions.TruncateTime(pvvm.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate)
                                 && DbFunctions.TruncateTime(pvvm.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate)
                        select new TaxReportVM
                        {
                            Id = pvvm.VendorCode,
                            PyVoucherCode = pvvm.VoucherCode,
                            PyVoucherNo = pvvm.VoucherNumber,
                            PyVoucherDate = pvvm.VoucherDate,
                            ExVoucherCode = evm.VoucherCode,
                            ExVoucherNo = evm.VoucherNumber,
                            ExVoucherDate = evm.VoucherDate,
                            DepartmentId = evm.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = evm.SubDepartmentId,
                            Division = dvzn.DivisionName,
                            GrossAmount = evm.Amount,
                            NetPayable = evm.NetPayable,
                            TDSAmount = evm.TDSTotal,
                            PaidAmount = pvvd.AmountPaid,
                            Workcode = evwdr != null ? (_fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == evwdr.WorkCode).WorkCodeId) : string.Empty,
                            WorkcodeDescription = evwdr != null ? (_fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == evwdr.WorkCode).WorkCodeDescription) : string.Empty,
                            PartyId = pvvm.PartyId,
                            PartyCode = pvvm.PartyMaster.PartyCode,
                            PartyName = pvvm.PartyMaster.PartyName,
                            BankId = pvvm.BankCode,
                            BankName = pvvm.BankMaster.bankName,
                            BranchId = pvvm.BranchCode,
                            BranchAddress = pvvm.BranchMaster.branchName,
                            BankBranchCode = pvvm.BranchMaster.Bank_BranchCode,
                            BankAccountNo = pvvm.BranchMaster.accountNumber,
                            IFSCCode = pvvm.BranchMaster.IFSCcode,
                            FinancialYearCode = pvvm.FinancialYearCode,
                            LockId = pvvm.LockID,
                            IsActive = pvvm.IsActive,
                            IsDispatched = pvvm.IsDispatch,
                            LedgerId = acl.LedgerId,
                            LedgerName = acl.LedgerName,
                            PaymentMode = pvvm.LockID != null ? "RTGS" : "CHEQUE"
                        });
            return data?.ToDataSourceResult(request);

        }

        public DataSourceResult GetPaymentVoucherByTypeAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            if (model.PaymentModeId == 31)
            {
                var list = (from pvm in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                            where (model.FinancialYearCode == null || pvm.FinancialYearCode == model.FinancialYearCode)
                            select new VoucherMasterViewModel
                            {
                                VoucherCode = pvm.ID,
                                VoucherNumber = pvm.VoucherNumber,
                                VoucherDate = pvm.ChequeDate,
                                BankCode = pvm.BranchMaster.bankId,
                                BranchCode = pvm.BranchId,
                                BankName = pvm.BranchMaster.BankMaster.bankName,
                                BranchName = pvm.BranchMaster.branchName,
                                AccountNo = pvm.BranchMaster.accountNumber,
                                LockId = pvm.ID,
                                RTGSLockId = pvm.LockID,
                                IsDispatched = pvm.IsDispatch,
                                PaidAmount = pvm.ChequeAmount,
                                ChequeAmount = pvm.ChequeAmount,
                                ChequeNumber = pvm.ChequeNumber,
                                FinancialYearCode = pvm.FinancialYearCode,
                                ModeOfPaymentCode = pvm.PayModeId
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from pvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                            where pvm.IsActive == true && pvm.LockID == null
                            && (model.ModeOfPaymentCode == null || pvm.ModeOfPaymentCode == model.ModeOfPaymentCode)
                            && (model.FinancialYearCode == null || pvm.FinancialYearCode == model.FinancialYearCode)
                            select new VoucherMasterViewModel
                            {
                                VoucherCode = pvm.VoucherCode,
                                VoucherNumber = pvm.VoucherNumber,
                                VoucherDate = pvm.VoucherDate,
                                BankCode = pvm.BankCode,
                                BranchCode = pvm.BranchCode,
                                BankName = pvm.BankMaster.bankName,
                                BranchName = pvm.BranchMaster.branchName,
                                AccountNo = pvm.BranchMaster.accountNumber,
                                LedgerId = pvm.LedgerId,
                                BranchLedgerCode = pvm.BranchLedgerCode,
                                IsDispatched = pvm.IsDispatch,
                                IsActive = pvm.IsActive,
                                GrossAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode).Sum(s => s.Amount.Value),
                                PaidAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode).Sum(s => s.AmountPaid.Value),
                                PartyId = pvm.PartyId,
                                PartyName = pvm.PartyMaster.PartyName,
                                PartyCode = pvm.PartyMaster.PartyCode,
                                FinancialYearCode = pvm.FinancialYearCode,
                                ModeOfPaymentCode = pvm.ModeOfPaymentCode,
                                VendorCode = pvm.VendorCode
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public List<PaymentVoucherVendorDetailsVM> GetPaymentDetailByParty(PaymentVoucherVendorMasterVM pvvm)
        {
            var payemnt = _fMSUnitOfWork.PaymentVoucherVendorDetailsRepository.GetAll().Where(x => x.PaymentVoucherVendorMaster.VendorCode == pvvm.VendorCode).ToList();

            var result = (from p in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                          from pd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(d => d.ExpenseVoucherCode == p.VoucherCode).DefaultIfEmpty()
                          where p.ContractorVendorCode == pvvm.VendorCode && p.IsActive == true && p.IsApproved == 1
                          && (pvvm.FinancialYearCode == null || p.FYCode == pvvm.FinancialYearCode)
                          select new PaymentVoucherVendorDetailsVM
                          {
                              AmountPaid = pd == null ? 0 : (_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(s => s.AmountPaid)),
                              VoucherCode = p.VoucherCode,
                              DepartmentID = p.DepartmentId,
                              VoucherNumber = p.VoucherNumber,
                              VoucherDate = p.VoucherDate,
                              IsPay = null,
                              Amount = p.NetPayable,
                              Desciprtion = p.Description,
                              IsActive = p.IsActive,
                              PayStatus = pd != null ? (p.NetPayable == _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(s => s.AmountPaid) ? 1 : 0) : 0,
                              PayStatusView = pd != null ? (_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.ExpenseVoucherCode == p.VoucherCode).Sum(s => s.AmountPaid) > 0 ? 1 : 0) : 0,
                              ExpenseVoucherCode = p.VoucherCode,
                              IsChildCreated = 0
                          }).ToList();

            if (result != null && result.Count > 0)
            {
                var itemToRemove = result.Where(r => r.AmountPaid == r.Amount).ToList();
                if (itemToRemove.Count > 0)
                {
                    foreach (var item in itemToRemove)
                    {
                        result.Remove(item);
                    }
                    //result.RemoveRange(itemToRemove);
                }
            }

            var query = result.GroupBy(o => new { o.VoucherCode, o.VoucherNumber }).Select(o => o.FirstOrDefault()).ToList();

            return query;
        }

        public int UpdateContractBondDetail(List<ContractBondViewModel> bondlist)
        {
            if (bondlist.Count > 0)
            {
                foreach (var model in bondlist)
                {
                    var _ExBond = _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>().FirstOrDefault(c => c.Id == model.Id);
                    if (_ExBond != null)
                    {
                        //_ExBond.DivisionId = model.DivisionId;
                        //_ExBond.ProjectId = model.ProjectId;
                        _ExBond.PartyId = model.PartyId;
                        _ExBond.PartyCode = model.PartyCode;
                        //_ExBond.PartyJobNo = model.PartyJobNo;
                        //_ExBond.ContractBondNo = model.ContractBondNo;
                        //_ExBond.WorkName = model.WorkName;
                        //_ExBond.WorkCodeId = model.WorkCodeId;
                        //_ExBond.EstimatedAmount = model.EstimatedAmount;
                        //_ExBond.ContractBondAmount = model.ContractBondAmount;
                        //_ExBond.StartDate = model.StartDate;
                        //_ExBond.CompletionDate = model.CompletionDate;
                        //_ExBond.ActualCompletionDate = model.ActualCompletionDate;
                        //_ExBond.TimeExtension = model.TimeExtension;
                    }
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }
            }
            return 1;
        }

        public ActionResponseVM SaveCancellationDetail(List<VoucherMasterViewModel> vouchers)
        {
            var rmodel = new ActionResponseVM();
            if (vouchers != null && vouchers.Count > 0)
            {
                if (vouchers[0].VoucherTypeId == 1)
                {
                    foreach (var expv in vouchers)
                    {
                        var _ExpV = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(v => v.VoucherCode == expv.ExVoucherCode);
                        _ExpV.IsActive = false;
                        _ExpV.IsApproved = 0;
                        var history = new ExpenseVoucherHistory
                        {
                            RoleID = _LoginUser.RoleId,
                            VoucherCode = _ExpV.VoucherCode,
                            VoucherType = "EX",
                            Status = FMSConstant.APPROVER_REJECTED, //(int)IsApprovedTypes.Rejected,
                            SendForApprovalTo = null,
                            Remark = expv.Narration,
                            EntryType = "N",
                            IsLastApprover = false,
                            CreatedOn = DateTime.Now.Date,
                            CreatedBy = _LoginUser.UserID
                        };
                        _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherHistory>().Add(history);
                    }
                }
                else
                {
                    foreach (var vcr in vouchers)
                    {
                        var _voucher = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(v => v.VoucherCode == vcr.VoucherCode);
                        _voucher.IsActive = false;
                        _voucher.IsDispatch = null;
                        _voucher.LockID = null;
                        _voucher.ModifiedBy = _LoginUser.UserID;
                        _voucher.ModifiedOn = DateTime.Now;
                        _voucher.Narration = vcr.Narration;

                        var _detailList = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == vcr.VoucherCode).ToList();
                        foreach (var dtl in _detailList)
                        {
                            dtl.IsActive = false;
                            dtl.ModifiedBy = _LoginUser.UserID;
                            dtl.ModifiedOn = DateTime.Now;

                            var _ExpV = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(v => v.VoucherCode == dtl.ExpenseVoucherCode);
                            _ExpV.IsActive = false;
                            _ExpV.IsApproved = 0;
                            var history = new ExpenseVoucherHistory
                            {
                                RoleID = _LoginUser.RoleId,
                                VoucherCode = _ExpV.VoucherCode,
                                VoucherType = "EX",
                                Status = FMSConstant.APPROVER_REJECTED, //(int)IsApprovedTypes.Rejected,
                                SendForApprovalTo = null,
                                Remark = vcr.Narration,
                                EntryType = "N",
                                IsLastApprover = false,
                                CreatedOn = DateTime.Now.Date,
                                CreatedBy = _LoginUser.UserID
                            };
                            _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherHistory>().Add(history);
                        }
                    }
                }
                _fMSUnitOfWork.Save();
                rmodel.Status = "SUCCESS";
            }
            return rmodel;
        }

        public ActionResponseVM SaveExpenseVoucherDeduction(List<DeductionViewModel> deductions)
        {
            var _ReturnType = new ActionResponseVM();
            if (deductions != null && deductions.Count > 0)
            {
                var _ExVoucherId = deductions[0].ExpenseVoucherId;
                var _dlist = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(x => x.ExpenseVoucherId == _ExVoucherId).ToList();
                if (_dlist.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().RemoveRange(_dlist);
                }

                var _ExVDeductionList = new List<ExpenseDeduction>();
                foreach (var item in deductions)
                {
                    var _ExDeduction = new ExpenseDeduction
                    {
                        ExpenseVoucherId = item.ExpenseVoucherId,
                        DeductionAmount = item.DeductionAmount,
                        DeductionMasterId = item.DeductionId,
                        Reason = item.DeductionName,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now,
                        ModifiedBy = _LoginUser.UserID,
                        ModifiedOn = DateTime.Now
                    };
                    _ExVDeductionList.Add(_ExDeduction);
                }
                _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().AddRange(_ExVDeductionList);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }

            _ReturnType.Status = "SUCCESS";
            return _ReturnType;
        }

        public DataSourceResult GetRTGSLockIdListAsDataSource(DataSourceRequest request, RTGSPaymentViewModel model)
        {
            var list = (from cheque in _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>()
                        join branch in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on cheque.BranchId equals branch.branchId
                        let config = _fMSUnitOfWork.DbEntityContext.Set<Configuration>().Where(c => c.ConfigType == "ModeOfPayment" && c.ConfigurationId == cheque.PayModeId).FirstOrDefault()
                        where cheque.PayModeId == 31
                        && (model.Id == 0 || cheque.ID == model.Id)
                        && (model.BankId == null || branch.bankId == model.BankId)
                        && (model.FinancialYearCode == null || cheque.FinancialYearCode == model.FinancialYearCode)
                        && (model.StartDate == null || DbFunctions.TruncateTime(cheque.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate))
                        && (model.EndDate == null || DbFunctions.TruncateTime(cheque.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate))
                        select new RTGSPaymentViewModel
                        {
                            Id = cheque.ID,
                            RTGS_VoucherNo = cheque.VoucherNumber,
                            RTGS_LockId = cheque.LockID,
                            RTGS_ChequeNo = cheque.ChequeNumber,
                            RTGS_ChequeAmount = cheque.ChequeAmount,
                            RTGS_ChequeDate = cheque.ChequeDate,
                            BranchId = cheque.BranchId,
                            BankId = cheque.BranchMaster.bankId,
                            BankCode = branch.Bank_BranchCode,
                            BankName = cheque.BranchMaster.BankMaster.bankName,
                            BranchAddress = cheque.BranchMaster.branchName,
                            Is_RTGS_Dispatched = cheque.IsDispatch,
                            RTGS_Description = cheque.Description,
                            CreatedBy = cheque.CreatedBy,
                            CreatedOn = cheque.CreatedOn,
                            ModifiedBy = cheque.ModifiedBy,
                            ModifiedOn = cheque.ModifiedOn,
                            IsChequePrinted = cheque.IsChequePrinted == null ? false : cheque.IsChequePrinted,
                            ChequeContent = cheque.ChequeContent,
                            ChequePrintDate = cheque.ChequePrintDate,
                            Remarks = cheque.Remarks,
                            PayModeId = cheque.PayModeId,
                            PaymentMode = config != null ? config.ConfigText : "",
                            PayForTypeId = cheque.PayForTypeId,
                            PartyId = cheque.PartyId,
                            PartyCode = cheque.PartyCode,
                            FinancialYearCode = cheque.FinancialYearCode,
                            DispatchNo = cheque.DispatchNo,
                            DispatchDate = cheque.DispatchDate,
                            IsPaidByBank = cheque.IsPaidByBank,
                            BankClearanceDate = cheque.BankClearanceDate
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetRTGSPaymentVoucherAsDataSource(DataSourceRequest request, PaymentVoucherMasterVM model)
        {
            var list = (from pm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        join pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on pm.VendorCode equals pt.PartyId
                        let pd = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(d => d.VoucherCode == pm.VoucherCode)
                        let cfg = _fMSUnitOfWork.DbEntityContext.Set<Configuration>().FirstOrDefault(x => x.ConfigType == "ModeOfPayment" && x.ConfigurationId == pm.ModeOfPaymentCode)
                        where pm.IsActive == true
                        && (model.VoucherCode == 0 || pm.VoucherCode == model.VoucherCode)
                        && (model.PartyId == null || pm.PartyId == model.PartyId)
                        && (model.LockId == null || pm.LockID == model.LockId)
                        && (model.BankId == null || pm.BankCode == model.BankId)
                        && (model.BranchId == null || pm.BranchCode == model.BranchId)
                        && (model.PaymentModeId == null || pm.ModeOfPaymentCode == model.PaymentModeId)
                        && (model.FinancialYearCode == null || pm.FinancialYearCode == model.FinancialYearCode)
                        select new PaymentVoucherMasterVM
                        {
                            VoucherCode = pm.VoucherCode,
                            VoucherNumber = pm.VoucherNumber,
                            VoucherDate = pm.VoucherDate,
                            VendorCompanyCode = pm.VendorCompanyCode,
                            VendorCode = pm.VendorCode,
                            BankId = pm.BankCode,
                            ChequeNumber = pm.ChequeNumber,
                            ChequeDate = pm.ChequeDate,
                            PartyId = pm.PartyId,
                            LedgerId = pm.LedgerId,
                            PaymentModeId = pm.ModeOfPaymentCode,
                            PaymentMode = cfg != null ? cfg.ConfigText : "",
                            BranchLedgerCode = pm.BranchLedgerCode,
                            BranchId = pm.BranchCode,
                            TransactionRefNo = pm.UniqueTransactionNumber,
                            IsDispatched = pm.IsDispatch == null ? false : pm.IsDispatch,
                            IsPaidByBank = pm.IsPaidByBank,
                            LockId = pm.LockID,
                            StatusId = pm.Status != null ? pm.Status : (pm.ModeOfPaymentCode != 31 ? 1 : 0),
                            Status = pm.ModeOfPaymentCode == 31 ? "RTGS" : "CHEQUE/DD",
                            IsActive = pm.IsActive,
                            CreatedBy = pm.CreatedBy,
                            CreatedOn = pm.CreatedOn,
                            ModifiedBy = pm.ModifiedBy,
                            ModifiedOn = pm.ModifiedOn,
                            BankName = pm.BankMaster.bankName,
                            BranchAddress = pm.BranchMaster.branchName,
                            BankCode = pm.BranchMaster.Bank_BranchCode,
                            PartyName = pt.PartyName,
                            PartyCode = pt.PartyCode,
                            ActionType = pm.ModeOfPaymentCode != 31 ? "DISPATCHED" : (pm.LockID > 0 ? "IN-PROCESS" : "INITIATED"), 
                            TotalAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == pm.VoucherCode && v.IsActive==true).Sum(x => x.Amount),
                            PaidAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == pm.VoucherCode && v.IsActive == true).Sum(x => x.AmountPaid)
                        });
            return list?.ToDataSourceResult(request);
        }

        public RTGSPaymentViewModel SaveRTGSChequeDetail(RTGSPaymentViewModel model)
        {
            var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(x => x.ID == model.Id);
            if (_rtgs != null)
            {
                _rtgs.IsDispatch = true;
                _rtgs.ChequeDate = model.RTGS_ChequeDate != null ? model.RTGS_ChequeDate : (model.ChequePrintDate != null ? model.ChequePrintDate : DateTime.Now);
                _rtgs.ChequePrintDate = model.ChequePrintDate != null ? model.ChequePrintDate : DateTime.Now;
                _rtgs.ChequeNumber = model.RTGS_ChequeNo;
                _rtgs.Description = model.RTGS_Description;
                _rtgs.ModifiedBy = _LoginUser.UserID;
                _rtgs.ModifiedOn = DateTime.Now;

                var _payVoucherList = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(p => p.LockID == model.Id).ToList();
                if (_payVoucherList != null && _payVoucherList.Count > 0)
                {
                    _payVoucherList.ForEach(x => x.IsDispatch = true);
                    _payVoucherList.ForEach(x => x.Status = 1);
                }

                var _ExRDM = _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().FirstOrDefault(x => x.VoucherCode == model.Id);
                if(_ExRDM != null)
                {
                    _ExRDM.IsDispatched = true;
                    _ExRDM.ChequeDate = model.RTGS_ChequeDate != null ? model.RTGS_ChequeDate : (model.ChequePrintDate != null ? model.ChequePrintDate : DateTime.Now);
                    _ExRDM.ChequePrintDate = model.ChequePrintDate != null ? model.ChequePrintDate : DateTime.Now;
                    _ExRDM.ChequeNumber = model.RTGS_ChequeNo;
                    _ExRDM.Description = model.RTGS_Description;
                    _ExRDM.ModifiedBy = _LoginUser.UserID;
                    _ExRDM.ModifiedOn = DateTime.Now;
                }

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.Message = "SUCCESS";
            }

            return model;
        }

        public ActionResponseVM SaveRTGSPaymentTransactionReferenceNo(List<PaymentVoucherMasterVM> list)
        {
            var model = new ActionResponseVM();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    var _payVoucher = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(p => p.VoucherCode == item.VoucherCode).FirstOrDefault();
                    _payVoucher.UniqueTransactionNumber = item.TransactionRefNo;
                    _payVoucher.Status = 1;
                    _payVoucher.ModifiedBy = _LoginUser.UserID;
                    _payVoucher.ModifiedOn = DateTime.Now;
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }
                model.Message = "SUCCESS";
            }

            return model;
        }

        public DataSourceResult GetPaymentVouchersForRTGSLock(DataSourceRequest request, PaymentVoucherMasterVM model)
        {
            var list = (from pvm in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
                        join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on pvm.VendorCode equals pat.PartyId
                        let cfg = _fMSUnitOfWork.DbEntityContext.Set<Configuration>().FirstOrDefault(x => x.ConfigType == "ModeOfPayment" && x.ConfigurationId == pvm.ModeOfPaymentCode)
                        where pvm.IsActive == true && pvm.LockID == null && pvm.ModeOfPaymentCode == 31
                        && (model.VoucherCode == 0 || pvm.VoucherCode == model.VoucherCode)
                        && (model.BankId == null || pvm.BankCode == model.BankId)
                        && (model.BranchId == null || pvm.BranchCode == model.BranchId)
                        && (model.StartDate == null || DbFunctions.TruncateTime(pvm.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                        && (model.EndDate == null || DbFunctions.TruncateTime(pvm.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
                        && (model.FinancialYearCode == null || pvm.FinancialYearCode == model.FinancialYearCode)
                        select new PaymentVoucherMasterVM
                        {
                            VoucherCode = pvm.VoucherCode,
                            VoucherNumber = pvm.VoucherNumber,
                            VoucherDate = pvm.VoucherDate,
                            BankId = pvm.BankCode,
                            BranchId = pvm.BranchCode,
                            BankName = pvm.BankMaster.bankName,
                            BranchAddress = pvm.BranchMaster.branchName,
                            BankCode = pvm.BranchMaster.Bank_BranchCode,
                            AccountNo = pvm.BranchMaster.accountNumber,
                            PaymentModeId = pvm.ModeOfPaymentCode,
                            PaymentMode = cfg != null ? cfg.ConfigText : "",
                            IsPaidByBank = false,
                            VendorCode = pvm.VendorCode,
                            PartyId = pvm.PartyId,
                            PartyName = pat.PartyName,
                            PartyCode = pat.PartyCode,
                            IsDispatched = false,
                            IsActive = pvm.IsActive,
                            StatusId = 0,
                            Status = pvm.ModeOfPaymentCode == 31 ? "RTGS" : "CHEQUE/DD",
                            TotalAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode && x.IsActive == true).Sum(s => s.Amount.Value),
                            PaidAmount = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.VoucherCode == pvm.VoucherCode && x.IsActive == true).Sum(s => s.AmountPaid.Value),
                            FinancialYearCode = pvm.FinancialYearCode,
                            ActionType = "INITIATE"
                        });
            return list?.ToDataSourceResult(request);
        }

        public ActionResponseVM LockRTGSPaymentVouchersList(List<PaymentVoucherMasterVM> list)
        {
            var model = new ActionResponseVM();

            var _DispatchMaster = new PaymentDispatchMaster();
            var _CIRD = new ChequeIssueRTGSDispatch();
            decimal? _totalAmount = 0;
            if (list != null && list.Count() > 0)
            {
                var _DispatchedVoucherList = list.Where(m => m.IsDispatched == true).ToList();
                if (_DispatchedVoucherList != null && _DispatchedVoucherList.Count > 0)
                {
                    var totalAmount = _DispatchedVoucherList.Sum(m => m.PaidAmount);
                    _totalAmount = totalAmount;
                    _DispatchMaster.PayAmount = totalAmount;
                }
                // Generate Lock Id
                {
                    #region Get Voucher Number By Module
                    //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ChequeIssueRTGSCode);
                    //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
                    //{
                    //    _DispatchMaster.VoucherNumber = documentNumberingScheme.DocumentNumber;
                    //    _CIRD.VoucherNumber = documentNumberingScheme.DocumentNumber;
                    //    documentNumberingScheme.DocCurrNo++;
                    //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
                    //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, _LoginUser.UserID);
                    //}

                    var _DocumentInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.RTGS_CHEQUE);
                    if (_DocumentInfo != null && !string.IsNullOrEmpty(_DocumentInfo.DocumentNo))
                    {
                        _DispatchMaster.VoucherNumber = _DocumentInfo.DocumentNo;
                        _CIRD.VoucherNumber = _DocumentInfo.DocumentNo;
                    }
                    #endregion

                    int _ExRTGSLockNo = 0;
                    int _ExDispatchLockNo = 0;
                    var date = DateTime.Now;
                    var _ExRTGS = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().Where(x => DbFunctions.TruncateTime(x.CreatedOn) == DbFunctions.TruncateTime(date) && x.PayModeId == 31).OrderByDescending(o => o.ID).FirstOrDefault();
                    if (_ExRTGS != null)
                    {
                        var prevLockId = _ExRTGS.LockID;
                        if (prevLockId != null && !string.IsNullOrEmpty(prevLockId))
                        {
                            _ExRTGSLockNo = Convert.ToInt32(prevLockId.Split('-')[1], CultureInfo.CurrentCulture);
                        }
                    }
                    var _DispatchedCheque = _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().Where(x => DbFunctions.TruncateTime(x.CreatedOn) == DbFunctions.TruncateTime(date) && x.PayModeId == 31).OrderByDescending(o => o.Id).FirstOrDefault();
                    if (_DispatchedCheque != null)
                    {
                        var prevLockId = _DispatchedCheque.LockId;
                        if (prevLockId != null && !string.IsNullOrEmpty(prevLockId))
                        {
                            _ExDispatchLockNo = Convert.ToInt32(prevLockId.Split('-')[1], CultureInfo.CurrentCulture);
                        }
                    }

                    _CIRD.LockID = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (_ExRTGSLockNo + 1);
                    _CIRD.IsDispatch = false;
                    _CIRD.PayModeId = 31;
                    _CIRD.PayForTypeId = null;
                    _CIRD.ChequeAmount = _totalAmount;
                    _CIRD.ChequeDate = DateTime.Now;
                    _CIRD.BranchId = _DispatchedVoucherList[0].BranchId;
                    _CIRD.Description = null;
                    _CIRD.StatusId = 1;
                    _CIRD.Remarks = null;
                    _CIRD.CreatedBy = _LoginUser.UserID;
                    _CIRD.CreatedOn = DateTime.Now;
                    _CIRD.FinancialYearCode = _DispatchedVoucherList[0].FinancialYearCode;
                    _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().Add(_CIRD);

                    _DispatchMaster.LockId = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (_ExDispatchLockNo + 1);
                    _DispatchMaster.IsDispatched = false;
                    _DispatchMaster.PayModeId = 31;
                    _DispatchMaster.PayForTypeId = null;
                    _DispatchMaster.PayAmount = _totalAmount;
                    _DispatchMaster.DispatchDate = DateTime.Now;
                    _DispatchMaster.BranchId = _DispatchedVoucherList[0].BranchId;
                    _DispatchMaster.Description = null;
                    _DispatchMaster.StatusId = 1;
                    _DispatchMaster.Remarks = null;
                    _DispatchMaster.CreatedBy = _LoginUser.UserID;
                    _DispatchMaster.CreatedOn = DateTime.Now;
                    _DispatchMaster.FinancialYearCode = _DispatchedVoucherList[0].FinancialYearCode;

                    _fMSUnitOfWork.DbEntityContext.Set<PaymentDispatchMaster>().Add(_DispatchMaster);
                    _fMSUnitOfWork.Save();


                    //foreign key
                    var _rtgsLockId = _CIRD.LockID;
                    int _lokid = _CIRD.ID;
                    model.ReturnType = _rtgsLockId;
                    _DispatchedVoucherList.ForEach(x => x.LockId = _lokid);

                    var _PaymentMasterList = new List<PaymentVoucherVendorMaster>();
                    foreach (var pvvm in _DispatchedVoucherList)
                    {
                        var _payMaster = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(m => m.VoucherCode == pvvm.VoucherCode);
                        _payMaster.LockID = _lokid;
                        _payMaster.Status = 2;
                        _payMaster.IsDispatch = false;
                        _PaymentMasterList.Add(_payMaster);
                    }
                    //to do
                    var _rtgs = new RTGSDispatchMaster
                    {
                        VoucherCode = _lokid,
                        VoucherNumber = _CIRD.VoucherNumber,
                        VoucherDate = DateTime.Now,
                        LockId = ((DateTime.Now.ToString("dd-MM-yyyy", cultures)).Replace("-", "")) + "-" + (_ExDispatchLockNo + 1),
                        ChequeAmount = _totalAmount,
                        AmountInWords = Utility.ConvertNumberIntoWords((long)_totalAmount),
                        ChequeDate = DateTime.Now,
                        IsDispatched = false,
                        StatusId = 1,
                        PaymentModeId = 31,
                        BankId = _DispatchedVoucherList[0].BankId,
                        BranchId = _DispatchedVoucherList[0].BranchId,
                        FinancialYearCode = _DispatchedVoucherList[0].FinancialYearCode,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().Add(_rtgs);

                    _fMSUnitOfWork.Save();

                    model.Message = "SUCCESS";
                    model.TypeId = 1;
                }

            }

            return model;
        }

        public ChequeDispatchViewModel SavePartyChequeStatus(ChequeDispatchViewModel model)
        {
            if (!string.IsNullOrEmpty(model.ActionType))
            {
                var _payMaster = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(m => m.VoucherCode == model.PyVoucherCode);
                if (model.ActionType.ToUpper() == "PRINT_STATUS")
                {
                    _payMaster.IsDispatch = _payMaster.IsDispatch == true ? false : true;
                    _payMaster.ModifiedOn = DateTime.Now;
                    _payMaster.ModifiedBy = _LoginUser.UserID;
                    model.Message = "SUCCESS";
                }
                else if (model.ActionType.ToUpper() == "CLEARANCE_DATE")
                {
                    _payMaster.BankClearanceDate = model.BankClearanceDate;
                    _payMaster.IsPaidByBank = true;
                    _payMaster.ModifiedOn = DateTime.Now;
                    _payMaster.ModifiedBy = _LoginUser.UserID;
                    model.Message = "SUCCESS";
                }
                else if (model.ActionType.ToUpper() == "CHEQUE_NUMBER")
                {
                    _payMaster.ChequeNumber = model.ChequeNumber;
                    _payMaster.ModifiedOn = DateTime.Now;
                    _payMaster.ModifiedBy = _LoginUser.UserID;
                    model.Message = "SUCCESS";
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
            return model;
        }

        public ResponseViewModel SaveLockedPyVoucherList(List<PaymentVoucherMasterVM> pylist)
        {
            var _response = new ResponseViewModel();
            if (pylist != null && pylist.Count > 0)
            {
                decimal? totalAmountCredit = 0;
                decimal? totalAmountDebit = 0;
                foreach (var item in pylist)
                {
                    var _pyVoucherDetails = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.VoucherCode == item.VoucherCode && v.IsActive == true).ToList();
                    if (item.ActionType == "ADDED")
                    {
                        var paymentVoucher = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetByOptions(xc => xc.VoucherCode == item.VoucherCode);
                        paymentVoucher.LockID = item.LockId;
                        paymentVoucher.IsDispatch = false;
                        paymentVoucher.Status = 2;
                        _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVendorVoucherMaster(paymentVoucher, _LoginUser.UserID);
                        totalAmountCredit = totalAmountCredit + _pyVoucherDetails.Sum(m => m.AmountPaid);
                    }

                    if (item.ActionType == "REMOVED")
                    {
                        var paymentVoucher = _fMSUnitOfWork.PaymentVoucherVendorRepository.GetByOptions(xc => xc.VoucherCode == item.VoucherCode);
                        paymentVoucher.IsDispatch = null;
                        paymentVoucher.LockID = null;
                        paymentVoucher.Status = null;
                        _fMSUnitOfWork.PaymentVoucherVendorRepository.SavePaymentVendorVoucherMaster(paymentVoucher, _LoginUser.UserID);
                        totalAmountDebit = totalAmountDebit + _pyVoucherDetails.Sum(m => m.AmountPaid);
                    }
                    _fMSUnitOfWork.Save();
                }

                if (pylist[0].LockId > 0)
                {
                    var _rtgsId = pylist[0].LockId;
                    var chequeDetails = _fMSUnitOfWork.ChequeIssueRTGSDispatchRepository.GetByOptions(xc => xc.ID == _rtgsId);
                    if (chequeDetails != null)
                    {
                        chequeDetails.ChequeAmount = (chequeDetails.ChequeAmount - totalAmountDebit) + totalAmountCredit;
                        _fMSUnitOfWork.PaymentVoucherVendorRepository.SaveChequeIssueRTGSDispatch(chequeDetails, _LoginUser.UserID);
                        //to do
                        var _ExRTGS = _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().FirstOrDefault(r => r.VoucherCode == _rtgsId);
                        if(_ExRTGS != null)
                        {
                            var _TotalChequeAmount = (chequeDetails.ChequeAmount - totalAmountDebit) + totalAmountCredit;
                            _ExRTGS.ChequeAmount = _TotalChequeAmount;
                            _ExRTGS.ModifiedBy = _LoginUser.UserID;
                            _ExRTGS.ModifiedOn = DateTime.Now;
                            _ExRTGS.AmountInWords = Utility.ConvertNumberIntoWords((long)_TotalChequeAmount);
                        }
                        _fMSUnitOfWork.Save();
                    }
                    else
                    {
                        _response.Status = Convert.ToString(ReturnType.Failed, cultures);  //ReturnType.Failed.ToString();
                        _response.Message = ValidationMessages.Failed;
                    }
                }
                else
                {
                    _response.Status = Convert.ToString(ReturnType.Failed, cultures);  //ReturnType.Failed.ToString();
                    _response.Message = ValidationMessages.Failed;
                }

                _response.Status = Convert.ToString(ReturnType.Saved, cultures);  //ReturnType.Saved.ToString();
                _response.Message = ValidationMessages.Saved;
            }
            return _response;
        }

        public ResponseViewModel SaveRTGSChequeStatusInfo(RTGSPaymentViewModel model)
        {
            var _response = new ResponseViewModel();
            var _cheque = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(c => c.ID == model.Id);
            var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().FirstOrDefault(c => c.VoucherCode == model.Id);
            if (model.ActionType.ToUpper() == "CHEQUE_STATUS")
            {
                if (_cheque != null)
                {
                    _cheque.ChequeNumber = model.RTGS_ChequeNo;
                    _cheque.ChequeDate = model.RTGS_ChequeDate == null ? (_cheque.ChequeDate == null ? (model.ChequePrintDate == null ? DateTime.Now : model.ChequePrintDate) : _cheque.ChequeDate) : model.RTGS_ChequeDate;
                    _cheque.ChequePrintDate = model.ChequePrintDate == null ? (_cheque.ChequePrintDate == null ? DateTime.Now : _cheque.ChequePrintDate) : model.ChequePrintDate;
                    _cheque.Description = string.IsNullOrEmpty(model.RTGS_Description) ? _cheque.Description : model.RTGS_Description;
                    _cheque.ModifiedBy = _LoginUser.UserID;
                    _cheque.ModifiedOn = DateTime.Now;
                    _response.Message = "SUCCESS";
                }

                if (_rtgs != null)
                {
                    _rtgs.ChequeNumber = model.RTGS_ChequeNo;
                    _rtgs.ChequeDate = model.RTGS_ChequeDate == null ? (_rtgs.ChequeDate == null ? (model.ChequePrintDate == null ? DateTime.Now : model.ChequePrintDate) : _rtgs.ChequeDate) : model.RTGS_ChequeDate;
                    _rtgs.ChequePrintDate = model.ChequePrintDate == null ? (_rtgs.ChequePrintDate == null ? DateTime.Now : _rtgs.ChequePrintDate) : model.ChequePrintDate;
                    _rtgs.Description = string.IsNullOrEmpty(model.RTGS_Description) ? _rtgs.Description : model.RTGS_Description;
                    _rtgs.ModifiedBy = _LoginUser.UserID;
                    _rtgs.ModifiedOn = DateTime.Now;
                    _response.Message = "SUCCESS";
                }
                if(_cheque != null || _rtgs != null)
                {
                    var _PyVoucherList = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(x => x.LockID == model.Id && x.IsActive==true).ToList();
                    if(_PyVoucherList != null && _PyVoucherList.Count > 0)
                    {
                        _PyVoucherList.Each(x => x.Status = 1);
                        _PyVoucherList.Each(x => x.IsDispatch = true);
                    }
                }
            }
            if (model.ActionType.ToUpper() == "PRINT_STATUS")
            {
                if (_cheque != null)
                {
                    _cheque.IsChequePrinted = _cheque.IsChequePrinted == true ? false : true;
                    _response.Message = "SUCCESS";
                }
                if (_rtgs != null)
                {
                    _rtgs.IsChequePrinted = _rtgs.IsChequePrinted == true ? false : true;
                    _response.Message = "SUCCESS";
                }
            }
            if (model.ActionType.ToUpper() == "DISPATCH_STATUS")
            {
                if (_cheque != null)
                {
                    _cheque.DispatchNo = model.DispatchNo == null ? _cheque.DispatchNo : model.DispatchNo;
                    _cheque.DispatchDate = _cheque.DispatchDate == null ? (model.DispatchDate == null ? DateTime.Now : model.DispatchDate) : _cheque.DispatchDate;
                    _cheque.BankClearanceDate = model.BankClearanceDate == null ? _cheque.BankClearanceDate : model.BankClearanceDate;
                    _cheque.IsPaidByBank = model.BankClearanceDate != null ? true : false;
                    _cheque.Description = string.IsNullOrEmpty(model.RTGS_Description) ? _cheque.Description : model.RTGS_Description;
                    _cheque.ModifiedBy = _LoginUser.UserID;
                    _cheque.ModifiedOn = DateTime.Now;
                    _response.Message = "SUCCESS";
                }
                if (_rtgs != null)
                {
                    _rtgs.DispatchNo = model.DispatchNo == null ? _rtgs.DispatchNo : model.DispatchNo;
                    _rtgs.DispatchDate = model.DispatchDate == null ? _rtgs.DispatchDate : model.DispatchDate;
                    _rtgs.BankClearanceDate = model.BankClearanceDate == null ? _rtgs.BankClearanceDate : model.BankClearanceDate;
                    _rtgs.IsPaidByBank = model.BankClearanceDate != null ? true : false;
                    _rtgs.Description = string.IsNullOrEmpty(model.RTGS_Description) ? _rtgs.Description : model.RTGS_Description;
                    _rtgs.ModifiedBy = _LoginUser.UserID;
                    _rtgs.ModifiedOn = DateTime.Now;
                    _response.Message = "SUCCESS";
                }
            }

            _fMSUnitOfWork.DbEntityContext.SaveChanges();
            return _response;
        }

        #endregion
    }
}
