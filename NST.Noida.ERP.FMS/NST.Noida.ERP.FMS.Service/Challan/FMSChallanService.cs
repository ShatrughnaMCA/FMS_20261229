using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.DepartmentPIMS;
using NST.Noida.ERP.FMS.ViewModel.LMSModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Objects.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;

namespace NST.Noida.ERP.FMS.Service.Challan
{
    public class FMSChallanService : FMSService, IFMSChallanService
    {
        private ICommonService _commonService;
        private IFMSSetupService _fmsSetupService;
        private List<int> DepartmentList = new List<int>();
        private List<int> DivisionList = new List<int>();
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSChallanService(ICommonService commonService, IFMSSetupService fMSSetupService)
        {
            _commonService = commonService;
            _fmsSetupService = fMSSetupService;

            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;

            if (HttpContext.Current != null)
            {
                if (HttpContext.Current.Session != null)
                {
                    if (HttpContext.Current.Session["CurrentUserDetail"] != null)
                    {
                        if (_LoginUser.UserID == 1613)
                        {
                            DivisionList = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Select(d => d.DivisionId).ToList();
                            DepartmentList = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().Select(d => d.DepartmentId).ToList();
                        }
                        else
                        {
                            DivisionList = _fMSUnitOfWork.DbEntityContext.Set<VUUserDepartmentDetail>().Where(d => d.UserRefId == _LoginUser.UserID).Select(d => d.DivisionId).ToList();
                            DepartmentList = _fMSUnitOfWork.DbEntityContext.Set<VUUserDepartmentDetail>().Where(d => d.UserRefId == _LoginUser.UserID).Select(d => d.DepartmentId.Value).ToList();
                        }
                    }
                }
            }
        }

