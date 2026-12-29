using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.AcctTransaction;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Common;

namespace NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherVendorRepository
{
    public class FMSPaymentVoucherVendorRepository : FMSRepository<PaymentVoucherVendorMaster>, IFMSPaymentVoucherVendorRepository
    {
        private IFMSAccountTransactionRepository _fMSAccountTransactionRepository;

        public FMSPaymentVoucherVendorRepository(DbContext context) : base(context)
        {
            _fMSAccountTransactionRepository = new FMSAccountTransactionRepository(_context);
        }

        public void CreatePaymentVoucherVendor(PaymentVoucherVendorMaster paymentVoucherVendor, int userId, int departmentid)
        {

            if (paymentVoucherVendor.VoucherCode != 0)
            {
                foreach (var item in paymentVoucherVendor.PaymentVoucherVendorDetails)
                {
                    item.VoucherCode = paymentVoucherVendor.VoucherCode;
                    _context.Entry(item).State = item.VoucherCode == 0 ? EntityState.Added : EntityState.Modified;
                }
                _context.Entry(paymentVoucherVendor).State = EntityState.Modified;
            }
            else
            {
                _context.Set<PaymentVoucherVendorMaster>().Add(paymentVoucherVendor);

                foreach (var item in paymentVoucherVendor.PaymentVoucherVendorDetails)
                {
                    _addOrUpdateHelper.Added(_context, item, userId);
                }

                var GlCodeTrans = new AccountTransaction();
                if (paymentVoucherVendor.ModeOfPaymentCode != FMSConstant.RTGS_PAYMENT_ID)
                {
                    GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(paymentVoucherVendor.VoucherNumber, (int)(ExpenceType.UNPAIDEXPENSE), null, paymentVoucherVendor.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid), "GlCode", departmentid, paymentVoucherVendor.VendorCode, FMSConstant.PAYMENT_VOUCHER_PREFIX);
                    _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);

                    //Todo
                    GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(paymentVoucherVendor.VoucherNumber, (int)paymentVoucherVendor.BranchLedgerCode, paymentVoucherVendor.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid), null, "Cash/Bank", departmentid, paymentVoucherVendor.VendorCode, FMSConstant.PAYMENT_VOUCHER_PREFIX);
                }

                /////////////  Invoice 
                //var invoice = _context.Set<InvoiceDetail>();
                //var expenseVoucher = _context.Set<ExpenseVoucherMaster>();

                //foreach (var item in paymentVoucherVendor.PaymentVoucherVendorDetails)
                //{
                //    var GetInvoiceNumber = expenseVoucher.Where(x => x.VoucherCode == item.ExpenseVoucherCode).FirstOrDefault().InvoiceNo;
                //    if (GetInvoiceNumber != null)
                //    {
                //        var inv = invoice.Where(x => x.inv_Id == GetInvoiceNumber).FirstOrDefault();
                //        if (inv.inv_AmountPaid == null)
                //        {
                //            inv.inv_AmountPaid = 0;
                //        }

                //        decimal Amountaid = (decimal)inv.inv_AmountPaid + (decimal)item.AmountPaid;
                //        var paidDate = paymentVoucherVendor.VoucherDate;
                //        inv.inv_AmountPaid = (double)Amountaid;
                //        inv.inv_AmountPaidDate = paidDate;
                //        if (item.PayStatus == (int)PaymentStatus.Paid)
                //            inv.inv_Process = InvoicePaymentStatus.Paid;
                //        else if (item.PayStatus == (int)PaymentStatus.PatiallyPaid)
                //            inv.inv_Process = InvoicePaymentStatus.PartiallyPaid;
                //        _context.Entry(inv).State = EntityState.Modified;
                //    }
                //}

