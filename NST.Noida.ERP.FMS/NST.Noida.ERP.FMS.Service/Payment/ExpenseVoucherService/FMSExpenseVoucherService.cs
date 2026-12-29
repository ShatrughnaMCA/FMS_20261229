using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.PMSModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using static NST.Noida.ERP.FMS.ViewModel.DNSModuleNames;
//using System.Configuration;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSExpenseVoucherService : FMSService, IFMSExpenseVoucherService
    {
        private IFMSSetupService _fmsSetupService;
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSExpenseVoucherService(IFMSSetupService fMSSetupService)
        {
            _fmsSetupService = fMSSetupService;
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }
        public ExpenseVoucherMasterVM GetByReferenceNumberFMS(string ReferenceNumber)
        {
            var expenseVoucher = new ExpenseVoucherMasterVM();
            expenseVoucher = IsExist(ReferenceNumber);
            return expenseVoucher;
        }

        #region HierarcyApproval
        private IEnumerable<VoucherApprovalHierarchy> FindAllParents(List<VoucherApprovalHierarchy> all_data, VoucherApprovalHierarchy child)
        {
            var parent = all_data.FirstOrDefault(x => x.RoleID == child.ParentID);

            if (parent == null)
                return Enumerable.Empty<VoucherApprovalHierarchy>();

            return new[] { parent }.Concat(FindAllParents(all_data, parent));
        }
        public List<VoucherApprovalHierarchy> getAllParentVoucherNumber(int RoleId)
        {

            var expenseVoucherVM = mapper.Map<List<VoucherApprovalHierarchy>>(_fMSUnitOfWork.VoucherApprovalHierarchyRepository.GetAll());
            var childexpenseVoucherVM = mapper.Map<VoucherApprovalHierarchy>(_fMSUnitOfWork.VoucherApprovalHierarchyRepository.GetByOptions(x => x.RoleID == RoleId));

            var bb = FindAllParents(expenseVoucherVM, childexpenseVoucherVM);
            return bb.ToList();
        }

        public List<VoucherApprovalHierarchy> getAllChildVoucherNumber(int RoleId)
        {

            var expenseVoucherVM = mapper.Map<List<VoucherApprovalHierarchy>>(_fMSUnitOfWork.VoucherApprovalHierarchyRepository.GetAll());
            var childexpenseVoucherVM = mapper.Map<VoucherApprovalHierarchy>(_fMSUnitOfWork.VoucherApprovalHierarchyRepository.GetByOptions(x => x.RoleID == RoleId));

            var bb = FindAllChilds(expenseVoucherVM, childexpenseVoucherVM);
            return bb.ToList();
        }
        private IEnumerable<VoucherApprovalHierarchy> FindAllChilds(List<VoucherApprovalHierarchy> all_data, VoucherApprovalHierarchy parent)
        {
            var child = all_data.FirstOrDefault(x => x.ParentID == parent.RoleID);

            if (child == null)
                return Enumerable.Empty<VoucherApprovalHierarchy>();

            return new[] { child }.Concat(FindAllChilds(all_data, child));
        }
        //public int GetApprovalDetailsByAmountOld(ExpenseVoucherVM expenseVoucherVM, int userId, int roleId, out bool? isLastRoleId, out int? nextSendForApproval)
        //{
        //    int sendforApproval = 0;
        //    bool? isLastRoleIdTemp = null;
        //    int? nextsendforApprovaltemp = null;


        //    if (expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode == 0 || expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode == null)
        //    {
        //        var data = _fmsSetupService.GetAllData().ToList().Where(x=>x.FromAmount <= expenseVoucherVM.ExpenseVoucherMasterVM.NetPayable && x.ToAmount>= expenseVoucherVM.ExpenseVoucherMasterVM.NetPayable).FirstOrDefault(); // Get record from roleconfig table
        //        if (data != null)
        //        {
        //            sendforApproval = (int)data.RoleID; //   Here
        //            isLastRoleIdTemp = null;
        //        }
        //    }
        //        else
        //    {
        //        if (expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved == (int) IsApprovedTypes.Approved)
        //        {
        //            var listObject = mapper.Map<List<ExpenseVoucherHistoryVM>>(_fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x => x.VoucherCode == expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode ));
        //            var getLastHistory = listObject.OrderByDescending(x=>x.ID).FirstOrDefault();

        //            if (getLastHistory.SendForApprovalTo == roleId)
        //            {
        //                sendforApproval = roleId;
        //                var getAllParentofRole = getAllParentVoucherNumber(roleId);
        //                if (getAllParentofRole.Count!=0)// != null)
        //                {
        //                    isLastRoleId = false;
        //                    var templ = getAllParentofRole.ToList().OrderByDescending(x => x.SequenceOrder).FirstOrDefault();
        //                    nextsendforApprovaltemp = (int) templ.RoleID;
        //                }
        //                else
        //                {
        //                    isLastRoleId = true;
        //                    isLastRoleIdTemp = true;
        //                }
        //            }
        //            else
        //            {
        //                sendforApproval = -1; isLastRoleIdTemp = null;
        //            }
        //        }
        //    }
        //     isLastRoleId= isLastRoleIdTemp;
        //    nextSendForApproval = nextsendforApprovaltemp;
        //    return sendforApproval;
        //}
        #endregion
        //public int GetApprovalDetailsByAmount(ExpenseVoucherVM expenseVoucherVM, int userId, int roleId, out bool? isLastRoleId, out int? nextSendForApproval)
        //{
        //    int sendforApproval = 0;
        //    bool? isLastRoleIdTemp = null;
        //    int? nextsendforApprovaltemp = null;


        //    if (expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode == 0) //n || expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode == null)
        //    {
        //        var data = _fmsSetupService.GetAllData().ToList().Where(x => x.FromAmount <= expenseVoucherVM.ExpenseVoucherMasterVM.NetPayable && x.ToAmount >= expenseVoucherVM.ExpenseVoucherMasterVM.NetPayable).FirstOrDefault(); // Get record from roleconfig table
        //        if (data != null)
        //        {
        //            var getAllParentofRole = getAllChildVoucherNumber((int)data.RoleID);// getAllParentVoucherNumber(roleId);
        //            if (getAllParentofRole.Count != 0)// != null)
        //            {
        //                isLastRoleId = false;
        //                var templ = getAllParentofRole.ToList().OrderByDescending(x => x.SequenceOrder).FirstOrDefault();
        //                nextsendforApprovaltemp = (int)templ.RoleID;

        //                sendforApproval = (int)nextsendforApprovaltemp;
        //                isLastRoleIdTemp = null;
        //            }
        //            else
        //            {
        //                if (getAllParentofRole.Count == 0 && data.RoleID != roleId)
        //                {
        //                    sendforApproval = (int)data.RoleID;
        //                    isLastRoleIdTemp = null;
        //                }
        //                else
        //                {
        //                    isLastRoleId = true;
        //                    isLastRoleIdTemp = true;
        //                }
        //            }
        //            //sendforApproval = (int)data.RoleID; //   Here
        //            //isLastRoleIdTemp = null;
        //        }
        //    }
        //    else
        //    {
        //        if (expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved == (int)IsApprovedTypes.Approved)
        //        {
        //            var listObject = mapper.Map<List<ExpenseVoucherHistoryVM>>(_fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x => x.VoucherCode == expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode));
        //            var getLastHistory = listObject.OrderByDescending(x => x.ID).FirstOrDefault();

        //            if (getLastHistory.SendForApprovalTo == roleId)
        //            {
        //                sendforApproval = roleId;
        //                var getAllParentofRole = getAllParentVoucherNumber(roleId);// getAllParentVoucherNumber(roleId);
        //                var data = _fmsSetupService.GetAllData().ToList().Where(x => x.FromAmount <= expenseVoucherVM.ExpenseVoucherMasterVM.NetPayable && x.ToAmount >= expenseVoucherVM.ExpenseVoucherMasterVM.NetPayable).FirstOrDefault(); // Get record from roleconfig table
        //                if (getAllParentofRole.Count != 0 && data.RoleID != roleId)// != null)
        //                {
        //                    isLastRoleId = false;
        //                    var templ = getAllParentofRole.ToList().OrderByDescending(x => x.SequenceOrder).FirstOrDefault();
        //                    nextsendforApprovaltemp = (int)templ.RoleID;
        //                }
        //                else
        //                {
        //                    isLastRoleId = true;
        //                    isLastRoleIdTemp = true;
        //                }
        //            }
        //            else
        //            {
        //                sendforApproval = -1; isLastRoleIdTemp = null;
        //            }
        //        }
        //    }
        //    isLastRoleId = isLastRoleIdTemp;
        //    nextSendForApproval = nextsendforApprovaltemp;
        //    return sendforApproval;
        //}
        public ExpenseVoucherVM GetHistoryData(ExpenseVoucherVM expenseVoucherVM, int userId, int roleId)
        {
            #region HierarcyApproval
            expenseVoucherVM.expenseVoucherHistoryVM = new List<ExpenseVoucherHistoryVM>();
            ExpenseVoucherHistoryVM history1 = new ExpenseVoucherHistoryVM();
            ExpenseVoucherHistoryVM history = new ExpenseVoucherHistoryVM();

            bool? isLastRoleId = null; int? nextSendForApproval = null;
            //int RoleApprovalID = GetApprovalDetailsByAmount(expenseVoucherVM, userId, roleId, out isLastRoleId, out nextSendForApproval);
            history1.SendForApprovalTo = 1613; //RoleApprovalID;
            history1.Status = expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved;
            history1.EntryType = expenseVoucherVM.ExpenseVoucherMasterVM.EntryType;
            history1.VoucherCode = expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode;
            history1.Remark = expenseVoucherVM.ExpenseVoucherMasterVM.Remarks;

            if (history1.Status == 1) // for approval
            {
                history = new ExpenseVoucherHistoryVM
                {
                    RoleID = roleId,
                    VoucherCode = expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode,
                    VoucherType = "EX",
                    Remark = expenseVoucherVM.ExpenseVoucherMasterVM.Remarks,
                    EntryType = "A",
                    CreatedOn = DateTime.Now.Date,
                    CreatedBy = (int)userId,
                    Status = expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved,
                    IsLastApprover = true,
                    SendForApprovalTo = nextSendForApproval
                };

                expenseVoucherVM.expenseVoucherHistoryVM.Add(history);
            }
            else  // if send for approval
            {

                history = new ExpenseVoucherHistoryVM
                {
                    RoleID = roleId,
                    VoucherCode = expenseVoucherVM.ExpenseVoucherMasterVM.VoucherCode,
                    VoucherType = "EX",
                    Status = FMSConstant.APPROVER_WAITING, //(int)IsApprovedTypes.SentForApproval,
                    SendForApprovalTo = 1613, //RoleApprovalID,
                    Remark = expenseVoucherVM.ExpenseVoucherMasterVM.Remarks,
                    EntryType = "N",
                    IsLastApprover = false,
                    CreatedOn = DateTime.Now.Date,
                    CreatedBy = (int)userId,
                    isLastApproverId = isLastRoleId
                };
                expenseVoucherVM.expenseVoucherHistoryVM.Add(history);
            }
            return expenseVoucherVM;
            #endregion HierarcyApproval
        }
        public ExpenseVoucherVM CreateExpenseVoucher(ExpenseVoucherVM expenseVoucherVM, int userId, int roleId)
        {

            expenseVoucherVM = GetHistoryData(expenseVoucherVM, userId, roleId);
            #region Get Voucher Number By Module
            if (expenseVoucherVM.ExpenseVoucherMasterVM.ApprovedBy == null)
            {
                //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ExpenseVoucherCode);
                //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
                //{
                //    expenseVoucherVM.ExpenseVoucherMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
                //    documentNumberingScheme.DocCurrNo++;
                //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
                //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
                //}

                var _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.EXPENSE_VOUCHER);
                if (_NomenclatureInfo != null && !string.IsNullOrEmpty(_NomenclatureInfo.DocumentNo))
                {
                    expenseVoucherVM.ExpenseVoucherMasterVM.VoucherNumber = _NomenclatureInfo.DocumentNo;
                }
            }
            #endregion
            var expenseMaster = mapper.Map<ExpenseVoucherMaster>(expenseVoucherVM.ExpenseVoucherMasterVM);
            expenseMaster.ExpenseVoucherDetails = mapper.Map<List<ExpenseVoucherDetail>>(expenseVoucherVM.ExpenseVoucherDetailsVM);
            if (expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM != null)
            {
                if (expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM.Count <= 0)
                {
                    //expenseMaster.ExpenseVoucherWorkDetailsRelations = null;
                    var _AcCode = expenseMaster.ExpenseVoucherDetails.FirstOrDefault().AccountHeadCode;

                    var _ledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == _AcCode);
                    var _ledgerId = _ledger != null ? _ledger.LedgerId : 5303;
                    //var _wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.LedgerId == _ledgerId && w.WorkDepartmentId == expenseMaster.SubDepartmentId);
                    var _wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.LedgerId == _ledgerId);
                    var _workcodeId = _wc != null ? _wc.WorkId : 0;
                    var _wcrList = new List<ExpenseVoucherWorkDetailsRelation>();
                    var _expWorkCodeDetail = new ExpenseVoucherWorkDetailsRelation
                    {
                        WorkCode = _workcodeId,
                        ExpenseAmount = expenseMaster.NetPayable,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = userId
                    };
                    _wcrList.Add(_expWorkCodeDetail);
                    expenseMaster.ExpenseVoucherWorkDetailsRelations = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(_wcrList);
                }
                else
                {
                    foreach (var item in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
                    {
                        //item.Balance = item.WorkCodeDataVal.WorkCodeBudget;
                        item.Balance = item.WorkCodeDataVal.ExpenseAmount;
                    }

                    if (expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM.Count == 1)
                    {
                        expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM[0].ExpenseAmount = expenseMaster.NetPayable;
                    }

                    expenseMaster.ExpenseVoucherWorkDetailsRelations = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM);
                }
            }
            expenseMaster.ExpenseVoucherHistories = mapper.Map<List<ExpenseVoucherHistory>>(expenseVoucherVM.expenseVoucherHistoryVM);

            //deduction
            if (expenseVoucherVM.ExpenseDeductionVM != null)
            {
                if (expenseVoucherVM.ExpenseDeductionVM.Count <= 0)
                {
                    expenseMaster.ExpenseDeductions = null;
                }
                else
                {
                    expenseMaster.ExpenseDeductions = mapper.Map<List<ExpenseDeduction>>(expenseVoucherVM.ExpenseDeductionVM);
                }
            }

            /// comment on 8 Sep 2019
            /// 
            bool lastApprover = true;
            ////bool lastApprover = false;

            //if (expenseMaster.IsApproved == IsApprovedTypes.Rejected)
            //{
            //    lastApprover = true;
            //    foreach (var x in expenseMaster.ExpenseVoucherHistories)
            //    {
            //        x.Status = IsApprovedTypes.Rejected;
            //    }
            //}
            //else
            //{
            //    var isLastApprover = expenseVoucherVM.expenseVoucherHistoryVM.Where(x => x.IsLastApprover == true && x.VoucherCode == expenseMaster.VoucherCode).ToList();
            //    if (isLastApprover.Count != 0)
            //    {
            //        lastApprover = true;
            //        expenseMaster.IsApproved = IsApprovedTypes.Approved;
            //    }
            //    else
            //    { expenseMaster.IsApproved = IsApprovedTypes.SentForApproval; }
            //}

            /// comment on 8 Sep 2019
            _fMSUnitOfWork.ExpenseVoucherRepository.CreateExpenseVoucher(expenseMaster, userId, lastApprover, expenseVoucherVM.ExpenseVoucherMasterVM.EntryType);
            _fMSUnitOfWork.Save();
            //_fMSUnitOfWork.FMSAccountTransactionRepository.CreateAccountTransaction()
            ////get new generated VoucherCode
            int exvcode = expenseMaster.VoucherCode;

            //ExpenseVoucherOrderDetail
            {
                var _orderDetail = new ExpenseVoucherOrderDetail
                {
                    VoucherCode = exvcode,
                    OrderTypeId = 6,
                    PartyId = expenseMaster.PartyId,
                    //PartyCode = expenseMaster.PartyCode,
                    Description = expenseMaster.Description,
                    PayAmount = expenseMaster.NetPayable,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = userId,
                };
                _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Add(_orderDetail);
                _fMSUnitOfWork.Save();
            }

            expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseMaster);
            expenseVoucherVM.ExpenseVoucherDetailsVM = mapper.Map<List<ExpenseVoucherDetailsVM>>(expenseMaster.ExpenseVoucherDetails);
            expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseMaster.ExpenseVoucherWorkDetailsRelations);
            expenseVoucherVM.ExpenseDeductionVM = mapper.Map<List<ExpenseDeductionVM>>(expenseMaster.ExpenseDeductions);
            return expenseVoucherVM;
        }

        //public ExpenseVoucherVM CreateExpenseVoucherI(ExpenseVoucherVM expenseVoucherVM, int userId, int roleId)
        //{
        //    expenseVoucherVM = GetHistoryData(expenseVoucherVM, userId, roleId);
        //    #region Get Voucher Number By Module
        //    if (expenseVoucherVM.ExpenseVoucherMasterVM.ApprovedBy == null)
        //    {
        //        var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ExpenseVoucherCode);
        //        if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
        //        {
        //            expenseVoucherVM.ExpenseVoucherMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
        //            documentNumberingScheme.DocCurrNo++;
        //            var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
        //            _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
        //        }
        //    }
        //    #endregion

        //    var expenseMaster = mapper.Map<ExpenseVoucherMaster>(expenseVoucherVM.ExpenseVoucherMasterVM);
        //    expenseMaster.ExpenseVoucherDetails = mapper.Map<List<ExpenseVoucherDetail>>(expenseVoucherVM.ExpenseVoucherDetailsVM);
        //    if (expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM != null && expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM.Count > 0)
        //    {
        //        expenseMaster.ExpenseVoucherWorkDetailsRelations = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM);
        //    }
        //    else
        //    {
        //        var _AcCode = expenseMaster.ExpenseVoucherDetails.FirstOrDefault().AccountHeadCode;

        //        var _ledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == _AcCode);
        //        var _ledgerId = _ledger != null ? _ledger.LedgerId : 5303;
        //        var _wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.LedgerId == _ledgerId);
        //        var _workcodeId = _wc != null ? _wc.WorkId : 0;
        //        var _wcrList = new List<ExpenseVoucherWorkDetailsRelation>();
        //        var _expWorkCodeDetail = new ExpenseVoucherWorkDetailsRelation
        //        {
        //            WorkCode = _workcodeId,
        //            ExpenseAmount = expenseMaster.NetPayable,
        //            IsActive = true,
        //            CreatedOn = DateTime.Now,
        //            CreatedBy = userId
        //        };
        //        _wcrList.Add(_expWorkCodeDetail);
        //        expenseMaster.ExpenseVoucherWorkDetailsRelations = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(_wcrList);
        //    }

        //    expenseMaster.ExpenseVoucherHistories = mapper.Map<List<ExpenseVoucherHistory>>(expenseVoucherVM.expenseVoucherHistoryVM);

        //    //deduction
        //    if (expenseVoucherVM.ExpenseDeductionVM != null)
        //    {
        //        if (expenseVoucherVM.ExpenseDeductionVM.Count <= 0)
        //        {
        //            expenseMaster.ExpenseDeductions = null;
        //        }
        //        else
        //        {
        //            expenseMaster.ExpenseDeductions = mapper.Map<List<ExpenseDeduction>>(expenseVoucherVM.ExpenseDeductionVM);
        //        }
        //    }

        //    //_fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().Add(expenseMaster);
        //    //_fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().AddRange(expenseMaster.ExpenseVoucherDetails);
        //    //_fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().AddRange(expenseMaster.ExpenseVoucherWorkDetailsRelations);
        //    //if(expenseMaster.ExpenseDeductions != null)
        //    //{
        //    //    _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().AddRange(expenseMaster.ExpenseDeductions);
        //    //}
        //    //_fMSUnitOfWork.DbEntityContext.SaveChanges();
        //    _fMSUnitOfWork.ExpenseVoucherRepository.CreateExpenseVoucherTransaction(expenseMaster);            
        //    _fMSUnitOfWork.Save();
        //    int exvcode = expenseMaster.VoucherCode;

        //    if(expenseVoucherVM.ContractBondVM != null)
        //    {
        //        var cbond = mapper.Map<ExpenseVoucherOrderDetail>(expenseVoucherVM.ContractBondVM);
        //        cbond.VoucherCode = expenseMaster.VoucherCode;
        //        cbond.OrderTypeId = expenseMaster.ProjectOrderTypeId;
        //        cbond.PayAmount = expenseMaster.NetPayable;
        //        cbond.CreatedBy = _LoginUser.UserID;
        //        cbond.CreatedOn = DateTime.Now;
        //        _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Add(cbond);
        //        _fMSUnitOfWork.Save();
        //    }
        //    ////ExpenseVoucherOrderDetail
        //    //{
        //    //    var _orderDetail = new ExpenseVoucherOrderDetail
        //    //    {
        //    //        VoucherCode = exvcode,
        //    //        OrderTypeId = expenseVoucherVM.ExpenseVoucherMasterVM.ProjectOrderTypeId,
        //    //        PartyId = expenseMaster.PartyId,
        //    //        //PartyCode = expenseMaster.PartyCode,
        //    //        Description = expenseMaster.Description,
        //    //        PayAmount = expenseMaster.NetPayable,
        //    //        IsActive = true,
        //    //        CreatedOn = DateTime.Now,
        //    //        CreatedBy = userId,
        //    //    };
        //    //    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Add(_orderDetail);
        //    //    _fMSUnitOfWork.Save();
        //    //}
        //    //var _transactions = _fMSUnitOfWork.FMSAccountTransactionRepository.CreateExpenseVoucherTransaction(expenseMaster);
        //    //_fMSUnitOfWork.DbEntityContext.Set<AccountTransaction>().AddRange(_transactions);


        //    expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseMaster);
        //    expenseVoucherVM.ExpenseVoucherDetailsVM = mapper.Map<List<ExpenseVoucherDetailsVM>>(expenseMaster.ExpenseVoucherDetails);
        //    expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseMaster.ExpenseVoucherWorkDetailsRelations);
        //    expenseVoucherVM.ExpenseDeductionVM = mapper.Map<List<ExpenseDeductionVM>>(expenseMaster.ExpenseDeductions);
        //    return expenseVoucherVM;
        //}
        public List<ExpenseVoucherMasterVM> GetExpenseAllVoucher()
        {
            var expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true));
            return expenseVoucherVM;
        }


        public int checkIsallow(int VoucherCode, int roleID)
        {
            int returnResult = 0;
            var expensevoucherHistory = _fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x => x.VoucherCode == VoucherCode).OrderByDescending(x => x.ID).FirstOrDefault();
            if (expensevoucherHistory != null)
            {
                if (expensevoucherHistory.SendForApprovalTo == roleID && expensevoucherHistory.Status != FMSConstant.APPROVER_REJECTED)
                {
                    returnResult = 1;
                }
            }

            return returnResult;
        }
        public string HistoryStatus(int VoucherCode, bool? IsPayment, string IsPaid)
        {
            string returnResult = string.Empty;
            if (IsPayment == true)
            {
                returnResult = IsPaid;
            }
            else
            {
                var expensevoucherHistory = _fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x => x.VoucherCode == VoucherCode).ToList().LastOrDefault();
                if (expensevoucherHistory != null)
                {
                    if (expensevoucherHistory.Status == FMSConstant.APPROVER_WAITING) //2
                    {
                        //var xx = _fMSUnitOfWork.ConfigureRoleRepository.GetByOptions(x => x.RoleID == expensevoucherHistory.SendForApprovalTo);
                        var xx = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().Where(x => x.UserRefId == expensevoucherHistory.SendForApprovalTo).FirstOrDefault();
                        if (xx != null)
                        {
                            returnResult = "Send for Approval " + xx.UserName;
                        }
                    }
                    else if (expensevoucherHistory.Status == FMSConstant.APPROVER_APPROVED) //1
                    {
                        //var xx = _fMSUnitOfWork.ConfigureRoleRepository.GetByOptions(x => x.RoleID == expensevoucherHistory.RoleID);
                        var xx = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().Where(x => x.UserRefId == expensevoucherHistory.SendForApprovalTo).FirstOrDefault();
                        if (xx != null)
                        {
                            returnResult = "Approved by " + xx.UserName;
                        }
                    }
                    else if (expensevoucherHistory.Status == FMSConstant.APPROVER_REJECTED) //0
                    {
                        //var xx = _fMSUnitOfWork.ConfigureRoleRepository.GetByOptions(x => x.RoleID == expensevoucherHistory.RoleID);
                        var xx = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().Where(x => x.UserRefId == expensevoucherHistory.SendForApprovalTo).FirstOrDefault();
                        if (xx != null)
                        {
                            returnResult = "Rejected by " + xx.UserName;
                        }
                    }
                }

            }
            return returnResult;
        }
        public bool IsLastApprover(int VoucherCode, int roleID)
        {
            bool returnResult = false;
            var expensevoucherHistory = _fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x => x.VoucherCode == VoucherCode).OrderByDescending(x => x.ID).FirstOrDefault();
            if (expensevoucherHistory != null)
            {
                if (expensevoucherHistory.IsLastApprover == null && expensevoucherHistory.SendForApprovalTo == roleID && expensevoucherHistory.Status != FMSConstant.APPROVER_REJECTED)
                {
                    returnResult = true;
                }
            }
            return returnResult;
        }

        public List<ExpenseVoucherMasterVM> GetAllExpenseVoucherDetails(string VoucherNumber, DateTime? VoucherDate, int? VendorId, int roleId)
        {
            var expenseVoucherVM = new List<ExpenseVoucherMasterVM>();

            //if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate == null)
            //{
            //    expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber)).OrderByDescending(x => x.VoucherCode));
            //}
            //else if (VoucherDate != null && string.IsNullOrEmpty(VoucherNumber))
            //{
            //    expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherCode));
            //}
            //else if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate != null)
            //{
            //    expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber) && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherCode));
            //}
            //else
            //{
            //    expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true).OrderByDescending(x => x.VoucherCode));
            //}
            //if (VendorId != null && VendorId != 0)
            //{
            //    expenseVoucherVM = expenseVoucherVM.Where(x => x.ContractorVendorCode == VendorId).ToList();
            //}
            //var expenseVoucher = mapper.Map<List<ExpenseVoucherMaster>>(expenseVoucherVM);
            //expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherGetVendorName(expenseVoucher.ToList()));

            //var expensevoucherHistory = _fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x=>x.SendForApprovalTo ==roleId).ToList();

            expenseVoucherVM = (from p in _fMSUnitOfWork._context.Set<ExpenseVoucherMaster>() //expenseVoucherVM
                                from payment in _fMSUnitOfWork._context.Set<PaymentVoucherVendorDetail>().Where(a => a.ExpenseVoucherCode == p.VoucherCode).DefaultIfEmpty()
                                from dept in _fMSUnitOfWork._context.Set<DepartmentMaster>().Where(b => b.DepartmentId == p.DepartmentId).DefaultIfEmpty()
                                from party in _fMSUnitOfWork._context.Set<PartyMaster>().Where(c => c.PartyId == p.ContractorVendorCode).DefaultIfEmpty()
                                where (string.IsNullOrEmpty(VoucherNumber) || p.VoucherNumber == VoucherNumber)
                                && (VoucherDate == null || p.VoucherDate == VoucherDate)
                                && (VendorId == null || p.ContractorVendorCode == VendorId)
                                select new ExpenseVoucherMasterVM
                                {
                                    VoucherCode = p.VoucherCode,
                                    IsChildCreated = p.ReferenceVoucherCode,
                                    VoucherNumber = p.VoucherNumber,
                                    VoucherDate = p.VoucherDate,
                                    DepartmentId = p.DepartmentId,
                                    InvoiceNo = p.InvoiceNo,
                                    InvoiceDate = p.InvoiceDate,
                                    ContractorVendorCode = p.ContractorVendorCode,
                                    PaymentTerm = p.PaymentTerm,
                                    InvoicePDFPath = p.InvoicePDFPath,
                                    Amount = p.Amount,
                                    NetPayable = p.NetPayable,
                                    SubDepartmentId = p.SubDepartmentId,
                                    TDSTotal = p.TDSTotal,
                                    OtherDeductionTotal = p.OtherDeductionTotal,
                                    Description = p.Description,
                                    IsActive = p.IsActive,
                                    CreatedBy = p.CreatedBy,
                                    CreatedOn = p.CreatedOn,
                                    ModifiedBy = p.ModifiedBy,
                                    ModifiedOn = p.ModifiedOn,
                                    IsApproved = p.IsApproved,
                                    ApprovedBy = p.ApprovedBy,
                                    Remarks = p.Remarks,
                                    ReferenceNumber = p.ReferenceNumber,
                                    ContractorVendorName = party.PartyName,//.ContractorVendorName,
                                    PartyId = p.PartyId,
                                    LedgerId = p.LedgerId,
                                    Department = dept.DepartmentName,
                                    ReferenceVoucherCode = p.ReferenceVoucherCode,
                                    EntryType = string.Empty,// p.EntryType,
                                    IsPayment = payment == null ? false : true, //p.IsPayment,
                                    //IsPaid = p.IsPaid,
                                    IsPaid = payment != null ? ((payment.PayStatus == 1 ? "Paid" : "Partially Paid")) : string.Empty,
                                    Security = p.Security,
                                    MiscellaneousDeposit = p.MiscellaneousDeposit,
                                    LabourCess = p.LabourCess,
                                    OtherDeductionOrRecoveryAmount = p.OtherDeductionOrRecoveryAmount,
                                    CGSTOutput = p.CGSTOutput,
                                    SGSTOutput = p.SGSTOutput,
                                    IGSTOutput = p.IGSTOutput,
                                    //ApprovalAllowRole = expensevoucherHistory.Count == 0?0:(expensevoucherHistory.OrderByDescending(m=>m.ID).Where(x=>x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.SentForApproval && x.SendForApprovalTo == roleId)).Count ==0?1:0)

                                    RoleAllowForApprove = 1,//checkIsallow(p.VoucherCode,roleId),
                                    IsLastApprover = true, //IsLastApprover(p.VoucherCode, roleId),
                                    //AllStatusHistory = HistoryStatus(p.VoucherCode, (payment == null ? false : true), (payment != null ? ((payment.PayStatus == 1 ? "Paid" : "Partially Paid")) : string.Empty))
                                    ////RoleAllowForApprove = expensevoucherHistory.Count == 0 ? 0 : ((expensevoucherHistory.OrderByDescending(m => m.ID).Where(x => x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.SentForApproval && x.SendForApprovalTo == roleId).ToList().Count) !=0 ?1:0),
                                    //// IsLastApprover = expensevoucherHistory.Count == 0 ? false : ((expensevoucherHistory.OrderByDescending(m => m.ID).Where(x => x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.Approved && x.SendForApprovalTo == null && x.IsLastApprover==true).ToList().Count) != 0 ? true : false)
                                }
                        ).ToList();

            var query = expenseVoucherVM.GroupBy(o => new { o.VoucherCode, o.VoucherNumber })
                        .Select(o => o.FirstOrDefault()).ToList();



            return query;
        }

        //public List<ExpenseVoucherMasterVM> GetAllExpenseVoucherDetails(string VoucherNumber, DateTime? VoucherDate, int? VendorId, int roleId)
        //{
        //    var expenseVoucherVM = new List<ExpenseVoucherMasterVM>();

        //    if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate == null)
        //    {
        //        expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber)).OrderByDescending(x => x.VoucherCode));
        //    }
        //    else if (VoucherDate != null && string.IsNullOrEmpty(VoucherNumber))
        //    {
        //        expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherCode));
        //    }
        //    else if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate != null)
        //    {
        //        expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber) && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherCode));
        //    }
        //    else
        //    {
        //        expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true).OrderByDescending(x => x.VoucherCode));
        //    }
        //    if (VendorId != null && VendorId != 0)
        //    {
        //        expenseVoucherVM = expenseVoucherVM.Where(x => x.ContractorVendorCode == VendorId).ToList();
        //    }
        //    var expenseVoucher = mapper.Map<List<ExpenseVoucherMaster>>(expenseVoucherVM);
        //    expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherGetVendorName(expenseVoucher.ToList()));

        //    //var expensevoucherHistory = _fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x=>x.SendForApprovalTo ==roleId).ToList();

        //    expenseVoucherVM = (from p in expenseVoucherVM
        //                        join q in expenseVoucherVM on p.VoucherCode equals q.ReferenceVoucherCode into sd
        //                        from s in sd.DefaultIfEmpty()
        //                        //join approval in expensevoucherHistory on p.VoucherCode equals approval.VoucherCode into _history
        //                        //from history in _history.DefaultIfEmpty()

        //                        select new ExpenseVoucherMasterVM
        //                        {
        //                            VoucherCode = p.VoucherCode,
        //                            IsChildCreated = s != null ? (int)s.ReferenceVoucherCode : 0,
        //                            VoucherNumber = p.VoucherNumber,
        //                            VoucherDate = p.VoucherDate,
        //                            DepartmentId = p.DepartmentId,
        //                            InvoiceNo = p.InvoiceNo,
        //                            InvoiceDate = p.InvoiceDate,
        //                            ContractorVendorCode = p.ContractorVendorCode,
        //                            PaymentTerm = p.PaymentTerm,
        //                            InvoicePDFPath = p.InvoicePDFPath,
        //                            Amount = p.Amount,
        //                            NetPayable = p.NetPayable,
        //                            Description = p.Description,
        //                            IsActive = p.IsActive,
        //                            CreatedBy = p.CreatedBy,
        //                            CreatedOn = p.CreatedOn,
        //                            ModifiedBy = p.ModifiedBy,
        //                            ModifiedOn = p.ModifiedOn,
        //                            IsApproved = p.IsApproved,
        //                            ApprovedBy = p.ApprovedBy,
        //                            Remarks = p.Remarks,
        //                            ReferenceNumber = p.ReferenceNumber,
        //                            ContractorVendorName = p.ContractorVendorName,
        //                            PartyId = p.PartyId,
        //                            LedgerId = p.LedgerId,
        //                            Department = p.Department,
        //                            ReferenceVoucherCode = p.ReferenceVoucherCode,
        //                            EntryType = p.EntryType,
        //                            IsPayment = p.IsPayment,
        //                            IsPaid = p.IsPaid,
        //                            Security = p.Security,
        //                            MiscellaneousDeposit = p.MiscellaneousDeposit,
        //                            LabourCess = p.LabourCess,
        //                            OtherDeductionOrRecoveryAmount = p.OtherDeductionOrRecoveryAmount,
        //                            CGSTOutput =  p.CGSTOutput,
        //                            SGSTOutput = p.SGSTOutput,
        //                            IGSTOutput = p.IGSTOutput,
        //                            //ApprovalAllowRole = expensevoucherHistory.Count == 0?0:(expensevoucherHistory.OrderByDescending(m=>m.ID).Where(x=>x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.SentForApproval && x.SendForApprovalTo == roleId)).Count ==0?1:0)

        //                            RoleAllowForApprove = 1,//checkIsallow(p.VoucherCode,roleId),
        //                            IsLastApprover =true, //IsLastApprover(p.VoucherCode, roleId),
        //                            AllStatusHistory = HistoryStatus(p.VoucherCode, p.IsPayment, p.IsPaid)
        //                            //RoleAllowForApprove = expensevoucherHistory.Count == 0 ? 0 : ((expensevoucherHistory.OrderByDescending(m => m.ID).Where(x => x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.SentForApproval && x.SendForApprovalTo == roleId).ToList().Count) !=0 ?1:0),
        //                            // IsLastApprover = expensevoucherHistory.Count == 0 ? false : ((expensevoucherHistory.OrderByDescending(m => m.ID).Where(x => x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.Approved && x.SendForApprovalTo == null && x.IsLastApprover==true).ToList().Count) != 0 ? true : false)
        //                        }
        //                ).ToList();

        //    var query = expenseVoucherVM.GroupBy(o => new { o.VoucherCode, o.VoucherNumber })
        //                .Select(o => o.FirstOrDefault()).ToList();



        //    return query;
        //}
        public List<ExpenseVoucherMasterVM> GetAllExpenseVoucherDetailsOld(string VoucherNumber, DateTime? VoucherDate, int? VendorId, int roleId)
        {
            var expenseVoucherVM = new List<ExpenseVoucherMasterVM>();

            if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate == null)
            {
                expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber)).OrderByDescending(x => x.VoucherCode));
            }
            else if (VoucherDate != null && string.IsNullOrEmpty(VoucherNumber))
            {
                expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherCode));
            }
            else if (!string.IsNullOrEmpty(VoucherNumber) && VoucherDate != null)
            {
                expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true && x.VoucherNumber.Contains(VoucherNumber) && x.VoucherDate == VoucherDate).OrderByDescending(x => x.VoucherCode));
            }
            else
            {
                expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAll(x => x.IsActive == true).OrderByDescending(x => x.VoucherCode));
            }
            if (VendorId != null && VendorId != 0)
            {
                expenseVoucherVM = expenseVoucherVM.Where(x => x.ContractorVendorCode == VendorId).ToList();
            }
            var expenseVoucher = mapper.Map<List<ExpenseVoucherMaster>>(expenseVoucherVM);
            expenseVoucherVM = mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherGetVendorName(expenseVoucher.ToList()));

            //var expensevoucherHistory = _fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x=>x.SendForApprovalTo ==roleId).ToList();

            expenseVoucherVM = (from p in expenseVoucherVM
                                join q in expenseVoucherVM on p.VoucherCode equals q.ReferenceVoucherCode into sd
                                from s in sd.DefaultIfEmpty()
                                    //join approval in expensevoucherHistory on p.VoucherCode equals approval.VoucherCode into _history
                                    //from history in _history.DefaultIfEmpty()

                                select new ExpenseVoucherMasterVM
                                {
                                    VoucherCode = p.VoucherCode,
                                    IsChildCreated = s != null ? (int)s.ReferenceVoucherCode : 0,
                                    VoucherNumber = p.VoucherNumber,
                                    VoucherDate = p.VoucherDate,
                                    DepartmentId = p.DepartmentId,
                                    InvoiceNo = p.InvoiceNo,
                                    InvoiceDate = p.InvoiceDate,
                                    ContractorVendorCode = p.ContractorVendorCode,
                                    PaymentTerm = p.PaymentTerm,
                                    InvoicePDFPath = p.InvoicePDFPath,
                                    Amount = p.Amount,
                                    NetPayable = p.NetPayable,
                                    Description = p.Description,
                                    IsActive = p.IsActive,
                                    CreatedBy = p.CreatedBy,
                                    CreatedOn = p.CreatedOn,
                                    ModifiedBy = p.ModifiedBy,
                                    ModifiedOn = p.ModifiedOn,
                                    IsApproved = p.IsApproved,
                                    ApprovedBy = p.ApprovedBy,
                                    Remarks = p.Remarks,
                                    ReferenceNumber = p.ReferenceNumber,
                                    ContractorVendorName = p.ContractorVendorName,
                                    PartyId = p.PartyId,
                                    LedgerId = p.LedgerId,
                                    Department = p.Department,
                                    ReferenceVoucherCode = p.ReferenceVoucherCode,
                                    EntryType = p.EntryType,
                                    IsPayment = p.IsPayment,
                                    IsPaid = p.IsPaid,
                                    Security = p.Security,
                                    MiscellaneousDeposit = p.MiscellaneousDeposit,
                                    LabourCess = p.LabourCess,
                                    OtherDeductionOrRecoveryAmount = p.OtherDeductionOrRecoveryAmount,
                                    CGSTOutput = p.CGSTOutput,
                                    SGSTOutput = p.SGSTOutput,
                                    IGSTOutput = p.IGSTOutput,
                                    //ApprovalAllowRole = expensevoucherHistory.Count == 0?0:(expensevoucherHistory.OrderByDescending(m=>m.ID).Where(x=>x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.SentForApproval && x.SendForApprovalTo == roleId)).Count ==0?1:0)

                                    RoleAllowForApprove = checkIsallow(p.VoucherCode, roleId),
                                    IsLastApprover = IsLastApprover(p.VoucherCode, roleId),
                                    AllStatusHistory = HistoryStatus(p.VoucherCode, p.IsPayment, p.IsPaid)
                                    //RoleAllowForApprove = expensevoucherHistory.Count == 0 ? 0 : ((expensevoucherHistory.OrderByDescending(m => m.ID).Where(x => x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.SentForApproval && x.SendForApprovalTo == roleId).ToList().Count) !=0 ?1:0),
                                    // IsLastApprover = expensevoucherHistory.Count == 0 ? false : ((expensevoucherHistory.OrderByDescending(m => m.ID).Where(x => x.VoucherCode == p.VoucherCode && x.Status == IsApprovedTypes.Approved && x.SendForApprovalTo == null && x.IsLastApprover==true).ToList().Count) != 0 ? true : false)
                                }
                        ).ToList();

            var query = expenseVoucherVM.GroupBy(o => new { o.VoucherCode, o.VoucherNumber })
                        .Select(o => o.FirstOrDefault()).ToList();



            return query;
        }
        //public List<ProjectInfo> GetProject(int WorkCode)
        //{
        //    return mapper.Map<List<ProjectInfo>>(_fMSUnitOfWork.ProjectRepository.GetAll(x => x.WorkCodeId == WorkCode).OrderBy(x => x.pro_Name));
        //}

        public ExpenseVoucherVM GetExpenseVoucherByRefrenceNumber(string ReferenceVoucher)
        {
            if (!string.IsNullOrEmpty(ReferenceVoucher))
            {
                var _Invoice = _fMSUnitOfWork._context.Set<InvoiceDetail>().Where(i => i.inv_InvoiceNo == ReferenceVoucher).FirstOrDefault();
                if (_Invoice != null)
                {
                    var voucher = (from invoice in _fMSUnitOfWork._context.Set<InvoiceDetail>().Where(i => i.inv_InvoiceNo == ReferenceVoucher).DefaultIfEmpty()
                                   from project in _fMSUnitOfWork._context.Set<ProjectInformation>().Where(p => p.ProjectId == invoice.inv_pro_ProjectId).DefaultIfEmpty()
                                   from party in _fMSUnitOfWork._context.Set<PartyMaster>().Where(pt => pt.PartyId == project.PartyId).DefaultIfEmpty()
                                   from dept in _fMSUnitOfWork._context.Set<DepartmentMaster>().Where(d => d.DepartmentId == invoice.CategoryID).DefaultIfEmpty()
                                   from budget in _fMSUnitOfWork._context.Set<PrimaryBudgetAllocationDetail>().Where(b => b.WorkCodeId == invoice.WorkCodeID && b.IsActive == true).DefaultIfEmpty()
                                   select new ExpenseVoucherVM
                                   {
                                       ExpenseVoucherMasterVM = new ExpenseVoucherMasterVM
                                       {
                                           ProjectID = invoice.inv_pro_ProjectId,
                                           VoucherNumber = string.Empty,
                                           VoucherDate = DateTime.Now,
                                           DepartmentId = invoice.CategoryID,
                                           InvoiceNo = invoice.inv_Id,
                                           InvoiceDate = invoice.inv_InvoiceDate,
                                           ContractorVendorCode = project.PartyId,
                                           InvoicePDFPath = invoice.inv_InvoicePath == null ? string.Empty : invoice.inv_InvoicePath,
                                           //Amount = invoice.inv_InvoiceAmount != null ? invoice.inv_InvoiceAmount : 0,
                                           //NetPayable = invoice.inv_TotalAmount != null ? invoice.inv_TotalAmount : 0,
                                           AmountII = invoice.inv_InvoiceAmount != null ? invoice.inv_InvoiceAmount : 0,
                                           NetPayableII = invoice.inv_TotalAmount != null ? invoice.inv_TotalAmount : 0,
                                           Description = "Project Invoice",
                                           IsActive = project.IsActive == 0 ? false : true,
                                           ReferenceNumber = invoice.inv_InvoiceNo,
                                           ContractorVendorName = party.PartyName,
                                           PartyId = project.PartyId,
                                           Department = dept.DepartmentName,
                                           OtherDeductionOrRecoveryAmount = invoice.OtherDeductionOrRecoveryAmount,
                                           Security = invoice.Security,
                                           LabourCess = invoice.LabourCess,
                                           MiscellaneousDeposit = invoice.MiscellaneousDeposit,
                                           CGSTOutput = invoice.inv_CGST_out,
                                           SGSTOutput = invoice.inv_SGST_out,
                                           IGSTOutput = invoice.inv_IGST_out,
                                           RoleAllowForApprove = null,
                                           IsLastApprover = null,
                                           AllStatusHistory = null
                                       }
                                   }).FirstOrDefault();
                    if (voucher != null && voucher.ExpenseVoucherMasterVM != null)
                    {
                        voucher.ExpenseVoucherMasterVM.Amount = voucher.ExpenseVoucherMasterVM.AmountII != null ? (decimal)voucher.ExpenseVoucherMasterVM.AmountII : 0;
                        voucher.ExpenseVoucherMasterVM.NetPayable = voucher.ExpenseVoucherMasterVM.NetPayableII != null ? (decimal)voucher.ExpenseVoucherMasterVM.NetPayableII : 0;

                        var _invno = voucher.ExpenseVoucherMasterVM.InvoiceNo;
                        var masterVoucher = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(m => m.InvoiceNo == _invno);
                        if (masterVoucher != null)
                        {
                            //voucher.ExpenseVoucherMasterVM.IsApproved = masterVoucher.IsApproved;
                            voucher.IsVoucherGenerated = true;
                            voucher.IsInvoiceGenerated = true;
                        }
                        else
                        {
                            voucher.IsVoucherGenerated = false;
                            voucher.IsInvoiceGenerated = false;
                        }
                    }

                    //var InvoiceDetail2 = mapper.Map<InvoiceDetail>(_fMSUnitOfWork.InvoiceDetailRepository.GetAll(x => x.inv_InvoiceNo == ReferenceVoucher).FirstOrDefault());
                    //var budget2 = mapper.Map<PrimaryBudgetAllocationDetail>(_fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.WorkCodeId == InvoiceDetail2.WorkCodeID).FirstOrDefault());
                    var InvoiceDetail = mapper.Map<InvoiceDetail>(_fMSUnitOfWork._context.Set<InvoiceDetail>().Where(i => i.inv_InvoiceNo == ReferenceVoucher).FirstOrDefault());
                    var PrimaryBudget = InvoiceDetail != null ? mapper.Map<PrimaryBudgetAllocationDetail>(_fMSUnitOfWork._context.Set<PrimaryBudgetAllocationDetail>().Where(b => b.WorkCodeId == InvoiceDetail.WorkCodeID).FirstOrDefault()) : null;

                    if (voucher != null && InvoiceDetail != null)
                    {
                        var VoucherDetail = new ExpenseVoucherDetailsVM
                        {
                            AccountHeadCode = (PrimaryBudget != null ? (PrimaryBudget.WorkCode != null ? (PrimaryBudget.WorkCode.COALedgerDetail != null ? PrimaryBudget.WorkCode.COALedgerDetail.LedgerId : 0) : (0)) : 0),
                            Amount = InvoiceDetail.inv_InvoiceAmount != null ? (decimal)InvoiceDetail.inv_InvoiceAmount : 0,
                            PayableAmount = (decimal)InvoiceDetail.inv_InvoiceAmount + (InvoiceDetail.inv_SGST != null && InvoiceDetail.inv_SGST != 0 ? ((decimal)InvoiceDetail.inv_SGST + (decimal)InvoiceDetail.inv_CGST) : (decimal)InvoiceDetail.inv_IGST) - (InvoiceDetail.IncomeTax != null && InvoiceDetail.IncomeTax != 0 ? InvoiceDetail.IncomeTax : 0),
                            SGST = InvoiceDetail.inv_SGST != null && InvoiceDetail.inv_SGST != 0 ? (decimal)InvoiceDetail.inv_SGST : 0,
                            SGSTPercentage = InvoiceDetail.inv_SGST != null && InvoiceDetail.inv_SGST != 0 ? (((decimal)InvoiceDetail.inv_SGST / (decimal)InvoiceDetail.inv_InvoiceAmount) * 100) : 0,
                            CGST = InvoiceDetail.inv_CGST != null && InvoiceDetail.inv_CGST != 0 ? (decimal)InvoiceDetail.inv_CGST : 0,
                            CGSTPercentage = InvoiceDetail.inv_CGST != null && InvoiceDetail.inv_CGST != 0 ? (((decimal)InvoiceDetail.inv_CGST / (decimal)InvoiceDetail.inv_InvoiceAmount) * 100) : 0,
                            IGST = InvoiceDetail.inv_IGST != null && InvoiceDetail.inv_IGST != 0 ? (decimal)InvoiceDetail.inv_IGST : 0,
                            IGSTPercentage = InvoiceDetail.inv_IGST != null && InvoiceDetail.inv_IGST != 0 ? (((decimal)InvoiceDetail.inv_IGST / (decimal)InvoiceDetail.inv_InvoiceAmount) * 100) : 0,
                            ITSection = InvoiceDetail.TDSSectionId,
                            TDS = InvoiceDetail.IncomeTax != null && InvoiceDetail.IncomeTax != 0 ? InvoiceDetail.IncomeTax : 0,
                            TDSPercentage = InvoiceDetail.IncomeTax != null && InvoiceDetail.IncomeTax != 0 ? (((decimal)InvoiceDetail.IncomeTax / (decimal)InvoiceDetail.inv_InvoiceAmount) * 100) : 0,
                            IsActive = true
                        };

                        voucher.ExpenseVoucherDetailsVM = new List<ExpenseVoucherDetailsVM>();
                        voucher.ExpenseVoucherDetailsVM.Add(VoucherDetail);
                    }

                    var WorkDetailRelation = (from inv in _fMSUnitOfWork._context.Set<InvoiceDetail>().Where(i => i.inv_InvoiceNo == ReferenceVoucher).DefaultIfEmpty()
                                              from wcode in _fMSUnitOfWork._context.Set<WorkCode>().Where(w => w.WorkId == inv.WorkCodeID).DefaultIfEmpty()
                                              from project in _fMSUnitOfWork._context.Set<ProjectInformation>().Where(p => p.ProjectId == inv.inv_pro_ProjectId).DefaultIfEmpty()
                                              from budget in _fMSUnitOfWork._context.Set<viewWorkCodeBudgetBalance>().Where(p => p.WorkCodeId == wcode.WorkId).DefaultIfEmpty()

                                              select new ExpenseVoucherWorkDetailsRelationVM
                                              {
                                                  WorkCode = inv.WorkCodeID,
                                                  ProjectID = project.ProjectId,
                                                  IsActive = true,
                                                  WorkCodeDataVal = new WorkCodeVM
                                                  {
                                                      WorkId = wcode.WorkId,
                                                      WorkCodeId = wcode.WorkCodeId,
                                                      WorkAccountCode = wcode.WorkAccountCode,
                                                      WorkCodeBudget = budget.WorkCodeActualBudgetbalance,
                                                      WorkCodeDescription = wcode.WorkCodeDescription,
                                                      WorkDepartmentId = wcode.WorkDepartmentId,
                                                      IsActive = wcode.IsActive,
                                                      DepartmentId = wcode.DepartmentId,
                                                      LedgerId = wcode.LedgerId,
                                                      ProjectName = project.ProjectName
                                                  }
                                              }).ToList();
                    voucher.ExpenseVoucherWorkDetailsRelationVM = WorkDetailRelation;

                    voucher.VendorDetail = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == voucher.ExpenseVoucherMasterVM.ContractorVendorCode));
                    voucher.WorkCodeVM = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == voucher.ExpenseVoucherMasterVM.DepartmentId));

                    //voucher.AccountCodeDropDownVM = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAccountCodeByWorkCode(WorkCodeId));
                    foreach (var details in voucher.ExpenseVoucherWorkDetailsRelationVM)
                    {
                        var dataDetail = GetAccountCodeDropDown((int)details.WorkCode);
                        voucher.AccountCodeDropDownVM.AddRange(dataDetail);
                    }
                    voucher.TDSVM = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
                    voucher.ContractorVM = mapper.Map<List<PartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll(x => x.IsActive == true && (x.PartyTypeId == FMSConstant.PARTY_TYPE_CONTRACTOR || x.PartyTypeId == FMSConstant.PARTY_TYPE_VENDOR)).OrderBy(x => x.PartyName.Trim()));

                    //deduction
                    //var config = GetDataFMS<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>();
                    var deductionDetails = (from ded in _fMSUnitOfWork._context.Set<ExpenseDeduction>() //.Where(i => i.ExpenseVoucherId == voucher.ExpenseVoucherMasterVM.VoucherCode)
                                            join wcd in _fMSUnitOfWork._context.Set<WorkCode>() on ded.DeductionMasterId equals wcd.WorkId
                                            where ded.ExpenseVoucherId == voucher.ExpenseVoucherMasterVM.VoucherCode
                                            && wcd.WorkType.ToUpper() == "DEDUCTION"
                                            select new ExpenseDeductionVM
                                            {
                                                DeductionAmount = ded.DeductionAmount,
                                                CreatedOn = ded.CreatedOn,
                                                IsActive = ded.IsActive,
                                                DeductionId = ded.DeductionId,
                                                DeductionMasterId = ded.DeductionMasterId,
                                                DeductionName = wcd.WorkCodeDescription,
                                                ExpenseVoucherId = ded.ExpenseVoucherId,
                                                Reason = ded.Reason
                                            }).ToList();
                    voucher.ExpenseDeductionVM = deductionDetails;
                    voucher.IsInvoiceExist = true;
                    return voucher;
                }
                else
                {
                    var voucher = new ExpenseVoucherVM();
                    voucher.TDSVM = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
                    voucher.ContractorVM = mapper.Map<List<PartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll(x => x.IsActive == true && (x.PartyTypeId == FMSConstant.PARTY_TYPE_CONTRACTOR || x.PartyTypeId == FMSConstant.PARTY_TYPE_VENDOR)).OrderBy(x => x.PartyName.Trim()));

                    var getDepartment = GetDepartmentDropDown();
                    if (voucher.ExpenseVoucherMasterVM != null)
                        voucher.ExpenseVoucherMasterVM.Department = getDepartment.Where(X => X.DepartmentId == voucher.ExpenseVoucherMasterVM.DepartmentId).SingleOrDefault().DepartmentName;

                    voucher.IsInvoiceExist = false;
                    return voucher;
                }
            }
            else
            {
                var voucher = new ExpenseVoucherVM();
                voucher.TDSVM = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
                voucher.ContractorVM = mapper.Map<List<PartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll(x => x.IsActive == true && (x.PartyTypeId == FMSConstant.PARTY_TYPE_CONTRACTOR || x.PartyTypeId == FMSConstant.PARTY_TYPE_VENDOR)).OrderBy(x => x.PartyName.Trim()));

                var getDepartment = GetDepartmentDropDown();
                if (voucher.ExpenseVoucherMasterVM != null)
                    voucher.ExpenseVoucherMasterVM.Department = getDepartment.Where(X => X.DepartmentId == voucher.ExpenseVoucherMasterVM.DepartmentId).SingleOrDefault().DepartmentName;

                voucher.IsInvoiceExist = false;
                return voucher;
            }
        }

        //public ExpenseVoucherVM GetExpenseVoucherByRefrenceNumber(string ReferenceVoucher)
        //{
        //    var expenseVoucherVM = new ExpenseVoucherVM();
        //    var dataInvoice = _fMSUnitOfWork.InvoiceDetailRepository.GetAll(x => x.inv_InvoiceNo == ReferenceVoucher).ToList();
        //    var dataProject = _fMSUnitOfWork.ProjectRepository.GetAll(x => x.pro_IsActive != 0).ToList();
        //    var department = _fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true).ToList();
        //    var parties = _fMSUnitOfWork.PartyMasterRepository.GetAll(x => x.IsActive == true).ToList();
        //    var expensevoucherHistory = _fMSUnitOfWork.ExpenseVoucherHistoryRepository.GetAll(x => x.SendForApprovalTo == 0).ToList();

        //    if (dataInvoice != null && dataInvoice.Count != 0)
        //    {
        //        var workCodeID = dataInvoice[0].WorkCodeID;


        //        //var dataCOA = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.WorkCodeId == (int)workCodeID).FirstOrDefault().WorkCode.COALedgerDetail.LedgerId;
        //        var dataCOA = 0;
        //        var budget = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.WorkCodeId == (int)workCodeID).FirstOrDefault();
        //        if (budget != null)
        //        {
        //            if (budget.WorkCode != null)
        //            {
        //                if (budget.WorkCode.COALedgerDetail != null)
        //                {
        //                    dataCOA = budget.WorkCode.COALedgerDetail.LedgerId;
        //                }
        //            }
        //        }

        //        /// Previous code. change on 12 Jun  2019 var dataCOA = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.WorkCodeId == (int)workCodeID).FirstOrDefault().WorkCode.COALedgerDetail.IntemediateAccountId;
        //        expenseVoucherVM.ExpenseVoucherMasterVM =
        //                            (from inv in dataInvoice
        //                             join prg in dataProject on inv.inv_pro_ProjectId equals prg.pro_ProjectId into _lprg
        //                             from lprg in _lprg.DefaultIfEmpty()

        //                             join dpt in department on inv.CategoryID equals dpt.DepartmentId into _ldpt
        //                             from ldpt in _ldpt.DefaultIfEmpty()


        //                             join party in parties on lprg.pro_ContractorCode equals party.PartyId into _lparty
        //                             from lparty in _lparty.DefaultIfEmpty()

        //                             select new ExpenseVoucherMasterVM
        //                             {
        //                                 ProjectID = inv.inv_pro_ProjectId,
        //                                 VoucherNumber = string.Empty,
        //                                 VoucherDate = DateTime.Now,
        //                                 DepartmentId = inv.CategoryID,
        //                                 InvoiceNo = inv.inv_Id,
        //                                 InvoiceDate = inv.inv_InvoiceDate,
        //                                 ContractorVendorCode = lprg.pro_ContractorCode,
        //                                 InvoicePDFPath = inv.inv_InvoicePath == null ? string.Empty : inv.inv_InvoicePath,
        //                                 Amount = inv.inv_InvoiceAmount != null ? (decimal)inv.inv_InvoiceAmount : 0,
        //                                 NetPayable = inv.inv_TotalAmount != null ? (decimal)inv.inv_TotalAmount : 0,
        //                                 Description = "Project Invoice",
        //                                 IsActive = lprg.pro_IsActive == 0 ? false : true,
        //                                 ReferenceNumber = inv.inv_InvoiceNo,
        //                                 ContractorVendorName = lparty.PartyName,
        //                                 PartyId = lprg.pro_ContractorCode,
        //                                 Department = ldpt.DepartmentName,
        //                                 OtherDeductionOrRecoveryAmount = inv.OtherDeductionOrRecoveryAmount,
        //                                 Security = inv.Security,
        //                                 LabourCess = inv.LabourCess,
        //                                 MiscellaneousDeposit = inv.MiscellaneousDeposit,
        //                                 CGSTOutput = inv.inv_CGST_out,
        //                                 SGSTOutput = inv.inv_SGST_out,
        //                                 IGSTOutput = inv.inv_IGST_out,

        //                                 RoleAllowForApprove = null,
        //                                 IsLastApprover = null,
        //                                 AllStatusHistory = null

        //                             }).FirstOrDefault();

        //        expenseVoucherVM.ExpenseVoucherDetailsVM = (from inv in dataInvoice
        //                                                    join prg in dataProject on inv.inv_pro_ProjectId equals prg.pro_ProjectId into _lprg
        //                                                    from lprg in _lprg.DefaultIfEmpty()
        //                                                    select new ExpenseVoucherDetailsVM
        //                                                    {
        //                                                        AccountHeadCode = dataCOA,
        //                                                        Amount = inv.inv_InvoiceAmount != null ? (decimal)inv.inv_InvoiceAmount : 0,
        //                                                        PayableAmount = (decimal)inv.inv_InvoiceAmount + (inv.inv_SGST != null && inv.inv_SGST != 0 ? ((decimal)inv.inv_SGST + (decimal)inv.inv_CGST) : (decimal)inv.inv_IGST) - (inv.IncomeTax != null && inv.IncomeTax != 0 ? inv.IncomeTax : 0),
        //                                                        SGST = inv.inv_SGST != null && inv.inv_SGST != 0 ? (decimal)inv.inv_SGST : 0,
        //                                                        SGSTPercentage = inv.inv_SGST != null && inv.inv_SGST != 0 ? (((decimal)inv.inv_SGST / (decimal)inv.inv_InvoiceAmount) * 100) : 0,
        //                                                        CGST = inv.inv_CGST != null && inv.inv_CGST != 0 ? (decimal)inv.inv_CGST : 0,
        //                                                        CGSTPercentage = inv.inv_CGST != null && inv.inv_CGST != 0 ? (((decimal)inv.inv_CGST / (decimal)inv.inv_InvoiceAmount) * 100) : 0,
        //                                                        IGST = inv.inv_IGST != null && inv.inv_IGST != 0 ? (decimal)inv.inv_IGST : 0,
        //                                                        IGSTPercentage = inv.inv_IGST != null && inv.inv_IGST != 0 ? (((decimal)inv.inv_IGST / (decimal)inv.inv_InvoiceAmount) * 100) : 0,
        //                                                        ITSection = inv.TDSSectionId,
        //                                                        TDS = inv.IncomeTax != null && inv.IncomeTax != 0 ? inv.IncomeTax : 0,
        //                                                        TDSPercentage = inv.IncomeTax != null && inv.IncomeTax != 0 ? (((decimal)inv.IncomeTax / (decimal)inv.inv_InvoiceAmount) * 100) : 0,
        //                                                        IsActive = true
        //                                                    }).ToList();


        //        expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = (from inv in dataInvoice
        //                                                                join prg in dataProject on inv.inv_pro_ProjectId equals prg.pro_ProjectId into _lprg
        //                                                                from lprg in _lprg.DefaultIfEmpty()
        //                                                                select new ExpenseVoucherWorkDetailsRelationVM
        //                                                                {
        //                                                                    WorkCode = inv.WorkCodeID,
        //                                                                    ProjectID = lprg.pro_ProjectId,
        //                                                                    IsActive = true
        //                                                                }).ToList();


        //        /////////////////////// code


        //        foreach (var expenseRelation in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
        //        {
        //            expenseRelation.Is_Visible = false;
        //            expenseRelation.WorkCodeDataVal = mapper.Map<WorkCodeVM>(_fMSUnitOfWork.WorkCodeRepository.GetByOptions(x => x.WorkId == expenseRelation.WorkCode));
        //            var tempProjectCode = 0;
        //            if (expenseRelation.ProjectID == null)
        //            {
        //                tempProjectCode = 0;
        //            }
        //            else
        //            {
        //                tempProjectCode = (int)expenseRelation.ProjectID;
        //            }

        //            expenseRelation.WorkCodeDataVal.WorkCodeBudget = GetBalance((int)expenseRelation.WorkCode, (int)tempProjectCode, (int)expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId);
        //            if (expenseRelation.ProjectID != null)
        //            {
        //                expenseRelation.WorkCodeDataVal.ProjectName = _fMSUnitOfWork.ProjectRepository.GetByOptions(x => x.pro_ProjectId == expenseRelation.ProjectID).pro_Name;
        //            }
        //            else
        //            { expenseRelation.WorkCodeDataVal.ProjectName = "-"; }
        //        }
        //        expenseVoucherVM.VendorDetail = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == expenseVoucherVM.ExpenseVoucherMasterVM.ContractorVendorCode));
        //        expenseVoucherVM.WorkCodeVM = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId));
        //        foreach (var details in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
        //        {
        //            var dataDetail = GetAccountCodeDropDown((int)details.WorkCode);
        //            expenseVoucherVM.AccountCodeDropDownVM.AddRange(dataDetail);
        //        }
        //        var getTDS = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
        //        expenseVoucherVM.TDSVM = mapper.Map<List<TDSCategoryAVM>>(getTDS);
        //        var getPartyDetails = mapper.Map<List<PartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll(x => x.IsActive == true && (x.PartyTypeId == (int)PartyTypeIds.Contractor || x.PartyTypeId == (int)PartyTypeIds.Vendor)).OrderBy(x => x.PartyName.Trim()));
        //        expenseVoucherVM.ContractorVM = mapper.Map<List<PartyMasterVM>>(getPartyDetails);
        //        var getDepartment = GetDepartmentDropDown();
        //    }

        //    else
        //    {
        //        var getTDS = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
        //        expenseVoucherVM.TDSVM = mapper.Map<List<TDSCategoryAVM>>(getTDS);
        //        var getPartyDetails = mapper.Map<List<PartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll(x => x.IsActive == true && (x.PartyTypeId == (int)PartyTypeIds.Contractor || x.PartyTypeId == (int)PartyTypeIds.Vendor)).OrderBy(x => x.PartyName.Trim()));
        //        expenseVoucherVM.ContractorVM = mapper.Map<List<PartyMasterVM>>(getPartyDetails);
        //        var getDepartment = GetDepartmentDropDown();
        //        if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
        //            expenseVoucherVM.ExpenseVoucherMasterVM.Department = getDepartment.Where(X => X.DepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId).SingleOrDefault().DepartmentName;
        //    }
        //    return expenseVoucherVM;
        //}

        public ExpenseVoucherMasterVM IsExist(string ReferenceCode)
        {
            var expenseVoucher = new ExpenseVoucherMaster();
            if (ReferenceCode != null)
                expenseVoucher = _fMSUnitOfWork.ExpenseVoucherRepository.GetByOptions(x => x.ReferenceNumber == ReferenceCode && x.IsActive == true && x.IsApproved != 0);
            else
                expenseVoucher = null;

            return mapper.Map<ExpenseVoucherMasterVM>(expenseVoucher); ;
        }
        public ExpenseVoucherVM GetExpenseVoucher(int VoucherCode, int roleID)
        {
            var expenseVoucherVM = new ExpenseVoucherVM();
            var expenseVoucher = new ExpenseVoucherMaster();
            if (VoucherCode != 0)
                expenseVoucher = _fMSUnitOfWork.ExpenseVoucherRepository.GetByOptions(x => x.VoucherCode == VoucherCode && x.IsActive == true, "ExpenseVoucherDetails,ExpenseVoucherWorkDetailsRelations");
            else
                expenseVoucher = null;
            if (expenseVoucher != null)
            {
                expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseVoucher);
                var data = _fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherDetailGetName(expenseVoucher.ExpenseVoucherDetails.ToList());
                var ExpenseVoucherDetailDummy = mapper.Map<List<ExpenseVoucherDetailsVM>>(data);
                expenseVoucherVM.ExpenseVoucherDetailsVM = mapper.Map<List<ExpenseVoucherDetailsVM>>(ExpenseVoucherDetailDummy);
                //COMMENTED DUE TO SLOW PERFORMENCE
                //expenseVoucherVM.PaymentAccountTransactionVM = mapper.Map<List<PaymentAccountTransactionVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAccountTransactionDetails(expenseVoucher.VoucherNumber).ToList());
                expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseVoucher.ExpenseVoucherWorkDetailsRelations);


                expenseVoucherVM.expenseVoucherHistoryVM = mapper.Map<List<ExpenseVoucherHistoryVM>>(expenseVoucher.ExpenseVoucherHistories);

                var history = expenseVoucherVM.expenseVoucherHistoryVM.OrderByDescending(h => h.ID).Where(h => h.SendForApprovalTo == roleID).FirstOrDefault();
                if (history != null)
                {
                    if (history.IsLastApprover == null)
                        expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved = FMSConstant.APPROVER_WAITING; //IsApprovedTypes.SentForApproval;//2
                    else expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved = FMSConstant.APPROVER_APPROVED; //IsApprovedTypes.Approved; //1
                }

                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations.Count != 0)
                {
                    foreach (var expenseRelation in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
                    {
                        expenseRelation.Is_Visible = false;
                        if (expenseRelation.WorkCode == 0)
                        {
                            expenseRelation.WorkCode = 5404;
                        }
                        expenseRelation.WorkCodeDataVal = mapper.Map<WorkCodeVM>(_fMSUnitOfWork.WorkCodeRepository.GetByOptions(x => x.WorkId == expenseRelation.WorkCode));

                        var tempProjectCode = 0;
                        if (expenseRelation.ProjectID == null)
                        {
                            tempProjectCode = 0;
                        }
                        else
                        {
                            tempProjectCode = (int)expenseRelation.ProjectID;
                        }
                        //08-June-2021 skumar budget balance check
                        //expenseRelation.WorkCodeDataVal.WorkCodeBudget = GetBalance((int)expenseRelation.WorkCode, (int)tempProjectCode, (int)expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId);
                        if (expenseRelation.WorkCode == 5404)
                        {
                            expenseRelation.WorkCodeDataVal.WorkCodeBudget = expenseRelation.ExpenseAmount;
                            expenseRelation.WorkCodeDataVal.WorkCodeBudgetBalance = expenseRelation.ExpenseAmount;
                            expenseRelation.WorkCodeDataVal.ExpenseAmount = expenseRelation.ExpenseAmount;
                        }
                        else
                        {
                            expenseRelation.WorkCodeDataVal.WorkCodeBudget = _fMSUnitOfWork.DbEntityContext.Set<viewWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == expenseRelation.WorkCode).BudgetAmount;
                            expenseRelation.WorkCodeDataVal.ExpenseAmount = _fMSUnitOfWork.DbEntityContext.Set<viewWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == expenseRelation.WorkCode).WorkCodeActualBudgetbalance;
                        }

                        //if (expenseRelation.ProjectID != null)
                        //{
                        //    expenseRelation.WorkCodeDataVal.ProjectName = _fMSUnitOfWork.ProjectRepository.GetByOptions(x => x.pro_ProjectId == expenseRelation.ProjectID).pro_Name;
                        //}
                        //else
                        //{ expenseRelation.WorkCodeDataVal.ProjectName = "-"; }
                    }
                    expenseVoucherVM.VendorDetail = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == expenseVoucher.ContractorVendorCode));
                    //expenseVoucherVM.WorkCodeVM = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId));
                    expenseVoucherVM.WorkCodeVM = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.SubDepartmentId));
                    foreach (var details in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
                    {
                        var dataDetail = GetAccountCodeDropDown((int)details.WorkCode);
                        expenseVoucherVM.AccountCodeDropDownVM.AddRange(dataDetail);

                    }
                }
                else
                {
                    expenseVoucherVM.VendorDetail = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == expenseVoucher.ContractorVendorCode));
                    // expenseVoucherVM.WorkCodeVM = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId));
                    //foreach (var details in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
                    //{
                    var dataDetail = GetAccountCodeDropDown(null);
                    expenseVoucherVM.AccountCodeDropDownVM.AddRange(dataDetail);

                    //}
                }

            }

            if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
            {
                var dataInvoice = _fMSUnitOfWork.InvoiceDetailRepository.GetAll(x => x.inv_Id == expenseVoucherVM.ExpenseVoucherMasterVM.InvoiceNo).FirstOrDefault();
                if (dataInvoice != null)
                { expenseVoucherVM.ExpenseVoucherMasterVM.ProjectID = dataInvoice.inv_pro_ProjectId; }
            }
            var getTDS = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
            expenseVoucherVM.TDSVM = mapper.Map<List<TDSCategoryAVM>>(getTDS);
            //var getPartyDetails = mapper.Map<List<PartyMasterVM>>(_fMSUnitOfWork.PartyMasterRepository.GetAll(x => x.IsActive == true && (x.PartyTypeId == (int)PartyTypeIds.Contractor || x.PartyTypeId == (int)PartyTypeIds.Vendor)).OrderBy(x => x.PartyName.Trim()));
            //expenseVoucherVM.ContractorVM = mapper.Map<List<PartyMasterVM>>(getPartyDetails);
            var getDepartment = GetDepartmentDropDown();


            if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
            {
                expenseVoucherVM.ExpenseVoucherMasterVM.Department = getDepartment.Where(X => X.DepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId).SingleOrDefault().DepartmentName;
                expenseVoucherVM.ExpenseVoucherMasterVM.SubDepartment = expenseVoucherVM.ExpenseVoucherMasterVM.SubDepartmentId > 0 ? GetDataFMS<DivisionMaster>(m => m.DivisionId == expenseVoucherVM.ExpenseVoucherMasterVM.SubDepartmentId).FirstOrDefault().DivisionName : string.Empty;
            }
            //deduction
            if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
            {
                //var config = GetDataFMS<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>();
                var data = (from exp in _fMSUnitOfWork._context.Set<ExpenseDeduction>() //.Where(i => i.ExpenseVoucherId == VoucherCode)
                            join wcd in _fMSUnitOfWork._context.Set<WorkCode>() on exp.DeductionMasterId equals wcd.WorkId
                            where exp.ExpenseVoucherId == VoucherCode
                            && wcd.WorkType.ToUpper() == "DEDUCTION"
                            select new ExpenseDeductionVM
                            {
                                DeductionMasterId = exp.DeductionMasterId,
                                ExpenseVoucherId = exp.ExpenseVoucherId,
                                DeductionId = exp.DeductionId,
                                DeductionAmount = exp.DeductionAmount,
                                Reason = exp.Reason,
                                DeductionName = wcd.WorkCodeDescription
                            }).ToList();
                expenseVoucherVM.ExpenseDeductionVM = data;
            }
            return expenseVoucherVM;
        }

        public decimal GetBalance(int WorkCode, int ProjectCode, int DepartmentCode)
        {
            dynamic ProjectData = new List<ExpandoObject>();
            decimal result = decimal.Zero;
            //if (ProjectCode == null)  n
            //{
            //    ProjectCode = 0;
            //}
            //if (DepartmentCode == null)
            //{
            //    DepartmentCode = 0;
            //}
            var data = GetProjectBalance(WorkCode, (int)ProjectCode);
            //if (ProjectCode == null || ProjectCode == 0)
            if (ProjectCode == 0)
            {
                foreach (var item in data)
                {
                    if (item.DepartmentId == DepartmentCode)
                    {
                        //result += (decimal)item.BudgetAmount;
                        result = (decimal)item.WorkCodeBudgetBalance;
                    }
                }
            }
            else
            {
                foreach (var item in data)
                {
                    if (item.ProjectId == ProjectCode && item.DepartmentId == DepartmentCode)
                    {
                        // result += (decimal)item.BudgetAmount;
                        result += (decimal)item.ProjectBudgetBalance;
                    }
                }
            }
            return result;
        }

        public List<ExpenseVoucherMasterVM> GetAllExpenseVoucherNum()
        {
            return mapper.Map<List<ExpenseVoucherMasterVM>>(_fMSUnitOfWork.ExpenseVoucherMasterRepository.GetAll());
        }
        public List<COALedgerDetailVM> GetAccountSubHead(object[] parameters)
        {
            string spQuery = "[FMS].[usp_GetPaymentAccountHead]{0}";
            return mapper.Map<List<COALedgerDetailVM>>(_fMSUnitOfWork.usp_GetPaymentAccountHead_ResultRepository.ExecuteQuery(spQuery, parameters));
        }

        public List<DepartmentMasterVM> GetDepartmentDropDown()
        {
            return mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true).OrderBy(x => x.DepartmentName));
        }
        public List<BudgetTransferVM> GetAllBudgetDetailsByWorkCode(object[] parameters)
        {
            string spQuery = "[FMS].[Sp_GetWorkCodeWiseBudgetBalance] {0}"; // Work Code
            var data = _fMSUnitOfWork.SpGetWorkCodeWiseBudgetBalanceResultRepository.ExecuteQuery(spQuery, parameters);
            var budgetBalance = mapper.Map<List<BudgetTransferVM>>(data);
            return budgetBalance;
        }

        public List<WorkCodeVM> GetWorCodeDropDown(int DepartmentId, bool isProject)
        {
            var workCodeDataVM = new List<WorkCodeVM>();
            var data = GetDataFMS<viewWorkCodeBudgetBalance>();
            var workCodeLst = GetDataFMS<PrimaryBudgetAllocationDetail>();
            var workCodeList = GetDataFMS<WorkCode>();
            //var FY = GetDataFMS<FinancialYear>(m => m.FYStartDate.Year <= DateTime.Now.Year && m.FYEndDate.Year >= DateTime.Now.Year && m.IsActive == true).FirstOrDefault();
            //var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(f => f.IsCurrentFinancialYear == true && f.IsActive == true).FirstOrDefault();
            var FY = GetDataFMS<FinancialYear>(m => m.IsCurrentFinancialYear == true && m.IsActive == true).FirstOrDefault();
            var priBudget = GetDataFMS<PrimaryBudget>(m => m.FinancialYearId == FY.Id).FirstOrDefault();
            //workCodeDataVM = (from work in data
            //                  join workcode in workCodeList on work.WorkCodeId equals workcode.WorkId
            //                  where work.DepartmentId == DepartmentId && work.BudgetAmount > 0 && work.FinancialYearId == FY.Id
            //                  select new WorkCodeVM
            //                  {
            //                      WorkId = work.WorkCodeId,
            //                      WorkCodeId = work.WorkCode,
            //                      WorkCodeDescription = work.WorkCodeDescription,
            //                      WorkCodeBudget = work.WorkCodeActualBudgetbalance,
            //                      WorkAccountCode = workcode.WorkAccountCode,
            //                      LedgerId = workcode.LedgerId,
            //                      WorkDepartmentId = workcode.WorkDepartmentId
            //                  }).ToList();
            workCodeDataVM = (from work in workCodeLst
                              where work.IsActive == true
                              && work.BudgetAmount > 0
                              && work.PrimaryBudgetId == priBudget.Id
                              select new WorkCodeVM
                              {
                                  WorkId = (int)work.WorkCodeId,
                                  WorkCodeId = work.WorkCode.WorkCodeId,
                                  WorkCodeDescription = work.WorkCode.WorkCodeDescription,
                                  WorkCodeBudget = work.BudgetAmount,
                                  WorkAccountCode = work.WorkCode.WorkAccountCode,
                                  LedgerId = work.WorkCode.LedgerId,
                                  WorkDepartmentId = work.WorkCode.WorkDepartmentId
                              }).ToList();


            //var dataProject = _fMSUnitOfWork.ProjectRepository.GetAll().Select(m => m.WorkCodeId).ToList();
            //var data = new List<PrimaryBudgetAllocationDetail>();
            ////var workCodeLst = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.DepartmentId == DepartmentId && x.BudgetAmount > 0 && x.IsChargableAccount == true).ToList();
            //var workCodeLst = _fMSUnitOfWork.PrimaryBudgetAllocationDetailRepository.GetAll(x => x.DepartmentId == DepartmentId && x.BudgetAmount > 0).ToList();
            //if (isProject == true)
            //{
            //    data = workCodeLst.Where(c => dataProject.Contains((int)c.WorkCodeId)).ToList();
            //}
            //else
            //{
            //    data = workCodeLst.Where(c => !dataProject.Contains((int)c.WorkCodeId)).ToList();
            //}
            //foreach (var item in data)
            //foreach (var item in workCodeLst)
            //{
            //    var workCode = mapper.Map<WorkCodeVM>(_fMSUnitOfWork.WorkCodeRepository.GetByOptions(x => x.WorkId == item.WorkCodeId));
            //    if (workCode != null)
            //    {
            //        object[] parameters = { item.WorkCodeId };
            //        var WorkCodeBudgetBalance = GetAllBudgetDetailsByWorkCode(parameters);
            //        foreach (var work in WorkCodeBudgetBalance)
            //        {
            //            workCode.WorkCodeBudget += work.WorkCodeBudgetBalance;
            //        }
            //    }
            //    workCodeDataVM.Add(workCode);
            //}
            return workCodeDataVM;
        }

        public List<BudgetTransferVM> GetProjectBalance(int WorkCodeId, int ProjectId)
        {
            object[] parameters = { WorkCodeId };
            var WorkCodeBudgetBalance = GetAllBudgetDetailsByWorkCode(parameters);

            return WorkCodeBudgetBalance;
        }

        public List<ConfigurationVM> GetAccountCodeDropDown(int? WorkCodeId)
        {
            //var data = _fMSUnitOfWork.ExpenseVoucherRepository.GetAccountCodeByWorkCode(WorkCodeId);
            var data = GetAccountCode(WorkCodeId);
            return mapper.Map<List<ConfigurationVM>>(data);
        }

        public List<ConfigurationVM> GetAccountCode(int? WorkCodeId)
        {
            var data = new List<ConfigurationVM>();
            if (WorkCodeId != null && WorkCodeId > 0)
            {
                // return mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true).OrderBy(x => x.DepartmentName));
                data = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAccountCodeByWorkCode(WorkCodeId));

            }
            else
            {

                //object[] parameters = { AccountCategory.Expenses };
                //string spQuery = "[FMS].[usp_GetPaymentAccountHead] {0}"; // Work Code
                //var resultSP = _fMSUnitOfWork.usp_GetPaymentAccountHead_ResultRepository.ExecuteQuery(spQuery, parameters).ToList();
                //data = (from sp in resultSP
                //        select new ConfigurationVM()
                //        {
                //            ConfigurationId = sp.LedgerId,
                //            ConfigText = sp.LedgerName
                //        }).Distinct().ToList()
                //        .ToList();

                data = (from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where lzr.AccountHeadId == 4530 && lzr.PrimaryAccountId == 5321
                        select new ConfigurationVM
                        {
                            ConfigurationId = lzr.LedgerId,
                            ConfigText = lzr.LedgerName
                        }).ToList();

            }
            return data.ToList();
        }
        public List<ConfigurationVM> GetAllSavedVendor()
        {
            var data = _fMSUnitOfWork.ExpenseVoucherRepository.GetAllSavedVendor();
            return mapper.Map<List<ConfigurationVM>>(data);
        }

        public DataSourceResult GetExpenseVoucherDetailsAsDataSource(DataSourceRequest request, ExpenseVoucherMasterVM expenceVoucher)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            expenceVoucher.FYCode = expenceVoucher.FYCode ?? fy.FYYearCode;
            var data = (from p in _fMSUnitOfWork._context.Set<ExpenseVoucherMaster>()
                        from payment in _fMSUnitOfWork._context.Set<PaymentVoucherVendorDetail>().Where(a => a.ExpenseVoucherCode == p.VoucherCode).DefaultIfEmpty()
                        from dept in _fMSUnitOfWork._context.Set<DepartmentMaster>().Where(b => b.DepartmentId == p.DepartmentId).DefaultIfEmpty()
                        from party in _fMSUnitOfWork._context.Set<PartyMaster>().Where(c => c.PartyId == p.ContractorVendorCode).DefaultIfEmpty()
                        let payhistory = _fMSUnitOfWork._context.Set<ExpenseVoucherHistory>().Where(h => h.VoucherCode == p.VoucherCode).OrderByDescending(od => od.ID).FirstOrDefault()
                        from approver in _fMSUnitOfWork._context.Set<VUApplicationUserDetail>().Where(ap => ap.UserRefId == payhistory.SendForApprovalTo).DefaultIfEmpty()
                        where p.FYCode == expenceVoucher.FYCode
                        && (string.IsNullOrEmpty(expenceVoucher.VoucherNumber) || p.VoucherNumber == expenceVoucher.VoucherNumber)
                        && (expenceVoucher.SubDepartmentId == null || p.SubDepartmentId == expenceVoucher.SubDepartmentId)
                        && (expenceVoucher.VoucherDate == null || p.VoucherDate == expenceVoucher.VoucherDate)
                        && (expenceVoucher.ContractorVendorCode == null || p.ContractorVendorCode == expenceVoucher.ContractorVendorCode)
                        select new ExpenseVoucherMasterVM
                        {
                            VoucherCode = p.VoucherCode,
                            IsChildCreated = p.ReferenceVoucherCode,
                            VoucherNumber = p.VoucherNumber,
                            VoucherDate = p.VoucherDate,
                            DepartmentId = p.DepartmentId,
                            SubDepartmentId = p.SubDepartmentId,
                            InvoiceNo = p.InvoiceNo,
                            InvoiceDate = p.InvoiceDate,
                            ContractorVendorCode = p.ContractorVendorCode,
                            PaymentTerm = p.PaymentTerm,
                            InvoicePDFPath = p.InvoicePDFPath,
                            Amount = p.Amount,
                            NetPayable = p.NetPayable,
                            Description = p.Description,
                            IsActive = p.IsActive,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn,
                            IsApproved = p.IsApproved,
                            ApprovedBy = p.ApprovedBy,
                            Remarks = p.Remarks,
                            ReferenceNumber = p.ReferenceNumber,
                            ContractorVendorName = party.PartyName,//.ContractorVendorName,
                            PartyId = p.PartyId,
                            LedgerId = p.LedgerId,
                            Department = dept.DepartmentName,
                            ReferenceVoucherCode = p.ReferenceVoucherCode,
                            EntryType = string.Empty,// p.EntryType,
                            IsPayment = payment == null ? false : true,
                            IsPaid = payment != null ? ((payment.PayStatus == 1 ? "Paid" : "Partially Paid")) : string.Empty,
                            Security = p.Security,
                            MiscellaneousDeposit = p.MiscellaneousDeposit,
                            LabourCess = p.LabourCess,
                            OtherDeductionOrRecoveryAmount = p.OtherDeductionOrRecoveryAmount,
                            CGSTOutput = p.CGSTOutput,
                            SGSTOutput = p.SGSTOutput,
                            IGSTOutput = p.IGSTOutput,
                            RoleAllowForApprove = 1,//checkIsallow(p.VoucherCode,roleId),
                            IsLastApprover = true, //IsLastApprover(p.VoucherCode, roleId),
                            AllStatusHistory = (payment != null ? (payment.PayStatus == 1 ? "Paid" : "Partially Paid") : (payhistory != null ? (payhistory.Status == FMSConstant.APPROVER_APPROVED ? ("Approved by " + approver.UserName) : (payhistory.Status == FMSConstant.APPROVER_WAITING ? ("Sent for Approval " + approver.UserName) : (payhistory.Status == FMSConstant.APPROVER_REJECTED ? ("Rejected by " + approver.UserName) : ("Waiting for Action")))) : ("Not Paid")))
                        }).GroupBy(g => new { g.VoucherCode, g.VoucherNumber }).Select(s => s.FirstOrDefault());
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetExpenseVoucherListAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;
            var data = (from p in _fMSUnitOfWork._context.Set<ExpenseVoucherMaster>()
                        join dept in _fMSUnitOfWork._context.Set<DepartmentMaster>() on p.DepartmentId equals dept.DepartmentId
                        join d in _fMSUnitOfWork._context.Set<DivisionMaster>() on p.SubDepartmentId equals d.DivisionId
                        join party in _fMSUnitOfWork._context.Set<PartyMaster>() on p.PartyId equals party.PartyId
                        from payment in _fMSUnitOfWork._context.Set<PaymentVoucherVendorDetail>().Where(a => a.ExpenseVoucherCode == p.VoucherCode && p.IsActive == true).DefaultIfEmpty()
                        let wc = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().FirstOrDefault(w => w.VoucherCode == p.VoucherCode)
                        let evh = _fMSUnitOfWork._context.Set<ExpenseVoucherHistory>().Where(r => r.VoucherCode == p.VoucherCode).OrderByDescending(o => o.ID).FirstOrDefault()
                        let approver = _fMSUnitOfWork._context.Set<VUApplicationUserDetail>().Where(ap => ap.UserRefId == evh.SendForApprovalTo).FirstOrDefault()
                        let cfgv = _fMSUnitOfWork._context.Set<FMSConfiguration>().Where(c => c.ConfigId == p.VoucherTypeId && c.ConfigType.ToUpper() == "VOUCHER_TYPE").FirstOrDefault()
                        let cfg = _fMSUnitOfWork._context.Set<FMSConfiguration>().Where(c => c.ConfigId == p.ProjectOrderTypeId && c.ConfigType.ToUpper() == "ORDER_TYPE").FirstOrDefault()
                        where p.FYCode == model.FinancialYearCode
                        && (string.IsNullOrEmpty(model.VoucherNumber) || p.VoucherNumber == model.VoucherNumber)
                        && (model.SubDepartmentId == null || p.SubDepartmentId == model.SubDepartmentId)
                        && (model.VoucherDate == null || p.VoucherDate == model.VoucherDate)
                        && (model.ContractorVendorCode == null || p.ContractorVendorCode == model.ContractorVendorCode)
                        //orderby p.VoucherCode descending
                        select new VoucherMasterViewModel
                        {
                            Id = p.VoucherCode,
                            VoucherCode = p.VoucherCode,
                            ExVoucherCode = p.VoucherCode,
                            VoucherNumber = p.VoucherNumber,
                            ExVoucherNumber = p.VoucherNumber,
                            VoucherDate = p.VoucherDate,
                            ExVoucherDate = p.VoucherDate,
                            PyVoucherCode = payment != null ? payment.VoucherCode : null,
                            PyVoucherNumber = payment != null ? payment.PaymentVoucherVendorMaster.VoucherNumber : null,
                            PyVoucherDate = payment != null ? payment.PaymentVoucherVendorMaster.VoucherDate : null,
                            DepartmentId = p.DepartmentId,
                            Department = dept.DepartmentName,
                            SubDepartmentId = p.SubDepartmentId,
                            DivisionCode = p.SubDepartmentId,
                            DivisionId = p.SubDepartmentId,
                            DivisionName = d.DivisionName,
                            InvoiceNo = p.InvoiceNo,
                            InvoiceDate = p.InvoiceDate,
                            ContractorVendorCode = p.ContractorVendorCode,
                            PaymentTerm = p.PaymentTerm,
                            InvoicePDFPath = p.InvoicePDFPath,
                            DivisionRegisterNo = p.DivisionRegisterNo,
                            CentralAccountRegisterNo = p.CentralAccountRegisterNo,
                            Amount = p.Amount,
                            TaxableAmount = p.Amount,
                            GrossAmount = p.GrossAmount,
                            NetPayable = p.NetPayable,
                            CGSTAmount = p.ExpenseVoucherDetails.Sum(c => c.CGST),
                            SGSTAmount = p.ExpenseVoucherDetails.Sum(s => s.SGST),
                            IGSTAmount = p.ExpenseVoucherDetails.Sum(i => i.IGST),
                            TDSAmount = p.ExpenseVoucherDetails.Sum(t => t.TDS),
                            Description = p.Description,
                            IsActive = p.IsActive,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn,
                            IsApproved = p.IsApproved,
                            ApprovedBy = p.ApprovedBy,
                            Remarks = p.Remarks,
                            ReferenceNumber = p.ReferenceNumber,
                            ReferenceVoucherCode = p.ReferenceVoucherCode,
                            ContractorVendorName = party.PartyName,//.ContractorVendorName,
                            PartyId = p.PartyId,
                            PartyCode = party.PartyCode,
                            PartyName = party.PartyName,
                            LedgerId = p.LedgerId,
                            TypeEntry = p.TypeEntry,
                            IsPayment = payment == null ? false : true,
                            IsPaid = payment != null ? ((payment.PayStatus == 1 ? "Paid" : "Partially Paid")) : string.Empty,
                            Security = p.Security,
                            MiscellaneousDeposit = p.MiscellaneousDeposit,
                            LabourCess = p.LabourCess,
                            BookingId = p.BookingId,
                            TDSTotal = p.TDSTotal,
                            OtherDeductionTotal = p.OtherDeductionTotal,
                            TotalGST = p.TotalGST,
                            VoucherTypeId = p.VoucherTypeId,
                            VoucherType = cfgv != null ? cfgv.ConfigValue : string.Empty,
                            ProjectOrderTypeId = p.ProjectOrderTypeId,
                            OrderType = p.ProjectOrderTypeId==1 ? "CONTRACT BOND" : cfg.ConfigValue,
                            FinancialYearCode = p.FYCode,
                            ProjectType = p.ProjectType,
                            Narration = p.Narration,
                            ExVoucherStatusId = evh != null ? evh.Status : p.IsApproved,
                            ExVoucherStatus = evh != null ? (evh.Status == FMSConstant.APPROVER_APPROVED ? "Approved" : (evh.Status == FMSConstant.APPROVER_WAITING ? "Send For Approval" : (evh.Status == FMSConstant.APPROVER_REJECTED ? "Rejected" : "Waiting For Action"))) : string.Empty,
                            ExVoucherApproverId = p.ApprovedBy,
                            PyVoucherStatusId = payment != null ? (payment.PayStatus == 1 ? 1 : 0) : 0,
                            PyVoucherStatus = payment != null ? (payment.PayStatus == 1 ? "Paid" : "Not Paid") : string.Empty,
                            PyVoucherLockId = payment != null ? (payment.PaymentVoucherVendorMaster.ChequeIssueRTGSDispatch != null ? payment.PaymentVoucherVendorMaster.ChequeIssueRTGSDispatch.LockID : string.Empty) : string.Empty,
                            WorkCodeName = wc != null ? (_fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == wc.WorkCode).WorkCodeId) : string.Empty,
                            IsLastApprover = true, //IsLastApprover(p.VoucherCode, roleId),
                            Approver = approver != null ? approver.FullName : string.Empty,
                            UserRefId = _LoginUser.UserID,
                            UserName = _LoginUser.FullName
                        }).OrderByDescending(x=>x.VoucherCode);
            return data.ToDataSourceResult(request);

            //var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<VoucherViewDetail>()
            //            where (string.IsNullOrEmpty(expenceVoucher.VoucherNumber) || p.ExVoucherNumber == expenceVoucher.VoucherNumber)
            //            && (expenceVoucher.VoucherDate == null || p.ExVoucherDate == expenceVoucher.VoucherDate)
            //            && (expenceVoucher.ContractorVendorCode == null || p.ContractorVendorCode == expenceVoucher.ContractorVendorCode)
            //            && (expenceVoucher.SubDepartmentId == null || p.SubDepartmentId == expenceVoucher.SubDepartmentId)
            //            select new VoucherMasterViewModel
            //            {
            //                VoucherCode = p.ExVoucherCode,
            //                ExVoucherCode = p.ExVoucherCode,
            //                VoucherNumber = p.ExVoucherNumber,
            //                ExVoucherNumber = p.ExVoucherNumber,
            //                PyVoucherCode = p.PyVoucherCode,
            //                PyVoucherNumber = p.PyVoucherNumber,
            //                ReferenceVoucherCode = p.ExReferenceVoucherCode,
            //                VoucherDate = p.ExVoucherDate,
            //                ExVoucherDate = p.ExVoucherDate,
            //                DepartmentId = p.DepartmentId,
            //                SubDepartmentId = p.SubDepartmentId,
            //                DivisionCode = p.SubDepartmentId,
            //                Department = p.DepartmentName,
            //                DivisionName = p.DivisionName,
            //                InvoiceNo = p.InvoiceNo,
            //                InvoiceDate = p.InvoiceDate,
            //                ContractorVendorCode = p.ContractorVendorCode,
            //                PaymentTerm = p.PaymentTerm,
            //                InvoicePDFPath = p.InvoicePDFPath,
            //                Amount = p.GrossAmount,
            //                GrossAmount = p.GrossAmount,
            //                NetPayable = p.NetPayable,
            //                TaxableAmount = p.TaxableAmount,
            //                CGSTAmount = p.CGSTAmount,
            //                SGSTAmount = p.SGSTAmount,
            //                IGSTAmount = p.IGSTAmount,
            //                TDSAmount = p.TDSAmount,
            //                OtherDeductionTotal = p.OtherDeductionAmount,
            //                Description = p.Description,
            //                IsActive = p.IsActive,
            //                CreatedBy = p.CreatedBy,
            //                CreatedOn = p.CreatedOn,
            //                ModifiedBy = p.ModifiedBy,
            //                ModifiedOn = p.ModifiedOn,
            //                IsApproved = p.IsApproved,
            //                ApprovalStatusId = p.IsApproved,
            //                ApprovedBy = p.ApprovedBy,
            //                Remarks = p.Remarks,
            //                ReferenceNumber = p.ReferenceNumber,
            //                ContractorVendorName = p.PartyName,
            //                PartyId = p.PartyId,
            //                LedgerId = p.LedgerId,
            //                ExVoucherStatusId = p.ExVoucherStatusId,
            //                ExVoucherStatus = p.ExVoucherStatus,
            //                ExVoucherApproverId = p.ApprovedBy,
            //                PyVoucherStatusId = p.PyVoucherStatusId,
            //                PyVoucherStatus = p.PyVoucherStatus,
            //                PyVoucherDate = p.PyVoucherDate,
            //                PyVoucherLockId = p.PyVoucherLockId,
            //                WorkCodeName = p.WorkCode//,
            //                //WorkCodeDescription = p.WorkCodeName
            //            });
            //return data.ToDataSourceResult(request);
        }

        public List<DropDownVM> GetWorkCodeListByPartyId(DropDownVM ddvm)
        {
            //var party = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(p => p.PartyId == ddvm.RefId).FirstOrDefault();

            var list = (from party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                        join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on party.LedgerId equals wcode.LedgerId
                        where party.PartyId == ddvm.RefId
                        select new DropDownVM
                        {
                            Id = wcode.WorkId,
                            Text = wcode.WorkCodeId,
                            Type = wcode.WorkCodeDescription,
                            Value = wcode.WorkCodeId
                        }).ToList();
            return list;
        }

        //public DataSourceResult GetExpensePartyDetailsAsDataSource(DataSourceRequest request, PartyMasterVM pmvm)
        //{
        //    //var id = pmvm.PartyId;
        //    //var _PartyList = GetAll<PartyMasterVM, PartyMaster>(x => x.IsActive == true && (x.PartyTypeId == (int)PartyTypeIds.Contractor || x.PartyTypeId == (int)PartyTypeIds.Vendor || x.PartyTypeId == (int)PartyTypeIds.Employee) && (id == 0 || x.PartyId == id));
        //    //foreach (var item in _PartyList)
        //    //{
        //    //    item.PartyWithCode = !string.IsNullOrEmpty(item.PartyCode) ? item.PartyName + " - " + item.PartyCode : item.PartyName;
        //    //}
        //    var _PartyList = (from party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
        //                      where party.IsActive == true
        //                      && (party.PartyTypeId == (int)PartyTypeIds.Contractor || party.PartyTypeId == (int)PartyTypeIds.Vendor || party.PartyTypeId == (int)PartyTypeIds.Employee)
        //                      && (pmvm.PartyId == 0 || party.PartyId == pmvm.PartyId)
        //                      select new PartyMasterVM
        //                      {
        //                          AadhaarNumber = party.AadhaarNumber,
        //                          AnnualIncome = party.AnnualIncome,
        //                          AuthorizedSignatory = party.AuthorizedSignatory,
        //                          BankId = party.BankId,
        //                          BankName = party.BankName,
        //                          BranchId = party.BranchId,
        //                          BranchName = party.BranchName,
        //                          CorrespondenceAddress = party.CorrespondenceAddress,
        //                          CreatedBy = party.CreatedBy,
        //                          CreatedOn = party.CreatedOn,
        //                          DateofBirth = party.DateofBirth,
        //                          EmailId = party.EmailId,
        //                          EmployeeId = party.EmployeeId,
        //                          //EntityTypeId = (int)party.EntityTypeId,
        //                          EntityTypeId = party.EntityTypeId,
        //                          FatherName = party.FatherName,
        //                          Gender = party.Gender,
        //                          GSTNo = party.GSTNo,
        //                          IFSCode = party.IFSCode,
        //                          IsActive = party.IsActive,
        //                          LedgerId = party.LedgerId,
        //                          LedgerName = party.LedgerName,
        //                          MaritalStatus = party.MaritalStatus,
        //                          MobileNo = party.MobileNo,
        //                          ModifiedBy = party.ModifiedBy,
        //                          ModifiedOn = party.ModifiedOn,
        //                          MotherName = party.MotherName,
        //                          PanNo = party.PanNo,
        //                          PartyAcno = party.PartyAcno,
        //                          PartyAddress = party.PartyAddress,
        //                          PartyCode = party.PartyCode,
        //                          PartyId = party.PartyId,
        //                          PartyName = party.PartyName,
        //                          PartyTypeId = party.PartyTypeId,
        //                          PartyWithCode = !string.IsNullOrEmpty(party.PartyCode) ? party.PartyName + " - " + party.PartyCode : party.PartyName,
        //                          PhoneNo = party.PhoneNo,
        //                          Religion = party.Religion,
        //                          ServiceTaxNo = party.ServiceTaxNo,
        //                          TinTanNo = party.TinTanNo,
        //                          YearlyTurnover = party.YearlyTurnover
        //                      });
        //    return _PartyList?.ToDataSourceResult(request);
        //}

        public DataSourceResult GetExpensePartyDetailsAsDataSource(DataSourceRequest request, PartyMasterVM pmvm)
        {
            var _PartyList = (from party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                              where party.IsActive == true
                              //&& (party.PartyTypeId == (int)PartyTypeIds.Contractor || party.PartyTypeId == (int)PartyTypeIds.Vendor || party.PartyTypeId == (int)PartyTypeIds.Employee)
                              && (pmvm.PartyId == 0 || party.PartyId == pmvm.PartyId)
                              select new VendorDetailsVM
                              {
                                  AadhaarNumber = party.AadhaarNumber,
                                  BankId = party.BankId,
                                  BankName = party.BankName,
                                  BranchId = party.BranchId,
                                  BranchName = party.BranchName,
                                  CorrespondenceAddress = party.CorrespondenceAddress,
                                  EmailId = party.EmailId,
                                  EmployeeId = party.EmployeeId,
                                  GSTNo = party.GSTNo,
                                  IFSCode = party.IFSCode,
                                  IsActive = party.IsActive,
                                  LedgerId = party.LedgerId,
                                  LedgerName = party.LedgerName,
                                  PanNo = party.PanNo,
                                  PartyAcno = party.PartyAcno,
                                  PartyAddress = party.PartyAddress,
                                  PartyCode = party.PartyCode,
                                  PartyId = party.PartyId,
                                  PartyName = party.PartyName,
                                  PartyTypeId = party.PartyTypeId,
                                  PartyWithCode = !string.IsNullOrEmpty(party.PartyCode) ? party.PartyName + " - " + party.PartyCode : party.PartyName,
                                  PhoneNo = party.PhoneNo,
                                  ServiceTaxNo = party.ServiceTaxNo,
                                  TinTanNo = party.TinTanNo,
                                  YearlyTurnover = party.YearlyTurnover
                              });
            return _PartyList?.ToDataSourceResult(request);
        }

        //public BookingVM GetBookingDetailsById(int? bookingId)
        //{
        //    var booking = GetDataFMS<Booking>();
        //    var departmentList = GetDataFMS<WorkCircleMaster_PMS>();
        //    var expense = GetDataFMS<ExpenseVoucherMaster>();
        //    var bookingDetails = GetDataFMS<BookingInvoice>();
        //    var bookingInvoiceDetails = GetDataFMS<BookingInvoiceDetail>();
        //    decimal? totalAmount = 0;
        //    //var detailsList = (from book in booking
        //    //             join inv in bookingDetails on book.BookingId equals inv.BookingId
        //    //             join invdetail in bookingInvoiceDetails on inv.InvoiceId equals invdetail.InvoiceId
        //    //             where book.BookingId == bookingId
        //    //             select invdetail).ToList();
        //    //foreach (var item in detailsList)
        //    //{
        //    //    if (item.NetAmount != null) totalAmount = totalAmount + item.NetAmount;
        //    //    if (item.CGST != null) totalAmount = totalAmount + item.CGST;
        //    //    if (item.SGST != null) totalAmount = totalAmount + item.SGST;
        //    //    if (item.IGST != null) totalAmount = totalAmount + item.IGST;
        //    //    if (item.LabourCess != null) totalAmount = totalAmount + item.LabourCess;
        //    //    if (item.OtherCess != null) totalAmount = totalAmount + item.OtherCess;
        //    //    if (item.EducationCess != null) totalAmount = totalAmount + item.EducationCess;
        //    //    //totalAmount = totalAmount + item.NetAmount + item.CGST + item.SGST + item.IGST + item.LabourCess + item.OtherCess + item.EducationCess;
        //    //}
        //    var count = (from book in booking
        //                 join inv in bookingDetails on book.BookingId equals inv.BookingId
        //                 join invdetail in bookingInvoiceDetails on inv.InvoiceId equals invdetail.InvoiceId
        //                 where book.BookingId == bookingId
        //                 select invdetail).Count();

        //    var data = (from book in booking
        //                join inv in bookingDetails on book.BookingId equals inv.BookingId
        //                join exp in expense on book.BookingId equals exp.InvoiceNo into expGroup
        //                from expQuery in expGroup.DefaultIfEmpty()
        //                where book.BookingId == bookingId
        //                select new BookingVM
        //                {
        //                    BookingId = book.BookingId,
        //                    BookingNo = book.BookingNo,
        //                    BondNo = book.BondNo,
        //                    ProjectId = book.ProjectId,
        //                    ProjectName = book.ProjectInfo.pro_Name,
        //                    DepartmentId = book.DepartmentId,
        //                    Department = book.DepartmentMaster.DepartmentName,
        //                    VendorId = book.VendorId,
        //                    VendorCode = book.PartyMaster.PartyCode,
        //                    VendorName = book.PartyMaster.PartyName,
        //                    GrossAmount = book.BookingInvoices.Sum(x => x.InvoiceAmount == null ? 0 : x.InvoiceAmount),
        //                    //inv.BookingInvoiceDetails.Sum(m => m.CGST == null ? 0 : m.CGST) +
        //                    //inv.BookingInvoiceDetails.Sum(m => m.SGST == null ? 0 : m.SGST) +
        //                    //inv.BookingInvoiceDetails.Sum(m => m.IGST == null ? 0 : m.IGST) +
        //                    //inv.BookingInvoiceDetails.Sum(m => m.OtherCess == null ? 0 : m.OtherCess) +
        //                    //inv.BookingInvoiceDetails.Sum(m => m.LabourCess == null ? 0 : m.LabourCess) +
        //                    //inv.BookingInvoiceDetails.Sum(m => m.EducationCess == null ? 0 : m.EducationCess),
        //                    TotalBookingDeduction = 0,
        //                    TotalBookingPayableAmount = 0,
        //                    ServiceCount = count,
        //                    VoucherCode = expQuery.VoucherCode,
        //                    VoucherDate = expQuery.VoucherDate,
        //                    VoucherNumber = expQuery.VoucherNumber,
        //                    Narration = expQuery.Description,
        //                    WorkDepartmentId = book.WorkDepartmentId,
        //                    WorkDepartment = departmentList.Where(m => m.WorkCircleCode == book.WorkDepartmentId && m.IsActive == true).FirstOrDefault().WorkCircle
        //                }).FirstOrDefault();
        //    return data;
        //}

        //public DataSourceResult GetBookingList(DataSourceRequest request)
        //{
        //    var workCircleList = GetDataFMS<WorkCircleMaster_PMS>();
        //    var booking = GetDataFMS<Booking>();
        //    var expense = GetDataFMS<ExpenseVoucherMaster>();
        //    var data = (from book in booking
        //                join exp in expense on book.BookingId equals exp.BookingId into expGroup
        //                from expQuery in expGroup.DefaultIfEmpty()
        //                where book.IsActive == true
        //                select new BookingVM
        //                {
        //                    BookingId = book.BookingId,
        //                    BookingNo = book.BookingNo,
        //                    BondNo = book.BondNo,
        //                    ProjectId = book.ProjectId,
        //                    ProjectName = book.ProjectInfo.pro_Name,
        //                    DepartmentId = book.DepartmentId,
        //                    Department = book.DepartmentMaster.DepartmentName,
        //                    IsActive = book.IsActive,
        //                    VendorCode = book.PartyMaster.PartyCode,
        //                    VendorName = book.PartyMaster.PartyName,
        //                    VendorId = book.VendorId,
        //                    VoucherCode = expQuery.VoucherCode,
        //                    VoucherNumber = expQuery.VoucherNumber,
        //                    WorkDepartmentId = book.WorkDepartmentId,
        //                    WorkDepartment = workCircleList.Where(m => m.WorkCircleCode == book.WorkDepartmentId).FirstOrDefault().WorkCircle
        //                });
        //    return data.ToDataSourceResult(request);
        //}

        //public DataSourceResult GetBookingInvoiceList(DataSourceRequest request, int? BookingId)
        //{
        //    var bookingInvoice = GetDataFMS<BookingInvoice>();
        //    var bookingInvoiceDetails = GetDataFMS<BookingInvoiceDetail>();
        //    var data = (from book in bookingInvoice
        //                where book.BookingId == BookingId && book.IsActive == true
        //                select new BookingInvoiceVM
        //                {
        //                    BookingId = book.BookingId,
        //                    InvoiceId = book.InvoiceId,
        //                    InvoiceNo = book.InvoiceNo,
        //                    InvoiceAmount = book.InvoiceAmount,
        //                    InvoiceDate = book.InvoiceDate,
        //                    CGSTAmount = book.BookingInvoiceDetails.Sum(x => x.CGST) == null ? 0 : book.BookingInvoiceDetails.Sum(x => x.CGST),
        //                    SGSTAmount = book.BookingInvoiceDetails.Sum(x => x.SGST) == null ? 0 : book.BookingInvoiceDetails.Sum(x => x.SGST),
        //                    IGSTAmount = book.BookingInvoiceDetails.Sum(x => x.IGST) == null ? 0 : book.BookingInvoiceDetails.Sum(x => x.IGST),
        //                    LabourCess = book.BookingInvoiceDetails.Sum(x => x.LabourCess) == null ? 0 : book.BookingInvoiceDetails.Sum(x => x.LabourCess),
        //                    OtherCess = book.BookingInvoiceDetails.Sum(x => x.OtherCess) == null ? 0 : book.BookingInvoiceDetails.Sum(x => x.OtherCess),
        //                    EducationCess = book.BookingInvoiceDetails.Sum(x => x.EducationCess) == null ? 0 : book.BookingInvoiceDetails.Sum(x => x.EducationCess),
        //                    IsActive = book.IsActive,
        //                    InvoiceGrossAmount = book.InvoiceAmount,
        //                    NetAmount = book.BookingInvoiceDetails.Sum(x => x.NetAmount) == null ? 0 : book.BookingInvoiceDetails.Sum(x => x.NetAmount)
        //                });
        //    return data.ToDataSourceResult(request);
        //}

        //public List<BookingInvoiceDeductionVm> GetInvoiceDetails(int? invoiceId)
        //{
        //    try
        //    {
        //        var bookingInvoiceDetails = GetDataFMS<BookingInvoiceDetail>();
        //        var bookingInvoiceDeduction = GetDataFMS<BookingInvoiceDeduction>();

        //        var data = (from book in bookingInvoiceDetails
        //                    join ded in bookingInvoiceDeduction on book.BookingInvoiceDetailId equals ded.BookingInvoiceDetailId into dedGroup
        //                    from dedQuery in dedGroup.DefaultIfEmpty()
        //                    where book.InvoiceId == invoiceId && book.IsActive == true
        //                    select new BookingInvoiceDeductionVm
        //                    {
        //                        BookingInvoiceDetailId = book.BookingInvoiceDetailId,
        //                        InvoiceId = book.InvoiceId,
        //                        NetAmount = book.NetAmount == null ? 0 : book.NetAmount,
        //                        //NetAmount = (book.NetAmount == null ? 0 : book.NetAmount) + (book.CGST == null ? 0 : book.CGST) + (book.SGST == null ? 0 : book.SGST) + (book.IGST == null ? 0 : book.IGST) + (book.LabourCess == null ? 0 : book.LabourCess) + (book.OtherCess == null ? 0 : book.OtherCess) + (book.EducationCess == null ? 0 : book.EducationCess),
        //                        ServiceDescription = book.ServiceDescription,
        //                        CGST = dedQuery.CGST == null ? 0 : dedQuery.CGST,
        //                        SGST = dedQuery.SGST == null ? 0 : dedQuery.SGST,
        //                        IGST = dedQuery.IGST == null ? 0 : dedQuery.IGST,
        //                        LabourCess = dedQuery.LabourCess == null ? 0 : dedQuery.LabourCess,
        //                        OtherCess = dedQuery.OtherCess == null ? 0 : dedQuery.OtherCess,
        //                        //EducationCess = dedQuery.CGST == null ? 0 : dedQuery.CGST,
        //                        IsActive = book.IsActive,
        //                        CGSTPercentage = dedQuery.CGST == null ? 0 : (dedQuery.CGST * 100) / book.NetAmount,//(book.NetAmount + book.CGST + book.SGST + book.IGST + book.LabourCess + book.OtherCess + book.EducationCess),
        //                        SGSTPercentage = dedQuery.SGST == null ? 0 : (dedQuery.SGST * 100) / book.NetAmount,//(book.NetAmount + book.CGST + book.SGST + book.IGST + book.LabourCess + book.OtherCess + book.EducationCess),
        //                        IGSTPercentage = dedQuery.IGST == null ? 0 : (dedQuery.IGST * 100) / book.NetAmount,//(book.NetAmount + book.CGST + book.SGST + book.IGST + book.LabourCess + book.OtherCess + book.EducationCess),
        //                        IncomeTax = dedQuery.IncomeTax == null ? 0 : dedQuery.IncomeTax,
        //                        IncomeTaxPercentage = dedQuery.IncomeTax == null ? 0 : (dedQuery.IncomeTax * 100) / book.NetAmount,//(book.NetAmount + book.CGST + book.SGST + book.IGST + book.LabourCess + book.OtherCess + book.EducationCess),
        //                        LabourCessPercentage = dedQuery.LabourCess == null ? 0 : (dedQuery.LabourCess * 100) / book.NetAmount,//(book.NetAmount + book.CGST + book.SGST + book.IGST + book.LabourCess + book.OtherCess + book.EducationCess),
        //                        OtherCessPercentage = dedQuery.OtherCess == null ? 0 : (dedQuery.OtherCess * 100) / book.NetAmount,//(book.NetAmount + book.CGST + book.SGST + book.IGST + book.LabourCess + book.OtherCess + book.EducationCess),
        //                        Is_Visible = true,
        //                        ServiceAmount = (book.NetAmount == null ? 0 : book.NetAmount) + (book.CGST == null ? 0 : book.CGST) + (book.SGST == null ? 0 : book.SGST) + (book.IGST == null ? 0 : book.IGST) + (book.LabourCess == null ? 0 : book.LabourCess) + (book.OtherCess == null ? 0 : book.OtherCess) + (book.EducationCess == null ? 0 : book.EducationCess),
        //                        WorkCodeId = book.WorkCode.WorkCodeId,
        //                        BookingInvoiceDeductionId = dedQuery.BookingInvoiceDeductionId,
        //                        WorkId = book.WorkCodeId
        //                    }).ToList();
        //        return data;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }

        //}

        public DataSourceResult GetDocumentList(DataSourceRequest request, string docType, int? id)
        {
            var docList = GetDataFMS<InvoiceDocument>().Where(i => i.DocumentType == docType);
            var data = (from doc in docList
                        select new InvoiceDocumentVM
                        {
                            DocumentId = doc.DocumentId,
                            BookingNo = doc.BookingNo,
                            InvoiceNo = doc.InvoiceNo,
                            DocumentDescription = doc.DocumentDescription,
                            DocumentName = doc.DocumentName,
                            DocumentType = doc.DocumentType,
                            DocumentPath = doc.DocumentPath,
                            IsActive = doc.IsActive
                        });
            return data.ToDataSourceResult(request);
        }

        //public DataSourceResult GetBookingWorkCodeList(DataSourceRequest request, int? bookingId)
        //{
        //    //var bookingWorkCode = GetDataFMS<BookingWorkCode>();
        //    var data = (from book in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
        //                where book.IsActive == true
        //                select new BookingWorkcodeVM
        //                {
        //                    BookingId = book.BookingId,
        //                    IsActive = book.IsActive,
        //                    BookingInvoiceWorkCodeId = book.BookingInvoiceWorkCodeId,
        //                    WorkCodeId = book.WorkCodeId,
        //                    WorkCodeName = book.WorkCode.WorkCodeId,
        //                    WorkCodeDescription = book.WorkCode.WorkCodeDescription
        //                });
        //    return data.ToDataSourceResult(request);
        //}

        //private List<ExpenseVoucherDetailsVM> GetExpenseVoucherDetail(int bookingId, int voucerCode, List<BookingInvoiceDeductionVm> deductionVm)
        //{
        //    var booking = GetDataFMS<Booking>(b => b.BookingId == bookingId).FirstOrDefault();
        //    var bookingInvoice = GetDataFMS<BookingInvoice>(b => b.BookingId == bookingId);
        //    var invoicelist = bookingInvoice.Select(m => m.InvoiceId).ToList();
        //    var bookingInvoiceDetail = GetDataFMS<BookingInvoiceDetail>().Where(m => invoicelist.Contains((int)m.InvoiceId));
        //    var expenseDetailList = new List<ExpenseVoucherDetailsVM>();
        //    var workCodeList = bookingInvoiceDetail.Select(x => x.WorkCodeId).Distinct().ToList();
        //    var invoiceAmount = bookingInvoice.Select(x => x.InvoiceAmount).Sum();
        //    foreach (var workCode in workCodeList)
        //    {
        //        var workCodeDetails = GetDataFMS<WorkCode>(c => c.WorkId == workCode);
        //        var netAmount = deductionVm.Where(c => c.WorkId == workCode).Select(c => c.NetAmount).AsEnumerable().Sum();
        //        var cgst = deductionVm.Where(c => c.WorkId == workCode).Select(c => c.CGST).AsEnumerable().Sum();
        //        var sgst = deductionVm.Where(c => c.WorkId == workCode).Select(c => c.SGST).AsEnumerable().Sum();
        //        var igst = deductionVm.Where(c => c.WorkId == workCode).Select(c => c.IGST).AsEnumerable().Sum();
        //        var incomeTax = deductionVm.Where(c => c.WorkId == workCode).Select(c => c.IncomeTax).AsEnumerable().Sum();
        //        var lcess = deductionVm.Where(c => c.WorkId == workCode).Select(c => c.LabourCess).AsEnumerable().Sum();
        //        var Ocess = deductionVm.Where(c => c.WorkId == workCode).Select(c => c.OtherCess).AsEnumerable().Sum();
        //        var expenseDetailListtemp = (from bid in bookingInvoiceDetail
        //                                     join bi in bookingInvoice on bid.InvoiceId equals bi.InvoiceId
        //                                     where bid.WorkCodeId == workCode
        //                                     select new ExpenseVoucherDetailsVM
        //                                     {
        //                                         AccountHeadCode = workCodeDetails.Select(x => x.LedgerId).FirstOrDefault(),
        //                                         Amount = netAmount,
        //                                         PayableAmount = netAmount - (cgst +
        //                                                                        sgst +
        //                                                                        igst +
        //                                                                        incomeTax +
        //                                                                        lcess +
        //                                                                        Ocess),
        //                                         CGST = cgst,
        //                                         SGST = sgst,
        //                                         SGSTPercentage = 0,
        //                                         IGST = igst,
        //                                         IGSTPercentage = 0,
        //                                         ITSection = 0,
        //                                         TDS = incomeTax,
        //                                         TDSPercentage = 0,
        //                                         IsActive = true,
        //                                         WorkCodeId = workCode
        //                                     }).FirstOrDefault();
        //        expenseDetailList.Add(expenseDetailListtemp);
        //    }
        //    return expenseDetailList;
        //}
        //public int MergeExpenseVoucher(ExpenseVoucherDeductionVM model, int UserId, int? RoleId)
        //{
        //    var flag = ReturnType.None;
        //    ExpenseVoucherVM expense = new ExpenseVoucherVM();
        //    expense.ExpenseVoucherMasterVM = new ExpenseVoucherMasterVM();
        //    var booking = GetDataFMS<Booking>(b => b.BookingId == model.BookingId).FirstOrDefault();
        //    expense.ExpenseVoucherMasterVM.VoucherDate = model.VoucherDate;
        //    expense.ExpenseVoucherMasterVM.DepartmentId = booking.DepartmentId;
        //    expense.ExpenseVoucherMasterVM.ContractorVendorCode = booking.VendorId;
        //    expense.ExpenseVoucherMasterVM.PartyId = booking.VendorId;
        //    expense.ExpenseVoucherMasterVM.Amount = model.GrossAmount;
        //    expense.ExpenseVoucherMasterVM.NetPayable = model.TotalBookingPayable;
        //    expense.ExpenseVoucherMasterVM.Description = "";
        //    expense.ExpenseVoucherMasterVM.IsActive = true;
        //    expense.ExpenseVoucherMasterVM.CreatedBy = UserId;
        //    expense.ExpenseVoucherMasterVM.ContractorVendorCode = booking.VendorId;
        //    expense.ExpenseVoucherMasterVM.CreatedOn = DateTime.Now;
        //    expense.ExpenseVoucherMasterVM.TypeEntry = EntryTypes.New;
        //    expense.ExpenseVoucherMasterVM.EntryType = EntryTypes.New;
        //    expense.ExpenseVoucherMasterVM.IsWorkCode = true;
        //    expense.ExpenseVoucherMasterVM.InvoiceNo = model.BookingId;
        //    expense.ExpenseVoucherMasterVM.ReferenceNumber = booking.BookingNo;
        //    expense.ExpenseVoucherMasterVM.Description = model.Narration;
        //    expense.ExpenseVoucherMasterVM.IsApproved = IsApprovedTypes.Approved;
        //    expense.ExpenseVoucherMasterVM.BookingId = model.BookingId;

        //    var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ExpenseVoucherCode);
        //    if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
        //    {
        //        expense.ExpenseVoucherMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
        //        documentNumberingScheme.DocCurrNo++;
        //        var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
        //        _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, UserId);
        //    }


        //    var expenseMaster = mapper.Map<ExpenseVoucherMaster>(expense.ExpenseVoucherMasterVM);

        //    if (expenseMaster != null)
        //    {
        //        //var VoucherDetail = new ExpenseVoucherDetailsVM
        //        //{
        //        //    VoucherCode = expenseMaster.VoucherCode,
        //        //    AccountHeadCode = 4769,
        //        //    Amount = model.GrossAmount,
        //        //    PayableAmount = model.TotalBookingPayable,
        //        //    SGST = model.standDeducList.Sum(x => x.SGST),
        //        //    SGSTPercentage = 0,
        //        //    CGST = model.standDeducList.Sum(x => x.CGST),
        //        //    CGSTPercentage = 0,
        //        //    IGST = model.standDeducList.Sum(x => x.IGST),
        //        //    IGSTPercentage = 0,
        //        //    ITSection = 0,
        //        //    TDS = model.standDeducList.Sum(x => x.IncomeTax),
        //        //    TDSPercentage = 0,
        //        //    IsActive = true
        //        //};
        //        var voucherDetails = GetExpenseVoucherDetail((int)model.BookingId, expenseMaster.VoucherCode, model.standDeducList);

        //        expense.ExpenseVoucherDetailsVM = new List<ExpenseVoucherDetailsVM>();
        //        expense.ExpenseVoucherDetailsVM = voucherDetails;
        //    }
        //    expenseMaster.ExpenseVoucherDetails = mapper.Map<List<ExpenseVoucherDetail>>(expense.ExpenseVoucherDetailsVM);
        //    //expense.InvoiceStandardDeduction = new List<BookingInvoiceDeductionVm>();
        //    //expense.InvoiceOtherDeduction = new List<BookingInvoiceOtherDeductionVM>();

        //    var StandardDeductionList = mapper.Map<List<BookingInvoiceDeduction>>(model.standDeducList);
        //    var OtherDeductionList = mapper.Map<List<BookingInvoiceOtherDeduction>>(model.otherDeducList);
        //    var remove = _fMSUnitOfWork.ExpenseVoucherRepository.RemoveInvoiceOtherDeduction(model.otherDeducList);
        //    _fMSUnitOfWork.ExpenseVoucherRepository.CreateExpenseVoucherByBookingId(expenseMaster, StandardDeductionList, OtherDeductionList, UserId, false, expense.ExpenseVoucherMasterVM.EntryType);
        //    var save = _fMSUnitOfWork.Save();
        //    flag = ReturnType.Success;
        //    return flag;
        //}

        //public int UpdateBookingExpenseVoucher(ExpenseVoucherDeductionVM model, int UserId, int? RoleId)
        //{
        //    //List<ExpenseVoucherDetailsVM> voucherDetails = null;
        //    var flag = ReturnType.None;
        //    var expenseMaster = GetDataFMS<ExpenseVoucherMaster>(ex => ex.VoucherCode == model.VoucherCode).FirstOrDefault();
        //    var expenseDetails = GetDataFMS<ExpenseVoucherDetail>(ex => ex.VoucherCode == model.VoucherCode).ToList();
        //    //expenseMaster.ExpenseVoucherDetails = GetDataFMS<ExpenseVoucherDetail>(ex => ex.VoucherCode == model.VoucherCode).ToList();
        //    if (expenseMaster != null)
        //    {
        //        expenseMaster.Description = model.Narration;
        //        expenseMaster.VoucherDate = model.VoucherDate;
        //        expenseMaster.Amount = model.GrossAmount;
        //        expenseMaster.NetPayable = model.TotalBookingPayable;

        //        //voucherDetails = GetExpenseVoucherDetail((int)model.BookingId, expenseMaster.VoucherCode, model.standDeducList);
        //        //expenseMaster.ExpenseVoucherDetails = mapper.Map<List<ExpenseVoucherDetail>>(voucherDetails);
        //    }
        //    var voucherDetails = GetExpenseVoucherDetail((int)model.BookingId, expenseMaster.VoucherCode, model.standDeducList);
        //    if (voucherDetails.Count() > 0)
        //    {
        //        foreach (var item in expenseMaster.ExpenseVoucherDetails)
        //        {
        //            var ExpDetailsWC = voucherDetails.Where(m => m.WorkCodeId == item.WorkCodeId).FirstOrDefault();
        //            item.Amount = ExpDetailsWC.Amount;
        //            item.PayableAmount = ExpDetailsWC.PayableAmount;
        //            item.SGST = ExpDetailsWC.SGST;
        //            item.SGSTPercentage = 0;
        //            item.CGST = ExpDetailsWC.CGST;
        //            item.CGSTPercentage = 0;
        //            item.IGST = ExpDetailsWC.IGST;
        //            item.IGSTPercentage = 0;
        //            item.ITSection = 0;
        //            item.TDS = ExpDetailsWC.TDS;
        //            item.TDSPercentage = 0;
        //        }
        //    }
        //    //foreach (var item in expenseMaster.ExpenseVoucherDetails)
        //    //{
        //    //    item.Amount = model.GrossAmount;
        //    //    item.PayableAmount = model.TotalBookingPayable;
        //    //    item.SGST = model.standDeducList.Sum(x => x.SGST);
        //    //    item.SGSTPercentage = 0;
        //    //    item.CGST = model.standDeducList.Sum(x => x.CGST);
        //    //    item.CGSTPercentage = 0;
        //    //    item.IGST = model.standDeducList.Sum(x => x.IGST);
        //    //    item.IGSTPercentage = 0;
        //    //    item.ITSection = 0;
        //    //    item.TDS = model.standDeducList.Sum(x => x.IncomeTax);
        //    //    item.TDSPercentage = 0;
        //    //}
        //    var StandardDeductionList = mapper.Map<List<BookingInvoiceDeduction>>(model.standDeducList);
        //    var OtherDeductionList = mapper.Map<List<BookingInvoiceOtherDeduction>>(model.otherDeducList);
        //    var remove = _fMSUnitOfWork.ExpenseVoucherRepository.RemoveInvoiceOtherDeduction(model.otherDeducList);
        //    //var removeExpenseDetails= _fMSUnitOfWork.ExpenseVoucherRepository.RemoveExpenseVoucherDetails(expenseDetails);
        //    _fMSUnitOfWork.ExpenseVoucherRepository.CreateExpenseVoucherByBookingId(expenseMaster, StandardDeductionList, OtherDeductionList, UserId, false, "");
        //    var save = _fMSUnitOfWork.Save();
        //    flag = ReturnType.Updated;
        //    return flag;
        //}

        //public List<BookingInvoiceOtherDeductionVM> GetInvoiceOtherDeductionDetails(int? invoiceId)
        //{
        //    try
        //    {
        //        var bookingInvoice = GetDataFMS<BookingInvoice>();
        //        var bookingOtherDeduction = GetDataFMS<BookingInvoiceOtherDeduction>();

        //        var data = (from book in bookingInvoice
        //                    join otherded in bookingOtherDeduction on book.InvoiceId equals otherded.InvoiceId into otherdedGroup
        //                    from otherdedQuery in otherdedGroup.DefaultIfEmpty()
        //                    where book.InvoiceId == invoiceId && book.IsActive == true
        //                    select new BookingInvoiceOtherDeductionVM
        //                    {
        //                        InvoiceOtherDeductionId = otherdedQuery.InvoiceOtherDeductionId,
        //                        InvoiceId = book.InvoiceId,
        //                        DeductionId = otherdedQuery.DeductionId,
        //                        DeductionAmount = otherdedQuery.DeductionAmount == null ? 0 : otherdedQuery.DeductionAmount,
        //                        Reason = otherdedQuery.Reason
        //                    }).ToList();
        //        return data;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public List<DropDownVM> GetWorkCircleDropDownList()
        {
            var workcircleList = GetDataFMS<DivisionMaster>();
            List<int?> DepartmentList = new List<int?>() { 93, 95, 96 };
            var departmentList = (from wcircle in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                                  where wcircle.IsActive == true
                                  select new DropDownVM
                                  {
                                      Id = (int)wcircle.DivisionId,
                                      Text = wcircle.DivisionName
                                  }).Distinct().ToList();
            return departmentList;
        }

        public List<ExpenseDeductionVM> GetExpenseDeductionList(int? expId)
        {
            try
            {
                //var expmst = GetDataFMS<ExpenseVoucherMaster>();
                //var ExpDeduction = GetDataFMS<ExpenseDeduction>();
                //var config = GetDataFMS<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>();

                //var data = (from exp in expmst
                //            join expded in ExpDeduction on exp.VoucherCode equals expded.ExpenseVoucherId into dedGroup
                //            from dedQuery in dedGroup.DefaultIfEmpty()
                //            where exp.VoucherCode == expId && exp.IsActive == true
                //            select new ExpenseDeductionVM
                //            {
                //                DeductionMasterId = dedQuery.DeductionMasterId,
                //                ExpenseVoucherId = exp.VoucherCode,
                //                DeductionId = dedQuery.DeductionId,
                //                DeductionAmount = dedQuery.DeductionAmount == null ? 0 : dedQuery.DeductionAmount,
                //                Reason = dedQuery.Reason,
                //                DeductionName = dedQuery.DeductionMasterId != null ? config.Where(m => m.ConfigurationId == dedQuery.DeductionMasterId).FirstOrDefault().ConfigText : null
                //            }).ToList();
                var data = (from exp in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>()
                            join wcd in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on exp.DeductionMasterId equals wcd.WorkId
                            where wcd.WorkType == "DEDUCTION" && exp.ExpenseVoucherId == expId
                            select new ExpenseDeductionVM
                            {
                                DeductionMasterId = exp.DeductionMasterId,
                                ExpenseVoucherId = exp.ExpenseVoucherId,
                                DeductionId = exp.DeductionId,
                                DeductionAmount = exp.DeductionAmount,
                                Reason = exp.Reason,
                                DeductionName = wcd.WorkCodeDescription
                            }).ToList();
                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<DropDownVM> GetSubDepartmentListByDept(int? departmentId)
        {
            //var workcircleList = GetDataFMS<WorkCircleMaster_PMS>();
            //var departmentList = (from wcircle in workcircleList
            //                      where wcircle.IsActive == true && wcircle.ProjectCategory == departmentId
            //                      select new DropDownVM
            //                      {
            //                          Id = wcircle.WorkCircleCode,
            //                          Text = wcircle.WorkCircle,
            //                      }).ToList();
            //return departmentList;
            //var workcircleList = GetDataFMS<WorkCircleMaster_PMS>();
            var divisionList = (from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                                where dvzn.IsActive == true
                                && (departmentId == null || dvzn.DepartmentId == departmentId)
                                select new DropDownVM
                                {
                                    Id = dvzn.DivisionId,
                                    Text = dvzn.DivisionName,
                                }).ToList();
            return divisionList;
        }

        public List<WorkCodeVM> GetWorCodeDropDownBySubDept(int? workCircleId)
        {
            try
            {
                var workCodeDataVM = new List<WorkCodeVM>();
                var workCodeLst = GetDataFMS<PrimaryBudgetAllocationDetail>();
                //var FY = GetDataFMS<FinancialYear>(m => m.FYStartDate.Year <= DateTime.Now.Year && m.FYEndDate.Year >= DateTime.Now.Year && m.IsActive == true).FirstOrDefault();
                var FY = GetDataFMS<FinancialYear>(m => m.IsCurrentFinancialYear == true && m.IsActive == true).FirstOrDefault();
                var priBudget = GetDataFMS<PrimaryBudget>(m => m.FinancialYearId == FY.Id).FirstOrDefault();
                workCodeDataVM = (from work in workCodeLst
                                  where work.IsActive == true
                                  //&& work.WorkCircleId == workCircleId 
                                  && work.BudgetAmount > 0
                                  && work.PrimaryBudgetId == priBudget.Id
                                  select new WorkCodeVM
                                  {
                                      WorkId = (int)work.WorkCodeId,
                                      WorkCodeId = work.WorkCode.WorkCodeId,
                                      WorkCodeDescription = work.WorkCode.WorkCodeDescription,
                                      WorkCodeBudget = work.BudgetAmount,
                                      WorkAccountCode = work.WorkCode.WorkAccountCode,
                                      LedgerId = work.WorkCode.LedgerId,
                                      WorkDepartmentId = work.WorkCode.WorkDepartmentId
                                  }).ToList();
                return workCodeDataVM;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public WorkCodeVM GetWorkCodeBudgetBalance(int? workcodeId)
        {
            //var vwWorkCodeLst = GetDataFMS<viewWorkCodeBudgetBalance>();
            //var workCodeLst = GetDataFMS<PrimaryBudgetAllocationDetail>();
            //var FY = GetDataFMS<FinancialYear>(m => m.FYStartDate.Year <= DateTime.Now.Year && m.FYEndDate.Year >= DateTime.Now.Year && m.IsActive == true).FirstOrDefault();
            //var priBudget = GetDataFMS<PrimaryBudget>(m => m.FinancialYearId == FY.Id).FirstOrDefault();

            //var workCodeDataVM = (from work in vwWorkCodeLst
            //                      where work.WorkCodeId == workcodeId && work.BudgetAmount > 0 && work.FinancialYearId == FY.Id
            //                      select new WorkCodeVM
            //                      {
            //                          WorkId = work.WorkCodeId,
            //                          WorkCodeId = work.WorkCode,
            //                          WorkCodeDescription = work.WorkCodeDescription,
            //                          WorkCodeBudget = work.BudgetAmount,
            //                          ExpenseAmount = work.WorkCodeActualBudgetbalance
            //                          //LedgerId = work.WorkCode.LedgerId,
            //                          //WorkDepartmentId = work.WorkCode.WorkDepartmentId
            //                      }).FirstOrDefault();

            //return workCodeDataVM;


            var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);

            var workCodeDataVM = (from work in _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>()
                                  let wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x=>x.WorkId==work.WorkCodeId)
                                  where work.WorkCodeId == workcodeId && work.RevisedBudget > 0 && work.FinancialYearId == FY.Id
                                  select new WorkCodeVM
                                  {
                                      WorkId = work.WorkCodeId,
                                      WorkCodeId = work.WorkCode,
                                      WorkCodeDescription = work.WorkCodeDescription,
                                      WorkCodeBudget = work.RevisedBudget,
                                      ExpenseAmount = work.EstimatedBudgetBalance,
                                      WorkCodeBudgetBalance = work.EstimatedBudgetBalance,
                                      DepartmentId = work.DepartmentId,
                                      WorkDepartmentId = work.DivisionId,
                                      LedgerId = wc.LedgerId,
                                      ApprovedBudget = work.ProposedBudget,
                                      RevisedBudget = work.RevisedBudget,
                                      BudgetBalance = work.BudgetBalance,
                                      BudgetExpense = work.BudgetExpense,
                                      EstimatedBalance = work.EstimatedBudgetBalance,
                                      EstimatedExpense = work.EstimatedBudgetExpense
                                  }).FirstOrDefault();

            return workCodeDataVM;
        }

        public ExpenseVoucherVM ViewExpenseVoucher(int? voucherCode)
        {
            throw new NotImplementedException();
        }

        public DataSourceResult GetDropDownDivisionListAsDataSource(DataSourceRequest request, DropDownVM ddvm)
        {
            //var list = (from dpt in _fMSUnitOfWork.DbEntityContext.Set<WorkCircleMaster_PMS>()
            //            where (ddvm.RefId == 0 || dpt.ProjectCategory == ddvm.RefId) && (ddvm.Id == 0 || dpt.WorkCircleCode == ddvm.Id)
            //            select new DropDownVM
            //            {
            //                Id = dpt.WorkCircleCode,
            //                Text = dpt.WorkCircle,
            //                TypeId = dpt.ProjectCategory != null ? dpt.ProjectCategory.Value : 0,
            //                RefId = dpt.PIMSDeptId != null ? dpt.PIMSDeptId.Value : 0
            //            });
            //return list?.ToDataSourceResult(request);

            var list = (from dpt in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                        where dpt.IsActive == true
                        && (ddvm.RefId == 0 || dpt.DepartmentId == ddvm.RefId)
                        && (ddvm.Id == 0 || dpt.DivisionId == ddvm.Id)
                        select new DropDownVM
                        {
                            Id = dpt.DivisionId,
                            Text = dpt.DivisionName,
                            TypeId = dpt.DepartmentId != null ? dpt.DepartmentId.Value : 0,
                            RefId = dpt.PIMSDeptId != null ? dpt.PIMSDeptId.Value : 0
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownDepartmentListAsDataSource(DataSourceRequest request, DropDownVM ddvm)
        {
            var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                        where dept.IsActive == true
                        select new DropDownVM
                        {
                            Id = dept.DepartmentId,
                            Text = dept.DepartmentName,
                            RefId = dept.PIMS_DepartmentId != null ? dept.PIMS_DepartmentId.Value : 0,
                            IsDivisionExist = dept.IsWorkCircle == true ? true : false
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownPartyMasterListAsDataSource(DataSourceRequest request, DropDownVM ddvm)
        {
            var _PartyList = (from party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                              where party.IsActive == true
                              && (party.PartyTypeId == FMSConstant.PARTY_TYPE_CONTRACTOR || party.PartyTypeId == FMSConstant.PARTY_TYPE_VENDOR || party.PartyTypeId == FMSConstant.PARTY_TYPE_EMPLOYEE)
                              && (ddvm.RefId == 0 || party.PartyId == ddvm.RefId)
                              select new DropDownVM
                              {
                                  Value = party.PartyCode,
                                  Id = party.PartyId,
                                  Text = party.PartyName + "-[" + party.PartyCode + "]",
                              });
            return _PartyList?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownWorkCodeListAsDataSource(DataSourceRequest request, DropDownVM ddvm)
        {
            var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(m => m.IsCurrentFinancialYear == true && m.IsActive == true).FirstOrDefault();
            var _Budget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().Where(m => m.FinancialYearId == FY.Id).FirstOrDefault();
            var list = (from wc in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>()
                            //from bb in _fMSUnitOfWork.DbEntityContext.Set<ViewDivisionalWorkCodeBudgetBalance>().Where(w=>w.WorkCodeId==wc.WorkCodeId).DefaultIfEmpty()
                        from bb in _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().Where(w => w.WorkCodeId == wc.WorkCodeId).DefaultIfEmpty()
                        where wc.IsActive == true && wc.BudgetAmount > 0 && wc.PrimaryBudgetId == _Budget.Id
                        && (ddvm.RefId == 0 || wc.DepartmentId == ddvm.RefId)
                        && (ddvm.TypeId == 0 || wc.WorkCircleId == ddvm.TypeId)
                        && (ddvm.WorkCodeId == 0 || wc.WorkCodeId == ddvm.WorkCodeId)
                        select new WorkCodeVM
                        {
                            WorkId = wc.WorkCode.WorkId, //(int)wc.WorkCodeId,
                            WorkCodeId = wc.WorkCode.WorkCodeId,
                            WorkCodeDescription = wc.WorkCode.WorkCodeDescription,
                            WorkCodeBudget = wc.BudgetAmount,
                            WorkCodeBudgetBalance = bb != null ? bb.EstimatedBudgetBalance : wc.BudgetAmount,
                            WorkAccountCode = wc.WorkCode.WorkAccountCode,
                            LedgerId = wc.WorkCode.LedgerId,
                            DepartmentId = wc.DepartmentId,
                            WorkDepartmentId = wc.WorkCode.WorkDepartmentId,
                            WorkCodeTypeId = wc.WorkCode.COALedgerDetail == null ? 0 : wc.WorkCode.COALedgerDetail.AccountCategoryId
                        });
            return list?.ToDataSourceResult(request);

            //var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(m => m.FYStartDate.Year <= DateTime.Now.Year && m.FYEndDate.Year >= DateTime.Now.Year && m.IsActive == true).FirstOrDefault();
            //var _Budget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().Where(m => m.FinancialYearId == FY.Id).FirstOrDefault();
            //var divisionId = ddvm.Id != 1 ? 0 : 1;
            //var list = (from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
            //            where wc.IsActive == true
            //            && (ddvm.RefId == 0 || wc.DepartmentId == ddvm.RefId)
            //            && (ddvm.TypeId == 0 || wc.WorkDepartmentId == divisionId)
            //            select new WorkCodeVM
            //            {
            //                WorkId = wc.WorkId,
            //                WorkCodeId = wc.WorkCodeId,
            //                WorkCodeDescription = wc.WorkCodeDescription,
            //                WorkCodeBudget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>().FirstOrDefault(b=>b.PrimaryBudgetId==_Budget.Id && b.WorkCodeId == wc.WorkId && wc.IsActive == true).BudgetAmount,
            //                WorkAccountCode = wc.WorkAccountCode,
            //                LedgerId = wc.LedgerId,
            //                WorkDepartmentId = wc.WorkDepartmentId,
            //                DepartmentId = wc.DepartmentId,
            //                WorkCodeTypeId = wc.WorkCodeTypeId
            //            });
            //return list?.ToDataSourceResult(request);
        }

        //public ChequePrintViewModel SavePrintedRTGSChequeStatus(ChequePrintViewModel model)
        //{
        //    var cheque = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(c => c.ID == model.ID);
        //    if (cheque != null)
        //    {
        //        cheque.IsChequePrinted = cheque.IsChequePrinted == true ? false : true;
        //        //cheque.ChequeContent = model.ChequeContent;
        //        //cheque.ChequePrintDate = DateTime.Now;
        //        //cheque.Remarks = model.Remarks;
        //        _fMSUnitOfWork.Save();
        //        model.IsChequePrinted = true;
        //    }

        //    var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().FirstOrDefault(c => c.VoucherCode == model.ID);
        //    if(_rtgs != null)
        //    {
        //        _rtgs.IsChequePrinted = cheque.IsChequePrinted == true ? false : true;
        //        //_rtgs.ChequePrintDate = model.ChequePrintDate;
        //        _fMSUnitOfWork.Save();
        //    }

        //    return model;
        //}

        public DataSourceResult GetProjectInfoDetailAsDataSource(DataSourceRequest request, ProjectInfoViewModel model)
        {
            //var list = mapper.Map<List<ProjectInfo>>(_fMSUnitOfWork.ProjectRepository.GetAll(x => x.WorkCodeId == model.WorkCodeId).OrderBy(x => x.pro_Name));
            //return list?.ToDataSourceResult(request);

            var list = (from pro in _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>()
                        where (model.WorkCodeId == null || pro.WorkCodeId == model.WorkCodeId)
                        select new ProjectInfoViewModel
                        {
                            ProjectId = pro.ProjectId,
                            ProjectName = pro.ProjectName,
                            ProjectDescription = pro.Description,
                            ProjectJobCode = pro.JobNo,
                            StartDate = pro.StartDate,
                            EndDate = pro.EndDate,
                            EstimatedCost = pro.EstimatedCost,
                            ContractorCode = pro.PartyId,
                            ProjectTypeId = pro.ProjectTypeId,
                            DepartmentId = pro.DepartmentId,
                            DivisionId = pro.DivisionId,
                            WorkCodeId = pro.WorkCodeId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDeductionDetailAsDataSource(DataSourceRequest request, DeductionViewModel model)
        {
            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        where config.WorkType.ToUpper() == "DEDUCTION"
                        && (model.DepartmentId == null || config.DepartmentId == model.DepartmentId)
                        select new DeductionViewModel
                        {
                            Id = config.WorkId,
                            DeductionId = config.WorkId, //config.WorkCodeTypeId,
                            DeductionMasterId = config.WorkId, //config.WorkCodeTypeId,
                            DeductionType = config.WorkType,
                            DeductionName = config.WorkCodeDescription,
                            AccountLedgerCode = config.WorkAccountCode,
                            WorkCode = config.WorkCodeId,
                            WorkCodeId = config.WorkId,
                            DivisionId = config.WorkDepartmentId
                        }).ToList();
            return list?.ToDataSourceResult(request);

            //var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<Configuration>()
            //            where config.ConfigType == "OtherDeduction"
            //            select new DeductionViewModel
            //            {
            //                Id = config.ConfigurationId,
            //                DeductionId = config.ConfigurationId,
            //                DeductionName = config.ConfigText,
            //                DeductionType = config.ConfigType
            //            });
            //return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAccountCodeDetailAsDataSource(DataSourceRequest request, AccountCodeViewModel model)
        {
            var data = new List<AccountCodeViewModel>();
            if (model.WorkCodeId != null)
            {
                // return mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll(x => x.IsActive == true).OrderBy(x => x.DepartmentName));
                data = mapper.Map<List<AccountCodeViewModel>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAccountCodeByWorkCode(model.WorkCodeId));
            }
            else
            {

                object[] parameters = { FMSConstant.ACCOUNT_CATEGORY_EXPENSE };
                string spQuery = "[FMS].[usp_GetPaymentAccountHead] {0}"; // Work Code
                var resultSP = _fMSUnitOfWork.usp_GetPaymentAccountHead_ResultRepository.ExecuteQuery(spQuery, parameters).ToList();
                data = (from sp in resultSP
                        select new AccountCodeViewModel()
                        {
                            LedgerId = sp.LedgerId,
                            LedgerName = sp.LedgerName,
                            AccountLedgerCode = sp.AccountLedegerCode,
                            AccountHead = sp.AccountHead,
                            PrimaryAccount = sp.PrimaryAccount,
                            IntermediateAccount = sp.InterMediateAccount
                        }).Distinct().ToList();
            }
            return data?.ToDataSourceResult(request);
        }

        public DataSourceResult GetTaxDeductionCodeAsDataSource(DataSourceRequest request, AccountCodeViewModel model)
        {
            var list = (from tds in _fMSUnitOfWork.DbEntityContext.Set<TDSCategoryA>()
                        where tds.IsActive == true
                        select new AccountCodeViewModel
                        {
                            Id = tds.Id,
                            SectionId = tds.Id,
                            SectionCode = tds.SectionName,
                            SectionName = tds.SectionName,
                            NatureOfPayment = tds.NatureOfPayment,
                            Description = tds.NatureOfPayment,
                            TDSRate = tds.TDSRate,
                            AccountLedgerCode = tds.SectionName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownExpenseVoucherAsDataSource(DataSourceRequest request, VoucherMasterViewModel model)
        {
            var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                        from q in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == p.SubDepartmentId).DefaultIfEmpty()
                        from r in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().Where(x => x.DepartmentId == p.DepartmentId).DefaultIfEmpty()
                        from w in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(c => c.VoucherCode == p.VoucherCode).DefaultIfEmpty()
                        from t in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(c => c.PartyId == p.ContractorVendorCode).DefaultIfEmpty()
                        where (model.FinancialYearCode == null || p.FYCode == model.FinancialYearCode)
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = p.VoucherCode,
                            VoucherNumber = p.VoucherNumber,
                            VoucherDate = p.VoucherDate,
                            DepartmentId = p.DepartmentId,
                            Department = r == null ? string.Empty : r.DepartmentName,
                            SubDepartmentId = p.SubDepartmentId,
                            DivisionId = p.SubDepartmentId,
                            DivisionName = q == null ? string.Empty : q.DivisionName,
                            ContractorVendorCode = p.ContractorVendorCode,
                            PartyId = p.PartyId,
                            PartyCode = t.PartyCode,
                            PartyName = t.PartyName,
                            LedgerId = p.LedgerId,
                            GrossAmount = p.Amount,
                            Amount = p.Amount,
                            NetPayable = p.NetPayable,
                            IsActive = p.IsActive,
                            ReferenceNumber = p.ReferenceNumber,
                            ReferenceVoucherCode = p.ReferenceVoucherCode,
                            TaxApplicableType = p.TaxApplicableType,
                            MiscellaneousDeposit = p.MiscellaneousDeposit,
                            TotalGST = p.TotalGST,
                            TotalDeduction = p.OtherDeductionTotal,
                            TDSTotal = p.TDSTotal,
                            OtherDeductionTotal = p.OtherDeductionTotal,
                            WorkCodeId = p.IsWorkCode != true ? null : w.WorkCode,
                            WorkCodeName = w == null ? string.Empty : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(c => c.WorkId == w.WorkCode).WorkCodeId,
                            FinancialYearCode = p.FYCode
                        });
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownExVoucherDetailAsDataSource(DataSourceRequest request, ExpenseVoucherDetailsVM model)
        {
            var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>()
                        where (model.ID == 0 || p.ID == model.ID)
                        select new ExpenseVoucherDetailsVM
                        {
                            ID = p.ID,
                            VoucherCode = p.VoucherCode,
                            ServiceCode = p.ServiceCode,
                            AccountHeadCode = p.AccountHeadCode,
                            Amount = p.Amount,
                            CGST = p.CGST,
                            SGST = p.SGST,
                            ITSection = p.ITSection,
                            TDS = p.TDS,
                            PayableAmount = p.PayableAmount,
                            Description = p.Description,
                            IsActive = p.IsActive,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn,
                            CGSTPercentage = p.CGSTPercentage,
                            SGSTPercentage = p.SGSTPercentage,
                            TDSPercentage = p.TDSPercentage,
                            IGST = p.IGST,
                            IGSTPercentage = p.IGSTPercentage,
                            WorkCodeId = p.WorkCodeId
                        });
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownPartyMasterAsDataSource(DataSourceRequest request, PartyMasterVM model)
        {
            var list = (from party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                        select new PartyMasterVM
                        {
                            PartyId = party.PartyId,
                            PartyName = party.PartyName,
                            LedgerName = party.LedgerName,
                            IsActive = party.IsActive,
                            PartyTypeId = party.PartyTypeId,
                            IFSCode = party.IFSCode,
                            PartyAcno = party.PartyAcno,
                            BankId = party.BankId,
                            BranchId = party.BranchId,
                            BankName = party.BankName,
                            BranchName = party.BranchName,
                            PanNo = party.PanNo,
                            TinTanNo = party.TinTanNo,
                            ServiceTaxNo = party.ServiceTaxNo,
                            PhoneNo = party.PhoneNo,
                            MobileNo = party.MobileNo,
                            EmailId = party.EmailId,
                            GSTNo = party.GSTNo,
                            LedgerId = party.LedgerId,
                            EntityTypeId = party.EntityTypeId,
                            PartyAddress = party.PartyAddress,
                            CorrespondenceAddress = party.CorrespondenceAddress,
                            AuthorizedSignatory = party.AuthorizedSignatory,
                            DateofBirth = party.DateofBirth,
                            Gender = party.Gender,
                            FatherName = party.FatherName,
                            MotherName = party.MotherName,
                            MaritalStatus = party.MaritalStatus,
                            AadhaarNumber = party.AadhaarNumber,
                            EmployeeId = party.EmployeeId,
                            CreatedBy = party.CreatedBy,
                            CreatedOn = party.CreatedOn,
                            ModifiedBy = party.ModifiedBy,
                            ModifiedOn = party.ModifiedOn,
                            OrganizationId = party.OrganizationId,
                            OccupationID = party.OccupationID,
                            CategoryID = party.CategoryID,
                            Religion = party.Religion,
                            FaxNumber = party.FaxNumber,
                            AnnualIncome = party.AnnualIncome,
                            YearlyTurnover = party.YearlyTurnover,
                            PartyCode = party.PartyCode
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownCOALedgerDetailAsDataSource(DataSourceRequest request, COALedgerDetailVM model)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where (model.LedgerId == 0 || ledger.LedgerId == model.LedgerId)
                        select new COALedgerDetailVM
                        {
                            LedgerId = ledger.LedgerId,
                            AccountTypeId = ledger.AccountTypeId,
                            LedgerName = ledger.LedgerName,
                            AccountLedegerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountHeadId = ledger.AccountHeadId,
                            PrimaryAccountId = ledger.PrimaryAccountId,
                            IntemediateAccountId = ledger.IntemediateAccountId,
                            DivisionalAccountId = ledger.DivisionalAccountId,
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownDepartmentDivisionAsDataSource(DataSourceRequest request, WorkCircleMasterVM model)
        {
            var list = (from dpt in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                        where (model.WorkCircleCode == 0 || dpt.DivisionId == model.WorkCircleCode)
                        select new WorkCircleMasterVM
                        {
                            WorkCircleCode = dpt.DivisionId,
                            WorkCircle = dpt.DivisionName,
                            ProjectCategory = dpt.DepartmentId,
                            ProjectType = dpt.DivisionId,
                            IsActive = dpt.IsActive,
                            PIMSDeptId = dpt.PIMSDeptId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPartyCodeDetailsAsDataSource(DataSourceRequest request, PartyMasterVM pmvm)
        {
            var id = pmvm.PartyId;

            var _PartyList = (from party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                              where party.IsActive == true
                              //&& (party.PartyTypeId == (int)PartyTypeIds.Contractor || party.PartyTypeId == (int)PartyTypeIds.Vendor || party.PartyTypeId == (int)PartyTypeIds.Employee)
                              && (id == 0 || party.PartyId == id)
                              && party.PartyCode != null
                              select new PartyMasterVM
                              {
                                  AadhaarNumber = party.AadhaarNumber,
                                  AnnualIncome = party.AnnualIncome,
                                  AuthorizedSignatory = party.AuthorizedSignatory,
                                  BankId = party.BankId,
                                  BankName = party.BankName,
                                  BranchId = party.BranchId,
                                  BranchName = party.BranchName,
                                  CorrespondenceAddress = party.CorrespondenceAddress,
                                  CreatedBy = party.CreatedBy,
                                  CreatedOn = party.CreatedOn,
                                  DateofBirth = party.DateofBirth,
                                  EmailId = party.EmailId,
                                  EmployeeId = party.EmployeeId,
                                  //EntityTypeId = (int)party.EntityTypeId,
                                  EntityTypeId = party.EntityTypeId,
                                  FatherName = party.FatherName,
                                  Gender = party.Gender,
                                  GSTNo = party.GSTNo,
                                  IFSCode = party.IFSCode,
                                  IsActive = party.IsActive,
                                  LedgerId = party.LedgerId,
                                  LedgerName = party.LedgerName,
                                  MaritalStatus = party.MaritalStatus,
                                  MobileNo = party.MobileNo,
                                  ModifiedBy = party.ModifiedBy,
                                  ModifiedOn = party.ModifiedOn,
                                  MotherName = party.MotherName,
                                  PanNo = party.PanNo,
                                  PartyAcno = party.PartyAcno,
                                  PartyAddress = party.PartyAddress,
                                  PartyCode = party.PartyCode,
                                  PartyId = party.PartyId,
                                  PartyName = party.PartyName,
                                  PartyTypeId = party.PartyTypeId,
                                  PartyWithCode = !string.IsNullOrEmpty(party.PartyCode) ? party.PartyName + " - [ " + party.PartyCode + " ]" : party.PartyName,
                                  PhoneNo = party.PhoneNo,
                                  Religion = party.Religion,
                                  ServiceTaxNo = party.ServiceTaxNo,
                                  TinTanNo = party.TinTanNo,
                                  YearlyTurnover = party.YearlyTurnover
                              });
            return _PartyList?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownProjectByIdAsDataSource(DataSourceRequest request, ProjectInfoViewModel model)
        {
            //var list = (from prtrn in _fMSUnitOfWork.DbEntityContext.Set<pro_Tran_Project>()
            //            join party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on prtrn.TranPro_con_ContractorId equals party.PartyId
            //            join pojct in _fMSUnitOfWork.DbEntityContext.Set<ProjectInfo>() on prtrn.TranPro_pro_ProjectId equals pojct.pro_ProjectId
            //            where party.IsActive == true //&& pojct.pro_IsActive == 1
            //            && (model.DepartmentId == null || model.DepartmentId == 0 || pojct.pro_Category == model.DepartmentId)
            //            && (model.DivisionId == null || model.DivisionId == 0 || pojct.CircleCodeUID == model.DivisionId)
            //            && (model.ProjectId == null || prtrn.TranPro_pro_ProjectId == model.ProjectId)
            //            select new ProjectInfoViewModel
            //            {
            //                ProjectId = prtrn.TranPro_pro_ProjectId,
            //                ProjectName = pojct.pro_Name,
            //                ContractBondNo = prtrn.TranPro_CBNumber,
            //                PartyId = prtrn.TranPro_con_ContractorId,
            //                ContractorCode = prtrn.TranPro_con_ContractorId,
            //            });

            var list = (from cb in _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>()
                        where cb.IsActive == true
                        && (model.DivisionId == null || cb.DivisionId == model.DivisionId)
                        && (model.ProjectId == null || cb.ProjectId == model.ProjectId)
                        select new ProjectInfoViewModel
                        {
                            Id = cb.Id,
                            ProjectId = cb.ProjectId,
                            ProjectJobCode = cb.PartyJobNo,
                            ProjectName = cb.WorkName,
                            ContractBondNo = cb.ContractBondNo,
                            BondNo = cb.ContractBondNo,
                            WorkCodeId = cb.WorkCodeId,
                            PartyId = cb.PartyId,
                            ContractorCode = cb.PartyId,
                            Description = cb.WorkName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDropDownAccountHeadAsDataSource(DataSourceRequest request, AccountCodeViewModel model)
        {
            //var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(m => m.FYStartDate.Year <= DateTime.Now.Year && m.FYEndDate.Year >= DateTime.Now.Year && m.IsActive == true).FirstOrDefault();
            var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(m => m.IsCurrentFinancialYear == true && m.IsActive == true).FirstOrDefault();
            var _Budget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().Where(m => m.FinancialYearId == FY.Id).FirstOrDefault();
            var data = (from budget in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>()
                        join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
                        where budget.PrimaryBudgetId == _Budget.Id && wcode.COALedgerDetail.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_EXPENSE //(int)AccountCategory.Expenses
                        && (model.DepartmentId == null || wcode.DepartmentId == model.DepartmentId)
                        && (model.DivisionId == null || wcode.WorkDepartmentId == model.DivisionId)
                        && (model.WorkCodeId == null || wcode.WorkId == model.WorkCodeId)
                        && (model.LedgerId == null || wcode.LedgerId == model.LedgerId)
                        select new AccountCodeViewModel
                        {
                            LedgerId = wcode.LedgerId,
                            LedgerName = wcode.COALedgerDetail.LedgerName
                        });
            return data.ToDataSourceResult(request);

            //var data = (from budget in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>()
            //            join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
            //            join ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on (int)wcode.LedgerId equals ledger.LedgerId
            //            where ledger.AccountCategoryId == (int)AccountCategory.Expenses
            //            && (model.DepartmentId == null || wcode.DepartmentId == model.DepartmentId)
            //            && (model.DivisionId == null || wcode.WorkDepartmentId == model.DivisionId)
            //            && (model.WorkCodeId == null || wcode.WorkId == model.WorkCodeId)
            //            && (model.LedgerId == null || ledger.LedgerId == model.LedgerId)
            //            select new
            //            {
            //                LedgerId = ledger.LedgerId,
            //                LedgerName = ledger.LedgerName
            //            }).Distinct().ToList()
            //               .Select(x => new AccountCodeViewModel()
            //               {
            //                   LedgerId = x.LedgerId,
            //                   LedgerName = x.LedgerName
            //               });
            //data.ToList();
            //return data.ToDataSourceResult(request);
        }

        public List<AccountCodeViewModel> GetDropDownAccountHeadAsList(AccountCodeViewModel model)
        {
            //var data = (from budget in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>()
            //            join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
            //            join ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on (int)wcode.LedgerId equals ledger.LedgerId
            //            where ledger.AccountCategoryId == (int)AccountCategory.Expenses
            //            && (model.DepartmentId == null || wcode.DepartmentId == model.DepartmentId)
            //            && (model.DivisionId == null || wcode.WorkDepartmentId == model.DivisionId)
            //            && (model.WorkCodeId == null || wcode.WorkId == model.WorkCodeId)
            //            && (model.LedgerId == null || ledger.LedgerId == model.LedgerId)
            //            select new
            //            {
            //                LedgerId = ledger.LedgerId,
            //                LedgerName = ledger.LedgerName
            //            }).Distinct().ToList()
            //               .Select(x => new AccountCodeViewModel()
            //               {
            //                   LedgerId = x.LedgerId,
            //                   LedgerName = x.LedgerName
            //               });
            //var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(m => m.FYStartDate.Year <= DateTime.Now.Year && m.FYEndDate.Year >= DateTime.Now.Year && m.IsActive == true).FirstOrDefault();
            var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(m => m.IsCurrentFinancialYear == true && m.IsActive == true).FirstOrDefault();
            var _Budget = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().Where(m => m.FinancialYearId == FY.Id).FirstOrDefault();
            var data = (from budget in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>()
                        join wcode in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on budget.WorkCodeId equals wcode.WorkId
                        where budget.PrimaryBudgetId == _Budget.Id && wcode.COALedgerDetail.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_EXPENSE //(int)AccountCategory.Expenses
                        && (model.DepartmentId == null || wcode.DepartmentId == model.DepartmentId)
                        && (model.DivisionId == null || wcode.WorkDepartmentId == model.DivisionId)
                        && (model.WorkCodeId == null || wcode.WorkId == model.WorkCodeId)
                        && (model.LedgerId == null || wcode.LedgerId == model.LedgerId)
                        select new AccountCodeViewModel
                        {
                            LedgerId = wcode.LedgerId,
                            LedgerName = wcode.COALedgerDetail.LedgerName
                        });
            return data.ToList();
        }

        public List<AccountCodeViewModel> GetDropDownIncomeTaxTypeAsList(AccountCodeViewModel model)
        {
            var list = (from tax in _fMSUnitOfWork.DbEntityContext.Set<TDSCategoryA>()
                        where model.IncomeTaxId == null || tax.Id == model.IncomeTaxId
                        select new AccountCodeViewModel
                        {
                            Id = tax.Id,
                            IncomeTaxId = tax.Id,
                            ITSectionName = tax.SectionName,
                            NatureOfPayment = tax.NatureOfPayment,
                            TDSRate = tax.TDSRate,
                            AccountLedgerCode = string.Empty
                        }).ToList();
            return list;
        }

        public List<AccountCodeViewModel> GetDropDownDeductionTypeAsList(AccountCodeViewModel model)
        {
            //var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>()
            //            where config.ConfigType == "OtherDeduction"
            //            && (model.DeductionType == null || config.Category == model.DeductionType)
            //            select new AccountCodeViewModel
            //            {
            //                Id = config.ConfigurationId,
            //                DeductionId = config.ConfigurationId,
            //                DeductionMasterId = config.ConfigurationId,
            //                DeductionType = config.Category,
            //                DeductionName = config.ConfigText,
            //                AccountLedgerCode = string.Empty
            //            }).ToList();
            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        where config.WorkType.ToUpper() == "DEDUCTION"
                        select new AccountCodeViewModel
                        {
                            Id = config.WorkId,
                            DeductionId = config.WorkId,
                            DeductionMasterId = config.WorkId,
                            DeductionType = config.WorkCodeDescription,
                            DeductionName = config.WorkCodeDescription,
                            AccountLedgerCode = string.Empty
                        }).ToList();
            return list;
        }

        public ExpenseVoucherViewModel SaveExpenseVoucher(ExpenseVoucherViewModel voucher)
        {
            if (voucher.ActionTypeId == 2)
            {
                voucher = UpdateExpenseVoucher(voucher);
            }
            else
            {
                var IsPayable = true;
                if(voucher.ExpenseVoucherMasterVM.IsWorkCode == true)
                {
                    var _fy = voucher.ExpenseVoucherMasterVM.FYCode;
                    var _divisionId = voucher.ExpenseVoucherMasterVM.SubDepartmentId;
                    var _invoiceNo = voucher.ExpenseVoucherMasterVM.InvoiceNo;
                    var _partyId = voucher.ExpenseVoucherMasterVM.PartyId;
                    var _ExV = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(x => x.FYCode == _fy && x.SubDepartmentId==_divisionId && x.PartyId == _partyId && x.InvoiceNo == _invoiceNo);
                    if(_ExV != null)
                    {
                        IsPayable = false;
                        voucher.Message = "This year Invoice no already exist for this party in division";
                        voucher.ReturnType = "FAILED";
                    }
                }
                if (IsPayable)
                {
                    #region Get Voucher Number By Module
                    if (voucher.ExpenseVoucherMasterVM.ApprovedBy == null)
                    {
                        //var _VoucherNomenclature = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ExpenseVoucherCode);
                        //if (_VoucherNomenclature != null && !string.IsNullOrEmpty(_VoucherNomenclature.DocumentNumber))
                        //{
                        //    voucher.ExpenseVoucherMasterVM.VoucherNumber = _VoucherNomenclature.DocumentNumber;
                        //    _VoucherNomenclature.DocCurrNo++;
                        //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(_VoucherNomenclature);
                        //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, _LoginUser.UserID);
                        //}

                        var _NomenclatureInfo = _fmsSetupService.GetNamingConventionCodeByModuleName(ERPDocument.EXPENSE_VOUCHER);
                        if (_NomenclatureInfo != null && !string.IsNullOrEmpty(_NomenclatureInfo.DocumentNo))
                        {
                            voucher.ExpenseVoucherMasterVM.VoucherNumber = _NomenclatureInfo.DocumentNo;
                        }
                    }
                    #endregion

                    //ExpenseVoucherMaster
                    var _VoucherMaster = mapper.Map<ExpenseVoucherMaster>(voucher.ExpenseVoucherMasterVM);
                    _VoucherMaster.VoucherDate = DateTime.Now;
                    _VoucherMaster.CreatedBy = _LoginUser.UserID;
                    _VoucherMaster.CreatedOn = DateTime.Now;

                    //ExpenseVoucherDetail
                    var _TransactionList = new List<ExpenseVoucherDetail>();
                    var _Transaction = mapper.Map<ExpenseVoucherDetail>(voucher.ExpenseVoucherDetailVM);
                    _TransactionList.Add(_Transaction);
                    _Transaction.IsActive = true;
                    _Transaction.CreatedOn = DateTime.Now;
                    _Transaction.CreatedBy = _LoginUser.UserID;
                    _VoucherMaster.ExpenseVoucherDetails = _TransactionList;
                    //_VoucherMaster.ExpenseVoucherDetails = mapper.Map<List<ExpenseVoucherDetail>>(voucher.ExpenseVoucherDetailList);
                    //foreach (var evd in _VoucherMaster.ExpenseVoucherDetails)
                    //{
                    //    evd.IsActive = true;
                    //    evd.CreatedOn = DateTime.Now;
                    //    evd.CreatedBy = _LoginUser.UserID;
                    //}

                    //ExpenseVoucherWorkDetailsRelation
                    if (voucher.ExpenseVoucherWorkCodeList.Count > 0)
                    {
                        var wcrelation = new List<ExpenseVoucherWorkDetailsRelation>();
                        foreach (var wcdetail in voucher.ExpenseVoucherWorkCodeList)
                        {
                            var wcr = new ExpenseVoucherWorkDetailsRelation
                            {
                                WorkCode = voucher.ExpenseVoucherMasterVM.IsWorkCode == true ? wcdetail.WorkCode : FMSConstant.ADMIN_EXPENSE_BUDGET_ID,
                                Balance = voucher.ExpenseVoucherMasterVM.IsWorkCode == true ? wcdetail.Balance : wcdetail.ExpenseAmount,
                                AccountCode = voucher.ExpenseVoucherMasterVM.IsWorkCode == true ? wcdetail.AccountCode : FMSConstant.ADMIN_REFUND_ACCOUNT_ID,
                                ExpenseAmount = wcdetail.ExpenseAmount,
                                ProjectID = wcdetail.ProjectID,
                                IsActive = true,
                                CreatedOn = DateTime.Now,
                                CreatedBy = _LoginUser.UserID
                            };
                            wcrelation.Add(wcr);
                        }
                        _VoucherMaster.ExpenseVoucherWorkDetailsRelations = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(wcrelation);
                    }

                    //deduction
                    if (voucher.ExpenseVoucherDeductionList != null && voucher.ExpenseVoucherDeductionList.Count > 0)
                    {
                        _VoucherMaster.ExpenseDeductions = mapper.Map<List<ExpenseDeduction>>(voucher.ExpenseVoucherDeductionList);
                        foreach (var ed in _VoucherMaster.ExpenseDeductions)
                        {
                            ed.CreatedBy = _LoginUser.UserID;
                            ed.CreatedOn = DateTime.Now;
                        }
                    }
                    else
                    {
                        _VoucherMaster.ExpenseDeductions = null;
                    }

                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().Add(_VoucherMaster);
                    _fMSUnitOfWork.Save();

                    ////get new generated VoucherCode
                    int exvcode = _VoucherMaster.VoucherCode;

                    //ExpenseVoucherOrderDetail
                    if (voucher.ExpenseVoucherOrderDetailList != null && voucher.ExpenseVoucherOrderDetailList.Count > 0)
                    {
                        var orderList = new List<ExpenseVoucherOrderDetail>();

                        foreach (var party in voucher.ExpenseVoucherOrderDetailList)
                        {
                            var evod = new ExpenseVoucherOrderDetail
                            {
                                VoucherCode = exvcode,
                                OrderTypeId = party.OrderTypeId, //voucher.ExpenseVoucherMasterVM.ProjectOrderTypeId,
                                BondNo = party.BondNo,
                                Description = party.Description,
                                PartyId = party.PartyId,
                                PartyCode = party.PartyCode,
                                ProjectId = party.ProjectId,
                                PayAmount = party.PayAmount,
                                IsActive = true,
                                CreatedOn = DateTime.Now,
                                CreatedBy = _LoginUser.UserID,
                                PartyName = party.PartyName,
                                PartyAddress = party.PartyAddress,
                                MobileNo = party.MobileNo,
                                Email = party.Email,
                                PAN = party.PAN,
                                GSTNo = party.GSTNo,
                                BankName = party.BankName,
                                BranchAddress = party.BranchAddress,
                                IFSC = party.IFSC,
                                AccountNo = party.AccountNo,
                            };
                            orderList.Add(evod);
                        }
                        _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().AddRange(orderList);
                        _fMSUnitOfWork.Save();
                    }
                    if (voucher.ExpenseVoucherRefundDetailList != null && voucher.ExpenseVoucherRefundDetailList.Count > 0)
                    {
                        if (voucher.ExpenseVoucherRefundDetailList[0].RefundTypeId != null && voucher.ExpenseVoucherRefundDetailList[0].RefundTypeId > 0)
                        {
                            var _RefundList = new List<ExpenseVoucherRefundDetail>();
                            foreach (var rfnd in voucher.ExpenseVoucherRefundDetailList)
                            {
                                var _Refund = new ExpenseVoucherRefundDetail
                                {
                                    VoucherCode = _VoucherMaster.VoucherCode,
                                    RefundTypeId = rfnd.RefundTypeId,
                                    ReferenceId = rfnd.ReferenceId,
                                    ReferenceNo = rfnd.ReferenceNo,
                                    RefundAmount = rfnd.RefundAmount,
                                    Description = rfnd.Description,
                                    IsActive = true,
                                    CreatedBy = _LoginUser.UserID,
                                    CreatedOn = DateTime.Now,
                                    UDF1 = rfnd.UDF1,
                                    UDF2 = rfnd.UDF2,
                                    UDF3 = rfnd.UDF3,
                                    UDF4 = rfnd.UDF4,
                                    UDF5 = rfnd.UDF5
                                };
                                _RefundList.Add(_Refund);
                            }
                            _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherRefundDetail>().AddRange(_RefundList);
                            _fMSUnitOfWork.DbEntityContext.SaveChanges();
                        }
                    }

                    //save ExpenseVoucherHistory for status update
                    var AOID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AORoleId"], CultureInfo.CurrentCulture);
                    var _VoucherHistory = new ExpenseVoucherHistory
                    {
                        VoucherCode = _VoucherMaster.VoucherCode,
                        RoleID = _LoginUser.RoleId,
                        VoucherType = _VoucherMaster.VoucherTypeId.ToString(),
                        Status = 2,
                        SendForApprovalTo = AOID,
                        IsLastApprover = false,
                        EntryType = "N",
                        //_VoucherHistory.Remark = _VoucherMaster.Remarks;
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now
                    };

                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherHistory>().Add(_VoucherHistory);
                    _fMSUnitOfWork.Save();


                    voucher.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(_VoucherMaster);
                    voucher.ExpenseVoucherDetailList = mapper.Map<List<ExpenseVoucherDetailsVM>>(_VoucherMaster.ExpenseVoucherDetails);
                    voucher.ExpenseVoucherWorkCodeList = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(_VoucherMaster.ExpenseVoucherWorkDetailsRelations);
                    voucher.ExpenseVoucherDeductionList = mapper.Map<List<ExpenseDeductionVM>>(_VoucherMaster.ExpenseDeductions);
                    voucher.ReturnType = "SUCCESS";
                    voucher.Message = "Waiting for Approval";
                }

            }
            return voucher;
        }

        private ExpenseVoucherViewModel UpdateExpenseVoucher(ExpenseVoucherViewModel voucher)
        {
            var _SessionProvider = new Common.Helpers.SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
            //update ExpenseVoucherMaster
            var _ExVMaster = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(v => v.VoucherCode == voucher.ExpenseVoucherMasterVM.VoucherCode);

            _ExVMaster.Amount = voucher.ExpenseVoucherMasterVM.Amount;
            _ExVMaster.NetPayable = voucher.ExpenseVoucherMasterVM.NetPayable;
            _ExVMaster.TDSTotal = voucher.ExpenseVoucherMasterVM.TDSTotal;
            _ExVMaster.OtherDeductionTotal = voucher.ExpenseVoucherMasterVM.OtherDeductionTotal;
            _ExVMaster.ReferenceNumber = voucher.ExpenseVoucherMasterVM.ReferenceNumber;
            _ExVMaster.ModifiedBy = _UserInfo.UserID;
            _ExVMaster.ModifiedOn = DateTime.Now;
            _fMSUnitOfWork.Save();

            //update ExpenseVoucherDetail
            {
                var _ExVDetail = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().Where(v => v.VoucherCode == voucher.ExpenseVoucherMasterVM.VoucherCode).ToList();
                if (_ExVDetail != null && _ExVDetail.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().RemoveRange(_ExVDetail);
                }

                var expenseDetail = mapper.Map<List<ExpenseVoucherDetail>>(voucher.ExpenseVoucherDetailList);
                foreach (var item in expenseDetail)
                {
                    item.VoucherCode = voucher.ExpenseVoucherMasterVM.VoucherCode;
                    item.ModifiedBy = _UserInfo.UserID;
                    item.ModifiedOn = DateTime.Now;
                }
                _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().AddRange(expenseDetail);
                _fMSUnitOfWork.Save();
            }


            //update ExpenseVoucherWorkDetailsRelation
            {
                var _ExVWCRelation = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(v => v.VoucherCode == voucher.ExpenseVoucherMasterVM.VoucherCode).ToList();
                if (_ExVWCRelation != null && _ExVWCRelation.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().RemoveRange(_ExVWCRelation);
                }

                if (voucher.ExpenseVoucherWorkCodeList.Count > 0)
                {
                    var wcrelation = new List<ExpenseVoucherWorkDetailsRelation>();
                    foreach (var wcdetail in voucher.ExpenseVoucherWorkCodeList)
                    {
                        var wcr = new ExpenseVoucherWorkDetailsRelation
                        {
                            VoucherCode = voucher.ExpenseVoucherMasterVM.VoucherCode,
                            WorkCode = wcdetail.WorkCode,
                            Balance = wcdetail.WorkCodeBudget,
                            AccountCode = wcdetail.AccountCode,
                            ExpenseAmount = wcdetail.ExpenseAmount,
                            ProjectID = wcdetail.ProjectID,
                            IsActive = true,
                            ModifiedOn = DateTime.Now,
                            ModifiedBy = _UserInfo.UserID
                        };
                        wcrelation.Add(wcr);
                    }
                    var exvWCR = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(wcrelation);

                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().AddRange(exvWCR);
                    //_fMSUnitOfWork.Save();
                }
                _fMSUnitOfWork.Save();
            }


            //update ExpenseDeduction
            {
                var _ExVDeduction = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(v => v.ExpenseVoucherId == voucher.ExpenseVoucherMasterVM.VoucherCode).ToList();
                if (_ExVDeduction != null && _ExVDeduction.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().RemoveRange(_ExVDeduction);
                }

                if (voucher.ExpenseVoucherDeductionList != null && voucher.ExpenseVoucherDeductionList.Count > 0)
                {
                    var exvDeductions = mapper.Map<List<ExpenseDeduction>>(voucher.ExpenseVoucherDeductionList);
                    foreach (var item in exvDeductions)
                    {
                        item.ExpenseVoucherId = voucher.ExpenseVoucherMasterVM.VoucherCode;
                        item.ModifiedBy = _UserInfo.UserID;
                        item.ModifiedOn = DateTime.Now;
                    }
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().AddRange(exvDeductions);
                    //_fMSUnitOfWork.Save();
                }
                _fMSUnitOfWork.Save();
            }

            //update ExpenseVoucherOrderDetail
            {
                var _ExVOrderDetail = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Where(v => v.VoucherCode == voucher.ExpenseVoucherMasterVM.VoucherCode).ToList();
                if (_ExVOrderDetail != null && _ExVOrderDetail.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().RemoveRange(_ExVOrderDetail);
                }

                if (voucher.ExpenseVoucherOrderDetailList.Count > 0)
                {
                    var _OrderDetail = mapper.Map<List<ExpenseVoucherOrderDetail>>(voucher.ExpenseVoucherOrderDetailList);
                    foreach (var party in _OrderDetail)
                    {
                        party.IsActive = true;
                        party.ModifiedOn = DateTime.Now;
                        party.ModifiedBy = _UserInfo.UserID;
                    }
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().AddRange(_OrderDetail);
                }
                _fMSUnitOfWork.Save();
            }

            //update ExpenseVoucherHistory if not exist
            {
                var _ExVOrderDetail = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherHistory>().Where(v => v.VoucherCode == voucher.ExpenseVoucherMasterVM.VoucherCode).ToList();
                if (_ExVOrderDetail == null || _ExVOrderDetail.Count == 0)
                {
                    var AOID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AORoleId"], CultureInfo.CurrentCulture);
                    var _VoucherHistory = new ExpenseVoucherHistory
                    {
                        VoucherCode = voucher.ExpenseVoucherMasterVM.VoucherCode,
                        RoleID = _UserInfo.RoleId,
                        VoucherType = voucher.ExpenseVoucherMasterVM.VoucherTypeId.ToString(),
                        Status = 2,
                        SendForApprovalTo = AOID,
                        IsLastApprover = false,
                        EntryType = "N",
                        CreatedBy = _UserInfo.RoleId,
                        CreatedOn = DateTime.Now,
                        ModifiedBy = _UserInfo.RoleId,
                        ModifiedOn = DateTime.Now
                    };

                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherHistory>().Add(_VoucherHistory);
                    _fMSUnitOfWork.Save();
                }
            }


            voucher.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(_ExVMaster);
            voucher.ExpenseVoucherDetailList = mapper.Map<List<ExpenseVoucherDetailsVM>>(_ExVMaster.ExpenseVoucherDetails);
            voucher.ExpenseVoucherWorkCodeList = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(_ExVMaster.ExpenseVoucherWorkDetailsRelations);
            voucher.ExpenseVoucherDeductionList = mapper.Map<List<ExpenseDeductionVM>>(_ExVMaster.ExpenseDeductions);

            voucher.ReturnType = "SUCCESS";
            return voucher;
        }

        public ExpenseVoucherViewModel GetExpenseVoucherDataByVoucherCode(ExpenseVoucherViewModel voucher)
        {
            var expenseVoucherVM = new ExpenseVoucherViewModel();
            var expenseVoucher = new ExpenseVoucherMaster();
            var _SessionProvider = new Common.Helpers.SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;

            if (voucher.VoucherCode != 0)
                expenseVoucher = _fMSUnitOfWork.ExpenseVoucherRepository.GetByOptions(x => x.VoucherCode == voucher.VoucherCode && x.IsActive == true, "ExpenseVoucherDetails,ExpenseVoucherWorkDetailsRelations");
            else
                expenseVoucher = null;

            if (expenseVoucher != null)
            {
                //get ExpenseVoucherMaster
                expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseVoucher);
                if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
                {
                    expenseVoucherVM.ExpenseVoucherMasterVM.Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == expenseVoucher.DepartmentId).DepartmentName;
                    expenseVoucherVM.ExpenseVoucherMasterVM.SubDepartment = expenseVoucher.SubDepartmentId == null ? string.Empty : _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == expenseVoucher.SubDepartmentId).DivisionName;
                }

                //var data = _fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherDetailGetName(expenseVoucher.ExpenseVoucherDetails.ToList());
                //var ExpenseVoucherDetailDummy = mapper.Map<List<ExpenseVoucherDetailsVM>>(data);
                //expenseVoucherVM.ExpenseVoucherDetailsVM = mapper.Map<List<ExpenseVoucherDetailsVM>>(ExpenseVoucherDetailDummy);

                //get ExpenseVoucherDetails
                expenseVoucherVM.ExpenseVoucherDetailList = mapper.Map<List<ExpenseVoucherDetailsVM>>(expenseVoucher.ExpenseVoucherDetails.ToList());
                if (expenseVoucherVM.ExpenseVoucherDetailList != null && expenseVoucherVM.ExpenseVoucherDetailList.Count > 0)
                {
                    foreach (var detail in expenseVoucherVM.ExpenseVoucherDetailList)
                    {
                        detail.ITSectionName = _fMSUnitOfWork.DbEntityContext.Set<TDSCategoryA>().FirstOrDefault(t => t.Id == detail.ITSection).SectionName;
                        detail.LedgerName = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == detail.AccountHeadCode).LedgerName;
                        detail.AccountCode = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == detail.AccountHeadCode).AccountLedegerCode;
                    }
                }

                //expenseVoucherVM.PaymentAccountTransactionVM = mapper.Map<List<PaymentAccountTransactionVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAccountTransactionDetails(expenseVoucher.VoucherNumber).ToList());

                //get ExpenseVoucherWorkDetailsRelations
                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations.ToList() != null && expenseVoucher.ExpenseVoucherWorkDetailsRelations.Count > 0)
                {
                    expenseVoucherVM.ExpenseVoucherWorkCodeList = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseVoucher.ExpenseVoucherWorkDetailsRelations);
                }

                //get WorkCode List
                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations.Count != 0)
                {
                    var _WorkCodeList = new List<WorkCodeVM>();
                    foreach (var wcrelation in expenseVoucherVM.ExpenseVoucherWorkCodeList)
                    {
                        var _viewBudget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(v => v.WorkCodeId == wcrelation.WorkCode);

                        wcrelation.WorkCodeBudget = wcrelation.WorkCode != null ? (_viewBudget != null ? _viewBudget.RevisedBudget : wcrelation.Balance) : 0;
                        wcrelation.WorkCodeId = wcrelation.WorkCode != null ? _viewBudget.WorkCode : "";
                        wcrelation.WorkCodeDescription = wcrelation.WorkCode != null ? _viewBudget.WorkCodeDescription : "";
                    }
                }

                //get ExpenseDeduction
                var _ExVDeduction = _fMSUnitOfWork._context.Set<ExpenseDeduction>().Where(i => i.ExpenseVoucherId == expenseVoucher.VoucherCode).ToList();
                if (_ExVDeduction != null && _ExVDeduction.Count > 0)
                {
                    var data = (from exp in _fMSUnitOfWork._context.Set<ExpenseDeduction>() //.Where(i => i.ExpenseVoucherId == expenseVoucher.VoucherCode)
                                join wcd in _fMSUnitOfWork._context.Set<WorkCode>() on exp.DeductionMasterId equals wcd.WorkId
                                where exp.ExpenseVoucherId == expenseVoucher.VoucherCode
                                && wcd.WorkType.ToUpper() == "DEDUCTION"
                                select new ExpenseDeductionVM
                                {
                                    DeductionMasterId = exp.DeductionMasterId,
                                    ExpenseVoucherId = exp.ExpenseVoucherId,
                                    DeductionId = exp.DeductionId,
                                    DeductionAmount = exp.DeductionAmount,
                                    Reason = exp.Reason,
                                    DeductionName = wcd.WorkCodeDescription
                                }).ToList();
                    expenseVoucherVM.ExpenseVoucherDeductionList = data;
                }

                //get ExpenseVoucherOrderDetail
                var orderdetails = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Where(o => o.VoucherCode == expenseVoucher.VoucherCode).ToList();
                if (orderdetails != null && orderdetails.Count > 0)
                {
                    expenseVoucherVM.ExpenseVoucherOrderDetailList = mapper.Map<List<ExpenseVoucherOrderDetailVM>>(orderdetails);
                }


                //get ExpenseVoucherHistories
                if (expenseVoucher.ExpenseVoucherHistories != null && expenseVoucher.ExpenseVoucherHistories.Count > 0)
                {
                    expenseVoucherVM.ExpenseVoucherHistoryList = mapper.Map<List<ExpenseVoucherHistoryVM>>(expenseVoucher.ExpenseVoucherHistories);
                    var _History = expenseVoucherVM.ExpenseVoucherHistoryList.OrderByDescending(h => h.ID).FirstOrDefault();

                    expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved = _History.Status == FMSConstant.APPROVER_APPROVED ? FMSConstant.APPROVER_APPROVED : (_History.Status == FMSConstant.APPROVER_WAITING ? FMSConstant.APPROVER_WAITING : 0);
                }
            }

            return expenseVoucherVM;
        }

        public ExpenseVoucherViewModel SaveExpenseVoucherStatus(ExpenseVoucherViewModel voucher)
        {
            if (voucher.ExpenseVoucherMasterVM.VoucherCode > 0)
            {
                var vcode = voucher.ExpenseVoucherMasterVM.VoucherCode;
                var approverId = voucher.ExpenseVoucherMasterVM.ApprovedBy;
                var _EXPV = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(v => v.VoucherCode == vcode);

                if (_EXPV != null)
                {
                    var _SessionProvider = new SessionProvider();
                    var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
                    var _voucherTypeId = _EXPV.VoucherTypeId;

                    var _VoucherHistory = new ExpenseVoucherHistory
                    {
                        VoucherCode = _EXPV.VoucherCode,
                        RoleID = _UserInfo.RoleId,
                        VoucherType = "EX",
                        Status = voucher.ExpenseVoucherMasterVM.IsApproved,
                        SendForApprovalTo = null,
                        IsLastApprover = true,
                        EntryType = "N",
                        Remark = voucher.ExpenseVoucherMasterVM.Remarks,
                        CreatedBy = voucher.ExpenseVoucherMasterVM.ApprovedBy,
                        CreatedOn = DateTime.Now
                    };

                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherHistory>().Add(_VoucherHistory);

                    _EXPV.IsApproved = voucher.ExpenseVoucherMasterVM.IsApproved;
                    _EXPV.CentralAccountRegisterNo = voucher.ExpenseVoucherMasterVM.CentralAccountRegisterNo;
                    _EXPV.Remarks = voucher.ExpenseVoucherMasterVM.Remarks;
                    _EXPV.ApprovedBy = voucher.ExpenseVoucherMasterVM.ApprovedBy;
                    _EXPV.ModifiedBy = voucher.ExpenseVoucherMasterVM.ApprovedBy;
                    _EXPV.ModifiedOn = DateTime.Now;

                    _fMSUnitOfWork.ExpenseVoucherRepository.CreateExpenseVoucherTransaction(_EXPV);

                    _fMSUnitOfWork.Save();

                    voucher.ReturnType = "SUCCESS";
                }
            }
            return voucher;
        }

        public DataSourceResult ReadExpenseVoucherDetailsAsDataSource(DataSourceRequest request, VoucherMasterViewModel expenceVoucher)
        {
            var data = (from p in _fMSUnitOfWork._context.Set<ExpenseVoucherMaster>()
                        from payment in _fMSUnitOfWork._context.Set<PaymentVoucherVendorDetail>().Where(a => a.ExpenseVoucherCode == p.VoucherCode).DefaultIfEmpty()
                        from pyMst in _fMSUnitOfWork._context.Set<PaymentVoucherVendorMaster>().Where(a => a.VoucherCode == payment.VoucherCode).DefaultIfEmpty()
                        from dept in _fMSUnitOfWork._context.Set<DepartmentMaster>().Where(b => b.DepartmentId == p.DepartmentId).DefaultIfEmpty()
                        from party in _fMSUnitOfWork._context.Set<PartyMaster>().Where(c => c.PartyId == p.ContractorVendorCode).DefaultIfEmpty()
                        let history = _fMSUnitOfWork._context.Set<ExpenseVoucherHistory>().Where(h => h.VoucherCode == p.VoucherCode).OrderByDescending(od => od.ID).FirstOrDefault()
                        let aprover = _fMSUnitOfWork._context.Set<VUApplicationUserDetail>().Where(vu=>vu.UserRefId==p.ApprovedBy).FirstOrDefault()
                        where (string.IsNullOrEmpty(expenceVoucher.VoucherNumber) || p.VoucherNumber == expenceVoucher.VoucherNumber)
                        && (expenceVoucher.VoucherDate == null || p.VoucherDate == expenceVoucher.VoucherDate)
                        && (expenceVoucher.ContractorVendorCode == null || p.ContractorVendorCode == expenceVoucher.ContractorVendorCode)
                        && (expenceVoucher.FinancialYearCode == null || p.FYCode == expenceVoucher.FinancialYearCode)
                        && (expenceVoucher.SubDepartmentId == null || p.SubDepartmentId == expenceVoucher.SubDepartmentId)
                        select new VoucherMasterViewModel
                        {
                            VoucherCode = p.VoucherCode,
                            //IsChildCreated = p.ReferenceVoucherCode,
                            VoucherNumber = p.VoucherNumber,
                            ExVoucherCode = p.VoucherCode,
                            ExVoucherNumber = p.VoucherNumber,
                            VoucherDate = p.VoucherDate,
                            DepartmentId = p.DepartmentId,
                            SubDepartmentId = p.SubDepartmentId,
                            DivisionCode = p.SubDepartmentId,
                            DivisionName = p.SubDepartmentId != null ? (_fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(w => w.DivisionId == p.SubDepartmentId).DivisionName) : string.Empty,
                            InvoiceNo = p.InvoiceNo,
                            InvoiceDate = p.InvoiceDate,
                            ContractorVendorCode = p.ContractorVendorCode,
                            PaymentTerm = p.PaymentTerm,
                            InvoicePDFPath = p.InvoicePDFPath,
                            GrossAmount = p.GrossAmount,
                            Amount = p.Amount,
                            TaxableAmount = p.Amount,
                            NetPayable = p.NetPayable,
                            Description = p.Description,
                            IsActive = p.IsActive,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn,
                            IsApproved = p.IsApproved,
                            ApprovedBy = p.ApprovedBy,
                            Remarks = p.Remarks,
                            ReferenceNumber = p.ReferenceNumber,
                            ReferenceVoucherCode = p.ReferenceVoucherCode,
                            PartyId = p.PartyId,
                            LedgerId = p.LedgerId,
                            EntryType = string.Empty,// p.EntryType,
                            Security = p.Security,
                            MiscellaneousDeposit = p.MiscellaneousDeposit,
                            LabourCess = p.LabourCess,
                            OtherDeductionOrRecoveryAmount = p.OtherDeductionOrRecoveryAmount,
                            CGSTOutput = p.CGSTOutput,
                            SGSTOutput = p.SGSTOutput,
                            IGSTOutput = p.IGSTOutput,
                            ExVoucherStatusId = p.IsApproved,
                            ExVoucherApproverId = p.ApprovedBy,
                            VoucherTypeId = p.VoucherTypeId,
                            ProjectOrderTypeId = p.ProjectOrderTypeId,
                            ContractorVendorName = party.PartyName,//.ContractorVendorName,
                            Department = dept.DepartmentName,

                            IsPayment = payment == null ? false : true,
                            IsPaid = payment != null ? ((payment.PayStatus == 1 ? "Paid" : "Partially Paid")) : string.Empty,
                            //ExVoucherStatus = p.IsApproved == 1 ? "Approved" : (history != null ? ((history.Status == IsApprovedTypes.Rejected) ? "Rejected" : (history.Status == IsApprovedTypes.Approved) ? "Approved" : "Send For Approval") : p.Remarks),
                            ExVoucherStatus = p.IsApproved == 1 ? "Approved" : (p.IsApproved == 2 ? "Waiting For Approval" : "Cancelled/Rejected" ),
                            PyVoucherCode = pyMst.VoucherCode,
                            PyVoucherNumber = pyMst.VoucherNumber,
                            PyVoucherDate = pyMst.VoucherDate,
                            PyVoucherStatus = pyMst == null ? "Not Paid" : (pyMst.LockID != null ? "Paid" : "Not Paid"),

                            //RoleAllowForApprove = 1,//checkIsallow(p.VoucherCode,roleId),
                            IsLastApprover = history.IsLastApprover,
                            AllStatusHistory = (payment != null ? (payment.PayStatus == 1 ? "Paid" : "Partially Paid") : (history != null ? (history.Status == FMSConstant.APPROVER_APPROVED ? ("Approved by " + aprover.UserName) : (history.Status == FMSConstant.APPROVER_WAITING ? ("Sent for Approval " + aprover.UserName) : (history.Status == FMSConstant.APPROVER_REJECTED ? ("Rejected by " + aprover.UserName) : ("Waiting for Action")))) : ("Not Paid")))
                        }).GroupBy(g => new { g.VoucherCode, g.VoucherNumber }).Select(s => s.FirstOrDefault());
            return data.ToDataSourceResult(request);

            //var data1 = (from p in _fMSUnitOfWork.DbEntityContext.Set<VoucherViewDetail>()
            //            where (string.IsNullOrEmpty(expenceVoucher.VoucherNumber) || p.ExVoucherNumber == expenceVoucher.VoucherNumber)
            //            && (expenceVoucher.VoucherDate == null || p.ExVoucherDate == expenceVoucher.VoucherDate)
            //            && (expenceVoucher.ContractorVendorCode == null || p.ContractorVendorCode == expenceVoucher.ContractorVendorCode)
            //            && (expenceVoucher.SubDepartmentId == null || p.SubDepartmentId == expenceVoucher.SubDepartmentId)
            //            select new VoucherMasterViewModel
            //            {
            //                VoucherCode = p.ExVoucherCode,
            //                ExVoucherCode = p.ExVoucherCode,
            //                VoucherNumber = p.ExVoucherNumber,
            //                ExVoucherNumber = p.ExVoucherNumber,
            //                PyVoucherCode = p.PyVoucherCode,
            //                PyVoucherNumber = p.PyVoucherNumber,
            //                ReferenceVoucherCode = p.ExReferenceVoucherCode,
            //                VoucherDate = p.ExVoucherDate,
            //                ExVoucherDate = p.ExVoucherDate,
            //                DepartmentId = p.DepartmentId,
            //                SubDepartmentId = p.SubDepartmentId,
            //                DivisionCode = p.SubDepartmentId,
            //                Department = p.DepartmentName,
            //                DivisionName = p.DivisionName,
            //                InvoiceNo = p.InvoiceNo,
            //                InvoiceDate = p.InvoiceDate,
            //                ContractorVendorCode = p.ContractorVendorCode,
            //                PaymentTerm = p.PaymentTerm,
            //                InvoicePDFPath = p.InvoicePDFPath,
            //                Amount = p.GrossAmount,
            //                GrossAmount = p.GrossAmount,
            //                NetPayable = p.NetPayable,
            //                TaxableAmount = p.TaxableAmount,
            //                CGSTAmount = p.CGSTAmount,
            //                SGSTAmount = p.SGSTAmount,
            //                IGSTAmount = p.IGSTAmount,
            //                TDSAmount = p.TDSAmount,
            //                OtherDeductionTotal = p.OtherDeductionAmount,
            //                Description = p.Description,
            //                IsActive = p.IsActive,
            //                CreatedBy = p.CreatedBy,
            //                CreatedOn = p.CreatedOn,
            //                ModifiedBy = p.ModifiedBy,
            //                ModifiedOn = p.ModifiedOn,
            //                IsApproved = p.IsApproved,
            //                ApprovalStatusId = p.IsApproved,
            //                ApprovedBy = p.ApprovedBy,
            //                Remarks = p.Remarks,
            //                ReferenceNumber = p.ReferenceNumber,
            //                ContractorVendorName = p.PartyName,
            //                PartyId = p.PartyId,
            //                LedgerId = p.LedgerId,
            //                ExVoucherStatusId = p.ExVoucherStatusId,
            //                ExVoucherStatus = p.ExVoucherStatus,
            //                ExVoucherApproverId = p.ApprovedBy,
            //                PyVoucherStatusId = p.PyVoucherStatusId,
            //                PyVoucherStatus = p.PyVoucherStatus,
            //                PyVoucherDate = p.PyVoucherDate,
            //                PyVoucherLockId = p.PyVoucherLockId,
            //                WorkCodeName = p.WorkCode,
            //                WorkCodeDescription = p.WorkCodeName
            //            });
            //return data.ToDataSourceResult(request);
        }


        public List<FinancialYearVM> GetFinancialYearList(FinancialYearVM fyvm)
        {
            var list = (from fnyr in _fMSUnitOfWork._context.Set<FinancialYear>()
                        where fyvm.FYYearCode == null || fnyr.FYYearCode == fyvm.FYYearCode
                        select new FinancialYearVM
                        {
                            Id = fnyr.Id,
                            FYYearCode = fnyr.FYYearCode,
                            FYStartDate = fnyr.FYStartDate,
                            FYEndDate = fnyr.FYEndDate,
                            IsCurrentFinancialYear = fnyr.IsCurrentFinancialYear,
                            NoidaBudgetAmount = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(c => c.FinancialYearId == fnyr.Id).OpeningBalance,
                            PrimaryBudgetId = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(c => c.FinancialYearId == fnyr.Id).Id
                        }).ToList();
            return list;
        }

        public DataSourceResult GetExpenseVoucherVenderDetailsByVoucherCode(DataSourceRequest request, VoucherMasterViewModel model)
        {
            IQueryable<ExpenseVoucherOrderDetailVM> list;
            list = (from exp in _fMSUnitOfWork._context.Set<ExpenseVoucherOrderDetail>()
                    join party in _fMSUnitOfWork._context.Set<PartyMaster>() on exp.PartyId equals party.PartyId
                    where exp.VoucherCode == model.VoucherCode && exp.IsActive == true
                    select new ExpenseVoucherOrderDetailVM
                    {
                        Id = exp.Id,
                        VoucherCode = exp.VoucherCode,
                        PartyCode = exp.PartyCode,
                        PartyId = exp.PartyId,
                        PayAmount = exp.PayAmount,
                        IsActive = exp.IsActive,
                        PartyName = party.PartyName
                    });
            var trans = list.ToList();
            if (trans.Count == 0)
            {
                //var expMst = GetDataFMS<ExpenseVoucherMaster>().Where(e => e.VoucherCode == model.VoucherCode).FirstOrDefault();
                list = (from exp in _fMSUnitOfWork._context.Set<ExpenseVoucherMaster>()
                        join party in _fMSUnitOfWork._context.Set<PartyMaster>() on exp.ContractorVendorCode equals party.PartyId
                        where exp.VoucherCode == model.VoucherCode && exp.IsActive == true
                        select new ExpenseVoucherOrderDetailVM
                        {
                            Id = exp.VoucherCode,
                            VoucherCode = exp.VoucherCode,
                            PartyCode = party.PartyCode,
                            PartyId = exp.ContractorVendorCode,
                            PayAmount = exp.Amount,
                            IsActive = exp.IsActive,
                            PartyName = party.PartyName
                        });
            }
            return list.ToDataSourceResult(request);
        }

        public List<AccountCodeViewModel> GetDropDownAccountHeadAsListWithoutWC(AccountCodeViewModel model)
        {
            var data = new List<AccountCodeViewModel>();
            //object[] parameters = { AccountCategory.Expenses };
            //string spQuery = "[FMS].[usp_GetPaymentAccountHead] {0}"; // Work Code
            //var resultSP = _fMSUnitOfWork.usp_GetPaymentAccountHead_ResultRepository.ExecuteQuery(spQuery, parameters).ToList();
            //data = (from sp in resultSP
            //        select new AccountCodeViewModel()
            //        {
            //            LedgerId = sp.LedgerId,
            //            LedgerName = sp.LedgerName
            //        }).Distinct().ToList()
            //        .ToList();
            //return data;

            data = (from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                    where lzr.AccountHeadId == 4530 && lzr.PrimaryAccountId == 5321
                    select new AccountCodeViewModel
                    {
                        LedgerId = lzr.LedgerId,
                        LedgerName = lzr.LedgerName
                    }).ToList();
            return data;
        }

        public ActionResponseVM UpdateExpenseVoucherMasterDetail(List<VoucherMasterViewModel> vouchers)
        {
            var rmodel = new ActionResponseVM();
            if (vouchers != null && vouchers.Count > 0)
            {
                foreach (var vcr in vouchers)
                {
                    var _voucher = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(v => v.VoucherCode == vcr.VoucherCode);
                    _voucher.DepartmentId = vcr.DepartmentId == null ? _voucher.DepartmentId : vcr.DepartmentId;
                    _voucher.SubDepartmentId = vcr.DivisionId == null ? _voucher.SubDepartmentId : vcr.DivisionId;
                    _voucher.ModifiedBy = _LoginUser.UserID;
                    _voucher.ModifiedOn = DateTime.Now;
                    _voucher.Narration = vcr.Narration;
                    if (vcr.WorkCodeId != null && vcr.WorkCodeId > 0)
                    {
                        var _vcrworkcode = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().FirstOrDefault(c => c.VoucherCode == vcr.VoucherCode);
                        if (_vcrworkcode != null)
                        {
                            _vcrworkcode.WorkCode = vcr.WorkCodeId;
                        }
                    }
                    _fMSUnitOfWork.Save();
                }
                rmodel.Status = "SUCCESS";
            }
            return rmodel;
        }

        public ExpenseVoucherViewModel GetExpenseVoucherDataForVoucherPrint(ExpenseVoucherViewModel voucher)
        {
            var expenseVoucherVM = new ExpenseVoucherViewModel();
            var expenseVoucher = new ExpenseVoucherMaster();
            var _SessionProvider = new Common.Helpers.SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;

            if (voucher.VoucherCode != 0)
                expenseVoucher = _fMSUnitOfWork.ExpenseVoucherRepository.GetByOptions(x => x.VoucherCode == voucher.VoucherCode && x.IsActive == true, "ExpenseVoucherDetails,ExpenseVoucherWorkDetailsRelations");
            else
                expenseVoucher = null;

            if (expenseVoucher != null)
            {
                //get ExpenseVoucherMaster
                expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseVoucher);
                if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
                {
                    expenseVoucherVM.ExpenseVoucherMasterVM.Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == expenseVoucher.DepartmentId).DepartmentName;
                    expenseVoucherVM.ExpenseVoucherMasterVM.SubDepartment = expenseVoucher.SubDepartmentId == null ? string.Empty : _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == expenseVoucher.SubDepartmentId).DivisionName;
                }

                //get ExpenseVoucherDetails
                //get Transaction List
                var _transactionList = new List<ExpenseTransactionVM>();
                expenseVoucherVM.ExpenseVoucherDetailList = mapper.Map<List<ExpenseVoucherDetailsVM>>(expenseVoucher.ExpenseVoucherDetails.ToList());
                if (expenseVoucherVM.ExpenseVoucherDetailList != null && expenseVoucherVM.ExpenseVoucherDetailList.Count > 0)
                {
                    foreach (var detail in expenseVoucherVM.ExpenseVoucherDetailList)
                    {
                        detail.ITSectionName = _fMSUnitOfWork.DbEntityContext.Set<TDSCategoryA>().FirstOrDefault(t => t.Id == detail.ITSection).SectionName;
                        detail.LedgerName = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == detail.AccountHeadCode).LedgerName;
                        detail.AccountCode = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == detail.AccountHeadCode).AccountLedegerCode;
                        //var _transaction = new ExpenseTransactionVM();
                        _transactionList.Add(new ExpenseTransactionVM { AccountHead = detail.LedgerName, Credit = detail.Amount });
                        if (detail.CGST != null && detail.CGST > 0)
                        {
                            _transactionList.Add(new ExpenseTransactionVM { AccountHead = "CGST", Credit = detail.CGST });
                        }
                        if (detail.SGST != null && detail.SGST > 0)
                        {
                            _transactionList.Add(new ExpenseTransactionVM { AccountHead = "SGST", Credit = detail.SGST });
                        }
                        if (detail.IGST != null && detail.IGST > 0)
                        {
                            _transactionList.Add(new ExpenseTransactionVM { AccountHead = "IGST", Credit = detail.IGST });
                        }
                        if (detail.TDS != null && detail.TDS > 0)
                        {
                            _transactionList.Add(new ExpenseTransactionVM { AccountHead = "TDS", Debit = detail.TDS });
                        }
                    }
                }

                //expenseVoucherVM.PaymentAccountTransactionVM = mapper.Map<List<PaymentAccountTransactionVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAccountTransactionDetails(expenseVoucher.VoucherNumber).ToList());

                //get ExpenseVoucherWorkDetailsRelations
                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations.ToList() != null && expenseVoucher.ExpenseVoucherWorkDetailsRelations.Count > 0)
                {
                    expenseVoucherVM.ExpenseVoucherWorkCodeList = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseVoucher.ExpenseVoucherWorkDetailsRelations);
                }

                //get WorkCode List
                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations.Count != 0)
                {
                    var _WorkCodeList = new List<WorkCodeVM>();
                    foreach (var wcrelation in expenseVoucherVM.ExpenseVoucherWorkCodeList)
                    {
                        var _viewBudget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(v => v.WorkCodeId == wcrelation.WorkCode);
                        wcrelation.WorkCodeId = wcrelation.WorkCode != null ? _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == wcrelation.WorkCode).WorkCodeId : string.Empty;
                        wcrelation.WorkCodeDescription = wcrelation.WorkCode != null ? _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == wcrelation.WorkCode).WorkCodeDescription : string.Empty;
                    }
                }

                //get ExpenseDeduction
                var _ExVDeduction = _fMSUnitOfWork._context.Set<ExpenseDeduction>().Where(i => i.ExpenseVoucherId == expenseVoucher.VoucherCode).ToList();
                if (_ExVDeduction != null && _ExVDeduction.Count > 0)
                {
                    var data = (from exp in _fMSUnitOfWork._context.Set<ExpenseDeduction>() //.Where(i => i.ExpenseVoucherId == expenseVoucher.VoucherCode)
                                join wcd in _fMSUnitOfWork._context.Set<WorkCode>() on exp.DeductionMasterId equals wcd.WorkId
                                where exp.ExpenseVoucherId == expenseVoucher.VoucherCode
                                && wcd.WorkType.ToUpper() == "DEDUCTION"
                                select new ExpenseDeductionVM
                                {
                                    DeductionMasterId = exp.DeductionMasterId,
                                    ExpenseVoucherId = exp.ExpenseVoucherId,
                                    DeductionId = exp.DeductionId,
                                    DeductionAmount = exp.DeductionAmount,
                                    Reason = exp.Reason,
                                    DeductionName = wcd.WorkCodeDescription
                                }).ToList();
                    expenseVoucherVM.ExpenseVoucherDeductionList = data;

                    foreach (var ddn in expenseVoucherVM.ExpenseVoucherDeductionList)
                    {
                        _transactionList.Add(new ExpenseTransactionVM { AccountHead = ddn.DeductionName, Debit = ddn.DeductionAmount });
                    }
                }

                expenseVoucherVM.TransactionList = _transactionList;

                //get ExpenseVoucherOrderDetail
                var orderdetails = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Where(o => o.VoucherCode == expenseVoucher.VoucherCode).ToList();
                if (orderdetails != null && orderdetails.Count > 0)
                {
                    expenseVoucherVM.ExpenseVoucherOrderDetailList = mapper.Map<List<ExpenseVoucherOrderDetailVM>>(orderdetails);
                }

                //get ExpenseVoucherHistories
                if (expenseVoucher.ExpenseVoucherHistories != null && expenseVoucher.ExpenseVoucherHistories.Count > 0)
                {
                    expenseVoucherVM.ExpenseVoucherHistoryList = mapper.Map<List<ExpenseVoucherHistoryVM>>(expenseVoucher.ExpenseVoucherHistories);
                    var _History = expenseVoucherVM.ExpenseVoucherHistoryList.OrderByDescending(h => h.ID).FirstOrDefault();

                    expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved = _History.Status == FMSConstant.APPROVER_APPROVED ? FMSConstant.APPROVER_APPROVED : (_History.Status == FMSConstant.APPROVER_WAITING ? FMSConstant.APPROVER_WAITING : 0);
                }
            }

            return expenseVoucherVM;
        }

        public DataSourceResult GetDeductionTypeListAsDataSource(DataSourceRequest request, AccountCodeViewModel model)
        {
            //var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<Configuration>()
            //            where config.ConfigType == "OtherDeduction"
            //            && (model.DeductionType == null || config.Category == model.DeductionType)
            //            select new AccountCodeViewModel
            //            {
            //                Id = config.ConfigurationId,
            //                DeductionId = config.ConfigurationId,
            //                DeductionMasterId = config.ConfigurationId,
            //                DeductionType = config.Category,
            //                DeductionName = config.ConfigText,
            //                AccountLedgerCode = string.Empty
            //            }).ToList();
            //return list?.ToDataSourceResult(request);

            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        where config.WorkType.ToUpper() == "DEDUCTION"
                        && (model.DepartmentId == null || config.DepartmentId == model.DepartmentId)
                        select new AccountCodeViewModel
                        {
                            Id = config.WorkId,
                            DeductionId = config.WorkId, //config.WorkCodeTypeId,
                            DeductionMasterId = config.WorkId, //config.WorkCodeTypeId,
                            DeductionType = config.WorkType,
                            DeductionName = config.WorkCodeDescription,
                            AccountLedgerCode = config.WorkAccountCode,
                            WorkCode = config.WorkCodeId,
                            WorkCodeId = config.WorkId,
                            DivisionId = config.WorkDepartmentId
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetWorkCodeListAsDataSource(DataSourceRequest request, WorkCodeVM model)
        {
            var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(m => m.IsActive == true && m.IsCurrentFinancialYear == true);
            var list = (from work in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>()
                        join bdgt in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>() on work.PrimaryBudgetId equals bdgt.Id
                        where work.IsActive == true && bdgt.FinancialYearId == FY.Id
                        && (model.DepartmentId == null || work.DepartmentId == model.DepartmentId)
                        && (model.WorkDepartmentId == null || work.WorkCircleId == model.WorkDepartmentId)
                        select new WorkCodeVM
                        {
                            WorkId = (int)work.WorkCodeId,
                            WorkCodeId = work.WorkCode.WorkCodeId,
                            WorkCodeDescription = work.WorkCode.WorkCodeDescription,
                            WorkCodeBudget = work.BudgetAmount,
                            WorkAccountCode = work.WorkCode.WorkAccountCode,
                            LedgerId = work.WorkCode.LedgerId,
                            WorkDepartmentId = work.WorkCode.WorkDepartmentId,
                            DepartmentId = work.DepartmentId
                        });

            return list?.ToDataSourceResult(request);
        }

        public ExpenseVoucherVM GetExpenseVoucherDetailByVoucherCode(int voucherCode)
        {
            var expenseVoucherVM = new ExpenseVoucherVM();
            var expenseVoucher = new ExpenseVoucherMaster();
            if (voucherCode != 0)
                expenseVoucher = _fMSUnitOfWork.ExpenseVoucherRepository.GetByOptions(x => x.VoucherCode == voucherCode && x.IsActive == true, "ExpenseVoucherDetails,ExpenseVoucherWorkDetailsRelations");
            else
                expenseVoucher = null;
            if (expenseVoucher != null)
            {
                expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseVoucher);
                expenseVoucherVM.ExpenseVoucherMasterVM.Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == expenseVoucher.DepartmentId).DepartmentName;
                expenseVoucherVM.ExpenseVoucherMasterVM.SubDepartment = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == expenseVoucher.SubDepartmentId).DivisionName;

                var data = _fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherDetailGetName(expenseVoucher.ExpenseVoucherDetails.ToList());
                expenseVoucherVM.ExpenseVoucherDetailsVM = mapper.Map<List<ExpenseVoucherDetailsVM>>(data);

                expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseVoucher.ExpenseVoucherWorkDetailsRelations);

                expenseVoucherVM.expenseVoucherHistoryVM = mapper.Map<List<ExpenseVoucherHistoryVM>>(expenseVoucher.ExpenseVoucherHistories);

                var history = expenseVoucherVM.expenseVoucherHistoryVM.OrderByDescending(h => h.ID).FirstOrDefault();
                if (history != null)
                {
                    expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved = history.Status;
                }

                if (expenseVoucher.ExpenseVoucherWorkDetailsRelations.Count != 0)
                {
                    foreach (var expenseRelation in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
                    {
                        expenseRelation.Is_Visible = false;
                        if (expenseRelation.WorkCode == 0)
                        {
                            expenseRelation.WorkCode = 5404;
                            expenseRelation.WorkCodeId = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == 5404).WorkCodeId;
                            expenseRelation.WorkCodeDescription = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == 5404).WorkCodeDescription;
                            expenseRelation.WorkCodeBudget = expenseRelation.ExpenseAmount;
                            expenseRelation.Balance = expenseRelation.ExpenseAmount;
                        }
                        else
                        {
                            expenseRelation.WorkCodeId = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == expenseRelation.WorkCode).WorkCodeId;
                            expenseRelation.WorkCodeDescription = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == expenseRelation.WorkCode).WorkCodeDescription;
                            expenseRelation.WorkCodeBudget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == expenseRelation.WorkCode).RevisedBudget;
                            expenseRelation.ExpenseAmount = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == expenseRelation.WorkCode).BudgetBalance;
                        }
                    }
                }
                else
                {
                    var expwcrl = new List<ExpenseVoucherWorkDetailsRelationVM>
                    {
                        new ExpenseVoucherWorkDetailsRelationVM
                        {
                            WorkCode = 5404,
                            WorkCodeId = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == 5404).WorkCodeId,
                            WorkCodeDescription = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == 5404).WorkCodeDescription,
                            WorkCodeBudget = expenseVoucher.NetPayable,
                            Balance = expenseVoucher.NetPayable
                        }
                    };

                    expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = expwcrl;
                }

                var getTDS = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
                expenseVoucherVM.TDSVM = mapper.Map<List<TDSCategoryAVM>>(getTDS);

                expenseVoucherVM.VendorDetail = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == expenseVoucher.ContractorVendorCode));
                var deduction = (from exp in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(i => i.ExpenseVoucherId == voucherCode)
                                     //join cnf in _fMSUnitOfWork.DbEntityContext.Set<Configuration>() on exp.DeductionMasterId equals cnf.ConfigurationId
                                 from ddn in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().Where(w => w.WorkType == "DEDUCTION" && w.WorkCodeTypeId == exp.DeductionMasterId).DefaultIfEmpty()
                                 select new ExpenseDeductionVM
                                 {
                                     DeductionMasterId = exp.DeductionMasterId,
                                     ExpenseVoucherId = exp.ExpenseVoucherId,
                                     DeductionId = exp.DeductionId,
                                     DeductionAmount = exp.DeductionAmount,
                                     Reason = exp.Reason,
                                     DeductionName = ddn.WorkCodeDescription
                                 }).ToList();
                expenseVoucherVM.ExpenseDeductionVM = deduction;

                var cbond = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().FirstOrDefault(o => o.VoucherCode == voucherCode);
                if (cbond != null)
                {
                    expenseVoucherVM.ContractBondVM = mapper.Map<ExpenseVoucherOrderDetailVM>(cbond);
                }
            }

            return expenseVoucherVM;
        }

        public ExpenseVoucherVM SaveExpenseVoucherStatusAction(ExpenseVoucherVM expenseVoucher)
        {
            var _ExpenseVoucherMaster = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().Where(v => v.VoucherCode == expenseVoucher.ExpenseVoucherMasterVM.VoucherCode).FirstOrDefault();
            if (_ExpenseVoucherMaster != null)
            {
                _ExpenseVoucherMaster.Remarks = expenseVoucher.ExpenseVoucherMasterVM.Remarks;
                _ExpenseVoucherMaster.IsApproved = expenseVoucher.ExpenseVoucherMasterVM.IsApproved;
                _ExpenseVoucherMaster.ApprovedBy = _LoginUser.UserID;
                _fMSUnitOfWork.ExpenseVoucherRepository.CreateExpenseVoucherTransaction(_ExpenseVoucherMaster);
                _fMSUnitOfWork.Save();
            }
            return expenseVoucher;
        }

        public ExpenseVoucherVM CreateExpenseVoucherII(ExpenseVoucherVM expenseVoucherVM)
        {
            //expenseVoucherVM = GetHistoryData(expenseVoucherVM, userId, roleId);
            #region Get Voucher Number By Module
            if (expenseVoucherVM.ExpenseVoucherMasterVM.ApprovedBy == null)
            {
                //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ExpenseVoucherCode);
                //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
                //{
                //    expenseVoucherVM.ExpenseVoucherMasterVM.VoucherNumber = documentNumberingScheme.DocumentNumber;
                //    documentNumberingScheme.DocCurrNo++;
                //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
                //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, _LoginUser.UserID);
                //}

                var _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.EXPENSE_VOUCHER);
                if (_NomenclatureInfo != null && !string.IsNullOrEmpty(_NomenclatureInfo.DocumentNo))
                {
                    expenseVoucherVM.ExpenseVoucherMasterVM.VoucherNumber = _NomenclatureInfo.DocumentNo;
                }
            }
            #endregion

            var expenseMaster = mapper.Map<ExpenseVoucherMaster>(expenseVoucherVM.ExpenseVoucherMasterVM);
            expenseMaster.ExpenseVoucherDetails = mapper.Map<List<ExpenseVoucherDetail>>(expenseVoucherVM.ExpenseVoucherDetailsVM);
            if (expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM != null && expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM.Count > 0)
            {
                expenseMaster.ExpenseVoucherWorkDetailsRelations = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM);
            }
            else
            {
                var _wcrList = new List<ExpenseVoucherWorkDetailsRelation>();
                var _expWorkCodeDetail = new ExpenseVoucherWorkDetailsRelation
                {
                    WorkCode = 5404,
                    AccountCode = 5303,
                    ExpenseAmount = expenseMaster.NetPayable,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _LoginUser.UserID
                };
                _wcrList.Add(_expWorkCodeDetail);
                expenseMaster.ExpenseVoucherWorkDetailsRelations = mapper.Map<List<ExpenseVoucherWorkDetailsRelation>>(_wcrList);
            }

            expenseMaster.ExpenseVoucherHistories = mapper.Map<List<ExpenseVoucherHistory>>(expenseVoucherVM.expenseVoucherHistoryVM);

            //deduction
            if (expenseVoucherVM.ExpenseDeductionVM != null)
            {
                if (expenseVoucherVM.ExpenseDeductionVM.Count <= 0)
                {
                    expenseMaster.ExpenseDeductions = null;
                }
                else
                {
                    expenseMaster.ExpenseDeductions = mapper.Map<List<ExpenseDeduction>>(expenseVoucherVM.ExpenseDeductionVM);
                }
            }

            _fMSUnitOfWork.ExpenseVoucherRepository.CreateExpenseVoucherTransaction(expenseMaster);
            _fMSUnitOfWork.Save();
            int exvcode = expenseMaster.VoucherCode;

            if (expenseVoucherVM.ContractBondVM != null)
            {
                var cbond = mapper.Map<ExpenseVoucherOrderDetail>(expenseVoucherVM.ContractBondVM);
                cbond.VoucherCode = expenseMaster.VoucherCode;
                cbond.OrderTypeId = expenseMaster.ProjectOrderTypeId;
                cbond.PayAmount = expenseMaster.NetPayable;
                cbond.IsActive = true;
                cbond.CreatedBy = _LoginUser.UserID;
                cbond.CreatedOn = DateTime.Now;
                _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Add(cbond);
                _fMSUnitOfWork.Save();
            }
            if (expenseVoucherVM.RefundVoucherVM != null)
            {
                if (expenseVoucherVM.RefundVoucherVM.RefundTypeId != null && expenseVoucherVM.RefundVoucherVM.RefundTypeId > 0)
                {
                    var rfnd = expenseVoucherVM.RefundVoucherVM;
                    var _Refund = new ExpenseVoucherRefundDetail
                    {
                        VoucherCode = expenseMaster.VoucherCode,
                        RefundTypeId = rfnd.RefundTypeId,
                        ReferenceId = rfnd.ReferenceId,
                        ReferenceNo = rfnd.ReferenceNo,
                        RefundAmount = rfnd.RefundAmount,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        UDF1 = rfnd.UDF1,
                        UDF2 = rfnd.UDF2,
                        UDF3 = rfnd.UDF3,
                        UDF4 = rfnd.UDF4,
                        UDF5 = rfnd.UDF5
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherRefundDetail>().Add(_Refund);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }
            }

            expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseMaster);
            expenseVoucherVM.ExpenseVoucherDetailsVM = mapper.Map<List<ExpenseVoucherDetailsVM>>(expenseMaster.ExpenseVoucherDetails);
            expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseMaster.ExpenseVoucherWorkDetailsRelations);
            expenseVoucherVM.ExpenseDeductionVM = mapper.Map<List<ExpenseDeductionVM>>(expenseMaster.ExpenseDeductions);
            return expenseVoucherVM;
        }

        public DataSourceResult GetExpenseVoucherDeductionListAsDataSource(DataSourceRequest request, VoucherMasterViewModel vouchers)
        {
            var result = (from ddcn in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>()
                          join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on ddcn.DeductionMasterId equals wc.WorkId
                          where wc.WorkType == "DEDUCTION" && (vouchers.ExVoucherCode == null || ddcn.ExpenseVoucherId == vouchers.ExVoucherCode)
                          select new DeductionViewModel
                          {
                              Id = ddcn.DeductionId,
                              ExpenseVoucherId = ddcn.ExpenseVoucherId,
                              DeductionId = ddcn.DeductionMasterId,
                              DeductionName = wc.WorkCodeDescription,
                              DeductionAmount = ddcn.DeductionAmount
                          });
            return result?.ToDataSourceResult(request);
        }

        public DataSourceResult GetProjectPartyDetailAsDataSource(DataSourceRequest request, ProjectPartyDetailVM model)
        {
            if (model.OrderTypeId == 1)
            {
                var result = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>()
                              join pro in _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>() on new { x1 = exv.DivisionId, x2 = exv.ProjectId } equals new { x1 = pro.DivisionId, x2 = pro.ProjectId }
                              join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on exv.PartyId equals pat.PartyId
                              join wcd in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on exv.WorkCodeId equals wcd.WorkId
                              let bdgt = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(v => v.WorkCodeId == exv.WorkCodeId)
                              where exv.IsActive == true && exv.DivisionId == model.DivisionId && exv.BondTypeId == model.OrderTypeId
                              select new ProjectPartyDetailVM
                              {
                                  Id = exv.Id,
                                  OrderTypeId = exv.BondTypeId,
                                  OrderType = "Contract Bond",
                                  ProjectId = exv.ProjectId,
                                  ProjectName = pro.ProjectName,
                                  Description = pro.ProjectName,
                                  BondNo = exv.ContractBondNo,
                                  BondAmount = pro.TotalBondAmount,
                                  PartyId = exv.PartyId,
                                  PartyCode = pat.PartyCode,
                                  PartyName = pat.PartyName,
                                  PartyAddress = pat.CorrespondenceAddress,
                                  PartyTypeId = pat.PartyTypeId,
                                  BankName = pat.BankName,
                                  BranchAddress = pat.BranchName,
                                  IFSC = pat.IFSCode,
                                  AccountNo = pat.PartyAcno,
                                  MobileNo = pat.MobileNo,
                                  Email = pat.EmailId,
                                  PAN = pat.PanNo,
                                  GSTNo = pat.GSTNo,
                                  DivisionId = exv.DivisionId,
                                  WorkCodeId = exv.WorkCodeId,
                                  BudgetAmount = bdgt != null ? bdgt.RevisedBudget : 0,
                                  BudgetBalance = bdgt != null ? bdgt.EstimatedBudgetBalance : 0
                              });
                return result?.ToDataSourceResult(request);
            }
            else
            {
                var result = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>()
                              join pro in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>() on new { x1 = exv.DivisionId, x2 = exv.ContractBondNo } equals new { x1 = pro.DivisionId, x2 = pro.SupplyOrderName }
                              join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on exv.PartyId equals pat.PartyId
                              join wcd in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on exv.WorkCodeId equals wcd.WorkId
                              let bdgt = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(v => v.WorkCodeId == exv.WorkCodeId)
                              where exv.IsActive == true && exv.DivisionId == model.DivisionId && exv.BondTypeId == model.OrderTypeId
                              select new ProjectPartyDetailVM
                              {
                                  Id = exv.Id,
                                  OrderTypeId = exv.BondTypeId,
                                  OrderType = exv.BondTypeId == 2 ? "Work Order" : (exv.BondTypeId == 3 ? "Supply Order" : (exv.BondTypeId == 4 ? "EOI" : (exv.BondTypeId == 5 ? "MOU" : "Other"))),
                                  ProjectId = exv.ProjectId,
                                  ProjectName = pro.SupplyOrderName,
                                  Description = pro.SupplyOrderName,
                                  BondNo = exv.ContractBondNo,
                                  BondAmount = pro.OrderAmount,
                                  PartyId = exv.PartyId,
                                  PartyCode = pat.PartyCode,
                                  PartyName = pat.PartyName,
                                  PartyAddress = pat.CorrespondenceAddress,
                                  PartyTypeId = pat.PartyTypeId,
                                  BankName = pat.BankName,
                                  BranchAddress = pat.BranchName,
                                  IFSC = pat.IFSCode,
                                  AccountNo = pat.PartyAcno,
                                  MobileNo = pat.MobileNo,
                                  Email = pat.EmailId,
                                  PAN = pat.PanNo,
                                  GSTNo = pat.GSTNo,
                                  DivisionId = exv.DivisionId,
                                  WorkCodeId = exv.WorkCodeId,
                                  BudgetAmount = bdgt != null ? bdgt.RevisedBudget : 0,
                                  BudgetBalance = bdgt != null ? bdgt.EstimatedBudgetBalance : 0
                              });
                return result?.ToDataSourceResult(request);
            }

        }

        public DataSourceResult GetPartyDetailsForExpenseVoucherAsDataSource(DataSourceRequest request, ProjectPartyDetailVM model)
        {
            var result = (from pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                          where pat.IsActive == true && (model.PartyTypeId == null || pat.PartyTypeId == model.PartyTypeId)
                          select new ProjectPartyDetailVM
                          {
                              Id = 0,
                              PartyId = pat.PartyId,
                              PartyCode = pat.PartyCode,
                              PartyName = pat.PartyName,
                              PartyAddress = pat.CorrespondenceAddress,
                              PAN = pat.PanNo,
                              GSTNo = pat.GSTNo,
                              MobileNo = pat.MobileNo,
                              Email = pat.EmailId,
                              BankName = pat.BankName,
                              BranchAddress = pat.BranchName,
                              IFSC = pat.IFSCode,
                              AccountNo = pat.PartyAcno,
                              PartyTypeId = pat.PartyTypeId,
                              PartyNameWithCode = !string.IsNullOrEmpty(pat.PartyCode) ? pat.PartyName + " - " + pat.PartyCode : pat.PartyName,
                          });
            return result?.ToDataSourceResult(request);
        }

        public DataSourceResult GetProjectWorkCodeBudgetDetailAsDataSource(DataSourceRequest request, ExpenseVoucherWorkDetailsRelationVM model)
        {
            var list = new List<ExpenseVoucherWorkDetailsRelationVM>();
            if (model.WorkCode != null && model.WorkCode > 0)
            {
                var _budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(x => x.DivisionId == model.DivisionId && x.WorkCodeId == model.WorkCode);
                if (_budget != null)
                {
                    var _wcbudget = new ExpenseVoucherWorkDetailsRelationVM
                    {
                        ID = 0,
                        WorkCode = _budget.WorkCodeId,
                        WorkCodeId = _budget.WorkCode,
                        WorkCodeDescription = _budget.WorkCodeDescription,
                        WorkCodeBudget = _budget.RevisedBudget,
                        Balance = _budget.EstimatedBudgetBalance,
                        AccountCode = _budget.AccountHeadId,
                        IsActive = true
                    };
                    list.Add(_wcbudget);
                }
            }
            else
            {
                list = (from vuwc in _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>()
                        where vuwc.DivisionId == model.DivisionId
                        select new ExpenseVoucherWorkDetailsRelationVM
                        {
                            ID = 0,
                            WorkCode = vuwc.WorkCodeId,
                            WorkCodeId = vuwc.WorkCode,
                            WorkCodeDescription = vuwc.WorkCodeDescription,
                            WorkCodeBudget = vuwc.RevisedBudget,
                            Balance = vuwc.EstimatedBudgetBalance,
                            AccountCode = vuwc.AccountHeadId,
                            IsActive = true
                        }).ToList();
            }


            return list?.ToDataSourceResult(request);
        }

        public ExpenseVoucherMasterVM GetExpenseVoucherMasterByVoucherCode(int voucherCode)
        {
            var result = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                          join dpt in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on exv.DepartmentId equals dpt.DepartmentId
                          join dvn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on exv.SubDepartmentId equals dvn.DivisionId
                          join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on exv.ContractorVendorCode equals pat.PartyId
                          let pmscfg = _fMSUnitOfWork.DbEntityContext.Set<PMSConfiguration>().FirstOrDefault(c => c.ConfigType.ToUpper() == "ORDER_TYPE" && c.ConfigId == exv.ProjectOrderTypeId)
                          where exv.VoucherCode == voucherCode && exv.IsActive == true && dpt.IsActive == true && dvn.IsActive == true
                          select new ExpenseVoucherMasterVM
                          {
                              VoucherCode = exv.VoucherCode,
                              VoucherNumber = exv.VoucherNumber,
                              VoucherDate = exv.VoucherDate,
                              DepartmentId = exv.DepartmentId,
                              Department = dpt.DepartmentName,
                              InvoiceNo = exv.InvoiceNo,
                              InvoiceDate = exv.InvoiceDate,
                              ContractorVendorCode = exv.ContractorVendorCode,
                              ContractorVendorName = pat.PartyName,
                              PaymentTerm = exv.PaymentTerm,
                              Amount = exv.Amount,
                              NetPayable = exv.NetPayable,
                              Description = exv.Description,
                              IsActive = exv.IsActive,
                              CreatedBy = exv.CreatedBy,
                              CreatedOn = exv.CreatedOn,
                              IsApproved = exv.IsApproved,
                              ApprovedBy = exv.ApprovedBy,
                              Remarks = exv.Remarks,
                              ReferenceNumber = exv.ReferenceNumber,
                              ReferenceVoucherCode = exv.ReferenceVoucherCode,
                              PartyId = exv.PartyId,
                              LedgerId = exv.LedgerId,
                              TypeEntry = exv.TypeEntry,
                              TaxApplicableType = exv.TaxApplicableType,
                              ProjectType = exv.ProjectType,
                              Security = exv.Security,
                              MiscellaneousDeposit = exv.MiscellaneousDeposit,
                              LabourCess = exv.LabourCess,
                              OtherDeductionOrRecoveryAmount = exv.OtherDeductionOrRecoveryAmount,
                              CGSTOutput = exv.CGSTOutput,
                              SGSTOutput = exv.SGSTOutput,
                              IGSTOutput = exv.IGSTOutput,
                              IsWorkCode = exv.IsWorkCode,
                              BookingId = exv.BookingId,
                              SubDepartmentId = exv.SubDepartmentId,
                              SubDepartment = dvn.DivisionName,
                              TDSTotal = exv.TDSTotal,
                              OtherDeductionTotal = exv.OtherDeductionTotal,
                              ProjectOrderTypeId = exv.ProjectOrderTypeId,
                              PaymentType = pmscfg.ConfigValue,
                              VoucherTypeId = exv.VoucherTypeId,
                              VoucherType = exv.VoucherTypeId == 1 ? "GENERAL" : (exv.VoucherTypeId == 2 ? "SALARY & BILL" : (exv.VoucherTypeId == 3 ? "LAND" : (exv.VoucherTypeId == 4 ? "LABOUR" : "OTHER"))),
                              FYCode = exv.FYCode,
                              DivisionRegisterNo = exv.DivisionRegisterNo,
                              CentralAccountRegisterNo = exv.CentralAccountRegisterNo,
                              GrossAmount = exv.GrossAmount,
                              TotalGST = exv.TotalGST,
                              Narration = exv.Narration
                          }).FirstOrDefault();
            return result;
        }

        public List<ExpenseVoucherDetailsVM> GetExpenseVoucherMasterDetailByVoucherCode(int voucherCode)
        {
            var list = (from exvd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>()
                        join ldgr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on exvd.AccountHeadCode equals ldgr.LedgerId
                        let tds = _fMSUnitOfWork.DbEntityContext.Set<TDSCategoryA>().FirstOrDefault(x=>x.Id==exvd.ITSection)
                        where exvd.VoucherCode == voucherCode && exvd.IsActive == true
                        select new ExpenseVoucherDetailsVM
                        {
                            ID = exvd.ID,
                            VoucherCode = exvd.VoucherCode,
                            ServiceCode = exvd.ServiceCode,
                            AccountHeadCode = exvd.AccountHeadCode,
                            LedgerName = ldgr.LedgerName,
                            Amount = exvd.Amount,
                            CGST = exvd.CGST,
                            CGSTPercentage = exvd.CGSTPercentage,
                            SGST = exvd.SGST,
                            SGSTPercentage = exvd.SGSTPercentage,
                            IGST = exvd.IGST,
                            IGSTPercentage = exvd.IGSTPercentage,
                            ITSection = exvd.ITSection,
                            ITSectionName = tds != null ? tds.SectionName : "",
                            TDS = exvd.TDS,
                            TDSPercentage = exvd.TDSPercentage,
                            GrossAmount = exvd.GrossAmount,
                            PayableAmount = exvd.PayableAmount,
                            Description = exvd.Description,
                            IsActive = exvd.IsActive,
                            EPF = exvd.EPF,
                            ESI = exvd.ESI,
                            EmployerPercent = exvd.EmployerPercent,
                            EmployerCommission = exvd.EmployerCommission,
                            Variation = exvd.Variation,
                            Compensation = exvd.Compensation,
                            Allowance = exvd.Allowance,
                            DebitAdjustment = exvd.DebitAdjustment,
                            CreditAdjustment = exvd.CreditAdjustment
                        }).ToList();
            return list;
        }

        public List<ExpenseVoucherOrderDetailVM> GetExpenseVoucherOrderDetailByVoucherCode(int voucherCode)
        {
            var list = (from ordr in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>()
                        let cbond = _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>().FirstOrDefault(p => p.ProjectId == ordr.ProjectId && ordr.OrderTypeId == 1)
                        let wsodr = _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>().FirstOrDefault(o => o.OrderId == ordr.ProjectId && ordr.OrderTypeId != 1)
                        let cnfig = _fMSUnitOfWork.DbEntityContext.Set<PMSConfiguration>().FirstOrDefault(c=>c.ConfigType.ToUpper()=="ORDER_TYPE" && c.ConfigId==ordr.OrderTypeId)
                        where ordr.VoucherCode == voucherCode
                        select new ExpenseVoucherOrderDetailVM
                        {
                            Id = ordr.Id,
                            VoucherCode = ordr.VoucherCode,
                            OrderTypeId = ordr.OrderTypeId,
                            OrderType = ordr.OrderTypeId == 1 ? "CONTRACT BOND" :( cnfig != null ? cnfig.ConfigValue : "OTHER"),
                            ProjectId = ordr.ProjectId,
                            ProjectName = ordr.OrderTypeId == 1 ? (cbond != null ? cbond.ProjectName : ordr.Description) : (wsodr != null ? wsodr.SupplyOrderName : ordr.Description),
                            BondNo = ordr.BondNo,
                            Description = ordr.Description,
                            PayAmount = ordr.PayAmount,
                            PartyId = ordr.PartyId,
                            PartyCode = ordr.PartyCode,
                            PartyName = ordr.PartyName,
                            PartyAddress = ordr.PartyAddress,
                            MobileNo = ordr.MobileNo,
                            Email = ordr.Email,
                            BankName = ordr.BankName,
                            BranchAddress = ordr.BranchAddress,
                            IFSC = ordr.IFSC,
                            AccountNo = ordr.AccountNo,
                            PAN = ordr.PAN,
                            GSTNo = ordr.GSTNo
                        }).ToList();
            return list;
        }

        public List<ExpenseVoucherWorkCodeVM> GetExpenseVoucherWorkCodeDetailRelationByVoucherCode(int voucherCode)
        {
            var list = (from vwcr in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>()
                        join expv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on vwcr.VoucherCode equals expv.VoucherCode
                        let wrcd = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == vwcr.WorkCode)
                        let wcbd = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(v => v.WorkCodeId == vwcr.WorkCode)
                        where vwcr.VoucherCode == voucherCode && expv.IsActive == true
                        select new ExpenseVoucherWorkCodeVM
                        {
                            ID = vwcr.ID,
                            VoucherCode = vwcr.VoucherCode,
                            WorkCode = wrcd != null ? vwcr.WorkCode : FMSConstant.ADMIN_EXPENSE_BUDGET_ID, //5404,
                            WorkCodeId = wrcd != null ? wrcd.WorkCodeId : FMSConstant.ADMIN_EXPENSE_BUDGET_CODE, //"100000000100",
                            WorkCodeDescription = wrcd != null ? wrcd.WorkCodeDescription : FMSConstant.ADMIN_EXPENSE_BUDGET, //"ADMINISTRATIVE EXPENSES",
                            Balance = wcbd != null ? wcbd.EstimatedBudgetBalance : expv.GrossAmount,
                            WorkCodeBudget = wcbd != null ? wcbd.RevisedBudget : expv.GrossAmount,
                            AccountCode = vwcr.AccountCode,
                            ExpenseAmount = wcbd != null ? vwcr.ExpenseAmount : expv.GrossAmount,
                            ProposedBudget = wcbd != null ? wcbd.ProposedBudget : expv.GrossAmount,
                            RevisedBudget = wcbd != null ? wcbd.RevisedBudget : expv.GrossAmount,
                            BudgetBalance = wcbd != null ? wcbd.BudgetBalance : expv.GrossAmount,
                            BudgetExpense = wcbd != null ? wcbd.BudgetExpense : expv.GrossAmount.Value,
                            EstimatedBudgetExpense = wcbd != null ? wcbd.EstimatedBudgetExpense : expv.GrossAmount,
                            EstimatedBudgetBalance = wcbd != null ? wcbd.EstimatedBudgetBalance : expv.GrossAmount,
                        }).ToList();
            return list;
        }

        public List<ExpenseDeductionVM> GetExpenseVoucherDeductionsByVoucherCode(int voucherCode)
        {
            var list = (from ddcn in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>()
                        join wcdn in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on ddcn.DeductionMasterId equals wcdn.WorkId
                        //join wcdn in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on ddcn.DeductionMasterId equals wcdn.WorkCodeTypeId
                        where wcdn.WorkType.ToUpper() == "DEDUCTION" && ddcn.ExpenseVoucherId == voucherCode
                        select new ExpenseDeductionVM
                        {
                            DeductionId = ddcn.DeductionId,
                            DeductionMasterId = ddcn.DeductionMasterId,
                            DeductionAmount = ddcn.DeductionAmount,
                            DeductionName = wcdn.WorkCodeDescription,
                            Reason = ddcn.Reason
                        }).ToList();
            return list;
        }

        public ExpenseVoucherRefundDetailVM GetExpenseVoucherRefundsByVoucherCode(int voucherCode)
        {
            var refund = (from expv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                          let rfnd = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherRefundDetail>().FirstOrDefault(x=>x.VoucherCode==expv.VoucherCode)
                          let cnfg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x =>x.ConfigType==FMSConstant.CONFIG_REFUND_TYPE && x.ConfigId == rfnd.RefundTypeId)
                          where expv.VoucherCode == voucherCode
                          select new ExpenseVoucherRefundDetailVM
                          {
                              Id = rfnd != null ? rfnd.Id : 0,
                              VoucherCode = expv.VoucherCode,
                              RefundTypeId = rfnd.RefundTypeId,
                              ReferenceId = rfnd.ReferenceId,
                              ReferenceNo = rfnd.ReferenceNo,
                              RefundAmount = rfnd.RefundAmount,
                              Description = rfnd.Description,
                              UDF1 = rfnd.UDF1,
                              UDF2 = rfnd.UDF2,
                              UDF3 = rfnd.UDF3,
                              UDF4 = rfnd.UDF4,
                              UDF5 = rfnd.UDF5,
                              RefundType = cnfg.ConfigValue
                          }).FirstOrDefault();
            return refund;
        }

        public ExpenseVoucherMasterVM SaveExpenseVoucherMasterStatus(ExpenseVoucherMasterVM model)
        {
            var _ExVoucher = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(v => v.VoucherCode == model.VoucherCode);
            _ExVoucher.IsApproved = model.IsApproved;
            _ExVoucher.CentralAccountRegisterNo = model.CentralAccountRegisterNo;
            _ExVoucher.Remarks = model.Remarks;
            _ExVoucher.ApprovedBy = _LoginUser.UserID;
            _ExVoucher.ModifiedBy = _LoginUser.UserID;
            _ExVoucher.ModifiedOn = DateTime.Now;

            var _History = new ExpenseVoucherHistory
            {
                RoleID = _LoginUser.RoleId,
                VoucherCode = _ExVoucher.VoucherCode,
                Status = _ExVoucher.IsApproved,
                IsLastApprover = true,
                CreatedBy = _LoginUser.UserID,
                CreatedOn = DateTime.Now,
                Remark = model.Remarks
            };
            _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherHistory>().Add(_History);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();
            return model;
        }

        public DataSourceResult GetWorkCodeListForExpenseVoucherAsDataSource(DataSourceRequest request, ExpenseVoucherWorkDetailsRelationVM model)
        {
            var fyId = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true).Id;
            var _budgetId = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(x => x.FinancialYearId == fyId).Id;

            var list = (from wcod in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        join bugt in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetAllocationDetail>() on wcod.WorkId equals bugt.WorkCodeId
                        join wcbd in _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>() on wcod.WorkId equals wcbd.WorkCodeId
                        where bugt.PrimaryBudgetId == _budgetId && wcod.WorkDepartmentId == model.DivisionId
                        && (model.WorkCode == null || wcod.WorkId == model.WorkCode)
                        select new ExpenseVoucherWorkDetailsRelationVM
                        {
                            ID = 0,
                            WorkCode = wcod.WorkId,
                            WorkCodeId = wcod.WorkCodeId,
                            WorkCodeDescription = wcod.WorkCodeDescription,
                            AccountCode = wcod.LedgerId,
                            Balance = wcbd.EstimatedBudgetBalance,
                            WorkCodeBudget = wcbd.RevisedBudget,
                            IsActive = true
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetInvoiceDropDownListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
            var _ExpV = new List<int?>() { 1, 2 };
            if (model.FilterType.ToUpperInvariant() == "PROJECT")
            {
                var list = (from invc in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                            //let expv = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(x=>x.ReferenceNumber.Trim()==invc.InvoiceCode.Trim() && !_ExpV.Contains(x.IsApproved))
                            where invc.StatusId == 2 && invc.IsActive == 1 && invc.ProjectId != null
                            && invc.FinancialYearCode.Trim()==_FY.FYYearCode.Trim()
                            select new DropDownListVM
                            {
                                Id = invc.Id,
                                RefId = invc.ProjectId.Value,
                                Text = invc.InvoiceCode,
                                Value = invc.ContractBondNo,
                                TypeId = 1
                            });
                
                return list?.ToDataSourceResult(request);
            }
            if (model.FilterType.ToUpperInvariant() == "LAND")
            {
                var list = (from invc in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                           //let expv = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(x=>x.ReferenceNumber.Trim()==invc.InvoiceCode.Trim() && !_ExpV.Contains(x.IsApproved))
                            where invc.StatusId == 1 && invc.IsActive == true && invc.DivisionId==1062
                            && invc.FinancialYearCode.Trim() == _FY.FYYearCode.Trim()
                            select new DropDownListVM
                            {
                                Id = invc.Id,
                                RefId = invc.Id,
                                Text = invc.InvoiceCode,
                                Value = invc.WorkRefCode,
                                TypeId = invc.BondTypeId.Value
                            });

                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from invc in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                            //let expv = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(x => x.ReferenceNumber.Trim() == invc.InvoiceCode.Trim() && !_ExpV.Contains(x.IsApproved))
                            where invc.FinancialYearCode.Trim() == _FY.FYYearCode.Trim() && invc.StatusId == 2 && invc.IsActive == 1
                            && (model.TypeId == 0 || invc.OrderTypeId == model.TypeId)
                            select new DropDownListVM
                            {
                                Id = invc.OrderId,
                                RefId = invc.OrderTypeId.Value,
                                Text = invc.InvoiceCode,
                                Value = invc.SupplyOrderName,
                                TypeId = invc.OrderTypeId.Value
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ExpenseVoucherViewModel GetInvoiceDetailInfoByInvoiceCode(ExpenseVoucherViewModel model)
        {
            if(!string.IsNullOrEmpty(model.InvoiceType) && model.InvoiceType.ToUpperInvariant() != "PROJECT")
            {
                if(!string.IsNullOrEmpty(model.InvoiceType) && model.InvoiceType.ToUpperInvariant() == "LAND")
                {
                    model = GetLandAquisitionInvoiceDetailByInvoiceCode(model);
                }
                else
                {
                    model = GetWorkSupplyOrderInvoiceDetailByInvoiceCode(model);
                }
            }
            else
            {
                var _ExV = (from inv in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                            join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on inv.DepartmentId equals dept.DepartmentId
                            join dvsn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on inv.DivisionId equals dvsn.DivisionId
                            where inv.Id == model.InvoiceId
                            select new ExpenseVoucherMasterVM
                            {
                                ReferenceVoucherCode = inv.Id,
                                BookingId = inv.Id,
                                PaymentTerm = inv.BillNo,
                                InvoiceDate = inv.InvoiceDate,
                                ReferenceNumber = inv.InvoiceCode,
                                DepartmentId = inv.DepartmentId,
                                Department = dept.DepartmentName,
                                SubDepartmentId = inv.DivisionId,
                                SubDepartment = dvsn.DivisionName,
                                FYCode = inv.FinancialYearCode,
                                ContractorVendorCode = inv.PartyId,
                                PartyId = inv.PartyId,
                                Amount = inv.TaxableAmount,
                                TotalGST = inv.GSTAmount,
                                GrossAmount = inv.GrossAmount,
                                NetPayable = inv.PayableAmount,
                                ProjectOrderTypeId = 1,
                                VoucherTypeId = 1,
                                Description = inv.Description,
                                LedgerId = 1787,
                                TypeEntry = "PMS",
                                ProjectType = "CONTRACT-BOND"
                            }).FirstOrDefault();
                model.ExpenseVoucherMasterVM = _ExV;

                var _ExDetail = (from inv in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                                 where inv.Id == model.InvoiceId
                                 select new ExpenseVoucherDetailsVM
                                 {
                                     PartyId = inv.PartyId,
                                     WorkCodeId = inv.WorkCodeId,
                                     Amount = inv.TaxableAmount,
                                     PayableAmount = inv.PayableAmount,
                                     GrossAmount = inv.GrossAmount,
                                     IsActive = true,
                                     TDS = 0,
                                     TDSPercentage = 0,
                                     ITSection = 1,
                                     CGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                     CGSTPercentage = 9,
                                     SGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                     SGSTPercentage = 9,
                                     IGST = 0,
                                     IGSTPercentage = 0,
                                     Compensation = 0,
                                     Allowance = 0,
                                     EmployerCommission = 0,
                                     EmployerPercent = 0,
                                     EPF = 0,
                                     ESI = 0,
                                     Variation = 0,
                                     DebitAdjustment = 0,
                                     CreditAdjustment = 0
                                 }).FirstOrDefault();
                model.ExpenseVoucherDetailVM = _ExDetail;

                var _ExDetailList = (from inv in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                                 where inv.Id == model.InvoiceId
                                 select new ExpenseVoucherDetailsVM
                                 {
                                     PartyId = inv.PartyId,
                                     WorkCodeId = inv.WorkCodeId,
                                     Amount = inv.TaxableAmount,
                                     PayableAmount = inv.PayableAmount,
                                     GrossAmount = inv.GrossAmount,
                                     IsActive = true,
                                     TDS = 0,
                                     TDSPercentage = 0,
                                     ITSection = 1,
                                     CGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                     CGSTPercentage = 9,
                                     SGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                     SGSTPercentage = 9,
                                     IGST = 0,
                                     IGSTPercentage = 0,
                                     Compensation = 0,
                                     Allowance = 0,
                                     EmployerCommission = 0,
                                     EmployerPercent = 0,
                                     EPF = 0,
                                     ESI = 0,
                                     Variation = 0,
                                     DebitAdjustment = 0,
                                     CreditAdjustment = 0
                                 }).ToList();
                model.ExpenseVoucherDetailList = _ExDetailList;

                var _project = (from inv in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                                join pinfo in _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>() on inv.ProjectId equals pinfo.ProjectId
                                join party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on inv.PartyId equals party.PartyId
                                where inv.Id == model.InvoiceId
                                select new ExpenseVoucherOrderDetailVM
                                {
                                    ProjectId = inv.ProjectId,
                                    BondNo = inv.ContractBondNo,
                                    ProjectName = pinfo.ProjectName,
                                    Description = inv.Description,
                                    OrderTypeId = inv.BondTypeId,
                                    OrderType = "CONTRACT BOND",
                                    PayAmount = inv.PayableAmount,
                                    PartyId = inv.PartyId,
                                    PartyCode = party.PartyCode,
                                    PartyName = party.PartyName,
                                    PartyAddress = party.PartyAddress,
                                    BankName = party.BankName,
                                    BranchAddress = party.BranchName,
                                    IFSC = party.IFSCode,
                                    AccountNo = party.PartyAcno,
                                    MobileNo = party.MobileNo,
                                    Email = party.EmailId,
                                    PAN = party.PanNo,
                                    GSTNo = party.GSTNo,
                                    IsActive = true
                                }).ToList();
                model.ExpenseVoucherOrderDetailList = _project;

                var _WorkCodeVM = (from inv in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                                 join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on inv.WorkCodeId equals wc.WorkId
                                 let budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(x => x.WorkCodeId == inv.WorkCodeId)
                                 where inv.Id == model.InvoiceId
                                 select new ExpenseVoucherWorkCodeVM
                                 {
                                     WorkCode = inv.WorkCodeId,
                                     WorkCodeId = wc.WorkCodeId,
                                     WorkCodeDescription = wc.WorkCodeDescription,
                                     ExpenseAmount = inv.PayableAmount,
                                     AccountCode = wc.LedgerId,
                                     WorkCodeBudget = budget.RevisedBudget,
                                     Balance = budget.EstimatedBudgetBalance,
                                     ProjectID = inv.ProjectId,
                                     ProposedBudget = budget.ProposedBudget,
                                     RevisedBudget = budget.RevisedBudget,
                                     BudgetExpense = budget.BudgetExpense,
                                     BudgetBalance = budget.BudgetBalance,
                                     EstimatedBudgetExpense = budget.EstimatedBudgetExpense,
                                     EstimatedBudgetBalance = budget.EstimatedBudgetBalance,
                                     IsActive = true
                                 }).FirstOrDefault();
                model.ExpenseVoucherWorkCodeVM = _WorkCodeVM;

                var _workcodeList = (from inv in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                                 join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on inv.WorkCodeId equals wc.WorkId
                                 let budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(x => x.WorkCodeId == inv.WorkCodeId)
                                 where inv.Id == model.InvoiceId
                                 select new ExpenseVoucherWorkDetailsRelationVM
                                 {
                                     WorkCode = inv.WorkCodeId,
                                     WorkCodeId = wc.WorkCodeId,
                                     WorkCodeDescription = wc.WorkCodeDescription,
                                     ExpenseAmount = inv.PayableAmount,
                                     AccountCode = wc.LedgerId,
                                     WorkCodeBudget = budget.RevisedBudget,
                                     Balance = budget.EstimatedBudgetBalance,
                                     ProjectID = inv.ProjectId,
                                     IsActive = true
                                 }).ToList();
                model.ExpenseVoucherWorkCodeList = _workcodeList;
            }
            
            return model;
        }

        private ExpenseVoucherViewModel GetLandAquisitionInvoiceDetailByInvoiceCode(ExpenseVoucherViewModel model)
        {
            var _ExV = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                        join dvsn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on inv.DivisionId equals dvsn.DivisionId
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on dvsn.DepartmentId equals dept.DepartmentId
                        let confg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigType.ToUpper() == "ORDER_TYPE" && c.ConfigId == inv.BondTypeId)
                        where inv.Id == model.InvoiceId
                        select new ExpenseVoucherMasterVM
                        {
                            ReferenceVoucherCode = inv.OrderId,
                            BookingId = inv.OrderId,
                            PaymentTerm = 1,
                            InvoiceDate = inv.OrderDate,
                            ReferenceNumber = inv.InvoiceCode,
                            DepartmentId = dvsn.DepartmentId,
                            Department = dept.DepartmentName,
                            SubDepartmentId = inv.DivisionId,
                            SubDepartment = dvsn.DivisionName,
                            FYCode = inv.FinancialYearCode,
                            ContractorVendorCode = inv.PartyId,
                            PartyId = inv.PartyId,
                            Amount = inv.TaxableAmount,
                            TotalGST = inv.GSTAmount,
                            GrossAmount = inv.GrossAmount,
                            NetPayable = inv.GrossAmount,
                            ProjectOrderTypeId = inv.BondTypeId,
                            VoucherTypeId = 3,
                            Description = inv.WorkDescription,
                            LedgerId = 1787,
                            TypeEntry = "LAND",
                            ProjectType = confg != null ? confg.ConfigValue : "OTHER"
                        }).FirstOrDefault();
            model.ExpenseVoucherMasterVM = _ExV;

            var _ExDetail = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                             where inv.Id == model.InvoiceId
                             select new ExpenseVoucherDetailsVM
                             {
                                 PartyId = inv.PartyId,
                                 WorkCodeId = inv.WorkCodeId,
                                 Amount = inv.TaxableAmount,
                                 PayableAmount = inv.GrossAmount,
                                 GrossAmount = inv.GrossAmount,
                                 IsActive = true,
                                 ITSection = 1,
                                 TDS = 0,
                                 TDSPercentage = 0,
                                 CGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                 CGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                 SGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                 SGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                 IGST = 0,
                                 IGSTPercentage = 0,
                                 EPF = 0,
                                 ESI = 0,
                                 EmployerPercent = 0,
                                 EmployerCommission = 0,
                                 Variation = 0,
                                 Compensation = 0,
                                 Allowance = 0,
                                 DebitAdjustment = inv.DebitAdjustment == null ? 0 : inv.DebitAdjustment,
                                 CreditAdjustment = inv.CreditAdjustment == null ? 0 : inv.CreditAdjustment
                             }).FirstOrDefault();
            model.ExpenseVoucherDetailVM = _ExDetail;

            var _ExDetailList = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                                 where inv.Id == model.InvoiceId
                                 select new ExpenseVoucherDetailsVM
                                 {
                                     PartyId = inv.PartyId,
                                     WorkCodeId = inv.WorkCodeId,
                                     Amount = inv.TaxableAmount,
                                     PayableAmount = inv.GrossAmount,
                                     GrossAmount = inv.GrossAmount,
                                     IsActive = true,
                                     ITSection = 1,
                                     TDS = 0,
                                     TDSPercentage = 0,
                                     CGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                     CGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                     SGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                     SGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                     IGST = 0,
                                     IGSTPercentage = 0,
                                     EPF = 0,
                                     ESI = 0,
                                     EmployerPercent = 0,
                                     EmployerCommission = 0,
                                     Variation = 0,
                                     Compensation = 0,
                                     Allowance = 0,
                                     DebitAdjustment = inv.DebitAdjustment == null ? 0 : inv.DebitAdjustment,
                                     CreditAdjustment = inv.CreditAdjustment == null ? 0 : inv.CreditAdjustment
                                 }).ToList();
            model.ExpenseVoucherDetailList = _ExDetailList;

            var _project = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                            join party in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoicePartyDetail>() on inv.Id equals party.InvoiceRefId
                            let cfg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigType.ToUpper() == "ORDER_TYPE" && c.ConfigId == inv.BondTypeId)
                            where inv.Id == model.InvoiceId
                            select new ExpenseVoucherOrderDetailVM
                            {
                                ProjectId = inv.OrderId,
                                BondNo = inv.WorkRefCode,
                                ProjectName = inv.WorkDescription,
                                Description = inv.WorkDescription,
                                OrderTypeId = inv.BondTypeId,
                                OrderType = cfg != null ? cfg.ConfigValue : "OTHER",
                                PayAmount = inv.GrossAmount,
                                PartyId = inv.PartyId,
                                PartyCode = party.PartyCode,
                                PartyName = party.PartyName,
                                PartyAddress = party.PartyAddress,
                                BankName = party.BankName,
                                BranchAddress = party.BranchAddress,
                                IFSC = party.IFSC,
                                AccountNo = party.AccountNo,
                                MobileNo = party.MobileNo,
                                Email = party.Email,
                                PAN = party.PAN,
                                GSTNo = party.GSTNo,
                                IsActive = true
                            }).ToList();
            model.ExpenseVoucherOrderDetailList = _project;

            var _WorkCodeVM = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                               join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on inv.WorkCodeId equals wc.WorkId
                               let budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(x => x.WorkCodeId == inv.WorkCodeId)
                               where inv.Id == model.InvoiceId
                               select new ExpenseVoucherWorkCodeVM
                               {
                                   ID = 0,
                                   WorkCode = inv.WorkCodeId,
                                   WorkCodeId = wc.WorkCodeId,
                                   WorkCodeDescription = wc.WorkCodeDescription,
                                   ExpenseAmount = inv.GrossAmount,
                                   AccountCode = wc.LedgerId,
                                   WorkCodeBudget = budget != null ? budget.RevisedBudget : inv.GrossAmount,
                                   Balance = budget != null ? budget.EstimatedBudgetBalance : inv.GrossAmount,
                                   ProjectID = inv.OrderId,
                                   ProposedBudget = budget != null ? budget.ProposedBudget : inv.GrossAmount,
                                   RevisedBudget = budget != null ? budget.RevisedBudget : inv.GrossAmount,
                                   BudgetExpense = budget != null ? budget.BudgetExpense : inv.GrossAmount.Value,
                                   BudgetBalance = budget != null ? budget.BudgetBalance : inv.GrossAmount,
                                   EstimatedBudgetExpense = budget != null ? budget.EstimatedBudgetExpense : inv.GrossAmount,
                                   EstimatedBudgetBalance = budget != null ? budget.EstimatedBudgetBalance : inv.GrossAmount,
                                   IsActive = true
                               }).FirstOrDefault();
            model.ExpenseVoucherWorkCodeVM = _WorkCodeVM;

            var _workcode = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                             join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on inv.WorkCodeId equals wc.WorkId
                             let budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(x => x.WorkCodeId == inv.WorkCodeId)
                             where inv.Id == model.InvoiceId
                             select new ExpenseVoucherWorkDetailsRelationVM
                             {
                                 WorkCode = inv.WorkCodeId,
                                 WorkCodeId = wc.WorkCodeId,
                                 WorkCodeDescription = wc.WorkCodeDescription,
                                 ExpenseAmount = inv.GrossAmount,
                                 AccountCode = wc.LedgerId,
                                 WorkCodeBudget = budget != null ? budget.RevisedBudget : inv.GrossAmount,
                                 Balance = budget != null ? budget.EstimatedBudgetBalance : inv.GrossAmount,
                                 ProjectID = inv.OrderId,
                                 IsActive = true
                             }).ToList();
            model.ExpenseVoucherWorkCodeList = _workcode;

            return model;
        }

        private ExpenseVoucherViewModel GetWorkSupplyOrderInvoiceDetailByInvoiceCode(ExpenseVoucherViewModel model)
        {
            var _ExV = (from inv in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on inv.DepartmentId equals dept.DepartmentId
                        join dvsn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on inv.DivisionId equals dvsn.DivisionId
                        let confg = _fMSUnitOfWork.DbEntityContext.Set<ConfigurationMaster>().FirstOrDefault(c=>c.ConfigType.ToUpper() == "ORDER_TYPE" && c.ConfigId==inv.OrderTypeId)
                        where inv.OrderId == model.InvoiceId
                        select new ExpenseVoucherMasterVM
                        {
                            ReferenceVoucherCode = inv.OrderId,
                            BookingId = inv.OrderId,
                            PaymentTerm = 1,
                            InvoiceDate = inv.OrderDate,
                            ReferenceNumber = inv.InvoiceCode,
                            DepartmentId = inv.DepartmentId,
                            Department = dept.DepartmentName,
                            SubDepartmentId = inv.DivisionId,
                            SubDepartment = dvsn.DivisionName,
                            FYCode = inv.FinancialYearCode,
                            ContractorVendorCode = inv.PartyId,
                            PartyId = inv.PartyId,
                            Amount = inv.OrderAmount,
                            TotalGST = 0,
                            GrossAmount = inv.OrderAmount,
                            NetPayable = inv.OrderAmount,
                            ProjectOrderTypeId = inv.OrderTypeId,
                            VoucherTypeId = inv.OrderTypeId,
                            Description = inv.Description,
                            LedgerId = 1787,
                            TypeEntry = "PMS",
                            ProjectType = confg != null ? confg.ConfigValue : "OTHER"
                        }).FirstOrDefault();
            model.ExpenseVoucherMasterVM = _ExV;

            var _ExDetail = (from inv in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                             where inv.OrderId == model.InvoiceId
                             select new ExpenseVoucherDetailsVM
                             {
                                 PartyId = inv.PartyId,
                                 WorkCodeId = inv.WorkCodeId,
                                 Amount = inv.TaxableAmount,
                                 PayableAmount = inv.GrossAmount,
                                 GrossAmount = inv.GrossAmount,
                                 IsActive = true,
                                 ITSection = 1,
                                 TDS = 0,
                                 TDSPercentage = 0,
                                 CGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                 CGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                 SGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                 SGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                 IGST = 0,
                                 IGSTPercentage = 0,
                                 EPF = inv.EPFAmount > 0 ? inv.EPFAmount : 0,
                                 ESI = inv.ESIAmount > 0 ? inv.ESIAmount : 0,
                                 EmployerPercent = inv.CommisionRate == null ? 0 : inv.CommisionRate,
                                 EmployerCommission = inv.EmployerCommission == null ? 0 : inv.EmployerCommission,
                                 Variation = inv.VariationAmount == null ? 0 : inv.VariationAmount,
                                 Compensation = inv.Compensation == null ? 0: inv.Compensation,
                                 Allowance = inv.Allowance == null ? 0 : inv.Allowance,
                                 DebitAdjustment = inv.DebitAdjustment == null ? 0 : inv.DebitAdjustment,
                                 CreditAdjustment = inv.CreditAdjustment == null ? 0 : inv.CreditAdjustment
                             }).FirstOrDefault();
            model.ExpenseVoucherDetailVM = _ExDetail;

            var _ExDetailList = (from inv in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                             where inv.OrderId == model.InvoiceId
                             select new ExpenseVoucherDetailsVM
                             {
                                 PartyId = inv.PartyId,
                                 WorkCodeId = inv.WorkCodeId,
                                 Amount = inv.TaxableAmount,
                                 PayableAmount = inv.GrossAmount,
                                 GrossAmount = inv.GrossAmount,
                                 IsActive = true,
                                 ITSection = 1,
                                 TDS = 0,
                                 TDSPercentage = 0,
                                 CGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                 CGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                 SGST = inv.GSTAmount > 0 ? Math.Ceiling(inv.GSTAmount.Value / 2) : 0,
                                 SGSTPercentage = inv.GSTAmount > 0 ? 9 : 0,
                                 IGST = 0,
                                 IGSTPercentage = 0,
                                 EPF = inv.EPFAmount > 0 ? inv.EPFAmount : 0,
                                 ESI = inv.ESIAmount > 0 ? inv.ESIAmount : 0,
                                 EmployerPercent = inv.CommisionRate == null ? 0 : inv.CommisionRate,
                                 EmployerCommission = inv.EmployerCommission == null ? 0 : inv.EmployerCommission,
                                 Variation = inv.VariationAmount == null ? 0 : inv.VariationAmount,
                                 Compensation = inv.Compensation == null ? 0 : inv.Compensation,
                                 Allowance = inv.Allowance == null ? 0 : inv.Allowance,
                                 DebitAdjustment = inv.DebitAdjustment == null ? 0 : inv.DebitAdjustment,
                                 CreditAdjustment = inv.CreditAdjustment == null ? 0 : inv.CreditAdjustment
                             }).ToList();
            model.ExpenseVoucherDetailList = _ExDetailList;

            var _project = (from inv in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                            join party in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on inv.PartyId equals party.PartyId
                            let cfg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c=>c.ConfigType.ToUpper()=="ORDER_TYPE" && c.ConfigId==inv.OrderTypeId)
                            where inv.OrderId == model.InvoiceId
                            select new ExpenseVoucherOrderDetailVM
                            {
                                ProjectId = inv.OrderId,
                                BondNo = inv.SupplyOrderName,
                                ProjectName = inv.Description,
                                Description = inv.Description,
                                OrderTypeId = inv.OrderTypeId,
                                //OrderType = inv.OrderTypeId == 1 ? "WORK ORDER" : (inv.OrderTypeId == 2 ? "SUPPLY ORDER" : (inv.OrderTypeId == 7 ? "LABOUR PAYMENT" : (inv.OrderTypeId == 8 ? "PERSONAL IMPREST" : (inv.OrderTypeId == 9 ? "ELECTRICITY BILL" : "OTHER")))),
                                OrderType = cfg !=  null ? cfg.ConfigValue : "OTHER",
                                PayAmount = inv.OrderAmount,
                                PartyId = inv.PartyId,
                                PartyCode = party.PartyCode,
                                PartyName = party.PartyName,
                                PartyAddress = party.PartyAddress,
                                BankName = party.BankName,
                                BranchAddress = party.BranchName,
                                IFSC = party.IFSCode,
                                AccountNo = party.PartyAcno,
                                MobileNo = party.MobileNo,
                                Email = party.EmailId,
                                PAN = party.PanNo,
                                GSTNo = party.GSTNo,
                                IsActive = true
                            }).ToList();
            model.ExpenseVoucherOrderDetailList = _project;

            var _WorkCodeVM = (from inv in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                             join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on inv.WorkCodeId equals wc.WorkId
                             let budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(x => x.WorkCodeId == inv.WorkCodeId)
                             where inv.OrderId == model.InvoiceId
                             select new ExpenseVoucherWorkCodeVM
                             {
                                 WorkCode = inv.WorkCodeId,
                                 WorkCodeId = wc.WorkCodeId,
                                 WorkCodeDescription = wc.WorkCodeDescription,
                                 ExpenseAmount = inv.OrderAmount,
                                 AccountCode = wc.LedgerId,
                                 WorkCodeBudget = budget != null ? budget.RevisedBudget : inv.OrderAmount,
                                 Balance = budget != null ? budget.EstimatedBudgetBalance : inv.OrderAmount,
                                 ProjectID = inv.OrderId,
                                 ProposedBudget = budget != null ? budget.ProposedBudget : inv.OrderAmount,
                                 RevisedBudget = budget != null ? budget.RevisedBudget : inv.OrderAmount,
                                 BudgetExpense = budget != null ? budget.BudgetExpense : inv.OrderAmount.Value,
                                 BudgetBalance = budget != null ? budget.BudgetBalance : inv.OrderAmount,
                                 EstimatedBudgetExpense = budget != null ? budget.EstimatedBudgetExpense : inv.OrderAmount,
                                 EstimatedBudgetBalance = budget != null ? budget.EstimatedBudgetBalance : inv.OrderAmount,
                                 IsActive = true
                             }).FirstOrDefault();
            model.ExpenseVoucherWorkCodeVM = _WorkCodeVM;

            var _workcode = (from inv in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                             join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on inv.WorkCodeId equals wc.WorkId
                             let budget = _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(x => x.WorkCodeId == inv.WorkCodeId)
                             where inv.OrderId == model.InvoiceId
                             select new ExpenseVoucherWorkDetailsRelationVM
                             {
                                 WorkCode = inv.WorkCodeId,
                                 WorkCodeId = wc.WorkCodeId,
                                 WorkCodeDescription = wc.WorkCodeDescription,
                                 ExpenseAmount = inv.OrderAmount,
                                 AccountCode = wc.LedgerId,
                                 WorkCodeBudget = budget != null ? budget.RevisedBudget : inv.OrderAmount,
                                 Balance = budget != null ? budget.EstimatedBudgetBalance : inv.OrderAmount,
                                 ProjectID = inv.OrderId,
                                 IsActive = true
                             }).ToList();
            model.ExpenseVoucherWorkCodeList = _workcode;

            return model;
        }

        public DataSourceResult GetWorkSupplyOrderDetailAsDataSource(DataSourceRequest request, WorkSupplyOrderViewModel model)
        {
            var list = (from wso in _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>()
                        join dvn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on wso.DivisionId equals dvn.DivisionId
                        let wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == wso.WorkCodeId)
                        let cfg = _fMSUnitOfWork.DbEntityContext.Set<ConfigurationMaster>().FirstOrDefault(w => w.ConfigType=="ORDER_TYPE" && w.ConfigId == wso.OrderTypeId)
                        let pat = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(p => p.PartyId == wso.PartyId)
                        let crt = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(a => a.UserRefId.ToString() == wso.CreatedBy)
                        let apr = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(b => b.UserRefId == wso.ApproverId)
                        where (model.FinancialYearCode == null || wso.FinancialYearCode.Trim() == model.FinancialYearCode.Trim())
                        && (model.DivisionId == null || wso.DivisionId == model.DivisionId)
                        && (model.WorkCodeId == null || wso.WorkCodeId == model.WorkCodeId)
                        && (model.OrderTypeId == null || wso.OrderTypeId == model.OrderTypeId)
                        && (model.PartyId == null || wso.PartyId == model.PartyId)
                        select new WorkSupplyOrderViewModel
                        {
                            OrderId = wso.OrderId,
                            DepartmentId = wso.DepartmentId,
                            DivisionId = wso.DivisionId,//
                            Division = dvn.DivisionName,
                            WorkCodeId = wso.WorkCodeId,//
                            WorkCode = wc != null ? wc.WorkCodeId : "",
                            WorkCodeDescription = wc != null ? wc.WorkCodeDescription : "",
                            OrderTypeId = wso.OrderTypeId,//
                            //OrderType = wso.OrderTypeId == 1 ? "WORK ORDER" : (wso.OrderTypeId == 2 ? "SUPPLY ORDER" : "OTHER"),
                            OrderType = cfg.ConfigValue,
                            JobNo = wso.JobNo,
                            SupplyOrderName = wso.SupplyOrderName,
                            Description = wso.Description,
                            OrderDate = wso.OrderDate,
                            StartDate = wso.StartDate,
                            EndDate = wso.EndDate,
                            CompletionDate = wso.CompletionDate,
                            EstimatedAmount = wso.EstimatedAmount,
                            OrderAmount = wso.OrderAmount,
                            EMDAmount = wso.EMDAmount,
                            ESIAmount = wso.ESIAmount,
                            EPFAmount = wso.EPFAmount,
                            PartyId = wso.PartyId,//
                            PartyCode = pat != null ? pat.PartyCode : "",
                            PartyName = pat != null ? pat.PartyName : "",
                            ApproverI = wso.ApproverI,
                            ApproverII = wso.ApproverII,
                            ApproverIII = wso.ApproverIII,
                            IsActive = wso.IsActive,
                            StatusId = wso.StatusId,//
                            Status = wso.StatusId == 1 ? "INITIATED" : (wso.StatusId == 2 ? "APPROVED" : (wso.StatusId == 3 ? "REJECTED" : (wso.StatusId == 5 ? "PAID" : "CANCELLED"))),
                            ApproverId = wso.ApproverId,//
                            Approver = apr != null ? apr.FullName : "",
                            ApprovalDate = wso.ApprovalDate,
                            Remarks = wso.Remarks,
                            FinancialYearCode = wso.FinancialYearCode,
                            CreatedBy = crt != null ? crt.FullName : "",//
                            CreatedDate = wso.CreatedDate,
                            ModifiedBy = apr != null ? apr.FullName : "",//,
                            ModifiedDate = wso.ModifiedDate,
                            Requester = crt != null ? crt.FullName : "",//
                            InvoiceCode = wso.InvoiceCode,
                            SanctionBy = wso.SanctionBy,
                            SanctionOfficer = wso.SanctionOfficer,
                            SanctionDate = wso.SanctionDate,
                            GISurl = wso.GISurl,
                            BudgetAmount = wso.BudgetAmount,
                            BudgetBalance = wso.BudgetBalance,
                            TaxableAmount = wso.TaxableAmount,
                            GSTAmount = wso.GSTAmount,
                            GrossAmount = wso.GrossAmount
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetProjectInvoiceDetailAsDataSource(DataSourceRequest request, ProjectInvoiceViewModel model)
        {
            var list = (from invc in _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>()
                        join pinfo in _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>() on invc.ProjectId equals pinfo.ProjectId
                        join dvsn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on invc.DivisionId equals dvsn.DivisionId
                        join wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on invc.WorkCodeId equals wc.WorkId
                        join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on invc.PartyId equals pat.PartyId
                        let crt = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(a => a.UserRefId.ToString() == invc.CreatedBy)
                        let apr = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(b => b.UserRefId == invc.ApproverId)
                        where (model.FinancialYearCode == null || invc.FinancialYearCode.Trim() == model.FinancialYearCode.Trim())
                        && (model.DivisionId == null || invc.DivisionId == model.DivisionId)
                        && (model.WorkCodeId == null || invc.WorkCodeId == model.WorkCodeId)
                        && (model.PartyId == null || invc.PartyId == model.PartyId)
                        select new ProjectInvoiceViewModel
                        {
                            Id = invc.Id,
                            ProjectId = invc.ProjectId,
                            ContractBondNo = invc.ContractBondNo,
                            ProjectName = pinfo.ProjectName,
                            StartDate = pinfo.StartDate,
                            CompletionDate = pinfo.CompletionDate != null ? pinfo.CompletionDate : pinfo.EndDate,
                            DepartmentId = invc.DepartmentId,
                            DivisionId = invc.DivisionId,
                            Division = dvsn.DivisionName,
                            WorkCodeId = invc.WorkCodeId,
                            WorkCode = wc.WorkCodeId,
                            WorkCodeDescription = wc.WorkCodeDescription,
                            PartyId = invc.PartyId,
                            PartyCode = pat.PartyCode,
                            PartyName = pat.PartyName,
                            BankName = invc.BankName,
                            BranchAddress = invc.BranchAddress,
                            IFSC = invc.IFSC,
                            AccountNo = invc.AccountNo,
                            InvoiceNo = invc.InvoiceNo,
                            InvoiceDate = invc.InvoiceDate,
                            TotalUptodateAmount = invc.TotalUptodateAmount,
                            LastPaidAmount = invc.LastPaidAmount,
                            PayableAmount = invc.PayableAmount,
                            TaxableAmount = invc.TaxableAmount,
                            GSTAmount = invc.GSTAmount,
                            GrossAmount = invc.GrossAmount,
                            PermanentDeduction = invc.PermanentDeduction,
                            PermanentDeductionReason = invc.PermanentDeductionReason,
                            WithheldAmount = invc.WithheldAmount,
                            WithheldReason = invc.WithheldReason,
                            StatusId = invc.StatusId,//
                            Status = invc.StatusId == 1 ? "INITIATED" : (invc.StatusId == 2 ? "APPROVED" : (invc.StatusId == 3 ? "REJECTED" : (invc.StatusId == 5 ? "PAID" : "CANCELLED"))),
                            IsActive = invc.IsActive,
                            IsFinalBill = invc.IsFinalBill,
                            BillNo = invc.BillNo,
                            Description = invc.Description,
                            EntryDate = invc.EntryDate,
                            OriginatorId = invc.OriginatorId,
                            ApproverId = invc.ApproverId,//
                            Approver = apr != null ? apr.FullName : "",
                            ApprovalDate = invc.ApprovalDate,
                            ApproverRemarks = invc.ApproverRemarks,
                            CreatedBy = crt != null ? crt.FullName : "",//
                            CreatedDate = invc.CreatedDate,
                            ModifiedBy = invc.ModifiedBy,
                            ModifiedDate = invc.ModifiedDate,
                            BondTypeId = invc.BondTypeId,//
                            BondType = invc.BondTypeId == 1 ? "CONTRACT BOND" : "OTHER",
                            FinancialYearCode = invc.FinancialYearCode,
                            RefundTypeId = invc.RefundTypeId,//
                            RefundType = invc.RefundTypeId == 1 ? "WITHHELD" : (invc.InvoiceTypeId == 2 ? "EMD/SECURITY" : "EMD/SECURITY/WITHHELD"),
                            SecurityAmount = invc.SecurityAmount,
                            EMD = invc.EMD,
                            WithheldRefund = invc.WithheldRefund,
                            InvoiceCode = invc.InvoiceCode,
                            InvoiceTypeId = invc.InvoiceTypeId,
                            InvoiceType = invc.InvoiceTypeId == 1 ? "RUNNING BILL" : (invc.InvoiceTypeId == 2 ? "FINAL BILL" : "REFUND")
                        });

            return list?.ToDataSourceResult(request);
        }

        public WorkSupplyOrderViewModel SaveWorkSupplyOrder(WorkSupplyOrderViewModel model, HttpPostedFileBase tenderDocument, HttpPostedFileBase bOQDocument, HttpPostedFileBase orderDocument)
        {
            if (model.OrderId == 0)
            {
                //NomenclatureViewModel _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.ORDER_INVOICE);
                //var _VoucherNomenclature = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ExpenseVoucherCode);

                var _ExWSO = _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>().FirstOrDefault(x => x.OrderNo == model.OrderNo && x.DivisionId == model.DivisionId && x.OrderTypeId == model.OrderTypeId && x.FinancialYearCode.Trim() == model.FinancialYearCode.Trim());
                if(_ExWSO == null)
                {
                    NomenclatureViewModel _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.ORDER_INVOICE);
                    var _order = new WorkAndSupplyOrderInfo
                    {
                        DepartmentId = model.DepartmentId,
                        DivisionId = model.DivisionId,
                        WorkCodeId = model.WorkCodeId,
                        OrderTypeId = model.OrderTypeId,
                        InvoiceCode = _NomenclatureInfo.DocumentNo,
                        JobNo = model.JobNo,
                        SupplyOrderName = model.SupplyOrderName,
                        Description = model.Description,
                        OrderDate = model.OrderDate,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        CompletionDate = model.CompletionDate,
                        EstimatedAmount = model.EstimatedAmount,
                        VariationAmount = model.VariationAmount,
                        OrderAmount = model.OrderAmount,
                        EMDAmount = model.EMDAmount,
                        EPFAmount = model.EPFAmount,
                        ESIAmount = model.ESIAmount,
                        PartyId = model.PartyId,
                        ApproverI = model.ApproverI,
                        ApproverII = model.ApproverII,
                        ApproverIII = model.ApproverIII,
                        ApproverId = model.ApproverId,
                        ApprovalDate = DateTime.Now,
                        Remarks = "APPROVED",
                        IsActive = 1,
                        StatusId = 2,
                        FinancialYearCode = model.FinancialYearCode,
                        CreatedBy = _LoginUser.UserID.ToString(),
                        CreatedDate = DateTime.Now,
                        SanctionBy = model.SanctionBy,
                        SanctionOfficer = model.SanctionOfficer,
                        OrderCode = model.OrderCode,
                        OrderNo = model.OrderNo,
                        SanctionDate = model.SanctionDate,
                        GISurl = model.GISurl,
                        BudgetAmount = model.BudgetAmount,
                        BudgetBalance = model.BudgetBalance
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>().Add(_order);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.OrderId = _order.OrderId;
                    model.Status = "SUCCESS";
                    model.InvoiceCode = _order.InvoiceCode;

                    //string bondType = model.OrderTypeId == 2 ? "WORKORDER" : (model.OrderTypeId == 3 ? "SUPPLYORDER" : "OTHER");
                    //if (tenderDocument != null && tenderDocument.ContentLength > 0)
                    //{
                    //    UploadInvoiceDocument(bondType, model.OrderId.ToString(), model.OrderId.ToString(), "ETender", tenderDocument);
                    //}
                    //if (bOQDocument != null && bOQDocument.ContentLength > 0)
                    //{
                    //    UploadInvoiceDocument(bondType, model.OrderId.ToString(), model.OrderId.ToString(), "BOQ", bOQDocument);
                    //}
                    //if (orderDocument != null && orderDocument.ContentLength > 0)
                    //{
                    //    UploadInvoiceDocument(bondType, model.OrderId.ToString(), model.OrderId.ToString(), "Order", orderDocument);
                    //}
                }
                else
                {
                    model.Status = "EXIST";
                }
            }

            return model;
        }

        private void UploadInvoiceDocument(string bondType, string projectNo, string invoiceNo, string fileName, System.Web.HttpPostedFileBase docfile)
        {
            if (docfile != null && docfile.ContentLength > 0)
            {
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType));
                }
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo));
                }
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo));
                }
                else
                {
                    var dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo);

                    string[] fils = Directory.GetFiles(dirpath);
                    if (fils != null && fils.Count() > 0)
                    {
                        foreach (var fl in fils)
                        {
                            string[] fltype = fl.Split('.');
                            if (fltype[0] == fileName)
                            {
                                File.Delete(fl);
                            }
                        }
                    }
                }

                string extension = Path.GetExtension(docfile.FileName);
                var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo + "/" + fileName + extension);
                docfile.SaveAs(fileSavePath);
            }
        }

        public WorkSupplyOrderViewModel ValidateWorkSupplyOrder(WorkSupplyOrderViewModel model)
        {
            var _ExOrder = _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>().FirstOrDefault(x => x.OrderNo == model.OrderNo && x.DivisionId == model.DivisionId && x.FinancialYearCode.Trim()==model.FinancialYearCode.Trim());
            model.Status = (_ExOrder == null) ? "SUCCESS" : "EXIST";
            return model;
        }

        public DataSourceResult GetVoucherInvoiceMasterAsDataSource(DataSourceRequest request, VoucherInvoiceMasterVM model)
        {
            var list = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                        join dvn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on inv.DivisionId equals dvn.DivisionId
                        join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on inv.PartyId equals pat.PartyId
                        let wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w=>w.WorkId==inv.WorkCodeId)
                        let cfg = _fMSUnitOfWork.DbEntityContext.Set<PMSConfiguration>().FirstOrDefault(x => x.ConfigType.ToUpper() == "ORDER_TYPE" && x.ConfigId == inv.BondTypeId)
                        let exp = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(xp=>xp.ReferenceNumber.Trim()==inv.InvoiceCode.Trim())
                        where (model.FinancialYearCode == null || inv.FinancialYearCode.Trim()==model.FinancialYearCode.Trim())
                        && (model.DivisionId == null || inv.DivisionId == model.DivisionId)
                        && (model.PartyId == null || inv.PartyId == model.PartyId)
                        && (model.BondTypeId == null || inv.BondTypeId == model.BondTypeId)
                        && (model.InvoiceCode == null || inv.InvoiceCode.Contains(model.InvoiceCode))
                        select new VoucherInvoiceMasterVM
                        {
                            Id=inv.Id,
                            InvoiceRefId = inv.InvoiceRefId,
                            DivisionId = inv.DivisionId,
                            Division = dvn.DivisionName,
                            InvoiceCode = inv.InvoiceCode,
                            BondTypeId = inv.BondTypeId,
                            BondType = inv.BondTypeId == 1 ? "CONTRACT BOND" : (cfg != null ? cfg.ConfigValue : "OTHER"),
                            PartyCode = inv.PartyCode,
                            PartyId = inv.PartyId,
                            PartyName = pat.PartyName,
                            JobNo = inv.JobNo,
                            WorkRefCode = inv.WorkRefCode,
                            BondReferenceNo = inv.BondReferenceNo,
                            WorkDescription = inv.WorkDescription,
                            WorkCodeId = inv.WorkCodeId,
                            WorkCode = wc != null ? wc.WorkCodeId : null,
                            WorkCodeDescription = wc != null ? wc.WorkCodeDescription : null,
                            EstimatedAmount =inv.EstimatedAmount,
                            BondAmount = inv.BondAmount,
                            VariationAmount = inv.VariationAmount,
                            RevisedAmount = inv.RevisedAmount,
                            TaxableAmount = inv.TaxableAmount,
                            GSTAmount = inv.GSTAmount,
                            GrossAmount = inv.GrossAmount,
                            StartDate = inv.StartDate,
                            EndDate = inv.EndDate,
                            CompletionDate = inv.CompletionDate,
                            ExtensionDate = inv.ExtensionDate,
                            InvoiceNo = inv.InvoiceNo,
                            BillNo = inv.BillNo,
                            OrderNo = inv.OrderNo,
                            StatusId = inv.StatusId,
                            Status = "",
                            IsActive = inv.IsActive,
                            ProjectId = inv.ProjectId,
                            OrderId = inv.OrderId,
                            FinancialYearCode = inv.FinancialYearCode,
                            Narration = inv.Narration,
                            VoucherCode = inv.VoucherCode,
                            InvoiceDate = inv.InvoiceDate,
                            OrderDate = inv.OrderDate,
                            EMD = inv.EMD,
                            EPF = inv.EPF,
                            ESI = inv.ESI,
                            CommissionRate = inv.CommissionRate,
                            EmployerCommision = inv.EmployerCommision,
                            Compensation = inv.Compensation,
                            Allowance = inv.Allowance,
                            DebitAdjustment = inv.DebitAdjustment,
                            CreditAdjustment = inv.CreditAdjustment,
                            AdjustmentRemark = inv.AdjustmentRemark,
                            TotalPaidAmount = inv.TotalPaidAmount,
                            BalanceAmount = inv.BalanceAmount,
                            ExpVoucherId = exp != null ? exp.ReferenceVoucherCode : 0,
                            ExpVoucherNo = exp != null ? exp.ReferenceNumber : "",
                            ExpVoucherDate = exp != null ? exp.VoucherDate : null
                        });
            return list?.ToDataSourceResult(request);
        }

        public VoucherInvoiceMasterVM SaveVoucherInvoiceMaster(VoucherInvoiceMasterVM inv, HttpPostedFileBase billDocument)
        {
            if(!string.IsNullOrEmpty(inv.ActionType) && inv.ActionType == "SAVESTATUS" && inv.Id > 0)
            {
                inv = SaveVoucherInvoiceStatus(inv);
            }
            else
            {
                var _ExInvoice = _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>().FirstOrDefault(i => i.Id == inv.Id);
                if (_ExInvoice == null)
                {
                    //NomenclatureViewModel _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.VOUCHER_INVOICE);
                    NomenclatureViewModel _NomenclatureInfo = _fmsSetupService.GetDocumentCodeByModuleName(FMSConstant.NAMING_VOUCHER_INVOICE);
                    var _WC = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == FMSConstant.ADMIN_EXPENSE_BUDGET_ID);
                    var _invoice = new VoucherInvoiceMaster
                    {
                        Id = inv.Id,
                        InvoiceRefId = _NomenclatureInfo.CurrentNo, //inv.InvoiceRefId,
                        InvoiceCode = _NomenclatureInfo.DocumentNo, //inv.InvoiceCode,
                        BondTypeId = inv.BondTypeId,
                        DivisionId = inv.DivisionId,
                        PartyCode = inv.PartyCode,
                        PartyId = inv.PartyId,
                        JobNo = inv.JobNo,
                        WorkRefCode = inv.WorkRefCode,
                        BondReferenceNo = inv.BondReferenceNo,
                        WorkDescription = inv.WorkDescription,
                        WorkCodeId = (inv.WorkCodeId != null && inv.WorkCodeId > 0) ? inv.WorkCodeId : _WC.WorkId,
                        EstimatedAmount = inv.EstimatedAmount,
                        BondAmount = inv.BondAmount,
                        VariationAmount = inv.VariationAmount,
                        RevisedAmount = inv.RevisedAmount,
                        TaxableAmount = inv.TaxableAmount,
                        GSTAmount = inv.GSTAmount,
                        GrossAmount = inv.GrossAmount,
                        StartDate = inv.StartDate,
                        EndDate = inv.EndDate,
                        CompletionDate = inv.CompletionDate,
                        ExtensionDate = inv.ExtensionDate,
                        InvoiceNo = inv.InvoiceNo,
                        BillNo = inv.BillNo,
                        OrderNo = inv.OrderNo,
                        StatusId = inv.StatusId,
                        IsActive = inv.IsActive,
                        ProjectId = inv.ProjectId,
                        OrderId = inv.OrderId,
                        FinancialYearCode = inv.FinancialYearCode,
                        SanctionOfficer = inv.SanctionOfficer,
                        OfficerName = inv.OfficerName,
                        Narration = inv.Narration,
                        OrderDate = inv.OrderDate,
                        InvoiceDate = inv.InvoiceDate,
                        DivisionRegisterNo = inv.DivisionRegisterNo,
                        EMD = inv.EMD,
                        EPF = inv.EPF,
                        ESI = inv.ESI,
                        CommissionRate = inv.CommissionRate,
                        EmployerCommision = inv.EmployerCommision,
                        ApproverId = inv.ApproverId,
                        BudgetAmount = inv.RevisedBudget,
                        BudgetBalance = inv.BudgetBalance,
                        EstimatedBalance = inv.EstimatedBalance,
                        Compensation = inv.Compensation,
                        Allowance = inv.Allowance,
                        DebitAdjustment = inv.DebitAdjustment,
                        CreditAdjustment = inv.CreditAdjustment,
                        AdjustmentRemark = inv.AdjustmentRemark,
                        TotalPaidAmount = inv.TotalPaidAmount,
                        BalanceAmount = inv.BalanceAmount,
                        CreatedBy = _LoginUser.UserID,
                        CreatedDate = DateTime.Now
                    };

                    _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>().Add(_invoice);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();

                    int _InvoiceId = _invoice.Id;
                    inv.InvoiceRefId = _invoice.InvoiceRefId;
                    inv.InvoiceCode = _invoice.InvoiceCode;

                    if(inv.InvoicePartyList != null && inv.InvoicePartyList.Count > 0)
                    {
                        var _InvPartyList = new List<VoucherInvoicePartyDetail>();
                        foreach(var data in inv.InvoicePartyList)
                        {
                            var _party = new VoucherInvoicePartyDetail
                            {
                                InvoiceRefId = _InvoiceId,
                                InvoiceCode = inv.InvoiceCode,
                                PartyId = data.PartyId,
                                PartyName = data.PartyName,
                                PartyCode = data.PartyCode,
                                PartyAddress = data.PartyAddress,
                                BankName = data.BankName,
                                BranchAddress = data.BranchAddress,
                                IFSC = data.IFSC,
                                AccountNo = data.AccountNo,
                                MobileNo = data.MobileNo,
                                Email = data.Email,
                                PAN = data.PAN,
                                GSTNo = data.GSTNo,
                                PayAmount = data.PayAmount,
                                Description = data.Description,
                                Remarks = data.Remarks,
                                IsActive = true,
                                CreatedBy = _LoginUser.UserID,
                                CreatedOn = DateTime.Now
                            };
                            _InvPartyList.Add(_party);
                        }
                        _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoicePartyDetail>().AddRange(_InvPartyList);
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                    else
                    {
                        var _ExParty = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(x => x.PartyId == inv.PartyId);
                        var _party = new VoucherInvoicePartyDetail
                        {
                            InvoiceRefId = _InvoiceId,
                            InvoiceCode = inv.InvoiceCode,
                            PartyId = inv.PartyId,
                            PartyName = _ExParty.PartyName,
                            PartyCode = _ExParty.PartyCode,
                            PartyAddress = _ExParty.PartyAddress,
                            BankName = _ExParty.BankName,
                            BranchAddress = _ExParty.BranchName,
                            IFSC = _ExParty.IFSCode,
                            AccountNo = _ExParty.PartyAcno,
                            MobileNo = _ExParty.MobileNo,
                            Email = _ExParty.EmailId,
                            PAN = _ExParty.PanNo,
                            GSTNo = _ExParty.GSTNo,
                            PayAmount = inv.GrossAmount,
                            Description = inv.WorkDescription,
                            //Remarks = inv.Remarks,
                            IsActive = true,
                            CreatedBy = _LoginUser.UserID,
                            CreatedOn = DateTime.Now
                        };

                        _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoicePartyDetail>().Add(_party);
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }

                    var _cfgMaster = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x => x.ConfigType == "ORDER_TYPE" && x.ConfigId == inv.BondTypeId);
                    if (billDocument != null && billDocument.ContentLength > 0)
                    {
                        //UploadInvoiceDocument(bondType, model.OrderId.ToString(), model.OrderId.ToString(), "Order", billDocument);

                        if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "INVOICE" + "/" + _InvoiceId.ToString())))
                        {
                            Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "INVOICE" + "/" + _InvoiceId.ToString()));
                        }

                        var fileName = "Invoice"; //_cfgMaster.ConfigValue;
                        var dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "INVOICE" + "/" + _InvoiceId.ToString());

                        string[] fils = Directory.GetFiles(dirpath);
                        if (fils != null && fils.Count() > 0)
                        {
                            foreach (var fl in fils)
                            {
                                string[] fltype = fl.Split('.');
                                if (fltype[0] == fileName)
                                {
                                    File.Delete(fl);
                                }
                            }
                        }

                        string extension = Path.GetExtension(billDocument.FileName);
                        var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "INVOICE" + "/" + _InvoiceId.ToString() + "/" + fileName + extension);
                        billDocument.SaveAs(fileSavePath);
                    }

                    //update PMS for Work and supply Order
                    SaveInvoiceWorkSupplyOrder(inv);

                    inv.Status = "SUCCESS";
                    inv.Message = "Invoice Code: "+ inv.InvoiceCode + ", Info saved successfully, ";
                }
                else
                {
                    inv.Status = "FAILED";
                    inv.Message = "Provider failed to save Invoice Info.";
                }
            }
            
            return inv;
        }

        private void SaveInvoiceWorkSupplyOrder(VoucherInvoiceMasterVM model)
        {
            var _ExWSO = _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>().FirstOrDefault(x => x.InvoiceCode.Trim() == model.InvoiceCode.Trim() && x.FinancialYearCode.Trim() == model.FinancialYearCode.Trim());
            var _WC = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == FMSConstant.ADMIN_EXPENSE_BUDGET_ID);
            if (_ExWSO == null)
            {
                var _order = new WorkAndSupplyOrderInfo
                {
                    DepartmentId = model.DepartmentId,
                    DivisionId = model.DivisionId,
                    WorkCodeId = (model.WorkCodeId != null && model.WorkCodeId > 0) ? model.WorkCodeId : _WC.WorkId,
                    OrderTypeId = model.BondTypeId,
                    InvoiceCode = model.InvoiceCode,
                    JobNo = model.JobNo,
                    SupplyOrderName = model.WorkRefCode,
                    Description = model.WorkDescription,
                    OrderDate = model.OrderDate,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    CompletionDate = model.CompletionDate,
                    EstimatedAmount = model.EstimatedAmount,
                    VariationAmount = model.VariationAmount,
                    OrderAmount = model.BondAmount,
                    TaxableAmount = model.TaxableAmount,
                    GSTAmount = model.GSTAmount,
                    GrossAmount = model.GrossAmount,
                    PartyId = model.PartyId,
                    ApproverI = model.OfficerName,
                    //ApproverII = model.ApproverII,
                    //ApproverIII = model.ApproverIII,
                    ApproverId = _LoginUser.UserID,
                    ApprovalDate = DateTime.Now,
                    Remarks = "APPROVED",
                    IsActive = 1,
                    StatusId = 2,
                    FinancialYearCode = model.FinancialYearCode,
                    CreatedBy = _LoginUser.UserID.ToString(),
                    CreatedDate = DateTime.Now,
                    SanctionBy = model.SanctionOfficer,
                    SanctionOfficer = model.OfficerName,
                    OrderCode = model.WorkRefCode,
                    OrderNo = model.OrderNo,
                    SanctionDate = model.OrderDate,
                    //GISurl = model.GISurl,
                    BudgetAmount = model.RevisedBudget,
                    BudgetBalance = model.EstimatedBalance,
                    OrderFYCode = model.FinancialYearCode,
                    CommisionRate = model.CommissionRate,
                    EmployerCommission = model.EmployerCommision,
                    Compensation = model.Compensation,
                    Allowance = model.Allowance,
                    DebitAdjustment = model.DebitAdjustment,
                    CreditAdjustment = model.CreditAdjustment,
                    AdjustmentRemark = model.AdjustmentRemark
                };
                _fMSUnitOfWork.DbEntityContext.Set<WorkAndSupplyOrderInfo>().Add(_order);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.OrderId = _order.OrderId;
                model.Status = "SUCCESS";
                model.InvoiceCode = _order.InvoiceCode;
            }
        }

        private VoucherInvoiceMasterVM SaveVoucherInvoiceStatus(VoucherInvoiceMasterVM inv)
        {
            if(inv.Id > 0)
            {
                var _ExInvoice = _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>().FirstOrDefault(i => i.Id == inv.Id);
                if(_ExInvoice != null)
                {
                    _ExInvoice.StatusId = inv.StatusId;
                    _ExInvoice.ModifiedBy = _LoginUser.UserID;
                    _ExInvoice.ModifiedDate = DateTime.Now;

                    _fMSUnitOfWork.DbEntityContext.SaveChanges();

                    inv.Status = "SUCCESS";
                    inv.Message = "Invoice Info saved successfully.";
                }
                else
                {
                    inv.Status = "FAILED";
                    inv.Message = "Invoice doesn't exist.";
                }
            }
            else
            {
                inv.Status = "FAILED";
                inv.Message = "Provider failed to update info.";
            }
            return inv;
        }

        public VoucherInvoiceMasterVM GetVoucherInvoiceMasterById(VoucherInvoiceMasterVM model)
        {
            var _Invoice = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                        join dvn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on inv.DivisionId equals dvn.DivisionId
                        join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on inv.PartyId equals pat.PartyId
                        let wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == inv.WorkCodeId)
                        let cfg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x => x.ConfigType.ToUpper() == FMSConstant.CONFIG_ORDER_TYPE.ToUpper() && x.ConfigId == inv.BondTypeId)
                        let usr = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(u=>u.UserRefId==inv.ApproverId)
                        where inv.Id==model.Id
                        select new VoucherInvoiceMasterVM
                        {
                            Id = inv.Id,
                            InvoiceRefId = inv.InvoiceRefId,
                            DivisionId = inv.DivisionId,
                            Division = dvn.DivisionName,
                            DivisionCode = dvn.DivisionCode,
                            InvoiceCode = inv.InvoiceCode,
                            BondTypeId = inv.BondTypeId,
                            BondType = inv.BondTypeId == 1 ? "CONTRACT BOND" : (cfg != null ? cfg.ConfigValue : "OTHER"),
                            InvoiceRefCode = inv.BondTypeId == 1 ? "CB" : (cfg != null ? cfg.ConfigCode : "OTHER"),
                            PartyCode = inv.PartyCode,
                            PartyId = inv.PartyId,
                            PartyName = pat.PartyName,
                            JobNo = inv.JobNo,
                            WorkRefCode = inv.WorkRefCode,
                            BondReferenceNo = inv.BondReferenceNo,
                            WorkDescription = inv.WorkDescription,
                            WorkCodeId = inv.WorkCodeId,
                            WorkCode = wc != null ? wc.WorkCodeId : null,
                            WorkCodeDescription = wc != null ? wc.WorkCodeDescription : null,
                            EstimatedAmount = inv.EstimatedAmount,
                            BondAmount = inv.BondAmount,
                            VariationAmount = inv.VariationAmount,
                            RevisedAmount = inv.RevisedAmount,
                            TaxableAmount = inv.TaxableAmount,
                            GSTAmount = inv.GSTAmount,
                            GrossAmount = inv.GrossAmount,
                            StartDate = inv.StartDate,
                            EndDate = inv.EndDate,
                            CompletionDate = inv.CompletionDate,
                            ExtensionDate = inv.ExtensionDate,
                            InvoiceNo = inv.InvoiceNo,
                            BillNo = inv.BillNo,
                            OrderNo = inv.OrderNo,
                            DivisionRegisterNo = inv.DivisionRegisterNo,
                            StatusId = inv.StatusId,
                            Status = inv.StatusId == 1 ? "APPROVED" : "",
                            IsActive = inv.IsActive,
                            ProjectId = inv.ProjectId,
                            OrderId = inv.OrderId,
                            FinancialYearCode = inv.FinancialYearCode,
                            SanctionOfficer = inv.SanctionOfficer,
                            OfficerName = inv.OfficerName,
                            Narration = inv.Narration,
                            BankName = pat.BankName,
                            BranchAddress = pat.BranchName,
                            IFSC = pat.IFSCode,
                            AccountNo = pat.PartyAcno,
                            MobileNo = pat.MobileNo,
                            Email = pat.EmailId,
                            InvoiceDate = inv.InvoiceDate,
                            OrderDate = inv.OrderDate,
                            EMD = inv.EMD,
                            EPF = inv.EPF,
                            ESI = inv.ESI,
                            CommissionRate = inv.CommissionRate,
                            EmployerCommision = inv.EmployerCommision,
                            ApproverId = inv.ApproverId,
                            Approver = usr != null ? usr.FullName : "",
                            BudgetAmount = inv.BudgetAmount,
                            RevisedBudget = inv.BudgetAmount,
                            BudgetBalance = inv.BudgetBalance,
                            EstimatedBalance = inv.EstimatedBalance,
                            Compensation = inv.Compensation,
                            Allowance = inv.Allowance,
                            DebitAdjustment = inv.DebitAdjustment,
                            CreditAdjustment = inv.CreditAdjustment,
                            AdjustmentRemark = inv.AdjustmentRemark,
                            TotalPaidAmount = inv.TotalPaidAmount,
                            BalanceAmount = inv.BalanceAmount,
                            UserRefId = _LoginUser.UserID
                        }).FirstOrDefault();
            if(_Invoice != null)
            {
                var _ExParty = (from _party in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoicePartyDetail>()
                                where _party.InvoiceRefId == _Invoice.Id && _party.IsActive == true
                                select new VoucherInvoicePartyDetailVM
                                {
                                    Id = _party.Id,
                                    InvoiceRefId = _party.InvoiceRefId,
                                    InvoiceCode = _party.InvoiceCode,
                                    PartyId = _party.PartyId,
                                    PartyCode = _party.PartyCode,
                                    PartyName = _party.PartyName,
                                    PartyAddress = _party.PartyAddress,
                                    BankName = _party.BankName,
                                    BranchAddress = _party.BranchAddress,
                                    IFSC = _party.IFSC,
                                    AccountNo = _party.AccountNo,
                                    MobileNo = _party.MobileNo,
                                    Email = _party.Email,
                                    PAN = _party.PAN,
                                    GSTNo = _party.GSTNo,
                                    PayAmount = _party.PayAmount,
                                    Description = _party.Description,
                                    Remarks = _party.Remarks,
                                    UserRefId = _LoginUser.UserID
                                }).ToList();
                if(_ExParty != null)
                {
                    _Invoice.InvoicePartyList = _ExParty;
                }
            }
            return _Invoice;
        }

        public DataSourceResult GetReversalPaymentVoucherAsDataSource(DataSourceRequest request, PaymentVoucherReversalVM model)
        {
            var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>()
                        from q in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == p.DivisionId).DefaultIfEmpty()
                        from r in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().Where(x => x.DepartmentId == p.DepartmentId).DefaultIfEmpty()
                        from t in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(c => c.PartyId == p.PartyId).DefaultIfEmpty()
                        where (model.FinancialYear == null || p.FinancialYear == model.FinancialYear)
                        select new PaymentVoucherReversalVM
                        {
                            VoucherCode = p.VoucherCode,
                            VoucherNumber = p.VoucherNumber,
                            VoucherDate = p.VoucherDate,
                            DepartmentId = p.DepartmentId,
                            Department = r == null ? string.Empty : r.DepartmentName,
                            DivisionId = p.DivisionId,
                            Division = q == null ? string.Empty : q.DivisionName,
                            TaxableAmount = p.TaxableAmount,
                            GSTAmount = p.GSTAmount,
                            TDSAmount = p.TDSAmount,
                            GrossAmount = p.GrossAmount,
                            DeductionAmount = p.DeductionAmount,
                            PayableAmount = p.PayableAmount,
                            LedgerId = p.LedgerId,
                            LedgerName = "",
                            PartyId = p.PartyId,
                            PartyCode = t.PartyCode,
                            PartyName = t.PartyName,
                            PartyAddress = t.PartyAddress,
                            BankName = t.BankName,
                            BranchAddress = t.BranchName,
                            IFSC = t.IFSCode,
                            AccountNo = t.PartyAcno,
                            Description = p.Description,
                            IsActive = p.IsActive,
                            ReferenceNo = p.ReferenceNo,
                            ReVoucherCode = p.ReVoucherCode,
                            ReVoucherNo = p.ReVoucherNo,
                            ExVoucherCode = p.ExVoucherCode,
                            ExVoucherNo = p.ExVoucherNo,
                            PyVoucherCode = p.PyVoucherCode,
                            PyVoucherNo = p.PyVoucherNo,
                            StatusId = p.StatusId,
                            Status = "",
                            ApprovedBy = p.ApprovedBy,
                            Approver = "",
                            ApproverRemarks = p.ApproverRemarks,
                            Narration = p.Narration,
                            FinancialYear = p.FinancialYear,
                            DivisionRegisterNo = p.DivisionRegisterNo,
                            CentralAccountRegNo = p.CentralAccountRegNo,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn
                        });
            return data.ToDataSourceResult(request);
        }

        public PaymentVoucherReversalVM SavePaymentVoucherReversal(PaymentVoucherReversalVM model)
        {
            var _ExReversal = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>().FirstOrDefault(x => x.VoucherCode == model.VoucherCode);            
            if (_ExReversal != null)
            {
                _ExReversal.DepartmentId = model.DepartmentId;
                _ExReversal.DivisionId = model.DivisionId;
                _ExReversal.TaxableAmount = model.TaxableAmount;
                _ExReversal.GSTAmount = model.GSTAmount;
                _ExReversal.TDSAmount = model.TDSAmount;
                _ExReversal.GrossAmount = model.GrossAmount;
                _ExReversal.DeductionAmount = model.DeductionAmount;
                _ExReversal.PayableAmount = model.PayableAmount;
                _ExReversal.LedgerId = model.LedgerId;
                _ExReversal.PartyId = model.PartyId;
                _ExReversal.PartyCode = model.PartyCode;
                _ExReversal.PartyName = model.PartyName;
                _ExReversal.PartyAddress = model.PartyAddress;
                _ExReversal.BankName = model.BankName;
                _ExReversal.BranchAddress = model.BranchAddress;
                _ExReversal.IFSC = model.IFSC;
                _ExReversal.AccountNo = model.AccountNo;
                _ExReversal.Description = model.Description;
                _ExReversal.IsActive = true;
                _ExReversal.ReferenceNo = model.ReferenceNo;
                _ExReversal.ReVoucherCode = model.ReVoucherCode;
                _ExReversal.ReVoucherNo = model.ReVoucherNo;
                _ExReversal.ExVoucherCode = model.ExVoucherCode;
                _ExReversal.ExVoucherNo = model.ExVoucherNo;
                _ExReversal.PyVoucherCode = model.PyVoucherCode;
                _ExReversal.PyVoucherNo = model.PyVoucherNo;
                _ExReversal.ChequeNo = model.ChequeNo;
                _ExReversal.LockId = model.LockId;
                _ExReversal.StatusId = 1;
                _ExReversal.ApprovedBy = model.ApprovedBy;
                _ExReversal.ApproverRemarks = model.ApproverRemarks;
                _ExReversal.Narration = model.Narration;
                _ExReversal.FinancialYear = model.FinancialYear;
                _ExReversal.DivisionRegisterNo = model.DivisionRegisterNo;
                _ExReversal.CentralAccountRegNo = model.CentralAccountRegNo;
                _ExReversal.ModifiedBy = _LoginUser.UserID;
                _ExReversal.ModifiedOn = DateTime.Now;
                
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.Message = "SUCCESS";
            }
            else
            {
                var _ExExpVoucher = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>().FirstOrDefault(x => x.ExVoucherCode == model.ExVoucherCode);
                if(_ExExpVoucher == null)
                {
                    //#region Get Voucher Number By Module
                    //if (voucher.ExpenseVoucherMasterVM.ApprovedBy == null)
                    //{
                    //    var _VoucherNomenclature = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ExpenseVoucherCode);
                    //    if (_VoucherNomenclature != null && !string.IsNullOrEmpty(_VoucherNomenclature.DocumentNumber))
                    //    {
                    //        voucher.ExpenseVoucherMasterVM.VoucherNumber = _VoucherNomenclature.DocumentNumber;
                    //        _VoucherNomenclature.DocCurrNo++;
                    //        var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(_VoucherNomenclature);
                    //        _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, _LoginUser.UserID);
                    //    }
                    //}
                    //#endregion
                    var _Nomenclature = _fmsSetupService.GetNamingConventionCodeByModuleName(FMSConstant.NAMING_REVERSAL_PAYMENT);
                    var _reversal = new PaymentVoucherReversal
                    {
                        VoucherNumber = _Nomenclature.DocumentNo,
                        VoucherDate = DateTime.Now,
                        DepartmentId = model.DepartmentId,
                        DivisionId = model.DivisionId,
                        TaxableAmount = model.TaxableAmount,
                        GSTAmount = model.GSTAmount,
                        TDSAmount = model.TDSAmount,
                        GrossAmount = model.GrossAmount,
                        DeductionAmount = model.DeductionAmount,
                        PayableAmount = model.PayableAmount,
                        LedgerId = model.LedgerId,
                        PartyId = model.PartyId,
                        PartyCode = model.PartyCode,
                        PartyName = model.PartyName,
                        PartyAddress = model.PartyAddress,
                        BankName = model.BankName,
                        BranchAddress = model.BranchAddress,
                        IFSC = model.IFSC,
                        AccountNo = model.AccountNo,
                        Description = model.Description,
                        IsActive = true,
                        ReferenceNo = model.ReferenceNo,
                        ReVoucherCode = model.ReVoucherCode,
                        ReVoucherNo = model.ReVoucherNo,
                        ExVoucherCode = model.ExVoucherCode,
                        ExVoucherNo = model.ExVoucherNo,
                        PyVoucherCode = model.PyVoucherCode,
                        PyVoucherNo = model.PyVoucherNo,
                        ChequeNo = model.ChequeNo,
                        LockId = model.LockId,
                        StatusId = 1,
                        ApprovedBy = model.ApprovedBy,
                        ApproverRemarks = model.ApproverRemarks,
                        Narration = model.Narration,
                        FinancialYear = model.FinancialYear,
                        DivisionRegisterNo = model.DivisionRegisterNo,
                        CentralAccountRegNo = model.CentralAccountRegNo,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>().Add(_reversal);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.Message = "SUCCESS";
                }
                else
                {
                    model.Message = "FAILED";
                }
            }
            return model;
        }

        public PaymentVoucherReversalVM GetPaymentReversalInfoByVoucherCode(PaymentVoucherReversalVM model)
        {
            var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>()
                        join q in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on p.DivisionId equals q.DivisionId
                        join r in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on p.DepartmentId equals r.DepartmentId
                        let a = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(x=>x.UserRefId == p.ApprovedBy)
                        let ex = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(x => x.VoucherCode == p.ExVoucherCode)
                        let py = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(x => x.VoucherCode == p.PyVoucherCode)
                        where p.VoucherCode == model.VoucherCode
                        select new PaymentVoucherReversalVM
                        {
                            VoucherCode = p.VoucherCode,
                            VoucherNumber = p.VoucherNumber,
                            VoucherDate = p.VoucherDate,
                            DepartmentId = p.DepartmentId,
                            Department = r == null ? string.Empty : r.DepartmentName,
                            DivisionId = p.DivisionId,
                            Division = q == null ? string.Empty : q.DivisionName,
                            TaxableAmount = p.TaxableAmount,
                            GSTAmount = p.GSTAmount,
                            TDSAmount = p.TDSAmount,
                            GrossAmount = p.GrossAmount,
                            DeductionAmount = p.DeductionAmount,
                            PayableAmount = p.PayableAmount,
                            LedgerId = p.LedgerId,
                            LedgerName = "",
                            PartyId = p.PartyId,
                            PartyCode = p.PartyCode,
                            PartyName = p.PartyName,
                            PartyAddress = p.PartyAddress,
                            BankName = p.BankName,
                            BranchAddress = p.BranchAddress,
                            IFSC = p.IFSC,
                            AccountNo = p.AccountNo,
                            Description = p.Description,
                            IsActive = p.IsActive,
                            ReferenceNo = p.ReferenceNo,
                            ReVoucherCode = p.ReVoucherCode,
                            ReVoucherNo = p.ReVoucherNo,
                            ExVoucherCode = p.ExVoucherCode,
                            ExVoucherNo = p.ExVoucherNo,
                            ExVoucherDate = ex.VoucherDate,
                            PyVoucherCode = p.PyVoucherCode,
                            PyVoucherNo = p.PyVoucherNo,
                            PyVoucherDate = py.VoucherDate,
                            ChequeNo = p.ChequeNo,
                            LockId = p.LockId,
                            StatusId = p.StatusId,
                            Status = p.StatusId == 1 ? "APPROVED" : (p.StatusId == 2 ?"WAITING FOR APPROVAL" : "REJECTED"),
                            ApprovedBy = p.ApprovedBy,
                            Approver = a.FullName,
                            ApproverRemarks = p.ApproverRemarks,
                            Narration = p.Narration,
                            FinancialYear = p.FinancialYear,
                            DivisionRegisterNo = p.DivisionRegisterNo,
                            CentralAccountRegNo = p.CentralAccountRegNo,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOn = p.ModifiedOn
                        }).FirstOrDefault();
            return data;
        }

        public PaymentVoucherReversalVM GetPaymentVoucherDetailForReversalByVoucherCode(PaymentVoucherReversalVM model)
        {
            var data = (from p in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                        join q in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on p.SubDepartmentId equals q.DivisionId
                        join r in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on p.DepartmentId equals r.DepartmentId
                        join t in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on p.PartyId equals t.PartyId
                        where p.VoucherCode == model.ExVoucherCode
                        select new PaymentVoucherReversalVM
                        {
                            VoucherCode = 0,
                            VoucherNumber = null,
                            VoucherDate = null,
                            ExVoucherCode = p.VoucherCode,
                            ExVoucherNo = p.VoucherNumber,
                            ExVoucherDate = p.VoucherDate,
                            DepartmentId = p.DepartmentId,
                            Department = r == null ? string.Empty : r.DepartmentName,
                            DivisionId = p.SubDepartmentId,
                            Division = q == null ? string.Empty : q.DivisionName,
                            TaxableAmount = p.Amount,
                            GSTAmount = p.TotalGST,
                            TDSAmount = p.TDSTotal,
                            GrossAmount = p.Amount,
                            DeductionAmount = p.OtherDeductionTotal,
                            PayableAmount = p.NetPayable,
                            LedgerId = p.LedgerId,
                            PartyId = p.PartyId,
                            PartyCode = t.PartyCode,
                            PartyName = t.PartyName,
                            PartyAddress = t.PartyAddress,
                            BankName = t.BankName,
                            BranchAddress = t.BranchName,
                            IFSC = t.IFSCode,
                            AccountNo = t.PartyAcno,
                            IsActive = p.IsActive,
                            ReferenceNo = p.ReferenceNumber,
                            DivisionRegisterNo = p.DivisionRegisterNo,
                            CentralAccountRegNo = p.CentralAccountRegisterNo,
                            FinancialYear = p.FYCode
                        }).FirstOrDefault();
            if(data != null)
            {
                var _ExPyDetail = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(x => x.IsActive == true && x.ExpenseVoucherCode == data.ExVoucherCode);
                if(_ExPyDetail != null)
                {
                    var _ExPayMaster = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(x => x.IsActive == true && x.VoucherCode == _ExPyDetail.VoucherCode);
                    if(_ExPayMaster != null)
                    {
                        data.PyVoucherCode = _ExPayMaster.VoucherCode;
                        data.PyVoucherNo = _ExPayMaster.VoucherNumber;
                        data.PyVoucherDate = _ExPayMaster.VoucherDate;
                        if(_ExPayMaster.ModeOfPaymentCode == 31)
                        {
                            var _CIR = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(x => x.ID == _ExPayMaster.LockID);
                            data.ChequeNo = _CIR.ChequeNumber;
                            data.LockId = _CIR.LockID;
                        }
                        else
                        {
                            data.ChequeNo = _ExPayMaster.ChequeNumber;
                        }
                    }
                }
            }
            return data;
        }

        public DataSourceResult GetTDSTypeListAsDataSource(DataSourceRequest request, TDSTypeMasterVM model)
        {
            var list = (from tds in _fMSUnitOfWork.DbEntityContext.Set<TDSTypeMaster>()
                        where tds.IsActive == true
                        select new TDSTypeMasterVM
                        {
                            Id = tds.Id,
                            SectionId = tds.SectionId,
                            SectionCode = tds.SectionCode,
                            Description = tds.Description,
                            TDSRate = tds.TDSRate,
                            IsActive = tds.IsActive
                        });
            return list?.ToDataSourceResult(request);
        }
    }
}