        public DataSourceResult GetBankListForPayment(DataSourceRequest request, DropDownListVM model)
        {
            List<ChallanViewModel> tempdataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            var bankList = GetDataFMS<BankMaster>().Where(s => s.IsActive == true);
            IQueryable<DropDownListVM> bList = null;
            if (tempdataList != null && tempdataList.Count > 0)
            {
                var tempData = tempdataList[0];
                if (tempData.ReceiptSubHeadId == 257 && tempData.ChallanTypeId == 5)
                {
                    if (model.PayType == FMSConstant.CHALLAN_DD_CASH_FT)
                    {
                        bList = (from bank in bankList
                                 where bank.IsActive == true && bank.Is_Offline == true && bank.Is_NGT == true
                                 && (bank.BankType == FMSConstant.ACCOUNT_DEBIT || bank.BankType == FMSConstant.ACCOUNT_DR_CR)
                                 select new DropDownListVM
                                 {
                                     Text = bank.bankName,
                                     Id = bank.bankId
                                 });
                    }
                    else if (model.PayType == FMSConstant.CHALLAN_RTGS_NEFT_IMPS)
                    {
                        bList = (from bank in bankList
                                 where bank.IsActive == true && bank.Is_Online == true && bank.Is_NGT == true
                                 && (bank.BankType == FMSConstant.ACCOUNT_DEBIT || bank.BankType == FMSConstant.ACCOUNT_DR_CR)
                                 select new DropDownListVM
                                 {
                                     Text = bank.bankName,
                                     Id = bank.bankId
                                 });
                    }
                    else
                    {
                        bList = (from bank in bankList
                                 where bank.IsActive == true && bank.Is_NGT == true
                                 && (bank.BankType == FMSConstant.ACCOUNT_DEBIT || bank.BankType == FMSConstant.ACCOUNT_DR_CR)
                                 select new DropDownListVM
                                 {
                                     Text = bank.bankName,
                                     Id = bank.bankId
                                 });
                    }
                }
                else
                {
                    if (model.PayType == FMSConstant.CHALLAN_DD_CASH_FT)
                    {
                        bList = (from bank in bankList
                                 where bank.IsActive == true && bank.Is_Offline == true
                                 && (bank.BankType == FMSConstant.ACCOUNT_DEBIT || bank.BankType == FMSConstant.ACCOUNT_DR_CR)
                                 select new DropDownListVM
                                 {
                                     Text = bank.bankName,
                                     Id = bank.bankId
                                 });
                    }
                    else if (model.PayType == FMSConstant.CHALLAN_RTGS_NEFT_IMPS)
                    {
                        bList = (from bank in bankList
                                 where bank.IsActive == true && bank.Is_Online == true
                                 && (bank.BankType == FMSConstant.ACCOUNT_DEBIT || bank.BankType == FMSConstant.ACCOUNT_DR_CR)
                                 select new DropDownListVM
                                 {
                                     Text = bank.bankName,
                                     Id = bank.bankId
                                 });
                    }
                    else
                    {
                        bList = (from bank in bankList
                                 where bank.IsActive == true
                                 && (bank.BankType == FMSConstant.ACCOUNT_DEBIT || bank.BankType == FMSConstant.ACCOUNT_DR_CR)
                                 select new DropDownListVM
                                 {
                                     Text = bank.bankName,
                                     Id = bank.bankId
                                 });
                    }
                }
            }
            return bList?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBranchListOfBank(DataSourceRequest request, int? bankId)
        {
            var branchList = GetDataFMS<BranchMaster>().Where(s => s.IsActive == true && s.bankId == bankId);
            var list = (from branch in branchList
                        where branch.bankId == bankId && branch.IsActive == true && branch.branchId != 221
                        //&&(branch.BranchType == BankType.Debit || branch.BranchType == BankType.Both)
                        select new DropDownListVM
                        {
                            Text = branch.branchName,// + " - " + branch.accountNumber,
                            Id = branch.branchId
                        });
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetMasterSearchParameter(DataSourceRequest request, ChallanViewModel model)
        {
            if (model.ActionType == "Sector")
            {
                IQueryable<DropDownListVM> list = null;
                if (model.ChallanTypeId == 1)
                {
                    list = (from prop in _pIMSUnitOfWork.DbEntityContext.Set<SchemePropTran>()
                            join sec in _pIMSUnitOfWork.DbEntityContext.Set<SectorMst>() on prop.sectorId equals sec.sectorId
                            where prop.IsActive == true
                            select new DropDownListVM
                            {
                                Id = sec.sectorId,
                                Text = sec.sectorName
                            }).Distinct();
                }
                else
                {

                    list = (from sec in _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>()
                            where sec.IsActive == true && (model.Sector_Id == null || sec.SectorId == model.Sector_Id)
                            select new DropDownListVM
                            {
                                Id = sec.SectorId,
                                Text = sec.SectorName
                            }).Distinct();
                }
                return list.ToDataSourceResult(request);
            }
            else if (model.ActionType == "Block")
            {
                IQueryable<DropDownListVM> list = null;
                if (model.ChallanTypeId == 1)
                {
                    list = (from block in _pIMSUnitOfWork.DbEntityContext.Set<SchemePropTran>()
                            join bloc in _pIMSUnitOfWork.DbEntityContext.Set<BlockMst>() on block.blockId equals bloc.blockId
                            where block.IsActive == true
                            && (model.Sector_Id == null || block.sectorId == model.Sector_Id)
                            select new DropDownListVM
                            {
                                Id = block.blockId == null ? 0 : bloc.blockId,
                                Text = bloc.blockName
                            }).Distinct();
                }
                else if (model.ChallanTypeId == 3)
                {
                    list = (from prop in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyMaster>()
                            join blok in _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>() on prop.BlockId equals blok.BlockId
                            where (model.Sector_Id == null || prop.SectorId == model.Sector_Id) && (model.Block_Id == null || blok.BlockId == model.Block_Id)
                            select new DropDownListVM
                            {
                                Id = blok.BlockId,
                                Text = blok.BlockName
                            }).Distinct();
                }
                else
                {
                    list = (from block in _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>()
                            where (model.Block_Id == null || block.BlockId == model.Block_Id)
                            && block.IsActive == true
                            select new DropDownListVM
                            {
                                Id = block.BlockId,
                                Text = block.BlockName
                            }).Distinct();
                }
                return list.ToDataSourceResult(request);
            }
            else if (model.ActionType == "Plot")
            {
                IQueryable<DropDownListVM> list = null;
                if (model.ChallanTypeId == 1)
                {
                    list = (from property in _pIMSUnitOfWork.DbEntityContext.Set<SchemePropTran>()
                            where property.IsActive == true
                            && (model.Sector_Id == null || property.sectorId == model.Sector_Id)
                            && (model.Block_Id == null || property.blockId == model.Block_Id)
                            select new DropDownListVM
                            {
                                Id = 0,
                                Text = property.propertyNo,
                                Value = property.propertyNo
                            });
                }
                else
                {
                    list = (from prop in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyMaster>()
                            where (model.Sector_Id == null || prop.SectorId == model.Sector_Id)
                            && (model.Block_Id == null || prop.BlockId == model.Block_Id)
                            select new DropDownListVM
                            {
                                Id = 0,
                                Text = prop.PlotNo,
                                Value = prop.PlotNo
                            });
                }
                return list.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
        }

        public DataSourceResult GetReceiptHeadList(DataSourceRequest request)
        {
            var list = (from receipt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                        where receipt.IsActive == true
                        select new DropDownListVM
                        {
                            Text = receipt.ReceiptHead,
                            Id = receipt.ReceiptId.Value
                        });
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptSubHeadList(DataSourceRequest request, int? id)
        {
            var list = (from receipt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>()
                        where receipt.IsActive == true && (id == null || receipt.ReceiptRefId == id)
                        select new DropDownListVM
                        {
                            Text = receipt.ReceiptSubHead,
                            Id = receipt.ReceiptSubHeadId.Value
                        });
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetRIdList(DataSourceRequest request)
        {
            var allottmentMaster = GetData<AllotmentMaster>().Where(x => x.isActive == 1);
            var ridList = (from alotment in allottmentMaster
                           select new DropDownListVM
                           {
                               Id = alotment.rid,
                               Text = alotment.rid.ToString()
                           });
            return ridList.ToDataSourceResult(request);
        }

        public DataSourceResult GetTempChallanCharges(DataSourceRequest request, ChallanViewModel model)
        {
            if (model.ChallanTypeId == 1)
            {
                //var dues = GetPropertyDuesById(model);
            }

            if (model.ChallanTypeId == 2)
            {
                var dues = GetJalDuesByConsumerNo(model);
            }

            if (model.ChallanTypeId == 3)
            {
                //var dues = GetGAPropertyDuesById(model);
            }

            List<ChallanViewModel> tempdata = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            if (tempdata != null && tempdata.Count > 0)
            {
                if (model.ChallanTypeId == 4)
                {
                    if (tempdata.FirstOrDefault().FilterType == "Employee")
                    {
                        for (int id = 0; id < tempdata.Count; id++) tempdata[id].Id = id;
                    }
                    else
                    {
                        HttpContext.Current.Session["TempChallanModel"] = null;
                        tempdata = null;
                    }
                }
                else
                {
                    if (tempdata.FirstOrDefault().ChallanTypeId == model.ChallanTypeId && tempdata.FirstOrDefault().Rid == model.Rid)
                    {
                        for (int id = 0; id < tempdata.Count; id++) tempdata[id].Id = id;
                    }
                    else
                    {
                        HttpContext.Current.Session["TempChallanModel"] = null;
                        tempdata = null;
                    }
                }
            }

            return tempdata != null ? tempdata.ToDataSourceResult(request) : new List<ChallanViewModel>().ToDataSourceResult(request);
        }

        private ChallanViewModel GetJalDuesByConsumerNo(ChallanViewModel model)
        {
            if (model.IsJalDuesPaid == false && model.IsDuesExist == true)
            {
                List<ChallanViewModel> DuesList = new List<ChallanViewModel>();
                if (model.IsDuesExist == true)
                {
                    DuesList.Add(new ChallanViewModel { Id = 2001, Rid = model.Rid, ReceiptHeadId = 10, ReceiptHead = "WATER CHARGES", ReceiptSubHeadId = 37, ReceiptSubHead = "WATER CHARGES", HeadAmount = model.WaterCharges, Amount = model.WaterCharges, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    DuesList.Add(new ChallanViewModel { Id = 2002, Rid = model.Rid, ReceiptHeadId = 10, ReceiptHead = "WATER CHARGES", ReceiptSubHeadId = 85, ReceiptSubHead = "ARREAR CHARGES", HeadAmount = model.ArrearCharges, Amount = model.ArrearCharges, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    DuesList.Add(new ChallanViewModel { Id = 2003, Rid = model.Rid, ReceiptHeadId = 10, ReceiptHead = "WATER CHARGES", ReceiptSubHeadId = 49, ReceiptSubHead = "INTEREST ON ARREAR", HeadAmount = model.ArrearInterest, Amount = model.ArrearInterest, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    DuesList.Add(new ChallanViewModel { Id = 2004, Rid = model.Rid, ReceiptHeadId = 10, ReceiptHead = "WATER CHARGES", ReceiptSubHeadId = 43, ReceiptSubHead = "CESS TAX", HeadAmount = model.CessTax, Amount = model.CessTax, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });

                    //if (model.IsAllotteeGST == false)
                    //{
                    //    decimal gst = decimal.Ceiling(decimal.Multiply(model.WaterCharges.Value, (decimal)0.09));
                    //    model.LrCGSTAmount = (model.WaterCharges == 0 || model.WaterCharges == null) ? 0 : gst;
                    //    model.LrSGSTAmount = (model.WaterCharges == 0 || model.WaterCharges == null) ? 0 : gst;
                    //    DuesList.Add(new ChallanViewModel { Id = 3003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON WATER CHARGES", ReceiptSubHeadId = 601, ReceiptSubHead = "WATER CHARGE CGST", HeadAmount = model.LrCGSTAmount, Amount = model.LrCGSTAmount, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    //    DuesList.Add(new ChallanViewModel { Id = 3004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON WATER CHARGES", ReceiptSubHeadId = 602, ReceiptSubHead = "WATER CHARGE SGST", HeadAmount = model.LrSGSTAmount, Amount = model.LrSGSTAmount, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    //}
                    //else
                    //{
                    //    model.LrCGSTAmount = 0;
                    //    model.LrSGSTAmount = 0;
                    //}
                }

                if (HttpContext.Current.Session["TempChallanModel"] != null)
                {
                    List<ChallanViewModel> sesnlist = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                    if (sesnlist.Count > 0)
                    {
                        if (sesnlist.FirstOrDefault().Rid != model.Rid)
                        {
                            sesnlist = null;
                            HttpContext.Current.Session["TempChallanModel"] = null;
                            HttpContext.Current.Session["TempChallanModel"] = DuesList.Count == 0 ? null : DuesList;
                        }
                        else
                        {
                            if (model.IsAllotteeGST == true)
                            {
                                var tpcgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 601).FirstOrDefault();
                                if (tpcgst != null) sesnlist.Remove(tpcgst);
                                var tpsgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 602).FirstOrDefault();
                                if (tpsgst != null) sesnlist.Remove(tpsgst);

                                for (int id = 0; id < sesnlist.Count; id++) sesnlist[id].Id = id;
                            }
                            else
                            {
                                //var LRGST = new List<ChallanViewModel>();
                                //var lrgst = sesnlist.Where(c => c.ReceiptHeadId == 10 && c.ReceiptSubHeadId == 43).FirstOrDefault();
                                //if (lrgst != null)
                                //{
                                //    var jgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 601).FirstOrDefault();
                                //    if(jgst == null)
                                //    {
                                //        LRGST.Add(new ChallanViewModel { Id = 3003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON RENT", ReceiptSubHeadId = 601, ReceiptSubHead = "RENT CGST", HeadAmount = model.LrCGSTAmount, Amount = model.LrCGSTAmount, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                //        LRGST.Add(new ChallanViewModel { Id = 3004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON RENT", ReceiptSubHeadId = 602, ReceiptSubHead = "RENT SGST", HeadAmount = model.LrSGSTAmount, Amount = model.LrSGSTAmount, IsJalDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                //        var leaseInt = sesnlist.Where(c => c.ReceiptHeadId == 10 && c.ReceiptSubHeadId == 43).FirstOrDefault();
                                //        sesnlist.InsertRange(++leaseInt.Id, LRGST);
                                //        for (int id = 0; id < sesnlist.Count; id++) sesnlist[id].Id = id;
                                //    }
                                //}
                            }
                        }
                    }
                }
                else
                {
                    HttpContext.Current.Session["TempChallanModel"] = DuesList.Count == 0 ? null : DuesList;
                }
            }

            return model;
        }

        private ChallanViewModel GetGAPropertyDuesById(ChallanViewModel model)
        {
            //exec [LMS].[sp_GetCalculatedSchduleDataByAllocationID] 10000206,startDate=null,endDate=null
            //object[] parameters = new object[] { 10000116 };

            //List<ChallanViewModel> tempdata = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            //string spQuery = "[LMS].[sp_GetCalculatedSchduleDataByAllocationID]{0}";
            ////return mapper.Map<List<PaymentScheduleVM>>(_fMSUnitOfWork.usp_GetCalculatedSchduleDataByAllocationID_ResultRepository.ExecuteQuery(spQuery, parameters));
            //var list =  mapper.Map<List<PaymentScheduleVM>>(_fMSUnitOfWork.usp_GetCalculatedSchduleDataByAllocationID_ResultRepository.ExecuteQuery(spQuery, parameters));
            //var challanRepo = new ChallanRepository();
            //model = challanRepo.GetDuesForGAChallan(10001357);

            //var dues = GetDuesDetailForGAChallanById(new ChallanViewModel() {Rid= 10001357, ChallanTypeId=3 });
            var dues = GetDuesDetailForGAChallanById(model);

            return model;
        }

        private ChallanViewModel GetDuesDetailForGAChallanById(ChallanViewModel model)
        {
            var allottee = _fMSUnitOfWork.PropertyAllocationRepository.GetAll(x => x.Allocation_UID == model.Rid).FirstOrDefault();
            var propPayment = _fMSUnitOfWork.PropPaymentRepository.GetAll(x => x.AllocationUID == model.Rid).FirstOrDefault();
            if (propPayment != null)
            {
                //var schedule = GetAllottedPropertyDetails(AllocationNumber, propPayment.PropPayUID, Checking, dtFrom, dtTo);
                model.TypeId = 0;
                var schedule = GetAllottedPropertyDetails(model.Rid.Value, propPayment.PropPayUID, model.TypeId.Value, model.StartDate, model.EndDate);
                if (schedule != null && schedule.Count > 0)
                {
                    decimal? rentalDues = schedule.Sum(x => x.AmountDue);
                    var duesdata = schedule.OrderByDescending(x => x.PaymentDueDate).FirstOrDefault();
                    //model.RentalAmount = duesdata.Balance;
                    model.RentalAmount = rentalDues <= 0 ? 0 : decimal.Ceiling(rentalDues.Value);
                    model.PenalInterestAmount = decimal.Ceiling(duesdata.FeesAndPenalty.Value);
                    model.IsDuesExist = true;

                    if (model.IsAllotteeGST == false)
                    {
                        decimal gst = decimal.Ceiling(decimal.Multiply(model.RentalAmount.Value, (decimal)0.09));
                        model.LrCGSTAmount = (model.RentalAmount == 0 || model.RentalAmount == null) ? 0 : gst;
                        model.LrSGSTAmount = (model.RentalAmount == 0 || model.RentalAmount == null) ? 0 : gst;
                    }
                    else
                    {
                        model.LrCGSTAmount = 0;
                        model.LrSGSTAmount = 0;
                    }

                    List<ChallanViewModel> DuesList = new List<ChallanViewModel>();
                    if (model.IsDuesExist == true)
                    {
                        DuesList.Add(new ChallanViewModel { Id = 3001, Rid = model.Rid, ReceiptHeadId = 14, ReceiptHead = "RENT", ReceiptSubHeadId = 82, ReceiptSubHead = "RENTING CHARGES", HeadAmount = model.RentalAmount, Amount = model.RentalAmount, IsRentDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                        DuesList.Add(new ChallanViewModel { Id = 3002, Rid = model.Rid, ReceiptHeadId = 22, ReceiptHead = "PENALTY", ReceiptSubHeadId = 6, ReceiptSubHead = "PENALTY ON RENT", HeadAmount = model.PenalInterestAmount, Amount = model.PenalInterestAmount, IsRentDuesPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                        if (model.IsAllotteeGST == false)
                        {
                            DuesList.Add(new ChallanViewModel { Id = 3003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON RENT", ReceiptSubHeadId = 501, ReceiptSubHead = "RENT CGST", HeadAmount = model.LrCGSTAmount, Amount = model.LrCGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                            DuesList.Add(new ChallanViewModel { Id = 3004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON RENT", ReceiptSubHeadId = 502, ReceiptSubHead = "RENT SGST", HeadAmount = model.LrSGSTAmount, Amount = model.LrSGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                        }
                    }

                    if (HttpContext.Current.Session["TempChallanModel"] != null)
                    {
                        List<ChallanViewModel> sesnlist = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                        if (sesnlist.Count > 0)
                        {
                            if (sesnlist.FirstOrDefault().Rid != model.Rid)
                            {
                                sesnlist = null;
                                HttpContext.Current.Session["TempChallanModel"] = null;
                                HttpContext.Current.Session["TempChallanModel"] = DuesList.Count == 0 ? null : DuesList;
                            }
                            else
                            {
                                if (model.IsAllotteeGST == true)
                                {
                                    var tpcgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 501).FirstOrDefault();
                                    if (tpcgst != null) sesnlist.Remove(tpcgst);
                                    var tpsgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 502).FirstOrDefault();
                                    if (tpsgst != null) sesnlist.Remove(tpsgst);

                                    for (int id = 0; id < sesnlist.Count; id++) sesnlist[id].Id = id;
                                }
                                else
                                {
                                    var LRGST = new List<ChallanViewModel>();
                                    var lrgst = sesnlist.Where(c => c.ReceiptHeadId == 14 && c.ReceiptSubHeadId == 82).FirstOrDefault();
                                    if (lrgst != null)
                                    {
                                        LRGST.Add(new ChallanViewModel { Id = 3003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON RENT", ReceiptSubHeadId = 501, ReceiptSubHead = "RENT CGST", HeadAmount = model.LrCGSTAmount, Amount = model.LrCGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                        LRGST.Add(new ChallanViewModel { Id = 3004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON RENT", ReceiptSubHeadId = 502, ReceiptSubHead = "RENT SGST", HeadAmount = model.LrSGSTAmount, Amount = model.LrSGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                        var leaseInt = sesnlist.Where(c => c.ReceiptHeadId == 22 && c.ReceiptSubHeadId == 6).FirstOrDefault();
                                        var gsts = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 501).FirstOrDefault();
                                        if (gsts == null) sesnlist.InsertRange(++leaseInt.Id, LRGST);
                                        for (int id = 0; id < sesnlist.Count; id++) sesnlist[id].Id = id;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        HttpContext.Current.Session["TempChallanModel"] = DuesList.Count == 0 ? null : DuesList;
                    }
                }
            }
            return model;
        }

        private List<PaymentScheduleVM> GetAllottedPropertyDetails(int allocationId, int PropPayUID, int Checking, DateTime? dtFfrom, DateTime? dtTo)
        {
            var paymentScheduleVM = new List<PaymentScheduleVM>();
            //var _allocationDetails = GetPropertyAllocationByAllocationId(allocationId);
            var _allocationDetails = _fMSUnitOfWork.PropertyAllocationRepository.GetAll(x => x.Allocation_UID == allocationId).FirstOrDefault();
            if (_allocationDetails != null)
            {
                int status = (int)_allocationDetails.Status;
                if (status == FMSConstant.ALLOTMENT_ALLOTTED_ID)
                {
                    paymentScheduleVM = GetPropertyPaymentScheduleByAllocationId(PropPayUID, Checking, dtFfrom, dtTo).Where(x => x.HistoricalData == true).ToList();

                    paymentScheduleVM = CalculateAmount(paymentScheduleVM, allocationId);

                }
            }
            return paymentScheduleVM;
        }

        private List<PaymentScheduleVM> GetPropertyPaymentScheduleByAllocationId(int paymentId, int Checking, DateTime? dtFfrom, DateTime? dtTo)
        {
            var PaymentSchedulelst = new List<PaymentScheduleVM>();
            var allProperty = new List<PaymentScheduleVM>();
            if (Checking == 0)
            {
                allProperty = GetPropertyPaymentScheduleByAllocationIdResult(paymentId);
            }
            else
            {
                allProperty = GetPropertyPaymentScheduleByAllocationIdResult(paymentId).Where(x => x.PaymentDueDate >= (DateTime)dtFfrom && x.PaymentDueDate <= (DateTime)dtTo).ToList();

            }

            var RecentPaymentToScheduleUID = allProperty.Where(x => x.LastPaymentMade == true).Select(x => x.Schedule_UID).FirstOrDefault();
            int? schedule_UID = 0;
            decimal? balance_Amt = 0;
            decimal? feesAndPenalty = 0;
            decimal? TotalFeesAndPenalty = 0;
            decimal? penaltyUsedForBalance = 0;
            decimal? penal_Interest = 0;
            bool goInside = true;   //specially made to traverse the below if condition just once
            int i = 0;

            for (int j = 0; j < allProperty.Count(); j++)
            {
                if (allProperty[j].HistoricalData == false && goInside == true)
                {
                    balance_Amt = 0;
                    penal_Interest = 0;
                    TotalFeesAndPenalty = 0;
                    penaltyUsedForBalance = 0;
                    goInside = false;

                }
                PaymentScheduleVM propertySchedule = new PaymentScheduleVM();
                if (schedule_UID == allProperty[j].Schedule_UID)
                {
                    PaymentSchedulelst[i - 1].IsDisplay = 0;
                    propertySchedule.IsDisplay = 1;
                    schedule_UID = allProperty[j].Schedule_UID;
                }
                else
                {
                    propertySchedule.IsDisplay = 1;
                    schedule_UID = allProperty[j].Schedule_UID;
                }
                if (allProperty[j].AmountPaid == null)
                    allProperty[j].AmountPaid = 0;
                if (allProperty[j].PenalInterest == null)
                    allProperty[j].PenalInterest = 0;
                if (allProperty[j].FeesAndPenalty == null)
                    allProperty[j].FeesAndPenalty = 0;
                balance_Amt = balance_Amt + allProperty[j].AmountPaid;
                penal_Interest = penal_Interest + allProperty[j].PenalInterest;
                propertySchedule.Schedule_UID = allProperty[j].Schedule_UID;
                propertySchedule.PropPayUID = allProperty[j].PropPayUID;
                propertySchedule.PaymentDueDate = allProperty[j].PaymentDueDate;
                propertySchedule.PenalInterest = allProperty[j].PenalInterest;

                propertySchedule.Description = allProperty[j].Description;


                propertySchedule.MonthlyRemaining = allProperty[j].MonthlyRemaining;
                propertySchedule.LastPaymentDate = allProperty[j].LastPaymentDate;
                propertySchedule.IsPostedInFMS = allProperty[j].IsPostedInFMS;


                if (allProperty[j].AmountPaid != 0)
                {
                    if (j > 0 && allProperty[j].Schedule_UID == allProperty[j - 1].Schedule_UID)
                    {
                        propertySchedule.AmountDue = allProperty[j - 1].AmountDue + allProperty[j - 1].FeesAndPenalty + allProperty[j - 1].PenalInterest - allProperty[j - 1].AmountPaid;
                    }
                    else
                    {
                        propertySchedule.AmountDue = allProperty[j].AmountDue;
                    }
                }
                else
                    propertySchedule.AmountDue = allProperty[j].AmountDue;

                if (propertySchedule.AmountDue < 0)
                    propertySchedule.AmountDue = 0;

                //ChallanID = ps.ChallanID,
                if (allProperty[j].RentAmount == null)
                    allProperty[j].RentAmount = 0;
                if (allProperty[j].TDSAmount == null)
                    allProperty[j].TDSAmount = 0;
                propertySchedule.RentAmount = allProperty[j].RentAmount;
                propertySchedule.TDSAmount = allProperty[j].TDSAmount;
                propertySchedule.AmountPaid = allProperty[j].AmountPaid;

                if (j == 0)
                    propertySchedule.FeesAndPenalty = feesAndPenalty;
                else if (j > 0 && allProperty[j].Schedule_UID != allProperty[j - 1].Schedule_UID)
                    if (allProperty[j].FeesAndPenalty > 0 && feesAndPenalty != 0)
                        propertySchedule.FeesAndPenalty = feesAndPenalty;
                    else
                        propertySchedule.FeesAndPenalty = allProperty[j].FeesAndPenalty;
                else
                    propertySchedule.FeesAndPenalty = 0;

                if (allProperty[j].Status != 2)
                    TotalFeesAndPenalty += propertySchedule.FeesAndPenalty;

                penaltyUsedForBalance += propertySchedule.FeesAndPenalty;

                if (allProperty[j].Schedule_UID < RecentPaymentToScheduleUID && propertySchedule.IsDisplay == 1 && allProperty[j].Status != 2 && allProperty[j].HistoricalData == false)
                {
                    propertySchedule.Balance = 0;
                    propertySchedule.Status = 2;
                }
                else
                {
                    propertySchedule.Status = allProperty[j].Status;
                    if (allProperty[j].Status == 2 && allProperty[j].AmountPaid == 0 && j != 0)
                        propertySchedule.Balance = 0;
                    else
                    {
                        if (j == 0)
                            propertySchedule.Balance = (allProperty[j].Balance + propertySchedule.FeesAndPenalty + penal_Interest) - balance_Amt;
                        else if (j > 0 && (allProperty[j].Schedule_UID == allProperty[j - 1].Schedule_UID))
                            propertySchedule.Balance = PaymentSchedulelst[j - 1].Balance - propertySchedule.AmountPaid;
                        else
                            propertySchedule.Balance = (allProperty[j].Balance + penaltyUsedForBalance + penal_Interest) - balance_Amt;
                    }
                }

                propertySchedule.Challan = allProperty[j].Challan;
                propertySchedule.ChallanID = allProperty[j].ChallanID;
                propertySchedule.PaymentDate = allProperty[j].PaymentDate;
                propertySchedule.PaymentState = allProperty[j].PaymentState;
                propertySchedule.AdjustFromAdvance = allProperty[j].AdjustFromAdvance;
                propertySchedule.HistoricalData = allProperty[j].HistoricalData;
                propertySchedule.UID = i + 1;
                if (propertySchedule.Balance == 0)
                {
                    propertySchedule.Status = 2;
                }
                i = i + 1;
                PaymentSchedulelst.Add(propertySchedule);
                feesAndPenalty = 0;
            }

            return PaymentSchedulelst;
        }

        private List<PaymentScheduleVM> CalculateAmount(List<PaymentScheduleVM> PaymentSchedulelstlst, int allocationId)
        {
            dynamic maxRentDate = null;
            dynamic indexWhenBalance0 = null;
            var getData = _fMSUnitOfWork.AllocationPropertyRentRepository.GetAll().Where(z => z.AllocationID == allocationId).ToList();
            foreach (var x in getData)
            {
                if (x.EndDate > maxRentDate)
                    maxRentDate = x.EndDate;
            }

            var lstPaymentSchedule = PaymentSchedulelstlst;

            List<AllocationPenaltyVM> penaltyData = mapper.Map<List<AllocationPenaltyVM>>(_fMSUnitOfWork.AllocationPenaltyRepository.GetAll().Where(p => p.AllocationID == allocationId));

            //var penaltyData = GetPenaltyDataByAllocationID(allocationId);


            decimal TotalBalanceRemaining = 0;
            decimal TotalFees = 0;
            decimal PenalFees = 0;
            decimal TotalPenalInterest = 0;
            decimal FeeAmountAtTheEnd = 0;
            decimal totalPenalty = 0;
            bool? _IsEntryAllowed = true;
            var i = 0;
            decimal feesAndPenaltyDemand = 0; decimal PenalInterestDemand = 0; // new
            int index = 0;

            foreach (var lst in lstPaymentSchedule)
            {
                if (lst.PaymentDueDate > maxRentDate) { }
                else
                {
                    lst.AmountPaid = lst.RentAmount + lst.TDSAmount;
                    if (_IsEntryAllowed == true)
                    {
                    }
                    else if (lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID)
                        lst.Balance = (lst.AmountDue + lstPaymentSchedule[index - 1].Balance + lstPaymentSchedule[index - 1].PenalInterest - lst.AmountPaid);
                    else
                        lst.Balance = lstPaymentSchedule[index - 1].Balance + lstPaymentSchedule[index - 1].PenalInterest - lst.AmountPaid;
                    decimal feesAndPenalty = 0;
                    decimal penalInterest = 0;

                    if (lst.Balance > 0 || (lst.PaymentDate > lst.PaymentDueDate && lst.Balance > 0) || lst.PaymentState == 0 || lst.PaymentState == null)
                    {
                        foreach (var plist in penaltyData)
                        {
                            if (plist.StartDate <= lst.PaymentDueDate && lst.PaymentDueDate <= plist.EndDate)
                            {
                                var FromDate = DateTime.Now;
                                var ToDate = DateTime.Now;
                                if (lst.PaymentDate != null)
                                {
                                    if (lst.PaymentDate > lst.PaymentDueDate)
                                    {
                                        ToDate = (DateTime)lst.PaymentDate;
                                    }
                                    else
                                    {
                                        ToDate = (DateTime)lst.PaymentDueDate;
                                    }
                                }
                                else
                                {
                                    ToDate = (DateTime)lst.PaymentDueDate;
                                }
                                if (_IsEntryAllowed == true)
                                {
                                    FromDate = (DateTime)lst.PaymentDueDate;
                                }
                                else
                                {
                                    if (lstPaymentSchedule[index - 1].PaymentDate != null)
                                        FromDate = (DateTime)lstPaymentSchedule[index - 1].PaymentDate;
                                    else
                                        FromDate = (DateTime)lstPaymentSchedule[index - 1].PaymentDueDate;
                                }

                                //  var dateDiff = ToDate - FromDate;
                                TimeSpan dateDiff = ToDate - FromDate;


                                // var days = Math.Ceiling(dateDiff / 1000 / 60 / 60 / 24);
                                var days = Math.Abs(dateDiff.Days);


                                var month = 0;
                                var year = 0;
                                if (_IsEntryAllowed == true)
                                {
                                    month = lst.PaymentDueDate.Month;
                                    year = lst.PaymentDueDate.Year;
                                }
                                else
                                {
                                    month = lst.PaymentDueDate.Month;
                                    year = lst.PaymentDueDate.Year;
                                    //month = lstPaymentSchedule[index - 1].PaymentDueDate.Month - 1;
                                    //year = lstPaymentSchedule[index - 1].PaymentDueDate.Year;
                                }
                                //var noOfDays = new Date(year, month + 1, 0).getDate();
                                //var noOfDays = new DateTime(year, month + 1, 0);
                                decimal noOfDays = 0;
                                if (month == 12)
                                { noOfDays = System.DateTime.DaysInMonth(year, month + 0); }
                                else
                                { noOfDays = System.DateTime.DaysInMonth(year, month + 1); }

                                decimal fixedOrAreaPenalty = days / noOfDays;// days / noOfDays;

                                if (_IsEntryAllowed == true) { fixedOrAreaPenalty = 0; }
                                //if (feesAndPenalty > 1) { feesAndPenalty = 1; }

                                var yearsPenalty = Math.Round((decimal)days / 365, 2);

                                if (plist.PenaltyType == 44)
                                    feesAndPenalty = (decimal)plist.PenaltyValue * (decimal)fixedOrAreaPenalty;
                                else if (plist.PenaltyType == 45)
                                    feesAndPenalty = (decimal)plist.TotalArea * (decimal)plist.PenaltyValue * (decimal)fixedOrAreaPenalty;
                                else if (plist.PenaltyType == 46)
                                {
                                    //var valueBalance = 0;
                                    decimal? Balance = 0;
                                    if (_IsEntryAllowed == true)
                                    {
                                        Balance = 0;
                                    }
                                    else
                                    {
                                        Balance = lstPaymentSchedule[index - 1].Balance;

                                    }
                                    //feesAndPenalty = (int)((Balance * plist.PenaltyValue) / 100) * yearsPenalty;
                                    feesAndPenalty = (decimal)((Balance * plist.PenaltyValue) / 100) * yearsPenalty;
                                }
                                //  return ;
                            }
                        }
                        if (lst.AdjustFromAdvance == false || lst.AdjustFromAdvance == null)
                        {
                            feesAndPenalty = Math.Round(feesAndPenalty);
                            //feesAndPenalty = feesAndPenalty;
                            if (feesAndPenalty < 0)
                                feesAndPenalty = 0;

                            if (index != 0) //val.AdjustFromAdvance() != 0 && val.AdjustFromAdvance() != null
                            {
                                if (lst.Balance <= 0 || lstPaymentSchedule[index - 1].Balance <= 0)
                                    feesAndPenalty = 0;
                            }
                            lst.FeesAndPenalty = (decimal)feesAndPenalty;
                            TotalFees += feesAndPenalty;
                            PenalFees += feesAndPenalty;
                            //if (lst.Balance <= 0 || lstPaymentSchedule[index - 1].Balance <= 0)
                            //    feesAndPenalty = 0;


                            //lst.FeesAndPenalty = (decimal)feesAndPenalty;
                            //TotalFees += (decimal)feesAndPenalty;
                            //PenalFees += (decimal)feesAndPenalty;

                        }
                    }

                    TotalBalanceRemaining = (decimal)lst.Balance;
                    //}
                    if (lst.Balance >= 0 || lst.AdjustFromAdvance == true)
                    {
                        if (index != 0 && _IsEntryAllowed == false)
                        {
                            if (lst.PaymentState == 0 || lst.PaymentState == null ||
                                (feesAndPenalty != 0 && lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID) || (lst.Balance > 0 && lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID))
                            {   // || (val.PaymentState() == 1 && ((val.AmountDue() - val.AmountPaid()) > 0 && val.AmountPaid() != 0))
                                if (lst.AmountDue != 49180)
                                {
                                    ++i;
                                }
                            }
                        }
                        else if (_IsEntryAllowed == true)
                        {
                            ++i;
                        }
                    }
                    if (i == 6)
                    {
                        penalInterest = PenalFees;
                        lst.PenalInterest = penalInterest;
                        i = 0;
                        PenalFees = 0;
                    }
                    TotalPenalInterest += penalInterest;
                    PenalInterestDemand = penalInterest;
                    FeeAmountAtTheEnd += (decimal)(Math.Round((decimal)lst.FeesAndPenalty, 2));
                    if (lst.PenalInterest != 0)
                    {
                        FeeAmountAtTheEnd = 0;
                    }

                    if (lst.PenalInterest == 0)
                    {
                        feesAndPenaltyDemand += FeeAmountAtTheEnd;
                    }
                    _IsEntryAllowed = false;
                }
                if (lst.Balance <= 0)
                    indexWhenBalance0 = index;

                index = index + 1;
                totalPenalty += (decimal)lst.FeesAndPenalty;
                if (lst.PenalInterest > 0)
                { totalPenalty = 0; }

            }
            var TotalDue = TotalBalanceRemaining + FeeAmountAtTheEnd;
            //$("#totalAmountDue").val(TotalDue);
            if (lstPaymentSchedule.Count > 0)
                lstPaymentSchedule[lstPaymentSchedule.Count - 1].FeesAndPenalty = totalPenalty;

            return lstPaymentSchedule;
        }

        private List<PaymentScheduleVM> GetPropertyPaymentScheduleByAllocationIdResult(int paymentId)
        {
            var paymentSchedules = new List<PaymentScheduleVM>();
            try
            {
                paymentSchedules = (from paymentschedule in _fMSUnitOfWork.PaymentScheduleRepository.GetAll(x => x.IsPostedInFMS != true)
                                    join paymentScheduleChallan in _fMSUnitOfWork.PaymentSchedule_ChallanRepository.GetAll() on paymentschedule.Schedule_UID equals paymentScheduleChallan.Schedule_UID into psc
                                    from ps in psc.DefaultIfEmpty()
                                    where paymentschedule.PropPayUID == paymentId
                                    select new PaymentScheduleVM
                                    {
                                        Schedule_UID = paymentschedule.Schedule_UID,
                                        PropPayUID = paymentschedule.PropPayUID,
                                        PaymentDueDate = paymentschedule.PaymentDueDate,
                                        Description = paymentschedule.Description,
                                        AmountDue = paymentschedule.AmountDue,
                                        Status = paymentschedule.Status,
                                        ChallanID = ps != null ? ps.ChallanID : 0,
                                        Challan = ps != null ? ps.Challan : 0,
                                        AmountPaid = ps != null ? ps.AmountPaid : 0,
                                        PaymentDate = ps != null ? ps.PaymentDate : null,
                                        Balance = paymentschedule.Balance,
                                        LastPaymentMade = ps.LastPaymentMade != null ? ps.LastPaymentMade : false,
                                        FeesAndPenalty = paymentschedule.FeesAndPenalty,
                                        BalanceRemaining = paymentschedule.BalanceRemaining,
                                        PenalInterest = paymentschedule.PenalInterest,
                                        HistoricalData = paymentschedule.HistoricalData,
                                        PaymentState = paymentschedule.PaymentState,
                                        AdjustFromAdvance = ps != null ? ps.fromAdvance : false,
                                        RentAmount = ps != null ? ps.RentAmount : 0,
                                        TDSAmount = ps != null ? ps.TDSAmount : 0,


                                        MonthlyRemaining = paymentschedule.MonthlyRemaining,
                                        LastPaymentDate = paymentschedule.LastPaymentDate,
                                        IsPostedInFMS = paymentschedule.IsPostedInFMS

                                    }).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return paymentSchedules;
        }

        //public ChallanViewModel GetDuesForGAChallan(int AllocationId)
        //{
        //    ChallanViewModel DemandLetter = new ChallanViewModel();
        //    //using (var dbcontext = new NoidaFMSEntities())
        //    using (var dbcontext = _fMSUnitOfWork._fmsDbContext)
        //    {
        //        var demandLeeter = (from allocation in dbcontext.PropertyAllocations.Where(x => x.Allocation_UID == AllocationId)
        //                            join allocationPropPayment in dbcontext.AllocationPropertyRents on allocation.Allocation_UID equals allocationPropPayment.AllocationID
        //                            join propMast in dbcontext.PropertyMasters on allocationPropPayment.PropertyID equals propMast.PropertyID
        //                            join propDet in dbcontext.PropertyDetails on propMast.PropertyID equals propDet.PropertyID
        //                            join floors in dbcontext.Floors on propDet.FloorID equals floors.FloorId into fd
        //                            from f in fd.DefaultIfEmpty()
        //                            join blocks in dbcontext.Blocks on propDet.BlockID equals blocks.BlockId into bd
        //                            from b in bd.DefaultIfEmpty()
        //                            join sectors in dbcontext.Sectors on propDet.SectorID equals sectors.SectorId into sd
        //                            from s in sd.DefaultIfEmpty()
        //                            join allote in dbcontext.PartyMasters on allocation.CustomerUID equals allote.PartyId
        //                            join Propayment in dbcontext.PropPayments on allocation.Allocation_UID equals Propayment.AllocationUID
        //                            join pschedule in dbcontext.PaymentSchedules on Propayment.PropPayUID equals pschedule.PropPayUID
        //                            where allocation.Allocation_UID == AllocationId && pschedule.PaymentDueDate <= DateTime.Now && pschedule.Status != 2
        //                            orderby pschedule.PaymentDueDate

        //                            select new DemandLetterVM
        //                            {
        //                                PropPayUID = pschedule.PropPayUID,
        //                                Name = allote.PartyName,// allote.CustomerTypeID != (int)CustomerType.Company ? ((string.IsNullOrEmpty(allote.FirstName) ? "" : allote.FirstName) + (string.IsNullOrEmpty(allote.MiddleName) ? "" : " " + allote.MiddleName) + (string.IsNullOrEmpty(allote.LastName) ? "" : " " + allote.LastName)) : allote.NameOfCompany, //allote.FirstName,
        //                                RentalAmount = pschedule.BalanceRemaining == null ? 0 : (decimal)pschedule.BalanceRemaining,
        //                                PenaltyAmount = pschedule.FeesAndPenalty == null ? 0 : (decimal)pschedule.FeesAndPenalty,
        //                                PenalInterestAmount = pschedule.PenalInterest == null ? 0 : (decimal)pschedule.PenalInterest,
        //                                DueDate = pschedule.PaymentDueDate,
        //                                HistoricalData = (bool)pschedule.HistoricalData,
        //                                UserAddress = allote.CorrespondenceAddress,
        //                                Address = (propDet.SectorID == null ? "" : (" सैक्टर- " + s.SectorName + ",")) + (propDet.BlockID == null ? "" : ("ब्लाक-" + b.BlockName + ",")) + (string.IsNullOrEmpty(propMast.PlotNo) ? "" : ("भूखण्ड सं.-" + propMast.PlotNo))
        //                            }).OrderBy(x => x.DueDate).Distinct().ToList();

        //        decimal RentalPropertyAmounts = 0; decimal PenaltyAmounts = 0; decimal PenalInterestAmounts = 0; string Name = string.Empty;
        //        string PropertyAddress = string.Empty; string UserAddress = string.Empty;
        //        decimal TotalDues = 0;
        //        foreach (var x in demandLeeter)
        //        {
        //            Name = x.Name;
        //            PenaltyAmounts = PenaltyAmounts + x.PenaltyAmount;
        //            PenalInterestAmounts = PenalInterestAmounts + x.PenalInterestAmount;
        //            UserAddress = x.UserAddress;
        //            if (PropertyAddress.Contains(x.Address))
        //            { }
        //            else
        //            { PropertyAddress = x.Address + ","; }
        //        }

        //        var duedate = demandLeeter.Max(x => x.DueDate);
        //        var lastItemHistorical = demandLeeter.Where(x => x.HistoricalData == true).LastOrDefault();
        //        var lastItemNew = demandLeeter.Where(x => x.HistoricalData == false).LastOrDefault();
        //        var lastPropPayUID = demandLeeter.Select(x => x.PropPayUID).LastOrDefault();
        //        decimal HistoricalRent = 0;
        //        decimal NewRent = 0;
        //        if (lastItemHistorical == null)
        //        { HistoricalRent = 0; }
        //        else
        //        { HistoricalRent = lastItemHistorical.RentalAmount; }
        //        if (lastItemNew == null)
        //        { NewRent = 0; }
        //        else
        //        { NewRent = lastItemNew.RentalAmount; }

        //        RentalPropertyAmounts = HistoricalRent + NewRent;


        //        TotalDues = RentalPropertyAmounts + PenaltyAmounts + PenalInterestAmounts;

        //        var data = (from psc in dbcontext.PaymentSchedule_Challan
        //                    join pc in dbcontext.PaymentSchedules on psc.Schedule_UID equals pc.Schedule_UID
        //                    where pc.PropPayUID == lastPropPayUID && pc.PaymentDueDate <= DateTime.Now && pc.Status != 2
        //                    select psc.AmountPaid).Sum();
        //        if (data == null)
        //        {

        //        }
        //        else
        //        {

        //            TotalDues = Convert.ToDecimal(TotalDues) - Convert.ToDecimal(data);
        //        }

        //        DemandLetter.Name = Name;
        //        DemandLetter.Address = PropertyAddress;
        //        DemandLetter.DateOfIssue = DateTime.Now.ToString("dd/MMM/yyyy");
        //        DemandLetter.DueDate = duedate;
        //        DemandLetter.UserAddress = UserAddress;

        //    }
        //    return DemandLetter;
        //}

        public ChallanViewModel SaveChallanDetails(ChallanViewModel model)
        {
            List<ChallanViewModel> tempDataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            var _GSTList = new List<ReceiptGSTEnablement>();
            _GSTList = _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>().Where(x => x.InIndustrial == true || x.InInstitutional == true || x.InCommercial == true).ToList();
            if(model.Department_Id == 1)
            {
                _GSTList = _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>().Where(x => x.InInstitutional == true).ToList();
            }
            if (model.Department_Id == 2)
            {
                _GSTList = _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>().Where(x => x.InCommercial == true).ToList();
            }
            if (model.Department_Id == 4)
            {
                _GSTList = _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>().Where(x => x.InIndustrial == true).ToList();
            }

            bool flag = false;
            if (model.ChallanTypeId == 4)
            {
                flag = true;
            }
            else if (model.ChallanTypeId == 5)
            {
                flag = tempDataList.FirstOrDefault().ReferenceNo == model.ReferenceNo ? true : false;
            }
            else
            {
                //tempDataList.FirstOrDefault().Rid == model.Rid
                flag = tempDataList.FirstOrDefault().Rid == model.Rid ? true : false;
            }

            if (model.CategoryTypeId != null && model.CategoryTypeId > 0)
            {
                var _Division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x => x.DivisionId == model.CategoryTypeId);
                model.DivisionId = _Division.DivisionId;
                model.Division = _Division.DivisionName;
                model.CategoryName = _Division.DivisionName;
            }
            else
            {
                var _Division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x => x.DepartmentId == model.Department_Id);
                model.DivisionId = _Division.DivisionId;
                model.Division = _Division.DivisionName;
                model.CategoryName = _Division.DivisionName;
            }

            List<int?> _PropertyTypeList = new List<int?>() { 1, 2, 3, 4, 5, 6, 7 };
            if (_PropertyTypeList.Contains(model.Department_Id))
            {
                model.PropertyTypeId = model.Department_Id;
                model.PropertyType = model.DepartmentName;
            }
            else
            {
                model.PropertyTypeId = model.Department_Id;
                model.PropertyType = "OTHER";
            }

            if(model.DueDate == null)
            {
                model.DueDate = DateTime.Now.AddDays(15);
            }
            if (model.PaymentDueDate == null)
            {
                model.PaymentDueDate = DateTime.Now.AddDays(15);
            }

            if (tempDataList != null && flag == true)
            {
                var gstflag1 = true;
                var gstflag2 = true;
                var gstNoflag = true;
                if (_LoginUser == null)
                {
                    if (string.IsNullOrEmpty(model.GST_No))
                    {
                        if (model.Department_Id == 1 || model.Department_Id == 2 || model.Department_Id == 4)
                        {
                            decimal? gstHeadAmount = 0;
                            decimal? gst = 0;
                            decimal? gst2 = 0;
                            foreach (var data in tempDataList)
                            {
                                var gstreceipt = _GSTList.Where(x => x.ReceiptRefId == data.ReceiptSubHeadId).FirstOrDefault();
                                if (gstreceipt != null)
                                {
                                    gstHeadAmount += data.HeadAmount;
                                    gst2 += decimal.Ceiling(data.HeadAmount.Value * (decimal)0.09) * 2;
                                    gstflag1 = false;
                                }
                            }

                            if (gstflag1 == false)
                            {
                                var gsttemp = tempDataList.Where(x => x.ReceiptSubHeadId == 289 || x.ReceiptSubHeadId == 290 || x.ReceiptSubHeadId == 291).FirstOrDefault();
                                if (gsttemp == null)
                                {
                                    gstflag2 = false;
                                }
                                else
                                {
                                    decimal? gstTotal = tempDataList.Where(x => x.ReceiptSubHeadId == 289 || x.ReceiptSubHeadId == 290 || x.ReceiptSubHeadId == 291).Sum(x=>x.HeadAmount);
                                    decimal? _min_gst = decimal.Ceiling(gstTotal.Value) + 1;
                                    decimal? _max_gst = decimal.Ceiling(gstTotal.Value) + 2;
                                    if ((decimal.Ceiling(gst2.Value) == decimal.Ceiling(gstTotal.Value)) || (decimal.Ceiling(gst2.Value) == _min_gst) || (decimal.Ceiling(gst2.Value) == _max_gst))
                                    {
                                        gstflag1 = true;
                                    }
                                    else
                                    {
                                        gstflag2 = false;
                                    }
                                    //gstflag1 = true;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (model.Department_Id == 1 || model.Department_Id == 2 || model.Department_Id == 4)
                        {
                            if (model.Rid != null && model.Rid > 0)
                            {
                                var _Property = _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>().FirstOrDefault(x => x.RegistrationId == model.Rid);
                                var _PropGST = _Property != null ? (string.IsNullOrEmpty(_Property.GSTNo) ? "GST_NOT_REQUIRED" : _Property.GSTNo) : "NOIDA";
                                if (_Property != null && model.GST_No.Trim() != _PropGST.Trim())
                                {
                                    gstNoflag = false;
                                }
                            }
                        }
                            
                    }
                }
               
                if(gstflag1==true && gstflag2 == true && gstNoflag == true)
                {
                    decimal? total = 0;
                    ChallanMaster challanMaster = new ChallanMaster();
                    challanMaster.Rid = model.Rid;
                    challanMaster.Department_Id = model.Department_Id;
                    challanMaster.Sector_Id = model.Sector_Id;
                    challanMaster.Block_Id = model.Block_Id;
                    challanMaster.Plot_No = model.Plot_No;
                    challanMaster.Allottee = model.Allottee;
                    challanMaster.Address = model.Address;
                    challanMaster.Mobile_No = model.Mobile_No;
                    challanMaster.Email = model.Email;
                    challanMaster.Bank_Id = model.Bank_Id;
                    challanMaster.Branch_Id = model.Branch_Id;
                    //challanMaster.Account_Number = model.Account_Number;
                    challanMaster.IFSCCode = model.IFSCCode;
                    challanMaster.ChallanTypeId = model.ChallanTypeId;
                    challanMaster.Created_Date = DateTime.Now;
                    challanMaster.Generate_Date = DateTime.Now;
                    challanMaster.Created_By = _LoginUser != null ? _LoginUser.UserID : 0; //model.Created_By; //use later
                    challanMaster.Is_Active = true;
                    challanMaster.Is_Verified = false;
                    challanMaster.PAN = model.PAN;//(model.ReferenceType == "PAN" && model.FilterType != null) ? model.ReferenceNo : null;
                    challanMaster.GST_No = model.GST_No;//(model.ReferenceType == "GST" && model.FilterType != null) ? model.ReferenceNo : null;

                    //added on 31st may 2020
                    challanMaster.Sector_Name = model.Sector;
                    challanMaster.Block_Name = model.Block;
                    challanMaster.CategoryTypeId = model.CategoryTypeId;
                    challanMaster.ReceivedFromOrg = model.ReceivedOrg;
                    challanMaster.ReceivedFrom = model.ReceivedBank;
                    challanMaster.ChequeDate = model.ChequeDate;
                    challanMaster.ChequeNumber = model.ChequeNumber;
                    challanMaster.TotalAmount = model.ChallanTypeId == 4 && model.DepositedAmount != null ? model.DepositedAmount : null;
                    challanMaster.PaymentMode = model.PaymentMode;
                    challanMaster.BankAccountNumber = model.BankAccountNumber;
                    challanMaster.ServiceRequestNo = model.ServiceRequestNo;
                    challanMaster.Comment = _LoginUser != null ? _LoginUser.FullName : model.Comment;
                    challanMaster.FormNumber = model.FormNumber;
                    challanMaster.CreatedUser = _LoginUser != null ? _LoginUser.UserName : "PUBLIC";
                    challanMaster.FinancialYear = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true).FYYearCode;
                    challanMaster.StartDate = model.StartDate;
                    challanMaster.EndDate = model.EndDate;
                    challanMaster.DueDate = model.DueDate;
                    challanMaster.PropertyTypeId = model.PropertyTypeId;
                    //var challan = mapper.Map<ChallanMaster>(model);
                    //_fMSUnitOfWork.FMSChallanRepository.AddChallan(challan, 0);
                    _fMSUnitOfWork.DbSetRepository<ChallanMaster>().Add(challanMaster);

                    _fMSUnitOfWork.Save();

                    var challanId = challanMaster.Id;
                    model.Id = challanMaster.Id;
                    model.Challan_Id = challanMaster.Challan_Id;
                    if (model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_RTGS_NEFT_IMPS.ToUpperInvariant() || model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_RTGS_NEFT.ToUpperInvariant())
                    {
                        challanMaster.Account_Number = !string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.Challan_Id : model.Account_Number;
                        model.Account_Number = challanMaster.Account_Number;
                    }
                    else if (model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_DD_CASH_FT.ToUpperInvariant())
                    {
                        if (model.Bank_Id == 15)
                        {
                            challanMaster.Account_Number = !string.IsNullOrEmpty(model.FixedAccountNumber) ? model.FixedAccountNumber + model.Challan_Id : (!string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.Challan_Id : model.Account_Number);
                        }
                        else
                        {
                            challanMaster.Account_Number = !string.IsNullOrEmpty(model.FixedAccountNumber) ? model.FixedAccountNumber : (!string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.Challan_Id : model.Account_Number);
                        }
                        model.Account_Number = challanMaster.Account_Number;
                    }
                    else
                    {
                        challanMaster.Account_Number = model.Account_Number;
                    }


                    var _ChallanExtension = new ChallanExtension
                    {
                        ChallanId = challanId,
                        DivisionId = model.DivisionId,
                        VendingZoneId = model.VendingZoneId,
                        ControlNo = model.ControlNo.ToString(),
                        EventId = model.EventId,
                        SchemeId = model.SchemeId,
                        JalChallanId = model.JalChallanId,
                        ConsumerNo = model.ConsumerNumber,
                        Connection = model.ConnectionType,
                        BillPeriod = model.BillPeriod,
                        PipeSize = model.PipeSize,
                        PropertyType = model.PropertyType,
                        PaymentDueDate = model.PaymentDueDate,
                        Description = "PUBLIC PORTAL CHALLAN", //model.Description,
                        UDF01 = model.ChallanType, //model.UDF01,
                        UDF02 = model.Allottee, //model.UDF02,
                        UDF03 = model.Division, //model.UDF03,
                        UDF04 = model.PropertyType, //model.UDF04,
                        UDF05 = model.UDF05,
                        UDF06 = model.UDF06,
                        UDF07 = model.UDF07,
                        UDF08 = model.UDF08,
                        UDF09 = _LoginUser != null ? _LoginUser.UserName : "PUBLIC", //model.UDF09,
                        UDF10 = model.TotalAmountInWords //model.UDF10
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Add(_ChallanExtension);

                    List<ChallanTran> challanTrans = new List<ChallanTran>();
                    foreach (var data in tempDataList)
                    {
                        ChallanTran trans = new ChallanTran();
                        trans.Rid = data.Rid;
                        trans.Challan_Master_Id = model.Id;
                        trans.Head_Id = data.ReceiptHeadId;
                        trans.Subhead_Id = data.ReceiptSubHeadId;
                        trans.Amount = data.HeadAmount;
                        trans.Is_Active = true;
                        trans.EmployeeCode = data.EmployeeCode == null ? null : data.EmployeeCode.Value.ToString();
                        trans.EmployeeName = data.EmployeeName;
                        trans.Created_By = _LoginUser != null ? _LoginUser.UserID : 0; //userInfo.UserID;
                        trans.Created_Date = DateTime.Now;

                        challanTrans.Add(trans);
                        total = total + data.HeadAmount;
                    }
                    //challanTrans = mapper.Map<List<ChallanTran>>(tempDataList);
                    //decimal? total = tempDataList.Sum(x => x.HeadAmount);
                    model.TotalAmount = total;
                    challanMaster.TotalAmount = model.TotalAmount; // add fields
                    if (challanTrans.Count > 0)
                    {
                        challanTrans.ForEach(x => x.Created_Date = DateTime.Now);
                        _fMSUnitOfWork.DbSetRepository<ChallanTran>().AddRange(challanTrans);
                        _fMSUnitOfWork.Save();
                    }
                    //dbContext.SaveChanges();
                    string challanTemplate = string.Empty;
                    string bankCopy = string.Empty;
                    string adminCopy = string.Empty;
                    string allotteeCopy = string.Empty;
                    string financeCopy = string.Empty;
                    //var header = GetBankChallanHeaderTemplate(challan);
                    var challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetChallanChargesTable(model) : GetChallanChargesTableForEmployee(model);
                    var applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetApplicantTable(model) : string.Empty;
                    var footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetChallanFooterTemplate(model) : GetChallanFooterTemplateForEmployee(model);



                    string content = string.Empty;

                    if (model.PaymentMode == "Online")
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        challanTemplate = GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    }
                    else
                    {
                        //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        if (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            bankCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }
                        if (model.ChallanTypeId == 5)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            bankCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }
                        if (model.ChallanTypeId == 4)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;border-right: 1px solid black;'> " + challanDetail + "</td></tr></table>";
                            bankCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                            adminCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }

                        challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                    }

                    var exChallan = _fMSUnitOfWork.DbSetRepository<ChallanMaster>().FirstOrDefault(x => x.Id == model.Id);
                    exChallan.Content = challanTemplate;
                    _fMSUnitOfWork.Save();

                    var originalChallan = new OriginalChallan();
                    originalChallan.ChallanId = model.Challan_Id;
                    originalChallan.PrintContent = challanTemplate;
                    originalChallan.CreatedDate = DateTime.Now;
                    originalChallan.Comment = _LoginUser != null ? _LoginUser.UserName : "PUBLIC";
                    var rawChallan = _fMSUnitOfWork.DbSetRepository<OriginalChallan>().Add(originalChallan);
                    _fMSUnitOfWork.Save();

                    model.HtmlContent = challanTemplate;
                    HttpContext.Current.Session["TempChallanModel"] = null;
                    model.Message = "SUCCESS";
                    return model;
                }
                else
                {
                    model.ReturnTypeId = ReturnType.Mismatch; //Constants.Mismatch;
                    model.Message = "GST MISMATCHED/NOT INCLUDED, CONTACT ADMINISTRATION.";
                    return model;
                }
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch; //Constants.Mismatch;
                model.Message = "REGISTRATION ID MISMATCH";
                return model;
            }
        }


        private string GetPropertyDuesTable(ChallanViewModel model)
        {
            string content = string.Empty;
            //int count = 1;
            //decimal? total = 0;
            content = content + "<tr  style=''><td class='i-no'>" + "LR-1" + "</td><td class='td-head'>Lease Rent</td><td class='td-amount' style='text-align:right;'>" + "100000" + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no'>" + "LR-2" + "</td><td class='td-head'>Lease Rent Interest</td><td class='td-amount' style='text-align:right;'>" + "1000" + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no'>" + "LR-3" + "</td><td class='td-head'>Lease Rent Penal Interest</td><td class='td-amount' style='text-align:right;'>" + "1200" + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no'>" + "IA-1" + "</td><td class='td-head'>Installment</td><td class='td-amount' style='text-align:right;'>" + "500000" + "</td></tr>";
            return content;
        }
        private ChallanViewModel GetPropertyDuesById(ChallanViewModel model)
        {
            if (model.Rid != null && model.Rid > 0)
            {
                model.DuesUptoDate = DateTime.Now.AddDays(5); //8th july 2020 
                var _Allotment = _pIMSUnitOfWork.DbSetRepository<AllotmentMaster>().FirstOrDefault(a => a.rid == model.Rid);
                //var chrepo = new ChallanRepository();
                //var allottee = chrepo.GetPropertyAllotteeById(model.Rid.Value);
                //var allottee = _pIMSUnitOfWork.DbSetRepository<PropertyAllotteeViewModel>().FirstOrDefault(a => a.registrationId == model.Rid);
                if (_Allotment != null)
                {
                    var _Registry = _pIMSUnitOfWork.DbSetRepository<RegistryDetail>().FirstOrDefault(a => a.Rid == model.Rid);
                    var propertyTypeId = _pIMSUnitOfWork.DbSetRepository<AllotmentMaster>().FirstOrDefault(a => a.rid == model.Rid).departmentId;
                    var leaserentpayment = GetData<LeaseRentPayment>().Where(m => m.RegistrationId == model.Rid).OrderByDescending(r => r.Id).FirstOrDefault();
                    if (leaserentpayment == null)
                    {
                        try
                        {
                            object[] parameters = { model.Rid, model.DuesUptoDate, propertyTypeId };
                            string spQuery = "[dbo].[Sp_DuesCalculationHistory] {0}, {1}, {2}";
                            var idues = _pIMSUnitOfWork.Sp_DuesCalculationHistory_Repository.ExecuteQuery(spQuery, parameters).ToList();
                            //var idues = _pIMSUnitOfWork._context.Database.SqlQuery<PropertyDuesVM>("EXEC Sp_DuesCalculationHistory, {0},{1},{2}", model.Rid, model.DuesUptoDate, propertyTypeId);
                            //var InstallmentDuesList = _pIMSUnitOfWork._context.Sp_DuesCalculationHistory(model.Rid.ToString(), model.DuesUptoDate, model.PropertyTypeId).ToList();
                            var duesList = _pIMSUnitOfWork.DbSetRepository<temp_cal>().Where(r => r.rid == model.Rid).ToList();
                            if (duesList != null && duesList.Count > 0)
                            {
                                var dues = duesList[duesList.Count - 1];
                                model.InstallmentAmount = (dues.TotalPrincipalAmount <= 0 || dues.TotalPrincipalAmount == null) ? 0 : decimal.Ceiling(dues.TotalPrincipalAmount.Value);
                                model.InstallmentDuesAmount = (dues.DuesNextWithInterest <= 0 || dues.DuesNextWithInterest == null) ? 0 : decimal.Ceiling(dues.DuesNextWithInterest.Value);
                                model.InstallmentPenalInterest = (dues.PenalAmount <= 0 || dues.PenalAmount == null) ? 0 : decimal.Ceiling(dues.PenalAmount.Value);
                                model.InstallmentNormalInterest = dues.DuesTill;
                                model.IsInstallmentPaid = model.InstallmentDuesAmount == 0 ? true : false;

                                if (model.IsAllotteeGST == false && propertyTypeId == 0)//(propertyTypeId != 5 && propertyTypeId != 3 && propertyTypeId != 7))
                                {
                                    decimal gst = decimal.Ceiling(decimal.Multiply(model.InstallmentAmount.Value, (decimal)0.09));
                                    model.PrCGSTAmount = (dues.TotalPrincipalAmount == 0 || dues.TotalPrincipalAmount == null) ? 0 : gst;
                                    model.PrSGSTAmount = (dues.TotalPrincipalAmount == 0 || dues.TotalPrincipalAmount == null) ? 0 : gst;
                                }
                                else
                                {
                                    model.PrCGSTAmount = 0;
                                    model.PrSGSTAmount = 0;
                                }
                            }
                            else
                            {
                                model.IsInstallmentPaid = true;
                            }
                        }
                        catch (Exception e)
                        {
                            model.InstallmentAmount = 0;
                            model.InstallmentPenalInterest = 0;
                        }
                    }
                    else if (leaserentpayment.IsTotalPremiumPaid == false)
                    {
                        try
                        {
                            object[] parameters = { model.Rid, model.DuesUptoDate, propertyTypeId };
                            string spQuery = "[dbo].[Sp_DuesCalculationHistory] {0}, {1}, {2}";
                            var idues = _pIMSUnitOfWork.Sp_DuesCalculationHistory_Repository.ExecuteQuery(spQuery, parameters).ToList();
                            //var InstallmentDuesList = _pIMSUnitOfWork._context.Sp_DuesCalculationHistory(model.Rid.ToString(), model.DuesUptoDate, model.PropertyTypeId).ToList();
                            var duesList = _pIMSUnitOfWork.DbSetRepository<temp_cal>().Where(r => r.rid == model.Rid).ToList();
                            if (duesList != null && duesList.Count > 0)
                            {
                                var dues = duesList[duesList.Count - 1];
                                model.InstallmentAmount = (dues.TotalPrincipalAmount <= 0 || dues.TotalPrincipalAmount == null) ? 0 : decimal.Ceiling(dues.TotalPrincipalAmount.Value);
                                model.InstallmentDuesAmount = (dues.DuesNextWithInterest <= 0 || dues.DuesNextWithInterest == null) ? 0 : decimal.Ceiling(dues.DuesNextWithInterest.Value);
                                model.InstallmentPenalInterest = (dues.PenalAmount <= 0 || dues.PenalAmount == null) ? 0 : decimal.Ceiling(dues.PenalAmount.Value);
                                model.InstallmentNormalInterest = dues.DuesTill;
                                model.IsInstallmentPaid = model.InstallmentDuesAmount == 0 ? true : false;

                                if (model.IsAllotteeGST == false && propertyTypeId == 0)//(propertyTypeId != 5 && propertyTypeId != 3 && propertyTypeId != 7))
                                {
                                    decimal gst = decimal.Ceiling(decimal.Multiply(model.InstallmentAmount.Value, (decimal)0.09));
                                    model.PrCGSTAmount = (dues.TotalPrincipalAmount == 0 || dues.TotalPrincipalAmount == null) ? 0 : gst;
                                    model.PrSGSTAmount = (dues.TotalPrincipalAmount == 0 || dues.TotalPrincipalAmount == null) ? 0 : gst;
                                }
                                else
                                {
                                    model.PrCGSTAmount = 0;
                                    model.PrSGSTAmount = 0;
                                }
                            }
                            else
                            {
                                model.IsInstallmentPaid = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            model.InstallmentAmount = 0;
                            model.InstallmentPenalInterest = 0;
                        }
                    }

                    if (_Registry != null)
                    {
                        //List<Sp_LeaseRentDuesCalculationTillDate_Result> rentList = _pIMSUnitOfWork._context.Sp_LeaseRentDuesCalculationTillDate<Sp_LeaseRentDuesCalculationTillDate_Result>(model.Rid.ToString(), model.DuesUptoDate, model.PropertyTypeId).ToList();

                        try
                        {
                            object[] parameters = { model.Rid, model.DuesUptoDate, propertyTypeId };
                            string spQuery = "[dbo].[Sp_LeaseRentDuesCalculationTillDate_new] {0}, {1}, {2}";
                            var ldues = _pIMSUnitOfWork.Sp_LeaseRentDuesCalculationTillDate_Repository.ExecuteQuery(spQuery, parameters).ToList();
                            var leaserent = _pIMSUnitOfWork.DbSetRepository<LeaseRentPayment>().OrderByDescending(r => r.Id).Where(r => r.RegistrationId == model.Rid).FirstOrDefault();
                            if (leaserent != null && leaserent.IsOneTimeLeasePaid == false)
                            {
                                var leasedues = _pIMSUnitOfWork._context.Database.SqlQuery<LeaseRentPaymentVM>("select * from LeaseRentPayment where RegistrationId=" + model.Rid).OrderByDescending(o => o.Id).FirstOrDefault();
                                model.LeaseRentAmount = (leasedues.LeaseRentDues <= 0 || leasedues.LeaseRentDues == null) ? 0 : decimal.Ceiling(leasedues.LeaseRentDues.Value);
                                model.LeaseRentInterest = (leasedues.DuesInterest <= 0 || leasedues.DuesInterest == null) ? 0 : decimal.Ceiling(leasedues.DuesInterest.Value);
                                model.LeaseRentDuesAmount = (leasedues.CurrentDues <= 0 || leasedues.CurrentDues == null) ? 0 : decimal.Ceiling(leasedues.CurrentDues.Value);
                                model.IsLeaserentPaid = model.LeaseRentDuesAmount == 0 ? true : false;


                                if (model.IsAllotteeGST == false && (propertyTypeId != 5 && propertyTypeId != 3 && propertyTypeId != 7))
                                {
                                    decimal gst = model.LeaseRentAmount == null ? 0 : decimal.Ceiling(decimal.Multiply(model.LeaseRentAmount.Value, (decimal)0.09));
                                    model.LrCGSTAmount = model.LeaseRentAmount == 0 ? 0 : gst;
                                    model.LrSGSTAmount = model.LeaseRentAmount == 0 ? 0 : gst;
                                }
                                else
                                {
                                    model.LrCGSTAmount = 0;
                                    model.LrSGSTAmount = 0;
                                }
                            }
                            else
                            {
                                model.IsLeaserentPaid = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            model.LeaseRentAmount = 0;
                            model.LeaseRentInterest = 0;
                        }
                        //var ldues = _pIMSUnitOfWork.Sp_LeaseRentDuesCalculationTillDate_Repository.ExecuteQuery(spQuery, parameters).ToList();
                        ////var ldues = _pIMSUnitOfWork._context.Database.SqlQuery<PropertyDuesVM>("EXEC Sp_LeaseRentDuesCalculationTillDate,{0},{1},{2}", model.Rid, model.DuesUptoDate, propertyTypeId);

                    }
                }

                List<ChallanViewModel> DuesList = new List<ChallanViewModel>();
                if (model.IsInstallmentPaid == false)
                {
                    if (model.InstallmentAmount > 0)
                    {
                        DuesList.Add(new ChallanViewModel { Id = 1001, Rid = model.Rid, ReceiptHeadId = 1, ReceiptHead = "ALLOTMENT", ReceiptSubHeadId = 1, ReceiptSubHead = "NORMAL INSTALLMENT", HeadAmount = model.InstallmentAmount, Amount = model.InstallmentAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    }
                    if (model.InstallmentPenalInterest > 0)
                    {
                        DuesList.Add(new ChallanViewModel { Id = 1002, Rid = model.Rid, ReceiptHeadId = 24, ReceiptHead = "INTEREST ON INSTALLMENT", ReceiptSubHeadId = 7, ReceiptSubHead = "PENAL INTEREST ON INSTALLMENT", HeadAmount = model.InstallmentPenalInterest, Amount = model.InstallmentPenalInterest, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    }
                    //if (model.IsAllotteeGST == false && (_Allotment.departmentId !=5 && _Allotment.departmentId !=3 && _Allotment.departmentId != 7) && model.InstallmentAmount > 0)
                    //{
                    //    DuesList.Add(new ChallanViewModel { Id = 1003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON INSTALLMENT", ReceiptSubHeadId = 289, ReceiptSubHead = "INSTALLMENT CGST", HeadAmount = model.PrCGSTAmount, Amount = model.PrCGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    //    DuesList.Add(new ChallanViewModel { Id = 1004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON INSTALLMENT", ReceiptSubHeadId = 290, ReceiptSubHead = "INSTALLMENT SGST", HeadAmount = model.PrSGSTAmount, Amount = model.PrSGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    //}
                }

                if (model.IsLeaserentPaid == false)
                {
                    if (model.LeaseRentAmount > 0)
                    {
                        DuesList.Add(new ChallanViewModel { Id = 2001, Rid = model.Rid, ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT", HeadAmount = model.LeaseRentAmount, Amount = model.LeaseRentAmount, IsLeaserentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true });
                    }
                    if (model.LeaseRentInterest > 0)
                    {
                        DuesList.Add(new ChallanViewModel { Id = 2002, Rid = model.Rid, ReceiptHeadId = 30, ReceiptHead = "INTEREST ON LEASE RENT", ReceiptSubHeadId = 9, ReceiptSubHead = "INTEREST ON LEASE RENT", HeadAmount = model.LeaseRentInterest, Amount = model.LeaseRentInterest, IsLeaserentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true });
                    }
                    //DuesList.Add(new ChallanViewModel { Id = 2001, Rid = model.Rid, ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT Dues", HeadAmount = model.LeaseRentDuesAmount });
                    if (model.IsAllotteeGST == false && (_Allotment.departmentId != 5 && _Allotment.departmentId != 3 && _Allotment.departmentId != 7) && model.LeaseRentAmount > 0)
                    {
                        DuesList.Add(new ChallanViewModel { Id = 2003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON LEASERENT", ReceiptSubHeadId = 401, ReceiptSubHead = "LEASERENT CGST", HeadAmount = model.LrCGSTAmount, Amount = model.LrCGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                        DuesList.Add(new ChallanViewModel { Id = 2004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON LEASERENT", ReceiptSubHeadId = 402, ReceiptSubHead = "LEASERENT SGST", HeadAmount = model.LrSGSTAmount, Amount = model.LrSGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                    }
                }

                if (HttpContext.Current.Session["TempChallanModel"] != null)
                {
                    List<ChallanViewModel> sesnlist = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                    if (sesnlist.Count > 0)
                    {
                        if (sesnlist.FirstOrDefault().Rid != model.Rid)
                        {
                            sesnlist = null;
                            HttpContext.Current.Session["TempChallanModel"] = null;
                            HttpContext.Current.Session["TempChallanModel"] = DuesList.Count == 0 ? null : DuesList;
                        }
                        else
                        {
                            if (model.IsAllotteeGST == true)
                            {
                                var tpcgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 289).FirstOrDefault();
                                if (tpcgst != null) sesnlist.Remove(tpcgst);
                                var tpsgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 290).FirstOrDefault();
                                if (tpsgst != null) sesnlist.Remove(tpsgst);
                                var tlrcgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 401).FirstOrDefault();
                                if (tlrcgst != null) sesnlist.Remove(tlrcgst);
                                var tlrsgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 402).FirstOrDefault();
                                if (tlrsgst != null) sesnlist.Remove(tlrsgst);

                                for (int id = 0; id < sesnlist.Count; id++) sesnlist[id].Id = id;
                            }
                            else
                            {
                                //if (model.IsInstallmentPaid == false && (_Allotment.departmentId != 5 && _Allotment.departmentId != 3 && _Allotment.departmentId != 7))
                                //{
                                //    var InstlGST = new List<ChallanViewModel>();
                                //    var itlgst = sesnlist.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 289).FirstOrDefault();
                                //    if (itlgst == null)
                                //    {
                                //        InstlGST.Add(new ChallanViewModel { Id = 1003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON INSTALLMENT", ReceiptSubHeadId = 289, ReceiptSubHead = "INSTALLMENT CGST", HeadAmount = model.PrCGSTAmount, Amount = model.PrCGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                //        InstlGST.Add(new ChallanViewModel { Id = 1004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON INSTALLMENT", ReceiptSubHeadId = 290, ReceiptSubHead = "INSTALLMENT SGST", HeadAmount = model.PrSGSTAmount, Amount = model.PrSGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                //        var instl = sesnlist.Where(l => l.ReceiptHeadId == 24 && l.ReceiptSubHeadId == 7).FirstOrDefault();
                                //        sesnlist.InsertRange(++instl.Id, InstlGST);
                                //        for (int id = 0; id < sesnlist.Count; id++) sesnlist[id].Id = id;
                                //    }

                                //}
                                if (model.IsLeaserentPaid == false && (_Allotment.departmentId != 5 && _Allotment.departmentId != 3 && _Allotment.departmentId != 7))
                                {
                                    var LRGST = new List<ChallanViewModel>();
                                    var lrgst = sesnlist.Where(c => c.ReceiptHeadId == 148 && c.ReceiptSubHeadId == 402).FirstOrDefault();
                                    if (lrgst == null)
                                    {
                                        LRGST.Add(new ChallanViewModel { Id = 2003, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON LEASERENT", ReceiptSubHeadId = 401, ReceiptSubHead = "LEASERENT CGST", HeadAmount = model.LrCGSTAmount, Amount = model.LrCGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                        LRGST.Add(new ChallanViewModel { Id = 2004, Rid = model.Rid, ReceiptHeadId = 148, ReceiptHead = "GST ON LEASERENT", ReceiptSubHeadId = 402, ReceiptSubHead = "LEASERENT SGST", HeadAmount = model.LrSGSTAmount, Amount = model.LrSGSTAmount, IsInstallmentPaid = false, ChallanTypeId = model.ChallanTypeId, IsDuesExist = true, IsAllotteeGST = model.IsAllotteeGST });
                                        var leaseInt = sesnlist.Where(c => c.ReceiptHeadId == 30 && c.ReceiptSubHeadId == 9).FirstOrDefault();
                                        sesnlist.InsertRange(++leaseInt.Id, LRGST);
                                        for (int id = 0; id < sesnlist.Count; id++) sesnlist[id].Id = id;
                                    }

                                }
                            }
                        }
                    }
                }
                else
                {
                    HttpContext.Current.Session["TempChallanModel"] = DuesList.Count == 0 ? null : DuesList;
                }

            }

            return model;
        }

        public ChallanViewModel SaveTempChallanCharges(ChallanViewModel model)
        {
            model.ReturnTypeId = ReturnType.None;
            if (model.ActionType == "Remove")  //remove temp data from challan
            {
                List<ChallanViewModel> dataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                dataList.RemoveAt(model.Id);
                model.ReturnTypeId = ReturnType.Removed;
            }
            else //save temp challan data
            {
                List<ChallanViewModel> dataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                var _IsGST_Applied = IsGSTApplicableOnReceiptHead(model);
                if (model != null && (model.ReceiptSubHeadId == 622 || model.ReceiptSubHeadId == 633 || model.ReceiptSubHeadId == 635))
                {
                    model.HeadAmount = decimal.Negate(model.HeadAmount.Value);
                }

                if (dataList == null || dataList.Count == 0)
                {
                    List<ChallanViewModel> modelList = new List<ChallanViewModel>();
                    if (model.Department_Id == 1 || model.Department_Id == 2 || model.Department_Id == 4)
                    {
                        modelList.Add(model);
                        if (_IsGST_Applied == true)
                        {
                            var gst = AddGSTTempChallanCharges(model);
                            modelList.AddRange(gst);
                        }
                    }
                    else
                    {
                        modelList.Add(model);
                        if (_IsGST_Applied == true)
                        {
                            var gst = AddGSTTempChallanCharges(model);
                            modelList.AddRange(gst);
                        }
                    }
                    //modelList.Add(model);
                    HttpContext.Current.Session["TempChallanModel"] = modelList;
                    model.ReturnTypeId = ReturnType.Saved;
                }
                else
                {
                    if (dataList.FirstOrDefault().ChallanTypeId != model.ChallanTypeId)
                    {
                        List<ChallanViewModel> modelList = new List<ChallanViewModel>();
                        if (model.Department_Id == 1 || model.Department_Id == 2 || model.Department_Id == 4)
                        {
                            modelList.Add(model);
                            if (_IsGST_Applied == true)
                            {
                                var gst = AddGSTTempChallanCharges(model);
                                modelList.AddRange(gst);
                            }
                        }
                        else
                        {
                            modelList.Add(model);
                            if (_IsGST_Applied == true)
                            {
                                var gst = AddGSTTempChallanCharges(model);
                                modelList.AddRange(gst);
                            }
                        }
                        //modelList.Add(model);
                        HttpContext.Current.Session["TempChallanModel"] = modelList;
                        model.ReturnTypeId = ReturnType.Saved;
                        return model;
                    }
                    else
                    {
                        if (model.ChallanTypeId == 4)
                        {
                            dataList.Add(model);
                            HttpContext.Current.Session["TempChallanModel"] = dataList;
                            model.ReturnTypeId = ReturnType.Saved;
                            return model;
                        }
                        else
                        {
                            if (dataList.FirstOrDefault().Rid != model.Rid)
                            {
                                List<ChallanViewModel> modelList = new List<ChallanViewModel>();
                                if (model.Department_Id == 1 || model.Department_Id == 2 || model.Department_Id == 4)
                                {
                                    modelList.Add(model);
                                    if (_IsGST_Applied == true)
                                    {
                                        var gst = AddGSTTempChallanCharges(model);
                                        modelList.AddRange(gst);
                                    }
                                }
                                else
                                {
                                    modelList.Add(model);
                                    if (_IsGST_Applied == true)
                                    {
                                        var gst = AddGSTTempChallanCharges(model);
                                        modelList.AddRange(gst);
                                    }
                                }
                                //modelList.Add(model);
                                HttpContext.Current.Session["TempChallanModel"] = modelList;
                                model.ReturnTypeId = ReturnType.Saved;
                                return model;
                            }

                            int count = 0;
                            foreach (var data in dataList)
                            {
                                if (data.ReceiptHeadId == model.ReceiptHeadId && data.ReceiptSubHeadId == model.ReceiptSubHeadId)
                                {
                                    model.ReturnTypeId = ReturnType.Exist;
                                    count++;
                                }
                            }

                            if (count == 0)
                            {
                                //dataList.Add(model);
                                if (model.Department_Id == 1 || model.Department_Id == 2 || model.Department_Id == 4)
                                {
                                    dataList.Add(model);
                                    if (_IsGST_Applied == true)
                                    {
                                        var gst = AddGSTTempChallanCharges(model);
                                        dataList.AddRange(gst);
                                    }
                                }
                                else
                                {
                                    dataList.Add(model);
                                    if (_IsGST_Applied == true)
                                    {
                                        var gst = AddGSTTempChallanCharges(model);
                                        dataList.AddRange(gst);
                                    }
                                }
                                HttpContext.Current.Session["TempChallanModel"] = dataList;
                                model.ReturnTypeId = ReturnType.Saved;
                            }
                            return model;
                        }
                    }
                }
            }

            return model;
        }

        private List<ChallanViewModel> AddGSTTempChallanCharges(ChallanViewModel model)
        {
            List<ChallanViewModel> modelList = new List<ChallanViewModel>();
            List<ChallanViewModel> TempList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];

            var flag = IsGSTApplicableOnReceiptHead(model);

            var _Receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().FirstOrDefault(r => r.ReceiptId == model.ReceiptSubHeadId);
            var _GST = _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>().FirstOrDefault(x => x.ReceiptRefId == model.ReceiptSubHeadId);

            //bool? ind = null; bool? inst = null; bool? comm = null; bool? res = null; bool? house = null; bool? gh = null; bool? ga = null; bool? jal = null; bool? sal = null; bool? other = null;
            //var flag = model.Id == 1 ? inst = true : (model.Id == 2 ? comm = true : (model.Id == 3 ? res = true : (model.Id == 4 ? ind = true : (model.Id == 5 ? house = true : (model.Id == 6 ? gh = true : (model.Id == 7 ? jal = true : (model.Id == 8 ? ga = true : (model.Id == 9 ? sal = true : (other = true)))))))));

            decimal? gst = 0;
            if (TempList == null || TempList.Count == 0)
            {
                if (model.ReceiptSubHeadId == 659)
                {
                    // reverse gst
                    var amount = Math.Ceiling(model.HeadAmount.Value / (decimal)1.18);
                    if (amount % 2 > 0)
                    {
                        amount = amount + 1;
                    }
                    decimal? tax = model.HeadAmount - amount;
                    model.HeadAmount = amount;
                    gst = Math.Ceiling(tax.Value / 2);
                }
                else
                {
                    gst = Math.Ceiling(model.HeadAmount.Value * (decimal)0.09);
                }
            }
            else
            {
                var _cgstData = TempList.Where(c => c.ReceiptSubHeadId == 289).FirstOrDefault();
                if (_cgstData != null)
                {
                    if (model.ReceiptSubHeadId == 659)
                    {
                        // reverse gst
                        var amount = Math.Ceiling(model.HeadAmount.Value / (decimal)1.18);
                        if (amount % 2 > 0)
                        {
                            amount = amount + 1;
                        }
                        decimal? tax = model.HeadAmount - amount;
                        model.HeadAmount = amount;
                        gst = Math.Ceiling(tax.Value / 2);
                    }
                    else
                    {
                        gst = _cgstData.HeadAmount + (Math.Ceiling(model.HeadAmount.Value * (decimal)0.09));
                    }
                    TempList.Remove(_cgstData);
                }
                var _sgstData = TempList.Where(c => c.ReceiptSubHeadId == 290).FirstOrDefault();
                if (_sgstData != null)
                {
                    TempList.Remove(_sgstData);
                }
            }

            var cgst = new ChallanViewModel
            {
                Department_Id = model.Department_Id,
                Rid = model.Rid,
                ReceiptHeadId = 148,
                ReceiptHead = "GST",
                ReceiptSubHeadId = 289,
                ReceiptSubHead = "CGST (9%)",
                HeadAmount = gst,
                ChallanTypeId = model.ChallanTypeId,
                FilterType = "Property"
            };
            modelList.Add(cgst);
            var sgst = new ChallanViewModel
            {
                Department_Id = model.Department_Id,
                Rid = model.Rid,
                ReceiptHeadId = 148,
                ReceiptHead = "GST",
                ReceiptSubHeadId = 290,
                ReceiptSubHead = "SGST (9%)",
                HeadAmount = gst,
                ChallanTypeId = model.ChallanTypeId,
                FilterType = "Property"
            };
            modelList.Add(sgst);

            return modelList;
        }

        private Boolean IsGSTApplicableOnReceiptHead(ChallanViewModel model)
        {
            var _GST = _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>().FirstOrDefault(x => x.ReceiptRefId == model.ReceiptSubHeadId);
            if (string.IsNullOrEmpty(model.GST_No))
            {
                if (model.Department_Id == 1 && _GST.InInstitutional == true)
                {
                    return true;
                }
                else if (model.Department_Id == 2 && _GST.InCommercial == true)
                {
                    return true;
                }
                else if ((model.Department_Id == 3 || model.Department_Id == 7) && _GST.InResidential == true)
                {
                    return true;
                }
                else if (model.Department_Id == 4 && _GST.InIndustrial == true)
                {
                    return true;
                }
                else if (model.Department_Id == 5 && _GST.InHousing == true)
                {
                    return true;
                }
                else if (model.Department_Id == 6 && _GST.InGroupHousing == true)
                {
                    return true;
                }
                else if (model.Department_Id == 90 && _GST.InGeneralAdmin == true)
                {
                    return true;
                }
                else if (model.ChallanTypeId == 5 && _GST.InOther == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private List<ChallanViewModel> AddReverseGSTTempChallanCharges(ChallanViewModel model)
        {
            return null;
        }

        public ChallanViewModel GetPropertyDetailById(ChallanViewModel model)
        {
            //GetPropertyDuesById(model);
            if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByRegistrationId(model.Rid);
            }
            else if (model.ActionType == FMSConstant.NOT_REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByPropertyNo(model);
            }
            else if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 3)
            {
                model = GetPropertyDetailByAllocationId(model);
            }
            return model;
        }

        public ChallanViewModel GetPropertyDetailByConsumerId(ChallanViewModel model)
        {
            int sectorId = 0;
            string sector = model.Sector;
            bool result = int.TryParse(sector, out sectorId);
            SectorMaster SectorData = new SectorMaster();//Sector();
            if (result == true)
            {
                SectorData = !string.IsNullOrEmpty(model.Sector) ? _fMSUnitOfWork.DbSetRepository<SectorMaster>().Where(s => s.SectorName == sectorId.ToString()).FirstOrDefault() : null;
            }
            else
            {
                SectorData = !string.IsNullOrEmpty(model.Sector) ? _fMSUnitOfWork.DbSetRepository<SectorMaster>().Where(s => s.SectorName == model.Sector).FirstOrDefault() : null;
            }

            var BlockData = !string.IsNullOrEmpty(model.Block) ? _fMSUnitOfWork.DbSetRepository<BlockMaster>().Where(s => s.BlockName == model.Block).FirstOrDefault() : null;
            var data = !string.IsNullOrEmpty(model.DepartmentName) ? _fMSUnitOfWork.DbSetRepository<DepartmentMaster>().Where(s => s.DepartmentName == model.DepartmentName).FirstOrDefault() : null;
            model.Sector_Id = SectorData != null ? SectorData.SectorId : 211;
            model.Block_Id = BlockData != null ? BlockData.BlockId : 14;
            model.Department_Id = data != null ? data.DepartmentId : 0;
            return model;
        }

        private ChallanViewModel GetPropertyDetailByAllocationId(ChallanViewModel model)
        {
            //  var data = (from alot in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyAllotment>()
            //              join prop in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyMaster>() on alot.PropertyId equals prop.PropertyId
            //              join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on prop.DepartmentId equals dept.DepartmentId
            //              join prty in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on alot.PartyId equals prty.PartyId
            //              from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(c => c.DivisionId == prop.DivisionId).DefaultIfEmpty()
            //              from vzon in _fMSUnitOfWork.DbEntityContext.Set<VendingZoneMaster>().Where(c => c.VZoneId == prop.VendingZoneId).DefaultIfEmpty()
            //              from sctr in _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().Where(c => c.SectorId == prop.SectorId).DefaultIfEmpty()
            //              from blok in _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>().Where(c => c.BlockId == prop.BlockId).DefaultIfEmpty()
            //              where alot.AllocationId == model.Rid
            //              select new ChallanViewModel
            //              {
            //                  FormNumber = alot.FormNo,
            //                  ControlNo = alot.ControlNo,
            //                  Allottee = prty.PartyName,
            //                  Address = prty.CorrespondenceAddress,
            //                  Mobile_No = prty.MobileNo,
            //                  Email = prty.EmailId,
            //                  PAN = prty.PanNo,
            //                  GST_No = prty.GSTNo,
            //                  Department_Id = prop.DepartmentId,
            //                  DepartmentName = dept.DepartmentName,
            //                  Sector_Id = prop.SectorId == null ? 211 : prop.SectorId,
            //                  Sector = sctr == null ? "NA" : sctr.SectorName,
            //                  Block_Id = prop.BlockId == null ? 1 : prop.BlockId,
            //                  Block = blok == null ? "NA" : blok.BlockName,
            //                  Plot_No = vzon != null ? (vzon.VendingZone + "/" + prop.PlotNo + ",CNo:" + alot.ControlNo) : prop.PlotNo,
            //                  DivisionId = prop.DivisionId,
            //                  Division = dvzn.DivisionName,
            //                  VendingZoneId = prop.VendingZoneId,
            //                  VendingZone = vzon.VendingZone
            //              }).FirstOrDefault();

            //if(data != null)
            //  {
            //      model.ControlNo = data.ControlNo;
            //      model.Allottee = data.Allottee;
            //      model.Address = data.Address;
            //      model.Mobile_No = data.Mobile_No;
            //      model.Email = data.Email;
            //      model.PAN = data.PAN;
            //      model.GST_No = data.GST_No;
            //      model.Department_Id = data.Department_Id;
            //      model.DepartmentName = data.DepartmentName;
            //      model.Sector_Id = data.Sector_Id;
            //      model.Sector = data.Sector;
            //      model.Block_Id = data.Block_Id;
            //      model.Block = data.Block;
            //      model.Plot_No = data.Plot_No;
            //      model.DivisionId = data.DivisionId;
            //      model.Division = data.Division;
            //  }

            // return model;

            var _property = (from prop in _fMSUnitOfWork.DbEntityContext.Set<VUGeneralPropertySummary>()
                             where prop.RegistrationId == model.Rid
                             select new ChallanViewModel
                             {
                                 Rid = prop.RegistrationId,
                                 PropertyId = prop.PropertyId,
                                 Dept_Id = prop.DepartmentId,
                                 Department_Id = prop.DepartmentId,
                                 DepartmentName = prop.Department,
                                 DivisionId = prop.DivisionId,
                                 Division = prop.Division,
                                 VendingZoneId = prop.VendingZoneId,
                                 VendingZone = prop.VendingZone,
                                 ControlNo = prop.ControlNo,
                                 FormNumber = prop.FormNo,
                                 Sector_Id = prop.SectorId == null ? 211 : prop.SectorId,
                                 Sector = prop.Sector == null ? "NA" : prop.Sector,
                                 Block_Id = prop.BlockId == null ? 1 : prop.BlockId,
                                 Block = prop.Block == null ? "NA" : prop.Block,
                                 Plot_No = prop.PlotNo,
                                 Allottee = prop.PartyName,
                                 ApplicantType = prop.Gender,
                                 Address = prop.AddressII,
                                 Mobile_No = prop.MobileNo,
                                 Email = prop.EmailId,
                                 PAN = prop.PAN,
                                 GST_No = prop.GSTNo,
                                 CategoryTypeId = prop.DivisionId,
                                 CategoryName = prop.Division,
                                 PropertyTypeId = prop.CategoryId,
                                 PropertyType = prop.Category,
                                 LeaseDeedDate = prop.LeaseStartDate,
                                 AllotmentDate = prop.AllotmentDate,
                                 PossessionDate = prop.PossessionDate,
                                 FunctionalDate = prop.LeaseStartDate,
                                 IsRegistrationId = true,
                                 IsRegistered = true,
                             }).FirstOrDefault();
            return _property;
        }

        //public AllottedPropertyVM GetAllottedPropertyDetails(int allocationId)
        //{
        //    var allottedPropertyVM = new AllottedPropertyVM();
        //    var propertyVM = new PropertyVM();
        //    var _allocationDetails = GetPropertyAllocationByAllocationId(allocationId);

        //    if (_allocationDetails != null)
        //    {
        //        allottedPropertyVM.propertyAllocationVM = _allocationDetails;
        //        allottedPropertyVM.allotteDetailsVM = GetAllotteeDetailsByCustomerId(_allocationDetails.CustomerUID);
        //        allottedPropertyVM.allotteDetailsVM = GetAllotteeInfoByCustomerId(_allocationDetails.CustomerUID);

        //        if (allottedPropertyVM.propertyAllocationVM.Status == PropertyAllocationStatusType.inprocess)
        //        {
        //            allottedPropertyVM.proPaymentVM = GetPropertyPaymentDetailsByAllocationId_Requests(_allocationDetails.Allocation_UID);
        //            allottedPropertyVM.allocationPropertyRentVM = GetPropertyAllocationRentListByAllocationId_Request(allocationId).ToList();
        //            allottedPropertyVM.allocationPenalty = GetPropertyAllocationPenaltyListByAllocationId_Request(allocationId).ToList();

        //            if (allottedPropertyVM.proPaymentVM == null || allottedPropertyVM.proPaymentVM.AllocationUID == 0)
        //            {
        //                allottedPropertyVM.proPaymentVM = GetPropertyPaymentDetailsByAllocationId(_allocationDetails.Allocation_UID);
        //            }

        //            if (allottedPropertyVM.allocationPropertyRentVM == null || allottedPropertyVM.allocationPropertyRentVM.Count() == 0)
        //            {
        //                allottedPropertyVM.allocationPropertyRentVM = GetPropertyAllocationRentListByAllocationId(allocationId).ToList();
        //            }

        //            if (allottedPropertyVM.allocationPenalty == null || allottedPropertyVM.allocationPenalty.Count() == 0)
        //            {
        //                allottedPropertyVM.allocationPenalty = GetPropertyAllocationPenaltyListByAllocationId(allocationId).ToList();
        //            }
        //        }
        //        else
        //        {
        //            allottedPropertyVM.proPaymentVM = GetPropertyPaymentDetailsByAllocationId(_allocationDetails.Allocation_UID);
        //            allottedPropertyVM.allocationPropertyRentVM = GetPropertyAllocationRentListByAllocationId(allocationId).ToList();
        //            allottedPropertyVM.allocationPenalty = GetPropertyAllocationPenaltyListByAllocationId(allocationId).ToList();
        //        }

        //        if (allottedPropertyVM.propertyAllocationVM.Status == PropertyAllocationStatusType.allotted)
        //        {
        //            allottedPropertyVM.paymentScheduleVM = GetPropertyPaymentScheduleByAllocationId(allottedPropertyVM.proPaymentVM.PropPayUID);
        //        }

        //        allottedPropertyVM.projectImageVM = propertyAllocationAccessor.GetprojectImages(_allocationDetails.Allocation_UID);
        //        var propertyIdsList = new List<int>();
        //        propertyIdsList = GetAllPropertyIds(_allocationDetails.Allocation_UID);
        //        var propertyList = propertyAccessor.GetAllPropertyDetailsByPropertyIdList(propertyIdsList);
        //        var block = generalAccessor.GetAllBlocks();
        //        var sector = generalAccessor.GetAllSectors();

        //        allottedPropertyVM.propertyReportVM = (from x in propertyList.Item1
        //                                               join y in propertyList.Item2 on x.PropertyID equals y.PropertyID
        //                                               //join r in _listallocationdetails on x.PropertyID equals r.PorpertyID
        //                                               join z in block on x.BlockID equals z.BlockId
        //                                               join p in sector on x.SectorID equals p.SectorId
        //                                               select new PropertyReportVM
        //                                               {
        //                                                   PropertyID = x.PropertyID,
        //                                                   ActualArea = x.ActualArea,
        //                                                   PlotNo = y.PlotNo,
        //                                                   SectorName = p.SectorName,
        //                                                   BlockName = z.BlockName,
        //                                                   PropertyUID = y.PropertyUID
        //                                               }).ToList();

        //        if (propertyList != null)
        //        {
        //            allottedPropertyVM.propertyDetailsVM = propertyList.Item1;
        //            allottedPropertyVM.propertyMasterVM = propertyList.Item2;
        //        }

        //        allottedPropertyVM.demandLetterDataVM = propertyAllocationAccessor.GetDemandLetterNames(allocationId);
        //    }
        //    return allottedPropertyVM;
        //}

        private ChallanViewModel GetPropertyDetailByRegistrationId(int? rid)
        {
            //var allottmentMaster = GetData<AllotmentMaster>();
            //var applicationDetails = GetData<ApplicationDetail>();//.Where(x => x.isActive == 1);
            //var schemePropTrans = GetData<SchemePropTran>();
            //var DepartmentList = GetData<DepartmentMst>();

            //var detail = (from alotment in allottmentMaster
            //              join aplicant in applicationDetails on alotment.rid equals aplicant.registrationId
            //              join property in schemePropTrans on alotment.propertyId equals property.propertyId
            //              join dept in DepartmentList on alotment.departmentId equals dept.departmentId
            //              where alotment.rid == rid
            //              select new ChallanViewModel
            //              {
            //                  Rid = alotment.rid,
            //                  PropertyId = alotment.propertyId,
            //                  Department_Id = alotment.departmentId,
            //                  DepartmentName = dept.departmentName,
            //                  Sector_Id = property.sectorId,
            //                  Sector = property.sectorId == null ? string.Empty : property.SectorMst.sectorName,
            //                  Block_Id = property.blockId,
            //                  Block = property.blockId == null ? string.Empty : property.BlockMst.blockName,
            //                  Plot_No = property.propertyNo,
            //                  Allottee = aplicant.tGender == RegistationType.Company ? (string.IsNullOrEmpty(aplicant.T_Company_Name) ? aplicant.tFirstName : aplicant.T_Company_Name) : aplicant.tFirstName + " " + (string.IsNullOrEmpty(aplicant.tMiddleName) ? string.Empty : aplicant.tMiddleName + " ") + aplicant.tLastName,
            //                  ApplicantType = aplicant.tGender,
            //                  Address = aplicant.tCorrespondanceAdd,
            //                  Mobile_No = aplicant.tMobileNumber,
            //                  Email = aplicant.tEmail,
            //                  PAN = aplicant.tPan,
            //                  GST_No = aplicant.tGSTNo,
            //                  //LeaseDeedDate = _pIMSUnitOfWork.DbSetRepository<RegistryDetail>().Where(r=>r.Rid==alotment.rid).FirstOrDefault().RegistryDoneDate
            //              }).FirstOrDefault();
            //if (detail != null)
            //{
            //    var functional = GetData<FunctionalDetail>().Where(f => f.Rid == detail.Rid).ToList().OrderByDescending(o => o.RequestNo).FirstOrDefault();
            //    detail.IsPropertyFunctional = functional != null ? true : false;
            //    var mortgage = GetData<MortgageDetail>().Where(m => m.RID == detail.Rid).ToList().OrderByDescending(o => o.RequestNo).FirstOrDefault();
            //    detail.IsMortgaged = mortgage != null ? true : false;
            //    var leaserent = GetData<LeaseRentPayment>().FirstOrDefault(l => l.RegistrationId == detail.Rid && l.IsOneTimeLeasePaid == true);
            //    detail.IsOneTimeLeasePaid = leaserent != null ? true : false;
            //    detail.IsTotalPremiumPaid = false;
            //    var leaseDeed = GetData<RegistryDetail>().FirstOrDefault(r => r.Rid == detail.Rid);
            //    detail.IsLeaseDeadDone = leaseDeed != null ? true : false;
            //    detail.LeaseDeedDate = leaseDeed != null ? leaseDeed.RegistryDoneDate : null;

            //    //PropertyAllotteeViewModel allottee = _pIMSUnitOfWork._context.Database.SqlQuery<PropertyAllotteeViewModel>("select * from ApplicationDetails where registrationId="+detail.Rid);
            //    //detail.GST_No = allottee != null ? allottee.tGSTNo : null;
            //}
            //return detail;

            var detail = (from alotment in _pIMSUnitOfWork.DbEntityContext.Set<AllotmentMaster>()
                          join aplicant in _pIMSUnitOfWork.DbEntityContext.Set<ApplicationDetail>() on alotment.rid equals aplicant.registrationId
                          join property in _pIMSUnitOfWork.DbEntityContext.Set<SchemePropTran>() on alotment.propertyId equals property.propertyId
                          join dept in _pIMSUnitOfWork.DbEntityContext.Set<DepartmentMst>() on alotment.departmentId equals dept.departmentId
                          where alotment.rid == rid
                          select new ChallanViewModel
                          {
                              Rid = alotment.rid,
                              PropertyId = alotment.propertyId,
                              Department_Id = alotment.departmentId,
                              DepartmentName = dept.departmentName,
                              Sector_Id = property.sectorId,
                              Sector = property.sectorId == null ? string.Empty : property.SectorMst.sectorName,
                              Block_Id = property.blockId,
                              Block = property.blockId == null ? string.Empty : property.BlockMst.blockName,
                              Plot_No = property.propertyNo,
                              Allottee = aplicant.tGender == RegistationType.Company ? (string.IsNullOrEmpty(aplicant.T_Company_Name) ? aplicant.tFirstName : aplicant.T_Company_Name) : aplicant.tFirstName + " " + (string.IsNullOrEmpty(aplicant.tMiddleName) ? string.Empty : aplicant.tMiddleName + " ") + aplicant.tLastName,
                              ApplicantType = aplicant.tGender,
                              Address = aplicant.tCorrespondanceAdd,
                              Mobile_No = aplicant.tMobileNumber,
                              Email = aplicant.tEmail,
                              PAN = aplicant.tPan,
                              GST_No = aplicant.tGSTNo,
                              LeaseDeedDate = null,
                              AllotmentDate = null,
                              PossessionDate = null,
                              FunctionalDate = null,
                              IsRegistered = true
                          }).FirstOrDefault();
            return detail;

            //var _property = (from prop in _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>()
            //                 where prop.RegistrationId == rid
            //                 select new ChallanViewModel
            //                 {
            //                     Rid = prop.RegistrationId,
            //                     PropertyId = prop.PropertyId,
            //                     Dept_Id = prop.DepartmentId,
            //                     Department_Id = prop.DepartmentId,
            //                     DepartmentName = prop.Department,
            //                     Sector_Id = prop.SectorId,
            //                     Sector = prop.SectorName,
            //                     Block_Id = prop.BlockId,
            //                     Block = prop.BlockName,
            //                     Plot_No = prop.PlotNo,
            //                     Allottee = prop.AllotteeName,
            //                     ApplicantType = prop.Gender,
            //                     Address = prop.AllotteeAddress,
            //                     Mobile_No = prop.MobileNo,
            //                     Email = prop.Email,
            //                     PAN = prop.PAN,
            //                     GST_No = prop.GSTNo,
            //                     LeaseDeedDate = prop.LeaseDeedDate,
            //                     AllotmentDate = prop.AllotmentDate,
            //                     PossessionDate = prop.PossessionDate,
            //                     FunctionalDate = prop.FunctionalDate,
            //                     IsRegistered = true
            //                 }).FirstOrDefault();
            //return _property;

        }

        private ChallanViewModel GetPropertyDetailByPropertyNo(ChallanViewModel model)
        {
            //var allottmentMaster = GetData<AllotmentMaster>();
            //var applicationDetails = GetData<ApplicationDetail>();//.Where(x => x.isActive == 1);
            //var schemePropTrans = GetData<SchemePropTran>();
            //var DepartmentList = GetData<DepartmentMst>();
            //var detail = (from property in schemePropTrans
            //              from alotment in allottmentMaster.Where(a => a.propertyId == property.propertyId).DefaultIfEmpty()
            //              from aplicant in applicationDetails.Where(r => r.registrationId == alotment.rid).DefaultIfEmpty()
            //              join dept in DepartmentList on alotment.departmentId equals dept.departmentId
            //              where property.sectorId == model.Sector_Id
            //              && (model.Block_Id == null || property.blockId == model.Block_Id)
            //              && property.propertyNo == model.Plot_No && (alotment == null || alotment.isActive == 1)
            //              select new ChallanViewModel
            //              {
            //                  Rid = alotment.rid,
            //                  PropertyId = alotment.propertyId,
            //                  Department_Id = alotment.departmentId,
            //                  DepartmentName = dept.departmentName,
            //                  Sector_Id = property.sectorId,
            //                  Sector = property.sectorId == null ? string.Empty : property.SectorMst.sectorName,
            //                  Block_Id = property.blockId,
            //                  Block = property.blockId == null ? string.Empty : property.BlockMst.blockName,
            //                  Plot_No = property.propertyNo,
            //                  Allottee = aplicant.tGender == RegistationType.Company ? (string.IsNullOrEmpty(aplicant.T_Company_Name) ? aplicant.tFirstName : aplicant.T_Company_Name) : aplicant.tFirstName + " " + (string.IsNullOrEmpty(aplicant.tMiddleName) ? string.Empty : aplicant.tMiddleName + " ") + aplicant.tLastName,
            //                  ApplicantType = aplicant.tGender,
            //                  Address = aplicant.tCorrespondanceAdd,
            //                  Mobile_No = aplicant.tMobileNumber,
            //                  Email = aplicant.tEmail,
            //                  PAN = aplicant.tPan,
            //                  GST_No = aplicant.tGSTNo
            //              }).FirstOrDefault();
            //return detail;

            var _property = (from prop in _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>()
                             where (model.Rid == null || prop.RegistrationId == model.Rid)
                             && prop.SectorId == model.Sector_Id
                             && (model.Block_Id == null || prop.BlockId == model.Block_Id)
                             && prop.PlotNo.Trim() == model.Plot_No.Trim()
                             select new ChallanViewModel
                             {
                                 Rid = prop.RegistrationId,
                                 PropertyId = prop.PropertyId,
                                 Dept_Id = prop.DepartmentId,
                                 Department_Id = prop.DepartmentId,
                                 DepartmentName = prop.Department,
                                 Sector_Id = prop.SectorId,
                                 Sector = prop.SectorName,
                                 Block_Id = prop.BlockId,
                                 Block = prop.BlockName,
                                 Plot_No = prop.PlotNo,
                                 Allottee = prop.AllotteeName,
                                 ApplicantType = prop.Gender,
                                 Address = prop.AllotteeAddress,
                                 Mobile_No = prop.MobileNo,
                                 Email = prop.Email,
                                 PAN = prop.PAN,
                                 GST_No = prop.GSTNo,
                                 LeaseDeedDate = prop.LeaseDeedDate,
                                 AllotmentDate = prop.AllotmentDate,
                                 PossessionDate = prop.PossessionDate,
                                 FunctionalDate = prop.FunctionalDate,
                                 IsRegistered = false,
                                 IsRegistrationId = false
                             }).FirstOrDefault();
            return _property;
        }

        public BranchMasterVM GetBankAccountDetailById(ChallanViewModel model)
        {
            var branchMast = GetDataFMS<BranchMaster>();
            var data = new BranchMasterVM();
            if (model.FilterType == "bank")
            {
                if (model.ChallanTypeId == 5)
                {
                    List<ChallanViewModel> tempdataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                    if (tempdataList != null)
                    {
                        if (tempdataList[0].ReceiptSubHeadId == 257)
                        {
                            data = (from branch in branchMast
                                    where branch.bankId == model.Bank_Id && branch.IsActive == true && branch.Is_NGT == true
                                    select new BranchMasterVM
                                    {
                                        //FilterType = "AccountNo",
                                        bankId = branch.bankId,
                                        branchId = branch.branchId,
                                        branchName = branch.branchName,
                                        accountNumber = branch.accountNumber,
                                        IFSCcode = branch.IFSCcode,
                                        Prefix = branch.Prefix,
                                        FixedAccountNumber = branch.FixedAccountNumber,
                                        OnlineChallanText = branch.OnlineChallanText,
                                        OfflineChallanText = branch.OfflineChallanText
                                    }).FirstOrDefault();
                        }
                        else
                        {
                            data = (from branch in branchMast
                                    where branch.bankId == model.Bank_Id && branch.IsActive == true && branch.BranchType == "Debit"
                                    select new BranchMasterVM
                                    {
                                        //FilterType = "AccountNo",
                                        bankId = branch.bankId,
                                        branchId = branch.branchId,
                                        branchName = branch.branchName,
                                        accountNumber = branch.accountNumber,
                                        IFSCcode = branch.IFSCcode,
                                        Prefix = branch.Prefix,
                                        FixedAccountNumber = branch.FixedAccountNumber,
                                        OnlineChallanText = branch.OnlineChallanText,
                                        OfflineChallanText = branch.OfflineChallanText
                                    }).FirstOrDefault();
                        }
                    }
                }
                else
                {
                    try
                    {
                        data = (from branch in branchMast
                                where branch.bankId == model.Bank_Id && branch.IsActive == true && branch.BranchType == "Debit"
                                select new BranchMasterVM
                                {
                                    //FilterType = "AccountNo",
                                    bankId = branch.bankId,
                                    branchId = branch.branchId,
                                    branchName = branch.branchName,
                                    accountNumber = branch.accountNumber,
                                    IFSCcode = branch.IFSCcode,
                                    Prefix = branch.Prefix,
                                    FixedAccountNumber = branch.FixedAccountNumber,
                                    OnlineChallanText = branch.OnlineChallanText,
                                    OfflineChallanText = branch.OfflineChallanText
                                }).FirstOrDefault();
                    }
                    catch (Exception e)
                    {
                        throw e;
                    }

                }
            }
            else
            {
                data = (from branch in branchMast
                        where branch.bankId == model.Bank_Id && branch.branchId == model.Branch_Id && branch.IsActive == true
                        select new BranchMasterVM
                        {
                            //FilterType = "AccountNo",
                            bankId = branch.bankId,
                            branchId = branch.branchId,
                            branchName = branch.branchName,
                            accountNumber = branch.accountNumber,
                            IFSCcode = branch.IFSCcode,
                            Prefix = branch.Prefix,
                            FixedAccountNumber = branch.FixedAccountNumber,
                            OnlineChallanText = branch.OnlineChallanText,
                            OfflineChallanText = branch.OfflineChallanText
                        }).FirstOrDefault();
            }
            return data;
        }

        public int CheckChallanSessionDataById(ChallanViewModel model)
        {
            int flag = ReturnType.None;
            List<ChallanViewModel> tempdata = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            if (tempdata == null || tempdata.Count == 0)
            {
                return flag;
            }
            else
            {
                if (tempdata.FirstOrDefault().Rid == model.Rid)
                {
                    return flag = ReturnType.Exist;
                }
                else
                {
                    return flag = ReturnType.NotExist;
                }
            }
        }

        public EmployeeDetailsVM GetEmployeeDetailsById(int empId)
        {
            //var empData = GetDataFMS<EmployeeDetail>().Where(m => m.EMP_ID == empId && m.STATUS == 1).FirstOrDefault();
            //EmployeeDetailsVM model = new EmployeeDetailsVM();
            //if (empData != null)
            //{
            //    model.EMP_FULLNAME = empData.EMP_NAME;
            //    model.DEPT_NAME = "Salary & Bill";
            //    model.DepartmentId = 30;
            //}

            var _Emp = _fMSUnitOfWork.DbEntityContext.Set<EmployeeMaster>().FirstOrDefault(x => x.EmployeeId == empId);

            //var model = mapper.Map<List<EmployeeMasterVM>>(_Emp);

            var empData = GetDataFMS<EmployeeMaster>().Where(m => m.EmployeeId == empId && m.StatusId == 1).FirstOrDefault();
            EmployeeDetailsVM model = new EmployeeDetailsVM();
            if (empData != null)
            {
                model.EMP_FULLNAME = empData.EmployeeName;
                model.DEPT_NAME = empData.Department;
                model.DepartmentId = empData.DepartmentId;
            }
            return model;
        }

        public DataSourceResult GetEmployeeList(DataSourceRequest request)
        {
            //var empList = GetDataFMS<EmployeeDetail>().Where(s => s.STATUS == 1);
            //var list = (from emp in empList
            //            select new DropDownListVM
            //            {
            //                Text = emp.EMP_NAME,
            //                EmpId = emp.EMP_ID,
            //                Id = 0
            //            });
            var empList = GetDataFMS<EmployeeMaster>().Where(s => s.StatusId == 1);
            var list = (from emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeMaster>()
                        where emp.StatusId == 1
                        select new DropDownListVM
                        {
                            Text = emp.EmployeeId.ToString(),
                            EmpId = emp.EmployeeId,
                            Id = emp.EmployeeId
                        });
            return list.ToDataSourceResult(request);
        }

        public decimal GetTotalAmount(decimal? amount)
        {
            decimal totalAmount = 0;
            totalAmount = (decimal)(totalAmount + amount);
            List<ChallanViewModel> dataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            if (dataList != null)
            {
                if (dataList.Count > 0)
                {
                    foreach (var data in dataList)
                    {
                        if (data.ChallanTypeId == 4)
                        {
                            totalAmount = (decimal)(totalAmount + data.HeadAmount);
                        }
                    }
                }
            }
            return totalAmount;
        }

        public DataSourceResult GetTempChallanChargesForEmployee(DataSourceRequest request)
        {
            return null;
        }

        public ChallanViewModel SaveTempChallanChargeDetailForEmployee(ChallanViewModel model)
        {
            model.ReturnTypeId = ReturnType.None;
            return model;
        }

        public ChallanViewModel SaveChallanDetailsForEmployee(ChallanViewModel model)
        {
            return model;
        }

        public DataSourceResult GetRegistrationIdListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            if (model.FilterType == "RID" || model.TypeId == 1 || model.TypeId == 2)
            {
                var ridList = (from alotment in _pIMSUnitOfWork.DbEntityContext.Set<AllotmentMaster>()
                               where alotment.isActive == 1 && (model.Id == 0 || alotment.rid == model.Id)
                               select new DropDownListVM
                               {
                                   Id = alotment.rid,
                                   Text = alotment.rid.ToString(),
                                   Value = alotment.rid.ToString()
                               });
                return ridList.ToDataSourceResult(request);
            }
            else if (model.FilterType == "Employee" || model.TypeId == 4)
            {
                //var empList = GetDataFMS<EmployeeMaster>().Where(s => s.StatusId == 1);
                var list = (from emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>()
                            where emp.StatusId == 1 && (model.Id == 00 || emp.EmployeeId == model.Id)
                            select new DropDownListVM
                            {
                                Text = emp.EmployeeId.ToString(),
                                Value = emp.EmployeeId.ToString(),
                                Id = emp.EmployeeId
                            }).ToList();

                return list.ToDataSourceResult(request);
            }
            else if (model.FilterType == "GA" || model.TypeId == 3)
            {
                var list = (from alot in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyAllotment>()
                            where (model.Id == 0 || alot.AllocationId == model.Id)
                            select new DropDownListVM
                            {
                                Text = alot.AllocationId.ToString(),
                                Value = alot.AllocationId.ToString(),
                                Id = alot.AllocationId
                            });
                return list.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
        }

       
        public ChallanViewModel TempCalculationForPartialChallan(ChallanViewModel model)
        {
            if (model.ChallanTypeId == 1)
            {
                model = TempCalculationForPropertyPartialChallan(model);
            }
            if (model.ChallanTypeId == 2)
            {
                model = TempCalculationForJalPartialChallan(model);
            }
            if (model.ChallanTypeId == 3)
            {
                model = TempCalculationForGAPartialChallan(model);
            }
            return model;
        }

        //Property
        //private ChallanViewModel TempCalculationForPropertyPartialChallan(ChallanViewModel model)
        //{
        //    if (model.PartialAmount != null && model.PartialAmount > 0 && model.IsPartialChallan == true)
        //    {
        //        int lrac = 0, lric = 0, pac = 0, pic = 0;
        //        bool IsLessThanZero = false;
        //        decimal? partialAmount = model.PartialAmount;
        //        List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
        //        if (sessionDuesList != null && sessionDuesList.Count > 0)
        //        {
        //            var leaserent = sessionDuesList.Where(r => r.IsLeaserentPaid == false).FirstOrDefault();
        //            if (leaserent != null)
        //            {
        //                //ReceiptHeadId = 30, ReceiptHead = "INTEREST ON LEASE RENT", ReceiptSubHeadId = 9, ReceiptSubHead = "INTEREST ON LEASE RENT",
        //                var lrinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 30 && l.ReceiptSubHeadId == 9).FirstOrDefault();
        //                if (lrinterest != null && lrinterest.HeadAmount >= 0)
        //                {
        //                    if (IsLessThanZero == false)
        //                    {
        //                        partialAmount = partialAmount - ((lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount);
        //                        //partialAmount = partialAmount - lrinterest.HeadAmount;

        //                        if (partialAmount >= 0)
        //                        {
        //                            //sessionDuesList[lrinterest.Id].Amount = sessionDuesList[lrinterest.Id].HeadAmount;
        //                            sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
        //                            sessionDuesList[lrinterest.Id].HeadAmount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
        //                            lric++;
        //                        }
        //                        else if (partialAmount < 0)
        //                        {
        //                            decimal? pylr = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
        //                            var plr = decimal.Add(pylr.Value, partialAmount.Value);
        //                            //sessionDuesList[lrinterest.Id].Amount = sessionDuesList[lrinterest.Id].HeadAmount;
        //                            sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
        //                            sessionDuesList[lrinterest.Id].HeadAmount = plr <= 0 ? 0 : plr;
        //                            lric++;
        //                            IsLessThanZero = true;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //sessionDuesList[lrinterest.Id].Amount = sessionDuesList[lrinterest.Id].HeadAmount;
        //                        sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
        //                        sessionDuesList[lrinterest.Id].HeadAmount = 0;
        //                        //if (lric == 0) sessionDuesList.Remove(lrinterest);
        //                    }
        //                }

        //                //ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT",
        //                var lramount = sessionDuesList.Where(l => l.ReceiptHeadId == 8 && l.ReceiptSubHeadId == 1).FirstOrDefault();
        //                if (lramount != null && lramount.HeadAmount >= 0)
        //                {
        //                    if (IsLessThanZero == false)
        //                    {
        //                        partialAmount = partialAmount - ((lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount);
        //                        if (partialAmount >= 0)
        //                        {
        //                            //sessionDuesList[lramount.Id].Amount = sessionDuesList[lramount.Id].HeadAmount;
        //                            sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
        //                            sessionDuesList[lramount.Id].HeadAmount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
        //                            lrac++;
        //                        }
        //                        else if (partialAmount < 0)
        //                        {
        //                            decimal? pylra = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
        //                            var plra = decimal.Add(pylra.Value, partialAmount.Value);
        //                            //sessionDuesList[lramount.Id].Amount = sessionDuesList[lramount.Id].HeadAmount;
        //                            sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
        //                            sessionDuesList[lramount.Id].HeadAmount = plra <= 0 ? 0 : plra;
        //                            lrac++;
        //                            IsLessThanZero = true;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //sessionDuesList[lramount.Id].Amount = sessionDuesList[lramount.Id].HeadAmount;
        //                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
        //                        sessionDuesList[lramount.Id].HeadAmount = 0;
        //                        //if (lrac == 0) sessionDuesList.Remove(lramount);
        //                    }
        //                }
        //            }

        //            var installment = sessionDuesList.Where(i => i.IsInstallmentPaid == false).FirstOrDefault();
        //            if (installment != null)
        //            {
        //                //ReceiptHeadId = 24, ReceiptHead = "INTEREST ON INSTALLMENT", ReceiptSubHeadId = 7, ReceiptSubHead = "INTEREST ON INSTALLMENT",
        //                var pinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 24 && l.ReceiptSubHeadId == 7).FirstOrDefault();
        //                if (pinterest != null && pinterest.HeadAmount >= 0)
        //                {
        //                    if (IsLessThanZero == false)
        //                    {
        //                        partialAmount = partialAmount - ((pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount);
        //                        if (partialAmount >= 0)
        //                        {
        //                            //sessionDuesList[pinterest.Id].Amount = sessionDuesList[pinterest.Id].HeadAmount;
        //                            sessionDuesList[pinterest.Id].Amount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
        //                            sessionDuesList[pinterest.Id].HeadAmount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
        //                            pic++;
        //                        }
        //                        else if (partialAmount < 0)
        //                        {
        //                            decimal? pyintr = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
        //                            var iintr = decimal.Add(pyintr.Value, partialAmount.Value);
        //                            //sessionDuesList[pinterest.Id].Amount = sessionDuesList[pinterest.Id].HeadAmount;
        //                            sessionDuesList[pinterest.Id].Amount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
        //                            sessionDuesList[pinterest.Id].HeadAmount = iintr <= 0 ? 0 : iintr;
        //                            pic++;
        //                            IsLessThanZero = true;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //sessionDuesList[pinterest.Id].Amount = sessionDuesList[pinterest.Id].HeadAmount;
        //                        sessionDuesList[pinterest.Id].Amount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
        //                        sessionDuesList[pinterest.Id].HeadAmount = 0;
        //                        //if (pic == 0) sessionDuesList.Remove(pinterest);
        //                    }

        //                }

        //                //ReceiptHeadId = 1, ReceiptHead = "OLD ALLOTMENT", ReceiptSubHeadId = 1, ReceiptSubHead = "NORMAL INSTALLMENT"
        //                var pamount = sessionDuesList.Where(l => l.ReceiptHeadId == 1 && l.ReceiptSubHeadId == 1).FirstOrDefault();
        //                if (pamount != null && pamount.HeadAmount >= 0)
        //                {
        //                    if (IsLessThanZero == false)
        //                    {
        //                        partialAmount = partialAmount - ((pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount);
        //                        if (partialAmount >= 0)
        //                        {
        //                            //sessionDuesList[pamount.Id].Amount = sessionDuesList[pamount.Id].HeadAmount;
        //                            sessionDuesList[pamount.Id].Amount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
        //                            sessionDuesList[pamount.Id].HeadAmount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
        //                            pac++;
        //                        }
        //                        else if (partialAmount < 0)
        //                        {
        //                            decimal? pyamt = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
        //                            var iinst = decimal.Add(pyamt.Value, partialAmount.Value);
        //                            //sessionDuesList[pamount.Id].Amount = sessionDuesList[pamount.Id].HeadAmount;
        //                            sessionDuesList[pamount.Id].Amount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
        //                            sessionDuesList[pamount.Id].HeadAmount = iinst <= 0 ? 0 : iinst;
        //                            pac++;
        //                            IsLessThanZero = true;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //if (pac == 0) sessionDuesList.Remove(pamount);
        //                        //sessionDuesList[pamount.Id].Amount = sessionDuesList[pamount.Id].HeadAmount;
        //                        sessionDuesList[pamount.Id].Amount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
        //                        sessionDuesList[pamount.Id].HeadAmount = 0;
        //                    }
        //                }
        //            }
        //            model.IsDuesExist = true;
        //        }
        //    }
        //    else
        //    {
        //        List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
        //        if (sessionDuesList != null && sessionDuesList.Count > 0)
        //        {
        //            var leaserent = sessionDuesList.Where(r => r.IsLeaserentPaid == false).FirstOrDefault();
        //            if (leaserent != null)
        //            {
        //                //ReceiptHeadId = 30, ReceiptHead = "INTEREST ON LEASE RENT", ReceiptSubHeadId = 9, ReceiptSubHead = "INTEREST ON LEASE RENT",
        //                var lrinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 30 && l.ReceiptSubHeadId == 9).FirstOrDefault();
        //                if (lrinterest != null && lrinterest.IsDuesExist == true)
        //                {
        //                    sessionDuesList[lrinterest.Id].HeadAmount = lrinterest.Amount;
        //                }
        //                //ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT",
        //                var lramount = sessionDuesList.Where(l => l.ReceiptHeadId == 8 && l.ReceiptSubHeadId == 1).FirstOrDefault();
        //                if (lramount != null && lramount.IsDuesExist == true)
        //                {
        //                    sessionDuesList[lramount.Id].HeadAmount = lramount.Amount;
        //                }
        //            }

        //            var installment = sessionDuesList.Where(i => i.IsInstallmentPaid == false).FirstOrDefault();
        //            if (installment != null)
        //            {
        //                //ReceiptHeadId = 24, ReceiptHead = "INTEREST ON INSTALLMENT", ReceiptSubHeadId = 7, ReceiptSubHead = "INTEREST ON INSTALLMENT",
        //                var pinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 24 && l.ReceiptSubHeadId == 7).FirstOrDefault();
        //                if (pinterest != null && pinterest.IsDuesExist == true)
        //                {
        //                    sessionDuesList[pinterest.Id].HeadAmount = pinterest.Amount;
        //                }
        //                //ReceiptHeadId = 1, ReceiptHead = "OLD ALLOTMENT", ReceiptSubHeadId = 1, ReceiptSubHead = "NORMAL INSTALLMENT"
        //                var pamount = sessionDuesList.Where(l => l.ReceiptHeadId == 1 && l.ReceiptSubHeadId == 1).FirstOrDefault();
        //                if (pamount != null && pamount.IsDuesExist == true)
        //                {
        //                    sessionDuesList[pamount.Id].HeadAmount = pamount.Amount;
        //                }
        //            }
        //        }
        //        model.IsDuesExist = true;
        //    }
        //    return model;
        //}

        //General Admin

        //Property
        private ChallanViewModel TempCalculationForPropertyPartialChallan(ChallanViewModel model)
        {
            if (model.PartialAmount != null && model.PartialAmount > 0 && model.IsPartialChallan == true)
            {
                bool IsLessThanZero = false;
                decimal? partialAmount = model.PartialAmount;
                List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                var regId = sessionDuesList.FirstOrDefault().Rid;
                var propertyTypeId = _pIMSUnitOfWork.DbSetRepository<AllotmentMaster>().FirstOrDefault(a => a.rid == regId).departmentId;
                if (sessionDuesList != null && sessionDuesList.Count > 0)
                {
                    //Lease rent penal interest
                    var leaserent = sessionDuesList.Where(r => r.IsLeaserentPaid == false).FirstOrDefault();
                    if (leaserent != null)
                    {
                        //ReceiptHeadId = 30, ReceiptHead = "INTEREST ON LEASE RENT", ReceiptSubHeadId = 9, ReceiptSubHead = "INTEREST ON LEASE RENT",
                        var lrinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 30 && l.ReceiptSubHeadId == 9).FirstOrDefault();
                        if (lrinterest != null && lrinterest.Amount >= 0)
                        {
                            if (IsLessThanZero == false)
                            {
                                partialAmount = partialAmount - ((lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount);

                                if (partialAmount >= 0)
                                {
                                    sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                    sessionDuesList[lrinterest.Id].HeadAmount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                }
                                else if (partialAmount < 0)
                                {
                                    decimal? pylr = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                    var plr = decimal.Add(pylr.Value, partialAmount.Value);

                                    sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                    sessionDuesList[lrinterest.Id].HeadAmount = plr <= 0 ? 0 : plr;

                                    IsLessThanZero = true;
                                }

                            }
                            else
                            {
                                sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                sessionDuesList[lrinterest.Id].HeadAmount = 0;
                            }
                        }
                    }
                    //Installment penal interest
                    var installment = sessionDuesList.Where(i => i.IsInstallmentPaid == false).FirstOrDefault();
                    if (installment != null)
                    {
                        //ReceiptHeadId = 24, ReceiptHead = "INTEREST ON INSTALLMENT", ReceiptSubHeadId = 7, ReceiptSubHead = "PENAL INTEREST ON INSTALLMENT",
                        var pinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 24 && l.ReceiptSubHeadId == 7).FirstOrDefault();
                        if (pinterest != null && pinterest.Amount >= 0)
                        {
                            if (IsLessThanZero == false)
                            {
                                partialAmount = partialAmount - ((pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount);
                                if (partialAmount >= 0)
                                {
                                    sessionDuesList[pinterest.Id].Amount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
                                    sessionDuesList[pinterest.Id].HeadAmount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
                                }
                                else if (partialAmount < 0)
                                {
                                    decimal? pyintr = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
                                    var iintr = decimal.Add(pyintr.Value, partialAmount.Value);

                                    sessionDuesList[pinterest.Id].Amount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
                                    sessionDuesList[pinterest.Id].HeadAmount = iintr <= 0 ? 0 : iintr;

                                    IsLessThanZero = true;
                                }
                            }
                            else
                            {
                                sessionDuesList[pinterest.Id].Amount = (pinterest.Amount != null && pinterest.Amount > 0) ? pinterest.Amount : pinterest.HeadAmount;
                                sessionDuesList[pinterest.Id].HeadAmount = 0;
                            }
                        }
                    }
                    //Leaserent premium and gst
                    if (leaserent != null)
                    {
                        //ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT",
                        var lramount = sessionDuesList.Where(l => l.ReceiptHeadId == 8 && l.ReceiptSubHeadId == 1).FirstOrDefault();
                        var rentgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 401).FirstOrDefault();
                        var rentsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 402).FirstOrDefault();
                        var rentgst2 = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 402).FirstOrDefault();
                        if (lramount != null && lramount.Amount > 0) // && model.IsAllotteeGST == false
                        {
                            if (IsLessThanZero == false)
                            {
                                if (model.IsAllotteeGST == false && (propertyTypeId != 5 && propertyTypeId != 3 && propertyTypeId != 7))
                                {
                                    var lramt = sessionDuesList.Where(l => l.ReceiptHeadId == 8 && l.ReceiptSubHeadId == 1).FirstOrDefault();
                                    decimal lrgst = decimal.Add(rentgst.Amount.Value, rentgst2.Amount.Value);
                                    decimal lrtotal = decimal.Add(lramt.Amount.Value, lrgst);
                                    //partialAmount = partialAmount - ((rentgst.Amount != null && rentgst.Amount > 0) ? rentgst.Amount : rentgst.HeadAmount);
                                    if (partialAmount.Value >= lrtotal)
                                    {
                                        sessionDuesList[rentgst.Id].Amount = (rentgst.Amount != null && rentgst.Amount > 0) ? rentgst.Amount : rentgst.HeadAmount;
                                        sessionDuesList[rentgst.Id].HeadAmount = (rentgst.Amount != null && rentgst.Amount > 0) ? rentgst.Amount : rentgst.HeadAmount;

                                        sessionDuesList[rentgst2.Id].Amount = (rentgst2.Amount != null && rentgst2.Amount > 0) ? rentgst2.Amount : rentgst2.HeadAmount;
                                        sessionDuesList[rentgst2.Id].HeadAmount = (rentgst2.Amount != null && rentgst2.Amount > 0) ? rentgst2.Amount : rentgst2.HeadAmount;

                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;

                                        partialAmount = partialAmount - lrtotal;
                                    }
                                    else if (partialAmount.Value < lrtotal && partialAmount > 0)
                                    {
                                        //decimal? newlramt = decimal.Multiply(partialAmount.Value, (100 / 118));
                                        decimal? newlrgst = decimal.Ceiling(decimal.Subtract(partialAmount.Value, (partialAmount.Value * 100 / 118)));
                                        decimal newlgst = decimal.Ceiling(newlrgst.Value / 2);
                                        decimal? newlramt = decimal.Subtract(partialAmount.Value, (newlgst * 2));

                                        sessionDuesList[rentgst.Id].Amount = (rentgst.Amount != null && rentgst.Amount > 0) ? rentgst.Amount : rentgst.HeadAmount;
                                        sessionDuesList[rentgst.Id].HeadAmount = newlgst;

                                        sessionDuesList[rentgst2.Id].Amount = (rentgst2.Amount != null && rentgst2.Amount > 0) ? rentgst2.Amount : rentgst2.HeadAmount;
                                        sessionDuesList[rentgst2.Id].HeadAmount = newlgst;

                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = newlramt;
                                        IsLessThanZero = true;
                                    }
                                    else if (partialAmount == 0)
                                    {
                                        sessionDuesList[rentgst.Id].HeadAmount = 0;
                                        sessionDuesList[rentgst2.Id].HeadAmount = 0;
                                        sessionDuesList[lramount.Id].HeadAmount = 0;
                                    }
                                }
                                else
                                {
                                    partialAmount = partialAmount - ((lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount);
                                    if (partialAmount >= 0)
                                    {
                                        //sessionDuesList[lramount.Id].Amount = sessionDuesList[lramount.Id].HeadAmount;
                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                    }
                                    else if (partialAmount < 0)
                                    {
                                        decimal? pylra = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        var plra = decimal.Add(pylra.Value, partialAmount.Value);
                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = plra <= 0 ? 0 : plra;

                                        IsLessThanZero = true;
                                    }
                                }

                            }
                            else
                            {
                                if (rentgst != null) sessionDuesList[rentgst.Id].HeadAmount = 0;
                                if (rentgst2 != null) sessionDuesList[rentgst2.Id].HeadAmount = 0;
                                if (lramount != null) sessionDuesList[lramount.Id].HeadAmount = 0;
                                //sessionDuesList[rentgst.Id].HeadAmount = 0;
                                //sessionDuesList[rentgst2.Id].HeadAmount = 0;
                                //sessionDuesList[lramount.Id].HeadAmount = 0;
                            }
                        }

                    }

                    //installment premium and GST
                    if (installment != null)
                    {
                        //ReceiptHeadId = 1, ReceiptHead = "OLD ALLOTMENT", ReceiptSubHeadId = 1, ReceiptSubHead = "NORMAL INSTALLMENT"
                        var pamount = sessionDuesList.Where(l => l.ReceiptHeadId == 1 && l.ReceiptSubHeadId == 1).FirstOrDefault();
                        var installmentcgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 289).FirstOrDefault();
                        var installmentsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 290).FirstOrDefault();
                        if (pamount != null && pamount.Amount > 0) // && model.IsAllotteeGST == false
                        {
                            if (IsLessThanZero == false)
                            {
                                if (model.IsAllotteeGST == false && propertyTypeId == 0)//(propertyTypeId != 5 && propertyTypeId != 3 && propertyTypeId != 7))
                                {
                                    //partialAmount = partialAmount - ((installmentcgst.Amount != null && installmentcgst.Amount > 0) ? installmentcgst.Amount : installmentcgst.HeadAmount);
                                    decimal installmentgst = decimal.Add(installmentcgst.Amount.Value, installmentsgst.Amount.Value);
                                    decimal installmenttotal = decimal.Add(installmentgst, pamount.Amount.Value);
                                    if (partialAmount >= installmenttotal)
                                    {
                                        sessionDuesList[installmentcgst.Id].Amount = (installmentcgst.Amount != null && installmentcgst.Amount > 0) ? installmentcgst.Amount : installmentcgst.HeadAmount;
                                        sessionDuesList[installmentcgst.Id].HeadAmount = (installmentcgst.Amount != null && installmentcgst.Amount > 0) ? installmentcgst.Amount : installmentcgst.HeadAmount;

                                        sessionDuesList[installmentsgst.Id].Amount = (installmentsgst.Amount != null && installmentsgst.Amount > 0) ? installmentsgst.Amount : installmentsgst.HeadAmount;
                                        sessionDuesList[installmentsgst.Id].HeadAmount = (installmentsgst.Amount != null && installmentsgst.Amount > 0) ? installmentsgst.Amount : installmentsgst.HeadAmount;

                                        sessionDuesList[pamount.Id].Amount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
                                        sessionDuesList[pamount.Id].HeadAmount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;

                                        partialAmount = partialAmount - installmenttotal;
                                    }
                                    else if (partialAmount < installmenttotal && partialAmount > 0)
                                    {
                                        decimal newinstgst = decimal.Ceiling(decimal.Subtract(partialAmount.Value, (partialAmount.Value * 100 / 118)));
                                        decimal newgst = decimal.Ceiling(newinstgst / 2);
                                        decimal newinstallment = decimal.Subtract(partialAmount.Value, (newgst * 2));

                                        sessionDuesList[installmentcgst.Id].Amount = (installmentcgst.Amount != null && installmentcgst.Amount > 0) ? installmentcgst.Amount : installmentcgst.HeadAmount;
                                        sessionDuesList[installmentcgst.Id].HeadAmount = newgst;

                                        sessionDuesList[installmentsgst.Id].Amount = (installmentsgst.Amount != null && installmentsgst.Amount > 0) ? installmentsgst.Amount : installmentsgst.HeadAmount;
                                        sessionDuesList[installmentsgst.Id].HeadAmount = newgst;

                                        sessionDuesList[pamount.Id].Amount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
                                        sessionDuesList[pamount.Id].HeadAmount = newinstallment;

                                        IsLessThanZero = true;
                                    }
                                    else if (partialAmount == 0)
                                    {
                                        sessionDuesList[installmentcgst.Id].HeadAmount = 0;
                                        sessionDuesList[installmentsgst.Id].HeadAmount = 0;
                                        sessionDuesList[pamount.Id].HeadAmount = 0;
                                    }
                                }
                                else
                                {
                                    partialAmount = partialAmount - ((pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount);
                                    if (partialAmount >= 0)
                                    {
                                        sessionDuesList[pamount.Id].Amount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
                                        sessionDuesList[pamount.Id].HeadAmount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
                                    }
                                    else if (partialAmount < 0)
                                    {
                                        decimal? pyamt = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
                                        var iinst = decimal.Add(pyamt.Value, partialAmount.Value);

                                        sessionDuesList[pamount.Id].Amount = (pamount.Amount != null && pamount.Amount > 0) ? pamount.Amount : pamount.HeadAmount;
                                        sessionDuesList[pamount.Id].HeadAmount = iinst <= 0 ? 0 : iinst;

                                        IsLessThanZero = true;
                                    }
                                }

                            }
                            else
                            {
                                if (installmentcgst != null) sessionDuesList[installmentcgst.Id].HeadAmount = 0;
                                if (installmentsgst != null) sessionDuesList[installmentsgst.Id].HeadAmount = 0;
                                if (pamount != null) sessionDuesList[pamount.Id].HeadAmount = 0;
                            }
                        }

                    }
                    model.IsDuesExist = true;
                }
            }
            else
            {
                List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                if (sessionDuesList != null && sessionDuesList.Count > 0)
                {
                    var leaserent = sessionDuesList.Where(r => r.IsLeaserentPaid == false).FirstOrDefault();
                    if (leaserent != null)
                    {
                        //ReceiptHeadId = 30, ReceiptHead = "INTEREST ON LEASE RENT", ReceiptSubHeadId = 9, ReceiptSubHead = "INTEREST ON LEASE RENT",
                        var lrinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 30 && l.ReceiptSubHeadId == 9).FirstOrDefault();
                        if (lrinterest != null && lrinterest.IsDuesExist == true)
                        {
                            sessionDuesList[lrinterest.Id].HeadAmount = lrinterest.Amount;
                        }
                        //ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT",
                        var lramount = sessionDuesList.Where(l => l.ReceiptHeadId == 8 && l.ReceiptSubHeadId == 1).FirstOrDefault();
                        if (lramount != null && lramount.IsDuesExist == true)
                        {
                            sessionDuesList[lramount.Id].HeadAmount = lramount.Amount;
                        }

                        //ReceiptHeadId = 148, ReceiptHead = "GST ON LEASE RENT", ReceiptSubHeadId = 401, ReceiptSubHead = "CGST",
                        var lrcgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 401).FirstOrDefault();
                        if (lrcgst != null && lrcgst.IsDuesExist == true)
                        {
                            sessionDuesList[lrcgst.Id].HeadAmount = lrcgst.Amount;
                        }
                        //ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT",
                        var lrsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 402).FirstOrDefault();
                        if (lrsgst != null && lramount.IsDuesExist == true)
                        {
                            sessionDuesList[lrsgst.Id].HeadAmount = lrsgst.Amount;
                        }
                    }

                    var installment = sessionDuesList.Where(i => i.IsInstallmentPaid == false).FirstOrDefault();
                    if (installment != null)
                    {
                        //ReceiptHeadId = 24, ReceiptHead = "INTEREST ON INSTALLMENT", ReceiptSubHeadId = 7, ReceiptSubHead = "INTEREST ON INSTALLMENT",
                        var pinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 24 && l.ReceiptSubHeadId == 7).FirstOrDefault();
                        if (pinterest != null && pinterest.IsDuesExist == true)
                        {
                            sessionDuesList[pinterest.Id].HeadAmount = pinterest.Amount;
                        }
                        //ReceiptHeadId = 1, ReceiptHead = "OLD ALLOTMENT", ReceiptSubHeadId = 1, ReceiptSubHead = "NORMAL INSTALLMENT"
                        var pamount = sessionDuesList.Where(l => l.ReceiptHeadId == 1 && l.ReceiptSubHeadId == 1).FirstOrDefault();
                        if (pamount != null && pamount.IsDuesExist == true)
                        {
                            sessionDuesList[pamount.Id].HeadAmount = pamount.Amount;
                        }
                        //ReceiptHeadId = 148, ReceiptHead = "GST ON INSTALLMENT", ReceiptSubHeadId = 289, ReceiptSubHead = "CGST",
                        var prcgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 289).FirstOrDefault();
                        if (prcgst != null && pinterest.IsDuesExist == true)
                        {
                            sessionDuesList[prcgst.Id].HeadAmount = prcgst.Amount;
                        }

                        //ReceiptHeadId = 148, ReceiptHead = "GST ON INSTALLMENT", ReceiptSubHeadId = 289, ReceiptSubHead = "CGST",
                        var prsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 290).FirstOrDefault();
                        if (prsgst != null && pinterest.IsDuesExist == true)
                        {
                            sessionDuesList[prsgst.Id].HeadAmount = prsgst.Amount;
                        }
                    }
                }
                model.IsDuesExist = true;
            }
            return model;
        }
        private ChallanViewModel TempCalculationForGAPartialChallan(ChallanViewModel model)
        {
            if (model.PartialAmount != null && model.PartialAmount > 0 && model.IsPartialChallan == true)
            {
                int lrac = 0, lric = 0;
                bool IsLessThanZero = false;
                decimal? partialAmount = model.PartialAmount;
                List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                if (sessionDuesList != null && sessionDuesList.Count > 0)
                {
                    var rent = sessionDuesList.Where(r => r.IsRentDuesPaid == false).FirstOrDefault();
                    if (rent != null)
                    {
                        //ReceiptHeadId = 14, ReceiptHead = "INTEREST ON RENT", ReceiptSubHeadId = 248, ReceiptSubHead = "INTEREST ON RENT HRR",
                        var lrinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 22 && l.ReceiptSubHeadId == 6).FirstOrDefault();
                        if (lrinterest != null && lrinterest.HeadAmount >= 0)
                        {
                            if (IsLessThanZero == false)
                            {
                                partialAmount = partialAmount - ((lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount);
                                //partialAmount = partialAmount - lrinterest.HeadAmount;

                                if (partialAmount >= 0)
                                {
                                    //sessionDuesList[lrinterest.Id].Amount = sessionDuesList[lrinterest.Id].HeadAmount;
                                    sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                    sessionDuesList[lrinterest.Id].HeadAmount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                    lric++;
                                }
                                else if (partialAmount < 0)
                                {
                                    decimal? pylr = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                    var plr = decimal.Add(pylr.Value, partialAmount.Value);
                                    //sessionDuesList[lrinterest.Id].Amount = sessionDuesList[lrinterest.Id].HeadAmount;
                                    sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                    sessionDuesList[lrinterest.Id].HeadAmount = plr <= 0 ? 0 : plr;
                                    lric++;
                                    IsLessThanZero = true;
                                }
                            }
                            else
                            {
                                //sessionDuesList[lrinterest.Id].Amount = sessionDuesList[lrinterest.Id].HeadAmount;
                                sessionDuesList[lrinterest.Id].Amount = (lrinterest.Amount != null && lrinterest.Amount > 0) ? lrinterest.Amount : lrinterest.HeadAmount;
                                sessionDuesList[lrinterest.Id].HeadAmount = 0;
                                //if (lric == 0) sessionDuesList.Remove(lrinterest);
                            }
                        }

                        //ReceiptHeadId = 14, ReceiptHead = "RENT", ReceiptSubHeadId = 82, ReceiptSubHead = "RENT",
                        var lramount = sessionDuesList.Where(l => l.ReceiptHeadId == 14 && l.ReceiptSubHeadId == 82).FirstOrDefault();
                        if (lramount != null && lramount.HeadAmount >= 0)
                        {
                            //ReceiptHeadId = 8, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 1, ReceiptSubHead = "LEASE RENT",
                            //var rentamount = sessionDuesList.Where(l => l.ReceiptHeadId == 22 && l.ReceiptSubHeadId == 6).FirstOrDefault();
                            var rentcgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 501).FirstOrDefault();
                            var rentsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 502).FirstOrDefault();
                            if (IsLessThanZero == false)
                            {
                                if (model.IsAllotteeGST == false)
                                {
                                    //var lramt = sessionDuesList.Where(l => l.ReceiptHeadId == 22 && l.ReceiptSubHeadId == 6).FirstOrDefault();
                                    decimal lrgst = decimal.Add(rentcgst.Amount.Value, rentsgst.Amount.Value);
                                    decimal lrtotal = decimal.Add(lramount.Amount.Value, lrgst);
                                    if (partialAmount.Value >= lrtotal)
                                    {
                                        sessionDuesList[rentcgst.Id].Amount = (rentcgst.Amount != null && rentcgst.Amount > 0) ? rentcgst.Amount : rentcgst.HeadAmount;
                                        sessionDuesList[rentcgst.Id].HeadAmount = (rentcgst.Amount != null && rentcgst.Amount > 0) ? rentcgst.Amount : rentcgst.HeadAmount;

                                        sessionDuesList[rentsgst.Id].Amount = (rentsgst.Amount != null && rentsgst.Amount > 0) ? rentsgst.Amount : rentsgst.HeadAmount;
                                        sessionDuesList[rentsgst.Id].HeadAmount = (rentsgst.Amount != null && rentsgst.Amount > 0) ? rentsgst.Amount : rentsgst.HeadAmount;

                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;

                                        partialAmount = partialAmount - lrtotal;
                                    }
                                    else if (partialAmount.Value < lrtotal && partialAmount > 0)
                                    {
                                        //decimal? newlramt = decimal.Multiply(partialAmount.Value, (100 / 118));
                                        decimal? newlrgst = decimal.Ceiling(decimal.Subtract(partialAmount.Value, (partialAmount.Value * 100 / 118)));
                                        decimal newlgst = decimal.Ceiling(newlrgst.Value / 2);
                                        decimal? newlramt = decimal.Subtract(partialAmount.Value, (newlgst * 2));

                                        sessionDuesList[rentcgst.Id].Amount = (rentcgst.Amount != null && rentcgst.Amount > 0) ? rentcgst.Amount : rentcgst.HeadAmount;
                                        sessionDuesList[rentcgst.Id].HeadAmount = newlgst;

                                        sessionDuesList[rentsgst.Id].Amount = (rentsgst.Amount != null && rentsgst.Amount > 0) ? rentsgst.Amount : rentsgst.HeadAmount;
                                        sessionDuesList[rentsgst.Id].HeadAmount = newlgst;

                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = newlramt;
                                        IsLessThanZero = true;
                                    }
                                    else if (partialAmount == 0)
                                    {
                                        sessionDuesList[rentcgst.Id].HeadAmount = 0;
                                        sessionDuesList[rentsgst.Id].HeadAmount = 0;
                                        sessionDuesList[lramount.Id].HeadAmount = 0;
                                    }
                                }
                                else
                                {
                                    partialAmount = partialAmount - ((lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount);
                                    if (partialAmount >= 0)
                                    {
                                        //sessionDuesList[lramount.Id].Amount = sessionDuesList[lramount.Id].HeadAmount;
                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        lrac++;
                                    }
                                    else if (partialAmount < 0)
                                    {
                                        decimal? pylra = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        var plra = decimal.Add(pylra.Value, partialAmount.Value);
                                        //sessionDuesList[lramount.Id].Amount = sessionDuesList[lramount.Id].HeadAmount;
                                        sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                        sessionDuesList[lramount.Id].HeadAmount = plra <= 0 ? 0 : plra;
                                        lrac++;
                                        IsLessThanZero = true;
                                    }
                                }
                            }
                            else
                            {
                                //sessionDuesList[lramount.Id].Amount = (lramount.Amount != null && lramount.Amount > 0) ? lramount.Amount : lramount.HeadAmount;
                                //sessionDuesList[lramount.Id].HeadAmount = 0;

                                if (rentcgst != null) sessionDuesList[rentcgst.Id].HeadAmount = 0;
                                if (rentsgst != null) sessionDuesList[rentsgst.Id].HeadAmount = 0;
                                if (lramount != null) sessionDuesList[lramount.Id].HeadAmount = 0;
                            }
                        }
                    }

                    model.IsDuesExist = true;
                }
            }
            else
            {
                List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                if (sessionDuesList != null && sessionDuesList.Count > 0)
                {
                    var leaserent = sessionDuesList.Where(r => r.IsRentDuesPaid == false).FirstOrDefault();
                    if (leaserent != null)
                    {
                        //ReceiptHeadId = 22, ReceiptHead = "INTEREST ON RENT", ReceiptSubHeadId = 6, ReceiptSubHead = "INTEREST ON RENT",
                        var lrinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 22 && l.ReceiptSubHeadId == 6).FirstOrDefault();
                        if (lrinterest != null && lrinterest.IsDuesExist == true)
                        {
                            sessionDuesList[lrinterest.Id].HeadAmount = lrinterest.Amount;
                        }

                        var lrcgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 501).FirstOrDefault();
                        if (lrcgst != null && lrcgst.IsDuesExist == true)
                        {
                            sessionDuesList[lrcgst.Id].HeadAmount = lrcgst.Amount;
                        }

                        var lrsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 502).FirstOrDefault();
                        if (lrsgst != null && lrsgst.IsDuesExist == true)
                        {
                            sessionDuesList[lrsgst.Id].HeadAmount = lrsgst.Amount;
                        }

                        //ReceiptHeadId = 14, ReceiptHead = "LEASE RENT", ReceiptSubHeadId = 82, ReceiptSubHead = "LEASE RENT",
                        var lramount = sessionDuesList.Where(l => l.ReceiptHeadId == 14 && l.ReceiptSubHeadId == 82).FirstOrDefault();
                        if (lramount != null && lramount.IsDuesExist == true)
                        {
                            sessionDuesList[lramount.Id].HeadAmount = lramount.Amount;
                        }
                    }
                }
                model.IsDuesExist = true;
            }
            return model;
        }

        //Jal Connection
        private ChallanViewModel TempCalculationForJalPartialChallan(ChallanViewModel model)
        {
            if (model.PartialAmount != null && model.PartialAmount > 0 && model.IsPartialChallan == true)
            {
                bool IsLessThanZero = false;
                decimal? partialAmount = model.PartialAmount;
                List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                if (sessionDuesList != null && sessionDuesList.Count > 0)
                {
                    var jaldues = sessionDuesList.Where(r => r.IsJalDuesPaid == false).FirstOrDefault();
                    if (jaldues != null)
                    {
                        //ReceiptHeadId = 10, ReceiptHead = "Water Charges", ReceiptSubHeadId = 43, ReceiptSubHead = "Interest On Arrear",
                        var arrinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 49).FirstOrDefault();
                        if (arrinterest != null && arrinterest.HeadAmount >= 0)
                        {
                            if (IsLessThanZero == false)
                            {
                                partialAmount = partialAmount - ((arrinterest.Amount != null && arrinterest.Amount > 0) ? arrinterest.Amount : arrinterest.HeadAmount);

                                if (partialAmount >= 0)
                                {
                                    sessionDuesList[arrinterest.Id].Amount = (arrinterest.Amount != null && arrinterest.Amount > 0) ? arrinterest.Amount : arrinterest.HeadAmount;
                                    sessionDuesList[arrinterest.Id].HeadAmount = (arrinterest.Amount != null && arrinterest.Amount > 0) ? arrinterest.Amount : arrinterest.HeadAmount;
                                }
                                else if (partialAmount < 0)
                                {
                                    decimal? pylr = (arrinterest.Amount != null && arrinterest.Amount > 0) ? arrinterest.Amount : arrinterest.HeadAmount;
                                    var plr = decimal.Add(pylr.Value, partialAmount.Value);

                                    sessionDuesList[arrinterest.Id].Amount = (arrinterest.Amount != null && arrinterest.Amount > 0) ? arrinterest.Amount : arrinterest.HeadAmount;
                                    sessionDuesList[arrinterest.Id].HeadAmount = plr <= 0 ? 0 : plr;

                                    IsLessThanZero = true;
                                }
                            }
                            else
                            {
                                sessionDuesList[arrinterest.Id].Amount = (arrinterest.Amount != null && arrinterest.Amount > 0) ? arrinterest.Amount : arrinterest.HeadAmount;
                                sessionDuesList[arrinterest.Id].HeadAmount = 0;
                            }
                        }

                        //ReceiptHeadId = 10, ReceiptHead = "Water Charges", ReceiptSubHeadId = 43, ReceiptSubHead = " Arrear",
                        var arrear = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 85).FirstOrDefault();
                        if (arrear != null && arrear.HeadAmount >= 0)
                        {
                            if (IsLessThanZero == false)
                            {
                                partialAmount = partialAmount - ((arrear.Amount != null && arrear.Amount > 0) ? arrear.Amount : arrear.HeadAmount);

                                if (partialAmount >= 0)
                                {
                                    sessionDuesList[arrear.Id].Amount = (arrear.Amount != null && arrear.Amount > 0) ? arrear.Amount : arrear.HeadAmount;
                                    sessionDuesList[arrear.Id].HeadAmount = (arrear.Amount != null && arrear.Amount > 0) ? arrear.Amount : arrear.HeadAmount;
                                }
                                else if (partialAmount < 0)
                                {
                                    decimal? pylr = (arrear.Amount != null && arrear.Amount > 0) ? arrear.Amount : arrear.HeadAmount;
                                    var plr = decimal.Add(pylr.Value, partialAmount.Value);

                                    sessionDuesList[arrear.Id].Amount = (arrear.Amount != null && arrear.Amount > 0) ? arrear.Amount : arrear.HeadAmount;
                                    sessionDuesList[arrear.Id].HeadAmount = plr <= 0 ? 0 : plr;

                                    IsLessThanZero = true;
                                }
                            }
                            else
                            {
                                sessionDuesList[arrear.Id].Amount = (arrear.Amount != null && arrear.Amount > 0) ? arrear.Amount : arrear.HeadAmount;
                                sessionDuesList[arrear.Id].HeadAmount = 0;
                            }
                        }

                        //ReceiptHeadId = 10, ReceiptHead = "Water Charges", ReceiptSubHeadId = 43, ReceiptSubHead = " Cess Tax",
                        var cesstax = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 43).FirstOrDefault();
                        if (cesstax != null && cesstax.HeadAmount >= 0)
                        {
                            if (IsLessThanZero == false)
                            {
                                partialAmount = partialAmount - ((cesstax.Amount != null && cesstax.Amount > 0) ? cesstax.Amount : cesstax.HeadAmount);

                                if (partialAmount >= 0)
                                {
                                    sessionDuesList[cesstax.Id].Amount = (cesstax.Amount != null && cesstax.Amount > 0) ? cesstax.Amount : cesstax.HeadAmount;
                                    sessionDuesList[cesstax.Id].HeadAmount = (cesstax.Amount != null && cesstax.Amount > 0) ? cesstax.Amount : cesstax.HeadAmount;
                                }
                                else if (partialAmount < 0)
                                {
                                    decimal? pylr = (cesstax.Amount != null && cesstax.Amount > 0) ? cesstax.Amount : cesstax.HeadAmount;
                                    var plr = decimal.Add(pylr.Value, partialAmount.Value);

                                    sessionDuesList[cesstax.Id].Amount = (cesstax.Amount != null && cesstax.Amount > 0) ? cesstax.Amount : cesstax.HeadAmount;
                                    sessionDuesList[cesstax.Id].HeadAmount = plr <= 0 ? 0 : plr;

                                    IsLessThanZero = true;
                                }
                            }
                            else
                            {
                                sessionDuesList[cesstax.Id].Amount = (cesstax.Amount != null && cesstax.Amount > 0) ? cesstax.Amount : cesstax.HeadAmount;
                                sessionDuesList[cesstax.Id].HeadAmount = 0;
                            }
                        }

                        //ReceiptHeadId = 10, ReceiptHead = "Water Charges", ReceiptSubHeadId = 37, ReceiptSubHead = "Water Charges",
                        var jalamount = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 37).FirstOrDefault();
                        if (jalamount != null && jalamount.HeadAmount >= 0)
                        {
                            //var rentamount = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 37).FirstOrDefault();
                            var jalcgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 601).FirstOrDefault();
                            var jalsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 602).FirstOrDefault();
                            if (IsLessThanZero == false)
                            {
                                //if (model.IsAllotteeGST == false)
                                //{
                                //    //var lramt = sessionDuesList.Where(l => l.ReceiptHeadId == 22 && l.ReceiptSubHeadId == 6).FirstOrDefault();
                                //    decimal jalgst = decimal.Add(jalcgst.Amount.Value, jalsgst.Amount.Value);
                                //    decimal jaltotal = decimal.Add(jalamount.Amount.Value, jalgst);
                                //    if (partialAmount.Value >= jaltotal)
                                //    {
                                //        sessionDuesList[jalcgst.Id].Amount = (jalcgst.Amount != null && jalcgst.Amount > 0) ? jalcgst.Amount : jalcgst.HeadAmount;
                                //        sessionDuesList[jalcgst.Id].HeadAmount = (jalcgst.Amount != null && jalcgst.Amount > 0) ? jalcgst.Amount : jalcgst.HeadAmount;

                                //        sessionDuesList[jalsgst.Id].Amount = (jalsgst.Amount != null && jalsgst.Amount > 0) ? jalsgst.Amount : jalsgst.HeadAmount;
                                //        sessionDuesList[jalsgst.Id].HeadAmount = (jalsgst.Amount != null && jalsgst.Amount > 0) ? jalsgst.Amount : jalsgst.HeadAmount;

                                //        sessionDuesList[jalamount.Id].Amount = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;
                                //        sessionDuesList[jalamount.Id].HeadAmount = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;

                                //        partialAmount = partialAmount - jaltotal;
                                //    }
                                //    else if (partialAmount.Value < jaltotal && partialAmount > 0)
                                //    {
                                //        //decimal? newlramt = decimal.Multiply(partialAmount.Value, (100 / 118));
                                //        decimal? newlrgst = decimal.Ceiling(decimal.Subtract(partialAmount.Value, (partialAmount.Value * 100 / 118)));
                                //        decimal newlgst = decimal.Ceiling(newlrgst.Value / 2);
                                //        decimal? newlramt = decimal.Subtract(partialAmount.Value, (newlgst * 2));

                                //        sessionDuesList[jalcgst.Id].Amount = (jalcgst.Amount != null && jalcgst.Amount > 0) ? jalcgst.Amount : jalcgst.HeadAmount;
                                //        sessionDuesList[jalcgst.Id].HeadAmount = newlgst;

                                //        sessionDuesList[jalsgst.Id].Amount = (jalsgst.Amount != null && jalsgst.Amount > 0) ? jalsgst.Amount : jalsgst.HeadAmount;
                                //        sessionDuesList[jalsgst.Id].HeadAmount = newlgst;

                                //        sessionDuesList[jalamount.Id].Amount = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;
                                //        sessionDuesList[jalamount.Id].HeadAmount = newlramt;
                                //        IsLessThanZero = true;
                                //    }
                                //    else if (partialAmount == 0)
                                //    {
                                //        sessionDuesList[jalcgst.Id].HeadAmount = 0;
                                //        sessionDuesList[jalsgst.Id].HeadAmount = 0;
                                //        sessionDuesList[jalamount.Id].HeadAmount = 0;
                                //    }
                                //}
                                //else
                                {
                                    partialAmount = partialAmount - ((jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount);
                                    if (partialAmount >= 0)
                                    {
                                        //sessionDuesList[lramount.Id].Amount = sessionDuesList[lramount.Id].HeadAmount;
                                        sessionDuesList[jalamount.Id].Amount = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;
                                        sessionDuesList[jalamount.Id].HeadAmount = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;
                                    }
                                    else if (partialAmount < 0)
                                    {
                                        decimal? pylra = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;
                                        var plra = decimal.Add(pylra.Value, partialAmount.Value);

                                        sessionDuesList[jalamount.Id].Amount = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;
                                        sessionDuesList[jalamount.Id].HeadAmount = plra <= 0 ? 0 : plra;

                                        IsLessThanZero = true;
                                    }
                                }
                            }
                            else
                            {
                                //sessionDuesList[jalamount.Id].Amount = (jalamount.Amount != null && jalamount.Amount > 0) ? jalamount.Amount : jalamount.HeadAmount;
                                //sessionDuesList[jalamount.Id].HeadAmount = 0;

                                if (jalcgst != null) sessionDuesList[jalcgst.Id].HeadAmount = 0;
                                if (jalsgst != null) sessionDuesList[jalsgst.Id].HeadAmount = 0;
                                if (jalamount != null) sessionDuesList[jalamount.Id].HeadAmount = 0;
                            }
                        }
                    }

                    model.IsDuesExist = true;
                }
            }
            else
            {
                List<ChallanViewModel> sessionDuesList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
                if (sessionDuesList != null && sessionDuesList.Count > 0)
                {
                    var jaldues = sessionDuesList.Where(r => r.IsJalDuesPaid == false).FirstOrDefault();
                    if (jaldues != null)
                    {
                        //ReceiptHeadId = 22, ReceiptHead = "INTEREST ON RENT", ReceiptSubHeadId = 49, ReceiptSubHead = "INTEREST ON ARREARS",
                        var arrearinterest = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 49).FirstOrDefault();
                        if (arrearinterest != null && arrearinterest.IsDuesExist == true)
                        {
                            sessionDuesList[arrearinterest.Id].HeadAmount = arrearinterest.Amount;
                        }

                        var arrear = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 85).FirstOrDefault();
                        if (arrear != null && arrear.IsDuesExist == true)
                        {
                            sessionDuesList[arrear.Id].HeadAmount = arrear.Amount;
                        }

                        var jalcgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 601).FirstOrDefault();
                        if (jalcgst != null && jalcgst.IsDuesExist == true)
                        {
                            sessionDuesList[jalcgst.Id].HeadAmount = jalcgst.Amount;
                        }

                        var jalsgst = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 602).FirstOrDefault();
                        if (jalsgst != null && jalsgst.IsDuesExist == true)
                        {
                            sessionDuesList[jalsgst.Id].HeadAmount = jalsgst.Amount;
                        }

                        var cesstax = sessionDuesList.Where(l => l.ReceiptHeadId == 148 && l.ReceiptSubHeadId == 43).FirstOrDefault();
                        if (cesstax != null && cesstax.IsDuesExist == true)
                        {
                            sessionDuesList[cesstax.Id].HeadAmount = cesstax.Amount;
                        }

                        var jamount = sessionDuesList.Where(l => l.ReceiptHeadId == 10 && l.ReceiptSubHeadId == 37).FirstOrDefault();
                        if (jamount != null && jamount.IsDuesExist == true)
                        {
                            sessionDuesList[jamount.Id].HeadAmount = jamount.Amount;
                        }
                    }
                }
                model.IsDuesExist = true;
            }
            return model;
        }

        public DataSourceResult GetAllPropertyTypes(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from prop in _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>()
                        where (model.RefId == 0 || prop.CategoryId == model.RefId)
                        && (model.Id == 0 || prop.TypeId == model.Id)
                        select new DropDownListVM
                        {
                            Text = prop.PropertyType,
                            Id = prop.TypeId,
                            RefId = prop.CategoryId.Value
                        });
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetAllConfigValuesByTypeName(DataSourceRequest request, string masterParam)
        {
            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<Configuration>()
                        where config.ConfigType.ToUpper() == masterParam.ToUpper()
                        select new ConfigurationViewModel
                        {
                            ConfigurationId = config.ConfigurationId,
                            ConfigType = config.ConfigType,
                            ConfigText = config.ConfigText,
                            RefId = config.RefId
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }


        public DataSourceResult GetGeneralAdminPropertyAsDataSource(DataSourceRequest request, PropertyViewModel model)
        {
            var list = (from prop in _fMSUnitOfWork.DbEntityContext.Set<VUGeneralPropertySummary>()
                        where (model.RegistrationId == null || prop.RegistrationId == model.RegistrationId)
                        && (model.SectorId == null || prop.SectorId == model.SectorId)
                        && (model.BlockId == null || prop.BlockId == model.BlockId)
                        && (model.MobileNo == null || prop.MobileNo == model.MobileNo)
                        && (model.CategoryId == null || prop.CategoryId == model.CategoryId)
                        && (model.PropertyTypeId == null || prop.PropertyTypeId == model.PropertyTypeId)
                        && (model.PartyName == null || prop.PartyName.Contains(model.PartyName))
                        select new PropertyViewModel
                        {
                            Id = prop.Id,
                            PropertyId = prop.Id,
                            RegistrationId = prop.RegistrationId,
                            DepartmentId = prop.DepartmentId,
                            Department = prop.Department,
                            DivisionId = prop.DivisionId,
                            Division = prop.Division,
                            VendingZoneId = prop.VendingZoneId,
                            VendingZone = prop.VendingZone,
                            FormNo = prop.FormNo,
                            ControlNo = prop.ControlNo,
                            SectorId = prop.SectorId,
                            Sector = prop.Sector,
                            BlockId = prop.BlockId,
                            Block = prop.Block,
                            PlotNo = prop.PlotNo,
                            Unit = prop.Unit,
                            TotalArea = prop.TotalArea,
                            CategoryId = prop.CategoryId,
                            Category = prop.Category,
                            PropertyTypeId = prop.PropertyTypeId,
                            PropertyType = prop.PropertyType,
                            PartyCode = prop.PartyCode,
                            PartyName = prop.PartyName,
                            PartyType = prop.PartyType,
                            Gender = prop.Gender,
                            AddressI = prop.AddressI,
                            AddressII = prop.AddressII,
                            MobileNo = prop.MobileNo,
                            EmailId = prop.EmailId,
                            PAN = prop.PAN,
                            GSTNo = prop.GSTNo,
                            StatusId = prop.StatusId,
                            Status = prop.Status,
                            AllotmentDate = prop.AllotmentDate,
                            LeaseStartDate = prop.LeaseStartDate,
                            LeaseEndDate = prop.LeaseEndDate,
                            PossessionDate = prop.PossessionDate
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDepartmentList(DataSourceRequest request, DropDownListVM model)
        {
            if (model.FilterType == "All")
            {
                //var departmentMst = GetDataFMS<DepartmentMaster>();
                var deptList = (from deptt in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                                where deptt.IsActive == true
                                select new DropDownListVM
                                {
                                    Id = deptt.DepartmentId,
                                    Text = deptt.DepartmentName
                                });
                return deptList.ToDataSourceResult(request);
            }
            else
            {
                var Dept_List = new List<int> { 1, 2, 3, 4, 5, 6, 7, 9, 80, 87 }; //90
                //var departmentMst = GetDataFMS<DepartmentMaster>();
                var deptList = (from deptt in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                                where deptt.IsActive == true //&& !Dept_List.Contains(deptt.DepartmentId)
                                select new DropDownListVM
                                {
                                    Id = deptt.DepartmentId,
                                    Text = deptt.DepartmentName
                                });
                return deptList.ToDataSourceResult(request);
            }
        }
        public ChallanViewModel DisplayChallan(ChallanViewModel model)
        {
            //var challanMst = GetDataFMS<ChallanMaster>();
            //var challanTran = GetDataFMS<ChallanTran>();
            //var headMst = GetDataFMS<RECIEPT_HEAD>();
            //var subheadMst = GetDataFMS<RECEIPT_SUB_HEAD>();
            //var departmentMst = GetDataFMS<DepartmentMaster>();
            //var bankMst = GetDataFMS<BankMaster>();
            //var workcircleMst = GetDataFMS<WorkCircleMaster_PMS>();
            //var mstData = GetAll<ChallanViewModel, ChallanMaster>(xc => xc.Challan_Id == model.Challan_Id && xc.Is_Active == true).FirstOrDefault();
            model = (from mst in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                     join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on mst.Department_Id equals dept.DepartmentId
                     join bank in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on mst.Bank_Id equals bank.bankId
                     let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(c => c.DivisionId == mst.CategoryTypeId).FirstOrDefault()
                     where mst.Challan_Id == model.Challan_Id && mst.Is_Active == true
                     select new ChallanViewModel
                     {
                         Challan_Id = mst.Challan_Id,
                         Id = mst.Id,
                         Rid = mst.Rid,
                         ConsumerNumber = mst.FormNumber,
                         Department_Id = mst.Department_Id,
                         DepartmentName = dvzn != null ? (dvzn.DivisionName + "(" + mst.ReceivedFrom + ")") : dept.DepartmentName,
                         BankName = bank.bankName,
                         BranchName = mst.BranchMaster.branchName,
                         Sector_Id = mst.Sector_Id,
                         Block_Id = mst.Block_Id,
                         Plot_No = mst.Plot_No,
                         Allottee = mst.Allottee,
                         Address = mst.Address,
                         Mobile_No = mst.Mobile_No,
                         Email = mst.Email,
                         Bank_Id = mst.Bank_Id,
                         Branch_Id = mst.Branch_Id,
                         Account_Number = mst.Account_Number,
                         IFSCCode = mst.IFSCCode,
                         ChallanTypeId = mst.ChallanTypeId,
                         Created_Date = mst.Created_Date,
                         Generate_Date = mst.Generate_Date,
                         Created_By = mst.Created_By,
                         PAN = mst.PAN,
                         GST_No = mst.GST_No,

                         //added on 31st may 2020
                         Sector = mst.Sector_Name,
                         Block = mst.Block_Name,
                         ReceivedOrg = mst.ReceivedFromOrg,
                         ReceivedFrom = mst.ReceivedFrom,
                         ReceivedBank = mst.ReceivedFrom,
                         FormNumber = mst.FormNumber,
                         ChequeDate = mst.ChequeDate,
                         ChequeNumber = mst.ChequeNumber,
                         DepositedAmount = mst.TotalAmount,
                         CategoryTypeId = mst.CategoryTypeId,
                         //CategoryName = workcircleMst.Where(w => w.WorkCircleCode == mst.CategoryTypeId).FirstOrDefault().WorkCircle,
                         CategoryName = dvzn != null ? dvzn.DivisionName : dept.DepartmentName,
                         DisplayType = "View",
                         PaymentMode = mst.PaymentMode,
                         BankAccountNumber = mst.BankAccountNumber,
                         TotalAmount = mst.TotalAmount,
                         //Is_Edited = mst.IsEditChallan != null ? mst.IsEditChallan : false
                         Is_Edited = mst.IsEditChallan,
                         ChallanType = mst.ChallanTypeId == 1 ? "Property" : (mst.ChallanTypeId == 2 ? "Noida Jal" : (mst.ChallanTypeId == 3 ? "General Admin" : (mst.ChallanTypeId == 4 ? "Salary & Bill" : "Others")))
                     }).FirstOrDefault();
            if (model.Id >= 0)
            {
                var challantransList = (from tran in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                        join head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on tran.Head_Id equals head.ReceiptId
                                        join sub in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                        where tran.Challan_Master_Id == model.Id && tran.Is_Active == true
                                        select new ChallanViewModel
                                        {
                                            ReceiptHead = head.ReceiptHead,
                                            ReceiptHeadId = tran.Head_Id,
                                            ReceiptSubHead = sub.ReceiptSubHead,
                                            ReceiptSubHeadId = tran.Subhead_Id,
                                            HeadAmount = tran.Amount,
                                            Rid = tran.Rid
                                        }).ToList();

                model.TransactionHeadList = (from tran in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                             join head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on tran.Head_Id equals head.ReceiptId
                                             join sub in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                             where tran.Challan_Master_Id == model.Id && tran.Is_Active == true
                                             select new ChallanTransViewModel
                                             {
                                                 ReceiptHead = head.ReceiptHead,
                                                 ReceiptHeadId = tran.Head_Id,
                                                 ReceiptSubHead = sub.ReceiptSubHead,
                                                 ReceiptSubHeadId = tran.Subhead_Id,
                                                 HeadAmount = tran.Amount,
                                                 RId = tran.Rid
                                             }).ToList();

                HttpContext.Current.Session["TempChallanModel"] = challantransList;
                var content = string.Empty;
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                string challanDetail = string.Empty;
                string applicantDetail = string.Empty;
                if (model.ChallanTypeId == 2)
                {
                    challanDetail = GetJalChallanChargesTable(model);
                    applicantDetail = GetJalChallanApplicantTable(model);
                }
                else
                {
                    challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? GetChallanChargesTable(model) : GetChallanChargesTableForEmployee(model);
                    applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? GetApplicantTable(model) : string.Empty;
                }
                var footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? GetChallanFooterTemplate(model) : GetChallanFooterTemplateForEmployee(model);

                //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                if (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 2)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 5)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 4)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";
                    bankCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }

                challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                model.HtmlContent = challanTemplate;
                model.ReturnTypeId = ReturnType.Success;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch;
            }
            return model;
        }

        public ChallanViewModel GetApplicantDetailForChallanById(ChallanViewModel model)
        {
            if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByRegistrationId(model.Rid);
            }
            else if (model.ActionType == FMSConstant.NOT_REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByPropertyNo(model);
            }
            else if (model.ChallanTypeId == 2)
            {
                model = GetPropertyDetailByConsumerId(model);
            }
            else if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 3)
            {
                model = GetPropertyDetailByAllocationId(model);
            }
            else if (model.ChallanTypeId == 4)
            {
                model = GetEmployeeDetailsByIdForChallan(model);
            }
            return model;
        }

        private ChallanViewModel GetEmployeeDetailsByIdForChallan(ChallanViewModel model)
        {
            //decimal empid = (decimal)model.Rid + 0.0m;//string.Format("{0:0.0}", model.Rid)
            //var employee = _fMSUnitOfWork._context.Set<EmployeeDetail>().FirstOrDefault(f => f.EMP_ID == empid);
            //if (employee != null)
            //{
            //    model.Allottee = employee.EMP_NAME;
            //    model.EmployeeName = employee.EMP_NAME;
            //    model.EmployeeCode = (int)employee.EMP_ID;
            //    model.Mobile_No = employee.MOBILE_NO;
            //    model.Address = employee.C_ADDRESS_ALL;
            //    model.DepartmentName = "Salary & Bill";
            //    model.Department_Id = 80; //30;
            //}

            //var employee = _fMSUnitOfWork._context.Set<EmployeeMaster>().FirstOrDefault(f => f.EmployeeId == model.Rid);
            //if (employee != null)
            //{
            //    model.Allottee = employee.EmployeeName;
            //    model.EmployeeName = employee.EmployeeName;
            //    model.EmployeeCode = employee.EmployeeId;
            //    model.Mobile_No = employee.MobileNo;
            //    model.Address = employee.CorrespondAddress;
            //    model.DepartmentName = "Salary & Bill";
            //    model.Department_Id = 80; //30;
            //}

            var _emp = (from emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>()
                        where emp.EmployeeId == model.Rid
                        select new ChallanViewModel
                        {
                            Id = emp.Id,
                            ChallanTypeId = 4,
                            Rid = emp.EmployeeId,
                            Allottee = emp.EmployeeName,
                            EmployeeName = emp.EmployeeName,
                            EmployeeCode = emp.EmployeeId,
                            Department_Id = 80,
                            DepartmentName = "SALARY AND BILL",
                            Division = "SALARY AND BILL",
                            DivisionId = 1061,
                            CategoryTypeId=1061,
                            PropertyTypeId=49,
                            PropertyType = "NOIDA STAFF",
                            Sector = "6",
                            Sector_Id = 6,
                            Block_Id = 5,
                            Block = "D",
                            Plot_No = "AUTHORITY",
                            Mobile_No = emp.MobileNo,
                            PAN = emp.PAN,
                            Email = emp.Email,
                            IsRegistered = true,
                            IsRegistrationId = true
                        }).FirstOrDefault();

            return _emp;
        }

        public DataSourceResult GetCategoryList(DataSourceRequest request, ChallanViewModel model)
        {
            IQueryable<DropDownListVM> deptList = null;
            if (model.ChallanTypeId != null && model.Dept_Id > 0)
            {
                deptList = (from work in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                            where work.DepartmentId == model.Dept_Id && work.IsActive == true
                            select new DropDownListVM
                            {
                                Id = work.DivisionId,
                                Text = work.DivisionName
                            });
                return deptList.ToDataSourceResult(request);
            }
            else if (model.ChallanTypeId == 5 && model.Dept_Id > 0)
            {
                //var workcircleMst = GetDataFMS<WorkCircleMaster_PMS>();//.Where(w=>w.ProjectCategory==model.Dept_Id);
                deptList = (from work in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                            where work.DepartmentId == model.Dept_Id && work.IsActive == true
                            select new DropDownListVM
                            {
                                Id = work.DivisionId,
                                Text = work.DivisionName
                            });
                return deptList.ToDataSourceResult(request);
            }
            else if (model.Dept_Id == null && model.FilterType == "All")
            {
                //var workcircleMst = GetDataFMS<WorkCircleMaster_PMS>();
                deptList = (from work in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                            where work.IsActive == true
                            select new DropDownListVM
                            {
                                Id = work.DivisionId,
                                Text = work.DivisionName
                            });
                return deptList.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
        }

        public DataSourceResult GetPayableAmountListAsDataSource(DataSourceRequest request, ChallanViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Challan_Id))
            {
                var challanTran = GetDataFMS<ChallanTran>();
                var list = (from ctrans in _fMSUnitOfWork._context.Set<ChallanTran>()//.Where(c => c.Challan_Master_Id == model.Challan_Master_Id)
                            from head in _fMSUnitOfWork._context.Set<RECIEPT_HEAD>().Where(h => h.HEAD_CODE == ctrans.Head_Id).DefaultIfEmpty()
                            from subhead in _fMSUnitOfWork._context.Set<RECEIPT_SUB_HEAD>().Where(s => s.RECEIPT_SUBHEAD_ID == ctrans.Subhead_Id).DefaultIfEmpty()
                            where ctrans.Challan_Master_Id == model.Challan_Master_Id && ctrans.Is_Active == true
                            select new ChallanViewModel
                            {
                                Id = ctrans.Id,
                                Challan_Master_Id = ctrans.Challan_Master_Id,
                                ReceiptHeadId = ctrans.Head_Id,
                                ReceiptSubHeadId = ctrans.Subhead_Id,
                                HeadAmount = ctrans.Amount,
                                Amount = ctrans.Amount,
                                Rid = ctrans.Rid,
                                ReceiptHead = head.RECIEPT_HEAD_NAME,
                                ReceiptSubHead = subhead.RECEIPT_SUB_HEAD1
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
        }

        public ChallanViewModel GetOnlinePaymentChallanById(ChallanViewModel model)
        {
            var challanMst = GetDataFMS<ChallanMaster>();
            var challanTran = GetDataFMS<ChallanTran>();
            var headMst = GetDataFMS<ReceiptHeadMst>();
            var subheadMst = GetDataFMS<ReceiptSubHeadMst>();
            var departmentMst = GetDataFMS<DepartmentMaster>();
            var bankMst = GetDataFMS<BankMaster>();
            var workcircleMst = GetDataFMS<DivisionMaster>();
            //var mstData = GetAll<ChallanViewModel, ChallanMaster>(xc => xc.Challan_Id == model.Challan_Id && xc.Is_Active == true).FirstOrDefault();
            model = (from mst in challanMst
                     join dept in departmentMst on mst.Department_Id equals dept.DepartmentId
                     //join bank in bankMst on mst.Bank_Id equals bank.bankId
                     from bank in bankMst.Where(b => b.bankId == mst.Bank_Id).DefaultIfEmpty()
                     where mst.Challan_Id == model.Challan_Id && mst.Is_Active == true
                     select new ChallanViewModel
                     {
                         Challan_Id = mst.Challan_Id,
                         Id = mst.Id,
                         Rid = mst.Rid,
                         ConsumerNumber = mst.Rid.ToString(),
                         Department_Id = mst.Department_Id,
                         DepartmentName = dept.DepartmentName,
                         BankName = bank.bankName,
                         Sector_Id = mst.Sector_Id,
                         Block_Id = mst.Block_Id,
                         Plot_No = mst.Plot_No,
                         Allottee = mst.Allottee,
                         Address = mst.Address,
                         Mobile_No = mst.Mobile_No,
                         Email = mst.Email,
                         Bank_Id = mst.Bank_Id,
                         Branch_Id = mst.Branch_Id,
                         Account_Number = mst.Account_Number,
                         IFSCCode = mst.IFSCCode,
                         ChallanTypeId = mst.ChallanTypeId,
                         Created_Date = mst.Created_Date,
                         Generate_Date = mst.Generate_Date,
                         Created_By = mst.Created_By,
                         PAN = mst.PAN,
                         GST_No = mst.GST_No,

                         //added on 31st may 2020
                         Sector = mst.Sector_Name,
                         Block = mst.Block_Name,
                         ReceivedOrg = mst.ReceivedFromOrg,
                         ReceivedBank = mst.ReceivedFrom,
                         ChequeDate = mst.ChequeDate,
                         ChequeNumber = mst.ChequeNumber,
                         DepositedAmount = mst.TotalAmount,
                         CategoryTypeId = mst.CategoryTypeId,
                         CategoryName = workcircleMst.Where(w => w.DivisionId == mst.CategoryTypeId).FirstOrDefault().DivisionName,
                         PaymentMode = mst.PaymentMode,
                         Amount = mst.TotalAmount
                     }).FirstOrDefault();
            if (model != null)
            {
                var challantransList = (from tran in challanTran
                                        join head in headMst on tran.Head_Id equals head.ReceiptId
                                        join sub in subheadMst on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                        where tran.Challan_Master_Id.ToString() == model.Challan_Id && tran.Is_Active == true
                                        select new ChallanViewModel
                                        {
                                            ReceiptHead = head.ReceiptHead,
                                            ReceiptHeadId = tran.Head_Id,
                                            ReceiptSubHead = sub.ReceiptSubHead,
                                            ReceiptSubHeadId = tran.Subhead_Id,
                                            HeadAmount = tran.Amount,
                                            Rid = tran.Rid
                                        }).ToList();
                HttpContext.Current.Session["TempChallanModel"] = challantransList;
                var content = string.Empty;
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                var challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetChallanChargesTable(model) : GetChallanChargesTableForEmployee(model);
                var applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetApplicantTable(model) : string.Empty;
                var footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetOnlineChallanFooterTemplate(model) : GetChallanFooterTemplateForEmployee(model);

                //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                if (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    //allotteeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    //adminCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    //financeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 5)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 4)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;border-right: 1px solid black;'> " + challanDetail + "</td></tr></table>";
                    bankCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }

                challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                model.HtmlContent = challanTemplate;
                model.ReturnTypeId = ReturnType.Success;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch;
            }
            return model;
        }

        public ChallanViewModel PayOnlineChallanById(ChallanViewModel model)
        {
            PaymentGateway pg = new PaymentGateway();
            var _TransactionId = PaymentGateway.GenerateTransactionId();
            var challan = _fMSUnitOfWork.DbSetRepository<ChallanMaster>().Where(c => c.Challan_Id == model.Challan_Id).FirstOrDefault();
            challan.Bank_Id = model.Bank_Id;
            challan.TransactionId = _TransactionId;
            _fMSUnitOfWork.Save();

            model.TransactionKey = _TransactionId;
            model.TransactionId = _TransactionId;
            if (model.Bank_Id == 7)
            {
                //pg.forwardToCanaraBank(model);
                model.HtmlPayForm = pg.forwardToCanaraBank(model);
                //pg.PayChallanToCanaraBank(model);
            }
            if (model.Bank_Id == 50)
            {
                //pg.PayChallanToHDFC(model);
                model.HtmlPayForm = pg.ChallanPayFormToHDFC(model);
            }
            return model;
        }


        //public JsonResult GetPropertyDetail(string id)
        //{
        //    var data = new ReceiptPropDetailModelVM();
        //    data.ChallanNo = id;
        //    data.SourceReferenceNo = null;
        //    data.VoucherDate = DateTime.Now.ToString(FMSConstants.dateFormat);
        //    data.FieldDisabled = true;

        //    var receiptIncomes = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == id && xc.CanEditReceipt);
        //    if (receiptIncomes != null && receiptIncomes.Count() > 0)
        //    {
        //        data.ChallanExists = true;
        //        var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
        //        {
        //            Path = Url.Action("History", "Receipt", new { id = receiptIncomes[0].ReceiptIncomeId }),
        //            Query = null,
        //        };
        //        Uri uri = urlBuilder.Uri;
        //        string url = urlBuilder.ToString();
        //        data.Link = url;
        //    }
        //    else
        //    {
        //        int allocationID = 0;
        //        //var chall = _receiptService.GetAll<ChallanMaster, ChallanMaster>();
        //        var challanMaster = _receiptService.GetAll<ChallanMaster, ChallanMaster>(x => x.Challan_Id == id);
        //        if (challanMaster != null && challanMaster.Count() > 0)
        //        {
        //            data.BankId = challanMaster[0].Bank_Id.Value.ToString();
        //            data.BankCodeId = challanMaster[0].Branch_Id.Value.ToString();
        //            if (!string.IsNullOrEmpty(data.BankCodeId))
        //            {
        //                var pBankId = Convert.ToInt32(data.BankId);
        //                var bankDetails = _receiptService.GetAll<BankMaster, BankMaster>(xc => xc.bankId == pBankId).FirstOrDefault();
        //                if (bankDetails != null)
        //                {
        //                    var bankName = bankDetails.bankName.ToLowerInvariant();
        //                    var BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => xc.bankName.Contains(bankName) && xc.IsActive == true).FirstOrDefault();
        //                    if (BankNameListVM != null)
        //                    {
        //                        data.BankId = BankNameListVM.BankId.ToString();
        //                    }
        //                    else
        //                    {
        //                        BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => xc.bankId > 0).FirstOrDefault();
        //                        if (BankNameListVM != null)
        //                        {
        //                            data.BankId = BankNameListVM.BankId.ToString();
        //                        }
        //                    }
        //                }

        //                var pBankCodeId = Convert.ToInt32(data.BankCodeId);
        //                var bankCodeDetails = _receiptService.GetAll<BranchMaster, BranchMaster>(xc => xc.branchId == pBankCodeId).FirstOrDefault();
        //                if (bankCodeDetails != null)
        //                {
        //                    data.BankCodeId = bankCodeDetails.branchId.ToString();
        //                    data.PaymentReceivedViaTypeId = bankCodeDetails.Bank_BranchCode;
        //                }
        //                //if (bankCodeDetails != null)
        //                //{
        //                //    var bankCodeName = bankCodeDetails.branchName.ToLowerInvariant();
        //                //    var BankCodeNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchName.Contains(bankCodeName) && xc.IsActive == true).FirstOrDefault();
        //                //    if (BankCodeNameListVM != null)
        //                //    {
        //                //        data.BankCodeId = BankCodeNameListVM.BranchId.ToString();
        //                //        data.PaymentReceivedViaTypeId = BankCodeNameListVM.Bank_BranchCode;
        //                //    }
        //                //    else
        //                //    {
        //                //        var pBankIds = Convert.ToInt32(data.BankId);
        //                //        BankCodeNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId > 0 && xc.bankId == pBankIds).FirstOrDefault();
        //                //        if (BankCodeNameListVM != null)
        //                //        {
        //                //            data.BankCodeId = BankCodeNameListVM.BranchId.ToString();
        //                //            data.PaymentReceivedViaTypeId = BankCodeNameListVM.Bank_BranchCode;
        //                //        }
        //                //    }
        //                //}

        //            }
        //            if (challanMaster[0].ChallanTrans != null && challanMaster[0].ChallanTrans.Count() > 0)
        //            {
        //                var HeadDetailVMs = new List<ReceiptIncomeDetailAddModelVM>();
        //                var SubDepositHeads = _receiptService.GetAll<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(x => (int)x.RECEIPT_CODE >= 0);
        //                decimal cAmount = decimal.Zero;
        //                foreach (var item in challanMaster[0].ChallanTrans)
        //                {

        //                    var Sub_LedgerId = _receiptService.GetByOptions<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).AccruedLedgerId;
        //                    var LedgerDetails = _receiptService.GetByOptions<COALedgerDetailVM, COALedgerDetail>(m => m.LedgerId == Sub_LedgerId);
        //                    int? Primary_LedgerId = 0, Head_LedgerId = 0;
        //                    if (LedgerDetails != null)
        //                    {
        //                        Primary_LedgerId = LedgerDetails.PrimaryAccountId;
        //                        Head_LedgerId = LedgerDetails.AccountCategoryId;
        //                    }
        //                    var HeadDetailVM = new ReceiptIncomeDetailAddModelVM
        //                    {
        //                        DepositHeadId = Head_LedgerId,
        //                        PrimaryHeadId = Primary_LedgerId,
        //                        SubDepositHeadId = Sub_LedgerId,
        //                        TaxableAmount = item.Amount,
        //                        SGSTPayableAmount = decimal.Zero,
        //                        CGSTPayableAmount = decimal.Zero,
        //                        PimsReceiptHeadId = item.Head_Id,
        //                        PimsReceiptSubHeadId = item.Subhead_Id
        //                    };

        //                    cAmount = cAmount + item.Amount.Value;
        //                    if (SubDepositHeads != null && SubDepositHeads.Count() > 0)
        //                    {
        //                        var SubDepositHeadText = SubDepositHeads.Where(xc => xc.RECEIPT_SUBHEAD_ID == item.Subhead_Id).FirstOrDefault();
        //                        if (SubDepositHeadText != null && !string.IsNullOrEmpty(SubDepositHeadText.RECEIPT_SUB_HEAD1))
        //                        {
        //                            HeadDetailVM.SubDepositHeadText = SubDepositHeadText.RECEIPT_SUB_HEAD1;
        //                        }
        //                    }
        //                    HeadDetailVMs.Add(HeadDetailVM);
        //                }
        //                data.HeadDetailVMs = HeadDetailVMs;
        //                data.ChallanAmount = cAmount.ToString();
        //            }

        //            //challan Details
        //            data.RegistrationId = challanMaster[0].Rid.ToString();
        //            var DepartmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
        //            data.ApplicantName = challanMaster[0].Allottee;
        //            data.Address = challanMaster[0].Address;

        //            if (challanMaster[0].Department_Id == 101)
        //            {
        //                data.DepartmentId = "90";
        //            }
        //            else if (challanMaster[0].Department_Id == 98)
        //            {
        //                data.DepartmentId = "6";
        //            }
        //            else if (challanMaster[0].Department_Id == 99)
        //            {
        //                data.DepartmentId = "2";
        //            }
        //            else if (challanMaster[0].Department_Id == 100)
        //            {
        //                data.DepartmentId = "1";
        //            }
        //            else if (challanMaster[0].Department_Id == 102)
        //            {
        //                data.DepartmentId = "90";
        //            }
        //            else
        //            {
        //                data.DepartmentId = challanMaster[0].Department_Id.ToString();
        //            }

        //            data.Sector = challanMaster[0].Sector_Id.ToString();
        //            data.SectorT = challanMaster[0].Sector_Name;
        //            data.Block = challanMaster[0].Block_Id.ToString();
        //            data.BlockT = challanMaster[0].Block_Name;
        //            data.PlotNo = challanMaster[0].Plot_No;
        //            data.GSTNo = challanMaster[0].GST_No;
        //        }
        //    }
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        public ReceiptPropDetailModelVM GetDetailForReceiptAutomation(string id)
        {
            var data = new ReceiptPropDetailModelVM();
            data.ChallanNo = id;
            data.SourceReferenceNo = null;
            data.VoucherDate = DateTime.Now.ToString(FMSConstant.DD_MMM_YYYY);
            data.FieldDisabled = true;

            var receiptIncomes = GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == id && xc.CanEditReceipt);
            if (receiptIncomes != null && receiptIncomes.Count() > 0)
            {
                data.ChallanExists = true;
                var urlBuilder = new System.UriBuilder(HttpContext.Current.Request.Url.AbsoluteUri)
                {
                    //Path = Url.Action("History", "Receipt", new { id = receiptIncomes[0].ReceiptIncomeId }),
                    Query = null,
                };
                Uri uri = urlBuilder.Uri;
                string url = urlBuilder.ToString();
                data.Link = url;
            }
            else
            {
                int allocationID = 0;
                //var chall = _receiptService.GetAll<ChallanMaster, ChallanMaster>();
                var challanMaster = GetAll<ChallanMaster, ChallanMaster>(x => x.Challan_Id == id && x.Is_Active == true);
                if (challanMaster != null && challanMaster.Count() > 0)
                {
                    data.BankId = challanMaster[0].Bank_Id.Value.ToString();
                    data.BankCodeId = challanMaster[0].Branch_Id.Value.ToString();
                    if (!string.IsNullOrEmpty(data.BankCodeId))
                    {
                        var pBankId = Convert.ToInt32(data.BankId);
                        var bankDetails = GetAll<BankMaster, BankMaster>(xc => xc.bankId == pBankId).FirstOrDefault();
                        if (bankDetails != null)
                        {
                            var bankName = bankDetails.bankName.ToLowerInvariant();
                            var BankNameListVM = GetAll<BankNameListVM, BankMaster>(xc => xc.bankName.Contains(bankName) && xc.IsActive == true).FirstOrDefault();
                            if (BankNameListVM != null)
                            {
                                data.BankId = BankNameListVM.BankId.ToString();
                            }
                            else
                            {
                                BankNameListVM = GetAll<BankNameListVM, BankMaster>(xc => xc.bankId > 0).FirstOrDefault();
                                if (BankNameListVM != null)
                                {
                                    data.BankId = BankNameListVM.BankId.ToString();
                                }
                            }
                        }

                        var pBankCodeId = Convert.ToInt32(data.BankCodeId);
                        var bankCodeDetails = GetAll<BranchMaster, BranchMaster>(xc => xc.branchId == pBankCodeId).FirstOrDefault();
                        if (bankCodeDetails != null)
                        {
                            data.BankCodeId = bankCodeDetails.branchId.ToString();
                            data.PaymentReceivedViaTypeId = bankCodeDetails.Bank_BranchCode;
                        }

                    }
                    var chalT = challanMaster[0].ChallanTrans.Where(c => c.Is_Active == true).ToList();
                    if (chalT != null && chalT.Count() > 0)
                    {
                        var HeadDetailVMs = new List<ReceiptIncomeDetailAddModelVM>();
                        var SubDepositHeads = GetAll<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(x => (int)x.RECEIPT_CODE >= 0);
                        decimal cAmount = decimal.Zero;
                        foreach (var item in chalT)
                        {

                            var Sub_LedgerId = GetByOptions<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).AccruedLedgerId;
                            var LedgerDetails = GetByOptions<COALedgerDetailVM, COALedgerDetail>(m => m.LedgerId == Sub_LedgerId);
                            int? Primary_LedgerId = 0, Head_LedgerId = 0;
                            if (LedgerDetails != null)
                            {
                                Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                                Head_LedgerId = LedgerDetails.AccountCategoryId;
                            }
                            var HeadDetailVM = new ReceiptIncomeDetailAddModelVM
                            {
                                DepositHeadId = Head_LedgerId,
                                PrimaryHeadId = Primary_LedgerId,
                                SubDepositHeadId = Sub_LedgerId,
                                TaxableAmount = item.Amount,
                                SGSTPayableAmount = decimal.Zero,
                                CGSTPayableAmount = decimal.Zero,
                                PimsReceiptHeadId = item.Head_Id,
                                PimsReceiptSubHeadId = item.Subhead_Id
                            };

                            cAmount = cAmount + item.Amount.Value;
                            if (SubDepositHeads != null && SubDepositHeads.Count() > 0)
                            {
                                var SubDepositHeadText = SubDepositHeads.Where(xc => xc.RECEIPT_SUBHEAD_ID == item.Subhead_Id).FirstOrDefault();
                                if (SubDepositHeadText != null && !string.IsNullOrEmpty(SubDepositHeadText.RECEIPT_SUB_HEAD1))
                                {
                                    HeadDetailVM.SubDepositHeadText = SubDepositHeadText.RECEIPT_SUB_HEAD1;
                                }
                            }
                            HeadDetailVMs.Add(HeadDetailVM);
                        }
                        data.HeadDetailVMs = HeadDetailVMs;
                        data.ChallanAmount = cAmount.ToString();
                    }

                    //challan Details
                    data.RegistrationId = challanMaster[0].Rid.ToString();
                    var DepartmentListVM = GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
                    data.ApplicantName = challanMaster[0].Allottee;
                    data.Address = challanMaster[0].Address;

                    if (challanMaster[0].Department_Id == 101)
                    {
                        data.DepartmentId = "90";
                    }
                    else if (challanMaster[0].Department_Id == 98)
                    {
                        data.DepartmentId = "6";
                    }
                    else if (challanMaster[0].Department_Id == 99)
                    {
                        data.DepartmentId = "2";
                    }
                    else if (challanMaster[0].Department_Id == 100)
                    {
                        data.DepartmentId = "1";
                    }
                    else if (challanMaster[0].Department_Id == 102)
                    {
                        data.DepartmentId = "90";
                    }
                    else
                    {
                        data.DepartmentId = challanMaster[0].Department_Id.ToString();
                    }

                    data.Sector = challanMaster[0].Sector_Id.ToString();
                    data.SectorT = challanMaster[0].Sector_Name;
                    data.Block = challanMaster[0].Block_Id.ToString();
                    data.BlockT = challanMaster[0].Block_Name;
                    data.PlotNo = challanMaster[0].Plot_No;
                    data.GSTNo = challanMaster[0].GST_No;
                }
            }
            return data;
        }

        public ChallanViewModel GetChallanDetailsBYId(ChallanViewModel challan)
        {
            var data = (from chlan in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                        where chlan.Challan_Id == chlan.Challan_Id
                        select new ChallanViewModel
                        {
                            Id = chlan.Id,
                            Department_Id = chlan.Department_Id,
                            DepartmentName = chlan.DepartmentMaster.DepartmentName,
                            Challan_Id = challan.Challan_Id,
                            ChallanTypeId = challan.ChallanTypeId,
                            TotalAmount = challan.TotalAmount,
                            Sector = challan.Sector,
                            Sector_Id = challan.Sector_Id,
                            Block = chlan.Block_Name,
                            Block_Id = chlan.Block_Id,
                            Plot_No = chlan.Plot_No,
                            Allottee = chlan.Allottee,
                            Bank_Id = chlan.Bank_Id,
                            BankName = chlan.BankMaster.bankName,
                            Branch_Id = chlan.Branch_Id,
                            BranchName = chlan.BranchMaster.branchName,
                            Account_Number = chlan.Account_Number,
                            IFSCCode = chlan.IFSCCode,
                            PaymentMode = chlan.PaymentMode,
                            OldChallanId = chlan.OldChallanId,
                            TransactionId = chlan.TransactionId,
                            Created_Date = chlan.Created_Date,
                            HtmlContent = chlan.Content
                        }).FirstOrDefault();
            return data;
        }

        public bool SaveIDBIServiceResponse(ChallanViewModel model, string res)
        {
            var flag = false;
            APILog log = new APILog();
            log.ChallanNo = model.Challan_Id;
            log.Message = res;
            //log.Status = "IDBIService";
            log.CreatedDate = DateTime.Now;
            _fMSUnitOfWork.DbSetRepository<APILog>().Add(log);
            try
            {
                _fMSUnitOfWork.Save();
                flag = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return flag;
        }

        public DataSourceResult GetChallanChargeDetailsForEdit(DataSourceRequest request, ChallanViewModel model)
        {
            List<ChallanViewModel> tempData = (List<ChallanViewModel>)HttpContext.Current.Session["TempEditChallanModel"];
            if (model.FilterType == "Edit")
            {
                if (tempData != null && tempData.Count > 0)
                {
                    if (tempData.FirstOrDefault().Challan_Master_Id == model.Challan_Master_Id)
                    {
                        for (int id = 0; id < tempData.Count; id++)
                        {
                            tempData[id].Id = id;
                        }
                    }
                    else
                    {
                        HttpContext.Current.Session["TempEditChallanModel"] = null;
                        tempData = null;
                    }
                    return tempData.ToDataSourceResult(request);
                }
                else
                {
                    return tempData.ToDataSourceResult(request);
                }
            }
            else
            {
                var headMst = GetDataFMS<RECIEPT_HEAD>();
                var subheadMst = GetDataFMS<RECEIPT_SUB_HEAD>();
                var challanTrans = GetDataFMS<ChallanTran>();
                var challantransModel = (from tran in challanTrans
                                         join head in headMst on tran.Head_Id equals head.RECIEPT_CODE
                                         join sub in subheadMst on tran.Subhead_Id equals sub.RECEIPT_SUBHEAD_ID
                                         where tran.Challan_Master_Id == model.Challan_Master_Id && tran.Is_Active == true
                                         select new ChallanViewModel
                                         {
                                             Challan_Master_Id = tran.Challan_Master_Id,
                                             ReceiptHead = head.RECIEPT_HEAD_NAME,
                                             ReceiptHeadId = tran.Head_Id,
                                             ReceiptSubHead = sub.RECEIPT_SUB_HEAD1,
                                             ReceiptSubHeadId = tran.Subhead_Id,
                                             HeadAmount = tran.Amount,
                                             Rid = tran.Rid,
                                             EmployeeName = tran.EmployeeName
                                         }).ToList();
                return challantransModel.ToDataSourceResult(request);
            }
            //return tempData != null ? tempData.ToDataSourceResult(request) : new List<ChallanViewModel>().ToDataSourceResult(request);
        }
        public ChallanViewModel SaveTempChallanChargesForEdit(ChallanViewModel model)
        {
            model.ReturnTypeId = ReturnType.None;
            if (model.ActionType == "Remove")  //remove temp data from challan
            {
                List<ChallanViewModel> dataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempEditChallanModel"];
                dataList.RemoveAt(model.Id);
                model.ReturnTypeId = ReturnType.Removed;
            }
            else //save temp challan data
            {
                List<ChallanViewModel> dataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempEditChallanModel"];
                if (dataList == null || dataList.Count == 0)
                {
                    List<ChallanViewModel> modelList = new List<ChallanViewModel>();
                    modelList.Add(model);
                    HttpContext.Current.Session["TempEditChallanModel"] = modelList;
                    model.ReturnTypeId = ReturnType.Saved;
                }
                else
                {
                    if (dataList.FirstOrDefault().Challan_Master_Id == model.Challan_Master_Id)
                    {
                        int count = 0;
                        foreach (var data in dataList)
                        {
                            if (data.ReceiptHeadId == model.ReceiptHeadId && data.ReceiptSubHeadId == model.ReceiptSubHeadId)
                            {

                                count++;
                            }
                        }

                        if (count == 0)
                        {
                            dataList.Add(model);
                            HttpContext.Current.Session["TempEditChallanModel"] = dataList;
                            model.ReturnTypeId = ReturnType.Saved;
                        }
                        else
                        {
                            model.ReturnTypeId = ReturnType.Exist;
                        }
                    }
                    else
                    {
                        List<ChallanViewModel> modelList = new List<ChallanViewModel>();
                        modelList.Add(model);
                        HttpContext.Current.Session["TempEditChallanModel"] = modelList;
                        model.ReturnTypeId = ReturnType.Saved;
                        return model;
                    }
                }
            }

            return model;
        }

        public ChallanViewModel UpdateChallanDetails(ChallanViewModel model)
        {

            decimal? total = 0;
            List<ChallanViewModel> tempDataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempEditChallanModel"];
            List<ChallanTran> challanTrans = new List<ChallanTran>();
            var challanMaster = GetDataFMS<ChallanMaster>().Where(c => c.Id == model.Id && c.Is_Active == true).FirstOrDefault();
            var modifiedTransList = challanMaster.ModifiedChallanTrans.Where(m => m.Is_Active == true).ToList();
            var challantranList = GetDataFMS<ChallanTran>().Where(c => c.Challan_Master_Id == model.Id && c.Is_Active == true).ToList();
            if (model.ApprovalStatusId == 1)
            {
                if (challanMaster != null)
                {
                    challanMaster.IsEditChallan = false;
                    challanMaster.Modified_Date = DateTime.Now;
                    challanMaster.Modified_By = model.UserId;

                    if (challantranList.Count > 0)
                    {
                        foreach (var item in challantranList)
                        {
                            item.Is_Active = false;
                        }
                        //_fMSUnitOfWork.Save();
                    }

                    if (modifiedTransList != null && modifiedTransList.Count > 0)
                    {
                        foreach (var item in modifiedTransList)
                        {
                            item.Modified_Date = DateTime.Now;
                            item.Is_Active = false;
                            item.Modified_By = model.UserId;
                            item.Remarks = model.Remarks;
                            item.Approval_Date = DateTime.Now;
                            item.IsApproved = true;

                            ChallanTran trans = new ChallanTran();
                            trans.Rid = item.Rid;
                            trans.Challan_Master_Id = item.ChallanId;
                            trans.Head_Id = item.Head_Id;
                            trans.Subhead_Id = item.Subhead_Id;
                            trans.Amount = item.Amount;
                            trans.Is_Active = true;
                            trans.Created_Date = DateTime.Now;
                            trans.Created_By = model.UserId;
                            trans.Remarks = model.Remarks;

                            challanTrans.Add(trans);
                        }
                        if (challanTrans.Count > 0)
                        {
                            challanTrans.ForEach(x => x.Created_Date = DateTime.Now);
                            _fMSUnitOfWork.DbSetRepository<ChallanTran>().AddRange(challanTrans);
                            _fMSUnitOfWork.Save();
                        }
                        UpdateReceiptDetails(model);
                    }
                }
            }
            else if (model.ApprovalStatusId == 2)
            {
                challanMaster.IsEditChallan = null;
                challanMaster.Modified_Date = DateTime.Now;
                challanMaster.Modified_By = model.UserId;

                if (modifiedTransList != null && modifiedTransList.Count > 0)
                {
                    foreach (var item in modifiedTransList)
                    {
                        item.Modified_Date = DateTime.Now;
                        item.Is_Active = false;
                        item.Modified_By = model.UserId;
                        item.Remarks = model.Remarks;
                        item.Approval_Date = DateTime.Now;
                        item.IsApproved = false;
                    }
                    _fMSUnitOfWork.Save();
                }
            }
            return model;
        }
        private bool UpdateReceiptDetails(ChallanViewModel model)
        {
            try
            {
                int SlNo = 0;
                int revSlNo = 0;
                bool flag = false;
                var receiptIncomes = GetDataFMS<ReceiptIncome>().Where(xc => xc.ChallanNo == model.Id.ToString() && xc.CanEditReceipt).FirstOrDefault();
                var receiptIncomeDetailList = GetDataFMS<ReceiptIncomeDetail>().Where(xc => xc.ReceiptIncomeId == receiptIncomes.ReceiptIncomeId && xc.IsActive == true).ToList();
                var challanMst = GetDataFMS<ChallanMaster>().Where(xc => xc.Id == model.Id && xc.Is_Active == true).FirstOrDefault();
                var challanT = challanMst.ChallanTrans.Where(c => c.Is_Active == true).ToList();
                List<AccountTransaction> AccountTransList = new List<AccountTransaction>();
                //var exAccountTras = GetDataFMS<AccountTransaction>().ToList();
                var BankLedgerId = challanMst.BranchMaster.BranchLedgerId;
                LedgerCodeVM LedgerCodeVM = new LedgerCodeVM
                {
                    BankBalance = (int)BankLedgerId
                };
                if (receiptIncomes != null && receiptIncomes.ReceiptIncomeId > 0)
                {
                    AccountTransaction revAccTranBank = new AccountTransaction
                    {
                        VNo = receiptIncomes.VoucherNo,
                        VDate = DateTime.Now,
                        GlCode = LedgerCodeVM.BankBalance,
                        CrAmt = challanMst.TotalAmount,
                        LocalCrAmt = challanMst.TotalAmount,
                        SNO = ++revSlNo,
                        FYId = receiptIncomes.FYCode,
                        CreatedOn = DateTime.Now,
                        CreatedBy = model.UserId,
                        DepartmentID = challanMst.Department_Id,
                        PartyId = 0,
                        TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX,
                        Narration = "BankTrans",
                        Remarks = "BankTrans rev " + model.Remarks
                    };
                    AccountTransList.Add(revAccTranBank);
                    foreach (var item in receiptIncomeDetailList)
                    {
                        var Sub_LedgerId = GetDataFMS<RECEIPT_SUB_HEAD>().Where(m => m.RECEIPT_SUBHEAD_ID == item.ReceiptSubheadId).FirstOrDefault().AccruedLedgerId;
                        var LedgerDetails = GetDataFMS<COALedgerDetail>().Where(m => m.LedgerId == Sub_LedgerId).FirstOrDefault();
                        int? Primary_LedgerId = 0, Head_LedgerId = 0;
                        if (LedgerDetails != null)
                        {
                            Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                            Head_LedgerId = LedgerDetails.AccountCategoryId;
                        }

                        item.IsActive = false;
                        item.ModifiedBy = model.UserId;
                        item.ModifiedOn = DateTime.Now;

                        AccountTransaction revAcctran = new AccountTransaction
                        {
                            VNo = receiptIncomes.VoucherNo,
                            VDate = DateTime.Now,
                            GlCode = (int)Sub_LedgerId,
                            DrAmt = item.TaxableAmount,
                            LocalDrAmt = item.TaxableAmount,
                            SNO = ++revSlNo,
                            FYId = receiptIncomes.FYCode,
                            CreatedOn = DateTime.Now,
                            CreatedBy = model.UserId,
                            DepartmentID = receiptIncomes.DepartmentId,
                            PartyId = 0,
                            TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX,
                            Remarks = "rev " + model.Remarks
                        };

                        AccountTransList.Add(revAcctran);
                    }

                    AccountTransaction accTranBank = new AccountTransaction
                    {
                        VNo = receiptIncomes.VoucherNo,
                        VDate = DateTime.Now,
                        GlCode = LedgerCodeVM.BankBalance,
                        DrAmt = challanMst.TotalAmount,
                        LocalDrAmt = challanMst.TotalAmount,
                        SNO = ++SlNo,
                        FYId = receiptIncomes.FYCode,
                        CreatedOn = DateTime.Now,
                        CreatedBy = model.UserId,
                        DepartmentID = challanMst.Department_Id,
                        PartyId = 0,
                        TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX,
                        Narration = "BankTrans",
                        Remarks = "BankTrans " + model.Remarks
                    };
                    AccountTransList.Add(accTranBank);
                    List<ReceiptIncomeDetail> reciptTransList = new List<ReceiptIncomeDetail>();
                    foreach (var item in challanT)
                    {
                        var Sub_LedgerId = GetDataFMS<RECEIPT_SUB_HEAD>().Where(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).FirstOrDefault().AccruedLedgerId;
                        var LedgerDetails = GetDataFMS<COALedgerDetail>().Where(m => m.LedgerId == Sub_LedgerId).FirstOrDefault();
                        int? Primary_LedgerId = 0, Head_LedgerId = 0;
                        if (LedgerDetails != null)
                        {
                            Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                            Head_LedgerId = LedgerDetails.AccountCategoryId;
                        }
                        ReceiptIncomeDetail receiptIncomeDetails = new ReceiptIncomeDetail();

                        receiptIncomeDetails.ReceiptIncomeId = receiptIncomes.ReceiptIncomeId;
                        receiptIncomeDetails.DepositHeadId = Head_LedgerId;
                        //receiptIncomeDetails.LedgerId = Primary_LedgerId;
                        receiptIncomeDetails.SubDepositHeadId = Sub_LedgerId;
                        receiptIncomeDetails.TaxableAmount = item.Amount;
                        receiptIncomeDetails.SGSTPayableAmount = decimal.Zero;
                        receiptIncomeDetails.CGSTPayableAmount = decimal.Zero;
                        receiptIncomeDetails.IGSTPayableAmount = decimal.Zero;
                        receiptIncomeDetails.IsActive = true;
                        receiptIncomeDetails.ReceiptHeadId = item.Head_Id;
                        receiptIncomeDetails.ReceiptSubheadId = item.Subhead_Id;
                        receiptIncomeDetails.Description = model.Remarks;

                        reciptTransList.Add(receiptIncomeDetails);

                        AccountTransaction acctran = new AccountTransaction
                        {
                            VNo = receiptIncomes.VoucherNo,
                            VDate = DateTime.Now,
                            GlCode = (int)Sub_LedgerId,
                            CrAmt = item.Amount,
                            LocalCrAmt = item.Amount,
                            SNO = ++SlNo,
                            FYId = receiptIncomes.FYCode,
                            CreatedOn = DateTime.Now,
                            CreatedBy = model.UserId,
                            DepartmentID = receiptIncomes.DepartmentId,
                            PartyId = 0,
                            TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX,
                            Remarks = model.Remarks
                        };

                        AccountTransList.Add(acctran);
                    }
                    _fMSUnitOfWork.DbSetRepository<ReceiptIncomeDetail>().AddRange(reciptTransList);
                    _fMSUnitOfWork.DbSetRepository<AccountTransaction>().AddRange(AccountTransList);
                    _fMSUnitOfWork.Save();

                }
                return flag;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public decimal GetTotalTempChallanAmount(decimal? amount, int? challanId)
        {
            decimal totalAmount = 0;
            totalAmount = (decimal)(totalAmount + amount);
            List<ChallanViewModel> dataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempEditChallanModel"];
            if (dataList != null)
            {
                if (dataList.Count > 0)
                {
                    foreach (var data in dataList)
                    {
                        if (data.Challan_Master_Id == challanId)
                        {
                            totalAmount = (decimal)(totalAmount + data.HeadAmount);
                        }
                    }
                }
            }
            return totalAmount;
        }

        public ChallanViewModel SaveUpdatedChallanForApproval(ChallanViewModel model)
        {
            decimal? total = 0;
            try
            {
                List<ChallanViewModel> tempDataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempEditChallanModel"];
                List<ModifiedChallanTran> challanTrans = new List<ModifiedChallanTran>();
                var challanMaster = GetDataFMS<ChallanMaster>().Where(c => c.Id == model.Id && c.Is_Active == true).FirstOrDefault();
                if (challanMaster != null && challanMaster.IsEditChallan != true)
                {
                    if (tempDataList != null && tempDataList.Count > 0)
                    {
                        foreach (var data in tempDataList)
                        {
                            ModifiedChallanTran trans = new ModifiedChallanTran();
                            trans.Rid = data.Rid;
                            trans.ChallanId = model.Id;
                            trans.Head_Id = data.ReceiptHeadId;
                            trans.Subhead_Id = data.ReceiptSubHeadId;
                            trans.Amount = data.HeadAmount;
                            trans.Is_Active = true;
                            trans.Created_Date = DateTime.Now;
                            trans.Created_By = model.UserId;

                            challanTrans.Add(trans);
                            total = total + data.HeadAmount;
                        }
                        if (challanTrans.Count > 0)
                        {
                            challanTrans.ForEach(x => x.Created_Date = DateTime.Now);
                            challanMaster.IsEditChallan = true;
                            _fMSUnitOfWork.DbSetRepository<ModifiedChallanTran>().AddRange(challanTrans);
                            _fMSUnitOfWork.Save();
                        }
                    }
                    model.ReturnTypeId = ReturnType.Saved;
                }
                else
                {
                    model.ReturnTypeId = ReturnType.Exist;
                }
                return model;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataSourceResult GetModifiedChallanChargeDetails(DataSourceRequest request, ChallanViewModel model)
        {
            var headMst = GetDataFMS<RECIEPT_HEAD>();
            var subheadMst = GetDataFMS<RECEIPT_SUB_HEAD>();
            var challanTrans = GetDataFMS<ModifiedChallanTran>();
            var challanmst = GetDataFMS<ChallanMaster>().Where(c => c.Id == model.Challan_Master_Id).FirstOrDefault();
            List<ChallanViewModel> challantransModel = null;
            if (challanmst != null && challanmst.IsEditChallan == true)
            {
                challantransModel = (from tran in challanTrans
                                     join head in headMst on tran.Head_Id equals head.RECIEPT_CODE
                                     join sub in subheadMst on tran.Subhead_Id equals sub.RECEIPT_SUBHEAD_ID
                                     where tran.ChallanId == model.Challan_Master_Id && tran.Is_Active == true
                                     select new ChallanViewModel
                                     {
                                         Id = tran.Id,
                                         Challan_Master_Id = tran.ChallanId,
                                         ReceiptHead = head.RECIEPT_HEAD_NAME,
                                         ReceiptHeadId = tran.Head_Id,
                                         ReceiptSubHead = sub.RECEIPT_SUB_HEAD1,
                                         ReceiptSubHeadId = tran.Subhead_Id,
                                         HeadAmount = tran.Amount,
                                         Rid = tran.Rid,
                                         EmployeeName = tran.EmployeeName
                                     }).ToList();
            }
            return challantransModel.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptHeadListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            bool? ind = null; bool? inst = null; bool? comm = null; bool? res = null; bool? house = null; bool? gh = null; bool? ga = null; bool? jal = null; bool? sal = null; bool? other = null;
            var flag = model.Id == 1 ? inst = true : (model.Id == 2 ? comm = true : (model.Id == 3 ? res = true : (model.Id == 4 ? ind = true : (model.Id == 5 ? house = true : (model.Id == 6 ? gh = true : (model.Id == 7 ? jal = true : (model.Id == 8 ? ga = true : (model.Id == 9 ? sal = true : (other = true)))))))));

            if (_LoginUser != null && _LoginUser.UserID == 1613)
            {
                var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                            where head.IsActive == true //|| head.IsSalaryAndBill == true
                            || ((ind == null || head.IsIndustrial == ind) && (inst == null || head.IsInstitutional == inst) && (comm == null || head.IsCommercial == comm)
                            && (res == null || head.IsResidential == res) && (house == null || head.IsHousing == house) && (gh == null || head.IsGroupHousing == gh)
                            && (ga == null || head.IsGeneralAdmin == ga) && (jal == null || head.IsJal == jal) && (sal == null || head.IsSalaryAndBill == sal)
                            && (other == null || head.IsOther == other))
                            select new DropDownListVM
                            {
                                Text = head.ReceiptHead,
                                Id = (int)head.ReceiptId
                            });

                return list?.ToDataSourceResult(request);
            }
            else
            {
                var HeadList = new List<int?> { 10, 53, 163 };
                var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                            where head.IsActive == true && !HeadList.Contains(head.ReceiptId) //|| head.IsSalaryAndBill == true
                            || ((ind == null || head.IsIndustrial == ind) && (inst == null || head.IsInstitutional == inst) && (comm == null || head.IsCommercial == comm)
                            && (res == null || head.IsResidential == res) && (house == null || head.IsHousing == house) && (gh == null || head.IsGroupHousing == gh)
                            && (ga == null || head.IsGeneralAdmin == ga) && (jal == null || head.IsJal == jal) && (sal == null || head.IsSalaryAndBill == sal)
                            && (other == null || head.IsOther == other))
                            select new DropDownListVM
                            {
                                Text = head.ReceiptHead,
                                Id = (int)head.ReceiptId
                            });

                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetReceiptSubHeadListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>()
                        where head.IsActive == true //&& (model.RefId == 0 || head.ReceiptRefId == model.RefId)
                        select new DropDownListVM
                        {
                            Text = head.ReceiptSubHead,
                            Id = head.ReceiptSubHeadId.Value,
                            RefId = head.ReceiptRefId.Value
                        });
            return list?.ToDataSourceResult(request);
        }

        public ReceiptChallanViewModel SaveAndGenerateSalaryBillChallan(ReceiptChallanViewModel model)
        {
            var _SessionProvider = new SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
            bool flag = true;

            if (flag == true)
            {
                decimal? total = 0;
                ChallanMaster challanMaster = new ChallanMaster
                {
                    //Rid = model.Rid,
                    Department_Id = model.DepartmentId,
                    Sector_Id = model.SectorId,
                    Block_Id = model.BlockId,
                    Plot_No = model.PlotNo,
                    Allottee = model.Allottee,
                    Address = model.Address,
                    Mobile_No = model.MobileNo,
                    Email = model.Email,
                    Bank_Id = model.BankId,
                    Branch_Id = model.BranchId,
                    //challanMaster.Account_Number = model.Account_Number;
                    IFSCCode = model.IFSCCode,
                    ChallanTypeId = model.ChallanTypeId,
                    Created_Date = DateTime.Now,
                    Generate_Date = DateTime.Now,
                    Created_By = _UserInfo != null ? _UserInfo.UserID : 0,
                    Is_Active = true,
                    Is_Verified = false,
                    PAN = model.PAN,
                    GST_No = model.GSTNo,
                    Sector_Name = model.Sector,
                    Block_Name = model.Block,
                    CategoryTypeId = model.CategoryTypeId,
                    ReceivedFromOrg = model.ReceivedOrg,
                    ReceivedFrom = model.ReceivedBank,
                    ChequeDate = model.ChequeDate,
                    ChequeNumber = model.ChequeNumber,
                    TotalAmount = model.ChallanTypeId == 4 && model.DepositedAmount != null ? model.DepositedAmount : null,
                    PaymentMode = model.PaymentMode,
                    BankAccountNumber = model.BankAccountNumber,
                    FinancialYear = _FY.FYYearCode
                };

                //save challan master
                _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().Add(challanMaster);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();

                var challanId = challanMaster.Id;
                model.Id = challanMaster.Id;
                model.ChallanId = challanMaster.Challan_Id;
                if (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT)
                {
                    challanMaster.Account_Number = !string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.ChallanId : model.AccountNo;
                    model.AccountNo = challanMaster.Account_Number;
                }
                else if (model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT)
                {
                    if (model.BankId == 15)
                    {
                        challanMaster.Account_Number = !string.IsNullOrEmpty(model.FixedAccountNumber) ? model.FixedAccountNumber + model.ChallanId : (!string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.ChallanId : model.AccountNo);
                    }
                    else
                    {
                        challanMaster.Account_Number = !string.IsNullOrEmpty(model.FixedAccountNumber) ? model.FixedAccountNumber : (!string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.ChallanId : model.AccountNo);
                    }
                    model.AccountNo = challanMaster.Account_Number;
                }
                else
                {
                    challanMaster.Account_Number = model.AccountNo;
                }

                List<ChallanTran> challanTrans = new List<ChallanTran>();
                List<ChallanTransactionDetail> _ChallanTransactionDetail = new List<ChallanTransactionDetail>();
                foreach (var data in model.ReceiptTransactionList)
                {
                    ChallanTran trans = new ChallanTran
                    {
                        Challan_Master_Id = model.Id,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubHeadId,
                        Amount = data.Amount,
                        EmployeeCode = data.EmployeeCode,
                        EmployeeName = data.EmployeeName,
                        ReferenceId = data.ReferenceId,
                        Is_Active = true,
                        Created_By = _UserInfo != null ? _UserInfo.UserID : 0,
                        Created_Date = DateTime.Now
                    };
                    challanTrans.Add(trans);

                    ChallanTransactionDetail _Transaction = new ChallanTransactionDetail
                    {
                        Challan_Master_Id = model.Id,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubHeadId,
                        Head_Amount = data.Amount,
                        //CGST_Amount = data.CGST_Amount,
                        //SGST_Amount = data.SGST_Amount,
                        //IGST_Amount = data.IGST_Amount,
                        EmployeeId = data.RegistrationId,
                        EmployeeCode = data.EmployeeCode,
                        EmployeeName = data.EmployeeName,
                        ReferenceId = data.ReferenceId,
                        Is_Active = true,
                        Created_By = _UserInfo != null ? _UserInfo.UserID : 0,
                        Created_Date = DateTime.Now
                    };
                    _ChallanTransactionDetail.Add(_Transaction);

                    total = total + data.Amount;
                }
                challanMaster.ChallanTrans = challanTrans;

                model.TotalAmount = total;
                challanMaster.TotalAmount = model.TotalAmount;
                //save challan trans
                _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().AddRange(challanTrans);
                _fMSUnitOfWork.DbEntityContext.Set<ChallanTransactionDetail>().AddRange(_ChallanTransactionDetail);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();

                ////save challan master
                //_fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().Add(challanMaster);
                //_fMSUnitOfWork.DbEntityContext.SaveChanges();

                //model.Id = challanMaster.Id;
                //model.ChallanId = challanMaster.Id.ToString();

                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;

                var challanDetail = ReceiptChallanExtension.GetChallanChargesTableForEmployee(model);
                var applicantDetail = string.Empty;
                var footer = ReceiptChallanExtension.GetChallanFooterTemplateForEmployee(model);

                string content = string.Empty;

                if (model.ChallanTypeId == 4)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;border-right: 1px solid black;'> " + challanDetail + "</td></tr></table>";
                    bankCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                    adminCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }

                challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;

                var exChallan = _fMSUnitOfWork.DbSetRepository<ChallanMaster>().FirstOrDefault(x => x.Id == model.Id);
                exChallan.Content = challanTemplate;
                _fMSUnitOfWork.Save();

                var originalChallan = new OriginalChallan
                {
                    ChallanId = model.ChallanId,
                    PrintContent = challanTemplate,
                    CreatedDate = DateTime.Now
                };
                var rawChallan = _fMSUnitOfWork.DbEntityContext.Set<OriginalChallan>().Add(originalChallan);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();

                model.HtmlContent = challanTemplate;
                model.ReturnType = "SUCCESS";
                return model;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch; //Constants.Mismatch;
                return model;
            }
        }

        public ReceiptChallanViewModel VerifyChallanAndReceipt(ReceiptChallanViewModel model)
        {
            var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c => c.Id == model.ChallanNo);
            if (_ExChallan != null)
            {
                model.HtmlContent = _ExChallan.Content;

                var _Receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanNo.ToString() && r.CanEditReceipt != false);
                if (_Receipt != null)
                {
                    model.ClearanceDate = _Receipt.ClearanceDate;
                    model.DepositDate = _Receipt.DepositeDate;
                    model.ReturnType = "Authority Received Payment";
                }
                else
                {
                    model.ReturnType = "Authority did not get Payment.(Receipt not generated)";
                }
            }
            else
            {
                model.ReturnType = "Challan does not exist";
            }
            return model;
        }

        public DataSourceResult GetAllReceiptHeadListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                        where head.IsActive == true
                        select new DropDownListVM
                        {
                            Text = head.ReceiptHead,
                            Id = (int)head.ReceiptId
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBankListForChallanAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from bnk in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                        join brnch in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on bnk.bankId equals brnch.bankId
                        where bnk.IsActive == true && brnch.IsActive == true && brnch.IsChallanAccount == true
                        && (model.IsNGT == null || brnch.Is_NGT == model.IsNGT)
                        //&& bnk.BankType == "Debit" && brnch.BranchType == "Debit" && bnk.bankId != 38
                        select new BankViewModel
                        {
                            BankId = bnk.bankId,
                            BranchId = brnch.branchId,
                            BankName = bnk.bankName,
                            BankType = bnk.BankType,
                            BranchName = brnch.branchName,
                            AccountNumber = brnch.accountNumber,
                            IFSCcode = brnch.IFSCcode,
                            BanksBranchCode = brnch.Bank_BranchCode,
                            Prefix = brnch.Prefix,
                            FixedAccountNumber = brnch.FixedAccountNumber,
                            OnlineChallanText = brnch.OnlineChallanText,
                            OfflineChallanText = brnch.OfflineChallanText,
                            IsChallanAccount = brnch.IsChallanAccount,
                            IsDebitAccount = brnch.IsDebitAccount,
                            IsCreditAccount = brnch.IsCreditAccount,
                            IsAccountOffline = brnch.IsAccountOffline,
                            IsAccountOnline = brnch.IsAccountOnline,
                            IsNGT = brnch.Is_NGT,
                        });
            return list?.ToDataSourceResult(request);
        }

        public ChallanViewModel SaveAndGenerateChallan(ChallanViewModel model)
        {
            if (model.ChallanTypeId == 1 || model.ChallanTypeId == 2)
            {
                if(model.Rid != null && model.Rid > 0)
                {
                    var _ExPimsProperty = _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>().FirstOrDefault(x => x.RegistrationId == model.Rid);
                    if (_ExPimsProperty != null)
                    {
                        model.Sector_Id = _ExPimsProperty.SectorId;
                        model.Sector = model.Sector ?? _ExPimsProperty.SectorName;
                        model.Block_Id = _ExPimsProperty.BlockId;
                        model.Block = model.Block ?? _ExPimsProperty.BlockName;
                        model.Plot_No = model.Plot_No ?? _ExPimsProperty.PlotNo;
                    }
                }
            }

            if (model.Sector_Id == null)
            {
                var _sectorName = string.IsNullOrEmpty(model.Sector) ? "NA" : model.Sector;
                var _Sector = _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().FirstOrDefault(x => x.SectorName == _sectorName);
                if (_Sector != null)
                {
                    model.Sector_Id = _Sector.SectorId;
                }
            }

            if (model.Block_Id == null)
            {
                var _blockName = string.IsNullOrEmpty(model.Block) ? "NA" : model.Block;
                var _Block = _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>().FirstOrDefault(x => x.BlockName == _blockName);

                if (_Block != null)
                {
                    model.Block_Id = _Block.BlockId;
                }
            }

            if (string.IsNullOrEmpty(model.DepartmentName))
            {
                model.DepartmentName = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(x => x.DepartmentId == model.Department_Id).DepartmentName;
            }
            var _DivisionId = model.DivisionId == null ? (model.CategoryTypeId == null ? model.Department_Id : model.CategoryTypeId) : model.DivisionId;
            var _Division = new DivisionMaster();
            if(model.DivisionId == null && model.CategoryTypeId == null)
            {
                _Division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x => x.DepartmentId == model.Department_Id && x.IsActive == true);
                model.DivisionId = _Division.DivisionId;
                model.CategoryTypeId = _Division.DivisionId;
                model.Division = _Division.DivisionName;
            }
            else
            {
                _Division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x => x.DivisionId == _DivisionId && x.IsActive == true);
                model.DivisionId = _Division.DivisionId;
                model.CategoryTypeId = _Division.DivisionId;
                model.Division = _Division.DivisionName;
            }


            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
            if (model.TransactionHeadList != null && model.TransactionHeadList.Count > 0)
            {
                decimal? total = 0;
                ChallanMaster challanMaster = new ChallanMaster
                {
                    Rid = model.Rid,
                    Department_Id = model.Department_Id,
                    Sector_Id = model.Sector_Id,
                    Block_Id = model.Block_Id,
                    Plot_No = model.Plot_No,
                    Allottee = model.Allottee,
                    Address = model.Address,
                    Mobile_No = model.Mobile_No,
                    Email = model.Email,
                    Bank_Id = model.Bank_Id,
                    Branch_Id = model.Branch_Id,
                    //Account_Number = model.Account_Number,
                    IFSCCode = model.IFSCCode,
                    PAN = model.PAN,
                    GST_No = model.GST_No,
                    Created_Date = DateTime.Now,
                    Generate_Date = DateTime.Now,
                    Created_By = _LoginUser != null ? _LoginUser.UserID : 0,//
                    Is_Active = true,
                    Is_Verified = false,
                    Sector_Name = model.Sector,
                    Block_Name = model.Block,
                    ServiceRequestNo = model.ServiceRequestNo,
                    ChallanTypeId = model.ChallanTypeId,
                    CategoryTypeId = model.CategoryTypeId,
                    ReceivedFromOrg = model.ReceivedOrg,
                    ReceivedFrom = model.ReceivedBank,
                    ChequeDate = model.ChequeDate,
                    ChequeNumber = model.ChequeNumber,
                    TotalAmount = model.ChallanTypeId == 4 && model.DepositedAmount != null ? model.DepositedAmount : null,
                    PaymentMode = model.PaymentMode,
                    BankAccountNumber = model.BankAccountNumber,
                    FormNumber = model.FormNumber,
                    Comment = model.Comment,
                    OldChallanId = model.OldChallanId,
                    FinancialYear = _FY.FYYearCode,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    DueDate = model.DueDate,
                    PropertyTypeId = model.PropertyTypeId
                };

                _fMSUnitOfWork.DbSetRepository<ChallanMaster>().Add(challanMaster);
                _fMSUnitOfWork.Save();

                var challanId = challanMaster.Id;
                model.Id = challanMaster.Id;
                model.Challan_Id = challanMaster.Challan_Id;
                var _Bank = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(x => x.branchId == model.Branch_Id);
                var _VirtualAccountNo = _Bank.accountNumber;
                if (model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_RTGS_NEFT_IMPS.ToUpperInvariant() || model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_RTGS_NEFT.ToUpperInvariant())
                {
                    //challanMaster.Account_Number = !string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.Challan_Id : model.Account_Number;
                    //model.Account_Number = challanMaster.Account_Number;
                    _VirtualAccountNo = !string.IsNullOrEmpty(_Bank.Prefix) ? (_Bank.Prefix + model.Challan_Id) : _Bank.accountNumber;
                    challanMaster.Account_Number = _VirtualAccountNo;
                    model.Account_Number = _VirtualAccountNo;
                }
                else if (model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_DD_CASH_FT.ToUpperInvariant())
                {
                    if (model.Bank_Id == 15)
                    {
                        _VirtualAccountNo = !string.IsNullOrEmpty(_Bank.FixedAccountNumber) ? (_Bank.FixedAccountNumber + model.Challan_Id) : (!string.IsNullOrEmpty(_Bank.Prefix) ? (_Bank.Prefix + model.Challan_Id) : _Bank.accountNumber);
                        //challanMaster.Account_Number = !string.IsNullOrEmpty(_Bank.FixedAccountNumber) ? (_Bank.FixedAccountNumber + model.Challan_Id) : (!string.IsNullOrEmpty(_Bank.Prefix) ? (_Bank.Prefix + model.Challan_Id) : _Bank.accountNumber);
                        challanMaster.Account_Number = _VirtualAccountNo;
                        model.Account_Number = _VirtualAccountNo;
                    }
                    else
                    {
                        //challanMaster.Account_Number = !string.IsNullOrEmpty(model.FixedAccountNumber) ? model.FixedAccountNumber : (!string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.Challan_Id : model.Account_Number);
                        _VirtualAccountNo = !string.IsNullOrEmpty(_Bank.FixedAccountNumber) ? _Bank.FixedAccountNumber : (!string.IsNullOrEmpty(_Bank.Prefix) ? _Bank.Prefix + model.Challan_Id : _Bank.accountNumber);
                        challanMaster.Account_Number = _VirtualAccountNo;
                        model.Account_Number = _VirtualAccountNo;
                    }
                    //model.Account_Number = challanMaster.Account_Number;
                }
                else
                {
                    //challanMaster.Account_Number = model.Account_Number;
                    challanMaster.Account_Number = _Bank.accountNumber;
                    model.Account_Number = _Bank.accountNumber;
                }

                var _ChallanExtension = new ChallanExtension
                {
                    ChallanId = model.Id,
                    DivisionId = model.DivisionId,
                    VendingZoneId = model.VendingZoneId,
                    ControlNo = model.ControlNo == null ? null : model.ControlNo.ToString(),
                    EventId = model.EventId,
                    SchemeId = model.SchemeId,
                    JalChallanId = model.JalChallanId,
                    ConsumerNo = model.ConsumerNumber,
                    Connection = model.ConnectionType,
                    BillPeriod = model.BillPeriod,
                    PipeSize = model.PipeSize,
                    PropertyType = model.PropertyType,
                    PaymentDueDate = model.PaymentDueDate,
                    Description = "PUBLIC PORTAL CHALLAN", //model.Description,
                    UDF01 = model.ChallanType, //model.UDF01,
                    UDF02 = model.Allottee, //model.UDF02,
                    UDF03 = model.Division, //model.UDF03,
                    UDF04 = model.PropertyType, //model.UDF04,
                    UDF05 = model.UDF05,
                    UDF06 = model.UDF06,
                    UDF07 = model.UDF07,
                    UDF08 = model.UDF08,
                    UDF09 = model.UDF09,
                    UDF10 = model.TotalAmountInWords //model.UDF10
                };
                _fMSUnitOfWork.DbSetRepository<ChallanExtension>().Add(_ChallanExtension);

                List<ChallanTransactionDetail> _TransactionList = new List<ChallanTransactionDetail>();
                List<ChallanTran> challanTrans = new List<ChallanTran>();
                foreach (var data in model.TransactionHeadList)
                {
                    ChallanTran trans = new ChallanTran
                    {
                        Rid = data.RId,
                        Challan_Master_Id = model.Id,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubHeadId,
                        Amount = data.HeadAmount,
                        Is_Active = true,
                        EmployeeCode = data.EmployeeCode,
                        EmployeeName = data.EmployeeName,
                        ReferenceId = data.ReferenceId,
                        Remarks = data.Remarks,
                        Created_By = _LoginUser!= null ? _LoginUser.UserID : 0,
                        Created_Date = DateTime.Now
                    };

                    ChallanTransactionDetail _Transaction = new ChallanTransactionDetail
                    {
                        Rid = data.RId,
                        Challan_Master_Id = model.Id,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubHeadId,
                        Head_Amount = data.HeadAmount,
                        CGST_Amount = data.CGST,
                        SGST_Amount = data.SGST,
                        IGST_Amount = data.IGST,
                        Head_Total = data.TotalAmount,
                        Is_Active = true,
                        EmployeeCode = data.EmployeeCode,
                        EmployeeName = data.EmployeeName,
                        ReferenceId = data.ReferenceId,
                        Remarks = data.Remarks,
                        Created_By = _LoginUser != null ? _LoginUser.UserID : 0,
                        Created_Date = DateTime.Now
                    };

                    challanTrans.Add(trans);
                    _TransactionList.Add(_Transaction);
                    total = total + data.HeadAmount;
                }

                model.TotalAmount = total;
                challanMaster.TotalAmount = model.TotalAmount; // add fields
                if (challanTrans.Count > 0)
                {
                    challanTrans.ForEach(x => x.Created_Date = DateTime.Now);
                    _fMSUnitOfWork.DbSetRepository<ChallanTran>().AddRange(challanTrans);
                    _fMSUnitOfWork.DbSetRepository<ChallanTransactionDetail>().AddRange(_TransactionList);
                    _fMSUnitOfWork.Save();
                }

                //dbContext.SaveChanges();
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                ////var header = GetBankChallanHeaderTemplate(challan);
                //var challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetChallanChargesTable(model) : GetChallanChargesTableForEmployee(model);
                //var applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetApplicantTable(model) : string.Empty;
                //var footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? GetChallanFooterTemplate(model) : GetChallanFooterTemplateForEmployee(model);

                string challanDetail = string.Empty;
                string applicantDetail = string.Empty;
                string footer = string.Empty;


                if (model.ChallanTypeId == 1 || model.ChallanTypeId == 6 || model.ChallanTypeId == 7)
                {
                    challanDetail = NDAChallanExtension.GetPropertyChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetPropertyApplicantTemplate(model);
                    footer = NDAChallanExtension.GetChallanFooterTemplate(model);
                }
                else if (model.ChallanTypeId == 2)
                {
                    challanDetail = NDAChallanExtension.GetJalChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetJalApplicantTemplate(model);
                    footer = NDAChallanExtension.GetChallanFooterTemplate(model);
                }
                else if (model.ChallanTypeId == 3)
                {
                    challanDetail = NDAChallanExtension.GetGeneralAdminChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetGeneralAdminApplicantTemplate(model);
                    footer = NDAChallanExtension.GetChallanFooterTemplate(model);
                }
                else if (model.ChallanTypeId == 4)
                {
                    challanDetail = NDAChallanExtension.GetEmployeeChargesTemplate(model);
                    //applicantDetail = ApiChallanExtension.GetGeneralAdminApplicantTemplate(model);
                    footer = NDAChallanExtension.GetEmployeeFooterTemplate(model);
                }
                else
                {
                    challanDetail = NDAChallanExtension.GetOtherChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetOtherApplicantTemplate(model);
                    footer = NDAChallanExtension.GetChallanFooterTemplate(model);
                }

                string content = string.Empty;

                if (model.PaymentMode == "Online")
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> "
                        + challanDetail + "</td><td style='width:50%;'>"
                        + applicantDetail + " </td></tr></table>";
                    challanTemplate = NDAChallanExtension.GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                }
                else
                {
                    //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    if (model.ChallanTypeId == 1 || model.ChallanTypeId == 6 || model.ChallanTypeId == 7)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    if (model.ChallanTypeId == 2)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    if (model.ChallanTypeId == 3)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    if (model.ChallanTypeId == 4)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";
                        bankCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    if (model.ChallanTypeId == 5)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;

                    //challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                }

                var exChallan = _fMSUnitOfWork.DbSetRepository<ChallanMaster>().FirstOrDefault(x => x.Id == model.Id);
                exChallan.Content = challanTemplate;
                _fMSUnitOfWork.Save();

                var originalChallan = new OriginalChallan
                {
                    ChallanId = model.Challan_Id,
                    PrintContent = challanTemplate,
                    CreatedDate = DateTime.Now
                };
                var rawChallan = _fMSUnitOfWork.DbSetRepository<OriginalChallan>().Add(originalChallan);
                _fMSUnitOfWork.Save();

                model.HtmlContent = challanTemplate;
                model.Message = "SUCCESS";
                return model;
            }
            else
            {
                model.ReturnTypeId = FMSConstant.RESPONSE_MISMATCH; //Constants.Mismatch;
                model.Message = "FAILED";
                return model;
            }
        }

