//using NST.Noida.ERP.FMS.Entity.DbContextEntities.FMSEntities;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Budget;
using NST.Noida.ERP.FMS.Repository.Payment.JournalVoucherRepository;
using NST.Noida.ERP.FMS.Repository.Payment.ExpenseVoucherRepository;
using NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherOtherRepository;
using NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherVendorRepository;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers;
using System;
using System.Data.Entity;
using NST.Noida.ERP.FMS.Repository.Setup;
using NST.Noida.ERP.FMS.Repository.Payroll;
using NST.Noida.ERP.FMS.Repository.AcctClosure;
using NST.Noida.ERP.FMS.Repository.AcctTransaction;
using NST.Noida.ERP.FMS.Repository.Challan;

//using NST.Noida.ERP.FMS.Entity.DbContextEntities.FMSEntities;

namespace NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations
{
    public class FMSUnitOfWork : UnitOfWork
    {
        public FMSUnitOfWork() : base(new NoidaFMSEntities())
        {

        }

        public IFMSBudgetRepository BudgetRepository
        {
            get { return GetCustomRepository<IFMSBudgetRepository>(); }
        }

        public IFMSChallanRepository ChallanRepository
        {
            get { return GetCustomRepository<IFMSChallanRepository>(); }
        }

        public IFMSRepository<usp_getWorkCodeBudgetDetails_Result> USP_GetWorkCodeBudgetDetails_ResultRepository
        {
            get { return GetGenericRepository<usp_getWorkCodeBudgetDetails_Result>(); }
        }

        public IReceiptRepository ReceiptRepository
        {
            get { return GetCustomRepository<IReceiptRepository>(); }
        }
        //public IFMSRepository<ConfigureRole> ConfigureRoleRepository
        //{
        //    get { return GetGenericRepository<ConfigureRole>(); }
        //}
        public IFMSRepository<Configuration> ConfigurationRepository
        {
            get { return GetGenericRepository<Configuration>(); }
        }
        public IFMSRepository<BankMaster> BankMasterRepository
        {
            get { return GetGenericRepository<BankMaster>(); }
        }
        public IFMSRepository<DepartmentMaster> DepartmentMasterRepository
        {
            get { return GetGenericRepository<DepartmentMaster>(); }
        }
        public IFMSRepository<BranchMaster> BranchMasterRepository
        {
            get { return GetGenericRepository<BranchMaster>(); }
        }

        public IFMSRepository<FinancialYear> FinancialYearRepository
        {
            get { return GetGenericRepository<FinancialYear>(); }
        }

        //public IFMSRepository<ProjectInfo> ProjectRepository
        //{
        //    get { return GetGenericRepository<ProjectInfo>(); }
        //}

        public IFMSRepository<ConfigurationMaster> MasterDataRepository
        {
            get { return GetGenericRepository<ConfigurationMaster>(); }
        }

        public IFMSRepository<Sector> SectorRepository
        {
            get { return GetGenericRepository<Sector>(); }
        }

        public IFMSRepository<Block> BlockRepository
        {
            get { return GetGenericRepository<Block>(); }
        }

        public IFMSRepository<Village> ViialgeRepository
        {
            get { return GetGenericRepository<Village>(); }
        }

        public IFMSRepository<SectorMaster> SectorMasterRepository
        {
            get { return GetGenericRepository<SectorMaster>(); }
        }

        public IFMSRepository<BlockMaster> BlockMasterRepository
        {
            get { return GetGenericRepository<BlockMaster>(); }
        }

        public IFMSRepository<WorkCode> WorkCodeRepository
        {
            get { return GetGenericRepository<WorkCode>(); }
        }

        public IFMSRepository<usp_mapLedger_Result> usp_mapLedger_ResultRepository
        {
            get { return GetGenericRepository<usp_mapLedger_Result>(); }
        }

        //UpdateReceiptDueIfMismatchLMS
        public IFMSRepository<usp_GetPaymentAccountHead_Result> usp_GetPaymentAccountHead_ResultRepository
        {
            get { return GetGenericRepository<usp_GetPaymentAccountHead_Result>(); }
        }

        public IFMSRepository<sp_GetCalculatedSchduleDataByAllocationID_Result> usp_GetCalculatedSchduleDataByAllocationID_ResultRepository
        {
            get { return GetGenericRepository<sp_GetCalculatedSchduleDataByAllocationID_Result>(); }
        }

        public IFMSRepository<BudgetAllocationDetail> BudgetAllocationDetailRepository
        {
            get { return GetGenericRepository<BudgetAllocationDetail>(); }
        }

        public IFMSRepository<BudgetTransferMst> WorkCodeBudgetTransferRepository
        {
            get { return GetGenericRepository<BudgetTransferMst>(); }
        }

