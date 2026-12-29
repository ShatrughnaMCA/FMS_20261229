using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;

namespace NST.Noida.ERP.FMS.API.Repository
{
    public class PaymentApiRepository : IPaymentApiRepository
    {
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public RTGSPaymentApiModel GetDemandDraftPartyPayment(RTGSPaymentApiModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                try
                {
                    RTGSPaymentApiModel _Payment = new RTGSPaymentApiModel();
                    var partypayment = (from pyv in dbcontext.PaymentVoucherVendorMasters
                                        join pat in dbcontext.PartyMasters on pyv.VendorCode equals pat.PartyId
                                        join bnk in dbcontext.BranchMasters on pyv.BranchCode equals model.BranchId
                                        where pyv.IsActive == true && pyv.ModeOfPaymentCode ==72 
                                        && bnk.Bank_BranchCode == model.BankCode && pyv.IsPaidByBank == null
                                        && (model.VoucherNo == null || pyv.VoucherNumber == model.VoucherNo)
                                        select new PartyPaymentApiModel
                                        {
                                            VoucherCode = pyv.VoucherCode,
                                            VoucherDate = pyv.VoucherDate,
                                            VoucherNo = pyv.VoucherNumber,
                                            FinancialYearCode = pyv.FinancialYearCode,
                                            PartyId = pyv.PartyId,
                                            PartyCode = pat.PartyCode,
                                            PartyName = pat.PartyName,
                                            BankName = pat.BankName,
                                            BranchAddress = pat.BranchName,
                                            IFSC = pat.IFSCode,
                                            AccountNo = pat.PartyAcno,
                                            Amount = dbcontext.PaymentVoucherVendorDetails.Where(x => x.VoucherCode == pyv.VoucherCode).Sum(s => s.AmountPaid)
                                        }).ToList();
                    if (partypayment != null && partypayment.Count > 0)
                    {
                        decimal? TotalAmount = 0;
                        foreach (var party in partypayment)
                        {
                            party.AmountInWords = Utility.ConvertNumberIntoWords((long)party.Amount);
                            TotalAmount = TotalAmount + party.Amount;
                        }

                        var _VoucherNo = partypayment[0].VoucherNo;
                        _Payment = (from cir in dbcontext.PaymentVoucherVendorMasters
                                    join brn in dbcontext.BranchMasters on cir.BranchCode equals brn.branchId
                                    where cir.VoucherNumber == _VoucherNo && brn.Bank_BranchCode == model.BankCode
                                    && cir.IsActive == true && cir.ModeOfPaymentCode == 72
                                    select new RTGSPaymentApiModel
                                    {
                                        Id = 0,
                                        PaymentModeId = cir.ModeOfPaymentCode,
                                        PaymentMode = "DD",
                                        FinancialYearCode = cir.FinancialYearCode,
                                        BranchId = cir.BranchCode,
                                        BranchAddress = brn.branchName,
                                        BankId = brn.bankId,
                                        BankName = brn.BankMaster.bankName,
                                        AccountNo = brn.accountNumber,
                                        IFSC = brn.IFSCcode,
                                        ChequeAmount = TotalAmount
                                    }).FirstOrDefault();
                        _Payment.ChequeAmount = TotalAmount;
                        _Payment.AmountInWords = Utility.ConvertNumberIntoWords((long)_Payment.ChequeAmount);
                        _Payment.PartyPaymentVoucherList = partypayment;
                    }
                    else
                    {
                        _log.Info("Payment Vouchers are not available");
                    }
                    
                    return _Payment;
                }
                catch (Exception e)
                {
                    _log.Info("Provider failed to get RTGS Payment info" + e.Message + Environment.NewLine + e.StackTrace);
                    model.Message = "Provider failed to get RTGS Payment info" + Environment.NewLine + e.Message;
                    return model;
                }
            }
        }

