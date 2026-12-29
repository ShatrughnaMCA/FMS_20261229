using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.AcctTransaction;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
//using NST.Noida.ERP.FMS.ViewModel;
using System.Linq;
using System.Data.Entity;
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common;

namespace NST.Noida.ERP.FMS.Repository
{
    public class ReceiptRepository : FMSRepository<ReceiptIncome>, IReceiptRepository
    {
        private IFMSAccountTransactionRepository _fMSAccountTransactionRepository;

        public ReceiptRepository(DbContext context) : base(context)
        {
            _fMSAccountTransactionRepository = new FMSAccountTransactionRepository(_context);
        }

        public void SaveReceiptMaster(ReceiptIncome addReceipt, int userId)
        {
            foreach (var item in addReceipt.ReceiptIncomeDetails)
            {
                _addOrUpdateHelper.Added(_context, item, userId);
            }
            _addOrUpdateHelper.Added(_context, addReceipt, userId);
        }

        public void AddReceiptAccountTransaction(ReceiptIncome addReceipt, int userId, LedgerCodeVM LedgerCodeVM)
        {
            decimal? CGST = 0;
            decimal? SGST = 0;
            decimal? TDS = 0;
            decimal? TotalPayableAmount = 0;
            int SlNo = 0;

            var BankTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo, LedgerCodeVM.BankBalance, null, addReceipt.ChallanAmount, "BankTrans", (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
            BankTrans.SNO = ++SlNo;
            BankTrans.FYId = addReceipt.FYCode;
            _addOrUpdateHelper.Added(_context, BankTrans, userId);
            foreach (var item in addReceipt.ReceiptIncomeDetails)
            {
                CGST += item.CGSTPayableAmount;
                SGST += item.SGSTPayableAmount;
                TotalPayableAmount += item.TaxableAmount + CGST + SGST + TDS;
                var receiptVoucherTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo,
                    (int)item.SubDepositHeadId, item.TaxableAmount, null, item.Description, (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                receiptVoucherTrans.SNO = ++SlNo;
                receiptVoucherTrans.FYId = addReceipt.FYCode;
                _addOrUpdateHelper.Added(_context, receiptVoucherTrans, userId);
            }
            if (CGST > 0)
            {
                var CGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo, LedgerCodeVM.CGSTPayable, CGST, null, "CGST", (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                CGSTTrans.SNO = ++SlNo;
                CGSTTrans.FYId = addReceipt.FYCode;
                _addOrUpdateHelper.Added(_context, CGSTTrans, userId);
            }

            if (SGST > 0)
            {
                var SGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo, LedgerCodeVM.SGSTPayable, SGST, null, "SGST", (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                SGSTTrans.SNO = ++SlNo;
                SGSTTrans.FYId = addReceipt.FYCode;
                _addOrUpdateHelper.Added(_context, SGSTTrans, userId);
            }
        }

        public void AddReceiptIncome(ReceiptIncome addReceipt, int userId, LedgerCodeVM LedgerCodeVM)
        {
            decimal? CGST = 0;
            decimal? SGST = 0;
            decimal? TDS = 0;
            decimal? TotalPayableAmount = 0;
            int SlNo = 0;

            var BankTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo, LedgerCodeVM.BankBalance, null, addReceipt.ChallanAmount, "BankTrans", (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
            BankTrans.SNO = ++SlNo;
            BankTrans.FYId = addReceipt.FYCode;
            _addOrUpdateHelper.Added(_context, BankTrans, userId);


            //var GlCodeTransCredit = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo,
            //    (int)(addReceipt.LedgerId), addReceipt.ChallanAmount, null, "GlCode");
            //GlCodeTransCredit.SNO = ++SlNo;
            //_addOrUpdateHelper.Added(_context, GlCodeTransCredit, userId);

            //var GlCodeTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo, (int)(addReceipt.LedgerId), null, addReceipt.ChallanAmount, "GlCode");
            //GlCodeTrans.SNO = ++SlNo;
            //_addOrUpdateHelper.Added(_context, GlCodeTrans, userId);

            foreach (var item in addReceipt.ReceiptIncomeDetails)
            {
                CGST += item.CGSTPayableAmount;
                SGST += item.SGSTPayableAmount;
                TotalPayableAmount += item.TaxableAmount + CGST + SGST + TDS;
                var receiptVoucherTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo,
                    (int)item.SubDepositHeadId, item.TaxableAmount, null, item.Description, (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                receiptVoucherTrans.SNO = ++SlNo;
                receiptVoucherTrans.FYId = addReceipt.FYCode;
                _addOrUpdateHelper.Added(_context, receiptVoucherTrans, userId);


                _addOrUpdateHelper.Added(_context, item, userId);
            }

            if (CGST > 0)
            {
                var CGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo, LedgerCodeVM.CGSTPayable, CGST, null, "CGST", (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                CGSTTrans.SNO = ++SlNo;
                CGSTTrans.FYId = addReceipt.FYCode;
                _addOrUpdateHelper.Added(_context, CGSTTrans, userId);
            }

            if (SGST > 0)
            {
                var SGSTTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo, LedgerCodeVM.SGSTPayable, SGST, null, "SGST", (int)addReceipt.DepartmentId, addReceipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                SGSTTrans.SNO = ++SlNo;
                SGSTTrans.FYId = addReceipt.FYCode;
                _addOrUpdateHelper.Added(_context, SGSTTrans, userId);
            }

            _addOrUpdateHelper.Added(_context, addReceipt, userId);
        }

        public void ReverseReceiptTransaction(string vNo, int userId)
        {
            if (vNo != null)
            {
                var accountTranactions = _fMSAccountTransactionRepository.GetAllAccountTransaction().Where(x => x.VNo == vNo).ToListAsync().Result;// GetAll<AccountTransaction, AccountTransaction>(x => x.VNo == vNo).ToList();
                if (accountTranactions.Count > 0)
                {
                    foreach (var item in accountTranactions)
                    {
                        decimal? temp = item.DrAmt;
                        item.DrAmt = item.CrAmt;
                        item.CrAmt = temp;
                        item.Remarks = item.Remarks + " rev";
                        _addOrUpdateHelper.Added(_context, item, userId);
                    }
                }
            }
            //foreach (var item in addReceipt.ReceiptIncomeDetails)
            //{
            //    SlNo++;
            //    CGST += item.CGSTPayableAmount;
            //    SGST += item.SGSTPayableAmount;
            //    TotalPayableAmount += item.TaxableAmount + CGST + SGST + TDS;
            //    var receiptVoucherTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(addReceipt.VoucherNo,
            //        (int)item.LedgerId, item.TaxableAmount, null, item.Description);
            //    receiptVoucherTrans.SNO = SlNo;
            //    _addOrUpdateHelper.Added(_context, receiptVoucherTrans, userId);


            //    _addOrUpdateHelper.Added(_context, item, userId);
            //}


        }

        public void AddDue(List<ReceiptDueDetail> addReceipt, int userId, string VoucherNo, int FYId, int departmentID, int partyID)
        {
            int SlNo = 0;

            foreach (var item in addReceipt)
            {

                var receiptVoucherTrans = _fMSAccountTransactionRepository.CreateAccountTransaction(VoucherNo,
                    (int)item.SubDepositHeadId, item.CreditAmount, item.DebitAmount, item.Description, departmentID, partyID, FMSConstant.RECEIPT_DUES_PREFIX);
                receiptVoucherTrans.SNO = ++SlNo;
                receiptVoucherTrans.FYId = FYId;
                _addOrUpdateHelper.Added(_context, receiptVoucherTrans, userId);


                //_addOrUpdateHelper.Added(_context, item, userId);
            }

            // _addOrUpdateHelper.Added(_context, addReceipt, userId);
        }

        public void AddReceiptHead(ReceiptIncomeDetail addReceiptHead)
        {
            _context.Entry(addReceiptHead).State = EntityState.Added;
        }

        #region Receipt Other

        public void CreateReceiptOther(ReceiptIncome receiptIncome)
        {
            _context.Entry(receiptIncome).State = EntityState.Modified;
        }
        #endregion

        #region Due

        public void AddReceiptDue(ReceiptDue addReceipt, int userId, LedgerCodeVM LedgerCodeVM, List<PaymentSchedule> paymentSchedule)
        {
            foreach (var item in addReceipt.ReceiptDueDetails)
            {
                _addOrUpdateHelper.Added(_context, item, userId);
            }
            if(paymentSchedule.Count>0)
            { 
                foreach( var x in paymentSchedule)
                { 
                    UpdateScheduleData(x, userId);
                }
            }
            _addOrUpdateHelper.Added(_context, addReceipt, userId);
        }

        public void UpdateScheduleData(PaymentSchedule schedule, int userId)
        {
            if (schedule.Schedule_UID != 0)
            { _addOrUpdateHelper.ModifiedLMS(_context, schedule); }

        }
        public void saveReceiptDue(ReceiptDue addReceipt, int userId)
        {

            if (addReceipt.ReceiptDueId != 0)
            { _addOrUpdateHelper.Modified(_context, addReceipt, userId); }
            //foreach (var item in addReceipt.ReceiptDueDetails)
            //{

            //    _addOrUpdateHelper.Added(_context, item, userId);
            //}
            //_addOrUpdateHelper.Added(_context, addReceipt, userId);
        }

        public int UpdateReceiptDueIfMismatchLMS(object[] parameters)
        {
            string spQuery = "[LMS].[sp_LMSScheduleReLoadIfMismatched] {0}";
            return _context.Database.ExecuteSqlCommand(spQuery, parameters);
        }

        public void SaveReceiptIncomeData(ReceiptIncome receipt, int userId)
        {
            int SlNo = 0;
            var _AccountTransaction = _fMSAccountTransactionRepository.CreateAccountTransaction(receipt.VoucherNo, receipt.BankId.Value, null, receipt.ChallanAmount, "BankTrans", (int)receipt.DepartmentId, receipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
            _AccountTransaction.SNO = ++SlNo;
            _AccountTransaction.FYId = receipt.FYCode;
            _addOrUpdateHelper.Added(_context, _AccountTransaction, userId);
            int count = 1;
            foreach (var item in receipt.ReceiptIncomeDetails)
            {
                item.IsActive = true;
                item.CGSTPayableAmount = 0;
                item.SGSTPayableAmount = 0;
                item.IGSTPayableAmount = 0;
                item.ItemSlno = count++;
                var _AcTransaction = _fMSAccountTransactionRepository.CreateAccountTransaction(receipt.VoucherNo,(int)item.SubDepositHeadId, item.TaxableAmount, null, item.Description, (int)receipt.DepartmentId, receipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                _AcTransaction.SNO = ++SlNo;
                _AcTransaction.FYId = receipt.FYCode;
                _addOrUpdateHelper.Added(_context, _AcTransaction, userId);

                _addOrUpdateHelper.Added(_context, item, userId);
            }
            _addOrUpdateHelper.Added(_context, receipt, userId);
        }

        public List<AccountTransaction> GetAccountTransactionList(ReceiptIncome receipt, int userId)
        {
            var _AcTransactionList = new List<AccountTransaction>();
            int SlNo = 0;
            var _AccountTransaction = _fMSAccountTransactionRepository.CreateAccountTransaction(receipt.VoucherNo, receipt.BankId.Value, null, receipt.ChallanAmount, "BankTrans", (int)receipt.DepartmentId, receipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
            _AccountTransaction.SNO = ++SlNo;
            _AccountTransaction.FYId = receipt.FYCode;
            _AcTransactionList.Add(_AccountTransaction);

            //_addOrUpdateHelper.Added(_context, _AccountTransaction, userId);
            int count = 1;
            foreach (var item in receipt.ReceiptIncomeDetails)
            {
                item.IsActive = true;
                item.CGSTPayableAmount = 0;
                item.SGSTPayableAmount = 0;
                item.IGSTPayableAmount = 0;
                item.ItemSlno = count++;
                var _AcTransaction = _fMSAccountTransactionRepository.CreateAccountTransaction(receipt.VoucherNo, (int)item.SubDepositHeadId, item.TaxableAmount, null, item.Description, (int)receipt.DepartmentId, receipt.LedgerId, FMSConstant.RECEIPT_INVOICE_PREFIX);
                _AcTransaction.SNO = ++SlNo;
                _AcTransaction.FYId = receipt.FYCode;

                _AcTransactionList.Add(_AcTransaction);
                //_addOrUpdateHelper.Added(_context, _AcTransaction, userId);

                //_addOrUpdateHelper.Added(_context, item, userId);
            }
            return _AcTransactionList;
        }


        #endregion
    }
}
