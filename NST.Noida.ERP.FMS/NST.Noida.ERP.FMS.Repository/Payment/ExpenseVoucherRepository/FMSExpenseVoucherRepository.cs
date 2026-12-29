using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.AcctTransaction;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using NST.Noida.ERP.FMS.Repository.Payment.History;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.PMSModel;

namespace NST.Noida.ERP.FMS.Repository.Payment.ExpenseVoucherRepository
{
    public class FMSExpenseVoucherRepository : FMSRepository<ExpenseVoucherMaster>, IFMSExpenseVoucherRepository
    {
        private IFMSAccountTransactionRepository _fMSAccountTransactionRepository;
        private IExpenseVoucherHistoryRepository _VoucherHistoryRepository;
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSExpenseVoucherRepository(DbContext context) : base(context)
        {
            _fMSAccountTransactionRepository = new FMSAccountTransactionRepository(_context);
            _VoucherHistoryRepository = new ExpenseVoucherHistoryRepository(_context);

            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }

        public void CreateVoucherHistory(List<ExpenseVoucherHistory> voucherHistory, int userId)
        {
            //var history = _VoucherHistoryRepository.AddVoucherHistory((int)voucherHistory.RoleID, (int)voucherHistory.VoucherCode, voucherHistory.VoucherType, voucherHistory.Status, voucherHistory.EntryType, voucherHistory.Remark, voucherHistory.CreatedOn, voucherHistory.CreatedBy);
            //_addOrUpdateHelper.Added(_context, history, userId);
            foreach (var item in voucherHistory)
            {
                _addOrUpdateHelper.Added(_context, item, userId);
            }

        }
        //public void CreateExpenseVoucherByBookingId(ExpenseVoucherMaster expenseVoucher, List<BookingInvoiceDeduction> deduction, List<BookingInvoiceOtherDeduction> otherDeduction, int userId, bool? lastApprover, string EntryType = EntryTypes.New)
        //{
        //    if (expenseVoucher.VoucherCode > 0) // For Update
        //    {
        //        foreach (var item in expenseVoucher.ExpenseVoucherDetails)
        //        {
        //            //_addOrUpdateHelper.Added(_context, item, userId);
        //            _context.Entry(item).State = EntityState.Modified;
        //            _addOrUpdateHelper.Modified(_context, item, userId);
        //        }
        //        if (deduction != null)
        //        {
        //            foreach (var item in deduction)
        //            {
        //                _context.Entry(item).State = EntityState.Modified;
        //                _addOrUpdateHelper.Modified(_context, item, userId);
        //            }
        //        }
        //        if (otherDeduction != null)
        //        {
        //            foreach (var item in otherDeduction)
        //            {
        //                _addOrUpdateHelper.Added(_context, item, userId);
        //            }
        //        }

        //        _addOrUpdateHelper.Modified(_context, expenseVoucher, userId);
        //    }
        //    else   // For new record 
        //    {
        //        _context.Set<ExpenseVoucherMaster>().Add(expenseVoucher);
        //        foreach (var item in expenseVoucher.ExpenseVoucherDetails)
        //        {
        //            _addOrUpdateHelper.Added(_context, item, userId);
        //        }
        //        if(deduction!=null)
        //        {
        //            foreach (var item in deduction)
        //            {
        //                _addOrUpdateHelper.Added(_context, item, userId);
        //            }
        //        }
        //        if(otherDeduction!=null)
        //        {
        //            foreach (var item in otherDeduction)
        //            {
        //                _addOrUpdateHelper.Added(_context, item, userId);
        //            }
        //        }
                

        //        expenseVoucher.LedgerId = (int)ExpenceType.UNPAIDEXPENSE;
        //        _addOrUpdateHelper.Added(_context, expenseVoucher, userId);
        //    }