        public RTGSPaymentApiModel GetRTGSPartyPayment(RTGSPaymentApiModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                try
                {
                    var rtgs = (from cir in dbcontext.ChequeIssueRTGSDispatches
                                join brn in dbcontext.BranchMasters on cir.BranchId equals brn.branchId
                                where cir.LockID == model.LockId
                                select new RTGSPaymentApiModel
                                {
                                    Id = cir.ID,
                                    VoucherNo = cir.VoucherNumber,
                                    LockId = cir.LockID,
                                    ChequeAmount = cir.ChequeAmount,
                                    ChequeNo = cir.ChequeNumber,
                                    ChequeDate = cir.ChequeDate,
                                    PaymentModeId = cir.PayModeId,
                                    FinancialYearCode = cir.FinancialYearCode,
                                    BranchId = cir.BranchId,
                                    BranchAddress = brn.branchName,
                                    BankId = brn.bankId,
                                    BankName = brn.BankMaster.bankName,
                                    BankCode = brn.Bank_BranchCode,
                                    AccountNo = brn.accountNumber,
                                    IFSC = brn.IFSCcode,
                                    PaymentMode = "RTGS"
                                }).FirstOrDefault();
                    if (rtgs != null)
                    {
                        rtgs.AmountInWords = Utility.ConvertNumberIntoWords((long)rtgs.ChequeAmount);

                        var partypayment = (from pyv in dbcontext.PaymentVoucherVendorMasters
                                            join pat in dbcontext.PartyMasters on pyv.VendorCode equals pat.PartyId
                                            where pyv.LockID == rtgs.Id
                                            select new PartyPaymentApiModel
                                            {
                                                VoucherCode = pyv.VoucherCode,
                                                VoucherDate = pyv.VoucherDate,
                                                VoucherNo = pyv.VoucherNumber,
                                                RTGSId = pyv.LockID,
                                                FinancialYearCode = pyv.FinancialYearCode,
                                                PartyId = pyv.PartyId,
                                                PartyCode = pat.PartyCode,
                                                PartyName = pat.PartyName,
                                                BankName = pat.BankName,
                                                BranchAddress = pat.BranchName,
                                                IFSC = pat.IFSCode,
                                                AccountNo = pat.PartyAcno,
                                                Amount = dbcontext.PaymentVoucherVendorDetails.Where(x => x.VoucherCode == pyv.VoucherCode).Sum(s => s.AmountPaid)
                                            }).ToList();
                        if (partypayment != null)
                        {
                            foreach (var party in partypayment)
                            {
                                party.AmountInWords = Utility.ConvertNumberIntoWords((long)party.Amount);
                            }

                            rtgs.PartyPaymentVoucherList = partypayment;
                        }
                        else
                        {
                            _log.Info("Payment Vouchers are not available on LockId: " + model.LockId);
                        }
                    }
                    else
                    {
                        _log.Info("RTGS Payment Info is not available on LockId: " + model.LockId);
                    }
                    return rtgs;
                }
                catch(Exception e)
                {
                    _log.Info("Provider failed to get RTGS Payment info" + e.Message + Environment.NewLine + e.StackTrace);
                    return model;
                }
            }
        }

        public RTGSPaymentApiModel UpdatePartyPaymentUTRNo(RTGSPaymentApiModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                try
                {
                    if (model.PartyPaymentVoucherList != null && model.PartyPaymentVoucherList.Count > 0)
                    {
                        foreach (var pay in model.PartyPaymentVoucherList)
                        {
                            var _ExPayment = dbcontext.PaymentVoucherVendorMasters.Where(x => x.VoucherCode == pay.VoucherCode).FirstOrDefault();
                            var msg = string.IsNullOrEmpty(_ExPayment.Narration) ? pay.Message : (_ExPayment.Narration + ", " + pay.Message);
                            _ExPayment.UniqueTransactionNumber = pay.UTRNo;
                            _ExPayment.IsPaidByBank = true;
                            _ExPayment.Status = 1;
                            _ExPayment.BankClearanceDate = pay.PaymentDate == null ? DateTime.Now : pay.PaymentDate;
                            _ExPayment.Narration = msg + ", " + DateTime.Now.ToString();
                            dbcontext.SaveChanges();

                            pay.Message = "SUCCESS";

                            _log.Info("PyVoucherNo: " + pay.VoucherNo + ", UTR: " + pay.UTRNo + " updated successfully.");
                        }

                        model.Message = "SUCCESS";
                    }
                    else
                    {
                        model.Message = "FAILED";
                        _log.Info("RTGS Payment list are not available.");
                    }
                }
                catch(Exception e)
                {
                    model.Message = "FAILED";
                    _log.Error("UTR No updation failed: " + e.Message + Environment.NewLine + e.StackTrace);
                }
                
                return model;
            }
            
        }
    }
}
