
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSReportService : IFMSService
    {
        List<TrialBalanceLedgerWiseVM> CallSPTrialBalanceLedgerWiseAsOnDate(object[] parameters);

        List<CashBankBookReportVM> CallUSPGetCashBook(object[] parameters);

        List<BudgetReportVM> CallSPWorkCodeBudgetReport(object[] parameters);

        List<BankReportVM> CallSPBankReport(object[] parameters);

        List<COALedgerDetailReportVM> GetChartOfAccountData(object[] parameters);

        List<DepartmentBudgetReportVM> CallSPDepartmentBudgetReport(object[] parameters);

        List<ReceiptReportVM> CallUSPGetReceipt(object[] parameters);

        List<PropertyLedgerReportVM> CallUSPGetPropertyLedger(object[] parameters);

        List<AccountHeadDetailVM> CallUSPGetAccountHeadDetail(object[] parameters);

        List<PaymentReportVM> CallUSPGetAllPayment(object[] parameters);

        List<ChequeRTGSPaymentVM> CallUSPGetChequeRTGSPayment(object[] parameters);

        List<USP_GSTChallanReceiptVM> USPGSTChallanReceiptReport(ReportSearchParameter rsp);

        List<CustomerLedgerDetailsVM> CallUSPGetCustomerLedger(object[] parameters);

        List<CustomerLedgerDetailsVM> CallUSPGetVendorLedger(object[] parameters);

        List<PayrollReportVM> GetPayrollGridData(int EmployeeId, DateTime EndDate);

        List<LedgerReportVM> USPLedgersReport(object[] parameters);

        List<USP_TDSPayableReportVM> USPTDSPayableReport(ReportSearchParameter rsp);

        List<USP_GSTPaymentReportVM> USPGSTPaymentReport(ReportSearchParameter rsp);

        List<BalanceSheetReportVM> USPGetBalanceSheetReport(object[] parameters);

        List<BalanceSheetReportVM> USPGetProfitLossReport(object[] parameters);

        List<BalanceSheetReportVM> USPGetBalanceSheetScheduleReport(object[] parameters);

        List<WorkCodeBudgetTransferReportVM> USPGetWorkCodeBudgetTransferReport(object[] parameters);

        List<RTGSReportVM> RTGSReport(object[] parameters);

        List<PIRReportVM> CallUSPGetPIRReport(object[] parameters);

        List<ChequePrintViewModel> GetPaymentDetailForChequePrint(object[] parameters);
        VoucherMasterViewModel GetPaymentVoucherDetailById(VoucherMasterViewModel vvm);
        string GetERPReportAsHTML(object[] parameters);
        List<TaxReportVM> GetTaxReportByType(object[] parameters);
        DataSourceResult GetTaxDeductionListAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetTaxReportAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetTaxDeductionDetailByDivisionAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetDepartmentsDivisionAsDataSource(DataSourceRequest request, DepartmentDivisionVM model);
        DataSourceResult GetCancelledChequeListAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model);
        DataSourceResult GetChangeRequestListAsDataSource(DataSourceRequest request, ChangeRequestViewModel model);
        DataSourceResult GetBudgetBalanceReportAsDataSource(DataSourceRequest request, BudgetMasterVM model);
        DataSourceResult GetChecklistReportAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetLandPaymentDetailAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetSalaryAndBillPaymentDetailAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetDispatchedChequeListAsDataSource(DataSourceRequest request, ChequeDispatchViewModel model);
        DataSourceResult GetChecklistReportForCAAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetRevenueHeadWiseReportAsDataSource(DataSourceRequest request, RevenueReportViewModel model);
        DataSourceResult GetUSPPaymentChecklistReportAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetUSPSummaryReceiptReportAsDataSource(DataSourceRequest request, SummaryReportVM model);
        DataSourceResult GetUSPSummaryPIReportAsDataSource(DataSourceRequest request, SummaryReportVM model);
        List<USPBankAccountReportVM> CallUSPBankAccountReport(object[] parameters);
        DataSourceResult GetUSPBankAccountBalanceReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        List<USPTaxSummaryVM> GetUSPTaxSummaryRdlcReport(object[] parameters);
        List<USPDivisionalDetailPIReportVM> USPDivisionalDetailPIReport(ReportSearchParameter searchModel);
        List<USPDepartmentByHeadPIReportVM> GetUSPDepartmentPIRByHeadName(ReportSearchParameter searchModel);
        List<USPDepartmentMasterPIReportVM> GetUSPDepartmentMasterPIRByHeadName(ReportSearchParameter searchModel);
        List<USPPartyLedgerReportVM> USPPartyPaymentLedgerReport(ReportSearchParameter parameter);
        List<USPPartyLedgerSummaryReportVM> USPPartyPaymentLedgerSummaryReport(ReportSearchParameter parameter);
        DataSourceResult GetUSPCentralAccountPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        DataSourceResult GetUSPPaymentDeductionReportAsDataSource(DataSourceRequest request, ReportSearchParameter reportSearchParameter);
        DataSourceResult GetUSPChallanReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        DataSourceResult GetUSPDeductionReportAsDataSource(DataSourceRequest request, TaxReportVM model);
        DataSourceResult GetReceiptChallanDetailAsDataSource(DataSourceRequest request, ReceiptChallanViewModel challan);
        DataSourceResult GetJalDivisionalReceiptReportAsDataSource(DataSourceRequest request, ReportSearchParameter rspm);
        DataSourceResult GetJalReceiptDetailReportAsDataSource(DataSourceRequest request, ReportSearchParameter rspm);
        DataSourceResult USPLandChecklistReport(DataSourceRequest request, ReportSearchParameter searchParameter);
        DataSourceResult USPLandChecklistSummaryReport(DataSourceRequest request, ReportSearchParameter searchParameter);
        DataSourceResult USPReceiptDetailReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm);
        DataSourceResult GetUSPReceiptSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter reportSearchParameter);
        DataSourceResult GetUSPBudgetSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm);
        DataSourceResult GetMCLRReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        DataSourceResult GetGSTMasterReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        ReceiptChallanReportVM GetChallanReceiptIncomeByChallanId(ReceiptChallanReportVM model);
        List<ReceiptChallanTransReportVM> GetChallanReceiptIncomeDetailsByChallanId(ReceiptChallanTransReportVM receiptTransVM);
        List<USPOneDayCashPaymentReportVM> USPOneDayCashPaymentReport(ReportSearchParameter rspmodel);
        DataSourceResult CashPaymentStatementReport(DataSourceRequest request, ReportSearchParameter rspmodel);
        DataSourceResult USPReceiptByAmountReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm);
        DataSourceResult USPBankChallanStatementReportAsDataSource(DataSourceRequest request, ReportSearchParameter rpm);
        DataSourceResult USPReceiptReportAsDataSource(DataSourceRequest request, ReportSearchParameter reportSearchParameter);
        DataSourceResult USPPropertyLedgerDetailsAsDataSource(DataSourceRequest request, ReportSearchParameter reportSearchParameter);
        VUPropertyAllotmentSummaryVM VUPropertyAllotmentSummary(ReportSearchParameter reportSearchParameter);
        DataSourceResult GST_TDSPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        DataSourceResult USP_DivisionalPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        VoucherReportViewModel GetPaymentReportDetailByVoucherCode(VoucherReportViewModel voucherReportViewModel);
        DataSourceResult GetRTGSInformationReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        DataSourceResult GetPaymentPendencyReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        DataSourceResult GetProjectPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        DataSourceResult GetWorkSupplyOrderPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        List<USP_BudgetDivisionalReportVM> USPBudgetDivisionalReport(ReportSearchParameter searchModel);
        DataSourceResult USPReceiptDetailReportByAmountAsDataSource(DataSourceRequest request, ReportSearchParameter rpm);
        RTGSDispatchMasterVM SaveRTGSDispatchedPayment(RTGSDispatchMasterVM model);
        RTGSDispatchMasterVM GetRTGSDispatchPayment(RTGSDispatchMasterVM model);
        DataSourceResult USP_BudgetTypePaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        DataSourceResult USP_DivisionalBudgetTypePaymentAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        DataSourceResult USP_DivisionalWorkCodeBudgetTypePaymentAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        DataSourceResult USP_OutsourcingPaymentSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        DataSourceResult USP_OutsourcingPaymentReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        DataSourceResult USP_RTGSSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        DataSourceResult USP_ChequeSummaryReportAsDataSource(DataSourceRequest request, ReportSearchParameter rsp);
        PartyMasterVM GetPartyInformationDetailByPartyId(PartyMasterVM partyVM);
        VoucherInvoiceMasterVM GetVoucherInvoiceDetailById(VoucherInvoiceMasterVM invoiceVM);
        List<USP_TDS_SummaryReportVM> GetUSP_TDS_SummaryRdlcReport(object[] parameters);
        List<USP_AdministrativeExpenseReportVM> GetUSPAdministrativeExpenseReport(ReportSearchParameter rsp);
        List<USP_AdministrativeExpenseSummaryReportVM> GetUSPAdministrativeExpenseSummaryReport(ReportSearchParameter rsp);
        DataSourceResult GetAdministrativeExpenseReportAsDataSource(DataSourceRequest request, ReportSearchParameter model);
        VUGeneralPropertySummaryVM VUGeneralPropertyAllotmentSummary(ReportSearchParameter reportSearchParameter);
        VoucherReportViewModel GetReversePaymentReportDetailByVoucherCode(VoucherReportViewModel voucherReportViewModel);
        DataSourceResult GetProjectStatusReportAsDataSource(DataSourceRequest request, ParameterViewModel model);
        DataSourceResult GetProjectStatusByDivisionAsDatasSource(DataSourceRequest request, ParameterViewModel model);
    }
}