        //public IFMSRepository<BudgetAllocationProject> BudgetAllocationProjectRepository
        //{
        //    get { return GetGenericRepository<BudgetAllocationProject>(); }
        //}

        public IFMSRepository<PrimaryBudget> PrimaryBudgetRepository
        {
            get { return GetGenericRepository<PrimaryBudget>(); }
        }

        public IFMSRepository<COALedgerDetail> COALedgerDetailGetDataRepository
        {
            get { return GetGenericRepository<COALedgerDetail>(); }
        }

        public IFMSRepository<USP_COADetails_Result> USP_COADetails_ResultRepository
        {
            get { return GetGenericRepository<USP_COADetails_Result>(); }
        }

        public IFMSRepository<usp_GetRetainedEarningBalance_Result> usp_GetRetainedEarningBalance_ResultRepository
        {
            get { return GetGenericRepository<usp_GetRetainedEarningBalance_Result>(); }
        }

        public IFMSRepository<usp_GetPaymentAccountHead_Result> usp_GetPaymentAccountHead_Result_ResultRepository
        {
            get { return GetGenericRepository<usp_GetPaymentAccountHead_Result>(); }
        }

        public IFMSRepository<usp_WorkCodeClosureReport_Result> usp_WorkCodeClosureReport_Result_ResultRepository
        {
            get { return GetGenericRepository<usp_WorkCodeClosureReport_Result>(); }
        }

        #region Payment

        #region LMSIntegration
        public IFMSRepository<PropertyAllocation> PropertyAllocationRepository
        {
            get { return GetGenericRepository<PropertyAllocation>(); }
        }
        public IFMSRepository<AllocationPropertyRent> AllocationPropertyRentRepository
        {
            get { return GetGenericRepository<AllocationPropertyRent>(); }
        }

        public IFMSRepository<PropPayment> PropPaymentRepository
        {
            get { return GetGenericRepository<PropPayment>(); }
        }
        public IFMSRepository<PaymentSchedule> PaymentScheduleRepository
        {
            get { return GetGenericRepository<PaymentSchedule>(); }
        }
        public IFMSRepository<AllocationPenalty> AllocationPenaltyRepository
        {
            get { return GetGenericRepository<AllocationPenalty>(); }
        }
        public IFMSRepository<PaymentSchedule_Challan> PaymentSchedule_ChallanRepository
        {
            get { return GetGenericRepository<PaymentSchedule_Challan>(); }
        }
        public IFMSRepository<PropertyMaster> PropertyMasterRepository
        {
            get { return GetGenericRepository<PropertyMaster>(); }
        }
        public IFMSRepository<PropertyDetail> PropertyDetailRepository
        {
            get { return GetGenericRepository<PropertyDetail>(); }
        }
        #endregion


        public IFMSRepository<InvoiceDetail> InvoiceDetailRepository
        {
            get { return GetGenericRepository<InvoiceDetail>(); }
        }
        public IFMSExpenseVoucherRepository ExpenseVoucherRepository
        {
            get { return GetCustomRepository<IFMSExpenseVoucherRepository>(); }
        }
        public IFMSRepository<VoucherApprovalHierarchy> VoucherApprovalHierarchyRepository
        {
            get { return GetGenericRepository<VoucherApprovalHierarchy>(); }
        }
        public IFMSRepository<ExpenseVoucherHistory> ExpenseVoucherHistoryRepository
        {
            get { return GetGenericRepository<ExpenseVoucherHistory>(); }
        }
        public IFMSRepository<PaymentTermMaster> PaymentTermMasterRepository
        {
            get { return GetGenericRepository<PaymentTermMaster>(); }
        }
        //public IFMSRepository<Contractor> ContractorRepository
        //{
        //    get { return GetGenericRepository<Contractor>(); }
        //}

        //public IFMSRepository<WorkCircleMaster_PMS> WorkCircleRepository
        //{
        //    get { return GetGenericRepository<WorkCircleMaster_PMS>(); }
        //}

        //public IFMSRepository<WorkCircleDetails_PMS> WorkCircleDetailRepository
        //{
        //    get { return GetGenericRepository<WorkCircleDetails_PMS>(); }
        //}

        public IFMSJournalVoucherRepository JournalVoucherRepository
        {
            get { return GetCustomRepository<IFMSJournalVoucherRepository>(); }
        }

        public IFMSPaymentVoucherOtherRepository PaymentVoucherOtherRepository
        {
            get { return GetCustomRepository<IFMSPaymentVoucherOtherRepository>(); }
        }

        public IFMSPaymentVoucherVendorRepository PaymentVoucherVendorRepository
        {
            get { return GetCustomRepository<IFMSPaymentVoucherVendorRepository>(); }
        }

        public IFMSRepository<PaymentVoucherVendorDetail> PaymentVoucherVendorDetailsRepository
        {
            get { return GetGenericRepository<PaymentVoucherVendorDetail>(); }
        }

