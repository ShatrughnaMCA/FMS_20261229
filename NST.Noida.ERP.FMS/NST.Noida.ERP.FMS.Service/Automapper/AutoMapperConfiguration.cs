using AutoMapper;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.LMSModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using NST.Noida.ERP.FMS.ViewModel.PMSModel;
using System.Linq;
using AccountTransactionVM = NST.Noida.ERP.FMS.ViewModel.AccountTransactionVM;

namespace NST.Noida.ERP.FMS.Service
{
    public static class AutoMapperConfiguration
    {
        public static MapperConfiguration InitializeAutoMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<ExpenseVoucherHistory, ExpenseVoucherHistoryVM>().ReverseMap();  
                cfg.CreateMap<ChequeIssueRTGSDispatch, BankWiseRTGSVM>().ReverseMap();
                //cfg.CreateMap<WorkCircleDetails_PMS, WorkCircleDetailsVM>().ReverseMap();
                //cfg.CreateMap<WorkCircleMaster_PMS, WorkCircleMasterVM>().ReverseMap()
                //.ForMember(vm => vm.WorkCircleDetails_PMS, conf => conf.MapFrom(dto => dto.WorkCircleDetails_PMS.Where(x => x.IsActive == true)));
                cfg.CreateMap<ReceiptReportVM, usp_receiptReport_Result>().ReverseMap();
                cfg.CreateMap<DepartmentMaster, DepartmentMasterVM>().ReverseMap();
                cfg.CreateMap<PrimaryBudget, PrimaryBudgetVM>().ReverseMap();
                //cfg.CreateMap<BudgetDetail, BudgetDetailVM>().ReverseMap();
                cfg.CreateMap<FinancialYear, FinancialYearVM>().ReverseMap();
                cfg.CreateMap<Configuration, ConfigurationVM>().ReverseMap();
                cfg.CreateMap<COACategoryMaster, COACategoryMasterVM>().ReverseMap();
                cfg.CreateMap<COALedgerDetail, COALedgerDetailVM>().ReverseMap();
                cfg.CreateMap<COALedgerDetail, COALedgerDetailReportVM>().ReverseMap();
                cfg.CreateMap<BankMaster, BankNameListVM>().ReverseMap();
                cfg.CreateMap<BranchMaster, BankBranchNameListVM>().ReverseMap();
                cfg.CreateMap<ExpenseVoucherDetail, ExpenseVoucherDetailsVM>().ReverseMap();
                cfg.CreateMap<ExpenseVoucherMaster, ExpenseVoucherMasterVM>()
                .ForMember(vm => vm.IsActive, conf => conf.MapFrom(dto => dto.ExpenseVoucherDetails.Where(x => x.IsActive == true)))
                .ForMember(vm => vm.IsActive, conf => conf.MapFrom(dto => dto.ExpenseVoucherWorkDetailsRelations.Where(x => x.IsActive == true))).ReverseMap();

                cfg.CreateMap<ExpenseVoucherWorkDetailsRelation, ExpenseVoucherWorkDetailsRelationVM>().ReverseMap();

                cfg.CreateMap<PaymentVoucherReversal, PaymentVoucherReversalVM>().ReverseMap();

                cfg.CreateMap<JournalVoucherDetail, JournalVoucherDetailsVM>().ReverseMap();
                cfg.CreateMap<JournalVoucherMaster, JournalVoucherMasterVM>().ReverseMap();
                //cfg.CreateMap<JournalVoucherMaster, JournalVoucherMasterVM>()
                //    .ForMember(vm => vm.BranchName, conf => conf.MapFrom(dto => dto.BranchMaster.branchName))
                //    .ForMember(vm => vm.BankName, conf => conf.MapFrom(dto => dto.BankMaster.bankName))
                //    .ForMember(vm => vm.ModeOfPayment, conf => conf.MapFrom(dto => dto.Configuration.ConfigText)).ReverseMap();

                cfg.CreateMap<BudgetTransferVM, Sp_GetWorkCodeWiseBudgetBalance_Result>().ReverseMap();
                cfg.CreateMap<sp_GetCalculatedSchduleDataByAllocationID_Result, PaymentScheduleVM>()
                .ForMember(vm => vm.FeesAndPenalty, opts => opts.MapFrom(dto => dto.FessAndPenalty)).ReverseMap();

