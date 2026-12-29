using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Repository.AcctTransaction
{
    public class FMSAccountTransactionRepository : FMSRepository<AccountTransaction>, IFMSAccountTransactionRepository
    {
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSAccountTransactionRepository(DbContext context) : base(context) {
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="VNo"></param>
        /// <param name="GlCode"></param>
        /// <param name="Credit"></param>
        /// <param name="Debit"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public AccountTransaction CreateAccountTransaction(string VNo,
           int GlCode,
           Nullable<decimal> Credit,
           Nullable<decimal> Debit,
           string Description, int departmentId, Nullable<int> PartyId, string TransactionType)
        {
            return CreateAccountTransaction(
                0,//Id
                VNo,//VNo
                DateTime.Now,//VDate
                null,//CrCode
                0,//CrRate
                GlCode,//GlCode
                Debit,//DrAmt
                Credit,//CrAmt
                Debit,//LocalDrAmt
                Credit,//LocalCrAmt
                Description,//Narration
                Description,//Remarks
                null,//Source
                null,//SNO
                null,//CbCode
                null,//CreatedById
                null,//ReferenceId
                1,//FYId ToDo
                null,//DueDate
                null,//SlCode
                null,//BranchId
                null,//VMiti
                null,//AgentCode
                null,//IsActive
                departmentId,//departmentId
                PartyId,
                TransactionType
                );
        }

        
       
        public IQueryable<AccountTransaction> GetAllAccountTransaction()
        {
            var accountTransaction = _context.Set<AccountTransaction>();
            var accthead = _context.Set<COALedgerDetail>();
            var con = _context.Set<PartyMaster>();
            var data = (from acct in accountTransaction
                        select acct
                        ).AsQueryable<AccountTransaction>(); ;
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="VNo"></param>
        /// <param name="VDate"></param>
        /// <param name="CrCode"></param>
        /// <param name="CrRate"></param>
        /// <param name="GlCode"></param>
        /// <param name="DrAmt"></param>
        /// <param name="CrAmt"></param>
        /// <param name="LocalDrAmt"></param>
        /// <param name="LocalCrAmt"></param>
        /// <param name="Narration"></param>
        /// <param name="Remarks"></param>
        /// <param name="Source"></param>
        /// <param name="SNO"></param>
        /// <param name="CbCode"></param>
        /// <param name="CreatedById"></param>
        /// <param name="ReferenceId"></param>
        /// <param name="FYId"></param>
        /// <param name="DueDate"></param>
        /// <param name="SlCode"></param>
        /// <param name="BranchId"></param>
        /// <param name="VMiti"></param>
        /// <param name="AgentCode"></param>
        /// <param name="IsActive"></param>
        /// <param name="departmentId"></param>
        /// <returns></returns>
        public AccountTransaction CreateAccountTransaction(int Id,
            string VNo,
            Nullable<System.DateTime> VDate,
            string CrCode,
            decimal CrRate,
            int GlCode,
            Nullable<decimal> DrAmt,
            Nullable<decimal> CrAmt,
            Nullable<decimal> LocalDrAmt,
            Nullable<decimal> LocalCrAmt,
            string Narration,
            string Remarks,
            string Source,
            Nullable<int> SNO,
            Nullable<int> CbCode,
            Nullable<int> CreatedById,
            Nullable<int> ReferenceId,
            Nullable<int> FYId,
            Nullable<System.DateTime> DueDate,
            Nullable<int> SlCode,
            Nullable<int> BranchId,
            string VMiti,
            string AgentCode,
            Nullable<bool> IsActive, 
            int departmentId,
            Nullable<int> PartyId,
           string  TransactionType)
        {
            var accountTransaction = new AccountTransaction
            {
                Id = Id,
                VNo = VNo,
                VDate = VDate,
                CrCode = CrCode,
                CrRate = CrRate,
                GlCode = GlCode,
                DrAmt = DrAmt,
                CrAmt = CrAmt,
                LocalDrAmt = LocalDrAmt,
                LocalCrAmt = LocalCrAmt,
                Narration = Narration,
                Remarks = Remarks,
                Source = Source,
                SNO = SNO,
                CbCode = CbCode,
                CreatedById = CreatedById,
                ReferenceId = ReferenceId,
                FYId = FYId,
                DueDate = DueDate,
                SlCode = SlCode,
                BranchId = BranchId,
                VMiti = VMiti,
                AgentCode = AgentCode,
                DepartmentID = departmentId, PartyId = PartyId, TransactionType = TransactionType
            };
            return accountTransaction;
        }

        public List<AccountTransaction> CreateExpenseVoucherTransaction(ExpenseVoucherMaster expenseVoucher)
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
                                Narration = _context.Set<Configuration>().FirstOrDefault(c=>c.ConfigurationId==item.DeductionMasterId).ConfigText,
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now,
                                SNO = count
                            };
                            _TransactionList.Add(_deduction);
                            count++;
                        }
                    }


                    expenseVoucher.LedgerId = (int)ExpenceType.UNPAIDEXPENSE;
                }
                //_context.Entry(expenseVoucher).State = EntityState.Modified;
            }
            else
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


                expenseVoucher.LedgerId = (int)ExpenceType.UNPAIDEXPENSE;
            }

            return _TransactionList;
        }

        public List<AccountTransaction> CreatePaymentVoucherTransaction(PaymentVoucherVendorMaster payvoucher)
        {
            var _TransactionList = new List<AccountTransaction>();
            var _FYId = _context.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true).Id;
            if(payvoucher.VoucherCode != 0)
            {
                if(payvoucher.PaymentVoucherVendorDetails != null && payvoucher.PaymentVoucherVendorDetails.Count > 0)
                {
                    int count = 1;
                    foreach(var item in payvoucher.PaymentVoucherVendorDetails)
                    {
                        var _payment = new AccountTransaction
                        {
                            VNo = payvoucher.VoucherNumber,
                            VDate = DateTime.Now,
                            GlCode = (int)ExpenceType.UNPAIDEXPENSE,
                            DrAmt = item.AmountPaid,
                            LocalCrAmt = item.AmountPaid,
                            FYId = _FYId,
                            DepartmentID = item.ExpenseVoucherMaster.DepartmentId,
                            PartyId = payvoucher.PartyId,
                            TransactionType = FMSConstant.PAYMENT_VOUCHER_PREFIX,
                            Narration = "Payment",
                            IsActive = true,
                            CreatedBy = _LoginUser.UserID,
                            CreatedOn = DateTime.Now,
                            SNO = count
                        };
                        _TransactionList.Add(_payment);
                        count++;
                    }
                }
            }

            return _TransactionList;
        }

        public List<AccountTransaction> CreateJournalVoucherTransaction(JournalVoucherMaster payvoucher)
        {
            var _TransactionList = new List<AccountTransaction>();
            var _FYId = _context.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true).Id;
            if (payvoucher.VoucherCode != 0)
            {
                if (payvoucher.JournalVoucherDetails != null && payvoucher.JournalVoucherDetails.Count > 0)
                {
                    int count = 1;
                    foreach (var item in payvoucher.JournalVoucherDetails)
                    {
                        var _payment = new AccountTransaction
                        {
                            VNo = payvoucher.VoucherNumber,
                            VDate = DateTime.Now,
                            GlCode = item.AccountHeadCode.Value,
                            DrAmt = item.Debit,
                            LocalDrAmt = item.Debit,
                            CrAmt = item.Credit,
                            LocalCrAmt = item.Credit,
                            FYId = _FYId,
                            DepartmentID = payvoucher.DivisionId,
                            PartyId = payvoucher.VendorCode,
                            TransactionType = FMSConstant.JOURNAL_VOUCHER_PREFIX,
                            Narration = "ADJUSTMENT",
                            IsActive = true,
                            CreatedBy = _LoginUser.UserID,
                            CreatedOn = DateTime.Now,
                            SNO = count
                        };
                        _TransactionList.Add(_payment);
                        count++;
                    }
                }
            }

            return _TransactionList;
        }
    }
}
