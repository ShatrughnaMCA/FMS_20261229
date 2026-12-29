using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSAccountClosureService : FMSService, IFMSAccountClosureService
    {
        public List<AccountClosureTransVM> GetAccountClosureAccounts(object[] parameters)
        {
            var accountClousreTrans = new List<AccountClosureTransVM>();
            var details = new List<AccountClosureTransVM>();

            string spQuery = "[FMS].[USP_GetProfitandLossReport] {0}, {1}, {2}, {3}, {4}, {5}, {6}";
            var financialYear = _fMSUnitOfWork.FinancialYearRepository.GetAll(m => m.FYStartDate.Year == DateTime.Now.Year).ToList();
            var pnlData = mapper.Map<List<PnLVM>>(_fMSUnitOfWork.USPGetProfitandLossReportResultRepository.ExecuteQuery(spQuery, parameters).ToList());
            var accountClousre = GetAll<AccountClosureVM, AccountClosure>(m => m.FinancialYear.FYStartDate.Year == DateTime.Now.Year);

            if (accountClousre.Count() > 0)
            {
                int accountClosureId = accountClousre.FirstOrDefault().AccountClosureId;
                accountClousreTrans = GetAll<AccountClosureTransVM, AccountClosureTran>(m => m.AccountClosureId == accountClosureId);

                var closureDetails = (from acctclosure in accountClousre

                                      join acctclosuretrans in accountClousreTrans on acctclosure.AccountClosureId equals acctclosuretrans.AccountClosureId into _acctclosuretrans
                                      from acctclosuretransOuter in _acctclosuretrans.DefaultIfEmpty()

                                      join year in financialYear on acctclosure.ClosureYearId equals year.Id
                                      select new
                                      {
                                          AccountId = acctclosuretransOuter != null ? acctclosuretransOuter.AccountId : 0,
                                          acctclosure.ClosureYearId,
                                          acctclosure.AccountClosureId,
                                          AccountClosureTransId = acctclosuretransOuter != null ? acctclosuretransOuter.AccountClosureTransId : 0,
                                          IsVerified = acctclosuretransOuter != null ? acctclosuretransOuter.IsVerified : false,
                                          acctclosure.IsApproved,
                                          acctclosure.ClosureDate,
                                      }).ToList();

                if (closureDetails != null && closureDetails.Count() > 0)
                {
                    int closureId = closureDetails.FirstOrDefault(m => (m.IsApproved == false) && m.ClosureDate == null) != null ? closureDetails.FirstOrDefault(m => m.IsApproved == false && m.ClosureDate == null).AccountClosureId : 0;
                    if (closureId > 0)
                    {
                        details = (from pnl in pnlData
                                   join acctclosuredet in closureDetails on pnl.PrimaryAccountId equals acctclosuredet.AccountId into _acctclosuredet
                                   from acctclosuredetOuter in _acctclosuredet.DefaultIfEmpty()
                                   select new AccountClosureTransVM
                                   {
                                       AccountHead = pnl.AccountHead,
                                       AccountClosureId = closureId,
                                       PrimaryAccount = pnl.PrimaryAccount,
                                       PrimaryAccountId = pnl.PrimaryAccountId,
                                       ScheduleNumber = pnl.ScheduleNumber,
                                       IsVerified = acctclosuredetOuter != null ? acctclosuredetOuter.IsVerified : false,
                                       LedgerAmount = pnl.CurrentYearLedgerAmount,
                                       AccountClosureTransId = acctclosuredetOuter != null ? acctclosuredetOuter.AccountClosureTransId : 0,
                                   }).ToList();
                    }
                }
            }
            return details;
        }

        public ActionResponseVM SaveVerifiedAccounts(List<AccountClosureTransVM> accountClosureTransVM, int UserId)
        {
            var errorVM = new ActionResponseVM();

            int? accountClosureId = accountClosureTransVM.FirstOrDefault().AccountClosureId;
            if (accountClosureId > 0)
            {
                var accountclosure = _fMSUnitOfWork.AccountClosureRepository.GetByOptions(m => m.AccountClosureId == accountClosureId);
                foreach (var item in accountClosureTransVM)
                {
                    var trans = _fMSUnitOfWork.AccountClosureTranRepository.GetByOptions(m => m.AccountClosureId == item.AccountClosureId && m.AccountClosureTransId == item.AccountClosureTransId);
                    item.AccountClosureId = accountClosureId;
                    item.AccountId = item.PrimaryAccountId;
                    _fMSUnitOfWork.AccountClosureRepository.SaveAccountClosureTrans(mapper.Map<AccountClosureTran>(item), UserId);
                    _fMSUnitOfWork.Save();

                    errorVM.Message = "accounts has been verified successfully.";
                    errorVM.Status = ReturnType.Saved.ToString();
                }
            }
            else
            {
                errorVM.Message = "accounts not verified.";
                errorVM.Status = ReturnType.Failed.ToString();
            }
            return errorVM;
        }

        public bool SubmitAccountClosure(AccountClosureVM accountClosureVM, int UserId)
        {
            var flag = false;
            var accountclosure = _fMSUnitOfWork.AccountClosureRepository.GetByOptions(m => m.AccountClosureId == accountClosureVM.AccountClosureId);
            if (accountClosureVM != null)
            {
                var accountClousreTrans = _fMSUnitOfWork.AccountClosureTranRepository.GetByOptions(m => m.AccountClosureId == accountClosureVM.AccountClosureId && m.IsVerified == true);
                if (accountClousreTrans != null)
                {
                    accountclosure.ClosureDate = DateTime.Now;
                    accountclosure.IsApproved = true;

                    if (accountclosure.IsApproved == true)
                    {
                        //update financial year
                        int? currentFinancialYearId = UpdateFinancialYear();

                        //insert coa details of closure accounts
                        SaveFinancialYearOB(currentFinancialYearId, FMSConstant.ACCOUNT_CATEGORY_LIABILITY, UserId); //Liabilities and Provisions
                        SaveFinancialYearOB(currentFinancialYearId, FMSConstant.ACCOUNT_CATEGORY_ASSETS, UserId);// Assets
                    }

                    _fMSUnitOfWork.Save();
                }
            }
            return flag;
        }

        private int? UpdateFinancialYear()
        {
            int? currentFinancialYearId = 0;
            var financialYearDetails = _fMSUnitOfWork.FinancialYearRepository.GetAll();
            if (financialYearDetails.Count() > 0)
            {
                foreach (var item in financialYearDetails)
                {
                    if (item.FYStartDate.Year == DateTime.Now.Year)
                    {
                        item.IsCurrentFinancialYear = false;
                        currentFinancialYearId = item.Id;
                    }
                    else if (item.FYStartDate.Year == DateTime.Now.Year + 1)
                    {
                        item.IsCurrentFinancialYear = true;
                    }
                    else
                    {
                        item.IsCurrentFinancialYear = false;
                    }
                }
            }
            return currentFinancialYearId;
        }

        private void SaveFinancialYearOB(int? financialYearId, int AccountTypeId, int UserId)
        {
            object[] parameters = { AccountTypeId, null, null, null };
            string spQuery = "[FMS].[USP_COADetails] {0}, {1}, {2}, {3}";
            var coadetails = mapper.Map<List<USP_COADetails_Result>>(_fMSUnitOfWork.USP_COADetails_ResultRepository.ExecuteQuery(spQuery, parameters).ToList());

            foreach (var coa in coadetails)
            {
                var finOB = new FinancialYearOpeningBalance
                {
                    FinancialYearId = financialYearId,
                    AccountHeadId = coa.LedgerId,
                    AccountTypeId = AccountTypeId,
                    PrimaryAccountId = null,
                    AccountLedgerCode = coa.AccountLedegerCode,
                    OpeningBalance = coa.OpeningBalance,
                    NextYearOpeningBalance = (coa.OpeningBalance + coa.CrAmount) - coa.DrAmount
                };
                _fMSUnitOfWork.AccountClosureRepository.SaveFinancialYearOpeningBalance(finOB, UserId);
                _fMSUnitOfWork.Save();
            }
        }

        public ActionResponseVM CheckAccountClosureStatus(int dateTimeYear)
        {
            var status = new ActionResponseVM();
            var closureDetails = _fMSUnitOfWork.AccountClosureRepository.GetByOptions(m => m.FinancialYear.FYStartDate.Year == dateTimeYear);
            if (closureDetails != null)
            {
                if (closureDetails.IsApproved == true)
                {
                    status.Message = "account closed.";
                    status.Status = FMSConstant.CLOSURE_STATUS_CLOSED;
                }
                else
                {
                    status.Message = "account closure has been initiated.";
                    status.Status = FMSConstant.CLOSURE_STATUS_INITIATED;
                }
            }
            else
            {
                status.Message = "account closure has not intiated.";
                status.Status = FMSConstant.CLOSURE_STATUS_WAITING;
            }
            return status;
        }

        public AccountClosureVM InitiateAccountClosureProcess(int dateTimeYear, int UserId)
        {
            var accountClosure = new AccountClosureVM();
            if (CheckAccountClosureStatus(dateTimeYear).Status == FMSConstant.CLOSURE_STATUS_WAITING)
            {
                var financialyear = _fMSUnitOfWork.FinancialYearRepository.GetByOptions(m => m.FYStartDate.Year == dateTimeYear);
                if (financialyear != null)
                {
                    var _accountClosure = new AccountClosure
                    {
                        ClosureIntiatedDate = DateTime.Now,
                        ClosureYearId = financialyear.Id,
                        IsApproved = false
                    };
                    _fMSUnitOfWork.AccountClosureRepository.SaveAccountClosure(_accountClosure, UserId);
                    _fMSUnitOfWork.Save();
                    accountClosure.AccountClosureId = _accountClosure.AccountClosureId;
                }
            }
            return accountClosure;
        }
    }
}