                cfg.CreateMap<PaymentSchedule, PaymentScheduleVM>().ReverseMap();

                cfg.CreateMap<AllocationPenalty, AllocationPenaltyVM>().ReverseMap();

                cfg.CreateMap<ReceiptIncome, ReceiptDetailAddModelVM>().ReverseMap()
                .ForMember(dest => dest.SectorId, opts => opts.MapFrom(src => src.Sector))
                .ForMember(dest => dest.BlockId, opts => opts.MapFrom(src => src.Block))
                .ForMember(dest => dest.PlotName, opts => opts.MapFrom(src => src.PlotNo))
                .ForMember(dest => dest.ApplicantAddress, opts => opts.MapFrom(src => src.Address))
                .ForMember(dest => dest.RegId, opts => opts.MapFrom(src => src.RegistrationId))
                .ForMember(dest => dest.BankCode, opts => opts.MapFrom(src => src.BankCodeId));
                cfg.CreateMap<ReceiptIncomeDetail, ReceiptIncomeDetailAddModelVM>().ReverseMap();
                cfg.CreateMap<RECIEPT_HEAD, ReceiptHeadVM>().ReverseMap();
                cfg.CreateMap<RECEIPT_SUB_HEAD, ReceiptSubHeadVM>().ReverseMap();
                cfg.CreateMap<PrimaryBudgetAllocationDetail, PrimaryBudgetAllocationDetailGridVM>().ReverseMap();
                cfg.CreateMap<PrimaryBudgetAllocationDetail, BudgetAllocationDetailVM>().ReverseMap();
                cfg.CreateMap<PrimaryBudgetAllocationDetail, PrimaryBudgetAllocationDetailByIDVM>().ReverseMap();
                cfg.CreateMap<ReceiptViewDetailModelVM, ReceiptIncome>().ReverseMap();
                cfg.CreateMap<ReceiptViewDetailModelVM, ReceiptDue>().ReverseMap()
                 .ForMember(dest => dest.ReceiptIncomeId, opts => opts.MapFrom(src => src.ReceiptDueId));
                cfg.CreateMap<ReceiptIncomeDetailViewModelVM, ReceiptIncomeDetail>().ReverseMap();
                cfg.CreateMap<ReceiptIncomeDetailViewModelVM, ReceiptDueDetail>().ReverseMap()
                .ForMember(dest => dest.CGSTPayableAmount, opts => opts.MapFrom(src => src.DebitAmount))
                .ForMember(dest => dest.SGSTPayableAmount, opts => opts.MapFrom(src => src.CreditAmount));
                cfg.CreateMap<ReceiptDueDetail, ReceiptIncomeDetailAddModelVM>().ReverseMap()
                .ForMember(dest => dest.DebitAmount, opts => opts.MapFrom(src => src.CGSTPayableAmount))
                .ForMember(dest => dest.CreditAmount, opts => opts.MapFrom(src => src.SGSTPayableAmount));
                cfg.CreateMap<ReceiptDue, ReceiptDetailAddModelVM>().ReverseMap()
                .ForMember(dest => dest.SectorId, opts => opts.MapFrom(src => src.Sector))
                .ForMember(dest => dest.BlockId, opts => opts.MapFrom(src => src.Block))
                .ForMember(dest => dest.PlotName, opts => opts.MapFrom(src => src.PlotNo))
                .ForMember(dest => dest.ApplicantAddress, opts => opts.MapFrom(src => src.Address))
                .ForMember(dest => dest.RegId, opts => opts.MapFrom(src => src.RegistrationId))
                .ForMember(dest => dest.BankCode, opts => opts.MapFrom(src => src.BankCodeId))
                .ForMember(dest => dest.ReceiptDueId, opts => opts.MapFrom(src => src.ReceiptIncomeId));  // new line
                cfg.CreateMap<ChallanMaster, ChallanViewModel>().ReverseMap();




                //cfg.CreateMap<ReceiptDue, ReceiptDetailAddModelVM>()
                //.ForMember(dest => dest.ReceiptIncomeId, opts => opts.MapFrom(src => src.ReceiptDueId));