        public ChallanViewModel GetDetailsByIdToDownloadChallan(ChallanViewModel model)
        {
            var data = (from chlan in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                        where chlan.Id == model.Id
                        select new ChallanViewModel
                        {
                            Id = chlan.Id,
                            Rid = chlan.Rid,
                            Department_Id = chlan.Department_Id,
                            DepartmentName = chlan.DepartmentMaster.DepartmentName,
                            Challan_Id = chlan.Challan_Id,
                            ChallanTypeId = chlan.ChallanTypeId,
                            TotalAmount = chlan.TotalAmount,
                            Sector = chlan.Sector_Name,
                            Sector_Id = chlan.Sector_Id,
                            Block = chlan.Block_Name,
                            Block_Id = chlan.Block_Id,
                            Plot_No = chlan.Plot_No,
                            Allottee = chlan.Allottee,
                            Address = chlan.Address,
                            Mobile_No = chlan.Mobile_No,
                            Email = chlan.Email,
                            PAN = chlan.PAN,
                            GST_No = chlan.GST_No,
                            Bank_Id = chlan.Bank_Id,
                            BankName = chlan.BankMaster.bankName,
                            Branch_Id = chlan.Branch_Id,
                            BranchName = chlan.BranchMaster.branchName,
                            Account_Number = chlan.Account_Number,
                            IFSCCode = chlan.IFSCCode,
                            PaymentMode = chlan.PaymentMode == "Online" ? "ONLINE" : chlan.PaymentMode + " (" + chlan.BranchMaster.OnlineChallanText + ")",
                            PaymentType = chlan.PaymentMode,
                            OldChallanId = chlan.OldChallanId,
                            Comment = chlan.Comment,
                            ReceivedFrom = chlan.ReceivedFrom,
                            ReceivedFromOrg = chlan.ReceivedFromOrg,
                            ChequeNumber = chlan.ChequeNumber,
                            ChequeDate = chlan.ChequeDate,
                            TransactionId = chlan.TransactionId,
                            ReceiptNumber = chlan.ReceiptNumber,
                            Created_Date = chlan.Created_Date,
                            Generate_Date = chlan.Generate_Date,
                            Is_Verified = chlan.Is_Verified,
                            Is_Active = chlan.Is_Active,
                            CategoryTypeId = chlan.CategoryTypeId,
                            CategoryName = "",
                            FormNumber = chlan.FormNumber,
                            ServiceRequestNo = chlan.ServiceRequestNo
                        }).FirstOrDefault();
            if (data != null)
            {
                data.TotalAmountInWords = Utility.ConvertNumberIntoWords((long)data.TotalAmount);

                var _Extension = _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().FirstOrDefault(x => x.ChallanId == data.Id);
                if (_Extension != null)
                {
                    if (int.TryParse(_Extension.ControlNo, out int value))
                    {
                        data.ControlNo = value;
                    }

                    data.DivisionId = _Extension.DivisionId;
                    data.VendingZoneId = _Extension.VendingZoneId;
                    //data.ControlNo = string.IsNullOrEmpty(_Extension.ControlNo) ? 0 : Convert.ToInt32(_Extension.ControlNo);
                    data.EventId = _Extension.EventId;
                    data.SchemeId = _Extension.SchemeId;
                    data.JalChallanId = _Extension.JalChallanId;
                    data.ConsumerNumber = _Extension.ConsumerNo;
                    data.ConnectionType = _Extension.Connection;
                    data.BillPeriod = _Extension.BillPeriod;
                    data.PipeSize = _Extension.PipeSize;
                    data.PropertyType = _Extension.PropertyType;
                    data.PaymentDueDate = _Extension.PaymentDueDate;
                    data.Description = _Extension.Description;
                    data.UDF01 = _Extension.UDF01;
                    data.UDF02 = _Extension.UDF02;
                    data.UDF03 = _Extension.UDF03;
                    data.UDF04 = _Extension.UDF04;
                    data.UDF05 = _Extension.UDF05;
                    data.UDF06 = _Extension.UDF06;
                    data.UDF07 = _Extension.UDF07;
                    data.UDF08 = _Extension.UDF08;
                    data.UDF09 = _Extension.UDF09;
                    data.UDF10 = _Extension.UDF10;
                }

                var _trans = (from ctr in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                              join rhd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on ctr.Head_Id equals rhd.ReceiptId
                              join shd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on ctr.Subhead_Id equals shd.ReceiptSubHeadId
                              where ctr.Challan_Master_Id == data.Id
                              select new ChallanTransViewModel
                              {
                                  Id = ctr.Id,
                                  RId = ctr.Rid,
                                  ChallanMasterId = ctr.Challan_Master_Id,
                                  ReceiptHeadId = ctr.Head_Id,
                                  ReceiptHead = rhd.ReceiptHead,
                                  ReceiptSubHeadId = ctr.Subhead_Id,
                                  ReceiptSubHead = shd.ReceiptSubHead,
                                  HeadAmount = ctr.Amount,
                                  IsActive = ctr.Is_Active,
                                  EmployeeCode = ctr.EmployeeCode,
                                  EmployeeName = ctr.EmployeeName,
                                  ReferenceId = ctr.ReferenceId,
                                  Remarks = ctr.Remarks,
                                  Debit = ctr.Amount < 0 ? ctr.Amount : 0,
                                  Credit = ctr.Amount > 0 ? ctr.Amount : 0,
                              }).ToList();
                data.TransactionHeadList = _trans;
            }
            return data;
        }

