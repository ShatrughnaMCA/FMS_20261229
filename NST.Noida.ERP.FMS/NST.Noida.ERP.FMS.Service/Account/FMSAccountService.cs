using AutoMapper;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSAccountService : FMSService,IFMSAccountService
    {
        public usp_mapLedger_Result SaveUSPAccountLedgerMapping(object[] parameters)
        {
            string spQuery = "[FMS].[usp_mapLedger] {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}";
            return _fMSUnitOfWork.usp_mapLedger_ResultRepository.ExecuteQuerySingle(spQuery, parameters);
        }

        public List<ChartOfAccountGridVM> GetUSPChartOfAccountDetails(object[] parameters)
        {
            string spQuery = "[FMS].[USP_COADetails] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USP_COADetails_ResultRepository.ExecuteQuery(spQuery, parameters).ToList();
            return mapper.Map<List<ChartOfAccountGridVM>>(data);
        }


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

        public DataSourceResult GetAccountCategoryAsDataSource(DataSourceRequest request, LedgerAccountViewModel model)
        {
            var list = (from cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>()
                        select new LedgerAccountViewModel
                        {
                            Id = cat.AccountCategoryId,
                            AccountCategoryId = cat.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            LedgerCode = cat.LedgerCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetLedgerAccountTypeAsDataSource(DataSourceRequest request, LedgerAccountViewModel model)
        {
            var list = new List<LedgerAccountViewModel>() {
                 new LedgerAccountViewModel { Id = 2, AccountTypeId = 2, AccountType = "ACCOUNT HEAD"},
                 new LedgerAccountViewModel { Id = 3, AccountTypeId = 3, AccountType = "PRIMARY ACCOUNT"},
                 new LedgerAccountViewModel { Id = 4, AccountTypeId = 4, AccountType = "INTERMEDIATE ACCOUNT" },
                 new LedgerAccountViewModel { Id = 5, AccountTypeId = 5, AccountType = "DIVISIONAL ACCOUNT" }
            };
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetAccountHeadAsDataSource(DataSourceRequest request, LedgerAccountViewModel model)
        {
            var list = (from coa in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on coa.AccountCategoryId equals cat.AccountCategoryId
                        where coa.AccountTypeId == 2
                        && (model.AccountCategoryId == null || coa.AccountCategoryId == model.AccountCategoryId)
                        && (model.LedgerId == null || coa.LedgerId == model.LedgerId)
                        select new LedgerAccountViewModel
                        {
                            Id = coa.LedgerId,
                            AccountCategoryId = coa.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            LedgerCode = cat.LedgerCode,
                            LedgerId = coa.LedgerId,
                            LedgerName = coa.LedgerName,
                            AccountHeadId = coa.LedgerId,
                            AccountHead = coa.LedgerName,
                            AccountTypeId = 2,
                            AccountType = "ACCOUNT HEAD"
                        });
            return list?.ToDataSourceResult(request);
        }
        public DataSourceResult GetPrimaryAccountAsDataSource(DataSourceRequest request, LedgerAccountViewModel model)
        {
            var list = (from coa in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on coa.AccountCategoryId equals cat.AccountCategoryId
                        let pah = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == coa.AccountHeadId)
                        where coa.AccountTypeId == 3
                        && (model.AccountCategoryId == null || coa.AccountCategoryId == model.AccountCategoryId)
                        && (model.AccountHeadId == null || coa.AccountHeadId == model.AccountHeadId)
                        && (model.LedgerId == null || coa.LedgerId == model.LedgerId)
                        select new LedgerAccountViewModel
                        {
                            Id = coa.LedgerId,
                            AccountCategoryId = coa.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = 3,
                            AccountType = "PRIMARY ACCOUNT",
                            LedgerCode = cat.LedgerCode,
                            LedgerId = coa.LedgerId,
                            LedgerName = coa.LedgerName,
                            AccountHeadId = coa.AccountHeadId,
                            AccountHead = pah.LedgerName,
                            PrimaryAccountId = coa.LedgerId,
                            PrimaryAccount = coa.LedgerName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetIntermediateAccountAsDataSource(DataSourceRequest request, LedgerAccountViewModel model)
        {
            var list = (from coa in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on coa.AccountCategoryId equals cat.AccountCategoryId
                        let ach = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x=>x.LedgerId == coa.AccountHeadId)
                        let pah = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == coa.PrimaryAccountId)
                        where coa.AccountTypeId == 4
                        && (model.AccountCategoryId == null || coa.AccountCategoryId == model.AccountCategoryId)
                        //&& (model.AccountHeadId == null || coa.AccountHeadId == model.AccountHeadId)
                        && (model.LedgerId == null || coa.LedgerId == model.LedgerId)
                        select new LedgerAccountViewModel
                        {
                            Id = coa.LedgerId,
                            AccountCategoryId = coa.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = 4,
                            AccountType = "INTERMEDIATE ACCOUNT",
                            LedgerCode = cat.LedgerCode,
                            LedgerId = coa.LedgerId,
                            LedgerName = coa.LedgerName,
                            AccountHeadId = coa.AccountHeadId,
                            AccountHead = ach.LedgerName,
                            PrimaryAccountId = coa.PrimaryAccountId,
                            PrimaryAccount = pah.LedgerName,
                            IntermediateAccountId = coa.LedgerId,
                            IntermediateAccount = coa.LedgerName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionalAccountAsDataSource(DataSourceRequest request, LedgerAccountViewModel model)
        {
            var list = (from coa in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on coa.AccountCategoryId equals cat.AccountCategoryId
                        let ach = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == coa.AccountHeadId)
                        let pah = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == coa.PrimaryAccountId)
                        let iah = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == coa.IntemediateAccountId)
                        where coa.AccountTypeId == 5
                        && (model.AccountCategoryId == null || coa.AccountCategoryId == model.AccountCategoryId)
                        && (model.AccountHeadId == null || coa.AccountHeadId == model.AccountHeadId)
                        && (model.PrimaryAccountId == null || coa.PrimaryAccountId == model.PrimaryAccountId)
                        && (model.IntermediateAccountId == null || coa.IntemediateAccountId == model.IntermediateAccountId)
                        && (model.LedgerId == null || coa.LedgerId == model.LedgerId)
                        select new LedgerAccountViewModel
                        {
                            Id = coa.LedgerId,
                            AccountCategoryId = coa.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            LedgerCode = cat.LedgerCode,
                            LedgerId = coa.LedgerId,
                            LedgerName = coa.LedgerName,
                            AccountHeadId = coa.AccountHeadId,
                            AccountHead = ach.LedgerName,
                            PrimaryAccountId = coa.PrimaryAccountId,
                            PrimaryAccount = pah.LedgerName,
                            IntermediateAccountId = coa.IntemediateAccountId,
                            IntermediateAccount = iah.LedgerName,
                            DivisionalAccountId = coa.LedgerId,
                            DivisionalAccount = coa.LedgerName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetLedgerAccountDetailAsDataSource(DataSourceRequest request, LedgerAccountViewModel model)
        {
            var list = (from coa in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on coa.AccountCategoryId equals cat.AccountCategoryId
                        join typ in _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>() on coa.AccountTypeId equals typ.AccountTypeId
                        let ahd = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(p => p.LedgerId == coa.AccountHeadId)
                        let prm = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(p=>p.LedgerId==coa.PrimaryAccountId)
                        let itr = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(p => p.LedgerId == coa.IntemediateAccountId)
                        let dva = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(p => p.LedgerId == coa.DivisionalAccountId)
                        where (model.AccountCategoryId == null || coa.AccountCategoryId == model.AccountCategoryId)
                        && (model.AccountTypeId == null || coa.AccountTypeId == model.AccountTypeId)
                        && (model.PrimaryAccountId == null || coa.PrimaryAccountId == model.PrimaryAccountId)
                        && (model.IntermediateAccountId == null || coa.IntemediateAccountId == model.IntermediateAccountId)
                        && (model.DivisionalAccountId == null || coa.DivisionalAccountId == model.DivisionalAccountId)
                        && (model.LedgerId == null || coa.LedgerId == model.LedgerId)
                        select new LedgerAccountViewModel
                        {
                            Id = coa.LedgerId,
                            AccountCategoryId = coa.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            LedgerCode = cat.LedgerCode,
                            AccountTypeId = coa.AccountTypeId,
                            AccountType = coa.AccountTypeId ==2 ? "ACCOUNT HEAD" : (coa.AccountTypeId==3 ? "PRIMARY ACCOUNT" : (coa.AccountTypeId==4 ? "INTERMEDIATE ACCOUNT": "DIVISIONAL ACCOUNT")),
                            //AccountType = typ.AccountCategoryDescription,
                            LedgerId = coa.LedgerId,
                            LedgerName = coa.LedgerName,
                            AccountHeadId = coa.AccountHeadId,
                            AccountHead = ahd.LedgerName,
                            PrimaryAccountId = coa.PrimaryAccountId,
                            PrimaryAccount = prm != null ? prm.LedgerName : null,
                            IntermediateAccountId = coa.IntemediateAccountId,
                            IntermediateAccount = itr.LedgerName,
                            DivisionalAccountId = coa.DivisionalAccountId,
                            DivisionalAccount = dva.LedgerName
                        });
            return list?.ToDataSourceResult(request);
        }

        public LedgerAccountViewModel SaveLedgerAccountDetail(LedgerAccountViewModel model)
        {
            if(model.LedgerId != null && model.LedgerId > 0)
            {
                var _Exledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == model.LedgerId);
                if(_Exledger != null)
                {
                    _Exledger.LedgerName = model.LedgerName.ToUpper();
                    _Exledger.AccountHeadId = model.AccountHeadId;
                    _Exledger.PrimaryAccountId = model.PrimaryAccountId;
                    _Exledger.IntemediateAccountId = model.IntermediateAccountId;
                    _Exledger.DivisionalAccountId = model.DivisionalAccountId;
                    _Exledger.Description = model.Description;
                    _Exledger.ReferenceType = model.ReferenceType;
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.Message = "SUCCESS";
                }
                else
                {
                    model.Message = "FAILED";
                }
            }
            else
            {
                var _ledger = new COALedgerDetail
                {
                    LedgerName = model.LedgerName.ToUpper(),
                    AccountHeadId = model.AccountHeadId,
                    PrimaryAccountId = model.PrimaryAccountId,
                    IntemediateAccountId = model.IntermediateAccountId,
                    DivisionalAccountId = model.DivisionalAccountId,
                    Description = model.Description,
                    ReferenceType = model.ReferenceType,
                };
                _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Add(_ledger);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.Message = "SUCCESS";
            }
            return model;
        }

        
    }
}