                cfg.CreateMap<ReceiptDue, ReceiptDetailAddModelVM>();

                cfg.CreateMap<ReceiptIncomeUpdate, ReceiptIncome>().ReverseMap();
                cfg.CreateMap<ReceiptDueUpdate, ReceiptDue>().ReverseMap();
                cfg.CreateMap<PaymentTermMaster, PaymentTermMasterVM>().ReverseMap();
                cfg.CreateMap<WorkCode, WorkCodeVM>().ReverseMap();
                cfg.CreateMap<WorkCode, WorkCodeViewModel>().ReverseMap();
                cfg.CreateMap<PaymentVoucherVendorMaster, PaymentVoucherVendorMasterVM>().ReverseMap();
                cfg.CreateMap<PaymentVoucherVendorDetail, PaymentVoucherVendorDetailsVM>().ReverseMap();
                cfg.CreateMap<PaymentVoucherOtherMaster, PaymentVoucherOtherMasterVM>().ReverseMap();
                cfg.CreateMap<PaymentVoucherOtherDetail, PaymentVoucherOtherDetailsVM>().ReverseMap();
                cfg.CreateMap<DocumentNumberingScheme, DocumentNumberingSchemeVM>()
                .ForMember(vm => vm.FinancialYearCode, conf => conf.MapFrom(dto => dto.FinancialYear1.FYYearCode)).ReverseMap();

                cfg.CreateMap<TrialBalanceLedgerWiseVM, SP_TrialBalanceLedgerWiseAsOnDate_Result>().ReverseMap();
                cfg.CreateMap<TrialBalanceAcGroupWiseVM, SP_TrialBalanceAcGroupWiseAsOnDate_Result>();
                cfg.CreateMap<ExpenseVoucherMaster, PaymentVoucherVendorDetailsVM>()
             .ForMember(vm => vm.VoucherNumber, conf => conf.MapFrom(dto => dto.VoucherNumber))
             .ForMember(vm => vm.VoucherDate, conf => conf.MapFrom(dto => dto.VoucherDate))
             .ForMember(vm => vm.Desciprtion, conf => conf.MapFrom(dto => dto.Description))
             .ForMember(vm => vm.ExpenseVoucherCode, conf => conf.MapFrom(dto => dto.VoucherCode))
             .ForMember(vm => vm.Amount, conf => conf.MapFrom(dto => dto.NetPayable))
             .ForMember(vm => vm.PayStatus, conf => conf.MapFrom(dto => dto.PaymentVoucherVendorDetails.Count() > 0 ? 1 : 0)).ReverseMap();

                cfg.CreateMap<usp_GetPaymentAccountHead_Result, COALedgerDetailVM>();
                cfg.CreateMap<PartyMaster, PartyNameListVM>().ReverseMap()
               .ForMember(dest => dest.PartyId, opts => opts.MapFrom(src => src.PartyId))
               .ForMember(dest => dest.PartyName, opts => opts.MapFrom(src => src.PartyName))
               .ForMember(dest => dest.IsActive, opts => opts.MapFrom(src => src.IsActive))
               .ForAllOtherMembers(dest => dest.Ignore());
                cfg.CreateMap<USP_COADetails_Result, ChartOfAccountGridVM>()
                .ForMember(dest => dest.AmountCredit, opts => opts.MapFrom(src => src.CrAmount))
                .ForMember(dest => dest.AmountDebit, opts => opts.MapFrom(src => src.DrAmount))
                .ForMember(dest => dest.ClosingBalance, opts => opts.MapFrom(src => src.ClosingBalance));


                //cfg.CreateMap<ConfigureRole, ConfigureRoleVM>().ReverseMap();
                cfg.CreateMap<SectorVM, Sector>().ReverseMap();
                cfg.CreateMap<BlockVM, Block>().ReverseMap();

                cfg.CreateMap<SectorVM, SectorMaster>().ReverseMap();
                cfg.CreateMap<BlockVM, BlockMaster>().ReverseMap();

