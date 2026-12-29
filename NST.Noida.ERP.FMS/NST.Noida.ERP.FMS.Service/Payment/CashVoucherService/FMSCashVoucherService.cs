using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using static NST.Noida.ERP.FMS.ViewModel.DNSModuleNames;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSCashVoucherService : FMSService, IFMSCashVoucherService
    {
        private IFMSSetupService _fmsSetupService;
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSCashVoucherService(IFMSSetupService fMSSetupService)
        {
            _fmsSetupService = fMSSetupService;
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }

        public DataSourceResult GetCashPaymentDetailAsDataSource(DataSourceRequest request, CashVoucherViewModel vouchers)
        {
            var list = (from cv in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>()
                        join cvd in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherDetail>() on cv.VoucherCode equals cvd.VoucherCode
                        from pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(c=>c.PartyId==cvd.VendorCode).DefaultIfEmpty()
                        from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().Where(w => w.WorkId == cvd.WorkCodeId).DefaultIfEmpty()
                        from dv in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == cv.DivisionId).DefaultIfEmpty()
                        from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(l => l.LedgerId == cvd.AccountHeadCode).DefaultIfEmpty()
                        let apvr = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(a => a.UserRefId == cv.ApprovedBy)
                        where (vouchers.VoucherCode == 0 || cv.VoucherCode == vouchers.VoucherCode)
                        && (vouchers.DivisionId == null || cv.DivisionId == vouchers.DivisionId)
                        && (vouchers.WorkCodeId == null || cvd.WorkCodeId == vouchers.WorkCodeId)
                        && (vouchers.VendorCode == null || cvd.VoucherCode == vouchers.VendorCode)
                        && (vouchers.FinancialYearCode == null || cv.FinancialYearCode == vouchers.FinancialYearCode)
                        && (vouchers.StartDate == null || DbFunctions.TruncateTime(cv.VoucherDate) >= DbFunctions.TruncateTime(vouchers.StartDate))
                        && (vouchers.EndDate == null || DbFunctions.TruncateTime(cv.VoucherDate) <= DbFunctions.TruncateTime(vouchers.EndDate))
                        select new CashVoucherViewModel
                        {
                            ID = cvd.ID,
                            VoucherCode = cv.VoucherCode,
                            VoucherNumber = cv.VoucherNumber,
                            VoucherDate = cv.VoucherDate,
                            DivisionId = cv.DivisionId,
                            Division = dv.DivisionName,
                            Description = cv.Description,
                            RefVoucherCode = cv.RefVoucherCode,
                            VendorCode = cvd.VendorCode,
                            VendorName = pt != null ? pt.PartyName : "",
                            Status = cv.Status,
                            IsActive = cv.IsActive,
                            EntryDate = cv.EntryDate,
                            FinancialYearCode = cv.FinancialYearCode,
                            RegisterNo = cv.RegisterNo,
                            AccountCategoryCode = cvd.AccountCategoryCode,
                            AccountHeadCode = cvd.AccountHeadCode,
                            AccountHead = lzr.LedgerName,
                            WorkCodeId = cvd.WorkCodeId,
                            WorkCode = wc.WorkCodeId,
                            WorkCodeDescription = wc != null ? wc.WorkCodeDescription : "",
                            Debit = cvd.Debit,
                            Credit = cvd.Credit,
                            OpeningBalance = cv.OpeningBalance,
                            ClosingBalance = cv.ClosingBalance,
                            IsActiveM = cv.IsActive,
                            IsActiveD = cvd.IsActive,
                            ApprovedBy = cv.ApprovedBy,
                            ApproverName = apvr != null ? apvr.FullName : "",
                            UserRefId = _LoginUser.UserID
                        }).OrderByDescending(o=>o.VoucherCode);

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetCashVoucherDetailAsDataSource(DataSourceRequest request, CashVoucherViewModel vouchers)
        {
            var list = (from cv in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>()
                        join cvd in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherDetail>() on cv.VoucherCode equals cvd.VoucherCode
                        join pt in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on cvd.VendorCode equals pt.PartyId
                        from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().Where(w => w.WorkId == cvd.WorkCodeId).DefaultIfEmpty()
                        from dv in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == cv.DivisionId).DefaultIfEmpty()
                        from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(l => l.LedgerId == cvd.AccountHeadCode).DefaultIfEmpty()
                        let apvr = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(a=>a.UserRefId==cv.ApprovedBy)
                        where (vouchers.VoucherCode == 0 || cv.VoucherCode == vouchers.VoucherCode)
                        && (vouchers.DivisionId == null || cv.DivisionId == vouchers.DivisionId)
                        && (vouchers.WorkCodeId == null || cvd.WorkCodeId == vouchers.WorkCodeId)
                        && (vouchers.VendorCode == null || cvd.VoucherCode == vouchers.VendorCode)
                        && (vouchers.FinancialYearCode == null || cv.FinancialYearCode == vouchers.FinancialYearCode)
                        && (vouchers.StartDate == null || DbFunctions.TruncateTime(cv.VoucherDate) >= DbFunctions.TruncateTime(vouchers.StartDate))
                        && (vouchers.EndDate == null || DbFunctions.TruncateTime(cv.VoucherDate) <= DbFunctions.TruncateTime(vouchers.EndDate))
                        select new CashVoucherViewModel
                        {
                            ID = cvd.ID,
                            VoucherCode = cv.VoucherCode,
                            VoucherNumber = cv.VoucherNumber,
                            VoucherDate = cv.VoucherDate,
                            DivisionId = cv.DivisionId,
                            Division = dv.DivisionName,
                            Description = cv.Description,
                            RefVoucherCode = cv.RefVoucherCode,
                            VendorCode = cvd.VendorCode,
                            VendorName = pt.PartyName,
                            Status = cv.Status,
                            EntryDate = cv.EntryDate,
                            FinancialYearCode = cv.FinancialYearCode,
                            RegisterNo = cv.RegisterNo,
                            AccountCategoryCode = cvd.AccountCategoryCode,
                            AccountHeadCode = cvd.AccountHeadCode,
                            AccountHead = lzr.LedgerName,
                            WorkCodeId = cvd.WorkCodeId,
                            WorkCode = wc.WorkCodeId,
                            WorkCodeDescription = wc.WorkCodeDescription,
                            Debit = cvd.Debit,
                            Credit = cvd.Credit,
                            OpeningBalance = cv.OpeningBalance,
                            ClosingBalance = cv.ClosingBalance,
                            ApprovedBy = cv.ApprovedBy,
                            ApproverName = apvr != null ? apvr.FullName : "",
                            UserRefId = _LoginUser.UserID
                        }).OrderByDescending(o=>o.VoucherCode);

            return list?.ToDataSourceResult(request);
        }

        public CashVoucherMasterVM SaveCashVoucherDetail(CashVoucherMasterVM voucher)
        {
            //Get Voucher Number By Module
            if (voucher.VoucherNumber == null)
            {
                //var _DNS = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.CashVoucher);
                //if (_DNS != null && !string.IsNullOrEmpty(_DNS.DocumentNumber))
                //{
                //    voucher.VoucherNumber = _DNS.DocumentNumber;
                //    _DNS.DocCurrNo++;
                //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(_DNS);
                //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, _LoginUser.UserID);
                //}

                var _NumenclatureInfo = _fmsSetupService.GetNamingConventionCodeByModuleName(ERPDocument.CASH_VOUCHER);
                if (_NumenclatureInfo != null && !string.IsNullOrEmpty(_NumenclatureInfo.DocumentNo))
                {
                    voucher.VoucherNumber = _NumenclatureInfo.DocumentNo;
                }
            }

            var _CashVoucher = mapper.Map<CashVoucherMaster>(voucher);
            _CashVoucher.CreatedBy = _LoginUser.UserID;
            _CashVoucher.CreatedOn = DateTime.Now;
            _CashVoucher.CashVoucherDetails = mapper.Map<List<CashVoucherDetail>>(voucher.CashVoucherDetails);
            _CashVoucher.CashVoucherDetails.Each(x => x.CreatedBy = _LoginUser.UserID);
            _CashVoucher.CashVoucherDetails.Each(y => y.CreatedOn = DateTime.Now);

            decimal? _debit = 0;
            decimal? _credit = 0;
            foreach (var cvd in _CashVoucher.CashVoucherDetails)
            {
                decimal? dr = cvd.Debit == null ? 0 : cvd.Debit;
                decimal? cr = cvd.Credit == null ? 0 : cvd.Credit;
                _debit = _debit + dr;
                _credit = _credit + cr;
            }

            var _ExLastVoucher = _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>().OrderByDescending(x => x.VoucherCode).FirstOrDefault();
            if(_ExLastVoucher != null)
            {
                _CashVoucher.OpeningBalance = _ExLastVoucher.ClosingBalance;
                _CashVoucher.ClosingBalance = _ExLastVoucher.ClosingBalance + _credit - _debit;
            }
            else
            {
                //_CashVoucher.OpeningBalance = 0;// _ExLastVoucher.ClosingBalance;
                _CashVoucher.ClosingBalance = _credit - _debit;
            }

            _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>().Add(_CashVoucher);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();

            voucher.VoucherNumber = _CashVoucher.VoucherNumber;
            return voucher;
        }

        public CashVoucherViewModel UpdateCashPaymentAndBalance(CashVoucherViewModel vouchers)
        {
            if (vouchers.ActionType.ToUpperInvariant() == "STATUS")
            {
                var _ExCM = _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>().FirstOrDefault(x=>x.VoucherCode==vouchers.VoucherCode);
                if(_ExCM != null)
                {
                    _ExCM.Status = _ExCM.Status == 1 ? 0 : 1;
                    _ExCM.IsActive = _ExCM.IsActive == true ? false : true;
                }

                var _ExCD = _fMSUnitOfWork.DbEntityContext.Set<CashVoucherDetail>().Where(x => x.VoucherCode == vouchers.VoucherCode).ToList();
                if(_ExCD != null && _ExCD.Count > 0)
                {
                    foreach(var py in _ExCD)
                    {
                        py.IsActive = py.IsActive == true ? false : true;
                    }
                }

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                vouchers.Message = "SUCCESS";
            }
            if (vouchers.ActionType.ToUpperInvariant() == "CASH_INFO")
            {
                var _ExCM = _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>().FirstOrDefault(x => x.VoucherCode == vouchers.VoucherCode);
                if (_ExCM != null)
                {
                    _ExCM.VoucherDate = vouchers.VoucherDate;
                }

                var _ExCD = _fMSUnitOfWork.DbEntityContext.Set<CashVoucherDetail>().Where(x => x.VoucherCode == vouchers.VoucherCode).FirstOrDefault();
                if (_ExCD != null)
                {
                    _ExCD.Debit = vouchers.Debit;
                    _ExCD.Credit = vouchers.Credit;
                    _ExCD.VendorCode = vouchers.VendorCode == null ? _ExCD.VendorCode : vouchers.VendorCode;
                    _ExCD.Description = vouchers.Description;
                }

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                vouchers.Message = "SUCCESS";
            }
            if (vouchers.ActionType.ToUpperInvariant() == "UPDATE_BALANCE")
            {
                vouchers = UpdateCashBalanceInfo(vouchers);
            }
            
            return vouchers;
        }

        private CashVoucherViewModel UpdateCashBalanceInfo(CashVoucherViewModel vouchers)
        {
            if(vouchers.StartDate != null && vouchers.EndDate != null)
            {
                var list = (from cv in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>()
                            join cvd in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherDetail>() on cv.VoucherCode equals cvd.VoucherCode
                            where cv.IsActive == true && cv.Status == 1 && cvd.IsActive == true
                            && (vouchers.FinancialYearCode == null || cv.FinancialYearCode == vouchers.FinancialYearCode)
                            && (vouchers.StartDate == null || DbFunctions.TruncateTime(cv.VoucherDate) >= DbFunctions.TruncateTime(vouchers.StartDate))
                            && (vouchers.EndDate == null || DbFunctions.TruncateTime(cv.VoucherDate) <= DbFunctions.TruncateTime(vouchers.EndDate))
                            select new CashVoucherViewModel
                            {
                                ID = cvd.ID,
                                VoucherCode = cv.VoucherCode,
                                VoucherNumber = cv.VoucherNumber,
                                VoucherDate = cv.VoucherDate,
                                DivisionId = cv.DivisionId,
                                Description = cv.Description,
                                RefVoucherCode = cv.RefVoucherCode,
                                VendorCode = cvd.VendorCode,
                                Status = cv.Status,
                                IsActive = cv.IsActive,
                                EntryDate = cv.EntryDate,
                                FinancialYearCode = cv.FinancialYearCode,
                                RegisterNo = cv.RegisterNo,
                                AccountCategoryCode = cvd.AccountCategoryCode,
                                AccountHeadCode = cvd.AccountHeadCode,
                                WorkCodeId = cvd.WorkCodeId,
                                Debit = cvd.Debit,
                                Credit = cvd.Credit,
                                OpeningBalance = cv.OpeningBalance,
                                ClosingBalance = cv.ClosingBalance,
                                IsActiveM = cv.IsActive,
                                IsActiveD = cvd.IsActive
                            }).OrderBy(o => o.VoucherCode).ToList();
                if (list != null && list.Count > 0)
                {
                    var _opening = list.FirstOrDefault().OpeningBalance;
                    var _closing = list.FirstOrDefault().ClosingBalance;
                    foreach (var item in list.Select((value, i) => new { i, value }))
                    {
                        var py = item.value;
                        var _i = item.i;
                        var _credit = py.Credit == null ? 0 : py.Credit;
                        var _debit = py.Debit == null ? 0 : py.Debit;
                        if (_i == 0)
                        {
                            py.ClosingBalance = py.OpeningBalance + _credit - _debit;
                        }
                        else
                        {
                            py.OpeningBalance = list[_i - 1].ClosingBalance;
                            py.ClosingBalance = list[_i - 1].ClosingBalance + _credit - _debit;
                        }
                        var _ExCPy = _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>().FirstOrDefault(x => x.VoucherCode == py.VoucherCode);
                        _ExCPy.OpeningBalance = py.OpeningBalance;
                        _ExCPy.ClosingBalance = py.ClosingBalance;
                    }

                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    vouchers.Message = "SUCCESS";
                }
                else
                {
                    vouchers.Message = "NOT EXIST";
                }
            }
            return vouchers;
        }
    }
}