        //}
        public void CreateExpenseVoucher(ExpenseVoucherMaster expenseVoucher, int userId, bool? lastApprover, string EntryType = FMSConstant.ENTRY_TYPE_N)
        {
            decimal? CGST = 0; decimal? IGST = 0;
            decimal? SGST = 0;
            decimal? TDS = 0;
            decimal? TotalPayableAmount = 0;
            int SlNo = 0;

            decimal? SECURITY = 0; decimal? MISCELLANOUSDEPOSIT = 0;
            decimal? LABOURCESS = 0;
            decimal? OTHERDEDUCTION = 0;
            decimal? CGSTOUT = 0;
            decimal? SGSTOUT = 0;
            decimal? IGSTOUT = 0;

            if (expenseVoucher.TypeEntry == FMSConstant.ENTRY_TYPE_R)
            {
                var x = FMSConstant.ENTRY_TYPE_R;
                EntryType = x;
            }

            foreach (var item in expenseVoucher.ExpenseVoucherHistories)
            {
                _addOrUpdateHelper.Added(_context, item, userId);
            }

            if (expenseVoucher.VoucherCode != 0)
            {
                if (expenseVoucher.IsApproved != 0 && lastApprover == true)
                {
                    foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                    {
                        item.VoucherCode = expenseVoucher.VoucherCode;
                        _context.Entry(item).State = item.ID == 0 ? EntityState.Added : EntityState.Modified;

                        SlNo++;
                        CGST += item.CGST;
                        SGST += item.SGST;
                        TDS += item.TDS;
                        IGST += item.IGST;


                        var expenseVoucherTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber,
                        (int)item.AccountHeadCode, EntryType == FMSConstant.ENTRY_TYPE_R ? item.Amount : null, EntryType == FMSConstant.ENTRY_TYPE_E ? item.Amount : null, item.Description, (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        expenseVoucherTrans.SNO = SlNo;
                        _addOrUpdateHelper.Added(_context, expenseVoucherTrans, userId);
                    }


                    if (expenseVoucher.ExpenseVoucherWorkDetailsRelations != null)
                    {
                        foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
                        {
                            item.VoucherCode = expenseVoucher.VoucherCode;
                            _context.Entry(item).State = item.ID == 0 ? EntityState.Added : EntityState.Modified;
                        }
                    }
                    //deduction added on 20th jan
                    if (expenseVoucher.ExpenseDeductions != null)
                    {
                        foreach (var item in expenseVoucher.ExpenseDeductions)
                        {
                            item.ExpenseVoucherId = expenseVoucher.VoucherCode;
                            _context.Entry(item).State = item.DeductionId == 0 ? EntityState.Added : EntityState.Modified;
                        }
                    }
                    TotalPayableAmount = expenseVoucher.NetPayable;
                    if (expenseVoucher.TaxApplicableType == TaxesType.IGST)
                    {
                        var CGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)TaxesType.IGSTCode, EntryType == FMSConstant.ENTRY_TYPE_R ? IGST : null, EntryType == FMSConstant.ENTRY_TYPE_E ? IGST : null, "IGST", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);  //(int)Constants.IGST
                        _addOrUpdateHelper.Added(_context, CGSTTrans, userId);

                        var TDSTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)ExpenceType.TDS, EntryType == FMSConstant.ENTRY_TYPE_E ? TDS : null, EntryType == FMSConstant.ENTRY_TYPE_R ? TDS : null, "TDS", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        _addOrUpdateHelper.Added(_context, TDSTrans, userId);

                        var GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)(ExpenceType.UNPAIDEXPENSE), EntryType == FMSConstant.ENTRY_TYPE_E ? TotalPayableAmount : null, EntryType == FMSConstant.ENTRY_TYPE_R ? TotalPayableAmount : null, "GlCode", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);
                    }
                    else
                    {

                        var CGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)TaxesType.CGSTCode, EntryType == FMSConstant.ENTRY_TYPE_R ? CGST : null, EntryType == FMSConstant.ENTRY_TYPE_E ? CGST : null, "CGST", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);//(int)Constants.CGST
                        _addOrUpdateHelper.Added(_context, CGSTTrans, userId);

                        var SGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)TaxesType.SGSTCode, EntryType == FMSConstant.ENTRY_TYPE_R ? SGST : null, EntryType == FMSConstant.ENTRY_TYPE_E ? SGST : null, "SGST", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);//(int)Constants.SGST
                        _addOrUpdateHelper.Added(_context, SGSTTrans, userId);

                        var TDSTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)ExpenceType.TDS, EntryType == FMSConstant.ENTRY_TYPE_E ? TDS : null, EntryType == FMSConstant.ENTRY_TYPE_R ? TDS : null, "TDS", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX); // TDS Should be credit
                        _addOrUpdateHelper.Added(_context, TDSTrans, userId);

                        var GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)(ExpenceType.UNPAIDEXPENSE), EntryType == FMSConstant.ENTRY_TYPE_E ? TotalPayableAmount : null, EntryType == FMSConstant.ENTRY_TYPE_R ? TotalPayableAmount : null, "GlCode", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);

                    }

                    if (expenseVoucher.ProjectType == FMSConstant.PMS_PROJECT)
                    {

                        SECURITY = expenseVoucher.Security;
                        MISCELLANOUSDEPOSIT = expenseVoucher.MiscellaneousDeposit;
                        LABOURCESS = expenseVoucher.LabourCess;
                        OTHERDEDUCTION = expenseVoucher.OtherDeductionOrRecoveryAmount;
                        CGSTOUT = expenseVoucher.CGSTOutput != null ? (decimal)expenseVoucher.CGSTOutput : 0;
                        SGSTOUT = expenseVoucher.SGSTOutput != null ? (decimal)expenseVoucher.SGSTOutput : 0;
                        IGSTOUT = expenseVoucher.IGSTOutput != null ? (decimal)expenseVoucher.IGSTOutput : 0;

                        var SecurityTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)ExpenceType.SecurityDeposit, EntryType == FMSConstant.ENTRY_TYPE_R ? null : SECURITY, EntryType == FMSConstant.ENTRY_TYPE_E ? null : SECURITY, "SecurityDeposit", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        if (SECURITY > 0)
                        {
                            _addOrUpdateHelper.Added(_context, SecurityTrans, userId);
                        }

                        var MiscellaneousTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)ExpenceType.MiscellaneousDeposit, EntryType == FMSConstant.ENTRY_TYPE_R ? null : MISCELLANOUSDEPOSIT, EntryType == FMSConstant.ENTRY_TYPE_E ? null : MISCELLANOUSDEPOSIT, "MiscellaneousDeposit", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        if (MISCELLANOUSDEPOSIT > 0)
                        {
                            _addOrUpdateHelper.Added(_context, MiscellaneousTrans, userId);
                        }

                        var LabourCessTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)ExpenceType.LabourCess, EntryType == FMSConstant.ENTRY_TYPE_R ? null : LABOURCESS, EntryType == FMSConstant.ENTRY_TYPE_E ? null : LABOURCESS, "Labour Cess", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        if (LABOURCESS > 0)
                        { _addOrUpdateHelper.Added(_context, LabourCessTrans, userId); }


                        var OtherDeductionOrDepositAmountTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)ExpenceType.OtherDeductionOrDepositAmount, EntryType == FMSConstant.ENTRY_TYPE_R ? null : OTHERDEDUCTION, EntryType == FMSConstant.ENTRY_TYPE_E ? null : OTHERDEDUCTION, "Other DeductionOrDeposit Amount", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        if (OTHERDEDUCTION > 0)
                        {
                            _addOrUpdateHelper.Added(_context, OtherDeductionOrDepositAmountTrans, userId);
                        }

                        var CGSTOutTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)TaxesType.CGST_Output, EntryType == FMSConstant.ENTRY_TYPE_R ? null : CGSTOUT, EntryType == FMSConstant.ENTRY_TYPE_E ? null : CGSTOUT, "CGST Output Amount", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        if (CGSTOUT > 0)
                        {
                            _addOrUpdateHelper.Added(_context, CGSTOutTrans, userId);
                        }

                        var SGSTOutTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)TaxesType.SGST_Output, EntryType == FMSConstant.ENTRY_TYPE_R ? null : SGSTOUT, EntryType == FMSConstant.ENTRY_TYPE_E ? null : SGSTOUT, "SGST Output Amount", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        if (SGSTOUT > 0)
                        {
                            _addOrUpdateHelper.Added(_context, SGSTOutTrans, userId);
                        }

                        var IGSTOutTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)TaxesType.IGST_Output, EntryType == FMSConstant.ENTRY_TYPE_R ? null : IGSTOUT, EntryType == FMSConstant.ENTRY_TYPE_E ? null : IGSTOUT, "CGST Output Amount", (int)expenseVoucher.DepartmentId, (int)expenseVoucher.PartyId, FMSConstant.EXPENSE_VOUCHER_PREFIX);
                        if (IGSTOUT > 0)
                        {
                            _addOrUpdateHelper.Added(_context, IGSTOutTrans, userId);
                        }
                    }


                }
                _context.Entry(expenseVoucher).State = EntityState.Modified;
            }
            else
            {
                _context.Set<ExpenseVoucherMaster>().Add(expenseVoucher);
                foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                {
                    _addOrUpdateHelper.Added(_context, item, userId);
                }

                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations != null)
                    foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
                    {
                        _addOrUpdateHelper.Added(_context, item, userId);
                    }
                //deduction added on 20th jan
                if (expenseVoucher.ExpenseDeductions != null)
                {
                    foreach (var item in expenseVoucher.ExpenseDeductions)
                    {
                        item.ExpenseVoucherId = expenseVoucher.VoucherCode;
                        _addOrUpdateHelper.Added(_context, item, userId);
                    }
                }


                expenseVoucher.LedgerId = (int)ExpenceType.UNPAIDEXPENSE;
                _addOrUpdateHelper.Added(_context, expenseVoucher, userId);
            }

        }

        public void CreateExpenseVoucherII(ExpenseVoucherMaster expenseVoucher)
        {
            foreach (var item in expenseVoucher.ExpenseVoucherHistories)
            {
                //_addOrUpdateHelper.Added(_context, item, userId);
            }

            if (expenseVoucher.VoucherCode != 0)
            {
                if (expenseVoucher.IsApproved != 0)
                {
                    expenseVoucher.ModifiedBy = _LoginUser.UserID;
                    expenseVoucher.ModifiedOn = DateTime.Now;

                    foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                    {
                        item.ModifiedOn = DateTime.Now;
                        item.ModifiedBy = _LoginUser.UserID;
                    }

                    if (expenseVoucher.ExpenseVoucherWorkDetailsRelations != null)
                    {
                        foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
                        {
                            item.ModifiedOn = DateTime.Now;
                            item.ModifiedBy = _LoginUser.UserID;
                        }
                    }
                    
                    if (expenseVoucher.ExpenseDeductions != null)
                    {
                        foreach (var item in expenseVoucher.ExpenseDeductions)
                        {
                            item.ModifiedOn = DateTime.Now;
                            item.ModifiedBy = _LoginUser.UserID;
                        }
                    }

                    var _transaction = CreateExpVoucherAccountTransaction(expenseVoucher);
                    _context.Set<AccountTransaction>().AddRange(_transaction);                    
                }
                _context.Entry(expenseVoucher).State = EntityState.Modified;
            }
            else
            {
                expenseVoucher.LedgerId = (int)ExpenceType.UNPAIDEXPENSE;
                expenseVoucher.CreatedOn = DateTime.Now;
                expenseVoucher.CreatedBy = _LoginUser.UserID;

                _context.Set<ExpenseVoucherMaster>().Add(expenseVoucher);

                foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                {
                    item.CreatedBy = _LoginUser.UserID;
                    item.CreatedOn = DateTime.Now;
                }
                _context.Set<ExpenseVoucherDetail>().AddRange(expenseVoucher.ExpenseVoucherDetails);

                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations != null)
                {
                    foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
                    {
                        item.CreatedOn = DateTime.Now;
                        item.CreatedBy = _LoginUser.UserID;
                    }
                    _context.Set<ExpenseVoucherWorkDetailsRelation>().AddRange(expenseVoucher.ExpenseVoucherWorkDetailsRelations);
                }

                if (expenseVoucher.ExpenseDeductions != null)
                {
                    foreach (var item in expenseVoucher.ExpenseDeductions)
                    {
                        item.CreatedOn = DateTime.Now;
                        item.CreatedBy = _LoginUser.UserID;
                    }
                    _context.Set<ExpenseDeduction>().AddRange(expenseVoucher.ExpenseDeductions);
                }
            }

        }

        public void CreateExpenseVoucherTransaction(ExpenseVoucherMaster expenseVoucher)
        {
            if (expenseVoucher.VoucherCode != 0)
            {
                expenseVoucher.ModifiedBy = _LoginUser.UserID;
                expenseVoucher.ModifiedOn = DateTime.Now;
               
                var history = new ExpenseVoucherHistory
                {
                    RoleID = _LoginUser.RoleId,
                    VoucherCode = expenseVoucher.VoucherCode,
                    VoucherType = "EX",
                    Remark = expenseVoucher.Remarks,
                    EntryType = "A",
                    CreatedOn = DateTime.Now.Date,
                    CreatedBy = _LoginUser.UserID,
                    Status = expenseVoucher.IsApproved,
                    IsLastApprover = true,
                    SendForApprovalTo = null
                };
                _context.Set<ExpenseVoucherHistory>().Add(history);

                if (expenseVoucher.IsApproved != 0)
                {
                    foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                    {
                        item.ModifiedOn = DateTime.Now;
                        item.ModifiedBy = _LoginUser.UserID;
                    }

                    if (expenseVoucher.ExpenseVoucherWorkDetailsRelations != null)
                    {
                        foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
                        {
                            item.ModifiedOn = DateTime.Now;
                            item.ModifiedBy = _LoginUser.UserID;
                        }
                    }

                    if (expenseVoucher.ExpenseDeductions != null)
                    {
                        foreach (var item in expenseVoucher.ExpenseDeductions)
                        {
                            item.ModifiedOn = DateTime.Now;
                            item.ModifiedBy = _LoginUser.UserID;
                        }
                    }

                    var _transaction = CreateExpVoucherAccountTransaction(expenseVoucher);
                    if(_transaction != null && _transaction.Count > 0)
                    {
                        _context.Set<AccountTransaction>().AddRange(_transaction);
                    }
                   
                }
                _context.Entry(expenseVoucher).State = EntityState.Modified;
            }
            else
            {
                expenseVoucher.LedgerId = (int)ExpenceType.UNPAIDEXPENSE;
                expenseVoucher.CreatedOn = DateTime.Now;
                expenseVoucher.CreatedBy = _LoginUser.UserID;

                _context.Set<ExpenseVoucherMaster>().Add(expenseVoucher);

                foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                {
                    item.CreatedBy = _LoginUser.UserID;
                    item.CreatedOn = DateTime.Now;
                }
                _context.Set<ExpenseVoucherDetail>().AddRange(expenseVoucher.ExpenseVoucherDetails);

                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations != null)
                {
                    foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
                    {
                        item.CreatedOn = DateTime.Now;
                        item.CreatedBy = _LoginUser.UserID;
                    }
                    _context.Set<ExpenseVoucherWorkDetailsRelation>().AddRange(expenseVoucher.ExpenseVoucherWorkDetailsRelations);
                }

                if (expenseVoucher.ExpenseDeductions != null)
                {
                    foreach (var item in expenseVoucher.ExpenseDeductions)
                    {
                        item.CreatedOn = DateTime.Now;
                        item.CreatedBy = _LoginUser.UserID;
                    }
                    _context.Set<ExpenseDeduction>().AddRange(expenseVoucher.ExpenseDeductions);
                }
                
                var _voucherHistory = new List<ExpenseVoucherHistory>
                {
                    new ExpenseVoucherHistory
                    {
                        RoleID = _LoginUser.RoleId,
                        VoucherCode = expenseVoucher.VoucherCode,
                        VoucherType = "EX",
                        Remark = expenseVoucher.Description,
                        EntryType = "N",
                        CreatedOn = DateTime.Now.Date,
                        CreatedBy = _LoginUser.UserID,
                        Status = FMSConstant.APPROVER_WAITING, //IsApprovedTypes.SentForApproval,
                        IsLastApprover = false,
                        SendForApprovalTo = 2220
                    }
                };
                expenseVoucher.ExpenseVoucherHistories = _voucherHistory;
                _context.Set<ExpenseVoucherHistory>().AddRange(_voucherHistory);
            }
        }

        private List<AccountTransaction> CreateExpVoucherAccountTransaction(ExpenseVoucherMaster expenseVoucher)
        {
            var _TransactionList = new List<AccountTransaction>();
            var _FYId = _context.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true).Id;

            if (expenseVoucher.VoucherCode != 0)
            {
                if (expenseVoucher.IsApproved == 1)
                {
                    int count = 1;
                    foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                    {
                        if (item.Amount != null && item.Amount > 0)
                        {
                            var _amount = new AccountTransaction
                            {
                                VNo = expenseVoucher.VoucherNumber,
                                VDate = DateTime.Now,
                                GlCode = (int)ExpenceType.UNPAIDEXPENSE,
                                DrAmt = item.Amount,
                                LocalDrAmt = item.Amount,
                                FYId = _FYId,
                                DepartmentID = expenseVoucher.DepartmentId,
                                DivisionId = expenseVoucher.SubDepartmentId,
                                PartyId = expenseVoucher.PartyId,
                                TransactionType = FMSConstant.EXPENSE_VOUCHER_PREFIX,
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now,
                                SNO = count
                            };
                            _TransactionList.Add(_amount);
                            count++;
                        }
                        if (item.TDS != null && item.TDS > 0)
                        {
                            var _tds = new AccountTransaction
                            {
                                VNo = expenseVoucher.VoucherNumber,
                                VDate = DateTime.Now,
                                GlCode = (int)ExpenceType.TDS,
                                CrAmt = item.TDS,
                                LocalCrAmt = item.TDS,
                                FYId = _FYId,
                                DepartmentID = expenseVoucher.DepartmentId,
                                DivisionId = expenseVoucher.SubDepartmentId,
                                PartyId = expenseVoucher.PartyId,
                                TransactionType = FMSConstant.EXPENSE_VOUCHER_PREFIX,
                                SlCode = 191,
                                Narration = "INCOME TAX",
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now,
                                SNO = count
                            };
                            _TransactionList.Add(_tds);
                            count++;
                        }
                        if (item.CGST != null && item.CGST > 0)
                        {
                            var _cgst = new AccountTransaction
                            {
                                VNo = expenseVoucher.VoucherNumber,
                                VDate = DateTime.Now,
                                GlCode = (int)TaxesType.CGSTCode,
                                DrAmt = item.CGST,
                                LocalDrAmt = item.CGST,
                                FYId = _FYId,
                                DepartmentID = expenseVoucher.DepartmentId,
                                DivisionId = expenseVoucher.SubDepartmentId,
                                PartyId = expenseVoucher.PartyId,
                                TransactionType = FMSConstant.EXPENSE_VOUCHER_PREFIX,
                                SlCode = 192,
                                Narration = "CGST",
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now,
                                SNO = count
                            };
                            _TransactionList.Add(_cgst);
                            count++;
                        }
                        if (item.SGST != null && item.SGST > 0)
                        {
                            var _sgst = new AccountTransaction
                            {
                                VNo = expenseVoucher.VoucherNumber,
                                VDate = DateTime.Now,
                                GlCode = (int)TaxesType.SGSTCode,
                                DrAmt = item.SGST,
                                LocalDrAmt = item.SGST,
                                FYId = _FYId,
                                DepartmentID = expenseVoucher.DepartmentId,
                                DivisionId = expenseVoucher.SubDepartmentId,
                                PartyId = expenseVoucher.PartyId,
                                TransactionType = FMSConstant.EXPENSE_VOUCHER_PREFIX,
                                SlCode = 193,
                                Narration = "SGST",
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now,
                                SNO = count
                            };
                            _TransactionList.Add(_sgst);
                            count++;
                        }
                        if (item.IGST != null && item.IGST > 0)
                        {
                            var _igst = new AccountTransaction
                            {
                                VNo = expenseVoucher.VoucherNumber,
                                VDate = DateTime.Now,
                                GlCode = (int)TaxesType.IGSTCode,
                                DrAmt = item.IGST,
                                LocalDrAmt = item.IGST,
                                FYId = _FYId,
                                DepartmentID = expenseVoucher.DepartmentId,
                                DivisionId = expenseVoucher.SubDepartmentId,
                                PartyId = expenseVoucher.PartyId,
                                TransactionType = FMSConstant.EXPENSE_VOUCHER_PREFIX,
                                SlCode = 194,
                                Narration = "IGST",
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now,
                                SNO = count
                            };
                            _TransactionList.Add(_igst);
                            count++;
                        }
                    }

                    if (expenseVoucher.ExpenseDeductions != null && expenseVoucher.ExpenseDeductions.Count > 0)
                    {
                        foreach (var item in expenseVoucher.ExpenseDeductions)
                        {
                            var _deduction = new AccountTransaction
                            {
                                VNo = expenseVoucher.VoucherNumber,
                                VDate = DateTime.Now,
                                GlCode = (int)ExpenceType.OtherDeductionOrDepositAmount,
                                CrAmt = item.DeductionAmount,
                                LocalCrAmt = item.DeductionAmount,
                                FYId = _FYId,
                                DepartmentID = expenseVoucher.DepartmentId,
                                DivisionId = expenseVoucher.SubDepartmentId,
                                PartyId = expenseVoucher.PartyId,
                                TransactionType = FMSConstant.EXPENSE_VOUCHER_PREFIX,
                                SlCode = item.DeductionMasterId,
                                Narration = _context.Set<Configuration>().FirstOrDefault(c => c.ConfigurationId == item.DeductionMasterId).ConfigText,
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now,
                                SNO = count
                            };
                            _TransactionList.Add(_deduction);
                            count++;
                        }
                    }

                }
            }
            else
            {

            }
            return _TransactionList;
        }

        //public bool RemoveInvoiceOtherDeduction(List<BookingInvoiceOtherDeductionVM> bookingInvoiceOtherDeductionVMs)
        //{
        //    if (bookingInvoiceOtherDeductionVMs != null)
        //    {
        //        using (var dbContext = new NoidaFMSEntities())
        //        {
        //            foreach (var item in bookingInvoiceOtherDeductionVMs)
        //            {
        //                var invoiceOtherDeduction = dbContext.Set<BookingInvoiceOtherDeduction>();
        //                var removeOtherDeduction = invoiceOtherDeduction.Where(x => x.InvoiceOtherDeductionId == item.InvoiceOtherDeductionId).FirstOrDefault();
        //                if (removeOtherDeduction != null)
        //                {
        //                    dbContext.Set<BookingInvoiceOtherDeduction>().Remove(removeOtherDeduction);
        //                }
        //            }
        //            dbContext.SaveChanges();
        //        }
        //    }
            
        //    return true;
        //}

        public bool RemoveExpenseVoucherDetails(List<ExpenseVoucherDetail> expenseVoucherDetailsVM)
        {
            if (expenseVoucherDetailsVM != null)
            {
                using (var dbContext = new NoidaFMSEntities())
                {
                    foreach (var item in expenseVoucherDetailsVM)
                    {
                        var expenseDetails = dbContext.Set<ExpenseVoucherDetail>();
                        var removeExpenseDetails = expenseDetails.Where(x => x.ID == item.ID).FirstOrDefault();
                        if (removeExpenseDetails != null)
                        {
                            dbContext.Set<ExpenseVoucherDetail>().Remove(removeExpenseDetails);
                        }
                    }
                    dbContext.SaveChanges();
                }  
            }

            return true;
        }

        //public List<dynamic> GetContractorDetails()
        //{
        //    var contractor = _context.Set<Contractor>();
        //    var party = _context.Set<PartyMaster>();
        //    var coaLedgerDetails = _context.Set<COALedgerDetail>();

        //    var data = (from con in contractor
        //                join p in party on con.PartyId equals p.PartyId
        //                join ledger in coaLedgerDetails on p.LedgerId equals ledger.LedgerId
        //                where con.con_IsActive == 1
        //                select new
        //                {
        //                    con.con_ContractorId,
        //                    con.con_Name,
        //                    con.con_Type,
        //                    con.con_Mobile,
        //                    con.con_PhNo,
        //                    con.con_Email,
        //                    con.con_Address1,
        //                    con.con_Address2,
        //                    con.con_Address3,
        //                    con.con_City,
        //                    con.StateId,
        //                    con.PinCode,
        //                    con.con_GSTNo,
        //                    con.con_SigningAuthority,
        //                    con.con_BankName,
        //                    con.con_IFSCCode,
        //                    con.con_AccountNo,
        //                    con.con_BranchName,
        //                    con.con_SytemCreatedDate,
        //                    con.con_LastModifiedDate,
        //                    con.con_AddedBy,
        //                    con.con_UpdatedBy,
        //                    con.con_IsActive,
        //                    con.con_PANno,
        //                    con.con_TANno,
        //                    con.con_ContractorBondDocumentPath,
        //                    con.con_BankNameGurantor,
        //                    con.con_AadhaarNo,
        //                    con.con_DINNo,
        //                    con.PartyId,
        //                    ledgerId = ledger.LedgerId,
        //                    con.CreatedBy,
        //                    con.CreatedOn,
        //                    con.ModifiedOn,
        //                    con.ModifiedBy
        //                }).ToList<dynamic>();
        //    return data;

        //}


        public List<dynamic> ExpenseVoucherDetailGetName(List<ExpenseVoucherDetail> expenseVoucherDetails)
        {
            var cOALedgerDetails = _context.Set<COALedgerDetail>();
            var configurations = _context.Set<TDSCategoryA>();

            var data = (from expense in expenseVoucherDetails
                        join coa in cOALedgerDetails on expense.AccountHeadCode equals coa.LedgerId into coaJoin
                        from coaDev in coaJoin.DefaultIfEmpty()
                        join conf in configurations on expense.ITSection equals conf.Id
                        where expense.IsActive == true
                        select new
                        {
                            expense.ID,
                            expense.VoucherCode,
                            expense.ServiceCode,
                            expense.AccountHeadCode,
                            LedgerName = coaDev != null ? coaDev.LedgerName : "",
                            expense.Amount,
                            expense.CGST,
                            expense.IGST,
                            expense.SGST,
                            expense.ITSection,
                            expense.TDS,
                            expense.PayableAmount,
                            expense.Description,
                            expense.IsActive,
                            expense.CreatedBy,
                            expense.CreatedOn,
                            expense.ModifiedBy,
                            expense.ModifiedOn,
                            Is_Visible = false,
                            IsDeleted = false,
                            AccountCode = coaDev != null ? coaDev.AccountLedegerCode : "",
                            expense.CGSTPercentage,
                            expense.SGSTPercentage,
                            expense.TDSPercentage,
                            expense.IGSTPercentage,
                            ITSectionName = conf.SectionName,
                            WorkCodeId=expense.WorkCodeId,
                            expense.EPF,
                            expense.ESI,
                            expense.PartyId,
                            expense.EmployerPercent,
                            expense.EmployerCommission,
                            expense.GrossAmount
                        }).ToList<dynamic>();

            return data;
        }


        public ExpenseVoucherMaster IsReferenceKeyExists(string referencenumber)
        {
            var expense = _context.Set<ExpenseVoucherMaster>();
            var query = expense.Where(x => x.ReferenceNumber == referencenumber).FirstOrDefault();
            return query;
        }

        public List<Configuration> GetAccountCodeByWorkCode(int? WorkCodeId)
        {
            var budgetAllocationDetail = _context.Set<PrimaryBudgetAllocationDetail>();
            var cOALedgerDetails = _context.Set<COALedgerDetail>();
            var workcodes = _context.Set<WorkCode>();



            if (WorkCodeId != null && WorkCodeId > 0)
            {
                var data = (from bud in budgetAllocationDetail
                            join wc in workcodes on bud.WorkCodeId equals wc.WorkId
                            join coa in cOALedgerDetails on (int)wc.LedgerId equals coa.LedgerId
                            where bud.WorkCodeId == WorkCodeId
                            select new
                            {
                                ConfigurationId = coa.LedgerId,
                                //ConfigText = coa.AccountLedegerCodeg
                                ConfigText = coa.LedgerName
                            }).Distinct().ToList()
                          .Select(x => new Configuration()
                          {
                              ConfigurationId = x.ConfigurationId,
                              ConfigText = x.ConfigText
                          });
                return data.ToList();
            }
            else
            {

                //var data = (from bud in budgetAllocationDetail
                //            join wc in workcodes on bud.WorkCodeId equals wc.WorkId
                //            join coa in cOALedgerDetails on (int)wc.LedgerId equals coa.LedgerId
                //            where coa.AccountCategoryId == (int)AccountCategory.Expenses
                //            select new
                //            {
                //                ConfigurationId = coa.LedgerId,
                //                //ConfigText = coa.AccountLedegerCodeg
                //                ConfigText = coa.LedgerName
                //            }).Distinct().ToList()
                //           .Select(x => new Configuration()
                //           {
                //               ConfigurationId = x.ConfigurationId,
                //               ConfigText = x.ConfigText
                //           });
                var data = (from coa in cOALedgerDetails
                            where coa.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_EXPENSE
                            select new
                            {
                                ConfigurationId = coa.LedgerId,
                                //ConfigText = coa.AccountLedegerCodeg
                                ConfigText = coa.LedgerName
                            }).Distinct().ToList()
                           .Select(x => new Configuration()
                           {
                               ConfigurationId = x.ConfigurationId,
                               ConfigText = x.ConfigText
                           });
                return data.ToList();
            }
        }


        public List<Configuration> GetAllSavedVendor()
        {
            var expenseVoucherMaster = _context.Set<ExpenseVoucherMaster>();
            var contractor = _context.Set<PartyMaster>();

            var data = (from exp in expenseVoucherMaster
                        join con in contractor on exp.ContractorVendorCode equals con.PartyId
                        select new
                        {
                            ConfigurationId = con.PartyId,
                            ConfigText = con.PartyName
                        }).Distinct().ToList()
                        .Select(x => new Configuration()
                        {
                            ConfigurationId = x.ConfigurationId,
                            ConfigText = x.ConfigText
                        });

            return data.OrderBy(x => x.ConfigText).ToList();
        }
        //public string GetAccountName(int accountcode, string type)
        //{
        //    var cOALedgerDetails = _context.Set<COALedgerDetail>();
        //    var contractor = _context.Set<Contractor>();
        //    var party = _context.Set<PartyMaster>();
        //    var accountname = string.Empty;
        //    //(n.Narration != "CGST" && n.Narration != "SGST" &&
        //    //                n.Narration != "TDS" && n.Narration != "GlCode") == true ? (from x in COALedgerDetails where x.LedgerId == n.GlCode select x.LedgerName).FirstOrDefault() :
        //    //                "AAA",
        //    if (accountcode == (int)TaxesType.CGSTCode) //77    --(int)Constants.CGST
        //    {
        //        accountname = "CGST";
        //    }
        //    else if (accountcode == (int)TaxesType.SGSTCode) //78  --Constants.SGST
        //    { accountname = "SGST"; }
        //    else if (accountcode == (int)ExpenceType.TDS)
        //    { accountname = "TDS"; }
        //    else if (type == "GlCode")
        //    {
        //        #region When vendor/contractor has ledger id 
        //        //accountname = (from p in party
        //        //               where p.LedgerId == accountcode
        //        //               select p.PartyName).FirstOrDefault();
        //        #endregion
        //        accountname = (from p in cOALedgerDetails
        //                       where p.LedgerId == accountcode
        //                       select p.LedgerName).FirstOrDefault();


        //    }
        //    else
        //    {
        //        accountname = (from datax in cOALedgerDetails where datax.LedgerId == accountcode select datax.LedgerName).FirstOrDefault();
        //    }
        //    return accountname;
        //}
        public List<dynamic> GetAccountTransactionDetails(string VoucherNumber)
        {
            var acctDetails = _context.Set<AccountTransaction>();// _fMSUnitOfWork.ExpenseVoucherRepository.GetAllAccountTransaction().Where(x => x.VNo == VoucherNumber).ToList();
            var acctDetailslst = acctDetails.ToList();
            var data = (from n in acctDetailslst
                        where n.VNo == VoucherNumber
                        select new
                        {
                            AccountID = n.GlCode,
                            AccontName = "NA", //GetAccountName(n.GlCode, n.Narration),
                            Debit = n.DrAmt,
                            Credit = n.CrAmt,
                            ModifiedDebit = n.CrAmt,
                            ModifiedCredit = n.DrAmt,
                            Remark = ""
                        }
                     ).ToList<dynamic>();
            return data;
        }
        public List<dynamic> ExpenseVoucherGetVendorName(List<ExpenseVoucherMaster> expenseVoucher)
        {

            var contractor = _context.Set<PartyMaster>();
            var configuraion = _context.Set<DepartmentMaster>();
            var payment = _context.Set<PaymentVoucherVendorDetail>();

            var data = (from expense in expenseVoucher
                        join con in contractor on expense.ContractorVendorCode equals con.PartyId
                        join conf in configuraion on expense.DepartmentId equals conf.DepartmentId
                        join p in payment on expense.VoucherCode equals p.ExpenseVoucherCode into sd
                        from s in sd.DefaultIfEmpty()
                        select new
                        {
                            expense.Security,
                            expense.MiscellaneousDeposit,
                            expense.LabourCess,
                            expense.OtherDeductionOrRecoveryAmount,
                            expense.VoucherCode,
                            expense.VoucherNumber,
                            expense.VoucherDate,
                            expense.DepartmentId,
                            expense.InvoiceNo,
                            expense.InvoiceDate,
                            expense.ContractorVendorCode,
                            expense.PaymentTerm,
                            expense.InvoicePDFPath,
                            expense.Amount,
                            expense.NetPayable,
                            expense.Description,
                            expense.IsActive,
                            expense.CreatedBy,
                            expense.CreatedOn,
                            expense.ModifiedBy,
                            expense.ModifiedOn,
                            expense.IsApproved,
                            expense.ApprovedBy,
                            expense.Remarks,
                            expense.ReferenceNumber,
                            ContractorVendorName = con.PartyName,
                            Department = conf.DepartmentName,
                            EntryType = string.Empty,
                            expense.ReferenceVoucherCode,
                            expense.ProjectType,
                            expense.PartyId,
                            expense.LedgerId,
                            IsChildCreated = expense.ReferenceVoucherCode,
                            expense.TypeEntry,
                            expense.TaxApplicableType,
                            IsParentHaveChild = expenseVoucher.Where(x => x.ReferenceVoucherCode == expense.VoucherCode).Count() > 0 ? 1 : 0,// Cehck is current voucher has child voucher(revrse/adjustment)
                            IsPayment = s == null ? false : true,
                            IsPaid = s != null ? (payment.Where(x => x.PayStatus == 1 && x.ExpenseVoucherCode == expense.VoucherCode).ToList().Count() > 0 ? "Paid" : "Partially Paid") : string.Empty,
                            expense.CGSTOutput,
                            expense.SGSTOutput,
                            expense.IGSTOutput,
                            ProjectID = 0,
                            RoleAllowForApprove = 0,
                            IsLastApprover = false,
                            AllStatusHistory = string.Empty,
                            expense.IsWorkCode,
                            RoleId = 0,
                            AmountII = 0,
                            NetPayableII = 0,
                            IsVoucherGenerated = false,
                            expense.BookingId,
                            expense.SubDepartmentId,
                            expense.TDSTotal,
                            expense.OtherDeductionTotal
                        }).ToList<dynamic>();

            return data;
        }

        public IQueryable<dynamic> ExpenseVoucherGet(int VendorCode)
        {
            var expenseVoucher = _context.Set<ExpenseVoucherMaster>();
            var contractor = _context.Set<PartyMaster>();
            var configuraion = _context.Set<DepartmentMaster>();
            var payment = _context.Set<PaymentVoucherVendorDetail>();
            var data = (from expense in expenseVoucher
                        where expense.IsApproved == FMSConstant.APPROVER_APPROVED //IsApprovedTypes.Approved
                        join con in contractor on expense.ContractorVendorCode equals con.PartyId
                        join conf in configuraion on expense.DepartmentId equals conf.DepartmentId
                        join p in payment on expense.VoucherCode equals p.ExpenseVoucherCode into sd
                        from s in sd.DefaultIfEmpty()
                        where expense.ContractorVendorCode == VendorCode
                        && expense.IsActive == true && expense.IsApproved == FMSConstant.APPROVER_APPROVED //(int)IsApprovedTypes.Approved
                        && expense.TypeEntry != FMSConstant.ENTRY_TYPE_R
                        select new
                        {
                            expense.Security,
                            expense.MiscellaneousDeposit,
                            expense.LabourCess,
                            expense.OtherDeductionOrRecoveryAmount,
                            expense.VoucherCode,
                            expense.VoucherNumber,
                            expense.VoucherDate,
                            expense.DepartmentId,
                            expense.InvoiceNo,
                            expense.InvoiceDate,
                            expense.ContractorVendorCode,
                            expense.PaymentTerm,
                            expense.InvoicePDFPath,
                            expense.Amount,
                            expense.NetPayable,
                            expense.Description,
                            expense.IsActive,
                            expense.CreatedBy,
                            expense.CreatedOn,
                            expense.ModifiedBy,
                            expense.ModifiedOn,
                            expense.IsApproved,
                            expense.ApprovedBy,
                            expense.Remarks,
                            expense.ReferenceNumber,
                            expense.ReferenceVoucherCode,
                            expense.PartyId,
                            expense.LedgerId,
                            expense.TypeEntry,
                            IsChildCreated = expense.ReferenceVoucherCode,
                            ContractorVendorName = string.Empty,
                            Department = string.Empty,
                            EntryType = string.Empty,
                            IsPayment = false,
                            TaxApplicableType = expense.TaxApplicableType,
                            IsParentHaveChild = expenseVoucher.Where(x => x.ReferenceVoucherCode == expense.VoucherCode && x.IsApproved == FMSConstant.APPROVER_APPROVED && expense.TypeEntry != "R").Count() > 0 ? 1 : 0,
                            expense.ProjectType,
                            IsPaid = s != null ? (payment.Where(x => x.PayStatus == 1).ToList().Count() > 0 ? "Paid" : "Partially Paid") : string.Empty,
                            expense.CGSTOutput,
                            expense.SGSTOutput,
                            expense.IGSTOutput,
                            ProjectID = 0,
                            RoleAllowForApprove = 0,
                            IsLastApprover = false,
                            AllStatusHistory = string.Empty,
                            expense.IsWorkCode,
                            RoleId = 0,
                            AmountII = 0,
                            NetPayableII = 0,
                            IsVoucherGenerated = false,
                            expense.BookingId,
                            expense.SubDepartmentId,
                            SubDepartment = string.Empty,
                            expense.TDSTotal,
                            expense.OtherDeductionTotal,
                            expense.VoucherTypeId,
                            expense.ProjectOrderTypeId,
                            expense.FYCode,
                            expense.DivisionRegisterNo,
                            expense.CentralAccountRegisterNo,
                            expense.GrossAmount,
                            expense.TotalGST
                        }).AsQueryable<dynamic>();

            return data;
        }

        public ExpenseVoucherMaster SaveExpenseVoucher(ExpenseVoucherMaster expenseVoucher)
        {
            if (expenseVoucher.VoucherCode != 0)
            {

            }
            else
            {
                var _SessionProvider = new Common.Helpers.SessionProvider();
                var _UserInfo = _SessionProvider.SessionCurrentUserDetail;

                expenseVoucher.CreatedBy = _UserInfo.UserID;
                expenseVoucher.CreatedOn = DateTime.Now;
                _context.Set<ExpenseVoucherMaster>().Add(expenseVoucher);
                //_context.SaveChanges();
                foreach (var item in expenseVoucher.ExpenseVoucherDetails)
                {
                    item.CreatedBy = _UserInfo.UserID;
                    item.CreatedOn = DateTime.Now;
                    //_addOrUpdateHelper.Added(_context, item, userId);
                }
                //_context.Set<ExpenseVoucherDetail>().AddRange(expenseVoucher.ExpenseVoucherDetails);

                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations != null)
                {
                    foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
                    {
                        item.CreatedBy = _UserInfo.UserID;
                        item.CreatedOn = DateTime.Now;
                        //_addOrUpdateHelper.Added(_context, item, userId);
                    }
                }
                    
                //deduction added on 20th jan
                if (expenseVoucher.ExpenseDeductions != null)
                {
                    foreach (var item in expenseVoucher.ExpenseDeductions)
                    {
                        item.ExpenseVoucherId = expenseVoucher.VoucherCode;
                        //_addOrUpdateHelper.Added(_context, item, userId);
                    }
                }


                expenseVoucher.LedgerId = (int)ExpenceType.UNPAIDEXPENSE;
                //_addOrUpdateHelper.Added(_context, expenseVoucher, userId);
                //_addOrUpdateHelper.Added(_context, expenseVoucher);
                
            }
            return expenseVoucher;
        }
        

        //public List<dynamic> ExpenseVoucherGetVendorNameOld(List<ExpenseVoucherMaster> expenseVoucher)
        //{
        //    var Contractor = _context.Set<Contractor>();
        //    var Configuraion = _context.Set<DepartmentMaster>();

        //    var data = (from expense in expenseVoucher
        //                join con in Contractor on expense.ContractorVendorCode equals con.con_ContractorId
        //                join conf in Configuraion on expense.DepartmentId equals conf.DepartmentId

        //                select new
        //                {
        //                    expense.VoucherCode,
        //                    expense.VoucherNumber,
        //                    expense.VoucherDate,
        //                    expense.DepartmentId,
        //                    expense.InvoiceNo,
        //                    expense.InvoiceDate,
        //                    expense.ContractorVendorCode,
        //                    expense.PaymentTerm,
        //                    expense.InvoicePDFPath,
        //                    expense.Amount,
        //                    expense.NetPayable,
        //                    expense.Description,
        //                    expense.IsActive,
        //                    expense.CreatedBy,
        //                    expense.CreatedOn,
        //                    expense.ModifiedBy,
        //                    expense.ModifiedOn,
        //                    expense.IsApproved,
        //                    expense.ApprovedBy,
        //                    expense.Remarks,
        //                    expense.ReferenceNumber,
        //                    ContractorVendorName = con.con_Name,
        //                    Department = conf.DepartmentName,
        //                    EntryType = string.Empty,
        //                    expense.ReferenceVoucherCode,
        //                    expense.PartyId,
        //                    expense.LedgerId

        //                }).ToList<dynamic>();

        //    return data;
        //}


    }
}
//public void CreateExpenseVoucher_Old(ExpenseVoucherMaster expenseVoucher, int userId, string EntryType = EntryTypes.New)
//{
//    if (expenseVoucher.VoucherCode != 0)
//    {
//        foreach (var item in expenseVoucher.ExpenseVoucherDetails)
//        {
//            item.VoucherCode = expenseVoucher.VoucherCode;
//            _context.Entry(item).State = item.ID == 0 ? EntityState.Added : EntityState.Modified;
//        }