                cfg.CreateMap<BankMasterVM, BankMaster>().ReverseMap();
                cfg.CreateMap<BranchMasterVM, BranchMaster>().ReverseMap();
                cfg.CreateMap<AccountTransactionVM, AccountTransaction>().ReverseMap();
                cfg.CreateMap<BudgetReportVM, usp_budgetReport_Result>().ReverseMap();
                cfg.CreateMap<BankReportVM, usp_bankReport_Result>().ReverseMap();
                cfg.CreateMap<DepartmentBudgetReportVM, usp_DepartmentWiseBudgetReport_Result>().ReverseMap();
                cfg.CreateMap<PartyMaster, PartyMasterVM>().ReverseMap();
                // cfg.CreateMap<PartyMaster, PartyMasterVM>()
                //.ForMember(vm => vm.PartyTypeName, conf => conf.MapFrom(dto => dto.Configuration.ConfigText)).ReverseMap(); ;
                cfg.CreateMap<SectorMst, SectorListVM>().ReverseMap()
              .ForMember(dest => dest.sectorId, opts => opts.MapFrom(src => src.SectorId))
              .ForMember(dest => dest.sectorName, opts => opts.MapFrom(src => src.SectorName))
              .ForMember(dest => dest.IsActive, opts => opts.MapFrom(src => src.IsActive))
              .ForAllOtherMembers(dest => dest.Ignore());
                cfg.CreateMap<BlockMst, BlockListVM>().ReverseMap()
              .ForMember(dest => dest.blockId, opts => opts.MapFrom(src => src.BlockId))
              .ForMember(dest => dest.blockName, opts => opts.MapFrom(src => src.BlockName))
              .ForMember(dest => dest.IsActive, opts => opts.MapFrom(src => src.IsActive))
              .ForAllOtherMembers(dest => dest.Ignore());
                cfg.CreateMap<DARateMaster, DARateMasterVM>().ReverseMap();
                cfg.CreateMap<usp_AddPayrollDetails_Result, PayrollDetailsVM>().ReverseMap();
                cfg.CreateMap<PayrollDetail, PayrollDetailsVM>().ReverseMap();
                //to do
                cfg.CreateMap<COACategoryMaster, ReceiptHeadVM>()
                .ForMember(dest => dest.RECIEPT_CODE, opts => opts.MapFrom(src => src.AccountCategoryId))
                 .ForMember(dest => dest.RECIEPT_HEAD_NAME, opts => opts.MapFrom(src => src.AccountCategoryDescription))
                .ForAllOtherMembers(dest => dest.Ignore());
                cfg.CreateMap<COALedgerDetail, ReceiptSubHeadVM>()
                                .ForMember(dest => dest.RECEIPT_SUBHEAD_ID, opts => opts.MapFrom(src => src.LedgerId))
                                 .ForMember(dest => dest.RECEIPT_SUB_HEAD1, opts => opts.MapFrom(src => src.LedgerName))
                                .ForAllOtherMembers(dest => dest.Ignore());
                cfg.CreateMap<COALedgerDetail, ReceiptHeadVM>()
                .ForMember(dest => dest.RECIEPT_CODE, opts => opts.MapFrom(src => src.LedgerId))
                 .ForMember(dest => dest.RECIEPT_HEAD_NAME, opts => opts.MapFrom(src => src.LedgerName))
                .ForAllOtherMembers(dest => dest.Ignore());
                //to do
                cfg.CreateMap<ReceiptHeadMst, ReceiptHeadMstVM>().ReverseMap();
                cfg.CreateMap<ReceiptSubHeadMst, ReceiptSubHeadMstVM>().ReverseMap();