        public EmployeeMasterVM GetEmployeeBasicInfoById(int empId)
        {
            //var _Emp = _fMSUnitOfWork.DbEntityContext.Set<EmployeeMaster>().FirstOrDefault(x => x.EmployeeId == empId);
            //var model = mapper.Map<EmployeeMasterVM>(_Emp);
            //return model;

            var _emp = (from emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>()
                        where emp.EmployeeId == empId
                        select new EmployeeMasterVM
                        {
                            Id = emp.Id,
                            EmployeeId = emp.EmployeeId,
                            EmployeeName = emp.EmployeeName,
                            EmployeeCode = emp.EmployeeCode,
                            EmployeeType = emp.EmployeeType,
                            EmployeeTypeId = emp.EmployeeTypeId,
                            EmployeeClassId = emp.EmployeeClassId,
                            Gender = emp.Gender,
                            CategoryId = emp.CategoryId,
                            Category = emp.Category,
                            DateOfBirth = emp.DateOfBirth,
                            JoiningDate = emp.JoiningDate,
                            RetiermentDate = emp.RetiermentDate,
                            PermanentAddress = emp.PermanentAddress,
                            CorrespondAddress = emp.CorrespondAddress,
                            PhoneNo = emp.PhoneNo,
                            MobileNo = emp.MobileNo,
                            PAN = emp.PAN,
                            AadharNo = emp.AadharNo,
                            Email = emp.Email,
                            BankName = emp.BankName,
                            BranchAddress = emp.BranchAddress,
                            IFSCCode = emp.IFSCCode,
                            AccountNo = emp.AccountNo,
                            PaymentModeId = emp.PaymentModeId,
                            PaymentMode = emp.PaymentMode,
                            StatusId = emp.StatusId,
                            IsActive = emp.IsActive,
                            ServiceStatus = emp.ServiceStatus,
                            ServiceStatusId = emp.ServiceStatusId,
                            Description = emp.Description,
                            EDF1 = emp.EDF1,
                            EDF2 = emp.EDF2,
                            EDF3 = emp.EDF3,
                            EDF4 = emp.EDF4,
                            EDF5 = emp.EDF5
                        }).FirstOrDefault();
            return _emp;
        }