//        foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
//        {
//            item.VoucherCode = expenseVoucher.VoucherCode;
//            _context.Entry(item).State = item.ID == 0 ? EntityState.Added : EntityState.Modified;
//        }
//        _context.Entry(expenseVoucher).State = EntityState.Modified;
//    }
//    else
//    {
//        decimal? CGST = 0;
//        decimal? SGST = 0;
//        decimal? TDS = 0;
//        decimal? TotalPayableAmount = 0;
//        int SlNo = 0;
//        _context.Set<ExpenseVoucherMaster>().Add(expenseVoucher);
//        foreach (var item in expenseVoucher.ExpenseVoucherDetails)
//        {
//            SlNo++;
//            CGST += item.CGST;
//            SGST += item.SGST;
//            TDS += item.TDS;
//            TotalPayableAmount += item.Amount;

//            var expenseVoucherTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber,
//                (int)item.AccountHeadCode, EntryType == EntryTypes.Reverse ? item.PayableAmount : null, EntryType == EntryTypes.New ? item.PayableAmount : null, item.Description);
//            expenseVoucherTrans.SNO = SlNo;
//            _addOrUpdateHelper.Added(_context, expenseVoucherTrans, userId);

//            _addOrUpdateHelper.Added(_context, item, userId);
//        }
//        foreach (var item in expenseVoucher.ExpenseVoucherWorkDetailsRelations)
//        {
//            _addOrUpdateHelper.Added(_context, item, userId);
//        }

