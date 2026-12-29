
using Dapper;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Data.Entity;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;

namespace NST.Noida.ERP.FMS.Service
{
    public class FMSReportService : FMSService, IFMSReportService
    {
        #region Trial Balance

        public List<TrialBalanceLedgerWiseVM> CallSPTrialBalanceLedgerWiseAsOnDate(object[] parameters)
        {
            string spQuery = "[FMS].[SP_TrialBalanceLedgerWiseAsOnDate] {0}, {1}, {2}, {3}, {4}, {5}";
            var data = _fMSUnitOfWork.SP_TrialBalanceLedgerWiseAsOnDate_ResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<TrialBalanceLedgerWiseVM>>(data);
        }

        #endregion

        #region Cash/Bank Book 

        public List<CashBankBookReportVM> CallUSPGetCashBook(object[] parameters)
        {
            string spQuery = "[FMS].[usp_getCashBook] {0}, {1}, {2}, {3}, {4}, {5}"; // Start Date ,End Date,  Financial Year,Bank ,Branch & Group (Book or Summary)
            var data = _fMSUnitOfWork.USP_GetCashBook_ResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<CashBankBookReportVM>>(data);
        }

        #endregion

        #region Receipt

        public List<ReceiptReportVM> CallUSPGetReceipt(object[] parameters)
        {
            string spQuery = "[FMS].[usp_receiptReport] {0}, {1}, {2}, {3}, {4}, {5}, {6}"; // Start Date ,End Date,  Head, Bank, Branch & Type (Detail or Summary)
            var data = _fMSUnitOfWork.USPReceiptReportResultRepository.ExecuteQuery(spQuery, parameters);

            return mapper.Map<List<ReceiptReportVM>>(data);
        }

        #endregion

        #region Chart Of Account

        public List<COALedgerDetailReportVM> GetChartOfAccountData(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetChartOfAccountReport] {0}, {1}, {2}, {3}, {4}";
            var data = _fMSUnitOfWork.USP_GetChartAccountReport_ResultRepository.ExecuteQuery(spQuery, parameters);// mapper.Map<List<COALedgerDetailReportVM>>(_fMSUnitOfWork.COALedgerDetailGetDataRepository.GetAll(x => x.AccountTypeId < 5));
            return mapper.Map<List<COALedgerDetailReportVM>>(data);
        }

        #endregion

        #region Department      

        public List<DepartmentBudgetReportVM> CallSPDepartmentBudgetReport(object[] parameters)
        {
            string spQuery = "[FMS].[usp_DepartmentWiseBudgetReport] {2}";
            var data = _fMSUnitOfWork.SP_DepartmentBudget_ResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<DepartmentBudgetReportVM>>(data);
        }

        #endregion

        #region Account Head

        public List<AccountHeadDetailVM> CallUSPGetAccountHeadDetail(object[] parameters)
        {
            string spQuery = "[FMS].[usp_accountHeadDetailReport] {0}, {1}"; // Head
            var data = _fMSUnitOfWork.USPAccountHeadDetailReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<AccountHeadDetailVM>>(data); ;
        }

        #endregion

        #region Property Ledger

        public List<PropertyLedgerReportVM> CallUSPGetPropertyLedger(object[] parameters)
        {
            //string spQuery = "[FMS].[USP_GetPropertyLedger] {0}, {1}, {2}, {3}, {4}, {5},{6},{7}"; // sector, block, plot no, allottee name, GST no & report type
            string spQuery = "[FMS].[USP_GetPropertyLedger] {0}, {1}, {2}, {3}, {4}, {5},{6},{7},{8}"; // ADD RID BY RITESH AS ON 07SEP2020
            var data = _fMSUnitOfWork.USPGetPropertyLedgerReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<PropertyLedgerReportVM>>(data);
        }

        #endregion

        #region Payment