        public IFMSRepository<JournalVoucherMaster> JournalVoucherMasterRepository
        {
            get { return GetGenericRepository<JournalVoucherMaster>(); }
        }

        public IFMSRepository<ExpenseVoucherMaster> ExpenseVoucherMasterRepository
        {
            get { return GetGenericRepository<ExpenseVoucherMaster>(); }
        }

        public IFMSRepository<ChequeIssueRTGSDispatch> ChequeIssueRTGSDispatchRepository
        {
            get { return GetGenericRepository<ChequeIssueRTGSDispatch>(); }
        }
        #endregion

        #region Receipt Other
        public IReceiptRepository ReceiptOtherRepository
        {
            get { return GetCustomRepository<IReceiptRepository>(); }
        }
        #endregion

        #region Report

        #region Trial Balance

        public IFMSRepository<SP_TrialBalanceLedgerWiseAsOnDate_Result> SP_TrialBalanceLedgerWiseAsOnDate_ResultRepository
        {
            get { return GetGenericRepository<SP_TrialBalanceLedgerWiseAsOnDate_Result>(); }
        }

        public IFMSRepository<SP_TrialBalanceAcGroupWiseAsOnDate_Result> SP_TrialBalanceAcGroupWiseAsOnDate_ResultRepository
        {
            get { return GetGenericRepository<SP_TrialBalanceAcGroupWiseAsOnDate_Result>(); }
        }

        #endregion

        #region Bank report
        public IFMSRepository<usp_bankReport_Result> SP_bankReport_ResultRepository
        {
            get { return GetGenericRepository<usp_bankReport_Result>(); }
        }
        public IFMSRepository<USP_BankAccountReport_Result> USP_BankAccountReport
        {
            get { return GetGenericRepository<USP_BankAccountReport_Result>(); }
        }
        public IFMSRepository<USP_BankAccountBalanceReport_Result> USP_BankAccountBalanceReport
        {
            get { return GetGenericRepository<USP_BankAccountBalanceReport_Result>(); }
        }

        #endregion

        #region Budget report
        public IFMSRepository<usp_budgetReport_Result> SP_budgetReport_ResultRepository
        {
            get { return GetGenericRepository<usp_budgetReport_Result>(); }
        }

        #endregion

        #region Department Budget report
        public IFMSRepository<usp_DepartmentWiseBudgetReport_Result> SP_DepartmentBudget_ResultRepository
        {
            get { return GetGenericRepository<usp_DepartmentWiseBudgetReport_Result>(); }
        }

        #endregion

        #region Cash/Bank Book

        public IFMSRepository<usp_getCashBook_Result> USP_GetCashBook_ResultRepository
        {
            get { return GetGenericRepository<usp_getCashBook_Result>(); }
        }

        #endregion

        #region Chart Of Account 
        public IFMSRepository<USP_GetChartOfAccountReport_Result> USP_GetChartAccountReport_ResultRepository
        {
            get { return GetGenericRepository<USP_GetChartOfAccountReport_Result>(); }
        }
        #endregion

        #region Receipt

        public IFMSRepository<usp_receiptReport_Result> USPReceiptReportResultRepository
        {
            get { return GetGenericRepository<usp_receiptReport_Result>(); }
        }

        #endregion

        #region Account Head

        public IFMSRepository<usp_accountHeadDetailReport_Result> USPAccountHeadDetailReportResultRepository
        {
            get { return GetGenericRepository<usp_accountHeadDetailReport_Result>(); }
        }

        #endregion

        #region Property Ledger

        public IFMSRepository<USP_GetPropertyLedger_Result> USPGetPropertyLedgerReportResultRepository
        {
            get { return GetGenericRepository<USP_GetPropertyLedger_Result>(); }
        }

        #endregion

        #region Payment

        public IFMSRepository<USP_GetAllPayment_Result> USPGetAllPaymentReportResultRepository
        {
            get { return GetGenericRepository<USP_GetAllPayment_Result>(); }
        }

        public IFMSRepository<USP_GetChequeRTGSPayment_Result> USPGetChequeRTGSPaymentReportResultRepository
        {
            get { return GetGenericRepository<USP_GetChequeRTGSPayment_Result>(); }
        }

        #endregion

        #region GST

        public IFMSRepository<USP_GSTChallanReceipt_Result> USPGSTChallanReceiptResultRepository
        {
            get { return GetGenericRepository<USP_GSTChallanReceipt_Result>(); }
        }

        public IFMSRepository<USP_GSTPaymentReport_Result> USGSTPaymentReportResultRepository
        {
            get { return GetGenericRepository<USP_GSTPaymentReport_Result>(); }
        }

        #endregion

        #region Customer Ledger