                cfg.CreateMap<PayrollDetail, PayrollReportVM>().ReverseMap();
                cfg.CreateMap<usp_AddPayrollDetails_Result, PayrollReportVM>().ReverseMap();
                cfg.CreateMap<FinancialYear, FinancialYearVM>().ReverseMap();
                cfg.CreateMap<DARateMaster66, DARateMaster66VM>().ReverseMap();
                cfg.CreateMap<BudgetAllocationDetailVM, PrimaryBudgetEstimationDetail>().ReverseMap();
                cfg.CreateMap<PrimaryBudgetEstimationDetail, PrimaryBudgetAllocationDetailByIDVM>();
                cfg.CreateMap<PrimaryBudgetEstimationDetail, PrimaryBudgetAllocationDetailByIDVM>().ReverseMap();
                cfg.CreateMap<PrimaryBudgetEstimationDetail, PrimaryBudgetEstimationDetailVM>().ReverseMap();
                cfg.CreateMap<UmUserMaster, UmUserMasterVM>().ReverseMap();
                cfg.CreateMap<AssetReceivableDetail, AssetReceivableDetailVM>().ReverseMap();
                cfg.CreateMap<AssetReceivableMaster, AssetReceivableMasterVM>().ReverseMap();
                cfg.CreateMap<AccountClosure, AccountClosureVM>().ReverseMap();
                cfg.CreateMap<AccountClosureTran, AccountClosureTransVM>().ReverseMap();
                //cfg.CreateMap<BankMst, BankMasterVM_PIMS>().ReverseMap();
                //cfg.CreateMap<BranchMst, BranchMasterVM_PIMS>().ReverseMap();

                cfg.CreateMap<ERPActionInformation, ERPActionInformationVM>().ReverseMap();

                cfg.CreateMap<USP_GetProfitandLossReport_Result, PnLVM>(); //Added on 1st april 2020
                cfg.CreateMap<CategoryMaster, CategoryMasterVM>().ReverseMap();//added on 4th June 2020
                cfg.CreateMap<PropertyType, PropertyTypeVM>().ReverseMap();
                cfg.CreateMap<RTGSReportVM, usp_RTGSReport_Result>().ReverseMap();

                //cfg.CreateMap<Booking, BookingVM>().ReverseMap();
                //cfg.CreateMap<BookingInvoice, BookingInvoiceVM>().ReverseMap();
                //cfg.CreateMap<BookingInvoiceDetail, BookingInvoiceDetailVM>().ReverseMap();
                //cfg.CreateMap<BookingInvoiceDeduction, BookingInvoiceDeductionVm>().ReverseMap();
                //cfg.CreateMap<BookingWorkCode, BookingWorkcodeVM>().ReverseMap();
                cfg.CreateMap<InvoiceDocument, InvoiceDocumentVM>().ReverseMap();
                cfg.CreateMap<ExpenseDeduction, ExpenseDeductionVM>().ReverseMap();
                cfg.CreateMap<ERPCommonDashboardVM, usp_ERPCommonDashboard_Result>().ReverseMap();
                cfg.CreateMap<ERPCommonDashboardDetailVM, usp_ERPCommonDashboardDetail_Result>().ReverseMap();
                cfg.CreateMap<ProjectReportVM, usp_ProjectAllReports_s_Result>().ReverseMap();
                cfg.CreateMap<ProjectReportsWorkCircleWiseVM, usp_ProjectReportsByWorkCircle_new_Result>().ReverseMap();

                cfg.CreateMap<SPBudgetSummaryVM, USP_GetBudgetSummary_Result>().ReverseMap();
                cfg.CreateMap<ViewDivisionalWorkCodeBudgetBalanceVM, ViewDivisionalWorkCodeBudgetBalance>().ReverseMap();
                cfg.CreateMap<USPTaxSummaryVM, USP_TaxSummary_Result>().ReverseMap();
                cfg.CreateMap<USPBudgetBalanceReportVM, USP_BudgetBalanceReport_Result>().ReverseMap();
                cfg.CreateMap<USPBudgetSummaryReportVM, USP_BudgetSummaryReport_Result>().ReverseMap();
                cfg.CreateMap<ExpenseVoucherOrderDetailVM, ExpenseVoucherOrderDetail>().ReverseMap();
                cfg.CreateMap<PrimaryBudgetDetailVM, PrimaryBudgetDetail>().ReverseMap();
                cfg.CreateMap<USPPaymentChecklistReportVM, USP_PaymentChecklistReport_Result>().ReverseMap();
                cfg.CreateMap<USPCentralAccountPaymentReportVM, USP_CentralAccountPaymentReport_Result>().ReverseMap();
                cfg.CreateMap<USPPaymentDeductionReportVM, USP_PaymentDeductionReport_Result>().ReverseMap();