        public List<PaymentReportVM> CallUSPGetAllPayment(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetAllPayment] {0}, {1}";
            var data = _fMSUnitOfWork.USPGetAllPaymentReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<PaymentReportVM>>(data);
        }

        public List<ChequeRTGSPaymentVM> CallUSPGetChequeRTGSPayment(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetChequeRTGSPayment] {0}, {1}";
            var data = _fMSUnitOfWork.USPGetChequeRTGSPaymentReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<ChequeRTGSPaymentVM>>(data);
        }

        #endregion

        #region GST

        public List<USP_GSTChallanReceiptVM> USPGSTChallanReceiptReport(ReportSearchParameter rsp)
        {
            //string spQuery = "[FMS].[USP_GetGSTReport] {0}, {1}";
            //var data = _fMSUnitOfWork.USPGetGSTReportResultRepository.ExecuteQuery(spQuery, parameters);
            //return mapper.Map<List<ReceiptReportVM>>(data);

            object[] parameters = { rsp.FinancialYearId, rsp.DepartmentId, rsp.LedgerDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_GSTChallanReceipt] {0}, {1},{2},{3}";
            var data = _fMSUnitOfWork.USPGSTChallanReceiptResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USP_GSTChallanReceiptVM>>(data);
        }

        public List<USP_GSTPaymentReportVM> USPGSTPaymentReport(ReportSearchParameter rsp)
        {
            //string spQuery = "[FMS].[USP_GetGSTPayable] {0}, {1}, {2}, {3}";
            //var data = _fMSUnitOfWork.USPGetGSTPayableResultRepository.ExecuteQuery(spQuery, parameters);
            //return mapper.Map<List<GSTPayableReportVM>>(data);
            object[] parameters = { rsp.FinancialYearCode, rsp.OrderType, rsp.DivisionId, rsp.LedgerDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_GSTPaymentReport] {0}, {1}, {2}, {3},{4}";
            var data = _fMSUnitOfWork.USGSTPaymentReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USP_GSTPaymentReportVM>>(data);
        }

        #endregion

        #region Work Code Budget

        public List<BudgetReportVM> CallSPWorkCodeBudgetReport(object[] parameters)
        {
            string spQuery = "[FMS].[usp_budgetReport] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.SP_budgetReport_ResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<BudgetReportVM>>(data);
        }

        #endregion

        #region Bank

        public List<BankReportVM> CallSPBankReport(object[] parameters)
        {
            string spQuery = "[FMS].[usp_bankReport] {0}, {1}";
            var data = _fMSUnitOfWork.SP_bankReport_ResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<BankReportVM>>(data);
        }

        #endregion

        #region Customer Ledger

        public List<CustomerLedgerDetailsVM> CallUSPGetCustomerLedger(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetCustomerLedger] {0}, {1}, {2}"; // partyId, Stardate & enddate
            var data = _fMSUnitOfWork.USPGetCustomerLedgerReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<CustomerLedgerDetailsVM>>(data);
        }

        public List<CustomerLedgerDetailsVM> CallUSPGetVendorLedger(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetVendorLedger] {0}, {1}, {2}"; // partyId, Stardate & enddate
            var data = _fMSUnitOfWork.USPGetVendorLedgerReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<CustomerLedgerDetailsVM>>(data);
        }

        #endregion

        #region Payroll
        public List<PayrollReportVM> GetPayrollGridData(int EmployeeId, DateTime EndDate)
        {
            //object[] parameters = { EndDate, EmployeeId };
            //string spQuery = "[FMS].[usp_AddPayrollDetails] {0}, {1}";
            //var data = mapper.Map<List<PayrollReportVM>>(_fMSUnitOfWork.USP_AddPayrollDetails_Repository.ExecuteQuery(spQuery, parameters));
            //var EmployeeData = mapper.Map<EmployeeDetailDataVM>(_fMSUnitOfWork.EmployeeDetailsRepository.GetByOptions(x => x.EMP_ID == EmployeeId));
            //data = data.Where(y => y.PayrollDate <= EndDate).ToList();
            //foreach (var item in data)
            //{
            //    item.EmployeeCode = (int)EmployeeData.EMP_ID;
            //    item.EmployeeName = (string.IsNullOrEmpty(EmployeeData.EMP_INITIAL) ? "" : EmployeeData.EMP_INITIAL) + (string.IsNullOrEmpty(EmployeeData.EMP_FNAME) ? "" : (" " + EmployeeData.EMP_FNAME)) + (string.IsNullOrEmpty(EmployeeData.EMP_MNAME) ? "" : (" " + EmployeeData.EMP_MNAME)) + (string.IsNullOrEmpty(EmployeeData.EMP_LNAME) ? "" : (" " + EmployeeData.EMP_LNAME));
            //    item.Department = EmployeeData.DEPT_NAME;
            //    item.Designation = EmployeeData.DESIGNATION;

            //}

            object[] parameters = { EndDate, EmployeeId };
            string spQuery = "[FMS].[usp_AddPayrollDetails] {0}, {1}";
            var data = mapper.Map<List<PayrollReportVM>>(_fMSUnitOfWork.USP_AddPayrollDetails_Repository.ExecuteQuery(spQuery, parameters));
            var EmployeeData = mapper.Map<EmployeeMasterVM>(_fMSUnitOfWork.EmployeeDetailsRepository.GetByOptions(x => x.EmployeeId == EmployeeId));
            data = data.Where(y => y.PayrollDate <= EndDate).ToList();
            foreach (var item in data)
            {
                item.EmployeeCode = EmployeeData.EmployeeId;
                item.EmployeeName = EmployeeData.EmployeeName;
                item.Department = "NOIDA AUTHORITY"; //EmployeeData.DEPT_NAME;
                item.Designation = EmployeeData.Designation;

            }
            return mapper.Map<List<PayrollReportVM>>(data);
        }
        #endregion

        #region Ledger Report

        public List<LedgerReportVM> USPLedgersReport(object[] parameters)
        {
            string spQuery = "[FMS].[usp_Ledgers] {0}, {1}, {2}, {3}, {4}, {5}";
            var data = _fMSUnitOfWork.USPLedgersReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<LedgerReportVM>>(data);
        }

        #endregion

        #region TDS Payable Report

        public List<USP_TDSPayableReportVM> USPTDSPayableReport(ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.FinancialYearCode, rsp.OrderType, rsp.DivisionId, rsp.LedgerDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_TDSPayableReport] {0}, {1}, {2}, {3}, {4}";
            var data = _fMSUnitOfWork.USPTDSPayableReportRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USP_TDSPayableReportVM>>(data);
        }

        #endregion

        #region Balance Sheet Report

        public List<BalanceSheetReportVM> USPGetBalanceSheetReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetBalanceSheetReport] {0}, {1}, {2}, {3}, {4}, {5}, {6}";
            var data = _fMSUnitOfWork.USPGetBalanceSheetReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<BalanceSheetReportVM>>(data);
        }

        public List<BalanceSheetReportVM> USPGetProfitLossReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetProfitandLossReport] {0}, {1}, {2}, {3}, {4}, {5}, {6}";
            var data = _fMSUnitOfWork.USPGetProfitandLossReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<BalanceSheetReportVM>>(data);
        }

        public List<BalanceSheetReportVM> USPGetBalanceSheetScheduleReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetBalanceSheetScheduleReport] {0}, {1}, {2}, {3}, {4}";
            var data = _fMSUnitOfWork.USPGetBalanceSheetScheduleReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<BalanceSheetReportVM>>(data);
        }

        #endregion

        #region Work Code Budget Transfer/History Report

        public List<WorkCodeBudgetTransferReportVM> USPGetWorkCodeBudgetTransferReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetWorkCodeBudgetTransferReport] {0}, {1}, {2}, {3}, {4}, {5}, {6}";
            var data = _fMSUnitOfWork.USPGetWorkCodeBudgetTransferReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<WorkCodeBudgetTransferReportVM>>(data);
        }

        #endregion

        #region RTGS Report

        public List<RTGSReportVM> RTGSReport(object[] parameters)
        {
            string spQuery = "[FMS].[usp_RTGSReport] {0}, {1}, {2}, {3}, {4}";
            var data = _fMSUnitOfWork.USPRTGSReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<RTGSReportVM>>(data);
        }

        #endregion

        #region PIR Report

        public List<PIRReportVM> CallUSPGetPIRReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_GetPIRReport] {0}, {1}, {2}, {3}, {4}, {5}, {6}";
            var data = _fMSUnitOfWork.USPGetPIRReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<PIRReportVM>>(data);
        }

        #endregion

        #region Print
        //public ExpenseVoucherVM GetExpenseVoucher(int VoucherCode, int roleID)
        //{
        //    var expenseVoucherVM = new ExpenseVoucherVM();
        //    var expenseVoucher = new ExpenseVoucherMaster();
        //    if (VoucherCode != 0)
        //        expenseVoucher = _fMSUnitOfWork.ExpenseVoucherRepository.GetByOptions(x => x.VoucherCode == VoucherCode && x.IsActive == true, "ExpenseVoucherDetails,ExpenseVoucherWorkDetailsRelations");
        //    else
        //        expenseVoucher = null;
        //    if (expenseVoucher != null)
        //    {
        //        expenseVoucherVM.ExpenseVoucherMasterVM = mapper.Map<ExpenseVoucherMasterVM>(expenseVoucher);
        //        var data = _fMSUnitOfWork.ExpenseVoucherRepository.ExpenseVoucherDetailGetName(expenseVoucher.ExpenseVoucherDetails.ToList());
        //        var ExpenseVoucherDetailDummy = mapper.Map<List<ExpenseVoucherDetailsVM>>(data);
        //        expenseVoucherVM.ExpenseVoucherDetailsVM = mapper.Map<List<ExpenseVoucherDetailsVM>>(ExpenseVoucherDetailDummy);

        //        expenseVoucherVM.PaymentAccountTransactionVM = mapper.Map<List<PaymentAccountTransactionVM>>(_fMSUnitOfWork.ExpenseVoucherRepository.GetAccountTransactionDetails(expenseVoucher.VoucherNumber).ToList());
        //        expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM = mapper.Map<List<ExpenseVoucherWorkDetailsRelationVM>>(expenseVoucher.ExpenseVoucherWorkDetailsRelations);


        //        expenseVoucherVM.expenseVoucherHistoryVM = mapper.Map<List<ExpenseVoucherHistoryVM>>(expenseVoucher.ExpenseVoucherHistories);

        //        var history = expenseVoucherVM.expenseVoucherHistoryVM.OrderByDescending(h => h.ID).Where(h => h.SendForApprovalTo == roleID).FirstOrDefault();
        //        if (history != null)
        //        {
        //            if (history.IsLastApprover == null)
        //                expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved = IsApprovedTypes.SentForApproval;//2
        //            else expenseVoucherVM.ExpenseVoucherMasterVM.IsApproved = IsApprovedTypes.Approved; //1
        //        }

        //        if (expenseVoucher.ExpenseVoucherWorkDetailsRelations.Count != 0)
        //        {
        //            foreach (var expenseRelation in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
        //            {
        //                expenseRelation.Is_Visible = false;
        //                expenseRelation.WorkCodeDataVal = mapper.Map<WorkCodeVM>(_fMSUnitOfWork.WorkCodeRepository.GetByOptions(x => x.WorkId == expenseRelation.WorkCode));
        //                var tempProjectCode = 0;
        //                if (expenseRelation.ProjectID == null)
        //                {
        //                    tempProjectCode = 0;
        //                }
        //                else
        //                {
        //                    tempProjectCode = (int)expenseRelation.ProjectID;
        //                }

        //                expenseRelation.WorkCodeDataVal.WorkCodeBudget = GetBalance((int)expenseRelation.WorkCode, (int)tempProjectCode, (int)expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId);
        //                if (expenseRelation.ProjectID != null)
        //                {
        //                    expenseRelation.WorkCodeDataVal.ProjectName = _fMSUnitOfWork.ProjectRepository.GetByOptions(x => x.pro_ProjectId == expenseRelation.ProjectID).pro_Name;
        //                }
        //                else
        //                { expenseRelation.WorkCodeDataVal.ProjectName = "-"; }
        //            }
        //            expenseVoucherVM.VendorDetail = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == expenseVoucher.ContractorVendorCode));
        //            expenseVoucherVM.WorkCodeVM = mapper.Map<List<WorkCodeVM>>(_fMSUnitOfWork.WorkCodeRepository.GetAll(x => x.WorkDepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId));
        //            foreach (var details in expenseVoucherVM.ExpenseVoucherWorkDetailsRelationVM)
        //            {
        //                var dataDetail = GetAccountCodeDropDown((int)details.WorkCode);
        //                expenseVoucherVM.AccountCodeDropDownVM.AddRange(dataDetail);

        //            }
        //        }
        //        else
        //        {
        //            expenseVoucherVM.VendorDetail = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == expenseVoucher.ContractorVendorCode));

        //            var dataDetail = GetAccountCodeDropDown(null);
        //            expenseVoucherVM.AccountCodeDropDownVM.AddRange(dataDetail);

        //        }

        //    }

        //    if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
        //    {
        //        var dataInvoice = _fMSUnitOfWork.InvoiceDetailRepository.GetAll(x => x.inv_Id == expenseVoucherVM.ExpenseVoucherMasterVM.InvoiceNo).FirstOrDefault();
        //        if (dataInvoice != null)
        //        { expenseVoucherVM.ExpenseVoucherMasterVM.ProjectID = dataInvoice.inv_pro_ProjectId; }
        //    }
        //    var getTDS = mapper.Map<List<TDSCategoryAVM>>(_fMSUnitOfWork.TDSRepository.GetAll().OrderBy(x => x.NatureOfPayment.Trim()));
        //    expenseVoucherVM.TDSVM = mapper.Map<List<TDSCategoryAVM>>(getTDS);

        //    var getDepartment = GetDepartmentDropDown();


        //    if (expenseVoucherVM.ExpenseVoucherMasterVM != null)
        //        expenseVoucherVM.ExpenseVoucherMasterVM.Department = getDepartment.Where(X => X.DepartmentId == expenseVoucherVM.ExpenseVoucherMasterVM.DepartmentId).SingleOrDefault().DepartmentName;
        //    return expenseVoucherVM;
        //}

        #endregion

        public List<ChequePrintViewModel> GetPaymentDetailForChequePrint(object[] parameters)
        {
            string spQuery = "[FMS].[usp_RTGSReport] {0}, {1}, {2}, {3}, {4}";
            var data = _fMSUnitOfWork.USPRTGSReportResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<ChequePrintViewModel>>(data);
        }

        public VoucherMasterViewModel GetPaymentVoucherDetailById(VoucherMasterViewModel vvm)
        {
            if (vvm.VoucherCode != null && vvm.VoucherCode > 0)
            {
                var _ExVoucherMaster = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().Where(e => e.VoucherCode == vvm.VoucherCode && e.IsActive == true).FirstOrDefault();
                if (_ExVoucherMaster != null)
                {
                    vvm.ExVoucherCode = _ExVoucherMaster.VoucherCode;
                    vvm.ExVoucherNumber = _ExVoucherMaster.VoucherNumber;
                    vvm.ExVoucherDate = _ExVoucherMaster.VoucherDate;
                    vvm.DepartmentId = _ExVoucherMaster.DepartmentId;
                    vvm.InvoiceNo = _ExVoucherMaster.InvoiceNo;
                    vvm.InvoiceDate = _ExVoucherMaster.InvoiceDate;
                    vvm.ContractorVendorCode = _ExVoucherMaster.ContractorVendorCode;
                    vvm.Amount = _ExVoucherMaster.Amount;
                    vvm.NetPayable = _ExVoucherMaster.NetPayable;
                    vvm.ReferenceNumber = _ExVoucherMaster.ReferenceNumber;
                    vvm.ReferenceVoucherCode = _ExVoucherMaster.ReferenceVoucherCode;
                    vvm.PartyId = _ExVoucherMaster.PartyId;
                    vvm.LedgerId = _ExVoucherMaster.LedgerId;
                    vvm.SubDepartmentId = _ExVoucherMaster.SubDepartmentId;
                    vvm.OtherDeductionTotal = _ExVoucherMaster.OtherDeductionTotal;
                    vvm.LabourCess = _ExVoucherMaster.LabourCess;
                    vvm.Security = _ExVoucherMaster.Security;
                    vvm.MiscellaneousDeposit = _ExVoucherMaster.MiscellaneousDeposit;
                    vvm.TDSTotal = _ExVoucherMaster.TDSTotal;
                    vvm.TotalGST = _ExVoucherMaster.TotalGST;
                    vvm.GrossAmount = _ExVoucherMaster.GrossAmount;

                    if (_ExVoucherMaster.SubDepartmentId != null)
                    {
                        vvm.DivisionCode = _ExVoucherMaster.SubDepartmentId;
                        vvm.DivisionName = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(w => w.DivisionId == _ExVoucherMaster.SubDepartmentId).DivisionName;
                    }

                    if (vvm.LedgerId != null && vvm.LedgerId > 0)
                    {
                        vvm.AccountHeadCode = vvm.LedgerId;
                        vvm.AccountHeadName = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == vvm.LedgerId).LedgerName;
                    }

                    var _ExVoucherDetial = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().Where(ed => ed.VoucherCode == vvm.VoucherCode).ToList();
                    if (_ExVoucherDetial != null)
                    {
                        var cgst = _ExVoucherDetial.Sum(f => f.CGST);
                        var sgst = _ExVoucherDetial.Sum(f => f.SGST);
                        var igst = _ExVoucherDetial.Sum(f => f.IGST);

                        vvm.CGSTAmount = cgst;
                        vvm.SGSTAmount = sgst;
                        vvm.IGSTAmount = igst;
                        var ledgerId = _ExVoucherDetial.FirstOrDefault().AccountHeadCode;

                        vvm.AccountHeadName = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == ledgerId).LedgerName;
                    }
                    var _Party = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Where(p => p.PartyId == _ExVoucherMaster.PartyId).FirstOrDefault();
                    if (_Party != null)
                    {
                        vvm.PartyId = _Party.PartyId;
                        vvm.ContractorVendorName = _Party.PartyName;
                        vvm.ContractorVendorCode = _Party.PartyId;
                        vvm.PartyCode = _Party.PartyCode;
                        vvm.PartyBankName = _Party.BankName;
                        vvm.PartyBankBranchAddress = _Party.BranchName;
                        vvm.PartyBankIFSCCode = _Party.IFSCode;
                        vvm.PartyBankAccountNo = _Party.PartyAcno;
                        vvm.PartyGSTNo = _Party.GSTNo;
                        vvm.PartyPAN = _Party.PanNo;
                    }

                    if (_ExVoucherMaster.IsWorkCode == true)
                    {
                        var _WcVoucherRelation = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(c => c.VoucherCode == vvm.VoucherCode).ToList();
                        if (_WcVoucherRelation != null && _WcVoucherRelation.Count > 0)
                        {
                            var mwc = string.Empty;
                            if (_WcVoucherRelation.Count > 1)
                            {
                                foreach (var data in _WcVoucherRelation)
                                {
                                    mwc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(f => f.WorkId == data.WorkCode).WorkCodeId + ",";
                                }
                            }
                            else
                            {
                                var wcid = _WcVoucherRelation[0].WorkCode;
                                var exwcr = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(f => f.WorkId == wcid);
                                mwc = exwcr.WorkCodeId;
                                vvm.WorkCodeName = mwc;
                                vvm.WorkCode = mwc;
                                vvm.WorkCodeId = wcid;
                                vvm.WorkCodeDescription = exwcr.WorkCodeDescription;
                            }
                            vvm.WorkCodeText = mwc;
                        }
                    }
                    var _ExDeduction = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == _ExVoucherMaster.VoucherCode).ToList();
                    if (_ExDeduction != null && _ExDeduction.Count > 0)
                    {
                        var tdn = _ExDeduction.Sum(d => d.DeductionAmount);
                        //vvm.TDSTotal = tdn;
                        vvm.TotalDeduction = vvm.TDSAmount != null ? (vvm.TDSAmount + tdn) : tdn;
                    }

                    var _CBDetail = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Where(d => d.VoucherCode == _ExVoucherMaster.VoucherCode).FirstOrDefault();
                    if (_CBDetail != null)
                    {
                        vvm.ContractBondNo = _CBDetail.BondNo;
                        vvm.WorkName = _CBDetail.Description;
                    }

                    var _paydetail = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(x => x.ExpenseVoucherCode == vvm.ExVoucherCode).FirstOrDefault();
                    if (_paydetail != null)
                    {
                        var _paymaster = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().Where(x => x.VoucherCode == _paydetail.VoucherCode).FirstOrDefault();
                        vvm.BankName = _paymaster.BankMaster.bankName;
                        vvm.BranchName = _paymaster.BranchMaster.branchName;
                        vvm.AccountNo = _paymaster.BranchMaster.accountNumber;
                        vvm.ModeOfPaymentCode = _paymaster.ModeOfPaymentCode;
                        vvm.PyVoucherDate = _paymaster.VoucherDate;
                        vvm.ModeOfPaymentCode = _paymaster.ModeOfPaymentCode;
                        if (_paymaster.ModeOfPaymentCode != null && _paymaster.ModeOfPaymentCode == 31)
                        {
                            var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(x => x.ID == _paymaster.LockID);
                            if (_rtgs != null)
                            {
                                vvm.ChequeNumber = _rtgs.LockID;
                            }
                        }
                        if (_paymaster.ModeOfPaymentCode != null && _paymaster.ModeOfPaymentCode == 29)
                        {
                            vvm.ChequeNumber = _paymaster.ChequeNumber;
                        }
                    }
                }
                vvm.AmountInWords = Utility.ConvertNumberIntoWords((Int64)vvm.NetPayable) + " Only.";
            }
            return vvm;
        }

        public string GetERPReportAsHTML(object[] parameters)
        {
            try
            {
                string htmlcontent = string.Empty;
                string spQuery = "[FMS].[usp_GetReportAsHTML]";
                var data = _fMSUnitOfWork.usp_GetReportAsHTMLResultRepository.ExecuteQuery(spQuery, parameters);
                var data2 = data.ToList();
                foreach (var item in data2)
                {
                    if (item.table1 != null || item.table1 != "")
                    {
                        htmlcontent = htmlcontent + item.table1;
                    }
                }
                return htmlcontent;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public List<TaxReportVM> GetTaxReportByType(object[] parameters)
        {
            //const string storedProcedure = "dbo.sp_GetPropertyGraph";
            //connection.Query<DtoPropertyType>(storedProcedure, new { ProperyTypeId = objPropertyFilter.PropertyTypeId, SectorId = objPropertyFilter.Sector, Block = objPropertyFilter.Block, propertyNo = objPropertyFilter.PropertyNo, ReportFlag = Contants.GraphType.PropertyType }, commandType: CommandType.StoredProcedure).ToList();
            var report = _fMSUnitOfWork.ExecuteNonDbSetStoredProcedure("usp_TaxReportByType", parameters);

            using (System.Data.IDbConnection connection = _fMSUnitOfWork.ADODbConnection())
            {
                List<TaxReportVM> taxreport = new List<TaxReportVM>();
                //taxreport = connection.Query<TaxReportVM>("Sp_ServiceReportDepartment_Report", new { DepartmentId = 1 }, commandType: System.Data.CommandType.StoredProcedure).ToList();
                var pramfilter = new { departmentId = parameters[1], startdate = parameters[2], enddate = parameters[3], stype = parameters[4] };
                var data = connection.Query<object>("fms.usp_taxreportbytype", pramfilter, commandType: System.Data.CommandType.StoredProcedure).ToList();
                return taxreport;
            }

            //throw new NotImplementedException();
        }

        public DataSourceResult GetTaxDeductionListAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            //string deductiontype = "OtherDeduction";
            //var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<Configuration>()
            //            where config.ConfigType.ToLower() == deductiontype.ToLower()
            //            select new TaxReportVM
            //            {
            //                Id = config.ConfigurationId,
            //                TaxTypeId = config.ConfigurationId,
            //                TaxTypeName = config.ConfigText,
            //                Department = string.Empty
            //            });
            //return list.ToDataSourceResult(request);

            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        where config.WorkType.ToUpper() == "DEDUCTION"
                        && (model.DepartmentId == null || config.DepartmentId == model.DepartmentId)
                        select new DeductionViewModel
                        {
                            Id = config.WorkId,
                            DeductionId = config.WorkCodeTypeId,
                            DeductionMasterId = config.WorkCodeTypeId,
                            DeductionType = config.WorkType,
                            DeductionName = config.WorkCodeDescription,
                            AccountLedgerCode = config.WorkAccountCode,
                            WorkCode = config.WorkCodeId,
                            WorkCodeId = config.WorkId,
                            DivisionId = config.WorkDepartmentId
                        }).ToList();
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetTaxReportAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            if (!string.IsNullOrEmpty(model.TaxTypeName) && model.TaxTypeName.ToUpper(CultureInfo.CurrentCulture) == "TAXSUMMARY")
            {
                object[] parameters = { model.StartDate, model.EndDate, model.FinancialYearCode };
                string spQuery = "[FMS].[USP_TaxSummary] {0}, {1}, {2}";
                var data = _fMSUnitOfWork.USP_TaxSummaryRepository.ExecuteQuery(spQuery, parameters).ToList();
                var lst = mapper.Map<List<USPTaxSummaryVM>>(data);

                var list = (from tax in lst
                            select new TaxReportVM
                            {
                                DivisionId = tax.DivisionId,
                                Division = tax.DivisionName,
                                TaxableAmount = tax.TaxableAmount,
                                NetPayable = tax.PayableAmount,
                                GrossAmount = tax.GrossAmount,
                                TDSAmount = tax.TDS,
                                TDSI = tax.TDSI,
                                TDSII = tax.TDSII,
                                CGSTTDS = tax.CGST,
                                SGSTTDS = tax.SGST,
                                IGSTTDS = tax.IGST,
                                LabourCess = tax.LabourCess
                            }).ToList();
                return list?.ToDataSourceResult(request);
            }
            else if (!string.IsNullOrEmpty(model.TaxTypeName) && model.TaxTypeName.ToUpper(CultureInfo.CurrentCulture) == "TAXSUMMARYII")
            {
                var IncomeTaxList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                     from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                     where exv.IsActive == true && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                     && (model.FinancialYearCode == null || exv.FYCode == model.FinancialYearCode)
                                     //&& (model.StartDate == null || DbFunctions.TruncateTime(exv.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                                     //&& (model.EndDate == null || DbFunctions.TruncateTime(exv.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
                                     && (model.StartDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate))
                                     && (model.EndDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate))
                                     && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId) && exv.SubDepartmentId != 1061 && exv.SubDepartmentId != 1062
                                     select new
                                     {
                                         DepartmentId = exv.DepartmentId,
                                         DivisionId = exv.SubDepartmentId,
                                         Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                         TaxableAmount = exv.Amount,
                                         GrossAmount = exv.GrossAmount,
                                         NetPayable = exv.NetPayable,
                                         TDSAmount = exv.TDSTotal,
                                         CGST = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(x => x.ExpenseVoucherId == exv.VoucherCode && x.DeductionMasterId == 5411).Sum(s => s.DeductionAmount),
                                         SGST = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(x => x.ExpenseVoucherId == exv.VoucherCode && x.DeductionMasterId == 5412).Sum(s => s.DeductionAmount),
                                         IGST = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(x => x.ExpenseVoucherId == exv.VoucherCode && x.DeductionMasterId == 5413).Sum(s => s.DeductionAmount),
                                         LabourCess = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(x => x.ExpenseVoucherId == exv.VoucherCode && x.DeductionMasterId == 5414).Sum(s => s.DeductionAmount),
                                         TaxTypeId = 5,
                                         FinancialYearCode = exv.FYCode
                                     }).GroupBy(g => new { g.DivisionId, g.Division }).Select(b => new TaxReportVM
                                     {
                                         Division = b.Key.Division,
                                         DivisionId = b.Key.DivisionId,
                                         GrossAmount = b.Select(bn => bn.GrossAmount).Sum(),
                                         TaxableAmount = b.Select(bn => bn.TaxableAmount).Sum(),
                                         NetPayable = b.Select(bn => bn.NetPayable).Sum(),
                                         DeductionAmount = b.Select(bn => bn.TDSAmount).Sum(),
                                         TDSAmount = b.Select(bn => bn.TDSAmount).Sum(),
                                         CGSTTDS = b.Select(bn => bn.CGST).Sum(),
                                         SGSTTDS = b.Select(bn => bn.SGST).Sum(),
                                         IGSTTDS = b.Select(bn => bn.IGST).Sum(),
                                         LabourCess = b.Select(bn => bn.LabourCess).Sum(),
                                         TaxTypeName = "TaxSummary",
                                         TaxTypeId = 5,
                                         FinancialYearCode = b.Select(gs => gs.FinancialYearCode).FirstOrDefault()
                                     }).Where(a => model.DivisionId == null || a.DivisionId == model.DivisionId).ToList();

                return IncomeTaxList?.ToDataSourceResult(request);
            }
            else if (!string.IsNullOrEmpty(model.TaxTypeName) && model.TaxTypeName.ToUpper(CultureInfo.CurrentCulture) == "INCOMETAX")
            {
                var IncomeTaxList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                     from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                     where exv.IsActive == true && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                     && (model.FinancialYearCode == null || exv.FYCode == model.FinancialYearCode)
                                     //&& (model.StartDate == null || DbFunctions.TruncateTime(exv.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                                     //&& (model.EndDate == null || DbFunctions.TruncateTime(exv.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
                                      && (model.StartDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate))
                                     && (model.EndDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate))
                                     && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId) && exv.SubDepartmentId != 1061 && exv.SubDepartmentId != 1062
                                     select new
                                     {
                                         DepartmentId = exv.DepartmentId,
                                         DivisionId = exv.SubDepartmentId,
                                         Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                         TaxableAmount = exv.Amount,
                                         GrossAmount = exv.GrossAmount,
                                         PaidAmount = exv.NetPayable,
                                         TDSAmount = exv.TDSTotal,
                                         TaxTypeId = 5,
                                         FinancialYearCode = exv.FYCode
                                     }).GroupBy(g => new { g.DivisionId, g.Division }).Select(b => new TaxReportVM
                                     {
                                         Division = b.Key.Division,
                                         DivisionId = b.Key.DivisionId,
                                         GrossAmount = b.Select(bn => bn.GrossAmount).Sum(),
                                         TaxableAmount = b.Select(bn => bn.TaxableAmount).Sum(),
                                         PaidAmount = b.Select(bn => bn.PaidAmount).Sum(),
                                         DeductionAmount = b.Select(bn => bn.TDSAmount).Sum(),
                                         TaxTypeName = "IncomeTax",
                                         TaxTypeId = 5,
                                         FinancialYearCode = b.Select(gs => gs.FinancialYearCode).FirstOrDefault()
                                     }).Where(a => model.DivisionId == null || a.DivisionId == model.DivisionId).ToList();

                return IncomeTaxList?.ToDataSourceResult(request);
            }
            else if (!string.IsNullOrEmpty(model.TaxTypeName) && model.TaxTypeName.ToUpper(CultureInfo.CurrentCulture) == "LAND")
            {
                var IncomeTaxList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                     join pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on exv.VoucherCode equals pvd.ExpenseVoucherCode
                                     where exv.IsActive == true && exv.SubDepartmentId == 1062 && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                     && (model.FinancialYearCode == null || exv.FYCode == model.FinancialYearCode)
                                     //&& (model.StartDate == null || DbFunctions.TruncateTime(exv.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                                     //&& (model.EndDate == null || DbFunctions.TruncateTime(exv.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
                                     && (model.StartDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate))
                                     && (model.EndDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate))
                                     select new
                                     {
                                         DepartmentId = exv.DepartmentId,
                                         Department = "LAND",
                                         DivisionId = exv.SubDepartmentId,
                                         Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                         TaxableAmount = exv.Amount,
                                         GrossAmount = exv.GrossAmount,
                                         PaidAmount = pvd.AmountPaid,
                                         TDSAmount = exv.TDSTotal,
                                         TaxTypeId = 5,
                                         FinancialYearCode = exv.FYCode,
                                         ExVoucherCode = exv.VoucherCode
                                     }).GroupBy(g => new { g.DivisionId }).Select(b => new TaxReportVM
                                     {
                                         Division = b.Select(d => d.Division).FirstOrDefault(),
                                         DivisionId = b.Key.DivisionId,
                                         GrossAmount = b.Select(bn => bn.GrossAmount).Sum(),
                                         TaxableAmount = b.Select(bn => bn.TaxableAmount).Sum(),
                                         PaidAmount = b.Select(bn => bn.PaidAmount).Sum(),
                                         DeductionAmount = b.Select(d => d.TDSAmount).Sum(),
                                         TaxTypeId = b.Select(bn => bn.TaxTypeId).FirstOrDefault(),
                                         TaxTypeName = "LAND",
                                         ExVoucherCode = b.Select(d => d.ExVoucherCode).FirstOrDefault(),
                                         FinancialYearCode = b.Select(gs => gs.FinancialYearCode).FirstOrDefault()
                                     }).ToList();

                return IncomeTaxList?.ToDataSourceResult(request);
            }
            else
            {
                model.TaxTypeId = model.TaxTypeId == null ? 139 : model.TaxTypeId;
                var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                      join edn in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>() on exv.VoucherCode equals edn.ExpenseVoucherId
                                      from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                      where pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                      && (pvd.PaymentVoucherVendorMaster.ChequeNumber != null || pvd.PaymentVoucherVendorMaster.LockID != null)
                                      && (model.FinancialYearCode == null || exv.FYCode == model.FinancialYearCode)
                                      && (model.TaxTypeId == null || edn.DeductionMasterId == model.TaxTypeId)
                                      //&& (model.StartDate == null || DbFunctions.TruncateTime(exv.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                                      //&& (model.EndDate == null || DbFunctions.TruncateTime(exv.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
                                      && (model.StartDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate))
                                      && (model.EndDate == null || DbFunctions.TruncateTime(pvd.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate))
                                      && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                      select new
                                      {
                                          DepartmentId = exv.DepartmentId,
                                          DivisionId = exv.SubDepartmentId,
                                          Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                          TaxableAmount = exv.Amount,
                                          GrossAmount = exv.GrossAmount,
                                          PaidAmount = exv.NetPayable,
                                          NetPayable = exv.NetPayable,
                                          TDSAmount = exv.TDSTotal,
                                          TaxTypeId = edn.DeductionMasterId,
                                          DeductionAmount = edn.DeductionAmount,
                                          FinancialYearCode = exv.FYCode,
                                      }).GroupBy(g => new { g.DivisionId, g.Division }).Select(b => new TaxReportVM
                                      {
                                          Division = b.Key.Division,
                                          DivisionId = b.Key.DivisionId,
                                          GrossAmount = b.Select(bn => bn.GrossAmount).Sum(),
                                          TaxableAmount = b.Select(bn => bn.TaxableAmount).Sum(),
                                          NetPayable = b.Select(bn => bn.NetPayable).Sum(),
                                          PaidAmount = b.Select(bn => bn.PaidAmount).Sum(),
                                          DeductionAmount = b.Select(bn => bn.DeductionAmount).Sum(),
                                          TaxTypeId = b.Select(bn => bn.TaxTypeId).FirstOrDefault(),
                                          TaxTypeName = "Deduction",
                                          FinancialYearCode = b.Select(gs => gs.FinancialYearCode).FirstOrDefault()
                                      }).Where(a => model.DivisionId == null || a.DivisionId == model.DivisionId).ToList();

                return expVoucherList.ToDataSourceResult(request);
            }
        }


        public DataSourceResult GetTaxDeductionDetailByDivisionAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            if (!string.IsNullOrEmpty(model.TaxTypeName) && model.TaxTypeName.ToUpper(CultureInfo.CurrentCulture) == "INCOMETAX")
            {
                var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                      from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                      where exv.FYCode == model.FinancialYearCode && exv.IsActive == true && pvd != null
                                      && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                      && DbFunctions.TruncateTime(pvd.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate)
                                      && DbFunctions.TruncateTime(pvd.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate)
                                      select new TaxReportVM
                                      {
                                          ExVoucherNo = exv.VoucherNumber,
                                          ExVoucherDate = exv.VoucherDate,
                                          PyVoucherNo = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherNumber : string.Empty, //_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(p => p.ExpenseVoucherCode == exv.VoucherCode).PaymentVoucherVendorMaster.VoucherNumber,
                                          PyVoucherDate = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherDate : null, //_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(p => p.ExpenseVoucherCode == exv.VoucherCode).PaymentVoucherVendorMaster.VoucherDate,
                                          DepartmentId = exv.DepartmentId,
                                          Department = string.Empty,
                                          DivisionId = exv.SubDepartmentId,
                                          Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                          GrossAmount = exv.Amount,
                                          PaidAmount = exv.NetPayable,
                                          NetPayable = exv.NetPayable,
                                          TDSAmount = exv.TDSTotal,
                                          TaxTypeId = 5,
                                          TaxTypeName = model.TaxTypeName,
                                          DeductionAmount = exv.TDSTotal,
                                          PartyId = pvd.PaymentVoucherVendorMaster.VendorCode,
                                          PartyCode = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyCode,
                                          PartyName = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyName,
                                          PAN = pvd.PaymentVoucherVendorMaster.PartyMaster.PanNo
                                      });
                return expVoucherList.ToDataSourceResult(request);
            }
            else if (!string.IsNullOrEmpty(model.TaxTypeName) && model.TaxTypeName.ToUpper(CultureInfo.CurrentCulture) == "LAND")
            {
                var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                      join pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on exv.VoucherCode equals pvd.ExpenseVoucherCode
                                      join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on pvd.PartyId equals pat.PartyId
                                      where exv.FYCode == model.FinancialYearCode && exv.IsActive == true && pvd != null
                                      && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                      && DbFunctions.TruncateTime(pvd.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate)
                                      && DbFunctions.TruncateTime(pvd.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate)
                                      select new TaxReportVM
                                      {
                                          ExVoucherNo = exv.VoucherNumber,
                                          ExVoucherDate = exv.VoucherDate,
                                          PyVoucherNo = pvd.PaymentVoucherVendorMaster.VoucherNumber,
                                          PyVoucherDate = pvd.PaymentVoucherVendorMaster.VoucherDate,
                                          DepartmentId = exv.DepartmentId,
                                          Department = string.Empty,
                                          DivisionId = exv.SubDepartmentId,
                                          Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                          GrossAmount = exv.Amount,
                                          NetPayable = exv.NetPayable,
                                          PaidAmount = pvd.AmountPaid,
                                          TDSAmount = exv.TDSTotal,
                                          TaxTypeId = 5,
                                          TaxTypeName = model.TaxTypeName,
                                          DeductionAmount = exv.TDSTotal,
                                          PartyId = pat.PartyId,
                                          PartyCode = pat.PartyCode,
                                          PartyName = pat.PartyName,
                                          PAN = pat.PanNo
                                      });
                return expVoucherList.ToDataSourceResult(request);
            }
            else
            {
                var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                      join edn in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>() on exv.VoucherCode equals edn.ExpenseVoucherId
                                      from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                      where exv.FYCode == model.FinancialYearCode && edn.DeductionMasterId == model.TaxTypeId && exv.IsActive == true && pvd != null
                                      && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                      && DbFunctions.TruncateTime(pvd.CreatedOn) >= DbFunctions.TruncateTime(model.StartDate)
                                      && DbFunctions.TruncateTime(pvd.CreatedOn) <= DbFunctions.TruncateTime(model.EndDate)
                                      select new TaxReportVM
                                      {
                                          ExVoucherNo = exv.VoucherNumber,
                                          ExVoucherDate = exv.VoucherDate,
                                          PyVoucherNo = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherNumber : string.Empty, //_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(p => p.ExpenseVoucherCode == exv.VoucherCode).PaymentVoucherVendorMaster.VoucherNumber,
                                          PyVoucherDate = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherDate : null, //_fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().FirstOrDefault(p => p.ExpenseVoucherCode == exv.VoucherCode).PaymentVoucherVendorMaster.VoucherDate,
                                          DepartmentId = exv.DepartmentId,
                                          Department = string.Empty,
                                          DivisionId = exv.SubDepartmentId,
                                          Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                          GrossAmount = exv.Amount,
                                          PaidAmount = exv.NetPayable,
                                          NetPayable = exv.NetPayable,
                                          TDSAmount = exv.TDSTotal,
                                          TaxTypeId = edn.DeductionId,
                                          TaxTypeName = _fMSUnitOfWork.DbEntityContext.Set<Configuration>().FirstOrDefault(c => c.ConfigurationId == edn.DeductionMasterId).ConfigText,
                                          DeductionAmount = edn.DeductionAmount,
                                          PartyId = pvd.PaymentVoucherVendorMaster.VendorCode,
                                          PartyCode = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyCode,
                                          PartyName = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyName,
                                          PAN = pvd.PaymentVoucherVendorMaster.PartyMaster.PanNo
                                      });
                return expVoucherList.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetDepartmentsDivisionAsDataSource(DataSourceRequest request, DepartmentDivisionVM model)
        {
            var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                        where dept.IsActive == true && (model.DepartmentId == null || dept.DepartmentId == model.DepartmentId)
                        select new DepartmentDivisionVM
                        {
                            DepartmentId = dept.DepartmentId,
                            Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == dept.DepartmentId).DepartmentName,
                            DivisionId = dept.DivisionId,
                            Division = dept.DivisionName
                        });
            return list.ToDataSourceResult(request);
        }

        public DataSourceResult GetCancelledChequeListAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var list = (from cheq in _fMSUnitOfWork.DbEntityContext.Set<CancelledChequeMaster>()
                        where cheq.IsActive == true
                         && (model.FinancialYearCode == null || cheq.FinancialYearCode == model.FinancialYearCode)
                         && (model.FromDate == null || DbFunctions.TruncateTime(cheq.RequestDate) >= DbFunctions.TruncateTime(model.FromDate))
                         && (model.ToDate == null || DbFunctions.TruncateTime(cheq.RequestDate) <= DbFunctions.TruncateTime(model.ToDate))
                        select new ChequeDispatchViewModel
                        {
                            ID = cheq.Id,
                            FinancialYearCode = cheq.FinancialYearCode,
                            PayModeId = cheq.ModeOfPaymentCode,
                            ExVoucherCode = cheq.ExpVoucherId,
                            ExVoucherNo = cheq.ExpVoucherCode,
                            PyVoucherCode = cheq.PayVoucherId,
                            PyVoucherNo = cheq.PayVoucherCode,
                            RtgsChequeId = cheq.LockId,
                            PartyId = cheq.PartyId,
                            PartyCode = cheq.PartyCode,
                            LedgerId = cheq.LedgerId,
                            ChequeAmount = cheq.Amount,
                            CancelledChequeNo = cheq.CancelledChequeNo,
                            CancelledChequeDate = cheq.CancelledChequeDate,
                            BankBranchCode = cheq.CancelledChequeBankCode,
                            BankName = cheq.CancelledChequeBankCode != null ? _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(f => f.Bank_BranchCode == cheq.CancelledChequeBankCode).BankMaster.bankName : string.Empty,
                            Status = cheq.StatusId,
                            IsActive = cheq.IsActive,
                            RequestorNotes = cheq.RequestorNotes,
                            RequestDate = cheq.RequestDate
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChangeRequestListAsDataSource(DataSourceRequest request, ChangeRequestViewModel model)
        {
            var list = (from cr in _fMSUnitOfWork.DbEntityContext.Set<UserChangeRequest>()
                        join rt in _fMSUnitOfWork.DbEntityContext.Set<ChangeRequestType>() on cr.RequestRefId equals rt.RequestId
                        from dv in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == cr.DivisionId).DefaultIfEmpty()
                        where cr.IsActive == true
                        && (model.StartDate == null || DbFunctions.TruncateTime(cr.RequestDate) >= DbFunctions.TruncateTime(model.StartDate))
                        && (model.EndDate == null || DbFunctions.TruncateTime(cr.RequestDate) <= DbFunctions.TruncateTime(model.EndDate))
                        select new ChangeRequestViewModel
                        {
                            Id = cr.Id,
                            DepartmentId = cr.DepartmentId,
                            DivisionId = cr.DivisionId,
                            Division = dv.DivisionName,
                            RequestRefId = cr.RequestRefId,
                            RequestType = cr.RequestType,
                            Description = rt.Description,
                            RequestRefNo = cr.RequestRefNo,
                            RequestNotes = cr.RequestNotes,
                            MachineName = cr.MachineName,
                            IPConfig = cr.IPConfig,
                            StatusId = cr.StatusId,
                            RequestorNotes = cr.RequestorNotes,
                            RequestorId = cr.RequestorId,
                            RequestDate = cr.RequestDate,
                            ApproverId = cr.ApproverId,
                            ApprovalDate = cr.ApprovalDate,
                            ApproverNotes = cr.ApproverNotes,
                            Remarks = cr.Remarks
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBudgetBalanceReportAsDataSource(DataSourceRequest request, BudgetMasterVM model)
        {
            //from bzt in _fMSUnitOfWork.DbEntityContext.Set<viewWorkCodeBudgetBalance>()
            var list = (from bzt in _fMSUnitOfWork.DbEntityContext.Set<VUWorkCodeBudgetBalance>()
                        join wcd in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on bzt.WorkCodeId equals wcd.WorkId

                        where (model.DivisionId == null || wcd.WorkDepartmentId == model.DivisionId)
                        select new BudgetMasterVM
                        {
                            Id = bzt.DepartmentId,
                            DepartmentId = bzt.DepartmentId,
                            WorkCodeId = bzt.WorkCodeId,
                            WorkCode = bzt.WorkCode,
                            WorkCodeDescription = bzt.WorkCodeDescription,
                            WorkCodeProposedBudget = bzt.ProposedBudget,
                            WorkCodeBudgetAmount = bzt.RevisedBudget,
                            WorkCodeBalanceAmount = bzt.BudgetBalance,
                            WorkCodeExpenseAmount = bzt.BudgetExpense,
                            DivisionId = wcd.WorkDepartmentId,
                            Division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == wcd.WorkDepartmentId).DivisionName,
                            FinancialYearId = bzt.FinancialYearId,
                            FinancialYear = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.Id == bzt.FinancialYearId).FYYearCode
                        });
            return list?.ToDataSourceResult(request);
        }

        //public DataSourceResult GetChecklistReportAsDataSource(DataSourceRequest request, TaxReportVM model)
        //{
        //    var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
        //                          from edn in _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d=>d.ExpenseVoucherId== exv.VoucherCode).DefaultIfEmpty()
        //                          from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
        //                          from ewc in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(w=>w.VoucherCode == exv.VoucherCode).DefaultIfEmpty()
        //                          where exv.FYCode == "2021-22" && exv.IsActive == true && pvd != null
        //                          && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
        //                          && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate)
        //                          && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate)
        //                          select new
        //                          {
        //                              ExVoucherCode = exv.VoucherCode,
        //                              ExVoucherNo = exv.VoucherNumber,
        //                              ExVoucherDate = exv.VoucherDate,
        //                              PyVoucherNo = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherNumber : string.Empty, 
        //                              PyVoucherDate = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherDate : null, 
        //                              DepartmentId = exv.DepartmentId,
        //                              Department = string.Empty,
        //                              DivisionId = exv.SubDepartmentId,
        //                              Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
        //                              GrossAmount = exv.Amount,
        //                              NetPayable = exv.NetPayable,
        //                              PaidAmount = exv.NetPayable,
        //                              TDSAmount = exv.TDSTotal,
        //                              Workcode = ewc == null ? string.Empty : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc=>wc.WorkId == ewc.WorkCode).WorkCodeId,
        //                              WorkcodeDescription = ewc == null ? string.Empty : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeDescription,
        //                              PartyId = pvd.PaymentVoucherVendorMaster.VendorCode,
        //                              PartyCode = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyCode,
        //                              PartyName = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyName,
        //                              PAN = pvd.PaymentVoucherVendorMaster.PartyMaster.PanNo,
        //                              TaxTypeId = edn != null ? edn.DeductionId : 0,
        //                              DeductionAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode).Sum(s=>s.DeductionAmount) : 0,
        //                              PermanentDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && (d.DeductionMasterId==134 || d.DeductionMasterId == 136 || d.DeductionMasterId == 145)).Sum(s => s.DeductionAmount) : 0,
        //                              WithheldAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 133).Sum(s => s.DeductionAmount) : 0,
        //                              OtherDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 138).Sum(s => s.DeductionAmount) : 0,
        //                              CGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 139).Sum(s => s.DeductionAmount) : 0,
        //                              SGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 140).Sum(s => s.DeductionAmount) : 0,
        //                              IGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 141).Sum(s => s.DeductionAmount) : 0,
        //                              LabourCess = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 142).Sum(s => s.DeductionAmount) : 0,
        //                              SecurityAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 143).Sum(s => s.DeductionAmount) : 0,
        //                              PenaltyAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 144).Sum(s => s.DeductionAmount) : 0,
        //                          }).GroupBy(g => new { g.ExVoucherCode }).Select(b=> new TaxReportVM {
        //                              ExVoucherCode = b.Key.ExVoucherCode,
        //                              ExVoucherNo = b.Select(bn=>bn.ExVoucherNo).FirstOrDefault(),
        //                              ExVoucherDate = b.Select(bn => bn.ExVoucherDate).FirstOrDefault(),
        //                              PyVoucherNo = b.Select(bn => bn.PyVoucherNo).FirstOrDefault(),
        //                              PyVoucherDate = b.Select(bn => bn.PyVoucherDate).FirstOrDefault(),
        //                              DepartmentId = b.Select(bn => bn.DepartmentId).FirstOrDefault(),
        //                              Department = string.Empty,
        //                              DivisionId = b.Select(bn => bn.DivisionId).FirstOrDefault(),
        //                              Division = b.Select(bn => bn.Division).FirstOrDefault(),
        //                              GrossAmount = b.Select(bn => bn.GrossAmount).FirstOrDefault(),
        //                              NetPayable = b.Select(bn => bn.NetPayable).FirstOrDefault(),
        //                              PaidAmount = b.Select(bn => bn.PaidAmount).FirstOrDefault(),
        //                              TaxTypeId = b.Select(bn => bn.TaxTypeId).FirstOrDefault(),
        //                              TDSAmount = b.Select(bn => bn.TDSAmount).FirstOrDefault(),
        //                              Workcode = b.Select(bn => bn.Workcode).FirstOrDefault(),
        //                              WorkcodeDescription = b.Select(bn => bn.WorkcodeDescription).FirstOrDefault(),
        //                              PartyId = b.Select(bn => bn.PartyId).FirstOrDefault(),
        //                              PartyCode = b.Select(bn => bn.PartyCode).FirstOrDefault(),
        //                              PartyName = b.Select(bn => bn.PartyName).FirstOrDefault(),
        //                              PAN = b.Select(bn => bn.PAN).FirstOrDefault(),
        //                              DeductionAmount = b.Select(bn => bn.DeductionAmount).Sum(),
        //                              PermanentDeduction = b.Select(bn => bn.PermanentDeduction).FirstOrDefault(),
        //                              WithheldAmount = b.Select(bn => bn.WithheldAmount).FirstOrDefault(),
        //                              OtherDeduction = b.Select(bn => bn.OtherDeduction).FirstOrDefault(),
        //                              CGSTTDS = b.Select(bn => bn.CGSTTDS).FirstOrDefault(),
        //                              SGSTTDS = b.Select(bn => bn.SGSTTDS).FirstOrDefault(),
        //                              IGSTTDS = b.Select(bn => bn.IGSTTDS).FirstOrDefault(),
        //                              LabourCess = b.Select(bn => bn.LabourCess).FirstOrDefault(),
        //                              SecurityAmount = b.Select(bn => bn.SecurityAmount).FirstOrDefault(),
        //                              PenaltyAmount = b.Select(bn => bn.PenaltyAmount).FirstOrDefault()
        //                          });
        //    return expVoucherList.ToDataSourceResult(request);
        //}

        public DataSourceResult GetChecklistReportAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            //List<int?> PMTDeductionList = new List<int?> { 134, 136, 145, 138, 144, 145, 172 };
            List<int?> PMTDeductionList = new List<int?> { 5406, 5408, 5410, 5416, 5417, 5444 };
            if (model.FilterType == "CONSULTANCY")
            {
                var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
                model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;
                var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                      join exvd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>() on exv.VoucherCode equals exvd.VoucherCode
                                      join lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on exvd.AccountHeadCode equals lzr.LedgerId
                                      from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                      let edn = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode).FirstOrDefault()
                                      let ewc = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(w => w.VoucherCode == exv.VoucherCode).FirstOrDefault()
                                      let cbd = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Where(o => o.VoucherCode == exv.VoucherCode).FirstOrDefault()
                                      let pvc = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).ToList().Count
                                      let prj = _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>().FirstOrDefault(p => p.ProjectId == cbd.ProjectId && cbd.OrderTypeId == 1)
                                      where exv.FYCode == model.FinancialYearCode && exv.IsActive == true && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                      && exv.ExpenseVoucherDetails.FirstOrDefault().TDSPercentage >= 10 && exv.SubDepartmentId != 1061 && exv.SubDepartmentId != 1062
                                      && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                      && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate)
                                      && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate)
                                      select new TaxReportVM
                                      {
                                          ExVoucherCode = exv.VoucherCode,
                                          ExVoucherNo = exv.VoucherNumber,
                                          ExVoucherDate = exv.VoucherDate,
                                          PyVoucherNo = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherNumber : string.Empty,
                                          PyVoucherDate = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherDate : null,
                                          DepartmentId = exv.DepartmentId,
                                          Department = string.Empty,
                                          DivisionId = exv.SubDepartmentId,
                                          Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                          //GrossAmount = exv.GrossAmount,
                                          //TaxableAmount = exv.Amount,
                                          //NetPayable = exv.NetPayable,
                                          //PaidAmount = exv.NetPayable,
                                          //PaidAmount = exv.ExpenseVoucherDetails.Count > 1 ? exvd.PayableAmount : pvd.AmountPaid,
                                          //TDSAmount = exv.TDSTotal,
                                          //CGSTAmount = exv.ExpenseVoucherDetails.Where(exd => exd.VoucherCode == exv.VoucherCode).Sum(s => s.CGST),
                                          //SGSTAmount = exv.ExpenseVoucherDetails.Where(exd => exd.VoucherCode == exv.VoucherCode).Sum(s => s.SGST),
                                          //IGSTAmount = exv.ExpenseVoucherDetails.Where(exd => exd.VoucherCode == exv.VoucherCode).Sum(s => s.IGST),
                                          GrossAmount = pvc > 1 ? pvd.Amount : exvd.GrossAmount,
                                          TaxableAmount = pvc > 1 ? pvd.Amount : exvd.Amount,
                                          NetPayable = pvc > 1 ? pvd.AmountPaid : exvd.PayableAmount,
                                          PaidAmount = exv.ExpenseVoucherDetails.Count > 1 ? exvd.PayableAmount : pvd.AmountPaid,
                                          TDSAmount = exvd.TDS,
                                          CGSTAmount = exvd.CGST,
                                          SGSTAmount = exvd.SGST,
                                          IGSTAmount = exvd.IGST,
                                          BankBranchCode = pvd.PaymentVoucherVendorMaster.BranchMaster.Bank_BranchCode,
                                          Workcode = (ewc == null || ewc.WorkCode == 0) ? lzr.LedgerName : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeId,
                                          WorkcodeDescription = (ewc == null || ewc.WorkCode == 0) ? lzr.LedgerName : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeDescription,
                                          PartyId = pvd.PaymentVoucherVendorMaster.VendorCode,
                                          PartyCode = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyCode,
                                          PartyName = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyName,
                                          PAN = pvd.PaymentVoucherVendorMaster.PartyMaster.PanNo,
                                          GSTNo = pvd.PaymentVoucherVendorMaster.PartyMaster.GSTNo,
                                          TaxTypeId = edn != null ? edn.DeductionId : 0,
                                          DeductionAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode).Sum(s => s.DeductionAmount) : 0,
                                          //PermanentDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && (d.DeductionMasterId == 134)).Sum(s => s.DeductionAmount) : 0,
                                          PermanentDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && PMTDeductionList.Contains(d.DeductionMasterId)).Sum(s => s.DeductionAmount) : 0,
                                          WithheldAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5405).Sum(s => s.DeductionAmount) : 0,
                                          OtherDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5410).Sum(s => s.DeductionAmount) : 0,
                                          MescellaneousDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5410).Sum(s => s.DeductionAmount) : 0,
                                          CGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5411).Sum(s => s.DeductionAmount) : 0,
                                          SGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5412).Sum(s => s.DeductionAmount) : 0,
                                          IGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5413).Sum(s => s.DeductionAmount) : 0,
                                          LabourCess = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5414).Sum(s => s.DeductionAmount) : 0,
                                          SecurityAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5415).Sum(s => s.DeductionAmount) : 0,
                                          PenaltyAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5416).Sum(s => s.DeductionAmount) : 0,
                                          TEReportDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5417).Sum(s => s.DeductionAmount) : 0,
                                          ContractBondNo = cbd != null ? cbd.BondNo : string.Empty,
                                          ContractWorkName = cbd != null ? cbd.Description : string.Empty,
                                          BondAmount = prj.TotalBondAmount
                                      });
                return expVoucherList.ToDataSourceResult(request);
            }
            else
            {
                var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
                model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;
                var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                      join exd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>() on exv.VoucherCode equals exd.VoucherCode
                                      join lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on exd.AccountHeadCode equals lzr.LedgerId
                                      from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                      let edn = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode).FirstOrDefault()
                                      let ewc = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(w => w.VoucherCode == exv.VoucherCode).FirstOrDefault()
                                      let cbd = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>().Where(o => o.VoucherCode == exv.VoucherCode).FirstOrDefault()
                                      let pvc = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).ToList().Count
                                      let prj = _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>().FirstOrDefault(p => p.ProjectId == cbd.ProjectId && cbd.OrderTypeId == 1)
                                      where exv.FYCode == model.FinancialYearCode && exv.IsActive == true && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                      && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                      && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate)
                                      && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate)
                                      select new TaxReportVM
                                      {
                                          ExVoucherCode = exv.VoucherCode,
                                          ExVoucherNo = exv.VoucherNumber,
                                          ExVoucherDate = exv.VoucherDate,
                                          PyVoucherNo = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherNumber : string.Empty,
                                          PyVoucherDate = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherDate : null,
                                          DepartmentId = exv.DepartmentId,
                                          Department = string.Empty,
                                          DivisionId = exv.SubDepartmentId,
                                          Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                          //GrossAmount = exv.GrossAmount,
                                          //TaxableAmount = exv.Amount,
                                          //NetPayable = exv.NetPayable,
                                          //PaidAmount = exv.NetPayable,
                                          //TDSAmount = exv.TDSTotal,
                                          //CGSTAmount = exv.ExpenseVoucherDetails.Where(exd => exd.VoucherCode == exv.VoucherCode).Sum(s => s.CGST),
                                          //SGSTAmount = exv.ExpenseVoucherDetails.Where(exd => exd.VoucherCode == exv.VoucherCode).Sum(s => s.SGST),
                                          //IGSTAmount = exv.ExpenseVoucherDetails.Where(exd => exd.VoucherCode == exv.VoucherCode).Sum(s => s.IGST),
                                          GrossAmount = pvc > 1 ? pvd.Amount : exd.GrossAmount,
                                          TaxableAmount = pvc > 1 ? pvd.Amount : exd.Amount,
                                          NetPayable = pvc > 1 ? pvd.Amount : exd.PayableAmount,
                                          PaidAmount = exv.ExpenseVoucherDetails.Count > 1 ? exd.PayableAmount : pvd.AmountPaid,
                                          TDSAmount = exd.TDS,
                                          CGSTAmount = exd.CGST,
                                          SGSTAmount = exd.SGST,
                                          IGSTAmount = exd.IGST,
                                          BankBranchCode = pvd.PaymentVoucherVendorMaster.BranchMaster.Bank_BranchCode,
                                          Workcode = (ewc == null || ewc.WorkCode == 0) ? lzr.LedgerName : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeId,
                                          WorkcodeDescription = (ewc == null || ewc.WorkCode == 0) ? lzr.LedgerName : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeDescription,
                                          PartyId = pvd.PaymentVoucherVendorMaster.VendorCode,
                                          PartyCode = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyCode,
                                          PartyName = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyName,
                                          PAN = pvd.PaymentVoucherVendorMaster.PartyMaster.PanNo,
                                          GSTNo = pvd.PaymentVoucherVendorMaster.PartyMaster.GSTNo,
                                          TaxTypeId = edn != null ? edn.DeductionId : 0,
                                          DeductionAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode).Sum(s => s.DeductionAmount) : 0,
                                          //PermanentDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && (d.DeductionMasterId == 134)).Sum(s => s.DeductionAmount) : 0,
                                          PermanentDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && PMTDeductionList.Contains(d.DeductionMasterId)).Sum(s => s.DeductionAmount) : 0,
                                          WithheldAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5405).Sum(s => s.DeductionAmount) : 0,
                                          OtherDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5410).Sum(s => s.DeductionAmount) : 0,
                                          MescellaneousDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5410).Sum(s => s.DeductionAmount) : 0,
                                          CGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5411).Sum(s => s.DeductionAmount) : 0,
                                          SGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5412).Sum(s => s.DeductionAmount) : 0,
                                          IGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5413).Sum(s => s.DeductionAmount) : 0,
                                          LabourCess = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5414).Sum(s => s.DeductionAmount) : 0,
                                          SecurityAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5415).Sum(s => s.DeductionAmount) : 0,
                                          PenaltyAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5416).Sum(s => s.DeductionAmount) : 0,
                                          TEReportDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 5417).Sum(s => s.DeductionAmount) : 0,
                                          ContractBondNo = cbd != null ? cbd.BondNo : string.Empty,
                                          ContractWorkName = cbd != null ? cbd.Description : string.Empty,
                                          BondAmount = prj.TotalBondAmount
                                      });
                return expVoucherList.ToDataSourceResult(request);
            }

        }

        public DataSourceResult GetLandPaymentDetailAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;
            var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                  join pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on exv.VoucherCode equals pvd.ExpenseVoucherCode
                                  join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on pvd.PartyId equals pat.PartyId
                                  where exv.FYCode == model.FinancialYearCode && exv.IsActive == true && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                  && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                  && DbFunctions.TruncateTime(exv.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate)
                                  && DbFunctions.TruncateTime(exv.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate)
                                  select new TaxReportVM
                                  {
                                      ExVoucherNo = exv.VoucherNumber,
                                      ExVoucherDate = exv.VoucherDate,
                                      PyVoucherNo = pvd.PaymentVoucherVendorMaster.VoucherNumber,
                                      PyVoucherDate = pvd.PaymentVoucherVendorMaster.VoucherDate,
                                      DepartmentId = exv.DepartmentId,
                                      Department = string.Empty,
                                      DivisionId = exv.SubDepartmentId,
                                      Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                      GrossAmount = exv.GrossAmount,
                                      TaxableAmount = exv.Amount,
                                      NetPayable = exv.NetPayable,
                                      PaidAmount = pvd.AmountPaid,
                                      TDSAmount = exv.TDSTotal,
                                      TaxTypeId = 5,
                                      TaxTypeName = model.TaxTypeName,
                                      DeductionAmount = exv.TDSTotal,
                                      PartyId = pat.PartyId,
                                      PartyCode = pat.PartyCode,
                                      PartyName = pat.PartyName,
                                      PAN = pat.PanNo
                                  });
            return expVoucherList.ToDataSourceResult(request);
        }

        public DataSourceResult GetSalaryAndBillPaymentDetailAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            throw new NotImplementedException();
        }

        public DataSourceResult GetDispatchedChequeListAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;

            object[] parameters = { model.FinancialYearCode, model.BankId, model.DivisionId, model.FromDate, model.ToDate };
            string spQuery = "[FMS].[USP_PaidChequeListReport] {0}, {1}, {2}, {3}, {4}";
            var data = _fMSUnitOfWork.USPPaidChequeListReport.ExecuteQuery(spQuery, parameters);
            //var _report = mapper.Map<List<ChequeDispatchViewModel>>(data);
            //return _report.ToDataSourceResult(request);

            var list = (from cheq in data
                        select new ChequeDispatchViewModel
                        {
                            ID = cheq.ExVoucherCode,
                            FinancialYearCode = cheq.FinancialYearCode,
                            PayModeId = cheq.PayModeId,
                            ExVoucherCode = cheq.ExVoucherCode,
                            ExVoucherNo = cheq.ExVoucherNumber,
                            PyVoucherCode = cheq.PyVoucherCode,
                            PyVoucherNo = cheq.PyVoucherNumber,
                            ExVoucherDate = cheq.ExVoucherDate,
                            PyVoucherDate = cheq.PyVoucherDate,
                            ChequeDate = cheq.ChaqueDate,
                            DivisionId = cheq.DivisionId,
                            Division = cheq.Division,
                            PartyId = cheq.PartyId,
                            PartyCode = cheq.PartyCode,
                            PartyName = cheq.PartyName,
                            //LedgerId = cheq.LedgerId,
                            ChequeAmount = cheq.PaidAmount,
                            ChequeNumber = cheq.ChequeNo,
                            BankId = cheq.BankId,
                            //BranchId = cheq.BranchCode,
                            BankBranchCode = cheq.BankAccountCode,
                            BankName = cheq.BankName,
                            //BranchName = cheq.BranchMaster.branchName,
                            //Status = cheq.Status,
                            //IsActive = cheq.IsActive,
                            WorkCodeId = cheq.WorkCodeId,
                            WorkCode = cheq.WorkCode,
                            WorkCodeDescription = cheq.WorkCodeDescription,
                            Description = cheq.WorkCodeDescription,
                            IsPaidByBank = cheq.IsPaidByBank,
                            BankClearanceDate = cheq.BankClearanceDate,
                            Narration = cheq.Narration,
                            FirstAuth = cheq.FirstAuth,
                            SecondAuth = cheq.SecondAuth,
                            Remarks = cheq.Remarks,
                            ApproverI = cheq.FirstAuth,
                            ApproverII = cheq.SecondAuth,
                            ApproverNotes = cheq.Remarks
                        });
            return list?.ToDataSourceResult(request);

            //var list = (from cheq in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>()
            //            join pvdl in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>() on cheq.VoucherCode equals pvdl.VoucherCode
            //            join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on pvdl.ExpenseVoucherMaster.SubDepartmentId equals dvzn.DivisionId
            //            //from evdl in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().Where(c=>c.VoucherCode == pvdl.ExpenseVoucherCode).DefaultIfEmpty()
            //            let evwr = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(er => er.VoucherCode == pvdl.ExpenseVoucherCode).FirstOrDefault()
            //            where cheq.IsActive == true && cheq.ChequeNumber != null
            //             && (model.DivisionId == null || dvzn.DivisionId == model.DivisionId)
            //             && (model.BankId == null || cheq.BankCode == model.BankId)
            //             && (model.FinancialYearCode == null || cheq.FinancialYearCode == model.FinancialYearCode)
            //             && (model.FromDate == null || DbFunctions.TruncateTime(cheq.VoucherDate) >= DbFunctions.TruncateTime(model.FromDate))
            //             && (model.ToDate == null || DbFunctions.TruncateTime(cheq.VoucherDate) <= DbFunctions.TruncateTime(model.ToDate))
            //            select new ChequeDispatchViewModel
            //            {
            //                ID = cheq.VoucherCode,
            //                FinancialYearCode = cheq.FinancialYearCode,
            //                PayModeId = cheq.ModeOfPaymentCode,
            //                ExVoucherCode = pvdl.ExpenseVoucherCode,
            //                ExVoucherNo = pvdl.ExpenseVoucherMaster.VoucherNumber,
            //                PyVoucherCode = cheq.VoucherCode,
            //                PyVoucherNo = cheq.VoucherNumber,
            //                ChequeDate = cheq.VoucherDate,
            //                DivisionId = dvzn.DivisionId,
            //                Division = dvzn.DivisionName,
            //                //RtgsChequeId = cheq.LockId,
            //                PartyId = cheq.PartyId,
            //                PartyCode = cheq.PartyMaster.PartyCode,
            //                PartyName = cheq.PartyMaster.PartyName,
            //                LedgerId = cheq.LedgerId,
            //                ChequeAmount = pvdl.AmountPaid,
            //                ChequeNumber = cheq.ChequeNumber,
            //                BankId = cheq.BankCode,
            //                BranchId = cheq.BranchCode,
            //                BankBranchCode = cheq.BranchMaster.Bank_BranchCode,
            //                BankName = cheq.BankMaster.bankName,
            //                BranchName = cheq.BranchMaster.branchName,
            //                Status = cheq.Status,
            //                IsActive = cheq.IsActive,
            //                WorkCode = evwr == null ? string.Empty : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == evwr.WorkCode).WorkCodeId,
            //                WorkCodeDescription = evwr == null ? string.Empty : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == evwr.WorkCode).WorkCodeDescription,
            //                ApproverI = string.Empty,
            //                ApproverII = string.Empty,
            //                ApproverNotes = string.Empty
            //            });
            //return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChecklistReportForCAAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;
            var expVoucherList = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                  join exd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>() on exv.VoucherCode equals exd.VoucherCode
                                  join ald in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on exd.AccountHeadCode equals ald.LedgerId
                                  from pvd in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                                      //from exd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().Where(x=>x.VoucherCode==exv.VoucherCode).DefaultIfEmpty()
                                  let pvc = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorDetail>().Where(v => v.ExpenseVoucherCode == exv.VoucherCode).ToList().Count
                                  let pv = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherVendorMaster>().FirstOrDefault(v => v.VoucherCode == pvd.VoucherCode)
                                  let edn = _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode).FirstOrDefault()
                                  let ewc = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>().Where(w => w.VoucherCode == exv.VoucherCode).FirstOrDefault()
                                  where exv.FYCode == model.FinancialYearCode && exv.IsActive == true && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true
                                  && (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                                  && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate)
                                  && DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate)
                                  select new TaxReportVM
                                  {
                                      ExVoucherCode = exv.VoucherCode,
                                      ExVoucherNo = exv.VoucherNumber,
                                      ExVoucherDate = exv.VoucherDate,
                                      PyVoucherNo = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherNumber : string.Empty,
                                      PyVoucherDate = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherDate : null,
                                      DepartmentId = exv.DepartmentId,
                                      Department = string.Empty,
                                      DivisionId = exv.SubDepartmentId,
                                      Division = exv.SubDepartmentId != null ? _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,
                                      //TaxableAmount = exv.Amount,
                                      //CGSTAmount = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().Where(x=>x.VoucherCode==exv.VoucherCode).Sum(s=>s.CGST),
                                      //SGSTAmount = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().Where(x => x.VoucherCode == exv.VoucherCode).Sum(s => s.SGST),
                                      //IGSTAmount = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().Where(x => x.VoucherCode == exv.VoucherCode).Sum(s => s.IGST),
                                      //GrossAmount = exv.GrossAmount,
                                      //NetPayable = exv.NetPayable,
                                      //PaidAmount = exv.NetPayable,
                                      TaxableAmount = pvc > 1 ? pvd.AmountPaid : exd.Amount,
                                      CGSTAmount = exd.CGST,
                                      SGSTAmount = exd.SGST,
                                      IGSTAmount = exd.IGST,
                                      GrossAmount = pvc > 1 ? pvd.AmountPaid : exd.GrossAmount,
                                      NetPayable = pvc > 1 ? pvd.AmountPaid : exd.PayableAmount,
                                      PaidAmount = exv.ExpenseVoucherDetails.Count > 1 ? exd.PayableAmount : pvd.AmountPaid,
                                      TDSAmount = exv.TDSTotal,
                                      ChequeNo = pvd != null ? (pvd.PaymentVoucherVendorMaster.ModeOfPaymentCode == 31 ? pvd.PaymentVoucherVendorMaster.ChequeIssueRTGSDispatch.ChequeNumber : pvd.PaymentVoucherVendorMaster.ChequeNumber) : string.Empty,
                                      BankId = pvd.PaymentVoucherVendorMaster.BankCode,
                                      BankName = pvd.PaymentVoucherVendorMaster.BankMaster.bankName,
                                      BranchId = pvd.PaymentVoucherVendorMaster.BranchCode,
                                      BankAccountNo = pvd.PaymentVoucherVendorMaster.BranchMaster.accountNumber,
                                      BranchAddress = pvd.PaymentVoucherVendorMaster.BranchMaster.branchName,
                                      BankBranchCode = pvd.PaymentVoucherVendorMaster.BranchMaster.Bank_BranchCode,
                                      Workcode = (ewc == null || ewc.WorkCode == 0) ? ald.LedgerName : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeId,
                                      WorkcodeDescription = exv.IsWorkCode == false ? (_fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(c => c.LedgerId == exd.AccountHeadCode).LedgerName) : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeDescription,
                                      //WorkcodeDescription = ewc == null ? (_fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(c=>c.LedgerId==exd.AccountHeadCode).LedgerName) : _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeDescription,
                                      PartyId = pvd.PaymentVoucherVendorMaster.VendorCode,
                                      PartyCode = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyCode,
                                      PartyName = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyName,
                                      PAN = pvd.PaymentVoucherVendorMaster.PartyMaster.PanNo,
                                      GSTNo = pvd.PaymentVoucherVendorMaster.PartyMaster.GSTNo,
                                      TaxTypeId = edn != null ? edn.DeductionId : 0,
                                      OtherDeduction = exv.OtherDeductionTotal,
                                      DeductionAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode).Sum(s => s.DeductionAmount) : 0,
                                      WithheldAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 133).Sum(s => s.DeductionAmount) : 0,
                                      PermanentDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && (d.DeductionMasterId == 134)).Sum(s => s.DeductionAmount) : 0,
                                      RecoveryOfMobilization = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 135).Sum(s => s.DeductionAmount) : 0,
                                      InterestOnMobilization = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 136).Sum(s => s.DeductionAmount) : 0,
                                      RecoveryOfSecuredAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 137).Sum(s => s.DeductionAmount) : 0,
                                      MescellaneousDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 138).Sum(s => s.DeductionAmount) : 0,
                                      CGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 139).Sum(s => s.DeductionAmount) : 0,
                                      SGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 140).Sum(s => s.DeductionAmount) : 0,
                                      IGSTTDS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 141).Sum(s => s.DeductionAmount) : 0,
                                      LabourCess = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 142).Sum(s => s.DeductionAmount) : 0,
                                      SecurityAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 143).Sum(s => s.DeductionAmount) : 0,
                                      PenaltyAmount = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 144).Sum(s => s.DeductionAmount) : 0,
                                      TEReportDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 145).Sum(s => s.DeductionAmount) : 0,
                                      BondPenalty = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && (d.DeductionMasterId == 146)).Sum(s => s.DeductionAmount) : 0,
                                      VariationPenalty = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 147).Sum(s => s.DeductionAmount) : 0,
                                      Royalty = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 148).Sum(s => s.DeductionAmount) : 0,
                                      LIC = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 149).Sum(s => s.DeductionAmount) : 0,
                                      CPF = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 150).Sum(s => s.DeductionAmount) : 0,
                                      VCPF = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 151).Sum(s => s.DeductionAmount) : 0,
                                      HRR = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 152).Sum(s => s.DeductionAmount) : 0,
                                      GPF = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 153).Sum(s => s.DeductionAmount) : 0,
                                      TRANS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 154).Sum(s => s.DeductionAmount) : 0,
                                      DACPF = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 155).Sum(s => s.DeductionAmount) : 0,
                                      BENOVALENT = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 156).Sum(s => s.DeductionAmount) : 0,
                                      ADACPF = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 157).Sum(s => s.DeductionAmount) : 0,
                                      OutstandingSalary = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 158).Sum(s => s.DeductionAmount) : 0,
                                      GLIS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 159).Sum(s => s.DeductionAmount) : 0,
                                      UnionFund = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && (d.DeductionMasterId == 160)).Sum(s => s.DeductionAmount) : 0,
                                      FoodGrainAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 161).Sum(s => s.DeductionAmount) : 0,
                                      CoSOCAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 162).Sum(s => s.DeductionAmount) : 0,
                                      VerificationFee = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 163).Sum(s => s.DeductionAmount) : 0,
                                      ReliefFund = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 164).Sum(s => s.DeductionAmount) : 0,
                                      CycleAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 165).Sum(s => s.DeductionAmount) : 0,
                                      MedAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 166).Sum(s => s.DeductionAmount) : 0,
                                      HBAAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 167).Sum(s => s.DeductionAmount) : 0,
                                      InterestOnHBA = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 168).Sum(s => s.DeductionAmount) : 0,
                                      VehicleAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 169).Sum(s => s.DeductionAmount) : 0,
                                      InterestOnVehicleAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 170).Sum(s => s.DeductionAmount) : 0,
                                      CPFAdvance = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 171).Sum(s => s.DeductionAmount) : 0,
                                      ChargeToWork = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 172).Sum(s => s.DeductionAmount) : 0,
                                      AdvanceDeduction = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 173).Sum(s => s.DeductionAmount) : 0,
                                      GovernmentVehicleRent = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 174).Sum(s => s.DeductionAmount) : 0,
                                      NPS = edn != null ? _fMSUnitOfWork.DbEntityContext.Set<ExpenseDeduction>().Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 175).Sum(s => s.DeductionAmount) : 0,
                                  });
            return expVoucherList.ToDataSourceResult(request);
        }

        public DataSourceResult GetRevenueHeadWiseReportAsDataSource(DataSourceRequest request, RevenueReportViewModel model)
        {
            //var list = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
            //            join rdtl in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>() on rcpt.ReceiptIncomeId equals rdtl.ReceiptIncomeId
            //            join rshd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on rdtl.ReceiptSubheadId equals rshd.ReceiptSubHeadId
            //            join rhdl in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on rdtl.ReceiptHeadId equals rhdl.ReceiptId
            //            join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on rcpt.DepartmentId equals dept.DepartmentId
            //            where rdtl.IsActive == true
            //            && (model.DepartmentId == null || rcpt.DepartmentId == model.DepartmentId)
            //            && (model.SectorId == null || rcpt.SectorId == model.SectorId)
            //            && (model.StartDate == null || DbFunctions.TruncateTime(rcpt.DepositeDate) >= DbFunctions.TruncateTime(model.StartDate))
            //            && (model.EndDate == null || DbFunctions.TruncateTime(rcpt.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
            //            //&& (model.FinancialYearCode == null || exv.FYCode == model.FinancialYearCode)
            //            select new
            //            {
            //                DepartmentId = rcpt.DepartmentId,
            //                Department = dept.DepartmentName,
            //                Amount = rdtl.TaxableAmount,
            //                ReceiptHeadId = rdtl.ReceiptHeadId,
            //                ReceiptHead = rhdl.ReceiptHead,
            //                ReceiptSubHeadId = rdtl.ReceiptSubheadId,
            //                ReceiptSubHead = rshd.ReceiptSubHead,
            //                SectorId = rcpt.SectorId,
            //                Sector = rcpt.SectorName
            //            }).GroupBy(g => new { g.ReceiptSubHeadId, g.ReceiptSubHead }).Select(b => new RevenueReportViewModel
            //            {
            //                ReceiptSubHeadId = b.Key.ReceiptSubHeadId,
            //                ReceiptSubHead = b.Key.ReceiptSubHead,
            //                ReceiptHeadId = b.Select(bn=>bn.ReceiptHeadId).FirstOrDefault(),
            //                RecieptHead = b.Select(bn=>bn.ReceiptHead).FirstOrDefault(),
            //                TotalAmount = b.Select(bn => bn.Amount).Sum(),
            //                DepartmentId = b.Select(bn => bn.DepartmentId).FirstOrDefault(),
            //                Department = b.Select(bn => bn.Department).FirstOrDefault(),
            //                SectorId = b.Select(bn => bn.SectorId).FirstOrDefault(),
            //                Sector = b.Select(bn => bn.Sector).FirstOrDefault()
            //            }).Where(a => model.DepartmentId == null || a.DepartmentId == model.DepartmentId).ToList();


            object[] parameters = { model.DepartmentId, model.SectorId, model.BankId, model.ReceiptHeadId, model.StartDate, model.EndDate };
            string spQuery = "[FMS].[USP_ReceiptHeadWiseReport] {0},{1},{2},{3},{4},{5}";
            var data = _fMSUnitOfWork.USPReceiptHeadWiseReport.ExecuteQuery(spQuery, parameters);
            var checklist = mapper.Map<List<USP_ReceiptHeadWiseReport_Result>>(data);

            var list = (from pd in data
                        select new
                        {
                            ReceiptHead = pd.ReceiptHead,
                            ReceiptSubHead = pd.ReceiptSubHead,
                            TotalAmount = pd.Amount
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPPaymentChecklistReportAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            object[] parameters = { model.FinancialYearCode, model.DivisionId, model.StartDate, model.EndDate };
            string spQuery = "[FMS].[USP_PaymentChecklistReport] {0},{1},{2},{3}";
            var data = _fMSUnitOfWork.USP_PaymentChecklistRepository.ExecuteQuery(spQuery, parameters);
            var checklist = mapper.Map<List<USPPaymentChecklistReportVM>>(data);

            var list = (from exv in data
                        select new TaxReportVM
                        {
                            ExVoucherCode = exv.ExVoucherCode,
                            ExVoucherNo = exv.ExVoucherNumber,
                            ExVoucherDate = exv.ExVoucherDate,
                            PyVoucherNo = exv.PyVoucherNumber,
                            PyVoucherDate = exv.PyVoucherDate,
                            DivisionId = exv.DivisionId,
                            Division = exv.Division,
                            GrossAmount = exv.GrossAmount,
                            TaxableAmount = exv.TaxableAmount,
                            NetPayable = exv.NetPayable,
                            PaidAmount = exv.NetPayable,
                            TDSAmount = exv.TDS,
                            CGSTAmount = exv.CGST,
                            SGSTAmount = exv.SGST,
                            IGSTAmount = exv.IGST,
                            BankBranchCode = exv.BankAccountCode,
                            Workcode = exv.WorkCode,
                            WorkcodeDescription = exv.WorkCodeDescription,
                            PartyId = exv.PartyId,
                            PartyCode = exv.PartyCode,
                            PartyName = exv.PartyName,
                            PAN = exv.PAN,
                            GSTNo = exv.GSTNo,
                            PermanentDeduction = exv.PermanentDeduction,
                            WithheldAmount = exv.Withheld,
                            CGSTTDS = exv.CGSTTDS,
                            SGSTTDS = exv.SGSTTDS,
                            IGSTTDS = exv.IGSTTDS,
                            LabourCess = exv.LabourCess,
                            SecurityAmount = exv.Security,
                            ContractBondNo = exv.ContractBondNo,
                            ContractWorkName = exv.ContractWorkName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPSummaryReceiptReportAsDataSource(DataSourceRequest request, SummaryReportVM model)
        {
            object[] parameters = { model.DepartmentId, model.BankId, model.ReceiptSubHeadId, model.StartDate, model.EndDate, model.ReportTypeId };
            string spQuery = string.Empty;
            if (model.ReportTypeId == 1)
            {
                spQuery = "[FMS].[USP_DepartmentReceiptReport] {0},{1},{2},{3},{4},{5}";
                var data = _fMSUnitOfWork.USP_DepartmentReceiptReport.ExecuteQuery(spQuery, parameters);
                //var checklist = mapper.Map<List<USP_DepartmentReceiptReport_Result>>(data);
                return data?.ToDataSourceResult(request);
            }
            if (model.ReportTypeId == 2)
            {
                spQuery = "[FMS].[USP_BankWiseReceiptReport] {0},{1},{2},{3},{4},{5}";
                var data = _fMSUnitOfWork.USP_BankWiseReceiptReport.ExecuteQuery(spQuery, parameters);
                var checklist = mapper.Map<List<SummaryReportVM>>(data);
                return checklist?.ToDataSourceResult(request);
            }
            if (model.ReportTypeId == 3)
            {
                spQuery = "[FMS].[USP_HeadWiseReceiptReport] {0},{1},{2},{3},{4},{5}";
                var data = _fMSUnitOfWork.USP_HeadWiseReceiptReport.ExecuteQuery(spQuery, parameters);
                var checklist = mapper.Map<List<SummaryReportVM>>(data);
                return checklist?.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
            //var data = _fMSUnitOfWork.USP_PaymentChecklistRepository.ExecuteQuery(spQuery, parameters);
            //var checklist = mapper.Map<List<SummaryReportVM>>(data);
            //return checklist?.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPSummaryPIReportAsDataSource(DataSourceRequest request, SummaryReportVM model)
        {
            object[] parameters = { model.StartDate, model.EndDate };
            string spQuery = string.Empty;
            if (model.ReportTypeId == 1)
            {
                spQuery = "[FMS].[USP_FMSPIReport] {0},{1}";
                var data = _fMSUnitOfWork.USP_FMSPIReport.ExecuteQuery(spQuery, parameters);
                var checklist = mapper.Map<List<SummaryReportVM>>(data);
                return checklist?.ToDataSourceResult(request);
            }
            if (model.ReportTypeId == 2)
            {
                spQuery = "[FMS].[USP_DivisionalPIReport] {0},{1}";
                var data = _fMSUnitOfWork.USP_DivisionalPIReport.ExecuteQuery(spQuery, parameters);
                var checklist = mapper.Map<List<SummaryReportVM>>(data);
                return checklist?.ToDataSourceResult(request);
            }
            if (model.ReportTypeId == 3)
            {
                object[] parameter = { model.DivisionId, model.StartDate, model.EndDate };
                spQuery = "[FMS].[USP_DivisionalBudgetTypePIReport] {0},{1},{2}";
                var data = _fMSUnitOfWork.USP_DivisionalBudgetTypePIReport.ExecuteQuery(spQuery, parameter);
                var checklist = mapper.Map<List<SummaryReportVM>>(data);
                return checklist?.ToDataSourceResult(request);
            }
            if (model.ReportTypeId == 4)
            {
                spQuery = "[FMS].[USP_HeadWisePIReport] {0},{1}";
                var data = _fMSUnitOfWork.USP_HeadWisePIReport.ExecuteQuery(spQuery, parameters);
                var checklist = mapper.Map<List<SummaryReportVM>>(data);
                return checklist?.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
            //var data = _fMSUnitOfWork.USP_PaymentChecklistRepository.ExecuteQuery(spQuery, parameters);
            //var checklist = mapper.Map<List<SummaryReportVM>>(data);
            //return checklist?.ToDataSourceResult(request);
        }

        public List<USPBankAccountReportVM> CallUSPBankAccountReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_BankAccountReport] {0}, {1},{2}";
            var data = _fMSUnitOfWork.USP_BankAccountReport.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USPBankAccountReportVM>>(data);
        }

        public DataSourceResult GetUSPBankAccountBalanceReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.BankID, model.StartDate, model.EndDate, model.FinancialYearCode };
            string spQuery = "[FMS].[USP_BankAccountBalanceReport] {0}, {1}, {2},{3}"; //BankId, Start Date ,End Date
            var data = _fMSUnitOfWork.USP_BankAccountBalanceReport.ExecuteQuery(spQuery, parameters);
            //var dt = mapper.Map<List<USPBankAccountBalanceReportVM>>(data);
            return data.ToDataSourceResult(request);
        }

        public List<USPTaxSummaryVM> GetUSPTaxSummaryRdlcReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_TaxSummary] {0}, {1}, {2}";
            var data = _fMSUnitOfWork.USP_TaxSummaryRepository.ExecuteQuery(spQuery, parameters);
            var lst = mapper.Map<List<USPTaxSummaryVM>>(data);
            return lst;
        }

        public List<USPDivisionalDetailPIReportVM> USPDivisionalDetailPIReport(ReportSearchParameter searchModel)
        {
            object[] parameters = { searchModel.DivisionId, searchModel.BudgetTypeId, searchModel.StartDate, searchModel.EndDate };
            string spQuery = "[FMS].[USP_DivisionalDetailPIReport] {0}, {1}, {2},{3}";
            var data = _fMSUnitOfWork.USPDivisionalDetailPIReport.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USPDivisionalDetailPIReportVM>>(data);
        }

        public List<USPDepartmentByHeadPIReportVM> GetUSPDepartmentPIRByHeadName(ReportSearchParameter searchModel)
        {
            object[] parameters = { searchModel.DepartmentId, searchModel.StartDate, searchModel.EndDate, searchModel.ReportTypeId };
            string spQuery = "[FMS].[USP_DepartmentByHeadPIReport] {0}, {1}, {2},{3}";
            var data = _fMSUnitOfWork.USPDepartmentByHeadPIReport.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USPDepartmentByHeadPIReportVM>>(data);
        }

        public List<USPDepartmentMasterPIReportVM> GetUSPDepartmentMasterPIRByHeadName(ReportSearchParameter searchModel)
        {
            object[] parameters = { searchModel.DepartmentId, searchModel.StartDate, searchModel.EndDate, searchModel.ReportTypeId };
            string spQuery = "[FMS].[USP_DepartmentMasterPIReport] {0}, {1}, {2},{3}";
            var data = _fMSUnitOfWork.USPDepartmentMasterPIReport.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USPDepartmentMasterPIReportVM>>(data);
        }

        public List<USPPartyLedgerReportVM> USPPartyPaymentLedgerReport(ReportSearchParameter _Parameter)
        {
            object[] parameters = { _Parameter.VendorPartyId, _Parameter.LedgerDate, _Parameter.EndDate, _Parameter.ReportTypeId };
            string spQuery = "[FMS].[USP_PartyLedgerReport] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USPPartyLedgerReport.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USPPartyLedgerReportVM>>(data);
        }

        public List<USPPartyLedgerSummaryReportVM> USPPartyPaymentLedgerSummaryReport(ReportSearchParameter _Parameter)
        {
            object[] parameters = { _Parameter.VendorPartyId, _Parameter.LedgerDate, _Parameter.EndDate, _Parameter.ReportTypeId };
            string spQuery = "[FMS].[USP_PartyLedgerSummaryReport] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USPPartyLedgerSummaryReport.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<USPPartyLedgerSummaryReportVM>>(data);
        }

        public DataSourceResult GetUSPCentralAccountPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.DivisionId, model.LedgerDate, model.EndDate };
            string spQuery = "[FMS].[USP_CentralAccountPaymentReport] {0}, {1}, {2}";
            var data = _fMSUnitOfWork.USPCentralAccountPaymentReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPCentralAccountPaymentReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPPaymentDeductionReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.DivisionId, model.LedgerDate, model.EndDate, model.DeductionTypeId };
            string spQuery = "[FMS].[USP_PaymentDeductionReport] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USPPaymentDeductionReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPPaymentDeductionReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPChallanReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.StartDate, model.EndDate, model.ReceiptHeadId, model.BankID, model.BranchID, model.ReportTypeId, model.DepartmentId };
            string spQuery = "[FMS].[USP_ChallanReceiptReport] {0}, {1}, {2},{3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USPChallanReceiptReport.ExecuteQuery(spQuery, parameters);
            //var _report = mapper.Map<List<USPPaymentDeductionReportVM>>(data);
            //return _report.ToDataSourceResult(request);
            var list = (from chl in data
                        select new ReceiptChallanViewModel
                        {

                            ChallanId = chl.ChallanId,
                            TotalAmount = chl.TotalAmount,
                            DepositDate = chl.DepositDate,
                            ChallanDate = chl.ChallanDate,
                            ClearanceDate = chl.ClearanceDate,
                            ReferenceId = chl.ReceiptId,
                            ReferenceNo = chl.PaymentReferenceNo,
                            RegistrationId = chl.RegistrationId,
                            PropertyNo = chl.PropertyNo,
                            DepartmentId = chl.DepartmentId,
                            Department = chl.DepartmentName,
                            Allottee = chl.AllotteeName,
                            Applicant = chl.AllotteeName,
                            Address = chl.AllotteeAddress,
                            BankId = chl.BankId,
                            BankName = chl.BankName,
                            BankCode = chl.BankCode,
                            BranchId = chl.BranchID,
                            BranchName = chl.BranchName,
                            AccountNo = chl.AccountNumber,
                            ActionType = chl.UserName
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPDeductionReportAsDataSource(DataSourceRequest request, TaxReportVM model)
        {
            object[] parameters = { model.DivisionId, model.StartDate, model.EndDate, model.TaxTypeId };
            string spQuery = "[FMS].[USP_PaymentDeductionReport] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USPPaymentDeductionReport.ExecuteQuery(spQuery, parameters);
            //var _report = mapper.Map<List<USPPaymentDeductionReportVM>>(data);

            var list = (from ddn in data
                        select new TaxReportVM
                        {
                            DepartmentId = ddn.DepartmentId,
                            Department = ddn.DepartmentName,
                            Division = ddn.DivisionName,
                            DivisionId = ddn.DivisionId,
                            ExVoucherCode = ddn.ExVoucherCode,
                            ExVoucherNo = ddn.ExVoucherNo,
                            PyVoucherDate = ddn.PyVoucherDate,
                            PartyCode = ddn.PartyCode,
                            PartyName = ddn.PartyName,
                            GrossAmount = ddn.GrossAmount,
                            TaxableAmount = ddn.GrossAmount,
                            NetPayable = ddn.PaidAmount,
                            PaidAmount = ddn.PaidAmount,
                            DeductionAmount = ddn.DeductionAmount,
                            TaxTypeId = ddn.DeductionTypeId,
                            TaxTypeName = ddn.DeductionType,
                            FinancialYearCode = ddn.FYCode
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptChallanDetailAsDataSource(DataSourceRequest request, ReceiptChallanViewModel challan)
        {
            var list = (from chln in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                        join ctrn in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>() on chln.Id equals ctrn.Challan_Master_Id
                        join rhed in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on ctrn.Subhead_Id equals rhed.ReceiptSubHeadId
                        let rcpt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Where(r => r.ChallanNo == chln.Challan_Id).FirstOrDefault()
                        where chln.Id == challan.Id
                        select new ReceiptChallanViewModel
                        {
                            Id = chln.Id,
                            ChallanId = chln.Challan_Id,
                            RegistrationId = chln.Rid,
                            DepartmentId = chln.Department_Id,
                            Department = chln.DepartmentMaster.DepartmentName,
                            SectorId = chln.Sector_Id,
                            Sector = chln.Sector_Name,
                            BlockId = chln.Block_Id,
                            Block = chln.Block_Name,
                            PlotNo = chln.Plot_No,
                            Allottee = chln.Allottee,
                            Applicant = chln.Allottee,
                            Address = chln.Address,
                            MobileNo = chln.Mobile_No,
                            Email = chln.Email,
                            ChallanDate = chln.Generate_Date,
                            BankId = chln.Bank_Id,
                            BankName = chln.BankMaster.bankName,
                            BankCode = chln.BranchMaster.Bank_BranchCode,
                            BranchId = chln.Branch_Id,
                            BranchName = chln.BranchMaster.branchName,
                            //AccountNo = chln.BranchMaster.accountNumber,
                            AccountNo = chln.Account_Number,
                            IFSCCode = chln.IFSCCode,
                            PAN = chln.PAN,
                            GSTNo = chln.GST_No,
                            TotalAmount = chln.TotalAmount,
                            ConsumerNumber = chln.FormNumber,
                            BillPeriod = chln.ReceivedFromOrg,
                            ConsumerType = chln.ReceivedFrom,
                            DivisionId = chln.CategoryTypeId,
                            PaymentMode = chln.PaymentMode,
                            OldChallanId = chln.OldChallanId,
                            JalChallanId = chln.OldChallanId,
                            ReceiptRefId = rcpt.VoucherNo,
                            ReferenceId = rcpt.VoucherNo,
                            ReferenceNo = rcpt.SourceReferenceNo,
                            DepositDate = rcpt.DepositeDate,
                            ClearanceDate = rcpt.ClearanceDate,
                            PropertyNo = chln.Sector_Name + "/" + (string.IsNullOrEmpty(chln.Block_Name) ? "NA" : chln.Block_Name) + "-" + chln.Plot_No,
                            ReceiptHeadId = ctrn.Subhead_Id,
                            ReceiptHead = rhed.ReceiptSubHead,
                            DebitAmount = (ctrn.Subhead_Id == 622 || ctrn.Subhead_Id == 633 || ctrn.Subhead_Id == 635) ? ctrn.Amount : 0,
                            CreditAmount = (ctrn.Subhead_Id == 622 || ctrn.Subhead_Id == 633 || ctrn.Subhead_Id == 635) ? 0 : ctrn.Amount,
                            ActionType = "Print Challan"
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetJalDivisionalReceiptReportAsDataSource(DataSourceRequest request, ReportSearchParameter rspm)
        {
            object[] parameters = { rspm.DivisionId, rspm.ReceiptHeadId, rspm.StartDate, rspm.EndDate };
            string spQuery = "[FMS].[USP_JalDivisionalReceiptReport] {0}, {1}, {2},{3}";
            var data = _fMSUnitOfWork.USPJalDivisionalReceiptReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPJalDivisionalReceiptReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetJalReceiptDetailReportAsDataSource(DataSourceRequest request, ReportSearchParameter rspm)
        {
            object[] parameters = { rspm.DivisionId, rspm.ReceiptHeadId, rspm.StartDate, rspm.EndDate };
            string spQuery = "[FMS].[USP_JalReceiptDetailReport] {0}, {1}, {2},{3}";
            var data = _fMSUnitOfWork.USPJalReceiptDetailReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPJalReceiptDetailReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USPLandChecklistReport(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.FinancialYearCode, 1062, model.StartDate, model.EndDate };
            string spQuery = "[FMS].[USP_LandChecklistReport] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USPLandChecklistReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPLandChecklistReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USPLandChecklistSummaryReport(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.FinancialYearCode, 1062, model.StartDate, model.EndDate };
            string spQuery = "[FMS].[USP_LandChecklistSummaryReport] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USPLandChecklistSummaryReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPLandChecklistSummaryReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USPReceiptDetailReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            object[] parameters = { rpm.StartDate, rpm.EndDate, rpm.ReceiptHeadId, rpm.BankID, rpm.BranchID, rpm.ReportTypeId, rpm.DepartmentId };
            string spQuery = "[FMS].[USP_ReceiptDetailReport] {0}, {1}, {2}, {3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USPReceiptDetailReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPReceiptDetailReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPReceiptSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            object[] parameters = { rpm.StartDate, rpm.EndDate, rpm.ReceiptHeadId, rpm.BankID, rpm.BranchID, rpm.ReportTypeId, rpm.DepartmentId };
            string spQuery = "[FMS].[USP_ReceiptSummaryReport] {0}, {1}, {2}, {3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USPReceiptSummaryReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPReceiptSummaryReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetUSPBudgetSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            object[] parameters = { rpm.FinancialYearCode, rpm.BudgetTypeId, rpm.DivisionId };
            string spQuery = "[FMS].[USP_BudgetSummaryReport] {0},{1},{2}";
            var data = _fMSUnitOfWork.USPBudgetSummaryReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USPBudgetSummaryReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetMCLRReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            var data = _fMSUnitOfWork.DbEntityContext.Set<MCLR>().ToList();
            var _report = mapper.Map<List<MCLRViewModel>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetGSTMasterReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            var data = _fMSUnitOfWork.DbEntityContext.Set<GSTMasterDetail>().ToList();
            var _report = mapper.Map<List<GSTMasterDetailVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public ReceiptChallanReportVM GetChallanReceiptIncomeByChallanId(ReceiptChallanReportVM model)
        {
            var data = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                        join chln in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>() on rcpt.ChallanNo equals chln.Challan_Id
                        join bank in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on rcpt.BankCode equals bank.Bank_BranchCode
                        from cnfg in _fMSUnitOfWork.DbEntityContext.Set<Configuration>().Where(c => c.ConfigurationId == rcpt.PaymentReceiveTypeId).DefaultIfEmpty()
                        from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == chln.CategoryTypeId).DefaultIfEmpty()
                        where rcpt.ReceiptIncomeId == model.ReceiptIncomeId
                        select new ReceiptChallanReportVM
                        {
                            ReceiptIncomeId = rcpt.ReceiptIncomeId,
                            ChallanId = rcpt.ChallanNo,
                            RegistrationId = rcpt.RegId,
                            ReceiptRefId = rcpt.VoucherNo,
                            ReceiptDate = rcpt.VoucherDate,
                            TransactionId = rcpt.SourceReferenceNo,
                            ReferenceId = rcpt.SourceReferenceNo,
                            TotalAmount = rcpt.ChallanAmount,
                            DepartmentId = rcpt.DepartmentId,
                            Department = rcpt.DepartmentName,
                            SectorId = rcpt.SectorId,
                            Sector = rcpt.SectorName,
                            BlockId = rcpt.BlockId,
                            Block = rcpt.BlockName,
                            PlotNo = rcpt.PlotName,
                            PropertyNo = rcpt.SectorName + "/" + (string.IsNullOrEmpty(rcpt.BlockName) ? "NA" : rcpt.BlockName) + "-" + rcpt.PlotName,
                            Applicant = rcpt.ApplicantName,
                            Address = rcpt.ApplicantAddress,
                            Depositor = rcpt.DepositorName,
                            DepositDate = rcpt.DepositeDate,
                            ClearanceDate = rcpt.ClearanceDate,
                            GSTNo = rcpt.GSTNo,
                            BankId = rcpt.BankId,
                            BankCode = rcpt.BankCode,
                            BankName = bank.BankMaster.bankName,
                            BranchId = bank.branchId,
                            BranchName = bank.branchName,
                            BankAccountNo = bank.accountNumber,
                            PaymentModeId = rcpt.PaymentReceiveTypeId,
                            PaymentMode = cnfg.ConfigText,
                            Description = rcpt.Description,
                            MobileNo = chln.Mobile_No,
                            Email = chln.Email,
                            PAN = chln.PAN,
                            ChallanDate = chln.Generate_Date,
                            AccountNo = chln.Account_Number,
                            IFSCCode = chln.IFSCCode,
                            ChallanType = chln.PaymentMode,
                            DivisionId = dvzn != null ? dvzn.DivisionId : chln.Department_Id,
                            Division = dvzn != null ? dvzn.DivisionName : chln.DepartmentMaster.DepartmentName,
                            OldChallanId = chln.OldChallanId,
                            ConsumerNo = chln.FormNumber,
                            ConnectionType = chln.ReceivedFrom,
                            BillPeriod = chln.ReceivedFromOrg,
                            ReceiptStatus = rcpt.CanEditReceipt == false ? "CANCELLED" : "SUCCESS"
                        }).FirstOrDefault();
            //if(data != null)
            //{

            //}
            return data;
        }

        public List<ReceiptChallanTransReportVM> GetChallanReceiptIncomeDetailsByChallanId(ReceiptChallanTransReportVM model)
        {
            var _receipts = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                             join rdtl in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>() on rcpt.ReceiptIncomeId equals rdtl.ReceiptIncomeId
                             join rhdn in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on rdtl.ReceiptHeadId equals rhdn.ReceiptId
                             join rshd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on rdtl.ReceiptSubheadId equals rshd.ReceiptSubHeadId
                             from cnfg in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(c => c.LedgerId == rdtl.SubDepositHeadId).DefaultIfEmpty()
                             where rcpt.ReceiptIncomeId == model.ReceiptIncomeId && rdtl.IsActive != false
                             select new ReceiptChallanTransReportVM
                             {
                                 Id = rcpt.ReceiptIncomeId,
                                 ReceiptHeadId = rdtl.ReceiptHeadId,
                                 ReceiptHead = rhdn.ReceiptHead,
                                 ReceiptSubHeadId = rdtl.ReceiptSubheadId,
                                 ReceiptSubHead = rshd.ReceiptSubHead,
                                 LedgerId = rdtl.SubDepositHeadId,
                                 LedgerName = cnfg.LedgerName,
                                 Amount = rdtl.TaxableAmount
                             }).ToList();
            return _receipts;
        }

        public List<USPOneDayCashPaymentReportVM> USPOneDayCashPaymentReport(ReportSearchParameter rspmodel)
        {
            object[] parameters = { rspmodel.VoucherDate };
            string spQuery = "[FMS].[USP_OneDayCashPaymentReport] {0}";
            var data = _fMSUnitOfWork.USPOneDayCashPaymentReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USPOneDayCashPaymentReportVM>>(data);
            //return _report.ToDataSourceResult(request);
            return _report;
        }

        public DataSourceResult CashPaymentStatementReport(DataSourceRequest request, ReportSearchParameter rspmodel)
        {
            var list = (from cvm in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherMaster>()
                        join cvd in _fMSUnitOfWork.DbEntityContext.Set<CashVoucherDetail>() on cvm.VoucherCode equals cvd.VoucherCode
                        join dvz in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on cvm.DivisionId equals dvz.DivisionId
                        join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on cvd.VendorCode equals pat.PartyId
                        join cld in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on cvd.AccountHeadCode equals cld.LedgerId
                        let wcod = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == cvd.WorkCodeId)
                        where cvd.VendorCode != null && cvm.IsActive == true && cvd.IsActive == true
                        && (rspmodel.StartDate == null || DbFunctions.TruncateTime(cvm.VoucherDate) >= DbFunctions.TruncateTime(rspmodel.StartDate))
                        && (rspmodel.EndDate == null || DbFunctions.TruncateTime(cvm.VoucherDate) <= DbFunctions.TruncateTime(rspmodel.EndDate))
                        select new CashPaymentReportVM
                        {
                            ID = cvd.ID,
                            VoucherCode = cvm.VoucherCode,
                            VoucherNumber = cvm.VoucherNumber,
                            VoucherDate = cvm.VoucherDate,
                            DivisionId = cvm.DivisionId,
                            Division = dvz.DivisionName,
                            RefVoucherCode = cvm.RefVoucherCode,
                            Description = cvm.Description,
                            Status = cvm.Status,
                            IsActive = cvm.IsActive,
                            EntryDate = cvm.EntryDate,
                            FinancialYearCode = cvm.FinancialYearCode,
                            RegisterNo = cvm.RegisterNo,
                            OpeningBalance = cvm.OpeningBalance,
                            ClosingBalance = cvm.ClosingBalance,
                            Remarks = cvm.Remarks,
                            AccountHeadCode = cvd.AccountHeadCode,
                            AccountHead = cld.LedgerName,
                            WorkCodeId = cvd.WorkCodeId,
                            WorkCode = wcod != null ? wcod.WorkCodeId : "",
                            VendorCode = cvd.VendorCode,
                            VendorName = pat.PartyName,
                            Debit = cvd.Debit,
                            Credit = cvd.Credit
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult USPReceiptByAmountReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            object[] parameters = { rpm.StartDate, rpm.EndDate, rpm.MinAmount, rpm.MaxAmount, rpm.ReceiptHeadId, rpm.ReportTypeId, rpm.DepartmentId };
            string spQuery = "[FMS].[USP_ReceiptAmountReport] {0},{1},{2},{3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USPReceiptAmountReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USPReceiptAmountReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USPBankChallanStatementReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            object[] parameters = { rpm.StartDate, rpm.EndDate, rpm.BankID, rpm.BranchID, rpm.DepartmentId, rpm.PaymentModeId };
            string spQuery = "[FMS].[USP_BankChallanStatementReport] {0},{1},{2},{3},{4},{5}";
            var data = _fMSUnitOfWork.USPBankChallanStatementReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USPBankChallanStatementReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USPReceiptReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            object[] parameters = { rpm.StartDate, rpm.EndDate, rpm.ReceiptHeadId, rpm.BankID, rpm.BranchID, rpm.ReportTypeId, rpm.DepartmentId };
            string spQuery = "[FMS].[USP_DCReceiptReport] {0},{1},{2},{3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USP_DCReceiptReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USP_DCReceiptReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USPPropertyLedgerDetailsAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            if (rpm.LedgerTypeId == 2)
            {
                object[] parameters = { rpm.Regid, rpm.Sector, rpm.Block, rpm.DepartmentId, rpm.PropertyTypeId, rpm.ReportTypeId };
                string spQuery = "[FMS].[USP_GeneralPropertyLedger] {0},{1},{2},{3},{4},{5}";
                var data = _fMSUnitOfWork.USP_GeneralPropertyLedgerReport.ExecuteQuery(spQuery, parameters);
                var _report = mapper.Map<List<USP_GeneralPropertyLedgerVM>>(data);
                return _report.ToDataSourceResult(request);
            }
            else
            {
                object[] parameters = { rpm.Regid, rpm.SectionName, rpm.Block, rpm.PlotNo, rpm.DepartmentId, rpm.ReportTypeId };
                string spQuery = "[FMS].[USP_PropertyLedgerDetail] {0},{1},{2},{3},{4},{5}";
                var data = _fMSUnitOfWork.USP_PropertyLedgerDetail.ExecuteQuery(spQuery, parameters);
                var _report = mapper.Map<List<USP_PropertyLedgerDetailVM>>(data);
                return _report.ToDataSourceResult(request);
            }
        }

        public VUPropertyAllotmentSummaryVM VUPropertyAllotmentSummary(ReportSearchParameter reportSearchParameter)
        {
            var _property = _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>().FirstOrDefault(r => r.RegistrationId.ToString() == reportSearchParameter.Regid);
            var data = mapper.Map<VUPropertyAllotmentSummaryVM>(_property);
            return data;
        }

        public VUGeneralPropertySummaryVM VUGeneralPropertyAllotmentSummary(ReportSearchParameter model)
        {
            var _property = _fMSUnitOfWork.DbEntityContext.Set<VUGeneralPropertySummary>().FirstOrDefault(r => r.RegistrationId.ToString() == model.Regid);
            var data = mapper.Map<VUGeneralPropertySummaryVM>(_property);
            return data;
        }

        public DataSourceResult GST_TDSPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.FinancialYearCode, rsp.DivisionId, rsp.StartDate, rsp.EndDate };
            string spQuery = "[FMS].[GST_TDSPaymentCA] {0},{1},{2},{3}";
            var data = _fMSUnitOfWork.USP_GST_TDSPaymentCA.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<GST_TDS_PaymentCAVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USP_DivisionalPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.DivisionId, rsp.FinancialYearCode, rsp.StartDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_DivisionalFinancialReport] {0},{1},{2},{3}";
            var data = _fMSUnitOfWork.USP_DivisionalFinancialReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USP_DivisionalFinancialReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public VoucherReportViewModel GetPaymentReportDetailByVoucherCode(VoucherReportViewModel model)
        {
            var ExV = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>().FirstOrDefault(c => c.VoucherCode == model.VoucherCode);
            if (ExV != null)
            {
                var _VoucherCode = model.VoucherCode;
                var _DivisionId = ExV.SubDepartmentId;
                var _OrderTypeId = ExV.ProjectOrderTypeId;
                var _PartyId = ExV.ContractorVendorCode;

                var cb = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                          join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on exv.VoucherCode equals evd.VoucherCode
                          join dvz in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on exv.SubDepartmentId equals dvz.DivisionId
                          join wcr in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>() on exv.VoucherCode equals wcr.VoucherCode
                          //join wcd in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>() on wcr.WorkCode equals wcd.WorkId
                          let wcd = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == wcr.WorkCode)
                          let cbn = _fMSUnitOfWork.DbEntityContext.Set<ContractBondDetail>().FirstOrDefault(c => c.DivisionId == _DivisionId && c.BondTypeId == _OrderTypeId && c.ProjectId == evd.ProjectId && c.IsActive == true)
                          where exv.VoucherCode == model.VoucherCode
                          select new ContractBondViewModel
                          {
                              Id = cbn != null ? cbn.Id : 0,
                              ExVoucherCode = exv.VoucherCode,
                              ExVoucherNo = exv.VoucherNumber,
                              ExVoucherDate = exv.VoucherDate,
                              DivisionId = exv.SubDepartmentId,
                              Division = dvz.DivisionName,
                              ProjectId = cbn.ProjectId,
                              WorkName = cbn == null ? exv.Description : cbn.WorkName,
                              PartyJobNo = cbn.PartyJobNo,
                              ContractBondNo = cbn == null ? evd.Description : cbn.ContractBondNo,
                              StartDate = cbn.StartDate,
                              CompletionDate = cbn.CompletionDate,
                              ActualCompletionDate = cbn.ActualCompletionDate,
                              ContractBondAmount = cbn.ContractBondAmount,
                              WorkCodeId = cbn.WorkCodeId,
                              WorkCode = wcd.WorkCodeId,
                              WorkCodeDescription = wcd.WorkCodeDescription,
                              BondTypeId = cbn.BondTypeId,
                              PMS_OrderId = cbn.PMS_OrderId,
                              PMS_ProjectId = cbn.PMS_ProjectId,
                              UptodateAmount = 0
                          }).FirstOrDefault();

                var _vinfo = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                              join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on exv.VoucherCode equals evd.VoucherCode
                              join dvz in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on exv.SubDepartmentId equals dvz.DivisionId
                              join wcr in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>() on exv.VoucherCode equals wcr.VoucherCode
                              let wcd = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == wcr.WorkCode)
                              let inv = _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>().FirstOrDefault(c => c.InvoiceCode.Trim() == exv.ReferenceNumber.Trim())
                              where exv.VoucherCode == model.VoucherCode
                              select new VoucherInvoiceReportVM
                              {
                                  Id = inv != null ? inv.Id : 0,
                                  ExVoucherId = exv.VoucherCode,
                                  ExVoucherNo = exv.VoucherNumber,
                                  ExVoucherDate = exv.VoucherDate,
                                  DivisionId = exv.SubDepartmentId,
                                  Division = dvz.DivisionName,
                                  InvoiceCode = exv.ReferenceNumber,
                                  InvoiceDate = exv.InvoiceDate,
                                  ProjectId = inv.ProjectId,
                                  WSOrderId = inv.OrderId,
                                  PartyId = exv.PartyId,
                                  JobNo = inv.JobNo != null ? inv.JobNo : inv.WorkRefCode,
                                  WorkingBondNo = inv != null ? inv.BondReferenceNo : "",
                                  WorkRefCode = inv != null ? inv.WorkRefCode : "",
                                  WorkDescription = inv != null ? inv.WorkDescription : evd.Description,
                                  StartDate = inv.StartDate,
                                  EndDate = inv.EndDate,
                                  CompletionDate = inv.CompletionDate,
                                  ExtensionDate = inv.ExtensionDate,
                                  BondAmount = inv.BondAmount,
                                  VariationAmount = inv.VariationAmount,
                                  TotalBondAmount = inv.RevisedAmount,
                                  WorkCodeId = inv.WorkCodeId,
                                  WorkCode = wcd.WorkCodeId,
                                  WorkCodeDescription = wcd.WorkCodeDescription,
                                  BondTypeId = exv.ProjectOrderTypeId,
                                  BondType = exv.ProjectType,
                                  InvoiceNo = exv.InvoiceNo,
                                  BillNo = exv.PaymentTerm,
                                  DivisionRegisterNo = exv.DivisionRegisterNo,
                                  CentralRegisterNo = exv.CentralAccountRegisterNo,
                                  SanctionOfficer = inv.SanctionOfficer,
                                  OfficerName = inv.OfficerName,
                                  TaxableAmount = exv.Amount,
                                  GSTAmount = exv.TotalGST,
                                  GrossAmount = exv.GrossAmount,
                                  TDSAmount = exv.TDSTotal,
                                  DeductionAmount = exv.OtherDeductionTotal,
                                  PayableAmount = exv.NetPayable,
                                  FinancialYear = exv.FYCode,
                                  UptodateAmount = exv.GrossAmount
                              }).FirstOrDefault();
                if (_vinfo.BondTypeId == 1)
                {
                    var _Project = _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>().FirstOrDefault(x => x.ProjectId == _vinfo.ProjectId);
                    _vinfo.WorkDescription = _Project.ProjectName;
                    var _Invoice = _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>().FirstOrDefault(x => x.InvoiceCode.Trim() == _vinfo.InvoiceCode.Trim());
                    _vinfo.UptodateAmount = _Invoice.TotalUptodateAmount;
                }

                model.VoucherInvoiceVM = _vinfo;

                if (ExV.IsWorkCode == false)
                {
                    var _AccountHeadCode = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().FirstOrDefault(z => z.VoucherCode == model.VoucherCode).AccountHeadCode;
                    var _AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _AccountHeadCode).LedgerName;
                    if (cb != null)
                    {
                        cb.WorkCodeDescription = _AccountHead;
                    }
                }

                model.ContractBondVM = cb;

                var partylist = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                 join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on exv.VoucherCode equals evd.VoucherCode
                                 join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on evd.PartyId equals pat.PartyId
                                 where exv.VoucherCode == _VoucherCode
                                 select new PartyViewModel
                                 {
                                     PartyId = exv.ContractorVendorCode,
                                     PartyCode = evd.PartyCode,
                                     PartyName = evd.PartyName,
                                     PartyNameAndCode = evd.PartyName + " [" + evd.PartyCode + "]",
                                     PartyAddress = evd.PartyAddress,
                                     CorrespondAddress = pat.CorrespondenceAddress,
                                     MobileNo = evd.MobileNo,
                                     Email = evd.Email,
                                     PAN = evd.PAN,
                                     GSTNo = evd.GSTNo,
                                     BankName = evd.BankName,
                                     BranchAddress = evd.BranchAddress,
                                     IFSCode = evd.IFSC,
                                     AccountNo = evd.AccountNo,
                                     PartyAmount = evd.PayAmount,
                                     PartyTypeId = pat.PartyTypeId,
                                     EntityTypeId = pat.EntityTypeId
                                 }).ToList();
                model.PartyList = partylist;

                object[] parameters = { model.VoucherCode, null, null, null };
                string spQuery = "[FMS].[USP_ExVoucherTransaction] {0},{1},{2},{3}";
                var data = _fMSUnitOfWork.USP_ExVoucherTransactionReport.ExecuteQuery(spQuery, parameters);
                var _report = mapper.Map<List<USP_ExVoucherTransactionVM>>(data).ToList();

                model.ExVoucherTransactionList = _report;

                object[] parameters2 = { model.VoucherCode, null };
                string spQuery2 = "[FMS].[USP_PyVoucherTransaction] {0},{1}";
                var data2 = _fMSUnitOfWork.USP_PyVoucherTransactionReport.ExecuteQuery(spQuery2, parameters2);
                var _report2 = mapper.Map<List<USP_PyVoucherTransactionVM>>(data2).ToList();

                model.PyVoucherTransactionList = _report2;

                var _RvInfo = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>().FirstOrDefault(x => x.ExVoucherCode == _vinfo.ExVoucherId);
                if (_RvInfo != null)
                {
                    var _ReVoucher = new ReVoucherReportVM
                    {
                        VoucherCode = _RvInfo.VoucherCode,
                        VoucherNumber = _RvInfo.VoucherNumber,
                        VoucherDate = _RvInfo.VoucherDate,
                        TaxableAmount = _RvInfo.TaxableAmount,
                        GSTAmount = _RvInfo.GSTAmount,
                        TDSAmount = _RvInfo.TDSAmount,
                        GrossAmount = _RvInfo.GrossAmount,
                        DeductionAmount = _RvInfo.DeductionAmount,
                        PayableAmount = _RvInfo.PayableAmount,
                        PartyId = _RvInfo.PartyId,
                        PartyCode = _RvInfo.PartyCode,
                        PartyName = _RvInfo.PartyName,
                        PartyAddress = _RvInfo.PartyAddress,
                        BankName = _RvInfo.BankName,
                        BranchAddress = _RvInfo.BranchAddress,
                        IFSC = _RvInfo.IFSC,
                        AccountNo = _RvInfo.AccountNo,
                        Description = _RvInfo.Description,
                        ExVoucherCode = _RvInfo.ExVoucherCode,
                        ExVoucherNo = _RvInfo.ExVoucherNo,
                        PyVoucherCode = _RvInfo.PyVoucherCode,
                        PyVoucherNo = _RvInfo.PyVoucherNo,
                        ReVoucherCode = _RvInfo.ReVoucherCode,
                        ReVoucherNo = _RvInfo.ReVoucherNo
                    };
                    if (_RvInfo.ReVoucherCode == null)
                    {
                        var _party = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(x => x.PartyId == _vinfo.PartyId);
                        _ReVoucher.RvPartyId = _vinfo.PartyId;
                        _ReVoucher.RvPartyCode = _vinfo.PartyCode;
                        _ReVoucher.RvPartyName = _vinfo.PartyName;
                        _ReVoucher.RvPartyAddress = _party.PartyAddress;
                        _ReVoucher.RvBankName = _party.BankName;
                        _ReVoucher.RvBranchAddress = _party.BranchName;
                        _ReVoucher.RvIFSC = _party.IFSCode;
                        _ReVoucher.RvAccountNo = _party.PartyAcno;
                        _ReVoucher.RvMobileNo = _party.MobileNo;
                        _ReVoucher.RvEmail = _party.EmailId;
                        _ReVoucher.RvPAN = _party.PanNo;
                        _ReVoucher.RvGSTNo = _party.GSTNo;

                        model.ReverseVoucherVM = _ReVoucher;
                    }
                    else
                    {
                        var _ExReversal = (from exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>()
                                           join eod in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on exv.VoucherCode equals eod.VoucherCode
                                           where exv.VoucherCode == _RvInfo.ReVoucherCode
                                           select new ReVoucherReportVM
                                           {
                                               ReVoucherCode = exv.VoucherCode,
                                               ReVoucherNo = exv.VoucherNumber,
                                               RvPartyId = eod.PartyId,
                                               RvPartyCode = eod.PartyCode,
                                               RvPartyName = eod.PartyName,
                                               RvPartyAddress = eod.PartyAddress,
                                               RvBankName = eod.BankName,
                                               RvBranchAddress = eod.BranchAddress,
                                               RvAccountNo = eod.AccountNo,
                                               RvIFSC = eod.IFSC,
                                               RvMobileNo = eod.MobileNo,
                                               RvEmail = eod.Email,
                                               RvPAN = eod.PAN,
                                               RvGSTNo = eod.GSTNo
                                           }).FirstOrDefault();
                        model.ReverseVoucherVM = _ExReversal;
                    }
                }

                var _RvInfo2 = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>().FirstOrDefault(x => x.ReVoucherCode == _vinfo.ExVoucherId);
                if (_RvInfo2 != null)
                {
                    var _party2 = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(x => x.PartyId == _RvInfo2.PartyId);
                    var _ReVoucher2 = new ReVoucherReportVM
                    {
                        RvPartyId = _RvInfo2.PartyId,
                        RvPartyCode = _RvInfo2.PartyCode,
                        RvPartyName = _RvInfo2.PartyName,
                        RvPartyAddress = _RvInfo2.PartyAddress,
                        RvBankName = _RvInfo2.BankName,
                        RvBranchAddress = _RvInfo2.BranchAddress,
                        RvIFSC = _RvInfo2.IFSC,
                        RvAccountNo = _RvInfo2.AccountNo,
                        RvMobileNo = _party2.MobileNo,
                        RvEmail = _party2.EmailId,
                        RvPAN = _party2.PanNo,
                        RvGSTNo = _party2.GSTNo
                    };
                    model.ReverseVoucherVM = _ReVoucher2;
                }
            }
            return model;
        }

        public DataSourceResult GetRTGSInformationReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.StartDate, model.EndDate, model.BankID, model.BranchID, model.LockRefId, model.IsDispatched, model.FinancialYearCode };
            string spQuery = "[FMS].[USP_RTGSPaymentDetail] {0},{1},{2},{3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USP_RTGSPaymentDetailReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USP_RTGSPaymentDetailVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetPaymentPendencyReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            var list = (from pay in _fMSUnitOfWork.DbEntityContext.Set<VUPaymentVoucherSummary>()
                        where (model.FinancialYearCode == null || pay.FinancialYear == model.FinancialYearCode)
                        && (model.DivisionId == null || pay.DivisionId == model.DivisionId)
                        && (model.BankID == null || pay.PyBankId == model.BankID)
                        && (model.PaymentModeId == null || pay.PaymentModeId == model.PaymentModeId)
                        && (model.LockRefId == null || pay.RTGS_Id == model.LockRefId)
                        && (model.IsDispatched == null || pay.IsPyDispatched == model.IsDispatched)
                        && (model.StartDate == null || DbFunctions.TruncateTime(pay.PyVoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                        && (model.EndDate == null || DbFunctions.TruncateTime(pay.PyVoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
                        select new VUPaymentVoucherSummaryVM
                        {
                            FinancialYear = pay.FinancialYear,
                            ExVoucherCode = pay.ExVoucherCode,
                            ExVoucherNo = pay.ExVoucherNo,
                            ExVoucherDate = pay.ExVoucherDate,
                            DepartmentId = pay.DepartmentId,
                            Department = pay.Department,
                            DivisionId = pay.DivisionId,
                            Division = pay.Division,
                            GrossAmount = pay.GrossAmount,
                            NetPayable = pay.NetPayable,
                            TotalTDS = pay.TotalTDS,
                            TotalGST = pay.TotalGST,
                            TotalDeduction = pay.TotalDeduction,
                            Description = pay.Description,
                            IsExActive = pay.IsExActive,
                            IsExApproved = pay.IsExApproved,
                            ProjectName = pay.ProjectName,
                            ContractBond = pay.ContractBond,
                            BondTypeId = pay.BondTypeId,
                            BondType = pay.BondType,
                            PyVoucherCode = pay.PyVoucherCode,
                            PyVoucherNo = pay.PyVoucherNo,
                            PyVoucherDate = pay.PyVoucherDate,
                            PyBankId = pay.PyBankId,
                            PyBankName = pay.PyBankName,
                            PyPartyId = pay.PyPartyId,
                            PartyName = pay.PartyName,
                            PartyCode = pay.PartyCode,
                            PaymentModeId = pay.PaymentModeId,
                            PaymentMode = pay.PaymentMode,
                            IsPyDispatched = pay.IsPyDispatched,
                            PyChequeNo = pay.PyChequeNo,
                            PyChequeDate = pay.PyChequeDate,
                            RTGS_Id = pay.RTGS_Id,
                            LockId = pay.LockId,
                            RTGS_Amount = pay.RTGS_Amount,
                            RTGS_ChequeNo = pay.RTGS_ChequeNo,
                            RTGS_ChequeDate = pay.RTGS_ChequeDate,
                            IsRTGS_Dispatched = pay.IsRTGS_Dispatched,
                            IsRTGS_ChequePrinted = pay.IsRTGS_ChequePrinted,
                            RTGS_VoucherDate = pay.RTGS_VoucherDate,
                            RTGS_Modified = pay.RTGS_Modified,
                            ExUserName = pay.ExUserName,
                            ExUserFullName = pay.ExUserFullName,
                            PyUserName = pay.PyUserName,
                            PyUserFullName = pay.PyUserFullName,
                            PyPendency = pay.PyPendency,
                            PayDelayed = pay.PayDelayed,
                            PayStatus = pay.PayStatus,
                            PayChequeNo = pay.PayChequeNo,
                            PaymentDate = pay.PaymentDate
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetProjectPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.DivisionId, model.PartyId, model.WorkCodeId };
            string spQuery = "[PMS].[USP_ProjectPaymentSummaryReport] {0},{1},{2}";
            var data = _fMSUnitOfWork.USP_ProjectPaymentSummaryReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USP_ProjectPaymentSummaryReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult GetWorkSupplyOrderPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.StartDate, model.EndDate, model.ReportTypeId, model.DivisionId, model.DepartmentId, model.SectionId, model.WorkCodeId, model.FinancialYearCode };
            string spQuery = "[PMS].[USP_WorkSupplyOrderSummaryReport] {0},{1},{2},{3},{4},{5},{6},{7}";
            var data = _fMSUnitOfWork.USP_WorkSupplyOrderSummaryReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USP_WorkSupplyOrderSummaryReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public List<USP_BudgetDivisionalReportVM> USPBudgetDivisionalReport(ReportSearchParameter searchModel)
        {
            object[] parameters = { searchModel.FinancialYearCode };
            string spQuery = "[FMS].[USP_BudgetDivisionalReport] {0}";
            //var data = _fMSUnitOfWork.USP_BudgetDivisionalReport.ExecuteQuery(spQuery, parameters);
            //var _report = mapper.Map<List<USP_BudgetDivisionalReportVM>>(data);

            var data = _fMSUnitOfWork.DbEntityContext.Database.SqlQuery<USP_BudgetDivisionalReport_Result>(spQuery, parameters);
            var _report = mapper.Map<List<USP_BudgetDivisionalReportVM>>(data);
            return _report;
        }

        public DataSourceResult USPReceiptDetailReportByAmountAsDataSource(DataSourceRequest request, ReportSearchParameter rpm)
        {
            object[] parameters = { rpm.StartDate, rpm.EndDate, rpm.MinAmount, rpm.MaxAmount, rpm.ReceiptHeadId, rpm.ReportTypeId, rpm.DepartmentId };
            string spQuery = "[FMS].[USP_ReceiptDetailReportByAmount] {0},{1},{2},{3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USP_ReceiptDetailReportByAmount.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_ReceiptDetailReportByAmountVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public RTGSDispatchMasterVM SaveRTGSDispatchedPayment(RTGSDispatchMasterVM model)
        {
            var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().FirstOrDefault(r => r.VoucherCode == model.VoucherCode);
            var _ExCheque = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(r => r.ID == model.VoucherCode);
            if (_rtgs == null)
            {
                var data = new RTGSDispatchMaster
                {
                    VoucherCode = _ExCheque.ID,
                    VoucherNumber = _ExCheque.VoucherNumber,
                    LockId = _ExCheque.LockID,
                    ChequeNumber = _ExCheque.ChequeNumber,
                    ChequeAmount = _ExCheque.ChequeAmount,
                    ChequeDate = _ExCheque.ChequeDate,
                    IsDispatched = true,
                    DispatchDate = model.DispatchDate,
                    DispatchNo = model.DispatchNo,
                    IsPaidByBank = true,
                    BankClearanceDate = model.BankClearanceDate,
                    Description = model.Description,
                    IsChequePrinted = _ExCheque.IsChequePrinted,
                    ChequePrintDate = _ExCheque.ChequePrintDate,

                    BankId = _ExCheque.BranchMaster.bankId,
                    BranchId = _ExCheque.BranchId,
                    PaymentModeId = 31,
                    StatusId = 1,
                    FinancialYearCode = _ExCheque.FinancialYearCode,
                    AmountInWords = Utility.ConvertNumberIntoWords((long)model.ChequeAmount),
                    CreatedOn = DateTime.Now
                };
                _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().Add(data);

                _ExCheque.DispatchNo = _ExCheque.DispatchNo == null ? model.DispatchNo : _ExCheque.DispatchNo;
                _ExCheque.DispatchDate = _ExCheque.DispatchDate == null ? model.DispatchDate : _ExCheque.DispatchDate;
                _ExCheque.IsPaidByBank = _ExCheque.IsPaidByBank == null ? true : _ExCheque.IsPaidByBank;
                _ExCheque.BankClearanceDate = _ExCheque.BankClearanceDate == null ? model.BankClearanceDate : _ExCheque.BankClearanceDate;

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                return model;
            }
            else
            {
                _ExCheque.DispatchNo = _ExCheque.DispatchNo == null ? model.DispatchNo : _ExCheque.DispatchNo;
                _ExCheque.DispatchDate = _ExCheque.DispatchDate == null ? model.DispatchDate : _ExCheque.DispatchDate;
                _ExCheque.IsPaidByBank = _ExCheque.IsPaidByBank == null ? true : _ExCheque.IsPaidByBank;
                _ExCheque.BankClearanceDate = _ExCheque.BankClearanceDate == null ? model.BankClearanceDate : _ExCheque.BankClearanceDate;

                _rtgs.DispatchDate = model.DispatchDate;
                _rtgs.DispatchNo = model.DispatchNo;
                _rtgs.IsPaidByBank = true;
                _rtgs.BankClearanceDate = model.BankClearanceDate;
                _rtgs.AmountInWords = Utility.ConvertNumberIntoWords((long)model.ChequeAmount);

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                return model;
            }
        }

        public RTGSDispatchMasterVM GetRTGSDispatchPayment(RTGSDispatchMasterVM model)
        {
            var _rtgs = _fMSUnitOfWork.DbEntityContext.Set<ChequeIssueRTGSDispatch>().FirstOrDefault(r => r.ID == model.Id);
            if (_rtgs != null)
            {
                var data = new RTGSDispatchMasterVM
                {
                    Id = _rtgs.ID,
                    VoucherCode = _rtgs.ID,
                    VoucherNumber = _rtgs.VoucherNumber,
                    LockId = _rtgs.LockID,
                    ChequeNumber = _rtgs.ChequeNumber,
                    ChequeAmount = _rtgs.ChequeAmount,
                    ChequeDate = _rtgs.ChequeDate,
                    IsDispatched = _rtgs.IsDispatch,
                    IsChequePrinted = _rtgs.IsChequePrinted,
                    BankId = _rtgs.BranchMaster.bankId,
                    BankName = _rtgs.BranchMaster.BankMaster.bankName,
                    BankCode = _rtgs.BranchMaster.Bank_BranchCode,
                    BranchId = _rtgs.BranchId,
                    BranchAddress = _rtgs.BranchMaster.branchName,
                    IFSC = _rtgs.BranchMaster.IFSCcode,
                    AccountNo = _rtgs.BranchMaster.accountNumber,
                    PaymentModeId = 31,
                    StatusId = 1,
                    FinancialYearCode = _rtgs.FinancialYearCode,
                    AmountInWords = Utility.ConvertNumberIntoWords((long)_rtgs.ChequeAmount)
                };
                var _dispatch = _fMSUnitOfWork.DbEntityContext.Set<RTGSDispatchMaster>().FirstOrDefault(v => v.VoucherCode == data.VoucherCode);
                if (_dispatch != null)
                {
                    data.DispatchNo = _dispatch.DispatchNo;
                    data.DispatchDate = _dispatch.DispatchDate;
                    data.IsPaidByBank = _dispatch.IsPaidByBank;
                    data.BankClearanceDate = _dispatch.BankClearanceDate;
                }
                return data;
            }
            else
            {
                model.VoucherCode = 0;
                return model;
            }
        }

        public DataSourceResult USP_BudgetTypePaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.DivisionId, rsp.FinancialYearCode, rsp.StartDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_BudgetTypePaymentReport] {0},{1},{2},{3}";
            var data = _fMSUnitOfWork.USP_BudgetTypePaymentReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_BudgetTypePaymentReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USP_DivisionalBudgetTypePaymentAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.DivisionId, rsp.BudgetTypeId, rsp.FinancialYearCode, rsp.StartDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_DivisionalBudgetTypePayment] {0},{1},{2},{3},{4}";
            var data = _fMSUnitOfWork.USP_DivisionalBudgetTypePayment.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_DivisionalBudgetTypePaymentVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USP_DivisionalWorkCodeBudgetTypePaymentAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.DivisionId, rsp.BudgetTypeId, rsp.FinancialYearCode, rsp.StartDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_DivisionalWorkCodeBudgetTypePayment] {0},{1},{2},{3},{4}";
            var data = _fMSUnitOfWork.USP_DivisionalWorkCodeBudgetTypePayment.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_DivisionalWorkCodeBudgetTypePaymentVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USP_OutsourcingPaymentSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.FinancialYearCode, rsp.DivisionId, rsp.WorkCodeId, rsp.PartyId, rsp.StartDate, rsp.EndDate, rsp.ReportDataTypeId };
            string spQuery = "[FMS].[USP_OutsourcingPaymentSummary] {0},{1},{2},{3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USP_OutsourcingPaymentSummary.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_OutsourcingPaymentSummaryVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USP_OutsourcingPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.FinancialYearCode, rsp.DivisionId, rsp.WorkCodeId, rsp.PartyId, rsp.StartDate, rsp.EndDate, rsp.ReportDataTypeId };
            string spQuery = "[FMS].[USP_OutsourcingPaymentReport] {0},{1},{2},{3},{4},{5},{6}";
            var data = _fMSUnitOfWork.USP_OutsourcingPaymentReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_OutsourcingPaymentReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USP_RTGSSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.StartDate, rsp.EndDate, rsp.BankID, rsp.FinancialYearCode };
            string spQuery = "[FMS].[USP_RTGSSummaryReport] {0},{1},{2},{3}";
            var data = _fMSUnitOfWork.USP_RTGSSummaryReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_RTGSSummaryReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public DataSourceResult USP_ChequeSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.StartDate, rsp.EndDate, rsp.BankID, rsp.PaymentModeId, rsp.FinancialYearCode };
            string spQuery = "[FMS].[USP_ChequeSummaryReport] {0},{1},{2},{3},{4}";
            var data = _fMSUnitOfWork.USP_ChequeSummaryReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_ChequeSummaryReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public PartyMasterVM GetPartyInformationDetailByPartyId(PartyMasterVM model)
        {
            var list = (from pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                        let cfgpt = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigId == pat.PartyTypeId && c.ConfigType == "PARTY_TYPE")
                        let cfget = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigId == pat.EntityTypeId && c.ConfigType == "ENTITY_TYPE")
                        where pat.PartyId == model.PartyId
                        select new PartyMasterVM
                        {
                            PartyId = pat.PartyId,
                            PartyName = pat.PartyName,
                            PartyTypeId = pat.PartyTypeId,
                            PartyCode = pat.PartyCode,
                            LedgerName = pat.LedgerName,
                            IsActive = pat.IsActive,
                            BankName = pat.BankName,
                            BranchName = pat.BranchName,
                            IFSCode = pat.IFSCode,
                            PartyAcno = pat.PartyAcno,
                            PanNo = pat.PanNo,
                            GSTNo = pat.GSTNo,
                            PhoneNo = pat.PhoneNo,
                            MobileNo = pat.MobileNo,
                            EmailId = pat.EmailId,
                            PartyAddress = pat.PartyAddress,
                            CorrespondenceAddress = pat.CorrespondenceAddress,
                            TinTanNo = pat.TinTanNo,
                            ServiceTaxNo = pat.ServiceTaxNo,
                            EntityTypeId = pat.EntityTypeId,
                            AuthorizedSignatory = pat.AuthorizedSignatory,
                            EmployeeId = pat.EmployeeId,
                            Gender = pat.Gender,
                            FatherName = pat.FatherName,
                            MotherName = pat.MotherName,
                            MaritalStatus = pat.MaritalStatus,
                            AadhaarNumber = pat.AadhaarNumber,
                            CreatedBy = pat.CreatedBy,
                            CreatedOn = pat.CreatedOn,
                            ModifiedBy = pat.ModifiedBy,
                            ModifiedOn = pat.ModifiedOn,
                            OrganizationId = pat.OrganizationId,
                            CategoryID = pat.CategoryID,
                            OccupationID = pat.OccupationID,
                            Religion = pat.Religion,
                            FaxNumber = pat.FaxNumber,
                            YearlyTurnover = pat.YearlyTurnover,
                            AnnualIncome = pat.AnnualIncome,
                            PartyTypeName = cfgpt != null ? cfgpt.ConfigValue : "",
                            EntityType = cfget != null ? cfget.ConfigValue : "",
                            PartyWithCode = pat.PartyName + " [" + pat.PartyCode + "]",
                            IsBeneficiary = pat.IsBeneficiary,
                            BeneficiaryName = pat.BeneficiaryName,
                            BeneficiaryAddress = pat.BeneficiaryAddress,
                            BeneficiaryMobileNo = pat.BeneficiaryMobileNo,
                            BeneficiaryEmail = pat.BeneficiaryEmail,
                            BeneficiaryAccountNo = pat.BeneficiaryAccountNo,
                            BeneficiaryBank = pat.BeneficiaryBank,
                            BeneficiaryBankBranch = pat.BeneficiaryBankBranch,
                            BeneficiaryIFSC = pat.BeneficiaryIFSC,
                            BeneficiaryPAN = pat.BeneficiaryPAN,
                            BeneficiaryGSTNo = pat.BeneficiaryGSTNo
                        }).FirstOrDefault();
            return list;
        }

        public VoucherInvoiceMasterVM GetVoucherInvoiceDetailById(VoucherInvoiceMasterVM model)
        {
            var _Invoice = (from inv in _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>()
                            join dvn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on inv.DivisionId equals dvn.DivisionId
                            join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on inv.PartyId equals pat.PartyId
                            let wc = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == inv.WorkCodeId)
                            let cfg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x => x.ConfigType.ToUpper() == "ORDER_TYPE" && x.ConfigId == inv.BondTypeId)
                            let usr = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUserDetail>().FirstOrDefault(u => u.UserRefId == inv.ApproverId)
                            where inv.Id == model.Id
                            select new VoucherInvoiceMasterVM
                            {
                                Id = inv.Id,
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
                                OrderDate = inv.OrderDate,
                                InvoiceDate = inv.InvoiceDate,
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
                                EstimatedBalance = inv.EstimatedBalance
                            }).FirstOrDefault();
            return _Invoice;
        }

        public List<USP_TDS_SummaryReportVM> GetUSP_TDS_SummaryRdlcReport(object[] parameters)
        {
            string spQuery = "[FMS].[USP_TDS_SummaryReport] {0}, {1}, {2}";
            var data = _fMSUnitOfWork.USP_TDS_SummaryRepository.ExecuteQuery(spQuery, parameters);
            var lst = mapper.Map<List<USP_TDS_SummaryReportVM>>(data);
            return lst;
        }

        public List<USP_AdministrativeExpenseReportVM> GetUSPAdministrativeExpenseReport(ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.FinancialYearCode, rsp.DivisionId, rsp.LedgerId, rsp.StartDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_AdministrativeExpenseReport] {0},{1},{2},{3},{4}";
            var data = _fMSUnitOfWork.USP_AdministrativeExpenseReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_AdministrativeExpenseReportVM>>(data);
            return _report;
        }

        public List<USP_AdministrativeExpenseSummaryReportVM> GetUSPAdministrativeExpenseSummaryReport(ReportSearchParameter rsp)
        {
            object[] parameters = { rsp.FinancialYearCode, rsp.DivisionId, rsp.LedgerId, rsp.StartDate, rsp.EndDate };
            string spQuery = "[FMS].[USP_AdministrativeExpenseSummaryReport] {0},{1},{2},{3},{4}";
            var data = _fMSUnitOfWork.USP_AdministrativeExpenseSummaryReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_AdministrativeExpenseSummaryReportVM>>(data);
            return _report;
        }

        public DataSourceResult GetAdministrativeExpenseReportAsDataSource(DataSourceRequest request, ReportSearchParameter model)
        {
            object[] parameters = { model.FinancialYearCode, model.DivisionId, model.LedgerId, model.StartDate, model.EndDate };
            string spQuery = "[FMS].[USP_AdministrativeExpenseReport] {0},{1},{2},{3},{4}";
            var data = _fMSUnitOfWork.USP_AdministrativeExpenseReport.ExecuteQuery(spQuery, parameters).ToList();
            var _report = mapper.Map<List<USP_AdministrativeExpenseReportVM>>(data);
            return _report.ToDataSourceResult(request);
        }

        public VoucherReportViewModel GetReversePaymentReportDetailByVoucherCode(VoucherReportViewModel model)
        {
            var _vinfo = (from rev in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>()
                          join exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on rev.ExVoucherCode equals exv.VoucherCode
                          join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on exv.VoucherCode equals evd.VoucherCode
                          join dvz in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on exv.SubDepartmentId equals dvz.DivisionId
                          join wcr in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherWorkDetailsRelation>() on exv.VoucherCode equals wcr.VoucherCode
                          let wcd = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(wc => wc.WorkId == wcr.WorkCode)
                          let inv = _fMSUnitOfWork.DbEntityContext.Set<VoucherInvoiceMaster>().FirstOrDefault(c => c.InvoiceCode.Trim() == exv.ReferenceNumber.Trim())
                          where rev.VoucherCode == model.VoucherCode
                          select new VoucherInvoiceReportVM
                          {
                              Id = inv != null ? inv.Id : 0,
                              ReVoucherId = rev.VoucherCode,
                              ReVoucherNo = rev.VoucherNumber,
                              ReVoucherDate = rev.VoucherDate,
                              ExVoucherId = rev.ExVoucherCode, //exv.VoucherCode,
                              ExVoucherNo = rev.ExVoucherNo, //exv.VoucherNumber,
                              ExVoucherDate = exv.VoucherDate,
                              DivisionId = exv.SubDepartmentId,
                              Division = dvz.DivisionName,
                              InvoiceCode = exv.ReferenceNumber,
                              InvoiceDate = exv.InvoiceDate,
                              ProjectId = inv.ProjectId,
                              WSOrderId = inv.OrderId,
                              PartyId = exv.PartyId,
                              JobNo = inv.JobNo != null ? inv.JobNo : inv.WorkRefCode,
                              WorkingBondNo = inv != null ? inv.BondReferenceNo : "",
                              WorkRefCode = inv != null ? inv.WorkRefCode : "",
                              WorkDescription = inv != null ? inv.WorkDescription : evd.Description,
                              StartDate = inv.StartDate,
                              EndDate = inv.EndDate,
                              CompletionDate = inv.CompletionDate,
                              ExtensionDate = inv.ExtensionDate,
                              BondAmount = inv.BondAmount,
                              VariationAmount = inv.VariationAmount,
                              TotalBondAmount = inv.RevisedAmount == null ? inv.BondAmount : inv.RevisedAmount,
                              WorkCodeId = inv.WorkCodeId,
                              WorkCode = wcd.WorkCodeId,
                              WorkCodeDescription = wcd.WorkCodeDescription,
                              BondTypeId = exv.ProjectOrderTypeId,
                              BondType = exv.ProjectType,
                              InvoiceNo = exv.InvoiceNo,
                              BillNo = exv.PaymentTerm,
                              DivisionRegisterNo = exv.DivisionRegisterNo,
                              CentralRegisterNo = exv.CentralAccountRegisterNo,
                              SanctionOfficer = inv.SanctionOfficer,
                              OfficerName = inv.OfficerName,
                              TaxableAmount = exv.Amount,
                              GSTAmount = exv.TotalGST,
                              GrossAmount = exv.GrossAmount,
                              TDSAmount = exv.TDSTotal,
                              DeductionAmount = exv.OtherDeductionTotal,
                              PayableAmount = exv.NetPayable,
                              FinancialYear = exv.FYCode,
                              UptodateAmount = exv.GrossAmount
                          }).FirstOrDefault();
            if (_vinfo.BondTypeId == 1)
            {
                var _Project = _fMSUnitOfWork.DbEntityContext.Set<ProjectInformation>().FirstOrDefault(x => x.ProjectId == _vinfo.ProjectId);
                _vinfo.WorkDescription = _Project.ProjectName;
                var _Invoice = _fMSUnitOfWork.DbEntityContext.Set<ProjectInvoiceInfo>().FirstOrDefault(x => x.InvoiceCode.Trim() == _vinfo.InvoiceCode.Trim());
                _vinfo.UptodateAmount = _Invoice.TotalUptodateAmount;
            }

            model.VoucherInvoiceVM = _vinfo;

            //if (ExV.IsWorkCode == false)
            //{
            //    var _AccountHeadCode = _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherDetail>().FirstOrDefault(z => z.VoucherCode == model.VoucherCode).AccountHeadCode;
            //    var _AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _AccountHeadCode).LedgerName;
            //    if (cb != null)
            //    {
            //        cb.WorkCodeDescription = _AccountHead;
            //    }
            //}

            //model.ContractBondVM = cb;

            var partylist = (from exv in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>()
                             join evd in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on exv.ExVoucherCode equals evd.VoucherCode
                             join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on exv.PartyId equals pat.PartyId
                             where exv.VoucherCode == _vinfo.ReVoucherId
                             select new PartyViewModel
                             {
                                 PartyId = exv.PartyId,
                                 PartyCode = exv.PartyCode,
                                 PartyName = exv.PartyName,
                                 PartyNameAndCode = exv.PartyName + " [" + exv.PartyCode + "]",
                                 PartyAddress = exv.PartyAddress,
                                 CorrespondAddress = pat.CorrespondenceAddress,
                                 MobileNo = pat.MobileNo,
                                 Email = pat.EmailId,
                                 PAN = pat.PanNo,
                                 GSTNo = pat.GSTNo,
                                 BankName = exv.BankName,
                                 BranchAddress = exv.BranchAddress,
                                 IFSCode = exv.IFSC,
                                 AccountNo = exv.AccountNo,
                                 PartyAmount = evd.PayAmount,
                                 PartyTypeId = pat.PartyTypeId,
                                 EntityTypeId = pat.EntityTypeId
                             }).ToList();
            model.PartyList = partylist;

            object[] parameters = { _vinfo.ExVoucherId, null, null, null };
            string spQuery = "[FMS].[USP_ExVoucherTransaction] {0},{1},{2},{3}";
            var data = _fMSUnitOfWork.USP_ExVoucherTransactionReport.ExecuteQuery(spQuery, parameters);
            var _report = mapper.Map<List<USP_ExVoucherTransactionVM>>(data).ToList();

            model.ExVoucherTransactionList = _report;

            object[] parameters2 = { _vinfo.ExVoucherId, null };
            string spQuery2 = "[FMS].[USP_PyVoucherTransaction] {0},{1}";
            var data2 = _fMSUnitOfWork.USP_PyVoucherTransactionReport.ExecuteQuery(spQuery2, parameters2);
            var _report2 = mapper.Map<List<USP_PyVoucherTransactionVM>>(data2).ToList();

            model.PyVoucherTransactionList = _report2;

            var _RvInfo = _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>().FirstOrDefault(x => x.ExVoucherCode == _vinfo.ExVoucherId);
            if (_RvInfo != null && _RvInfo.ReVoucherCode != null)
            {
                var _reinfo = (from rev in _fMSUnitOfWork.DbEntityContext.Set<PaymentVoucherReversal>()
                               join exv in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherMaster>() on rev.ReVoucherCode equals exv.VoucherCode
                               join eod in _fMSUnitOfWork.DbEntityContext.Set<ExpenseVoucherOrderDetail>() on rev.ReVoucherCode equals eod.VoucherCode
                               where rev.VoucherCode == model.VoucherCode
                               select new ReVoucherReportVM
                               {
                                   VoucherCode = rev.VoucherCode,
                                   VoucherNumber = rev.VoucherNumber,
                                   VoucherDate = rev.VoucherDate,
                                   ExVoucherCode = rev.ExVoucherCode,
                                   ExVoucherNo = rev.ExVoucherNo,
                                   ReVoucherCode = rev.ReVoucherCode,
                                   ReVoucherNo = rev.ReVoucherNo,
                                   ReVoucherDate = exv.VoucherDate,
                                   RvPartyId = eod.PartyId,
                                   RvPartyCode = eod.PartyCode,
                                   RvPartyName = eod.PartyName,
                                   RvPartyAddress = eod.PartyAddress,
                                   RvBankName = eod.BankName,
                                   RvBranchAddress = eod.BranchAddress,
                                   RvIFSC = eod.IFSC,
                                   RvAccountNo = eod.AccountNo,
                                   RvMobileNo = eod.MobileNo,
                                   RvEmail = eod.Email,
                                   RvPAN = eod.PAN,
                                   RvGSTNo = eod.GSTNo
                               }).FirstOrDefault();

                model.ReverseVoucherVM = _reinfo;
            }
            
            return model;
        }

        public DataSourceResult GetProjectStatusReportAsDataSource(DataSourceRequest request, ParameterViewModel model)
        {
            try
            {
                //object[] parameters = { model.ReportType };
                //string spQuery = "[Epms].[usp_ProjectAllReports_s] {0}";
                //var result = mapper.Map<List<ProjectReportVM>>(_fMSUnitOfWork.usp_ProjectAllReports_s_ResultRepository.ExecuteQuery(spQuery, parameters));

                object[] parameters = { model.FinancialYear,model.DepartmentId,model.DivisionId,model.ProjectTypeId,model.StartDate,model.EndDate,model.StatusId };
                string spQuery = "[Epms].[USP_ProjectStatusReport] {0},{1},{2},{3},{4},{5},{6}";
                var result = mapper.Map<List<USP_ProjectStatusReportVM>>(_fMSUnitOfWork.USP_ProjectStatusRepository.ExecuteQuery(spQuery, parameters));
                return result.ToDataSourceResult(request);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetProjectStatusByDivisionAsDatasSource(DataSourceRequest request, ParameterViewModel model)
        {
            try
            {
                object[] parameters = { model.StartDate, model.EndDate, model.ProjectTypeId, model.DivisionId, model.DepartmentId, model.StatusId, model.FinancialYear };
                string spQuery = "[Epms].[USP_ProjectSummaryReport] {0},{1},{2},{3},{4},{5},{6}";
                var result = mapper.Map<List<USP_ProjectSummaryReportVM>>(_fMSUnitOfWork.USP_ProjectSummaryRepository.ExecuteQuery(spQuery, parameters));
                return result.ToDataSourceResult(request);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public string GetERPReportAsHTML(object[] parameters)
        //{
        //    try
        //    {
        //        string htmlcontent = string.Empty;
        //        string spQuery = "[FMS].[usp_GetERPReports]";
        //        var data = _fMSUnitOfWork.usp_GetERPReportsResultRepository.ExecuteQuery(spQuery, parameters);
        //        var data2 = data.ToList();
        //        foreach (var item in data2)
        //        {
        //            if (item.HtmlContent != null || item.HtmlContent != "")
        //            {
        //                htmlcontent = htmlcontent + item.HtmlContent;
        //            }
        //        }
        //        return htmlcontent;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}
        
    }
}