        public IFMSRepository<USP_GetCustomerLedger_Result> USPGetCustomerLedgerReportResultRepository
        {
            get { return GetGenericRepository<USP_GetCustomerLedger_Result>(); }
        }

        public IFMSRepository<USP_GetVendorLedger_Result> USPGetVendorLedgerReportResultRepository
        {
            get { return GetGenericRepository<USP_GetVendorLedger_Result>(); }
        }

        #endregion

        #region Ledger Report

        public IFMSRepository<usp_Ledgers_Result> USPLedgersReportResultRepository
        {
            get { return GetGenericRepository<usp_Ledgers_Result>(); }
        }

        #endregion

        #region TDS Payable Report

        public IFMSRepository<USP_TDSPayableReport_Result> USPTDSPayableReportRepository
        {
            get { return GetGenericRepository<USP_TDSPayableReport_Result>(); }
        }

        #endregion

        #region Balance Sheet / Profit & Loss Report

        public IFMSRepository<USP_GetBalanceSheetReport_Result> USPGetBalanceSheetReportResultRepository
        {
            get { return GetGenericRepository<USP_GetBalanceSheetReport_Result>(); }
        }

        public IFMSRepository<USP_GetProfitandLossReport_Result> USPGetProfitandLossReportResultRepository
        {
            get { return GetGenericRepository<USP_GetProfitandLossReport_Result>(); }
        }

        public IFMSRepository<USP_GetBalanceSheetScheduleReport_Result> USPGetBalanceSheetScheduleReportResultRepository
        {
            get { return GetGenericRepository<USP_GetBalanceSheetScheduleReport_Result>(); }
        }

        #endregion

        #region Work Code Budget Transfer/History Report

        public IFMSRepository<USP_GetWorkCodeBudgetTransferReport_Result> USPGetWorkCodeBudgetTransferReportResultRepository
        {
            get { return GetGenericRepository<USP_GetWorkCodeBudgetTransferReport_Result>(); }
        }

        #endregion

        #region RTGS Report

        public IFMSRepository<usp_RTGSReport_Result> USPRTGSReportResultRepository
        {
            get { return GetGenericRepository<usp_RTGSReport_Result>(); }
        }

        #endregion

        #region PIR Report

        public IFMSRepository<USP_GetPIRReport_Result> USPGetPIRReportResultRepository
        {
            get { return GetGenericRepository<USP_GetPIRReport_Result>(); }
        }

        #endregion

        #endregion

        #region Setup

        public IFMSSetupRepository SetupRepository
        {
            get { return GetCustomRepository<IFMSSetupRepository>(); }
        }

        public IFMSRepository<PartyMaster> PartyMasterRepository
        {
            get { return GetGenericRepository<PartyMaster>(); }
        }

        public IFMSRepository<TDSCategoryA> TDSRepository
        {
            get { return GetGenericRepository<TDSCategoryA>(); }
        }

        public IFMSRepository<USP_FMS_DashBoardCharts_Result> USPFMSDashBoardChartsResultRepository
        {
            get { return GetGenericRepository<USP_FMS_DashBoardCharts_Result>(); }
        }

        public IFMSRepository<UserWorkCircleMaster> UserWorkCircleMasterRepository
        {
            get { return GetGenericRepository<UserWorkCircleMaster>(); }
        }
        #endregion

        #region Transfer Budget

        public IFMSRepository<Sp_GetWorkCodeWiseBudgetBalance_Result> SpGetWorkCodeWiseBudgetBalanceResultRepository
        {
            get { return GetGenericRepository<Sp_GetWorkCodeWiseBudgetBalance_Result>(); }
        }

        #endregion

        #region Payroll
        public IFMSPayrollRepository PayrollRepository
        {
            get { return GetCustomRepository<IFMSPayrollRepository>(); }
        }

        public IFMSRepository<usp_AddPayrollDetails_Result> USP_AddPayrollDetails_Repository
        {
            get { return GetGenericRepository<usp_AddPayrollDetails_Result>(); }
        }

        public IFMSRepository<PayrollDetail> PayrollDetailsRepository
        {
            get { return GetGenericRepository<PayrollDetail>(); }
        }

        public IFMSRepository<BasicPayDetail> BasicDetailsRepository
        {
            get { return GetGenericRepository<BasicPayDetail>(); }
        }

        //public IFMSRepository<EmployeeDetail> EmployeeDetailsRepository
        //{
        //    get { return GetGenericRepository<EmployeeDetail>(); }
        //}

        public IFMSRepository<EmployeeMaster> EmployeeDetailsRepository
        {
            get { return GetGenericRepository<EmployeeMaster>(); }
        }

        public IFMSRepository<PayrollReferenceEndDate> ReferenceEndDateRepository
        {
            get { return GetGenericRepository<PayrollReferenceEndDate>(); }
        }

        public IFMSRepository<DARateMaster> DARateMasterRepository
        {
            get { return GetGenericRepository<DARateMaster>(); }
        }

