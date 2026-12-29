using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;

namespace NST.Noida.ERP.FMS.API.Repository
{
    public class CommonApiRepository : ICommonApiRepository
    {
        public CommonApiRepository()
        {

        }

        public List<ApiBankViewModel> GetBankDropDownList(ApiBankViewModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var list = (from bk in dbcontext.BankMasters
                            join br in dbcontext.BranchMasters on bk.bankId equals br.bankId
                            where bk.IsActive == true && br.IsActive == true && br.IsChallanAccount==true
                            select new ApiBankViewModel
                            {
                                BankId = bk.bankId,
                                BankName = bk.bankName,
                                BankType = bk.BankType,
                                BankCode = br.Bank_BranchCode,
                                BranchCode = br.Bank_BranchCode,
                                BranchId = br.branchId,
                                BranchAddress = br.branchName,
                                Prefix = br.Prefix,
                                FixedAccountNo = br.FixedAccountNumber,
                                AccountNo = br.accountNumber,
                                IFSC = br.IFSCcode,
                                OnlineChallanText = br.OnlineChallanText,
                                OfflineChallanText = br.OfflineChallanText,
                                IsCreditAccount = br.IsCreditAccount,
                                IsDebitAccount = br.IsDebitAccount,
                                IsChallanAccount = br.IsChallanAccount,
                                IsAccountOffline = br.IsAccountOffline,
                                IsAccountOnline = br.IsAccountOnline
                            }).ToList();
                return list;
            }
        }

        public List<ApiReceiptHeadModel> GetReceiptHeadDropDownList(ApiReceiptHeadModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _ReceiptList = (from rm in dbcontext.ReceiptSubHeadMsts
                                    where rm.ReceiptRefId == model.ReceiptRefId && rm.IsActive == true
                                    select new ApiReceiptHeadModel
                                    {
                                        Id = rm.Id,
                                        ReceiptRefId = rm.ReceiptRefId,
                                        ReceiptHeadId = rm.ReceiptSubHeadId,
                                        ReceiptHead = rm.ReceiptSubHead,
                                        LedgerId = rm.LedgerId,
                                        IsGSTApplied = rm.IsGSTApplied,
                                        IsActive = rm.IsActive
                                    }).ToList();
                return _ReceiptList;
            }
        }

        public List<ApiReceiptMasterModel> GetReceiptMasterDropDownList(ApiReceiptMasterModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _ReceiptList = (from rm in dbcontext.ReceiptHeadMsts
                                    where rm.IsActive == true
                                    && (model.IsIndustrial == null || rm.IsIndustrial == rm.IsIndustrial) && (model.IsInstitutional == null || rm.IsInstitutional == rm.IsInstitutional)
                                    && (model.IsCommercial == null || rm.IsCommercial == rm.IsCommercial) && (model.IsResidential == null || rm.IsResidential == rm.IsResidential)
                                    && (model.IsHousing == null || rm.IsHousing == rm.IsHousing) && (model.IsGroupHousing == null || rm.IsGroupHousing == rm.IsGroupHousing) 
                                    && (model.IsGeneralAdmin == null || rm.IsGeneralAdmin == rm.IsGeneralAdmin) && (model.IsJal == null || rm.IsJal == rm.IsJal)
                                    && (model.IsSalaryAndBill == null || rm.IsSalaryAndBill == rm.IsSalaryAndBill) && (model.IsOther == null || rm.IsOther == rm.IsOther)
                                    select new ApiReceiptMasterModel
                                    {
                                        Id = rm.Id,
                                        ReceiptMasterId = rm.ReceiptId,
                                        ReceiptMaster = rm.ReceiptHead,
                                        AccountHeadRefId = rm.AccountHeadRefId,
                                        IsIndustrial = rm.IsIndustrial,
                                        IsInstitutional = rm.IsInstitutional,
                                        IsCommercial = rm.IsCommercial,
                                        IsResidential = rm.IsResidential,
                                        IsHousing = rm.IsHousing,
                                        IsGroupHousing = rm.IsGroupHousing,
                                        IsGeneralAdmin = rm.IsGeneralAdmin,
                                        IsSalaryAndBill = rm.IsSalaryAndBill,
                                        IsJal = rm.IsJal,
                                        IsOther = rm.IsOther,
                                        IsActive = rm.IsActive,
                                        Description = rm.Description
                                    }).ToList();
                return _ReceiptList;
            }
        }
    }
}