                cfg.CreateMap<SummaryReportVM, USP_FMSPIReport_Result>().ReverseMap();
                cfg.CreateMap<SummaryReportVM, USP_DivisionalPIReport_Result>().ReverseMap();
                cfg.CreateMap<SummaryReportVM, USP_DivisionalBudgetTypePIReport_Result>().ReverseMap();
                cfg.CreateMap<SummaryReportVM, USP_HeadWisePIReport_Result>().ReverseMap();
                cfg.CreateMap<USPDivisionalDetailPIReportVM, USP_DivisionalDetailPIReport_Result>().ReverseMap();
                cfg.CreateMap<USPDepartmentByHeadPIReportVM, USP_DepartmentByHeadPIReport_Result>().ReverseMap();
                cfg.CreateMap<USPDepartmentMasterPIReportVM, USP_DepartmentMasterPIReport_Result>().ReverseMap();

                cfg.CreateMap<SummaryReportVM, USP_DepartmentReceiptReport_Result>().ReverseMap();
                cfg.CreateMap<SummaryReportVM, USP_BankWiseReceiptReport_Result>().ReverseMap();
                cfg.CreateMap<SummaryReportVM, USP_HeadWiseReceiptReport_Result>().ReverseMap();

                cfg.CreateMap<JalPaymentMasterVM, JalPaymentMaster>().ReverseMap();
                cfg.CreateMap<JalPayemntMasterTransVM, JalPaymentMasterTran>().ReverseMap();

                cfg.CreateMap<USPBankAccountReportVM, USP_BankAccountReport_Result>().ReverseMap();
                cfg.CreateMap<USPBankAccountBalanceReportVM, USP_BankAccountBalanceReport_Result>().ReverseMap();

                cfg.CreateMap<USPPartyLedgerReportVM, USP_PartyLedgerReport_Result>().ReverseMap();
                cfg.CreateMap<USPPartyLedgerSummaryReportVM, USP_PartyLedgerSummaryReport_Result>().ReverseMap();

                cfg.CreateMap<COACategoryMaster, COACategoryMasterVM>()
                 .ForMember(dest => dest.AccountCategoryId, opts => opts.MapFrom(src => src.AccountCategoryId))
                 .ForMember(dest => dest.AccountCategoryDescription, opts => opts.MapFrom(src => src.AccountCategoryDescription))
                 .ForMember(dest => dest.LedgerCode, opts => opts.MapFrom(src => src.LedgerCode))
                 .ForAllOtherMembers(dest => dest.Ignore());

                cfg.CreateMap<COACategoryMaster, AccountHeadMasterVM>()
                .ForMember(dest => dest.AccountHeadId, opts => opts.MapFrom(src => src.AccountCategoryId))
                .ForMember(dest => dest.AccountHead, opts => opts.MapFrom(src => src.AccountCategoryDescription))
                .ForMember(dest => dest.LedgerCode, opts => opts.MapFrom(src => src.LedgerCode))
                .ForAllOtherMembers(dest => dest.Ignore());

                cfg.CreateMap<ReceiptSubHeadMst, ReceiptSubHeadMstVM>().ReverseMap();

                cfg.CreateMap<ReceiptIncome, ChallanReceiptIncomeVM>().ReverseMap();
                cfg.CreateMap<ReceiptIncomeDetail, ChallanReceiptIncomeDetailVM>()
                .ForMember(dest => dest.DepositHead, src => src.Ignore())
                .ForMember(dest => dest.DepositHead, src => src.Ignore())
                .ForMember(dest => dest.DepositSubHead, src => src.Ignore())
                .ForMember(dest => dest.PrimaryAccountId, src => src.Ignore())
                .ForMember(dest => dest.PrimaryAccount, src => src.Ignore())
                .ForMember(dest => dest.LedgerName, src => src.Ignore())
                .ForMember(dest => dest.ReceiptHead, src => src.Ignore())
                .ForMember(dest => dest.ReceiptSubhead, src => src.Ignore());
                