                //////////////// Invoice
                if (paymentVoucherVendor.ModeOfPaymentCode != FMSConstant.RTGS_PAYMENT_ID) { _addOrUpdateHelper.Added(_context, GlCodeTrans, userId); }
                _addOrUpdateHelper.Added(_context, paymentVoucherVendor, userId);
            }
        }

        public IQueryable<ExpenseVoucherMaster> GetPaymentDetail(int VendorCode)// int VendorCode
        {
            var expenseVocuherDetails = _context.Set<ExpenseVoucherDetail>();
            var expenseVocuherMaster = _context.Set<ExpenseVoucherMaster>();
            var paymentVoucherVendorDetail = _context.Set<PaymentVoucherVendorDetail>();

            return expenseVocuherMaster.Where(x => x.ContractorVendorCode == VendorCode && x.IsActive == true).AsQueryable<ExpenseVoucherMaster>();
        }

        //public IQueryable<Contractor> GetAllVendorInExpenseVoucher1()
        //{
        //    var pexpense = _context.Set<ExpenseVoucherMaster>();
        //    var contractor = _context.Set<Contractor>();
        //    var data = (from con in contractor
        //                where con.con_IsActive == 1
        //                join exp in pexpense on con.con_ContractorId equals exp.ContractorVendorCode
        //                select con
        //                ).AsQueryable<Contractor>();
        //    return data;
        //}

        public IQueryable<PartyMaster> GetAllVendorInExpenseVoucher()
        {
            var pexpense = _context.Set<ExpenseVoucherMaster>();
            var contractor = _context.Set<PartyMaster>();
            var data = (from con in contractor
                        where con.IsActive == true
                        join exp in pexpense on con.PartyId equals exp.ContractorVendorCode
                        select con
                        ).AsQueryable<PartyMaster>();
            return data;
        }

        public IQueryable<PartyMaster> GetPartyDetailsByPartyId(int? partyId)
        {
            var pexpense = _context.Set<ExpenseVoucherMaster>();
            var contractor = _context.Set<PartyMaster>();
            var data = (from con in contractor
                        where con.IsActive == true
                        && con.PartyId==partyId
                        join exp in pexpense on con.PartyId equals exp.ContractorVendorCode
                        select con
                        ).AsQueryable<PartyMaster>();
            return data;
        }

        public DataSourceResult GetContractorDetails(DataSourceRequest request)
        {
            var party = _context.Set<PartyMaster>();
            var coaLedgerDetails = _context.Set<COALedgerDetail>();
            var pexpense = _context.Set<ExpenseVoucherMaster>();
            var bankMaster = _context.Set<BankMaster>();

            var data = (from p in party
                        join exp in pexpense on p.PartyId equals exp.ContractorVendorCode
                        where p.IsActive == true
                        orderby p.PartyName
                        select new
                        {
                            p.BankId,
                            BankName = p.BankName != null ? p.BankName : string.Empty,
                            BranchName = p.BranchName != null ? p.BranchName : string.Empty,
                            p.BranchId,
                            p.CreatedBy,
                            p.CreatedOn,
                            p.EmailId,
                            p.GSTNo,
                            p.IFSCode,
                            p.IsActive,
                            p.LedgerId,
                            p.LedgerName,
                            p.MobileNo,
                            p.ModifiedBy,
                            p.ModifiedOn,
                            p.PanNo,
                            p.PartyAcno,
                            p.PartyAddress,
                            p.CorrespondenceAddress,
                            p.PartyId,
                            p.PartyName,
                            p.PartyTypeId,
                            p.PhoneNo,
                            p.ServiceTaxNo,
                            p.TinTanNo,
                            p.PartyCode
                        }).Distinct();
            return data.ToDataSourceResult(request);
        }

        public IQueryable<dynamic> GetPaymentVoucherVendorDetails(int ExpenseVoucherNumber)
        {
            var paymentVoucherVendordetail = _context.Set<PaymentVoucherVendorDetail>();
            var paymentVoucherVendorMaster = _context.Set<PaymentVoucherVendorMaster>();
            var contractorMaster = _context.Set<PartyMaster>();
            var bankMaster = _context.Set<BankMaster>();
            var conf = _context.Set<Configuration>();

            var data = (from pvd in paymentVoucherVendordetail
                        where pvd.ExpenseVoucherCode == ExpenseVoucherNumber
                        join pvm in paymentVoucherVendorMaster on pvd.VoucherCode equals pvm.VoucherCode
                        join con in contractorMaster on pvm.VendorCode equals con.PartyId
                        join cnf in conf on pvm.ModeOfPaymentCode equals cnf.ConfigurationId
                        select new
                        {
                            pvd.Amount,
                            pvd.AmountPaid,
                            pvm.VoucherNumber,
                            pvm.VoucherDate,
                            BankName = con.BankName != null ? con.BankName : string.Empty,
                            BranchName = con.BranchName != null ? con.BranchName : string.Empty,
                            VendorName = con.PartyName,
                            pvm.ChequeDate,
                            pvm.ChequeNumber,
                            pvm.IsActive,
                            pvm.CreatedBy,
                            CreatedDate = pvm.CreatedOn,
                            pvm.ModifiedBy,
                            ModifiedDate = pvm.ModifiedOn,
                            pvm.VoucherCode,
                            pvm.VendorCompanyCode,
                            pvm.VendorCode,
                            pvm.BankCode,
                            AccountNo = con.PartyAcno,
                            Address = con.PartyAddress,
                            con.PartyId,
                            con.LedgerId,
                            pvm.ModeOfPaymentCode,
                            pvm.BranchLedgerCode,
                            pvm.BranchCode,
                            PaymentBankName = pvm.BankMaster.bankName != null ? pvm.BankMaster.bankName : string.Empty,
                            PaymentBranchName = pvm.BankMaster.BranchMasters.FirstOrDefault(m => m.branchId == pvm.BranchCode).branchName,
                            ModeOfPaymentName = cnf.ConfigText,
                            UniqueTransactionNumber = pvm.UniqueTransactionNumber != null ? pvm.UniqueTransactionNumber : string.Empty,
                            pvm.IsDispatch,
                            pvm.LockID,
                            pvm.BankMaster,
                            pvm.BranchMaster,
                            pvm.PartyMaster,
                            pvm.PaymentVoucherVendorDetails,
                            pvd.ExpenseVoucherCode,
                            PartyCode = con.PartyCode,
                            pvm.FinancialYearCode,
                            FromDate = pvm.CreatedOn,
                            ToDate = pvm.CreatedOn,
                            Reason = "",
                            ReturnType = ""
                        }).Where(x => x.IsActive == true).AsQueryable<dynamic>();
            var listing = data.ToList();

            return data;
        }

        #region Lock Id Generation

        public void SaveChequeIssueRTGSDispatch(ChequeIssueRTGSDispatch chequeIssueRTGSDispatch, int userId)
        {
            if (chequeIssueRTGSDispatch.ID != 0)
            {
                _addOrUpdateHelper.Modified(_context, chequeIssueRTGSDispatch, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, chequeIssueRTGSDispatch, userId);
            }
        }

        public void SavePaymentVendorVoucherMaster(PaymentVoucherVendorMaster paymentVoucherVendorMaster, int userId)
        {
            if (paymentVoucherVendorMaster.VoucherCode != 0)
            {
                _addOrUpdateHelper.Modified(_context, paymentVoucherVendorMaster, userId);

                var GlCodeTrans = new AccountTransaction();
                int departmentId = paymentVoucherVendorMaster.PaymentVoucherVendorDetails.FirstOrDefault().ExpenseVoucherMaster.DepartmentId > 0 ? (int)paymentVoucherVendorMaster.PaymentVoucherVendorDetails.FirstOrDefault().ExpenseVoucherMaster.DepartmentId : 0;
                if (paymentVoucherVendorMaster.ModeOfPaymentCode == FMSConstant.RTGS_PAYMENT_ID && paymentVoucherVendorMaster.IsDispatch == true && string.IsNullOrEmpty(paymentVoucherVendorMaster.UniqueTransactionNumber))
                {
                    // Credit
                    GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(paymentVoucherVendorMaster.VoucherNumber, (int)(ExpenceType.UNPAIDEXPENSE), null, paymentVoucherVendorMaster.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid), "GlCode", departmentId, paymentVoucherVendorMaster.VendorCode, FMSConstant.PAYMENT_VOUCHER_PREFIX);
                    _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);

                    // Debit
                    GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(paymentVoucherVendorMaster.VoucherNumber, (int)paymentVoucherVendorMaster.BranchLedgerCode, paymentVoucherVendorMaster.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid), null, "Cash/Bank", departmentId, paymentVoucherVendorMaster.VendorCode, FMSConstant.PAYMENT_VOUCHER_PREFIX);
                    _addOrUpdateHelper.Added(_context, GlCodeTrans, userId);
                }
            }
            else
            {
                _addOrUpdateHelper.Added(_context, paymentVoucherVendorMaster, userId);
            }
        }

        #endregion

        public void SavePaymentVoucherData(PaymentVoucherVendorMaster payVoucherMaster, int departmentid)
        {
            var _SessionProvider = new SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;

            if (payVoucherMaster.VoucherCode != 0)
            {
                foreach (var item in payVoucherMaster.PaymentVoucherVendorDetails)
                {
                    item.VoucherCode = payVoucherMaster.VoucherCode;
                    _context.Entry(item).State = item.VoucherCode == 0 ? EntityState.Added : EntityState.Modified;
                }
                _context.Entry(payVoucherMaster).State = EntityState.Modified;
            }
            else
            {
                payVoucherMaster.CreatedBy = _UserInfo.UserID;
                payVoucherMaster.CreatedOn = System.DateTime.Now;
                _context.Set<PaymentVoucherVendorMaster>().Add(payVoucherMaster);

                foreach (var item in payVoucherMaster.PaymentVoucherVendorDetails)
                {
                    item.PartyId = item.PartyId == null ? payVoucherMaster.VendorCode : item.PartyId;
                    item.CreatedBy = _UserInfo.UserID;
                    item.CreatedOn = System.DateTime.Now;
                    _context.Entry(item).State = EntityState.Added;
                    ////_addOrUpdateHelper.Added(_context, item, _UserInfo.UserID);
                }
                _context.Set<PaymentVoucherVendorDetail>().AddRange(payVoucherMaster.PaymentVoucherVendorDetails);

                // Save Transaction Account
                var GlCodeTrans = new AccountTransaction();
                if (payVoucherMaster.ModeOfPaymentCode != FMSConstant.RTGS_PAYMENT_ID)
                {
                    GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(payVoucherMaster.VoucherNumber, (int)(ExpenceType.UNPAIDEXPENSE), null, payVoucherMaster.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid), "GlCode", departmentid, payVoucherMaster.VendorCode, FMSConstant.PAYMENT_VOUCHER_PREFIX);
                    //_addOrUpdateHelper.Added(_context, GlCodeTrans, _UserInfo.UserID);
                    GlCodeTrans.CreatedBy = _UserInfo.UserID;
                    GlCodeTrans.CreatedOn = System.DateTime.Now;
                }
                else
                {
                    GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(payVoucherMaster.VoucherNumber, (int)payVoucherMaster.BranchLedgerCode, payVoucherMaster.PaymentVoucherVendorDetails.Sum(x => x.AmountPaid), null, "Cash/Bank", departmentid, payVoucherMaster.VendorCode, FMSConstant.PAYMENT_VOUCHER_PREFIX);
                }
                _context.Set<AccountTransaction>().Add(GlCodeTrans);
                _context.Entry(GlCodeTrans).State = EntityState.Added;

                ////update InvoiceDetail
                //var invoice = _context.Set<InvoiceDetail>();
                //var expenseVoucher = _context.Set<ExpenseVoucherMaster>();

                //foreach (var item in payVoucherMaster.PaymentVoucherVendorDetails)
                //{
                //    var _InvoiceNo = expenseVoucher.Where(x => x.VoucherCode == item.ExpenseVoucherCode).FirstOrDefault().InvoiceNo;
                //    if (_InvoiceNo != null)
                //    {
                //        var inv = invoice.Where(x => x.inv_Id == _InvoiceNo).FirstOrDefault();
                //        if (inv.inv_AmountPaid == null)
                //        {
                //            inv.inv_AmountPaid = 0;
                //        }

                //        decimal Amountaid = (decimal)inv.inv_AmountPaid + (decimal)item.AmountPaid;
                //        var paidDate = payVoucherMaster.VoucherDate;
                //        inv.inv_AmountPaid = (double)Amountaid;
                //        inv.inv_AmountPaidDate = paidDate;
                //        if (item.PayStatus == (int)PaymentStatus.Paid)
                //            inv.inv_Process = InvoicePaymentStatus.Paid;
                //        else if (item.PayStatus == (int)PaymentStatus.PatiallyPaid)
                //            inv.inv_Process = InvoicePaymentStatus.PartiallyPaid;
                //        _context.Entry(inv).State = EntityState.Modified;
                //    }
                //}

                //////////////// Invoice
                //if (payVoucherMaster.ModeOfPaymentCode != ModeOfPayment.nRTGS) {
                //    _addOrUpdateHelper.Added(_context, GlCodeTrans, _UserInfo.UserID);
                //}
                //_addOrUpdateHelper.Added(_context, payVoucherMaster, _UserInfo.UserID);
            }
        }
    }
}