        public DataSourceResult GetReceiptHeadMasterAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            bool? ind = null; bool? inst = null; bool? comm = null; bool? res = null; bool? house = null; bool? gh = null; bool? ga = null; bool? jal = null; bool? sal = null; bool? other = null;
            var flag = model.Id == 1 ? inst = true : (model.Id == 2 ? comm = true : (model.Id == 3 ? res = true : (model.Id == 4 ? ind = true : (model.Id == 5 ? house = true : (model.Id == 6 ? gh = true : (model.Id == 7 ? jal = true : (model.Id == 8 ? ga = true : (model.Id == 9 ? sal = true : (other = true)))))))));

            var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>()
                        where head.IsActive == true //|| head.IsSalaryAndBill == true
                        || ((ind == null || head.IsIndustrial == ind) && (inst == null || head.IsInstitutional == inst) && (comm == null || head.IsCommercial == comm)
                        && (res == null || head.IsResidential == res) && (house == null || head.IsHousing == house) && (gh == null || head.IsGroupHousing == gh)
                        && (ga == null || head.IsGeneralAdmin == ga) && (jal == null || head.IsJal == jal) && (sal == null || head.IsSalaryAndBill == sal)
                        && (other == null || head.IsOther == other))
                        select new ReceiptHeadMasterVM
                        {
                            Id = head.Id,
                            ReceiptId = head.ReceiptId,
                            ReceiptHead = head.ReceiptHead,
                            ReceiptCode = head.ReceiptCode,
                            ReceiptRefId = head.ReceiptRefId,
                            AccountRefId = head.AccountRefId,
                            AccountTypeId = head.AccountTypeId,
                            OtherRefId = head.OtherRefId,
                            LedgerId = head.LedgerId,
                            IsInstitutional = head.IsInstitutional,
                            IsCommercial = head.IsCommercial,
                            IsResidential = head.IsResidential,
                            IsIndustrial = head.IsIndustrial,
                            IsHousing = head.IsHousing,
                            IsGroupHousing = head.IsGroupHousing,
                            IsBuildingCell = head.IsBuildingCell,
                            IsGeneralAdmin = head.IsGeneralAdmin,
                            IsJal = head.IsJal,
                            IsSalaryAndBill = head.IsSalaryAndBill,
                            IsOther = head.IsOther,
                            IsGSTApplied = head.IsGSTApplied,
                            IsActive = head.IsActive,
                            OrderId = head.OrderId,
                            Description = head.Description,
                            RDF01 = head.RDF01,
                            RDF02 = head.RDF02,
                            RDF03 = head.RDF03
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptGSTEnablementAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>()
                        where head.IsActive == true
                        select new ReceiptGSTEnablementVM
                        {
                            Id = head.Id,
                            ReceiptRefId = head.ReceiptRefId,
                            InInstitutional = head.InInstitutional,
                            InCommercial = head.InCommercial,
                            InResidential = head.InResidential,
                            InIndustrial = head.InIndustrial,
                            InHousing = head.InHousing,
                            InGroupHousing = head.InGroupHousing,
                            InGeneralAdmin = head.InGeneralAdmin,
                            InBuildingCell = head.InBuildingCell,
                            InJal = head.InJal,
                            InSalaryAndBill = head.InSalaryAndBill,
                            InOther = head.InOther,
                            IsActive = head.IsActive,
                            Description = head.Description,
                            MinTurnOver = head.MinTurnOver
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetGeneralPropertyCategoryAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from cat in _fMSUnitOfWork.DbEntityContext.Set<GeneralCategoryMaster>()
                        where (model.Id == 0 || cat.CategoryId == model.Id)
                        select new DropDownListVM
                        {
                            Text = cat.CategoryName,
                            Id = cat.CategoryId
                        });
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetVendingZoneListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from vzon in _fMSUnitOfWork.DbEntityContext.Set<VendingZoneMaster>()
                        where (model.RefId == 0 || vzon.VZoneId == model.RefId)
                        select new DropDownListVM
                        {
                            Id = vzon.VZoneId,
                            Text = vzon.VendingZone.ToUpper(),
                            RefId = vzon.VZoneId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            model.FilterType = string.IsNullOrEmpty(model.FilterType) ? "ERP" : "PIMS";
            if (model.FilterType.ToUpperInvariant() == "PIMS")
            {
                var list = (from sctr in _fMSUnitOfWork.DbEntityContext.Set<VUPropertySector>()
                            where sctr.PIMS_SectorId != null
                            select new DropDownListVM
                            {
                                Id = model.FilterType == "PIMS" ? sctr.PIMS_SectorId.Value : sctr.ERP_SectorId,
                                RefId = model.FilterType == "PIMS" ? sctr.PIMS_SectorId.Value : sctr.ERP_SectorId,
                                Text = model.FilterType == "PIMS" ? sctr.PIMS_SectorName : sctr.ERP_SectorName,
                                Value = model.FilterType == "PIMS" ? sctr.PIMS_SectorName : sctr.ERP_SectorName
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from sctr in _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>()
                            where sctr.IsActive==true
                            select new DropDownListVM
                            {
                                Id = sctr.SectorId,
                                RefId = sctr.SectorId,
                                Text = sctr.SectorName,
                                Value = sctr.SectorName
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetBlockListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            model.FilterType = string.IsNullOrEmpty(model.FilterType) ? "ERP" : "PIMS";
            if (model.FilterType.ToUpperInvariant() == "PIMS")
            {
                var list = (from blok in _fMSUnitOfWork.DbEntityContext.Set<VUPropertyBlock>()
                            where blok.PIMS_BlockId != null
                            select new DropDownListVM
                            {
                                Id = model.FilterType == "PIMS" ? blok.PIMS_BlockId.Value : blok.ERP_BlockId,
                                RefId = model.FilterType == "PIMS" ? blok.PIMS_BlockId.Value : blok.ERP_BlockId,
                                Text = model.FilterType == "PIMS" ? blok.PIMS_BlockName : blok.ERP_BlockName,
                                Value = model.FilterType == "PIMS" ? blok.PIMS_BlockName : blok.ERP_BlockName
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from blok in _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>()
                            where blok.IsActive==true
                            select new DropDownListVM
                            {
                                Id = blok.BlockId,
                                RefId = blok.BlockId,
                                Text = blok.BlockName,
                                Value = blok.BlockName
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetPlotListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            throw new NotImplementedException();
        }

        public PropertyViewModel GetPropertyInfoByPropertyNo(PropertyViewModel model)
        {
            model.PropertyType = string.IsNullOrEmpty(model.PropertyType) ? "GENERALADMIN" : "PIMS";
            if (model.PropertyType == "PIMS")
            {
                if (model.SectorId != null && model.BlockId != null && !string.IsNullOrEmpty(model.PlotNo))
                {
                    var _Property = _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>().FirstOrDefault(x => x.SectorId == model.SectorId && x.BlockId == model.BlockId && x.PlotNo.Trim() == model.PlotNo.Trim());
                    if (_Property != null)
                    {
                        model.RegistrationId = _Property.RegistrationId;
                        model.DepartmentId = _Property.DepartmentId;
                        model.Department = _Property.Department;
                        model.Sector = _Property.SectorName;
                        model.Block = _Property.BlockName;
                        model.PartyName = _Property.AllotteeName;
                        model.AddressI = _Property.AllotteeAddress;
                        model.AddressII = _Property.AllotteeAddress;
                        model.MobileNo = _Property.MobileNo;
                        model.EmailId = _Property.Email;
                        model.PAN = _Property.PAN;
                        model.GSTNo = _Property.GSTNo;
                        model.AllotmentDate = _Property.AllotmentDate;
                        model.LeaseDeedDate = _Property.LeaseDeedDate;
                        model.PossessionDate = _Property.PossessionDate;
                        model.FunctionalDate = _Property.FunctionalDate;
                    }
                    else
                    {
                        var _blank = new PropertyViewModel
                        {
                            SectorId = model.SectorId,
                            BlockId = model.BlockId,
                            PlotNo = model.PlotNo,
                            PropertyType = model.PropertyType
                        };
                        model = _blank;
                    }
                }
            }
            else
            {
                if (model.SectorId != null && model.BlockId != null && !string.IsNullOrEmpty(model.PlotNo))
                {
                    var _Property = _fMSUnitOfWork.DbEntityContext.Set<VUGeneralPropertySummary>().FirstOrDefault(x => x.SectorId == model.SectorId && x.BlockId == model.BlockId && x.PlotNo.Trim() == model.PlotNo.Trim());
                    if (_Property != null)
                    {
                        model.RegistrationId = _Property.RegistrationId;
                        model.DepartmentId = _Property.DepartmentId;
                        model.Department = _Property.Department;
                        model.DivisionId = _Property.DivisionId;
                        model.Division = _Property.Division;
                        model.VendingZoneId = _Property.VendingZoneId;
                        model.VendingZone = _Property.VendingZone;
                        model.FormNo = _Property.FormNo;
                        model.ControlNo = _Property.ControlNo;
                        model.Sector = _Property.Sector;
                        model.Block = _Property.Block;
                        model.PartyName = _Property.PartyName;
                        model.AddressI = _Property.AddressI;
                        model.AddressII = _Property.AddressII;
                        model.MobileNo = _Property.MobileNo;
                        model.EmailId = _Property.EmailId;
                        model.PAN = _Property.PAN;
                        model.GSTNo = _Property.GSTNo;
                        model.AllotmentDate = _Property.AllotmentDate;
                        model.LeaseDeedDate = _Property.LeaseStartDate;
                        model.PossessionDate = _Property.PossessionDate;
                        model.FunctionalDate = _Property.LeaseStartDate;
                        model.CategoryId = _Property.CategoryId;
                        model.Category = _Property.Category;
                    }
                    else
                    {
                        var _blank = new PropertyViewModel
                        {
                            SectorId = model.SectorId,
                            BlockId = model.BlockId,
                            PlotNo = model.PlotNo,
                            PropertyType = model.PropertyType
                        };
                        model = _blank;
                    }
                }
            }
            return model;
        }

        public DataSourceResult GetChallanListAsDataSource(DataSourceRequest request, ChallanViewModel model)
       {
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
            model.FinancialYear = string.IsNullOrEmpty(model.FinancialYear) ? _FY.FYYearCode : model.FinancialYear;

            var data = (from challan in _fMSUnitOfWork._context.Set<ChallanMaster>()
                        join bank in _fMSUnitOfWork._context.Set<BankMaster>() on challan.Bank_Id equals bank.bankId
                        join branch in _fMSUnitOfWork._context.Set<BranchMaster>() on challan.Branch_Id equals branch.branchId
                        join dept in _fMSUnitOfWork._context.Set<DepartmentMaster>() on challan.Department_Id equals dept.DepartmentId
                        from receipt in _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).DefaultIfEmpty()
                        from demand in _fMSUnitOfWork._context.Set<Bank_DemandDraft>().Where(c => c.ChallanId == challan.Id && c.Is_Active == true).OrderByDescending(o => o.Id).DefaultIfEmpty()
                        let dvzn = _fMSUnitOfWork._context.Set<DivisionMaster>().Where(d => d.DivisionId == challan.CategoryTypeId).FirstOrDefault()
                        let rincom = _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).FirstOrDefault()
                        where (model.Challan_Id == null || challan.Challan_Id == model.Challan_Id)
                           && (model.Bank_Id == null || challan.Bank_Id == model.Bank_Id)
                           && (model.Branch_Id == null || challan.Branch_Id == model.Branch_Id)
                           && (model.Department_Id == null || challan.Department_Id == model.Department_Id)
                           && (model.StartDate == null || DbFunctions.TruncateTime(challan.Created_Date) >= DbFunctions.TruncateTime(model.StartDate))
                           && (model.EndDate == null || DbFunctions.TruncateTime(challan.Created_Date) <= DbFunctions.TruncateTime(model.EndDate))
                           && (model.FinancialYear == null || challan.FinancialYear.Trim() == model.FinancialYear.Trim())
                           && (DepartmentList.Contains(challan.Department_Id.Value))
                        select new ChallanViewModel
                        {
                            Id = challan.Id,
                            Challan_Id = challan.Challan_Id,
                            Rid = challan.Rid,
                            Department_Id = challan.Department_Id,
                            DepartmentName = dvzn != null ? dvzn.DivisionName : dept.DepartmentName,
                            Allottee = challan.Allottee,
                            Bank_Id = challan.Bank_Id,
                            BankName = bank.bankName,
                            Branch_Id = challan.Branch_Id,
                            BranchName = branch.branchName,
                            Account_Number = challan.Account_Number,
                            IFSCCode = challan.IFSCCode,
                            GST_No = challan.GST_No,
                            Content = challan.Content,
                            ChallanTypeId = challan.ChallanTypeId,
                            Is_Verified = challan.Is_Verified,
                            Is_Active = challan.Is_Active,
                            Created_Date = challan.Created_Date,
                            VoucherNo = receipt.VoucherNo != null ? receipt.VoucherNo : string.Empty,
                            ReceiptId = receipt.ReceiptIncomeId,
                            //ReceiptStatus = receiptQuery.ReceiptIncomeId > 0 ? "Paid" : (demandQuery.Id > 0 ? "DD Deposited on "+ demandQuery.Depositedate: "Not Paid"),
                            ReceiptStatus = receipt != null ? "Paid" : "Not Paid",
                            Description = receipt.Description,
                            Is_Edited = challan.IsEditChallan,
                            FinancialYear = challan.FinancialYear
                        }).OrderByDescending(x=>x.Id);
            return data.ToDataSourceResult(request);
        }

        public ChallanViewModel GetChallanInfoDetailById(ChallanViewModel model)
        {
            model = (from mst in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                     join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on mst.Department_Id equals dept.DepartmentId
                     join bank in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on mst.Bank_Id equals bank.bankId
                     let sctr = _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().Where(c => c.SectorId == mst.Sector_Id).FirstOrDefault()
                     let blck = _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>().Where(c => c.BlockId == mst.Block_Id).FirstOrDefault()
                     let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(c => c.DivisionId == mst.CategoryTypeId).FirstOrDefault()
                     let cnfg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x=>x.ConfigType.ToUpper() == "CHALLAN_TYPE" && x.ConfigId==mst.ChallanTypeId)
                     where mst.Challan_Id == model.Challan_Id && mst.Is_Active == true
                     select new ChallanViewModel
                     {
                         Challan_Id = mst.Challan_Id,
                         Id = mst.Id,
                         Rid = mst.Rid,
                         ConsumerNumber = mst.FormNumber,
                         Department_Id = mst.Department_Id,
                         DepartmentName = dvzn != null ? (dvzn.DivisionName + "(" + mst.ReceivedFrom + ")") : dept.DepartmentName,
                         Division = dvzn != null ? (dvzn.DivisionName + "(" + mst.ReceivedFrom + ")") : dept.DepartmentName,
                         BankName = bank.bankName,
                         BranchName = mst.BranchMaster.branchName,
                         Sector_Id = mst.Sector_Id,
                         Block_Id = mst.Block_Id,
                         Plot_No = mst.Plot_No,
                         Allottee = mst.Allottee,
                         Address = mst.Address,
                         Mobile_No = mst.Mobile_No,
                         Email = mst.Email,
                         Bank_Id = mst.Bank_Id,
                         Branch_Id = mst.Branch_Id,
                         
                         Account_Number = mst.Account_Number,
                         BankAccountNumber = mst.BankAccountNumber,
                         IFSCCode = mst.IFSCCode,
                         ChallanTypeId = mst.ChallanTypeId,
                         ChallanType = cnfg.ConfigValue,
                         Created_Date = mst.Created_Date,
                         Generate_Date = mst.Generate_Date,
                         Created_By = mst.Created_By,
                         PAN = mst.PAN,
                         GST_No = mst.GST_No,

                         //added on 31st may 2020
                         Sector = mst.Sector_Name,
                         Block = mst.Block_Name,
                         ReceivedOrg = mst.ReceivedFromOrg,
                         ReceivedFrom = mst.ReceivedFrom,
                         ReceivedBank = mst.ReceivedFrom,
                         FormNumber = mst.FormNumber,
                         ChequeDate = mst.ChequeDate,
                         ChequeNumber = mst.ChequeNumber,
                         DepositedAmount = mst.TotalAmount,
                         CategoryTypeId = mst.CategoryTypeId,
                         CategoryName = dvzn != null ? dvzn.DivisionName : dept.DepartmentName,
                         DisplayType = "View",
                         PaymentMode = mst.PaymentMode,
                         
                         TotalAmount = mst.TotalAmount,
                         Is_Edited = mst.IsEditChallan
                     }).FirstOrDefault();
            if (model.Id >= 0)
            {
                var challantransList = (from tran in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                        join head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on tran.Head_Id equals head.ReceiptId
                                        join sub in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                        where tran.Challan_Master_Id == model.Id && tran.Is_Active == true
                                        select new ChallanViewModel
                                        {
                                            ReceiptHead = head.ReceiptHead,
                                            ReceiptHeadId = tran.Head_Id,
                                            ReceiptSubHead = sub.ReceiptSubHead,
                                            ReceiptSubHeadId = tran.Subhead_Id,
                                            HeadAmount = tran.Amount,
                                            Rid = tran.Rid
                                        }).ToList();

                model.TransactionHeadList = (from tran in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                             join head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on tran.Head_Id equals head.ReceiptId
                                             join sub in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                             where tran.Challan_Master_Id == model.Id && tran.Is_Active == true
                                             select new ChallanTransViewModel
                                             {
                                                 ReceiptHead = head.ReceiptHead,
                                                 ReceiptHeadId = tran.Head_Id,
                                                 ReceiptSubHead = sub.ReceiptSubHead,
                                                 ReceiptSubHeadId = tran.Subhead_Id,
                                                 LedgerId = sub.LedgerId,
                                                 HeadAmount = tran.Amount,
                                                 RId = tran.Rid,
                                                 IsActive = tran.Is_Active,
                                                 ActionTypeId = 1
                                             }).ToList();

                HttpContext.Current.Session["TempChallanModel"] = challantransList;
                var content = string.Empty;
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                string challanDetail = string.Empty;
                string applicantDetail = string.Empty;
                if (model.ChallanTypeId == 2)
                {
                    challanDetail = GetJalChallanChargesTable(model);
                    applicantDetail = GetJalChallanApplicantTable(model);
                }
                else
                {
                    challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? GetChallanChargesTable(model) : GetChallanChargesTableForEmployee(model);
                    applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? GetApplicantTable(model) : string.Empty;
                }
                var footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? GetChallanFooterTemplate(model) : GetChallanFooterTemplateForEmployee(model);

                //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                if (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 2)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 5)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    bankCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 4)
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;border-right: 1px solid black;'> " + challanDetail + "</td></tr></table>";
                    bankCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                    adminCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }

                challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                model.HtmlContent = challanTemplate;
                model.ReturnTypeId = ReturnType.Success;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch;
            }
            return model;
        }

        public ChallanViewModel UpdateChallanReceiptDetailById(ChallanViewModel model)
        {
            decimal? total = 0;
            var _ExChallanMst = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(x => x.Id == model.Id);
            var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.Challan_Id);
            if (_ExChallanMst != null)
            {
                var _ExTransList = _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().Where(x => x.Challan_Master_Id == model.Id).ToList();
                if(_ExTransList != null && _ExTransList.Count > 0)
                {
                    if(model.TransactionHeadList != null && model.TransactionHeadList.Count > 0)
                    {
                        foreach(var item in model.TransactionHeadList)
                        {
                            if (item.ActionTypeId == 0)
                            {
                                var _ExTrans = _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().FirstOrDefault(c => c.Id == item.Id);
                                if(_ExTrans != null)
                                {
                                    _ExTrans.Is_Active = false;
                                    _ExTrans.Modified_Date = DateTime.Now;
                                    _ExTrans.Modified_By = _LoginUser.UserID;

                                    _ExChallanMst.Modified_By = _LoginUser.UserID;
                                    _ExChallanMst.Modified_Date = DateTime.Now;

                                }
                                
                                if (_ExReceipt != null)
                                {
                                    var _rt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>().FirstOrDefault(r => r.ReceiptIncomeId == _ExReceipt.ReceiptIncomeId && r.ReceiptSubheadId == item.ReceiptSubHeadId);
                                    _rt.IsActive = false;
                                    _rt.ModifiedOn = DateTime.Now;
                                    _rt.ModifiedBy = _LoginUser.UserID;
                                }
                                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                            }

                            if(item.ActionTypeId == 2)
                            {
                                var _challan = new ChallanTran
                                {
                                    Rid = model.Rid,
                                    Challan_Master_Id = model.Id,
                                    Head_Id = item.ReceiptHeadId,
                                    Subhead_Id = item.ReceiptSubHeadId,
                                    Amount = item.HeadAmount,
                                    Is_Active = true,
                                    EmployeeCode = item.EmployeeCode,
                                    EmployeeName = item.EmployeeName,
                                    ReferenceId = item.ReferenceId,
                                    Created_Date = DateTime.Now,
                                    Modified_Date = DateTime.Now,
                                    Created_By = _LoginUser.UserID,
                                    Modified_By = _LoginUser.UserID
                                };
                                _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().Add(_challan);


                                var _receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.Challan_Id);
                                if (_receipt != null)
                                {
                                    var _ledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == item.LedgerId);
                                    var _rt = new ReceiptIncomeDetail
                                    {
                                        ReceiptIncomeId = _receipt.ReceiptIncomeId,
                                        DepositHeadId = _ledger != null ? _ledger.AccountCategoryId : 5,
                                        SubDepositHeadId = _ledger != null ? _ledger.LedgerId : item.LedgerId,
                                        TaxableAmount = item.HeadAmount,
                                        CGSTPayableAmount = 0,
                                        SGSTPayableAmount = 0,
                                        IGSTPayableAmount = 0,
                                        IsActive = true,
                                        CreatedOn = DateTime.Now,
                                        ReceiptHeadId = item.ReceiptHeadId,
                                        ReceiptSubheadId = item.ReceiptSubHeadId,
                                        CreatedBy = _LoginUser.UserID,
                                        ModifiedBy = _LoginUser.UserID,
                                        ModifiedOn = DateTime.Now
                                    };
                                    _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>().Add(_rt);
                                    _receipt.ModifiedOn = DateTime.Now;
                                    _receipt.ModifiedBy = _LoginUser.UserID;
                                }
                                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                            }
                        }

                        total = model.TransactionHeadList.Sum(x=>x.HeadAmount);
                        _ExChallanMst.TotalAmount = model.TransactionHeadList.Sum(x => x.HeadAmount);

                        var _ExChallanExt = _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().FirstOrDefault(x=>x.ChallanId==model.Id);
                        if(_ExChallanExt != null)
                        {
                            _ExChallanExt.Description = model.Description;
                        }

                        if (_ExReceipt != null)
                        {
                            _ExReceipt.ChallanAmount = model.TransactionHeadList.Sum(x => x.HeadAmount);
                        }

                        _fMSUnitOfWork.DbEntityContext.SaveChanges();

                        model.Message = "SUCCESS";
                    }
                }
            }
            
            return model;
        }

        public DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            if (model.RefId > 0)
            {
                var list = (from work in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                            where work.DepartmentId == model.RefId && work.IsActive == true
                            select new DropDownListVM
                            {
                                Id = work.DivisionId,
                                Text = work.DivisionName,
                                RefId = work.DepartmentId.Value
                            });
                return list?.ToDataSourceResult(request);
            }
            else 
            {
                var list = (from work in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                            where work.IsActive == true
                            select new DropDownListVM
                            {
                                Id = work.DivisionId,
                                Text = work.DivisionName,
                                RefId = work.DepartmentId.Value
                            });
                return list.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetChallanBankListAsDataSource(DataSourceRequest request, BankViewModel model)
        {
            var list = (from bn in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                        join br in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on bn.bankId equals br.bankId
                        where bn.IsActive == true && br.IsActive == true && br.IsChallanAccount==true
                        //&& (model.IsChallanAccount == null || br.IsChallanAccount == model.IsChallanAccount)
                        && (model.IsAccountOnline == null || br.IsAccountOnline == model.IsAccountOnline)
                        && (model.IsAccountOffline == null || br.IsAccountOffline == model.IsAccountOffline)
                        && (model.IsNGT == null || br.Is_NGT == model.IsNGT)
                        select new BankViewModel
                        {
                            BankId = bn.bankId,
                            BankName = bn.bankName,
                            BankType = bn.BankType,
                            IsOffline = bn.Is_Offline,
                            IsOnline = bn.Is_Online,
                            BranchId = br.branchId,
                            BranchName = br.branchName,
                            AccountNumber = br.accountNumber,
                            IFSCcode = br.IFSCcode,
                            BanksBranchCode = br.Bank_BranchCode,
                            BranchLedgerId = br.BranchLedgerId,
                            BranchType = br.BranchType,
                            Prefix = br.Prefix,
                            FixedAccountNumber = br.FixedAccountNumber,
                            IsNGT = br.Is_NGT,
                            OnlineChallanText = br.OnlineChallanText,
                            OfflineChallanText = br.OfflineChallanText,
                            IsActive = br.IsActive,
                            IsChallanAccount = br.IsChallanAccount,
                            IsDebitAccount = br.IsDebitAccount,
                            IsCreditAccount = br.IsCreditAccount,
                            IsAccountOffline = br.IsAccountOffline,
                            IsAccountOnline = br.IsAccountOnline
                        });


            //List<ChallanViewModel> tempdataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            //var bankList = GetDataFMS<BankMaster>().Where(s => s.IsActive == true);
            //IQueryable<DropDownListVM> bList = null;
            //if (tempdataList != null && tempdataList.Count > 0)
            //{
            //    var tempData = tempdataList[0];
            //    if (tempData.ReceiptSubHeadId == 257 && tempData.ChallanTypeId == 5)
            //    {
            //        if (model.PayType == PaymentModeChallan.DD_Cash)
            //        {
            //            bList = (from bank in bankList
            //                     where bank.IsActive == true && bank.Is_Offline == true && bank.Is_NGT == true
            //                     && (bank.BankType == BankType.Debit || bank.BankType == BankType.Both)
            //                     select new DropDownListVM
            //                     {
            //                         Text = bank.bankName,
            //                         Id = bank.bankId
            //                     });
            //        }
            //        else if (model.PayType == PaymentModeChallan.RTGS)
            //        {
            //            bList = (from bank in bankList
            //                     where bank.IsActive == true && bank.Is_Online == true && bank.Is_NGT == true
            //                     && (bank.BankType == BankType.Debit || bank.BankType == BankType.Both)
            //                     select new DropDownListVM
            //                     {
            //                         Text = bank.bankName,
            //                         Id = bank.bankId
            //                     });
            //        }
            //        else
            //        {
            //            bList = (from bank in bankList
            //                     where bank.IsActive == true && bank.Is_NGT == true
            //                     && (bank.BankType == BankType.Debit || bank.BankType == BankType.Both)
            //                     select new DropDownListVM
            //                     {
            //                         Text = bank.bankName,
            //                         Id = bank.bankId
            //                     });
            //        }
            //    }
            //    else
            //    {
            //        if (model.PayType == PaymentModeChallan.DD_Cash)
            //        {
            //            bList = (from bank in bankList
            //                     where bank.IsActive == true && bank.Is_Offline == true
            //                     && (bank.BankType == BankType.Debit || bank.BankType == BankType.Both)
            //                     select new DropDownListVM
            //                     {
            //                         Text = bank.bankName,
            //                         Id = bank.bankId
            //                     });
            //        }
            //        else if (model.PayType == PaymentModeChallan.RTGS)
            //        {
            //            bList = (from bank in bankList
            //                     where bank.IsActive == true && bank.Is_Online == true
            //                     && (bank.BankType == BankType.Debit || bank.BankType == BankType.Both)
            //                     select new DropDownListVM
            //                     {
            //                         Text = bank.bankName,
            //                         Id = bank.bankId
            //                     });
            //        }
            //        else
            //        {
            //            bList = (from bank in bankList
            //                     where bank.IsActive == true
            //                     && (bank.BankType == BankType.Debit || bank.BankType == BankType.Both)
            //                     select new DropDownListVM
            //                     {
            //                         Text = bank.bankName,
            //                         Id = bank.bankId
            //                     });
            //        }
            //    }
            //}

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPropertyTypeListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var _typeList = (from ptype in _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>()
                             join catgr in _fMSUnitOfWork.DbEntityContext.Set<GeneralCategoryMaster>() on ptype.CategoryId equals catgr.CategoryId
                             where (model.RefId == 0 || ptype.CategoryId == model.RefId)
                             select new DropDownListVM
                             {
                                 Id = ptype.TypeId,
                                 Text = ptype.PropertyType,
                                 Value = ptype.TypeId.ToString(),
                                 TypeId = ptype.TypeId,
                                 Type = ptype.PropertyType,
                                 RefId = catgr.CategoryId,
                                 RefType = catgr.CategoryName
                             });
            return _typeList?.ToDataSourceResult(request);
        }

        public ChallanViewModel GetApplicantInfoDetailById(ChallanViewModel model)
        {
            if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByRegistrationId(model.Rid);
            }
            else if (model.ActionType == FMSConstant.NOT_REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByPropertyNo(model);
            }
            else if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 3)
            {
                model = GetPropertyDetailByAllocationId(model);
            }
            else if (model.ChallanTypeId == 4)
            {
                model = GetEmployeeDetailsByIdForChallan(model);
            }
            
            return model;
        }

        public ReceiptIncomeViewModel SaveOnlineReceiptVoucher(ReceiptIncomeViewModel model)
        {
            var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(xc => xc.ChallanNo == model.ChallanId && xc.CanEditReceipt);
            if (_ExReceipt != null)
            {
                model.IsReceiptExist = true;
                model.Message = "FAILED";
            }
            else
            {
                var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(x => x.Challan_Id == model.ChallanId);
                var _ExTransactionList = _ExChallan.ChallanTrans.Where(c => c.Is_Active == true).ToList();
                if (_ExChallan != null && _ExTransactionList != null && _ExTransactionList.Count > 0)
                {
                    var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x=>x.IsCurrentFinancialYear==true);
                    var _fmsConfig = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(xc => xc.ConfigType == "PAYMENT_MODE" && xc.ConfigType.ToUpper() == "ONLINE");
                    var _prefix = "RI-" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture) + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
                     var _VoucherNo = _prefix + _ExChallan.Challan_Id;
                    var _receipt = new ReceiptIncome
                    {
                        VoucherNo = _VoucherNo,
                        VoucherDate = DateTime.Now,
                        ClearanceDate = DateTime.Now,
                        DepositeDate = DateTime.Now,
                        SourceTypeId = 2,
                        SourceReferenceNo = model.SourceReferenceNo, //online transactionNo
                        ApplicantAddress = _ExChallan.Address,
                        ApplicantName = _ExChallan.Allottee,
                        DepositorName = _ExChallan.Allottee,
                        BankId = _ExChallan.Bank_Id,
                        BankCode = _ExChallan.BranchMaster.Bank_BranchCode,
                        DepartmentId = _ExChallan.Department_Id,
                        SectorId = _ExChallan.Sector_Id,
                        SectorName = _ExChallan.Sector_Name,
                        BlockId = _ExChallan.Block_Id,
                        BlockName = _ExChallan.Block_Name,
                        PlotName = _ExChallan.Plot_No,
                        GSTNo = _ExChallan.GST_No,
                        RegId = _ExChallan.Rid,
                        PaymentReceiveTypeId = _fmsConfig != null ? _fmsConfig.ConfigId : 0,
                        DepartmentName = _ExChallan.DepartmentMaster.DepartmentName,
                        BankName = _ExChallan.BankMaster.bankName,
                        FYCode = _FY.Id,
                        FinancialYear = _FY.FYYearCode,
                        CanEditReceipt = true,
                        CreatedOn = DateTime.Now,
                        Description = "ONLINE",
                        TypeDesc = "ONLINE"
                    };

                    _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Add(_receipt);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    var _receiptIncomeId = _receipt.ReceiptIncomeId;
                    model.ReceiptIncomeId = _receiptIncomeId;
                    
                    if (_ExTransactionList != null && _ExTransactionList.Count() > 0)
                    {
                        var _TransactionList = new List<ReceiptIncomeDetail>();
                        var _ReceiptHeadList = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().Where(x => (int)x.ReceiptId >= 0 && x.IsActive == true).ToList();
                        decimal cAmount = decimal.Zero;
                        foreach (var item in _ExTransactionList)
                        {
                            var _ReceiptHead = _ReceiptHeadList.FirstOrDefault(x => x.ReceiptId == item.Subhead_Id && x.IsActive == true);
                            //var Sub_LedgerId = _receiptService.GetByOptions<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).AccruedLedgerId;
                            var _Ledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(m => m.LedgerId == _ReceiptHead.LedgerId);
                           
                            var _transaction = new ReceiptIncomeDetail
                            {
                                ReceiptIncomeId = _receiptIncomeId,
                                DepositHeadId = _Ledger.AccountCategoryId,
                                SubDepositHeadId = _Ledger.AccountHeadId,
                                LedgerId = _ReceiptHead.LedgerId,
                                TaxableAmount = item.Amount,
                                ReceiptHeadId = item.Head_Id,
                                ReceiptSubheadId = item.Subhead_Id,
                                IsActive = true,
                                CreatedOn = DateTime.Now
                            };

                            cAmount = cAmount + item.Amount.Value;

                            _TransactionList.Add(_transaction);
                        }
                        _receipt.ReceiptIncomeDetails = _TransactionList;
                        _receipt.ChallanAmount = cAmount;

                        _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>().AddRange(_TransactionList);
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                        model.Message = "SUCCESS";
                        model.IsReceiptExist = false;
                        model.IsChallanExist = true;
                    }
                }
                else
                {
                    model.IsReceiptExist = false;
                    model.IsChallanExist = false;
                    model.Message = "FAILED";
                    return null;
                }
            }