        #endregion

        #region Payroll Arrears 6 - 6
        public IFMSRepository<BasicPayDetails66> BasicDetails66Repository
        {
            get { return GetGenericRepository<BasicPayDetails66>(); }
        }

        public IFMSRepository<DARateMaster66> DARateMaster66Repository
        {
            get { return GetGenericRepository<DARateMaster66>(); }
        }

        public IFMSRepository<PayrollReferenceEndDate66> ReferenceEndDate66Repository
        {
            get { return GetGenericRepository<PayrollReferenceEndDate66>(); }
        }

        public IFMSRepository<PayrollDetails66> PayrollDetails66Repository
        {
            get { return GetGenericRepository<PayrollDetails66>(); }
        }

        public IFMSRepository<usp_AddPayrollDetails66_Result> USP_AddPayrollDetails66_Repository
        {
            get { return GetGenericRepository<usp_AddPayrollDetails66_Result>(); }
        }
        #endregion

        #region Payroll Arrears 7 - 7
        public IFMSRepository<BasicPayDetails77> BasicDetails77Repository
        {
            get { return GetGenericRepository<BasicPayDetails77>(); }
        }

        public IFMSRepository<PayrollReferenceEndDate77> ReferenceEndDate77Repository
        {
            get { return GetGenericRepository<PayrollReferenceEndDate77>(); }
        }

        public IFMSRepository<PayrollDetails77> PayrollDetails77Repository
        {
            get { return GetGenericRepository<PayrollDetails77>(); }
        }

        public IFMSRepository<usp_AddPayrollDetails77_Result> USP_AddPayrollDetails77_Repository
        {
            get { return GetGenericRepository<usp_AddPayrollDetails77_Result>(); }
        }
        #endregion

        public IFMSRepository<ReceiptDue> ReceiptDueRepository
        {
            get { return GetGenericRepository<ReceiptDue>(); }
        }

        #region Budget Estimation
        public IFMSRepository<PrimaryBudgetEstimationDetail> PrimaryBudgetEstimationDetailRepository
        {
            get { return GetGenericRepository<PrimaryBudgetEstimationDetail>(); }
        }

        public IFMSRepository<BudgetEstimationDetail> BudgetEstimationDetailRepository
        {
            get { return GetGenericRepository<BudgetEstimationDetail>(); }
        }

        //public IFMSRepository<BudgetEstimationApproval> BudgetEstimationApprovalRepository
        //{
        //    get { return GetGenericRepository<BudgetEstimationApproval>(); }
        //}
        #endregion

        #region Fixed Asset Depriciation
        public IFMSRepository<AssetReceivableMaster> AssetReceivableMasterRepository
        {
            get { return GetGenericRepository<AssetReceivableMaster>(); }
        }
        #endregion

        #region Account Closure

        public IFMSAccountClosureRepository AccountClosureRepository
        {
            get { return GetCustomRepository<IFMSAccountClosureRepository>(); }
        }

        public IFMSRepository<AccountClosureTran> AccountClosureTranRepository
        {
            get { return GetGenericRepository<AccountClosureTran>(); }
        }

        #endregion

        #region Account Transactions

        public IFMSAccountTransactionRepository FMSAccountTransactionRepository
        {
            get { return GetCustomRepository<IFMSAccountTransactionRepository>(); }
        }

        #endregion

        public IFMSRepository<ChallanMaster> FMSChallanRepository
        {
            get { return GetGenericRepository<ChallanMaster>(); }
        }

        public IFMSRepository<ChallanTran> FMSChallanTransRepository
        {
            get { return GetGenericRepository<ChallanTran>(); }
        }

        public IFMSRepository<usp_ERPCommonDashboard_Result> usp_ERPCommonDashboard_ResultRepository
        {
            get { return GetGenericRepository<usp_ERPCommonDashboard_Result>(); }
        }

        public IFMSRepository<usp_ERPCommonDashboardDetail_Result> usp_ERPCommonDashboardDetail_ResultRepository
        {
            get { return GetGenericRepository<usp_ERPCommonDashboardDetail_Result>(); }
        }

        public IFMSRepository<usp_ProjectAllReports_s_Result> usp_ProjectAllReports_s_ResultRepository
        {
            get { return GetGenericRepository<usp_ProjectAllReports_s_Result>(); }
        }

        public IFMSRepository<usp_ProjectReportsByWorkCircle_new_Result> usp_ProjectReportsByWorkCircle_new_ResultRepository
        {
            get { return GetGenericRepository<usp_ProjectReportsByWorkCircle_new_Result>(); }
        }

        public IFMSRepository<usp_GetReportAsHTML_Result> usp_GetReportAsHTMLResultRepository
        {
            get { return GetGenericRepository<usp_GetReportAsHTML_Result>(); }
        }
        public IFMSRepository<usp_GetERPReports_Result> usp_GetERPReportsResultRepository
        {
            get { return GetGenericRepository<usp_GetERPReports_Result>(); }
        }

