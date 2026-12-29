using System.Collections.Generic;
using System.Data.Entity;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using System.Linq;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.AcctTransaction;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using NST.Noida.ERP.FMS.Common;

namespace NST.Noida.ERP.FMS.Repository.Payment.JournalVoucherRepository
{
    public class FMSJournalVoucherRepository : FMSRepository<JournalVoucherMaster>, IFMSJournalVoucherRepository
    {
        private IFMSAccountTransactionRepository _fMSAccountTransactionRepository;

        public FMSJournalVoucherRepository(DbContext context) : base(context)
        {
            _fMSAccountTransactionRepository = new FMSAccountTransactionRepository(_context);
        }

        public void CreateJournalVoucher(JournalVoucherMaster journalVoucher, int userId, string EntryType = FMSConstant.ENTRY_TYPE_N)
        {
            int SlNo = 0;
            //decimal? CGST = 0;n 
            //decimal? SGST = 0;
            //decimal? TDS = 0;
            decimal? TotalCredit = 0;
            decimal? TotalDebit = 0;
            if (journalVoucher.TypeEntry == FMSConstant.ENTRY_TYPE_R)
            {
                var x = FMSConstant.ENTRY_TYPE_R;
                EntryType = x;
            }

            if (journalVoucher.VoucherCode != 0)
            {
                if (journalVoucher.IsApproved != 0)
                {
                    foreach (var item in journalVoucher.JournalVoucherDetails)
                    {
                        item.VoucherCode = journalVoucher.VoucherCode;
                        //_context.Entry(item).State = item.ID == 0 ? EntityState.Added : EntityState.Modified;

                        SlNo++;
                        TotalCredit += item.Credit;
                        TotalDebit += item.Debit;
                        var GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(journalVoucher.VoucherNumber, (int)(item.AccountCode), item.Credit, item.Debit, item.Description, 0, (int)journalVoucher.VendorCode, FMSConstant.JOURNAL_VOUCHER_PREFIX);
                        GlCodeTrans.SNO = SlNo;
                        _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);

                        //_addOrUpdateHelper.Added(_context, item, userId);
                    }
                    journalVoucher.JournalVoucherDetails.Clear();
                    _addOrUpdateHelper.Added(_context, journalVoucher, userId);
                }

                _context.Entry(journalVoucher).State = EntityState.Modified;
            }
            else
            {
                _context.Set<JournalVoucherMaster>().Add(journalVoucher);
                foreach (var item in journalVoucher.JournalVoucherDetails)
                {
                    _addOrUpdateHelper.Added(_context, item, userId);
                }
                _addOrUpdateHelper.Added(_context, journalVoucher, userId);


            }
        }
        //public void CreateJournalVoucherOld(JournalVoucherMaster journalVoucher, int userId)
        //{

        //    if (journalVoucher.VoucherCode != 0)
        //    {
        //        foreach (var item in journalVoucher.JournalVoucherDetails)
        //        {
        //            item.VoucherCode = journalVoucher.VoucherCode;
        //            _context.Entry(item).State = item.ID == 0 ? EntityState.Added : EntityState.Modified;
        //        }
        //        _context.Entry(journalVoucher).State = EntityState.Modified;
        //    }
        //    else
        //    {
        //        decimal? CGST = 0;
        //        decimal? SGST = 0;
        //        decimal? TDS = 0;
        //        decimal? TotalCredit = 0;
        //        decimal? TotalDebit = 0;
        //        int SlNo = 0;
        //        _context.Set<JournalVoucherMaster>().Add(journalVoucher);
        //        foreach (var item in journalVoucher.JournalVoucherDetails)
        //        {
        //            SlNo++;
        //            TotalCredit += item.Credit;
        //            TotalDebit += item.Debit;

        //            var GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(journalVoucher.VoucherNumber, (int)(item.AccountCode), item.Credit, item.Debit, item.Descirption);
        //            GlCodeTrans.SNO = SlNo;
        //            _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);

        //            _addOrUpdateHelper.Added(_context, item, userId);
        //        }
        //        _addOrUpdateHelper.Added(_context, journalVoucher, userId);
        //    }
        //}



        public List<dynamic> JournalVoucherDetailGetName(List<JournalVoucherDetail> journalVoucherDetailVM)
        {
            var cOALedgerDetails = _context.Set<COALedgerDetail>();
            var cOACategoryMasters = _context.Set<COACategoryMaster>();
            var data = (from journal in journalVoucherDetailVM
                        join coa in cOALedgerDetails on journal.AccountHeadCode equals coa.LedgerId
                        join coa1 in cOALedgerDetails on journal.AccountCode equals coa1.LedgerId
                        join cat in cOACategoryMasters on journal.AccountCategoryCode equals cat.AccountCategoryId
                        select new
                        {
                            COALedgerDetailVM = new List<COALedgerDetail>(),
                            journal.ID,
                            journal.VoucherCode,
                            journal.AccountHeadCode,
                            journal.AccountCode,
                            journal.Debit,
                            journal.Credit,
                            journal.Description,
                            journal.IsActive,
                            Is_Visible = false,
                            IsDeleted = false,
                            AccountHeadName = coa.LedgerName,
                            AccountName = coa1.AccountLedegerCode,
                            journal.CreatedBy,
                            journal.CreatedOn,
                            journal.ModifiedBy,
                            journal.ModifiedOn,
                            journal.AccountCategoryCode,
                            AccountCategoryName = cat.AccountCategoryDescription,
                            CanBeDeleted = false
                        }).ToList<dynamic>();

            return data;
        }
    }
}