            return model;
        }

        public DataSourceResult GetReceiptTypeListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            bool? ind = null; bool? inst = null; bool? comm = null; bool? res = null; bool? house = null; bool? gh = null; bool? ga = null; bool? jal = null; bool? sal = null; bool? other = null;
            var flag = model.Id == 1 ? inst = true : (model.Id == 2 ? comm = true : (model.Id == 3 ? res = true : (model.Id == 4 ? ind = true : (model.Id == 5 ? house = true : (model.Id == 6 ? gh = true : (model.Id == 7 ? jal = true : (model.Id == 8 ? ga = true : (model.Id == 9 ? sal = true : (other = true)))))))));

            if (_LoginUser != null && _LoginUser.UserID == 1613)
            {
                var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                            where head.IsActive == true //|| head.IsSalaryAndBill == true
                            || ((ind == null || head.IsIndustrial == ind) && (inst == null || head.IsInstitutional == inst) && (comm == null || head.IsCommercial == comm)
                            && (res == null || head.IsResidential == res) && (house == null || head.IsHousing == house) && (gh == null || head.IsGroupHousing == gh)
                            && (ga == null || head.IsGeneralAdmin == ga) && (jal == null || head.IsJal == jal) && (sal == null || head.IsSalaryAndBill == sal)
                            && (other == null || head.IsOther == other))
                            select new DropDownListVM
                            {
                                Text = head.ReceiptHead,
                                Id = (int)head.ReceiptId
                            });