        public IFMSRepository<USP_GetBudgetSummary_Result> USP_GetBudgetSummaryRepository
        {
            get { return GetGenericRepository<USP_GetBudgetSummary_Result>(); }
        }

        public IFMSRepository<USP_TaxSummary_Result> USP_TaxSummaryRepository
        {
            get { return GetGenericRepository<USP_TaxSummary_Result>(); }
        }

        public IFMSRepository<USP_BudgetBalanceReport_Result> USP_BudgetBalanceReportRepository
        {
            get { return GetGenericRepository<USP_BudgetBalanceReport_Result>(); }
        }

        public IFMSRepository<USP_PaymentChecklistReport_Result> USP_PaymentChecklistRepository
        {
            get { return GetGenericRepository<USP_PaymentChecklistReport_Result>(); }
        }

        public IFMSRepository<USP_DepartmentReceiptReport_Result> USP_DepartmentReceiptReport
        {
            get { return GetGenericRepository<USP_DepartmentReceiptReport_Result>(); }
        }

        public IFMSRepository<USP_BankWiseReceiptReport_Result> USP_BankWiseReceiptReport
        {
            get { return GetGenericRepository<USP_BankWiseReceiptReport_Result>(); }
        }
        public IFMSRepository<USP_HeadWiseReceiptReport_Result> USP_HeadWiseReceiptReport
        {
            get { return GetGenericRepository<USP_HeadWiseReceiptReport_Result>(); }
        }
        public IFMSRepository<USP_FMSPIReport_Result> USP_FMSPIReport
        {
            get { return GetGenericRepository<USP_FMSPIReport_Result>(); }
        }
        public IFMSRepository<USP_DivisionalPIReport_Result> USP_DivisionalPIReport
        {
            get { return GetGenericRepository<USP_DivisionalPIReport_Result>(); }
        }
        public IFMSRepository<USP_DivisionalBudgetTypePIReport_Result> USP_DivisionalBudgetTypePIReport
        {
            get { return GetGenericRepository<USP_DivisionalBudgetTypePIReport_Result>(); }
        }
        public IFMSRepository<USP_HeadWisePIReport_Result> USP_HeadWisePIReport
        {
            get { return GetGenericRepository<USP_HeadWisePIReport_Result>(); }
        }
        public IFMSRepository<USP_DivisionalDetailPIReport_Result> USPDivisionalDetailPIReport
        {
            get { return GetGenericRepository<USP_DivisionalDetailPIReport_Result>(); }
        }
        public IFMSRepository<USP_DepartmentByHeadPIReport_Result> USPDepartmentByHeadPIReport
        {
            get { return GetGenericRepository<USP_DepartmentByHeadPIReport_Result>(); }
        }
        public IFMSRepository<USP_DepartmentMasterPIReport_Result> USPDepartmentMasterPIReport
        {
            get { return GetGenericRepository<USP_DepartmentMasterPIReport_Result>(); }
        }

        public IFMSRepository<USP_PartyLedgerReport_Result> USPPartyLedgerReport
        {
            get { return GetGenericRepository<USP_PartyLedgerReport_Result>(); }
        }
        public IFMSRepository<USP_PartyLedgerSummaryReport_Result> USPPartyLedgerSummaryReport
        {
            get { return GetGenericRepository<USP_PartyLedgerSummaryReport_Result>(); }
        }

        public IFMSRepository<USP_CentralAccountPaymentReport_Result> USPCentralAccountPaymentReport
        {
            get { return GetGenericRepository<USP_CentralAccountPaymentReport_Result>(); }
        }
        public IFMSRepository<USP_PaymentDeductionReport_Result> USPPaymentDeductionReport
        {
            get { return GetGenericRepository<USP_PaymentDeductionReport_Result>(); }
        }

        public IFMSRepository<USP_PaidChequeListReport_Result> USPPaidChequeListReport
        {
            get { return GetGenericRepository<USP_PaidChequeListReport_Result>(); }
        }

        public IFMSRepository<USP_ChallanReceiptReport_Result> USPChallanReceiptReport
        {
            get { return GetGenericRepository<USP_ChallanReceiptReport_Result>(); }
        }

        public IFMSRepository<USP_ReceiptHeadWiseReport_Result> USPReceiptHeadWiseReport
        {
            get { return GetGenericRepository<USP_ReceiptHeadWiseReport_Result>(); }
        }
        public IFMSRepository<USP_JalDivisionalReceiptReport_Result> USPJalDivisionalReceiptReport
        {
            get { return GetGenericRepository<USP_JalDivisionalReceiptReport_Result>(); }
        }
        public IFMSRepository<USP_JalReceiptDetailReport_Result> USPJalReceiptDetailReport
        {
            get { return GetGenericRepository<USP_JalReceiptDetailReport_Result>(); }
        }