//        var CGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)LedgerCode.CGSTReceivable, EntryType == EntryTypes.Reverse ? CGST : null, EntryType == EntryTypes.New ? CGST : null, "CGST");
//        _addOrUpdateHelper.Added(_context, CGSTTrans, userId);

//        var SGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)LedgerCode.SGSTReceivable, EntryType == EntryTypes.Reverse ? SGST : null, EntryType == EntryTypes.New ? SGST : null, "SGST");
//        _addOrUpdateHelper.Added(_context, SGSTTrans, userId);

//        var TDSTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)LedgerCode.TDS, EntryType == EntryTypes.Reverse ? TDS : null, EntryType == EntryTypes.New ? TDS : null, "TDS");
//        _addOrUpdateHelper.Added(_context, TDSTrans, userId);

//        var GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)(expenseVoucher.LedgerId), EntryType == EntryTypes.New ? TotalPayableAmount : null, EntryType == EntryTypes.Reverse ? TotalPayableAmount : null, "GlCode");//false
//                                                                                                                                                                                                                                                                                  // var GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(expenseVoucher.VoucherNumber, (int)(expenseVoucher.ContractorVendorCode), EntryType == EntryTypes.New ? TotalPayableAmount : null, EntryType == EntryTypes.Reverse ? TotalPayableAmount : null, "GlCode");//false
//        _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);


//        _addOrUpdateHelper.Added(_context, expenseVoucher, userId);
//    }
//}