                return list?.ToDataSourceResult(request);
            }
            else
            {
                var HeadList = new List<int?> { 10, 53, 163 };
                var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                            where head.IsActive == true && !HeadList.Contains(head.ReceiptId) //|| head.IsSalaryAndBill == true
                            || ((ind == null || head.IsIndustrial == ind) && (inst == null || head.IsInstitutional == inst) && (comm == null || head.IsCommercial == comm)
                            && (res == null || head.IsResidential == res) && (house == null || head.IsHousing == house) && (gh == null || head.IsGroupHousing == gh)
                            && (ga == null || head.IsGeneralAdmin == ga) && (jal == null || head.IsJal == jal) && (sal == null || head.IsSalaryAndBill == sal)
                            && (other == null || head.IsOther == other))
                            select new DropDownListVM
                            {
                                Text = head.ReceiptHead,
                                Id = (int)head.ReceiptId
                            });

                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetBankListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var blist  = (from b in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                         where b.IsActive == true
                         && (b.BankType == FMSConstant.ACCOUNT_DEBIT || b.BankType == FMSConstant.ACCOUNT_DR_CR)
                          select new DropDownListVM
                          {
                              Text = b.bankName,
                              Id = b.bankId
                          });
            return blist?.ToDataSourceResult(request);
            
        }

        public DataSourceResult GetBranchListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from branch in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>()
                        where branch.IsActive == true && branch.bankId == model.RefId
                        select new DropDownListVM
                        {
                            Text = branch.branchName,
                            Id = branch.branchId
                        });
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptChallanBankAccountAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var blist = (from bn in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                         join br in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on bn.bankId equals br.bankId
                         where bn.IsActive == true && br.IsActive == true
                         && (model.IsChallanAccount == null || br.IsChallanAccount == true)
                         && (model.IsNGT == null || br.Is_NGT == model.IsNGT)
                         select new ChallanBankAccountVM
                         {
                             BankId = bn.bankId,
                             BankName = bn.bankName,
                             BankType = bn.BankType,
                             BankAccountCode = br.Bank_BranchCode,
                             BranchId = br.branchId,
                             BranchAddress = br.branchName,
                             AccountNo = br.accountNumber,
                             IFSC = br.IFSCcode,
                             IsBankActive = bn.IsActive,
                             IsBranchActive = br.IsActive,
                             Prefix = br.Prefix,
                             FixedAccountNo = br.FixedAccountNumber,
                             OnlineChallanText = br.OnlineChallanText,
                             OfflineChallanText = br.OfflineChallanText,
                             IsNGTAccount = br.Is_NGT,
                             IsChallanAccount = br.IsChallanAccount,
                             IsDebitAccount = br.IsDebitAccount,
                             IsCreditAccount = br.IsCreditAccount,
                             IsAccountOffline = br.IsAccountOffline,
                             IsAccountOnline = br.IsAccountOnline
                         });
            return blist?.ToDataSourceResult(request);
        }

        public ChallanBankAccountVM GetReceiptChallanBankAccountDetailById(DataSourceRequest request, ChallanBankAccountVM model)
        {
            if(model.IsNGTAccount == true)
            {
                var blist = (from bn in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                             join br in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on bn.bankId equals br.bankId
                             where bn.IsActive == true && br.IsActive == true
                             && bn.bankId == model.BankId
                             && br.Is_NGT == true
                             select new ChallanBankAccountVM
                             {
                                 BankId = bn.bankId,
                                 BankName = bn.bankName,
                                 BankType = bn.BankType,
                                 BankAccountCode = br.Bank_BranchCode,
                                 BranchId = br.branchId,
                                 BranchAddress = br.branchName,
                                 AccountNo = br.accountNumber,
                                 IFSC = br.IFSCcode,
                                 IsBankActive = bn.IsActive,
                                 IsBranchActive = br.IsActive,
                                 Prefix = br.Prefix,
                                 FixedAccountNo = br.FixedAccountNumber,
                                 OnlineChallanText = br.OnlineChallanText,
                                 OfflineChallanText = br.OfflineChallanText,
                                 IsNGTAccount = br.Is_NGT,
                                 IsChallanAccount = br.IsChallanAccount,
                                 IsDebitAccount = br.IsDebitAccount,
                                 IsCreditAccount = br.IsCreditAccount,
                                 IsAccountOffline = br.IsAccountOffline,
                                 IsAccountOnline = br.IsAccountOnline,
                                 Message = "SUCCESS"
                             }).FirstOrDefault();
                if(blist == null)
                {
                    blist = new ChallanBankAccountVM
                    {
                        Message = "FAILED"
                    };
                }
                return blist;
            }
            else
            {
                var blist = (from bn in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                             join br in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on bn.bankId equals br.bankId
                             where bn.IsActive == true && br.IsActive == true
                             && bn.bankId == model.BankId
                             && br.IsChallanAccount == true
                             select new ChallanBankAccountVM
                             {
                                 BankId = bn.bankId,
                                 BankName = bn.bankName,
                                 BankType = bn.BankType,
                                 BankAccountCode = br.Bank_BranchCode,
                                 BranchId = br.branchId,
                                 BranchAddress = br.branchName,
                                 AccountNo = br.accountNumber,
                                 IFSC = br.IFSCcode,
                                 IsBankActive = bn.IsActive,
                                 IsBranchActive = br.IsActive,
                                 Prefix = br.Prefix,
                                 FixedAccountNo = br.FixedAccountNumber,
                                 OnlineChallanText = br.OnlineChallanText,
                                 OfflineChallanText = br.OfflineChallanText,
                                 IsNGTAccount = br.Is_NGT,
                                 IsChallanAccount = br.IsChallanAccount,
                                 IsDebitAccount = br.IsDebitAccount,
                                 IsCreditAccount = br.IsCreditAccount,
                                 IsAccountOffline = br.IsAccountOffline,
                                 IsAccountOnline = br.IsAccountOnline,
                                 Message = "SUCCESS"
                             }).FirstOrDefault();
                if (blist == null)
                {
                    blist = new ChallanBankAccountVM
                    {
                        Message = "FAILED"
                    };
                }
                return blist;
            }
        }

        public ChallanViewModel GetExChallanDetailByChallanId(ChallanViewModel model)
        {
            model = (from chln in _fMSUnitOfWork.DbEntityContext.Set<PIMSChallanMaster>()
                     join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on chln.DepartmentId equals dept.DepartmentId
                     //join bank in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on chln.BankId equals bank.bankId
                     let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(c => c.DivisionId == chln.DivisionId).FirstOrDefault()
                     where chln.ChallanId == model.Challan_Id //&& mst.IsActive == true
                     select new ChallanViewModel
                     {
                         Challan_Id = chln.ChallanId,
                         Id = chln.ChallanRefId.Value,
                         Rid = chln.RId,
                         ConsumerNumber = chln.FormNumber,
                         Department_Id = chln.DepartmentId,
                         DepartmentName = dept.DepartmentName,
                         BankName = chln.BankName,
                         BranchName = chln.BranchAddress,
                         Sector_Id = chln.SectorId,
                         Block_Id = chln.BlockId,
                         Sector = chln.SectorName,
                         Block = chln.BlockName,
                         Plot_No = chln.PlotNo,
                         Allottee = chln.Allottee,
                         Address = chln.Address,
                         Mobile_No = chln.MobileNo,
                         Email = chln.Email,
                         Bank_Id = chln.BankId,
                         Branch_Id = chln.BranchId,
                         Account_Number = chln.AccountNo,
                         IFSCCode = chln.IFSC,
                         ChallanTypeId = chln.ChallanTypeId,
                         Created_Date = chln.CreatedDate,
                         Generate_Date = chln.CreatedDate,
                         DueDate = chln.DueDate,
                         Created_By = chln.CreatedBy,
                         PAN = chln.PAN,
                         GST_No = chln.GSTNo,
                         ReceivedOrg = chln.ReceivedFromOrg,
                         ReceivedFrom = chln.ReceivedFrom,
                         ReceivedBank = chln.ReceivedFrom,
                         FormNumber = chln.FormNumber,
                         ChequeDate = chln.ChequeDate,
                         ChequeNumber = chln.ChequeNo,
                         DepositedAmount = chln.TotalAmount,
                         CategoryTypeId = chln.DivisionId,
                         CategoryName = dvzn != null ? dvzn.DivisionName : dept.DepartmentName,
                         PropertyTypeId = chln.PropertyTypeId,
                         PropertyType = _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>().FirstOrDefault(f=>f.TypeId == chln.PropertyTypeId).PropertyType,
                         PaymentMode = chln.PaymentMode,
                         BankAccountNumber = chln.BankAccountNo,
                         TotalAmount = chln.TotalAmount,
                         Is_Edited = chln.IsEditable,
                         ChallanType = chln.ChallanTypeId == 1 ? "Property" : (chln.ChallanTypeId == 2 ? "Noida Jal" : (chln.ChallanTypeId == 3 ? "General Admin" : (chln.ChallanTypeId == 4 ? "Salary & Bill" : "Others"))),
                         DisplayType = "View"
                     }).FirstOrDefault();
            if (model.Id >= 0)
            {
                var challantransList = (from tran in _fMSUnitOfWork.DbEntityContext.Set<PIMSChallanExtension>()
                                        join head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on tran.AccountHeadId equals head.ReceiptId
                                        join sub in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on tran.ReceiptHeadId equals sub.ReceiptSubHeadId
                                        where tran.ChallanRefId == model.Id //&& tran.IsActive == true
                                        select new ChallanViewModel
                                        {
                                            ReceiptHead = head.ReceiptHead,
                                            ReceiptHeadId = tran.AccountHeadId,
                                            ReceiptSubHead = sub.ReceiptSubHead,
                                            ReceiptSubHeadId = tran.ReceiptHeadId,
                                            HeadAmount = tran.Amount,
                                            Rid = model.Rid
                                        }).ToList();

                model.TransactionHeadList = (from tran in _fMSUnitOfWork.DbEntityContext.Set<PIMSChallanExtension>()
                                             join head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on tran.AccountHeadId equals head.ReceiptId
                                             join sub in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on tran.ReceiptHeadId equals sub.ReceiptSubHeadId
                                             where tran.ChallanRefId == model.Id //&& tran.IsActive == true
                                             select new ChallanTransViewModel
                                             {
                                                 ReceiptHead = head.ReceiptHead,
                                                 ReceiptHeadId = tran.AccountHeadId,
                                                 ReceiptSubHead = sub.ReceiptSubHead,
                                                 ReceiptSubHeadId = tran.ReceiptHeadId,
                                                 HeadAmount = tran.Amount,
                                                 RId = model.Rid
                                             }).ToList();

                //HttpContext.Current.Session["TempChallanModel"] = challantransList;
                var content = string.Empty;
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                string challanDetail = string.Empty;
                string applicantDetail = string.Empty;
                string footer = string.Empty;
                footer = NDAChallanExtension.GetChallanFooterTemplate(model);
                if (model.ChallanTypeId == 1)
                {
                    challanDetail = NDAChallanExtension.GetPropertyChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetPropertyApplicantTemplate(model);

                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";

                    bankCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = NDAChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 2)
                {
                    challanDetail = NDAChallanExtension.GetJalChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetJalApplicantTemplate(model);

                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";

                    bankCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = NDAChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 3)
                {
                    challanDetail = NDAChallanExtension.GetGeneralAdminChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetGeneralAdminApplicantTemplate(model);

                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";

                    bankCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = NDAChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 4)
                {
                    challanDetail = NDAChallanExtension.GetEmployeeChargesTemplate(model);
                    footer = NDAChallanExtension.GetEmployeeFooterTemplate(model);

                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";

                    bankCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                    adminCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = NDAChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                if (model.ChallanTypeId == 5)
                {
                    challanDetail = NDAChallanExtension.GetOtherChargesTemplate(model);
                    applicantDetail = NDAChallanExtension.GetOtherApplicantTemplate(model);

                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";

                    bankCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    adminCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = NDAChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }
                else
                {
                    
                }
                

                challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                model.HtmlContent = challanTemplate;
                model.ReturnTypeId = ReturnType.Success;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch;
            }
            return model;
        }

        public DataSourceResult GetExChallanFinancialYearListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = _fMSUnitOfWork.DbEntityContext.Set<PIMSChallanMaster>()
                       .GroupBy(g => g.FinancialYear)
                       .Select(c => new DropDownListVM { Text = c.Key }).ToList();
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetExChallanListAsDataSource(DataSourceRequest request, ChallanViewModel model)
        {
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
            model.FinancialYear = string.IsNullOrEmpty(model.FinancialYear) ? _FY.FYYearCode : model.FinancialYear;

            var data = (from challan in _fMSUnitOfWork.DbEntityContext.Set<PIMSChallanMaster>()
                        join dept in _fMSUnitOfWork._context.Set<DepartmentMaster>() on challan.DepartmentId equals dept.DepartmentId
                        //from receipt in _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).DefaultIfEmpty()
                        //from demand in _fMSUnitOfWork._context.Set<Bank_DemandDraft>().Where(c => c.ChallanId == challan.Id && c.Is_Active == true).OrderByDescending(o => o.Id).DefaultIfEmpty()
                        let dvzn = _fMSUnitOfWork._context.Set<DivisionMaster>().Where(d => d.DivisionId == challan.DivisionId).FirstOrDefault()
                        //let rincom = _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).FirstOrDefault()
                        where (model.Challan_Id == null || challan.ChallanId == model.Challan_Id)
                           && (model.Department_Id == null || challan.DepartmentId == model.Department_Id)
                           && (model.StartDate == null || DbFunctions.TruncateTime(challan.CreatedDate) >= DbFunctions.TruncateTime(model.StartDate))
                           && (model.EndDate == null || DbFunctions.TruncateTime(challan.CreatedDate) <= DbFunctions.TruncateTime(model.EndDate))
                           && (model.FinancialYear == null || challan.FinancialYear.Trim() == model.FinancialYear.Trim())
                           && (DepartmentList.Contains(challan.DepartmentId.Value))
                        select new ChallanViewModel
                        {
                            Id = challan.Id,
                            Challan_Id = challan.ChallanId,
                            TotalAmount = challan.TotalAmount,
                            Rid = challan.RId,
                            Department_Id = challan.DepartmentId,
                            DepartmentName = dvzn != null ? dvzn.DivisionName : dept.DepartmentName,
                            Allottee = challan.Allottee,
                            Bank_Id = challan.BankId,
                            BankName = challan.BankName,
                            Branch_Id = challan.BranchId,
                            BranchName = challan.BranchAddress,
                            Account_Number = challan.AccountNo,
                            IFSCCode = challan.IFSC,
                            GST_No = challan.GSTNo,
                            Content = challan.Content,
                            ChallanTypeId = challan.ChallanTypeId,
                            Is_Verified = challan.IsVerified,
                            Is_Active = challan.IsActive,
                            Created_Date = challan.CreatedDate,
                            VoucherNo = challan.ReceiptNo,
                            //ReceiptId = challan,
                            //ReceiptStatus = receipt != null ? "Paid" : "Not Paid",
                            Description = challan.Narration,
                            Is_Edited = challan.IsEditable,
                            FinancialYear = challan.FinancialYear
                        });
            return data.ToDataSourceResult(request);
        }




        #region //HTML CHALLAN FOR PRINT
        private string GetChallanHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            string today = DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.Created_Date != null ? model.Created_Date.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture): DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            }
            var rid_lbl = model.ChallanTypeId == 4 ? "Employee Id: " : "Registration Id: ";
            var rid_val = (model.Rid != null && model.Rid > 0) ? model.Rid.Value.ToString(CultureInfo.CurrentCulture) : "";
            string _dueDate = model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            var bankwiseDDText = model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
            string content = "<div id='authorityChallan' style='page-break-after:always;overflow:auto'><Table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                //"<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpper() + bankwiseDDText + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No : " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No: <b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.CategoryName.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
                "</Table>";
            return content;
        }
        private string GetApplicantTable(ChallanViewModel model)
        {
            List<ChallanViewModel> tempDataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            string content = string.Empty;
            string gst = model.ReferenceType == "GST" ? model.ReferenceId : string.Empty;
            string pan = model.ReferenceType == "PAN" ? model.ReferenceId : string.Empty;
            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr><td class='td-apl' colspan='2'>Property: <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat-" + model.Plot_No + " </span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Allottee.ToUpperInvariant() + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>GST No:<b><span class='v-lbl'>" + model.GST_No + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>PAN No:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.Mobile_No + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Address: <b><span class='v-lbl'>" + model.Address + "</span></b></td></tr>";
            content = content + "</table>";
            HttpContext.Current.Session["TempChallanModel"] = null;
            return content;
        }
        
        private string GetJalChallanHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            string today = DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.Created_Date != null ? model.Created_Date.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            }
            var rid_lbl = "Registration Id:";
            var rid_val = model.Rid.ToString();
            var _accountNo = model.PaymentMode.ToUpperInvariant() == "ONLINE" ? "ONLINE" : model.Account_Number;
            var bankwiseDDText = model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
            string content = "<div id='authorityChallan' style='page-break-after:always;overflow:auto'><Table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpper() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No : " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No : <b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Account No.: <b><span class='v-lbl'>" + _accountNo + "</span></b></td><td colspan='2' style='text-align:right;'>Property Type : <b><span class='v-lbl'>" + model.DepartmentName + "</span></b></td></tr>" +
                "<tr><td colspan='2'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td><td colspan='2' style='text-align:right;'>Consumer No : <b><span class='v-lbl'>" + model.ConsumerNumber + "</span></b></td></tr></Table>";
            return content;
        }
        private string GetJalChallanApplicantTable(ChallanViewModel model)
        {
            string content = string.Empty;
            string gst = model.ReferenceType == "GST" ? model.ReferenceId : string.Empty;
            string pan = model.ReferenceType == "PAN" ? model.ReferenceId : string.Empty;
            content = "<Table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr><td class='td-apl' colspan='2'>Location: <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat -" + model.Plot_No + " </span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Allottee + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.Mobile_No + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>GST No.:<b><span class='v-lbl'>" + model.GST_No + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>PAN No.:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Address: <b><span class='v-lbl'>" + model.Address + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Bill Period: <b><span class='v-lbl'>" + model.ReceivedOrg + "</span></b></td></tr>";

            content = content + "</Table>";
            return content;
        }
        private string GetChallanChargesTable(ChallanViewModel model)
        {
            List<ChallanViewModel> tempDataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<Table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in tempDataList)
            {
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'><span class='v-lbl'>" + data.ReceiptSubHead + "</span></td><td class='td-amount' style='text-align:right;'><span class='v-lbl'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</span></td></tr>";
                //content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHead + "</td><td class='td-amount' style='text-align:right;'>" + string.Format("{0:#,0.00}", data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no' colspan='3'style=''><b><span class='lbl-amount'>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY.</span></b></td></tr>";
            //var test = string.Format("{0:#,0.00}", total);
            //content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'>Total: </td><td class='td-amount td-total-amount' style='text-align:right;'>" + string.Format("{0:#,0.00}", total) + "</td></tr>";
            content = content + "</Table>";
            HttpContext.Current.Session["TempChallanModel"] = null;
            return content;
        }
        private string GetJalChallanChargesTable(ChallanViewModel model)
        {
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<Table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in model.TransactionHeadList)
            {
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no lbl-amount' colspan='3'style=''><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY.</b></td></tr>";
            content = content + "</Table>";
            return content;
        }

       
        private string GetChallanHeaderTemplateForEmployee(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            string today = DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.Created_Date != null ? model.Created_Date.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            }
            string _chequeDate = model.ChequeDate != null ? ((DateTime)model.ChequeDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";
            string _dueDate = model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'><Table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                //"<tr><td colspan='2'>Account No.: <b><span class='v-lbl'>" + model.Account_Number + "</b></td><td colspan='2' style='text-align:right;'>Challan No: <b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                //"<tr><td colspan='2'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</b></td><td colspan='2'  style='text-align:right;'>Department: <b><span class='v-lbl'>" + model.DepartmentName + "</span></b></td></tr>" +
                //"<tr><td colspan='2'></td><td colspan='2'  style='text-align:right;'>Phone No: <b><span class='v-lbl'>" + model.Mobile_No + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Employee Id: <b><span class='v-lbl'></span></b></td><td colspan='2' style='text-align:right;'>Challan No: <b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque No: <b><span class='v-lbl'>" + model.ChequeNumber + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque Date: <b><span class='v-lbl'>" + _chequeDate.ToUpperInvariant() + "</span></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate.ToUpperInvariant() + "</span></b></td></tr>" +
                "</Table>";
            return content;
        }
        private string GetChallanChargesTableForEmployee(ChallanViewModel model)
        {
            List<ChallanViewModel> tempDataList = (List<ChallanViewModel>)HttpContext.Current.Session["TempChallanModel"];
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            var emplist = tempDataList.OrderBy(c => c.EmployeeName).ToList();
            var tempEmpid = 0;
            var tempEmpName = string.Empty;
            content = @"<Table style='width:100%;'><tr style='font-weight:800'>
                                       <td class='td-Emp'>Employee/Applicant</td>
                                       <td class='td-no'>S.No</td>
                                       <td class='td-head'>Account Head</td>
                                       <td class='td-amount' style='text-align:right;'>Amount</td></tr>";
            foreach (var data in emplist)
            {

                if (tempEmpName != data.EmployeeName) //tempEmpid != (int)data.EmployeeCode
                {
                    /// here change your html
                    //tempEmpid = (int)data.EmployeeCode;
                    tempEmpName = data.EmployeeName;
                    if (data.NonEmployeeRefId != null)
                    {
                        content = content + "<tr  style=''><td class='td-Emp'><span class='v-lbl'>" + data.EmployeeName + " (" + data.NonEmployeeRefId + ")" + "</span></td><td colspan=3>&nbsp;</td></tr>";
                    }
                    else
                    {
                        content = content + "<tr  style=''><td class='td-Emp'><span class='v-lbl'>" + data.EmployeeName + "</span></td><td colspan=3>&nbsp;</td></tr>";
                    }
                    count = 1;
                }
                content = content + "<tr  style=''><td class='i-no'></td><td class='i-no'>" + count + "</td><td class='td-head'><span class='v-lbl'>" + data.ReceiptSubHead + "</span></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='i-no'></td><td class='td-head' style='text-align:right;'>Total: </td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no'><b> " + Utility.ConvertNumberIntoWords((long)total) + " ONLY." + "</b></td></tr>";
            content = content + "</Table>";
            //model.TotalAmount = total;
            HttpContext.Current.Session["TempChallanModel"] = null;
            return content;
        }
        private string GetChallanFooterTemplateForEmployee(ChallanViewModel model)
        {
            string content = "<Table  style='width:100%;'>" +
                    "<tr style='padding-top:15px;'><td colspan='3'>" +
                        "<p>Please find enclosed herewith Draft/Pay order No./Cash <span style='font-weight:800'>" + model.ChequeNumber + "</span> " +
                        "dated <span style='font-weight:800'>" + model.ChequeDate.Value.ToShortDateString() + "</span>" +
                        " for Rs. <span style='font-weight:800'>" + model.DepositedAmount + "</span>" +
                        " Drawn On <span style='font-weight:800'>" + model.ReceivedBank + "</span> " +
                        " against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                        " This Cheque is received from <span style='font-weight:800'>" + model.ReceivedOrg + "</span>." +
                    "</p></td></tr>" +
                    "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +

                    "<tr><td colspan='3'>" +
                        "<table style='width:100%;border:1px solid;'>" +
                            "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                            "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'>"+
                                "<td style='border-right:1px solid black;'><center>2000*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>500*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>200*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>100*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>50*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>20*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>10*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>5*</center></td>"+
                                "<td>Total</td>"+
                              "</tr>" +
                            "<tr style='padding-top:2px;padding-bottom:2px'>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td>&nbsp;</td>"+
                            "</tr>" +
                        "</table>" +
                    "</td></tr>" +

                    "<tr><td colspan='3' style='font-weight: bold;'>" +
                        "<p style='font-size:11px;'>Notes: </p>" +
                        "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                        "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.<b></p>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
                        "<p style='font-size:11px;'>(6)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                    "</td></tr>" +
                    "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'>" +
                "</Table></div><br/>";

            return content;
        }

        private string GetChallanHeaderTemplateForOther(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            string today = DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.Created_Date != null ? model.Created_Date.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            }
            var bankwiseDDText = model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
            string _dueDate = model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'><Table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>Department:<b><span class='v-lbl'>"+ model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No: <b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
            "</Table>";
            return content;
        }

        private string GetOnlineChallanHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture);
            string today = DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.Created_Date != null ? model.Created_Date.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            }
            var rid_lbl = model.ChallanTypeId == 1 ? "Registration Id:" : (model.ChallanTypeId == 2 ? "Consumer No:" : "Registration Id");
            var rid_val = model.ChallanTypeId == 1 ? model.Rid.ToString() : (model.ChallanTypeId == 2 ? model.ConsumerNumber : (model.ChallanTypeId == 3 ? model.Rid.ToString() : model.Rid.ToString()));
            string content = "<div id='authorityChallan' style='page-break-before:auto;overflow:auto'><Table style='width:100%;'><tr><td style='width:25%;'><b><span class='lbl-bankname'>" + "NET BANKING" + "</span></b></td><td colspan='2'><center><b>" + today + "(VALIDITY 30 DAYS)</b></center></td><td style='text-align:right;width:25%;'><b><span class='lbl-paymentmode'>" + "ONLINE" + "</span></b></td></tr>" +
            "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h4></center></td></tr>" +
            "<tr><td colspan='2'>" + rid_lbl + "<b>" + rid_val + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.Challan_Id + "</b></td></tr>" +
            "<tr><td colspan='2'>Account No.: <b>" + "Online" + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.DepartmentName + "</b></td></tr></table>";
            return content;
        }       
        private string GetOnlineChallanFooterTemplate(ChallanViewModel model)
        {
            string content = "<Table>" +
                    "<tr><td colspan='3'><p class='p-note' style='font-size:11px;'>Note: </p>" +
                        "<p class='p-note' style='font-size:11px;'>(1)Payment alone will not accrue any right to allottee.</p>" +
                        "<p class='p-note' style='font-size:11px;'>(2)Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</p>" +
                        "<p class='p-note' style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
                     "</td></tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;page-break-after:always;'><br/>";
            return content;
        }

        private string GetChallanFooterTemplate(ChallanViewModel model)
        {
            string content = "<Table>"+
                    "<tr><td colspan='3' style='padding-top:5px;'>"+
                            "<p>Please find enclosed herewith Draft/Pay order No./Cash________________  Dated________________ for Rs.________________Drawn On" +
                            "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                            "</p>"+
                    "</td></tr>" +
                    "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +

                    "<tr><td colspan='3' style='height:6px;'></td></tr>" +
                    "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +

                    "<tr><td colspan='3'>"+
                            "<table style='width:100%;border:1px solid;'>"+
                                "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                                "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'>"+
                                    "<td style='border-right:1px solid black;'><center>2000*</center></td>"+
                                    "<td style='border-right:1px solid black;'><center>500*</center></td>"+
                                    "<td style='border-right:1px solid black;'><center>200*</center></td>"+
                                    "<td style='border-right:1px solid black;'><center>100*</center></td>"+
                                    "<td style='border-right:1px solid black;'><center>50*</center></td>"+
                                    "<td style='border-right:1px solid black;'><center>20*</center></td>"+
                                    "<td style='border-right:1px solid black;'><center>10*</center></td>"+
                                    "<td style='border-right:1px solid black;'><center>5*</center></td>"+
                                    "<td>Total</td>"+
                                "</tr>" +
                                "<tr style='padding-top:2px;padding-bottom:2px'>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                    "<td>&nbsp;</td>"+
                                "</tr>"+
                            "</table>"+
                    "</td></tr>" +
                    "<tr><td colspan='3'><p style='font-size:11px;'>Notes: </p>" +
                        "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                        "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
                        "<p style='font-size:11px;'>(6)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                    "</td></tr>" +
                    "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></Table></div>";
            return content;
        }

        
        #endregion
    }
}