                cfg.CreateMap<ChallanReceiptIncomeDetailVM, ReceiptIncomeDetail>()
                .ForMember(dest => dest.ReceiptIncomeId, opts => opts.MapFrom(src => src.ReceiptIncomeId))
                .ForMember(dest => dest.DepositHeadId, opts => opts.MapFrom(src => src.DepositHeadId))
                .ForMember(dest => dest.SubDepositHeadId, opts => opts.MapFrom(src => src.SubDepositHeadId))
                .ForMember(dest => dest.LedgerId, opts => opts.MapFrom(src => src.LedgerId))
                .ForMember(dest => dest.TaxableAmount, opts => opts.MapFrom(src => src.TaxableAmount))
                .ForMember(dest => dest.ReceiptHeadId, opts => opts.MapFrom(src => src.ReceiptHeadId))
                .ForMember(dest => dest.ReceiptSubheadId, opts => opts.MapFrom(src => src.ReceiptSubheadId))
                .ForMember(dest => dest.Id, opts => opts.MapFrom(src => src.ReceiptSubheadId))
                .ForAllOtherMembers(dest => dest.Ignore());

                cfg.CreateMap<CashVoucherMasterVM, CashVoucherMaster>().ReverseMap();
                cfg.CreateMap<CashVoucherDetailVM, CashVoucherDetail>().ReverseMap();

                cfg.CreateMap<USPJalReceiptDetailReportVM, USP_JalReceiptDetailReport_Result>().ReverseMap();
                cfg.CreateMap<USPJalDivisionalReceiptReportVM, USP_JalDivisionalReceiptReport_Result>().ReverseMap();

                cfg.CreateMap<USPLandChecklistReportVM, USP_LandChecklistReport_Result>().ReverseMap();
                cfg.CreateMap<USPLandChecklistSummaryReportVM, USP_LandChecklistSummaryReport_Result>().ReverseMap();

                cfg.CreateMap<USPReceiptDetailReportVM, USP_ReceiptDetailReport_Result>().ReverseMap();
                cfg.CreateMap<USPReceiptSummaryReportVM, USP_ReceiptSummaryReport_Result>().ReverseMap();
                //
                cfg.CreateMap<USP_BudgetDivisionalReportVM, USP_BudgetDivisionalReport_Result>().ReverseMap();

                cfg.CreateMap<USP_TDSPayableReportVM, USP_TDSPayableReport_Result>().ReverseMap();
                cfg.CreateMap<USP_GSTPaymentReportVM, USP_GSTPaymentReport_Result>().ReverseMap();
                cfg.CreateMap<USP_GSTChallanReceiptVM, USP_GSTChallanReceipt_Result>().ReverseMap();
                cfg.CreateMap<USP_GeneralPropertyLedgerVM, USP_GeneralPropertyLedger_Result>().ReverseMap();

                cfg.CreateMap<MCLRViewModel, MCLR>().ReverseMap();
                cfg.CreateMap<GSTMasterDetailVM, GSTMasterDetail>().ReverseMap();

                cfg.CreateMap<USP_PyVoucherTransactionVM, USP_PyVoucherTransaction_Result>().ReverseMap();

                cfg.CreateMap<EmployeeMaster, EmployeeMasterVM>().ReverseMap();

                cfg.CreateMap<NomenclatureInfo, NomenclatureViewModel>().ReverseMap();

                cfg.CreateMap<USP_TDS_SummaryReportVM, USP_TDS_SummaryReport_Result>().ReverseMap();

                cfg.CreateMap<USP_AdministrativeExpenseReportVM, USP_AdministrativeExpenseReport_Result>().ReverseMap();
                cfg.CreateMap<USP_AdministrativeExpenseSummaryReportVM, USP_AdministrativeExpenseSummaryReport_Result>().ReverseMap();

                cfg.CreateMap<ReceiptIncome, ReceiptIncomeModel>().ReverseMap();
                cfg.CreateMap<ReceiptIncomeDetail, ReceiptIncomeDetailModel>().ReverseMap();