        public IFMSRepository<USP_LandChecklistReport_Result> USPLandChecklistReport
        {
            get { return GetGenericRepository<USP_LandChecklistReport_Result>(); }
        }
        public IFMSRepository<USP_LandChecklistSummaryReport_Result> USPLandChecklistSummaryReport
        {
            get { return GetGenericRepository<USP_LandChecklistSummaryReport_Result>(); }
        }
        public IFMSRepository<USP_ReceiptDetailReport_Result> USPReceiptDetailReport
        {
            get { return GetGenericRepository<USP_ReceiptDetailReport_Result>(); }
        }
        public IFMSRepository<USP_ReceiptSummaryReport_Result> USPReceiptSummaryReport
        {
            get { return GetGenericRepository<USP_ReceiptSummaryReport_Result>(); }
        }
        public IFMSRepository<USP_BudgetSummaryReport_Result> USPBudgetSummaryReport
        {
            get { return GetGenericRepository<USP_BudgetSummaryReport_Result>(); }
        }

        public IFMSRepository<USP_OneDayCashPaymentReport_Result> USPOneDayCashPaymentReport
        {
            get { return GetGenericRepository<USP_OneDayCashPaymentReport_Result>(); }
        }

        public IFMSRepository<USP_BankChallanStatementReport_Result> USPBankChallanStatementReport
        {
            get { return GetGenericRepository<USP_BankChallanStatementReport_Result>(); }
        }
        public IFMSRepository<USP_ReceiptAmountReport_Result> USPReceiptAmountReport
        {
            get { return GetGenericRepository<USP_ReceiptAmountReport_Result>(); }
        }

        public IFMSRepository<USP_DCReceiptReport_Result> USP_DCReceiptReport
        {
            get { return GetGenericRepository<USP_DCReceiptReport_Result>(); }
        }
        public IFMSRepository<USP_PropertyLedgerDetail_Result> USP_PropertyLedgerDetail
        {
            get { return GetGenericRepository<USP_PropertyLedgerDetail_Result>(); }
        }
        public IFMSRepository<USP_GeneralPropertyLedger_Result> USP_GeneralPropertyLedgerReport
        {
            get { return GetGenericRepository<USP_GeneralPropertyLedger_Result>(); }
        }
        public IFMSRepository<USP_GST_TDSPaymentReport_Result> USP_GST_TDSPaymentReport
        {
            get { return GetGenericRepository<USP_GST_TDSPaymentReport_Result>(); }
        }

        public IFMSRepository<USP_TDSPaymentReportCA_Result> USP_TDSPaymentReportCA
        {
            get { return GetGenericRepository<USP_TDSPaymentReportCA_Result>(); }
        }
        public IFMSRepository<GST_TDSPaymentCA_Result> USP_GST_TDSPaymentCA
        {
            get { return GetGenericRepository<GST_TDSPaymentCA_Result>(); }
        }
        public IFMSRepository<USP_DivisionalFinancialReport_Result> USP_DivisionalFinancialReport
        {
            get { return GetGenericRepository<USP_DivisionalFinancialReport_Result>(); }
        }

        public IFMSRepository<USP_ExVoucherTransaction_Result> USP_ExVoucherTransactionReport
        {
            get { return GetGenericRepository<USP_ExVoucherTransaction_Result>(); }
        }
        public IFMSRepository<USP_PyVoucherTransaction_Result> USP_PyVoucherTransactionReport
        {
            get { return GetGenericRepository<USP_PyVoucherTransaction_Result>(); }
        }

        public IFMSRepository<USP_RTGSPaymentDetail_Result> USP_RTGSPaymentDetailReport
        {
            get { return GetGenericRepository<USP_RTGSPaymentDetail_Result>(); }
        }
        public IFMSRepository<USP_ProjectPaymentSummaryReport_Result> USP_ProjectPaymentSummaryReport
        {
            get { return GetGenericRepository<USP_ProjectPaymentSummaryReport_Result>(); }
        }

        public IFMSRepository<USP_WorkSupplyOrderSummaryReport_Result> USP_WorkSupplyOrderSummaryReport
        {
            get { return GetGenericRepository<USP_WorkSupplyOrderSummaryReport_Result>(); }
        }

        public IFMSRepository<USP_BudgetDivisionalReport_Result> USP_BudgetDivisionalReport
        {
            get { return GetGenericRepository<USP_BudgetDivisionalReport_Result>(); }
        }
        public IFMSRepository<USP_ReceiptDetailReportByAmount_Result> USP_ReceiptDetailReportByAmount
        {
            get { return GetGenericRepository<USP_ReceiptDetailReportByAmount_Result>(); }
        }
        public IFMSRepository<USP_PropertyLedgerSummary_Result> USP_PropertyLedgerSummary
        {
            get { return GetGenericRepository<USP_PropertyLedgerSummary_Result>(); }
        }

