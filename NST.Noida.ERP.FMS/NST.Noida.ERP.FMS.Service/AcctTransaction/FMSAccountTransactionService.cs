using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service.AcctTransaction
{
    public class FMSAccountTransactionService : FMSService, IFMSAccountTransactionService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expenseVoucherDetailsVM"></param>
        /// <returns></returns>
        public AccountTransaction CreateAccountTransactionByExpenseVoucherDetail(string VNo, ExpenseVoucherDetailsVM expenseVoucherDetailsVM, bool IsDebit = false)
        {
            var accountTransaction = new AccountTransaction();
            accountTransaction.VNo = VNo;
            accountTransaction.VDate = expenseVoucherDetailsVM.CreatedDate;
            accountTransaction.CrCode = null;
            accountTransaction.CrRate = 0;
            accountTransaction.GlCode = 0;
            if (IsDebit)
            {
                accountTransaction.DrAmt = expenseVoucherDetailsVM.Amount;
                accountTransaction.LocalDrAmt = expenseVoucherDetailsVM.Amount;
            }
            else
            {
                accountTransaction.CrAmt = expenseVoucherDetailsVM.Amount;
                accountTransaction.LocalCrAmt = expenseVoucherDetailsVM.Amount;
            }
            accountTransaction.Narration = expenseVoucherDetailsVM.Description;
            accountTransaction.Remarks = expenseVoucherDetailsVM.Description;
            accountTransaction.Source = null;
            accountTransaction.SNO = 0;
            accountTransaction.CbCode = null;
            accountTransaction.CreatedById = null;
            accountTransaction.ReferenceId = null;
            accountTransaction.FYId = 1;
            accountTransaction.DueDate = null;
            accountTransaction.SlCode = null;
            accountTransaction.BranchId = 0;
            accountTransaction.VMiti = null;
            accountTransaction.AgentCode = null;
            accountTransaction.IsActive = null;
            accountTransaction.CreatedBy = null;
            accountTransaction.CreatedOn = null;
            accountTransaction.ModifiedBy = null;
            accountTransaction.ModifiedOn = null;

            return accountTransaction;
        }
    }
}
