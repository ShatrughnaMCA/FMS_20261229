using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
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
    public class FMSJournalVoucherService : FMSService, IFMSJournalVoucherService
    {
        private IFMSSetupService _fmsSetupService;
        public FMSJournalVoucherService(IFMSSetupService fMSSetupService)
        {
            _fmsSetupService = fMSSetupService;
        }

        public JournalVoucherVM ReverseEntryVoucher(int VoucherCode, int userId)
        {

            var jornalVoucherVM = new JournalVoucherVM();
            var jornalVoucher = _fMSUnitOfWork.JournalVoucherRepository.GetByOptions(x => x.VoucherCode == VoucherCode, "JournalVoucherDetails");
            if (jornalVoucher != null)
            {
                jornalVoucherVM.JournalVoucherMasterVM = mapper.Map<JournalVoucherMasterVM>(jornalVoucher);
                var data1 = _fMSUnitOfWork.JournalVoucherRepository.JournalVoucherDetailGetName(jornalVoucher.JournalVoucherDetails.Where(x => x.IsActive == true).ToList());
                var JournalVoucherDetailDummy1 = mapper.Map<List<JournalVoucherDetailsVM>>(data1);
                jornalVoucherVM.JournalVoucherDetailsVM = mapper.Map<List<JournalVoucherDetailsVM>>(JournalVoucherDetailDummy1);
            }

            jornalVoucherVM.JournalVoucherMasterVM.VoucherDate = DateTime.Now.Date;
            jornalVoucherVM.JournalVoucherMasterVM.CreatedOn = DateTime.Now.Date;
            jornalVoucherVM.JournalVoucherMasterVM.CreatedBy = userId;
            jornalVoucherVM.JournalVoucherMasterVM.Description = "Reverse Entry for voucher Number :" + jornalVoucherVM.JournalVoucherMasterVM.VoucherNumber;
            jornalVoucherVM.JournalVoucherMasterVM.ReferenceVoucherCode = jornalVoucherVM.JournalVoucherMasterVM.VoucherCode;
            jornalVoucherVM.JournalVoucherMasterVM.VoucherCode = 0;


            #region Get Voucher Number By Module
            //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.JournalVoucherCode);
            //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            //{
            //    jornalVoucherVM.JournalVoucherMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
            //    documentNumberingScheme.DocCurrNo++;
            //    Update<DocumentNumberingSchemeVM, DocumentNumberingScheme>(documentNumberingScheme, userId);
            //}

            var _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.JOURNAL_VOUCHER);
            if (_NomenclatureInfo != null && !string.IsNullOrEmpty(_NomenclatureInfo.DocumentNo))
            {
                jornalVoucherVM.JournalVoucherMasterVM.VoucherNumber = _NomenclatureInfo.DocumentNo;
            }
            #endregion


            decimal? credit = 0;
            foreach (var JournalVoucherDetail in jornalVoucherVM.JournalVoucherDetailsVM)
            {
                credit = 0;
                JournalVoucherDetail.ID = 0;
                JournalVoucherDetail.VoucherCode = 0;
                credit = JournalVoucherDetail.Credit;
                JournalVoucherDetail.Credit = JournalVoucherDetail.Debit;
                JournalVoucherDetail.Debit = credit;
                JournalVoucherDetail.CreatedBy = userId;
                JournalVoucherDetail.CreatedOn = DateTime.Now.Date;
                JournalVoucherDetail.Description = "Reverse Entry";
            }

            var journalMaster = mapper.Map<JournalVoucherMaster>(jornalVoucherVM.JournalVoucherMasterVM);
            journalMaster.JournalVoucherDetails = mapper.Map<List<JournalVoucherDetail>>(jornalVoucherVM.JournalVoucherDetailsVM);

            //journalMaster.BranchMaster = null; journalMaster.BankMaster = null; journalMaster.Configuration = null;

            _fMSUnitOfWork.JournalVoucherRepository.CreateJournalVoucher(journalMaster, userId);
            _fMSUnitOfWork.Save();

            jornalVoucherVM.JournalVoucherMasterVM = mapper.Map<JournalVoucherMasterVM>(jornalVoucher);
            var data = _fMSUnitOfWork.JournalVoucherRepository.JournalVoucherDetailGetName(jornalVoucher.JournalVoucherDetails.ToList());
            var JournalVoucherDetailDummy = mapper.Map<List<JournalVoucherDetailsVM>>(data);
            jornalVoucherVM.JournalVoucherDetailsVM = mapper.Map<List<JournalVoucherDetailsVM>>(JournalVoucherDetailDummy);
            jornalVoucherVM.JournalVoucherNumbers = mapper.Map<List<JournalVoucherMasterVM>>(_fMSUnitOfWork.JournalVoucherMasterRepository.GetAll());
            return jornalVoucherVM;

        }
        public JournalVoucherVM CreateJournalVoucher(JournalVoucherVM journalVoucherVM, int userId)
        {
            #region Get Voucher Number By Module
            if (journalVoucherVM.JournalVoucherMasterVM.EntryType != FMSConstant.ENTRY_TYPE_E) //(journalVoucherVM.JournalVoucherMasterVM.ApprovedBy == null)
            {
                //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.JournalVoucherCode);
                //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
                //{
                //    journalVoucherVM.JournalVoucherMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
                //    documentNumberingScheme.DocCurrNo++;
                //    /// Update<DocumentNumberingSchemeVM, DocumentNumberingScheme>(documentNumberingScheme, userId);
                //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
                //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
                //}

                var _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.JOURNAL_VOUCHER);
                if (_NomenclatureInfo != null && !string.IsNullOrEmpty(_NomenclatureInfo.DocumentNo))
                {
                    journalVoucherVM.JournalVoucherMasterVM.VoucherNumber = _NomenclatureInfo.DocumentNo;
                }
            }
            #endregion

            var journalMaster = mapper.Map<JournalVoucherMaster>(journalVoucherVM.JournalVoucherMasterVM);
            journalMaster.JournalVoucherDetails = mapper.Map<List<JournalVoucherDetail>>(journalVoucherVM.JournalVoucherDetailsVM);


            //journalMaster.BranchMaster = null; journalMaster.BankMaster = null; journalMaster.Configuration = null;
            _fMSUnitOfWork.JournalVoucherRepository.CreateJournalVoucher(journalMaster, userId);
            _fMSUnitOfWork.Save();

            journalVoucherVM.JournalVoucherMasterVM = mapper.Map<JournalVoucherMasterVM>(journalMaster);
            var data = _fMSUnitOfWork.JournalVoucherRepository.JournalVoucherDetailGetName(journalMaster.JournalVoucherDetails.ToList());
            var JournalVoucherDetailDummy = mapper.Map<List<JournalVoucherDetailsVM>>(data);
            journalVoucherVM.JournalVoucherDetailsVM = mapper.Map<List<JournalVoucherDetailsVM>>(JournalVoucherDetailDummy);
            journalVoucherVM.JournalVoucherNumbers = mapper.Map<List<JournalVoucherMasterVM>>(_fMSUnitOfWork.JournalVoucherMasterRepository.GetAll());
            return journalVoucherVM;
        }
        public JournalVoucherVM GetJournalVoucher(int VoucherCode)
        {
            var jornalVoucherVM = new JournalVoucherVM();
            var jornalVoucher = _fMSUnitOfWork.JournalVoucherRepository.GetByOptions(x => x.VoucherCode == VoucherCode, "JournalVoucherDetails");
            if (jornalVoucher != null)
            {
                jornalVoucherVM.JournalVoucherMasterVM = mapper.Map<JournalVoucherMasterVM>(jornalVoucher);
                var data = _fMSUnitOfWork.JournalVoucherRepository.JournalVoucherDetailGetName(jornalVoucher.JournalVoucherDetails.Where(x => x.IsActive == true).ToList());
                var journalVoucherDetailTemp = mapper.Map<List<JournalVoucherDetailsVM>>(data);
                jornalVoucherVM.JournalVoucherDetailsVM = mapper.Map<List<JournalVoucherDetailsVM>>(journalVoucherDetailTemp);

                foreach (var jDetails in jornalVoucherVM.JournalVoucherDetailsVM)
                {
                    object[] parameters = { jDetails.AccountCategoryCode };
                    string spQuery = "[FMS].[usp_GetPaymentAccountHead]{0}";
                    jDetails.COALedgerDetailVM = mapper.Map<List<COALedgerDetailVM>>(_fMSUnitOfWork.usp_GetPaymentAccountHead_ResultRepository.ExecuteQuery(spQuery, parameters));
                }
            }
            //jornalVoucherVM.PartyMasterVM = mapper.Map<List<PartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll(xc => (bool)xc.IsActive).OrderBy(x => x.PartyName)).ToList();
            jornalVoucherVM.BankNameListVM = mapper.Map<List<BankNameListVM>>(_fMSUnitOfWork.BankMasterRepository.GetAll(xc => (bool)xc.IsActive).OrderBy(x => x.bankName)).ToList();
            if (jornalVoucherVM.JournalVoucherMasterVM != null)
                jornalVoucherVM.JournalVoucherMasterVM.VendorName = jornalVoucherVM.PartyMasterVM.Where(X => X.PartyId == jornalVoucherVM.JournalVoucherMasterVM.VendorCode).SingleOrDefault().PartyName;

            return jornalVoucherVM;
        }

        public List<JournalVoucherMasterVM> GetAllJournalVoucherDetails(string VoucherNumber, DateTime? VoucherDate)
        {
            var journalVoucherVM = new List<JournalVoucherMasterVM>();
            if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate == null)
            {
                journalVoucherVM = mapper.Map<List<JournalVoucherMasterVM>>(_fMSUnitOfWork.JournalVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber)).OrderByDescending(x => x.VoucherCode));
            }
            else if (VoucherDate != null && string.IsNullOrEmpty(VoucherNumber))
            {
                journalVoucherVM = mapper.Map<List<JournalVoucherMasterVM>>(_fMSUnitOfWork.JournalVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherDate));
            }
            else if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate != null)
            {
                journalVoucherVM = mapper.Map<List<JournalVoucherMasterVM>>(_fMSUnitOfWork.JournalVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber) && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherCode));
            }
            else
            {
                journalVoucherVM = mapper.Map<List<JournalVoucherMasterVM>>(_fMSUnitOfWork.JournalVoucherMasterRepository.GetAll(x => x.IsActive == true).OrderByDescending(x => x.VoucherCode));
            }
            var journalVoucherVMs = (from jv in journalVoucherVM
                                     join jvCopy in journalVoucherVM on jv.VoucherCode equals jvCopy.ReferenceVoucherCode into _jvLeft
                                     from jvleft in _jvLeft.DefaultIfEmpty()
                                     select new JournalVoucherMasterVM
                                     {
                                         VendorCode = jv.VoucherCode,
                                         VoucherCode = jv.VoucherCode,
                                         IsChildCreated = jvleft != null ? (int)jvleft.ReferenceVoucherCode : 0,
                                         VoucherNumber = jv.VoucherNumber,
                                         VoucherDate = jv.VoucherDate,
                                         Description = jv.Description,
                                         IsActive = jv.IsActive,
                                         CreatedBy = jv.CreatedBy,
                                         CreatedOn = jv.CreatedOn,
                                         ModifiedBy = jv.ModifiedBy,
                                         ModifiedOn = jv.ModifiedOn,
                                         IsApproved = jv.IsApproved,
                                         ApprovedBy = jv.ApprovedBy,
                                         BankId = jv.BankId,
                                         BranchId = jv.BranchId,
                                         Status = jv.Status,
                                         Remarks = jv.Remarks,
                                         ReferenceVoucherCode = jv.ReferenceVoucherCode,
                                         TypeEntry = jv.TypeEntry,
                                         ModeOfPayment = jv.ModeOfPayment,
                                         ModeOfPaymentDetail = jv.ModeOfPaymentDetail
                                     }
                        ).ToList();
            return journalVoucherVMs;
        }
        public List<JournalVoucherMasterVM> GetAllJournalVoucherNum()
        {
            return mapper.Map<List<JournalVoucherMasterVM>>(_fMSUnitOfWork.JournalVoucherMasterRepository.GetAll(x => x.IsActive == true));
        }

        public DataSourceResult GetJournalVoucherEntriesAsDataSouce(DataSourceRequest request, JournalVoucherMasterVM journalVoucherModel)
        {
            var journalVoucherVMs = (from jv in _fMSUnitOfWork.DbEntityContext.Set<JournalVoucherMaster>()
                                     join vd in _fMSUnitOfWork.DbEntityContext.Set<JournalVoucherDetail>() on jv.VoucherCode equals vd.VoucherCode
                                     join dm in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on jv.DivisionId equals dm.DivisionId
                                     join pm in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on jv.VendorCode equals pm.PartyId
                                     join ah in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on vd.AccountHeadCode equals ah.LedgerId
                                     from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().Where(w=>w.WorkId==vd.WorkCodeId).DefaultIfEmpty()
                                     where jv.IsActive == true 
                                     && (journalVoucherModel.VoucherCode == 0 || jv.VoucherCode == journalVoucherModel.VoucherCode)
                                     && (journalVoucherModel.VoucherDate == null || DbFunctions.TruncateTime(jv.VoucherDate) == DbFunctions.TruncateTime(journalVoucherModel.VoucherDate))
                                     select new JournalVoucherViewModel
                                     {
                                         VoucherCode = jv.VoucherCode,
                                         VoucherNumber = jv.VoucherNumber,
                                         //IsChildCreated = _fMSUnitOfWork._context.Set<JournalVoucherMaster>().FirstOrDefault(x=>x.ReferenceVoucherCode==jv.VoucherCode) != null ? (int)_fMSUnitOfWork._context.Set<JournalVoucherMaster>().FirstOrDefault(x => x.ReferenceVoucherCode == jv.VoucherCode).ReferenceVoucherCode : 0,                                         
                                         VoucherDate = jv.VoucherDate,
                                         EntryDate = jv.EntryDate,
                                         Description = jv.Description,
                                         JVMasterDescription = jv.Description,
                                         IsActive = jv.IsActive,
                                         IsApproved = jv.IsApproved,
                                         ApprovedBy = jv.ApprovedBy,
                                         BankId = jv.BankId,
                                         BranchId = jv.BranchId,
                                         Status = jv.Status,
                                         Remarks = jv.Remarks,
                                         ReferenceVoucherCode = jv.ReferenceVoucherCode,
                                         TypeEntry = jv.TypeEntry,
                                         ModeOfPayment = jv.ModeOfPaymentDetail,
                                         ModeOfPaymentDetail = jv.ModeOfPaymentDetail,
                                         DivisionId = jv.DivisionId,
                                         Division = dm.DivisionName,
                                         WorkCodeId = vd.WorkCodeId,
                                         WorkCode = wc.WorkCodeId,
                                         Debit = vd.Debit,
                                         Credit=vd.Credit,
                                         LedgerId = vd.AccountHeadCode,
                                         LedgerName = ah.LedgerName,
                                         JVDetailDescription = vd.Description,
                                         TotalDebit = _fMSUnitOfWork._context.Set<JournalVoucherDetail>().Where(j=>j.VoucherCode==jv.VoucherCode).Sum(s=>s.Debit),
                                         TotalCredit = _fMSUnitOfWork._context.Set<JournalVoucherDetail>().Where(j => j.VoucherCode == jv.VoucherCode).Sum(s => s.Credit),
                                         VendorId = jv.VendorCode,
                                         VendorName = pm.PartyName,
                                         VendorCode = pm.PartyCode
                                     }).OrderByDescending(o=>o.VoucherDate);
            return journalVoucherVMs.ToDataSourceResult(request);
        }

        public DataSourceResult GetJournalVoucherMasterDataAsDataSource(DataSourceRequest request, JournalVoucherViewModel jvm)
        {
            var journalVoucherVM = (from jv in _fMSUnitOfWork.DbEntityContext.Set<JournalVoucherMaster>()
                                     join dm in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on jv.DivisionId equals dm.DivisionId
                                     join pm in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on jv.VendorCode equals pm.PartyId
                                     let wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == (_fMSUnitOfWork.DbEntityContext.Set<JournalVoucherDetail>().FirstOrDefault(x => x.VoucherCode == jv.VoucherCode).WorkCodeId))
                                     where jv.IsActive == true
                                     && (jvm.VoucherCode == 0 || jv.VoucherCode == jvm.VoucherCode)
                                     && (jvm.VoucherNumber == null || jv.VoucherNumber == jvm.VoucherNumber)
                                     && (jvm.DivisionId == null || jv.DivisionId == jvm.DivisionId)
                                     && (jvm.VendorId == null || jv.VendorCode == jvm.VendorId)
                                     && (jvm.WorkCodeId == null || wc.WorkId == jvm.WorkCodeId)
                                     && (jvm.FinancialYearCode == null || jv.FinancialYearCode == jvm.FinancialYearCode)
                                     && (jvm.VoucherDate == null || DbFunctions.TruncateTime(jv.VoucherDate) == DbFunctions.TruncateTime(jvm.VoucherDate))
                                     select new JournalVoucherViewModel
                                     {
                                         VoucherCode = jv.VoucherCode,
                                         VoucherNumber = jv.VoucherNumber,
                                         VoucherDate = jv.VoucherDate,
                                         EntryDate = jv.EntryDate,
                                         Description = jv.Description,
                                         JVMasterDescription = jv.Description,
                                         IsActive = jv.IsActive,
                                         IsApproved = jv.IsApproved,
                                         ApprovedBy = jv.ApprovedBy,
                                         BankId = jv.BankId,
                                         BranchId = jv.BranchId,
                                         Status = jv.Status,
                                         Remarks = jv.Remarks,
                                         ReferenceVoucherCode = jv.ReferenceVoucherCode,
                                         TypeEntry = jv.TypeEntry,
                                         ModeOfPayment = jv.ModeOfPaymentDetail,
                                         ModeOfPaymentDetail = jv.ModeOfPaymentDetail,
                                         DivisionId = jv.DivisionId,
                                         Division = dm.DivisionName,
                                         WorkCodeId = wc.WorkId,
                                         WorkCode = wc.WorkCodeId,
                                         //Debit = vd.Debit,
                                         //Credit = vd.Credit,
                                         //LedgerId = vd.AccountHeadCode,
                                         //LedgerName = ah.LedgerName,
                                         //JVDetailDescription = vd.Description,
                                         TotalDebit = _fMSUnitOfWork._context.Set<JournalVoucherDetail>().Where(j => j.VoucherCode == jv.VoucherCode).Sum(s => s.Debit),
                                         TotalCredit = _fMSUnitOfWork._context.Set<JournalVoucherDetail>().Where(j => j.VoucherCode == jv.VoucherCode).Sum(s => s.Credit),
                                         VendorId = jv.VendorCode,
                                         VendorName = pm.PartyName,
                                         VendorCode = pm.PartyCode
                                     }).OrderByDescending(o => o.VoucherDate);
            return journalVoucherVM?.ToDataSourceResult(request);
        }
    }
}