        public IFMSRepository<USP_BudgetTypePaymentReport_Result> USP_BudgetTypePaymentReport
        {
            get { return GetGenericRepository<USP_BudgetTypePaymentReport_Result>(); }
        }

        public IFMSRepository<USP_DivisionalBudgetTypePayment_Result> USP_DivisionalBudgetTypePayment
        {
            get { return GetGenericRepository<USP_DivisionalBudgetTypePayment_Result>(); }
        }

        public IFMSRepository<USP_DivisionalWorkCodeBudgetTypePayment_Result> USP_DivisionalWorkCodeBudgetTypePayment
        {
            get { return GetGenericRepository<USP_DivisionalWorkCodeBudgetTypePayment_Result>(); }
        }

        public IFMSRepository<USP_OutsourcingPaymentSummary_Result> USP_OutsourcingPaymentSummary
        {
            get { return GetGenericRepository<USP_OutsourcingPaymentSummary_Result>(); }
        }

        public IFMSRepository<USP_OutsourcingPaymentReport_Result> USP_OutsourcingPaymentReport
        {
            get { return GetGenericRepository<USP_OutsourcingPaymentReport_Result>(); }
        }

        public IFMSRepository<USP_RTGSSummaryReport_Result> USP_RTGSSummaryReport
        {
            get { return GetGenericRepository<USP_RTGSSummaryReport_Result>(); }
        }

        public IFMSRepository<USP_ChequeSummaryReport_Result> USP_ChequeSummaryReport
        {
            get { return GetGenericRepository<USP_ChequeSummaryReport_Result>(); }
        }

        public IFMSRepository<USP_TDS_SummaryReport_Result> USP_TDS_SummaryRepository
        {
            get { return GetGenericRepository<USP_TDS_SummaryReport_Result>(); }
        }
        public IFMSRepository<USP_AdministrativeExpenseReport_Result> USP_AdministrativeExpenseReport
        {
            get { return GetGenericRepository<USP_AdministrativeExpenseReport_Result>(); }
        }
        public IFMSRepository<USP_AdministrativeExpenseSummaryReport_Result> USP_AdministrativeExpenseSummaryReport
        {
            get { return GetGenericRepository<USP_AdministrativeExpenseSummaryReport_Result>(); }
        }

        public IFMSRepository<FMSConfiguration> FMSConfigurationRepository
        {
            get { return GetGenericRepository<FMSConfiguration>(); }
        }

        public IFMSRepository<PaymentVoucherReversal> PaymentReversalRepository
        {
            get { return GetGenericRepository<PaymentVoucherReversal>(); }
        }

        public IFMSRepository<USP_ProjectStatusReport_Result> USP_ProjectStatusRepository
        {
            get { return GetGenericRepository<USP_ProjectStatusReport_Result>(); }
        }
        public IFMSRepository<USP_ProjectSummaryReport_Result> USP_ProjectSummaryRepository
        {
            get { return GetGenericRepository<USP_ProjectSummaryReport_Result>(); }
        }

        public IFMSRepository<USP_ProjectStatusReportByStartDate_Result> USP_ProjectStatusByStartDate
        {
            get { return GetGenericRepository<USP_ProjectStatusReportByStartDate_Result>(); }
        }
        public IFMSRepository<USP_ProjectStatusReportByEndDate_Result> USP_ProjectStatusByEndDate
        {
            get { return GetGenericRepository<USP_ProjectStatusReportByEndDate_Result>(); }
        }
        public IFMSRepository<USP_ProjectStatusReportByEntryDate_Result> USP_ProjectStatusByEntryDate
        {
            get { return GetGenericRepository<USP_ProjectStatusReportByEntryDate_Result>(); }
        }

        public IFMSRepository<USP_StatusSummaryReportByEntryDate_Result> USP_StatusSummaryReportByEntryDate
        {
            get { return GetGenericRepository<USP_StatusSummaryReportByEntryDate_Result>(); }
        }
        public IFMSRepository<USP_StatusSummaryReportByEndDate_Result> USP_StatusSummaryReportByEndDate
        {
            get { return GetGenericRepository<USP_StatusSummaryReportByEndDate_Result>(); }
        }
        public IFMSRepository<USP_StatusSummaryReportByStartDate_Result> USP_StatusSummaryReportByStartDate
        {
            get { return GetGenericRepository<USP_StatusSummaryReportByStartDate_Result>(); }
        }

        public IFMSRepository<USP_ChallanStatusReport_Result> USP_ChallanStatusReport
        {
            get { return GetGenericRepository<USP_ChallanStatusReport_Result>(); }
        }
    }
}
