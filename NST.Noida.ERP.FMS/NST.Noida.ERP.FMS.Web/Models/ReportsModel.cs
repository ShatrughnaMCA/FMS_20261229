
using NST.Noida.ERP.FMS.ViewModel;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Web.Models
{
    public class ReportsModel
    {
        #region Trial Balance

        private List<TrialBalanceLedgerWiseVM> trialBalanceLedgerWiseModel;
        public List<TrialBalanceLedgerWiseVM> TrialBalanceLedgerWiseModel() { return trialBalanceLedgerWiseModel; }

		#endregion
		
		#region Bank
		private List<BankReportVM> bankReportModel;
        public List<BankReportVM> BankReportModel() { return bankReportModel; }

        private List<USPBankAccountReportVM> BankAccountReportModel;
        public List<USPBankAccountReportVM> BankAccountReportList() { return BankAccountReportModel; }
        #endregion

        #region CashBook

        private List<CashBankBookReportVM> cashBankBookReportModel;
        public List<CashBankBookReportVM> CashBankBookReportModel() { return cashBankBookReportModel; }

        #endregion

        #region Chart of Account

        private List<COALedgerDetailReportVM> chartOfAccountReportModel;
        public List<COALedgerDetailReportVM> ChartOfAccountReportModel() { return chartOfAccountReportModel; }

        #endregion

        #region Receipt

        private List<ReceiptReportVM> receiptReportModel;
        public List<ReceiptReportVM> ReceiptReportModel() { return receiptReportModel; }

        private List<ReceiptChallanReportVM> _ChallanReportModel;
        public List<ReceiptChallanReportVM> ChallanReceiptModel() { return _ChallanReportModel; }
        private List<ReceiptChallanTransReportVM> _ChallanTransReportModel;
        public List<ReceiptChallanTransReportVM> ChallanTransReceiptModel() { return _ChallanTransReportModel; }

        private List<USPJalDivisionalReceiptReportVM> _JalDivisionalReportModel;
        public List<USPJalDivisionalReceiptReportVM> JalDivisionalReceiptModel() { return _JalDivisionalReportModel; }

        private List<USPJalReceiptDetailReportVM> _JalReceiptDetailReportModel;
        public List<USPJalReceiptDetailReportVM> JalReceiptDetailModel() { return _JalReceiptDetailReportModel; }

        private List<USPReceiptDetailReportVM> _ReceiptDetailReportModel;
        public List<USPReceiptDetailReportVM> USPReceiptDetailReportModel() { return _ReceiptDetailReportModel; }

        private List<USPReceiptSummaryReportVM> _ReceiptSummaryReportModel;
        public List<USPReceiptSummaryReportVM> USPReceiptSummaryReportModel() { return _ReceiptSummaryReportModel; }

        #endregion

        #region Department

        private List<DepartmentBudgetReportVM> departmentBudgetReportModel;
        public List<DepartmentBudgetReportVM> DepartmentBudgetReportModel() { return departmentBudgetReportModel; }

        #endregion

        #region Property Ledger

        private List<PropertyLedgerReportVM> propertyLedgerHeadVM;
        public List<PropertyLedgerReportVM> PropertyLedgerHeadModel() { return propertyLedgerHeadVM; }

        private List<PropertyLedgerReportVM> propertyLedgerChallanBankVM;
        public List<PropertyLedgerReportVM> PropertyLedgerChallanBankModel() { return propertyLedgerChallanBankVM; }

        #endregion

        #region Account Head

        private List<AccountHeadDetailVM> accountHeadDetailVM;
        public List<AccountHeadDetailVM> AccountHeadDetailModel() { return accountHeadDetailVM; }

        #endregion

        #region Payment
        private List<PaymentReportVM> paymentReportModel;
        public List<PaymentReportVM> PaymentReportModel() { return paymentReportModel; }

        private List<ChequeRTGSPaymentVM> chequeRTGSPaymentModel;
        public List<ChequeRTGSPaymentVM> ChequeRTGSPaymentModel() { return chequeRTGSPaymentModel; }

        private List<TaxReportVM> _PaymentCheckList;
        public List<TaxReportVM> USPPaymentCheckListReport() { return _PaymentCheckList; }

        private List<USPCentralAccountPaymentReportVM> _CentralAccountPaymentReport;
        public List<USPCentralAccountPaymentReportVM> USPCentralAccountPaymentReport() { return _CentralAccountPaymentReport; }

        private List<USPPaymentDeductionReportVM> _PaymentDeductionReport;
        public List<USPPaymentDeductionReportVM> USPPaymentDeductionReport() { return _PaymentDeductionReport; }

        private List<JournalVoucherViewModel> _JournalVoucherModel;
        public List<JournalVoucherViewModel> JournalVoucherModel() { return _JournalVoucherModel; }

        private List<CashVoucherViewModel> _CashVoucherModel;
        public List<CashVoucherViewModel> CashVoucherReportModel() { return _CashVoucherModel; }

        private List<DeductionViewModel> _PayDeductionModel;
        public List<DeductionViewModel> PaymentDeductionReportModel() { return _PayDeductionModel; }

        private List<USPLandChecklistReportVM> _LandChecklistModel;
        public List<USPLandChecklistReportVM> USPLandChecklistReportModel() { return _LandChecklistModel; }

        private List<USPLandChecklistSummaryReportVM> _LandChecklistSummaryModel;
        public List<USPLandChecklistSummaryReportVM> USPLandChecklistSummaryReportModel() { return _LandChecklistSummaryModel; }

        private List<USP_DCReceiptReportVM> _USPReceiptReportModel;
        public List<USP_DCReceiptReportVM> USPReceiptReportModel() { return _USPReceiptReportModel; }

        private List<USP_PropertyLedgerDetailVM> _USPPropertyLedgerDetailModel;
        public List<USP_PropertyLedgerDetailVM> USPPropertyLedgerDetailModel() { return _USPPropertyLedgerDetailModel; }

        private List<USP_GeneralPropertyLedgerVM> _USP_GeneralPropertyLedgerModel;
        public List<USP_GeneralPropertyLedgerVM> USP_GeneralPropertyLedgerModel() { return _USP_GeneralPropertyLedgerModel; }

        private List<USP_TDSPaymentReportCAVM> _USPTDSPaymentReportModel;
        public List<USP_TDSPaymentReportCAVM> USPTDSPaymentReportModel() { return _USPTDSPaymentReportModel; }

        private List<GST_TDS_PaymentCAVM> _USP_GST_TDS_PaymentCAModel;
        public List<GST_TDS_PaymentCAVM> GST_TDS_PaymentCAModel() { return _USP_GST_TDS_PaymentCAModel; }

        private List<USP_DivisionalFinancialReportVM> _USPDivisionalFinancialReportModel;
        public List<USP_DivisionalFinancialReportVM> USPDivisionalFinancialReportModel() { return _USPDivisionalFinancialReportModel; }

        private List<USP_GST_TDSPaymentReportVM> _USP_GST_TDSPaymentReportModel;
        public List<USP_GST_TDSPaymentReportVM> USP_GST_TDSPaymentReportModel() { return _USP_GST_TDSPaymentReportModel; }
        #endregion

        #region Work Code Budget
        private List<BudgetReportVM> workcodeBudgetReportModel;
        public List<BudgetReportVM> WorkcodeBudgetReportModel() { return workcodeBudgetReportModel; }

        private List<USPBudgetSummaryReportVM> _USPBudgetSummaryReportList;
        public List<USPBudgetSummaryReportVM> USPBudgetSummaryReportModel() { return _USPBudgetSummaryReportList; }
        #endregion

        #region Party/Customer Ledger

        private List<CustomerLedgerDetailsVM> customerLedgerDetailsVM;
        public List<CustomerLedgerDetailsVM> CustomerLedgerDetailsModel() { return customerLedgerDetailsVM; }

        private List<USPPartyLedgerReportVM> _PartyLedgerDetailsVM;
        public List<USPPartyLedgerReportVM> PartyLedgerReportSPM() { return _PartyLedgerDetailsVM; }

        private List<USPPartyLedgerSummaryReportVM> _PartyLedgerSummaryVM;
        public List<USPPartyLedgerSummaryReportVM> PartyLedgerSummaryReportSPM() { return _PartyLedgerSummaryVM; }

        #endregion

        #region Payroll

        private List<PayrollReportVM> payrollReportModel;
        public List<PayrollReportVM> PayrollReportModel() { return payrollReportModel; }

        #endregion

        #region Ledger

        private List<LedgerReportVM> ledgerReportModel;
        public List<LedgerReportVM> LedgerReportModel() { return ledgerReportModel; }

        #endregion

        #region TDS Payable

        private List<USP_GSTPaymentReportVM> _USP_GSTPaymentReportList;
        public List<USP_GSTPaymentReportVM> USP_GSTPaymentReportModel() { return _USP_GSTPaymentReportList; }

        private List<USP_GSTChallanReceiptVM> _USP_GSTChallanReceiptList;
        public List<USP_GSTChallanReceiptVM> USP_GSTChallanReceiptModel() { return _USP_GSTChallanReceiptList; }

        private List<USP_TDSPayableReportVM> _USP_TDSPayableReportList;
        public List<USP_TDSPayableReportVM> USP_TDSPayableReportModel() { return _USP_TDSPayableReportList; }

        private List<USPTaxSummaryVM> USPTaxSummaryModel;
        public List<USPTaxSummaryVM> USPTaxSummaryList() { return USPTaxSummaryModel; }

        private List<USP_TDS_SummaryReportVM> USP_TDS_SummaryReportModel;
        public List<USP_TDS_SummaryReportVM> USP_TDS_SummaryList() { return USP_TDS_SummaryReportModel; }

        #endregion

        #region GST Payable

        private List<GSTPayableReportVM> gstPayableReportModel;
        public List<GSTPayableReportVM> GSTPayableReportModel() { return gstPayableReportModel; }

        #endregion

        #region Balance Sheet / Profit Loss

        private List<BalanceSheetReportVM> balanceSheetReportModel;
        public List<BalanceSheetReportVM> BalanceSheetReportModel() { return balanceSheetReportModel; }

        #endregion

        #region RTGSReportVM

        private List<RTGSReportVM> rtgsReport;
        public List<RTGSReportVM> RTGSReportModel() { return rtgsReport; }

        private List<VoucherMasterViewModel> _PaymentVoucher;
        public List<VoucherMasterViewModel> PaymentVoucherModel() { return _PaymentVoucher; }

        #endregion

        #region Work Code Budget Transfer Report

        private List<WorkCodeBudgetTransferReportVM> workCodeBudgetTransferReportModel;
        public List<WorkCodeBudgetTransferReportVM> WorkCodeBudgetTransferReportModel() { return workCodeBudgetTransferReportModel; }

        #endregion

        #region PIR Report

        private List<PIRReportVM> pirReportModel;
        public List<PIRReportVM> PIRReportModel() { return pirReportModel; }

        private List<USPDivisionalDetailPIReportVM> DvznlPIRReport;
        public List<USPDivisionalDetailPIReportVM> DivisionalPIReport() { return DvznlPIRReport; }

        private List<USPDepartmentByHeadPIReportVM> DeptPIRReport;
        public List<USPDepartmentByHeadPIReportVM> USPDepartmentPIReportByHead() { return DeptPIRReport; }
        private List<USPDepartmentMasterPIReportVM> DeptMasterPIRReport;
        public List<USPDepartmentMasterPIReportVM> USPDepartmentMasterPIReport() { return DeptMasterPIRReport; }

        #endregion

        #region Expense Voucher

        private ExpenseVoucherMasterVM expenseVoucherVM;
		public ExpenseVoucherMasterVM ExpenseVoucherModel() { return expenseVoucherVM; }

        #endregion

        #region Cheque Print
        private List<ChequePrintViewModel> _RTGSCheque;
        public List<ChequePrintViewModel> RTGSChequeModel() { return _RTGSCheque; }

        private List<ChequeDispatchViewModel> _ChequePrintModel;
        public List<ChequeDispatchViewModel> ChequePrintModel() { return _ChequePrintModel; }
        #endregion

        //USPBankChallanStatementReportVM
        private List<USPBankChallanStatementReportVM> _USPBankChallanStatementReportModel;
        public List<USPBankChallanStatementReportVM> USPBankChallanStatementReportModel() { return _USPBankChallanStatementReportModel; }
        //USPReceiptAmountReportModel
        private List<USPReceiptAmountReportVM> _USPReceiptAmountReportModel;
        public List<USPReceiptAmountReportVM> USPReceiptAmountReportModel() { return _USPReceiptAmountReportModel; }
        //USPOneDayCashReportModel
        private List<USPOneDayCashPaymentReportVM> _USPOneDayCashReportModel;
        public List<USPOneDayCashPaymentReportVM> USPOneDayCashReportModel() { return _USPOneDayCashReportModel; }
        //CashVoucherReportModel => CashStatementReportModel
        private List<CashPaymentReportVM> _CashStatementReportModel;
        public List<CashPaymentReportVM> CashStatementReportModel() { return _CashStatementReportModel; }

        //private List<USP_ReceiptDetailReportVM> _USP_ReceiptDetailReporModel;
        //public List<USP_ReceiptDetailReportVM> USPReceiptDetailReporModel() { return _USP_ReceiptDetailReporModel; }

        private List<ContractBondViewModel> _ContractBondViewModel;
        public List<ContractBondViewModel> ContractBondViewModel() { return _ContractBondViewModel; }

        private List<USP_ExVoucherTransactionVM> _USP_ExVoucherTransactionVM;
        public List<USP_ExVoucherTransactionVM> USP_ExVoucherTransactionVM() { return _USP_ExVoucherTransactionVM; }

        private List<USP_PyVoucherTransactionVM> _USP_PyVoucherTransactionVM;
        public List<USP_PyVoucherTransactionVM> USP_PyVoucherTransactionVM() { return _USP_PyVoucherTransactionVM; }

        private List<PartyViewModel> _PartyViewModel;
        public List<PartyViewModel> VoucherPartyViewModel() { return _PartyViewModel; }

        private List<USP_ProjectPaymentSummaryReportVM> _USP_ProjectPaymentSummaryReport;
        public List<USP_ProjectPaymentSummaryReportVM> USP_ProjectPaymentSummaryReport() { return _USP_ProjectPaymentSummaryReport; }

        private List<ChallanViewModel> _ChallanViewModel;
        public List<ChallanViewModel> ChallanViewModel() { return _ChallanViewModel; }

        private List<ChallanTransViewModel> _ChallanTransactionViewModel;
        public List<ChallanTransViewModel> ChallanTransactionViewModel() { return _ChallanTransactionViewModel; }

        private List<USP_BudgetDivisionalReportVM> _USP_BudgetDivisionalReportVM;
        public List<USP_BudgetDivisionalReportVM> USPBudgetDivisionalReportModel() { return _USP_BudgetDivisionalReportVM; }

        private List<USP_ReceiptDetailReportByAmountVM> _USP_ReceiptDetailReportByAmountVM;
        public List<USP_ReceiptDetailReportByAmountVM> USPReceiptDetailReportByAmountModel() { return _USP_ReceiptDetailReportByAmountVM; }

        private List<USP_PropertyLedgerSummaryVM> _USP_PropertyLedgerSummaryVM;
        public List<USP_PropertyLedgerSummaryVM> USPPropertyLedgerSummaryModel() { return _USP_PropertyLedgerSummaryVM; }

        private List<USP_RTGSPaymentDetailVM> _USP_RTGSPaymentDetailVM;
        public List<USP_RTGSPaymentDetailVM> USP_RTGSPaymentDetailModel() { return _USP_RTGSPaymentDetailVM; }

        private List<RTGSDispatchMasterVM> RTGSDispatchMasterVM;
        public List<RTGSDispatchMasterVM> RTGSDispatchMasterModel() { return RTGSDispatchMasterVM; }

        private List<USP_OutsourcingPaymentSummaryVM> _USP_OutsourcingPaymentSummaryVM;
        public List<USP_OutsourcingPaymentSummaryVM> USP_OutsourcingPaymentSummaryModel() { return _USP_OutsourcingPaymentSummaryVM; }

        private List<USP_OutsourcingPaymentReportVM> _USP_OutsourcingPaymentReportVM;
        public List<USP_OutsourcingPaymentReportVM> USP_OutsourcingPaymentReportModel() { return _USP_OutsourcingPaymentReportVM; }

        private List<USP_BudgetTypePaymentReportVM> _USP_BudgetTypePaymentReportVM;
        public List<USP_BudgetTypePaymentReportVM> USP_BudgetTypePaymentReportModel() { return _USP_BudgetTypePaymentReportVM; }

        private List<USP_DivisionalBudgetTypePaymentVM> _USP_DivisionalBudgetTypePaymentVM;
        public List<USP_DivisionalBudgetTypePaymentVM> USP_DivisionalBudgetTypePaymentModel() { return _USP_DivisionalBudgetTypePaymentVM; }

        private List<USP_DivisionalWorkCodeBudgetTypePaymentVM> _USP_DivisionalWorkCodeBudgetTypePaymentVM;
        public List<USP_DivisionalWorkCodeBudgetTypePaymentVM> USP_DivisionalWorkCodeBudgetTypePaymentModel() { return _USP_DivisionalWorkCodeBudgetTypePaymentVM; }

        private List<USP_RTGSSummaryReportVM> _USP_RTGSSummaryReportVM;
        public List<USP_RTGSSummaryReportVM> USP_RTGSSummaryReportModel() { return _USP_RTGSSummaryReportVM; }

        private List<USP_ChequeSummaryReportVM> _USP_ChequeSummaryReportVM;
        public List<USP_ChequeSummaryReportVM> USP_ChequeSummaryReportModel() { return _USP_ChequeSummaryReportVM; }

        private List<PartyMasterVM> _PartyMasterVM;
        public List<PartyMasterVM> PartyInfoModel() { return _PartyMasterVM; }

        private List<VoucherInvoiceMasterVM> _VoucherInvoiceMasterVM;
        public List<VoucherInvoiceMasterVM> VoucherInvoiceMasterModel() { return _VoucherInvoiceMasterVM; }

        private List<VoucherInvoiceReportVM> _VoucherInvoiceReportVM;
        public List<VoucherInvoiceReportVM> VoucherInvoiceReportModel() { return _VoucherInvoiceReportVM; }

        private List<ReVoucherReportVM> _ReVoucherReportVM;
        public List<ReVoucherReportVM> ReverseVoucherReportModel() { return _ReVoucherReportVM; }

        private List<USP_AdministrativeExpenseReportVM> _USP_AdministrativeExpenseReportVM;
        public List<USP_AdministrativeExpenseReportVM> _USP_AdministrativeExpenseModel() { return _USP_AdministrativeExpenseReportVM; }

        private List<USP_AdministrativeExpenseSummaryReportVM> _USP_AdministrativeExpenseSummaryReportVM;
        public List<USP_AdministrativeExpenseSummaryReportVM> _USP_AdministrativeExpenseSummaryModel() { return _USP_AdministrativeExpenseSummaryReportVM; }
    }

    public class RDLCReportName
    {
        public const string TrialBalanceLedgerWiseReport = "TrialBalanceLedgerWiseReport.rdlc";
        public const string CashBankBookReport = "CashBankBookReport.rdlc";
        public const string CashBankBookSummaryReport = "CashBankBookSummaryReport.rdlc";
        public const string ChartOfAccountReport = "ChartOfAccountReport.rdlc";
        public const string BankReport = "BankReport.rdlc";
        public const string DepartmentWiseBudgetReport = "DepartmentWiseBudgetReport.rdlc";
        public const string ReceiptReport = "ReceiptReport.rdlc";
        public const string ReceiptSummaryReport = "ReceiptSummaryReport.rdlc";
        public const string PropertyLedgerHeadWiseReport = "PropertyLedgerHeadWiseReport.rdlc";
        public const string PropertyLedgerChallanBankWiseReport = "PropertyLedgerChallanBankWiseReport.rdlc";
        public const string AccountHeadDetailReport = "AccountHeadDetailReport.rdlc";
        public const string AllReceiptReport = "AllReceiptReport.rdlc";
        public const string AllPaymentReport = "AllPaymentReport.rdlc";
        public const string ChequeAndRTGSPaymentReport = "ChequeAndRTGSPaymentReport.rdlc";
        public const string GSTHeadWiseReport = "GSTHeadWiseReport.rdlc";
        public const string WorkCodeWiseReport = "WorkCodeWiseReport.rdlc";
        public const string PartyLedgerReport = "PartyLedgerReport.rdlc";
        public const string PartyLedgerSummaryReport = "PartyLedgerSummaryReport.rdlc";
        public const string PayrollReport = "PayrollReport.rdlc";
        public const string LedgerReport = "LedgerReport.rdlc";
        public const string TDSPayableReport = "TDSPayableReport.rdlc";
        public const string GSTPayableReport = "GSTPayableReport.rdlc";
        public const string BalanceSheetReport = "BalanceSheetReport.rdlc";
        public const string BalanceSheetScheduleReport = "BalanceSheetScheduleReport.rdlc";
        public const string WorkCodeBudgetTransferReport = "WorkCodeBudgetTransferReport.rdlc";
        public const string RTGSReport = "RTGSReport.rdlc";
        public const string PIRReport = "PIRReport.rdlc";
        public const string DigitalSignBudget = "DigitalSignBudget.rdlc";
        public const string ExpenseVoucherReport = "ExpenseVoucherDetailsReport.rdlc";

        public const string DivisionalIncomeTaxReport = "DivisionalIncomeTaxReport.rdlc";
        public const string DivisionalCGSTReport = "DivisionalCGSTReport.rdlc";
        public const string DivisioinalSGSTReport = "DivisioinalSGSTReport.rdlc";
        public const string DivisionalIGSTReport = "DivisionalIGSTReport.rdlc";
        public const string DivisionalLabourCessReport = "DivisionalLabourCessReport.rdlc";

        public const string NoidaAuthorityCheque = "NoidaAuthorityChequeReport.rdlc";
        public const string AuthorityChequePrint = "RTGSChequePrint.rdlc";
        public const string PaymentVoucher = "PaymentVoucherPrint.rdlc";
    }

    public class ReportName
    {
        public const string TrialBalanceReport = "Trial Balance Report";
        public const string CashBankBookReport = "Cash Bank Book Report";
        public const string ChartOfAccountReport = "Chart of Accounts";
        public const string BudgetReport = "Budget Report";
        public const string BankReport = "Bank Detail Report";
        public const string ReceiptReport = "Receipt Report";
        public const string PropertyLedgerReport = "Property Ledger Report";
        public const string PaymentReport = "Payment Report";
        public const string GSTReport = "GST Report";
        public const string PartyLedgerReport = "Party Ledger Report";
        public const string PayrollReport = "Payroll Report";
        public const string LedgerReport = "Ledger Report";
        public const string TDSPayableReport = "TDS Payable Report";
        public const string GSTPayableReport = "GST Payable Report";
        public const string BalanceSheetReport = "Balance Sheet Report";
        public const string ProfitLossReport = "Profit Loss A/C";
        public const string WorkCodeBudgetTransferReport = "Work Code Budget Transfer Report";
        public const string PIRReport = "Receipt and Payment Report";
        public const string ExpenseVoucherReport = "Expense Voucher Report";
        public const string TaxReport = "Tax Report";

        public const string NoidaAuthorityCheque = "Noida Authority Cheque";
        public const string PaymentVoucher = "Noida Authority Payment Voucher";
    }
}