                cfg.CreateMap<ReceiptIncome, ReceiptIncomeViewModel>().ReverseMap()
                .ForMember(dest => dest.ChallanNo, opts => opts.MapFrom(src => src.ChallanId))
                .ForMember(dest => dest.ApplicantName, opts => opts.MapFrom(src => src.Applicant))
                .ForMember(dest => dest.DepositorName, opts => opts.MapFrom(src => src.Depositor))
                .ForMember(dest => dest.PlotName, opts => opts.MapFrom(src => src.PlotNo))
                .ForMember(dest => dest.RegId, opts => opts.MapFrom(src => src.RegistrationId))
                .ForMember(dest => dest.OldReceiptId, opts => opts.MapFrom(src => src.ExReceiptId))
                .ForAllOtherMembers(dest => dest.Ignore());

                //cfg.CreateMap<ReceiptIncomeDetail, ReceiptIncomeDetailVM>()
                //.ForMember(dest => dest.AccountHeadId, opts => opts.MapFrom(src => src.DepositHeadId))
                //.ForMember(dest => dest.PrimaryAccountId, opts => opts.MapFrom(src => src.SubDepositHeadId))
                //.ForMember(dest => dest.HeadAmount, opts => opts.MapFrom(src => src.TaxableAmount))
                //.ForMember(dest => dest.AccountHead, src => src.Ignore())
                //.ForMember(dest => dest.PrimaryAccount, src => src.Ignore())
                //.ForMember(dest => dest.PrimaryAccountId, src => src.Ignore())
                ////.ForMember(dest => dest.DepositHead, src => src.Ignore())
                ////.ForMember(dest => dest.DepositSubHead, src => src.Ignore())
                
                //.ForMember(dest => dest.LedgerName, src => src.Ignore())
                //.ForMember(dest => dest.ReceiptHead, src => src.Ignore())
                //.ForMember(dest => dest.ReceiptType, src => src.Ignore());

                cfg.CreateMap<ReceiptIncomeDetailVM, ReceiptIncomeDetail>().ReverseMap()
                .ForMember(dest => dest.ReceiptIncomeId, opts => opts.MapFrom(src => src.ReceiptIncomeId))
                .ForMember(dest => dest.AccountHeadId, opts => opts.MapFrom(src => src.DepositHeadId))
                .ForMember(dest => dest.PrimaryAccountId, opts => opts.MapFrom(src => src.SubDepositHeadId))
                .ForMember(dest => dest.LedgerId, opts => opts.MapFrom(src => src.LedgerId))
                //.ForMember(dest => dest.TaxableAmount, opts => opts.MapFrom(src => src.TaxableAmount))
                .ForMember(dest => dest.HeadAmount, opts => opts.MapFrom(src => src.TaxableAmount))
                .ForMember(dest => dest.ReceiptTypeId, opts => opts.MapFrom(src => src.ReceiptHeadId))
                .ForMember(dest => dest.ReceiptHeadId, opts => opts.MapFrom(src => src.ReceiptSubheadId))
                .ForMember(dest => dest.CGSTAmount, opts => opts.MapFrom(src => src.CGSTPayableAmount))
                .ForMember(dest => dest.SGSTAmount, opts => opts.MapFrom(src => src.SGSTPayableAmount))
                .ForMember(dest => dest.IGSTAmount, opts => opts.MapFrom(src => src.IGSTPayableAmount))
                .ForMember(dest => dest.IsActive, opts => opts.MapFrom(src => src.IsActive))
                .ForAllOtherMembers(dest => dest.Ignore());

                cfg.CreateMap<USP_ProjectStatusReportVM, USP_ProjectStatusReport_Result>().ReverseMap();
                cfg.CreateMap<USP_ProjectStatusReportVM, USP_ProjectStatusReportByStartDate_Result>().ReverseMap();
                cfg.CreateMap<USP_ProjectStatusReportVM, USP_ProjectStatusReportByEndDate_Result>().ReverseMap();
                cfg.CreateMap<USP_ProjectStatusReportVM, USP_ProjectStatusReportByEntryDate_Result>().ReverseMap();

                cfg.CreateMap<USP_ProjectSummaryReportVM, USP_ProjectSummaryReport_Result>().ReverseMap();
                cfg.CreateMap<USP_ChallanStatusReportVM, USP_ChallanStatusReport_Result>().ReverseMap();
                
            });

            return config;
        }
    }
}