using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Contracts;
using System;
using System.Collections.Generic;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.ViewModel;
using System.Web;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSExpenseVoucherService : IFMSService
    {
        List<VoucherApprovalHierarchy> getAllParentVoucherNumber(int RoleId);
        ExpenseVoucherMasterVM IsExist(string ReferenceCode);
       // bool IsExist(string ReferenceCode);
        //List<ProjectInfo> GetProject(int WorkCode);
        ExpenseVoucherVM CreateExpenseVoucher(ExpenseVoucherVM expenseVoucherVM, int userId, int roleId);
        ExpenseVoucherVM GetExpenseVoucher(int VoucherCode,int roleid);
        List<ExpenseVoucherMasterVM> GetAllExpenseVoucherNum();
        List<ExpenseVoucherMasterVM> GetExpenseAllVoucher();
        List<ExpenseVoucherMasterVM> GetAllExpenseVoucherDetails(string VoucherNumber, DateTime? VoucherDate, int? VendorId, int roleId);
        DataSourceResult GetExpenseVoucherDetailsAsDataSource(DataSourceRequest request, ExpenseVoucherMasterVM expenceVoucher);
        DataSourceResult GetExpenseVoucherListAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);

        //List<ConfigurationVM> GetAccountSubHead(object[] parameters);
        List<COALedgerDetailVM> GetAccountSubHead(object[] parameters);

        //List<MasterDataConfigVM> GetDepartmentDropDown();
        List<DepartmentMasterVM> GetDepartmentDropDown();
        List<WorkCodeVM> GetWorCodeDropDown(int DepartmentId, bool IsProject);
        List<ConfigurationVM> GetAccountCodeDropDown(int? WorkCodeId);
        List<ConfigurationVM> GetAllSavedVendor();
        List<BudgetTransferVM> GetProjectBalance(int WorkCodeId, int ProjectId);

         decimal GetBalance(int WorkCode, int ProjectCode, int DepartmentCode);
        ExpenseVoucherVM GetExpenseVoucherByRefrenceNumber(string ReferenceVoucher);

        ExpenseVoucherMasterVM GetByReferenceNumberFMS(string ReferenceNumber);
        List<DropDownVM> GetWorkCodeListByPartyId(DropDownVM ddvm);
        DataSourceResult GetExpensePartyDetailsAsDataSource(DataSourceRequest request, PartyMasterVM pmvm);
        //BookingVM GetBookingDetailsById(int? bookingId);
        //DataSourceResult GetBookingList(DataSourceRequest request);
        //DataSourceResult GetBookingInvoiceList(DataSourceRequest request, int? BookingId);
        //List<BookingInvoiceDeductionVm> GetInvoiceDetails(int? invoiceId);
        DataSourceResult GetDocumentList(DataSourceRequest request, string docType, int? id);
        //DataSourceResult GetBookingWorkCodeList(DataSourceRequest request, int? bookingId);
        //int MergeExpenseVoucher(ExpenseVoucherDeductionVM model,int UserId,int? RoleId);
        //List<BookingInvoiceOtherDeductionVM> GetInvoiceOtherDeductionDetails(int? invoiceId);
        //int UpdateBookingExpenseVoucher(ExpenseVoucherDeductionVM model, int userID, int? roleId);
        List<DropDownVM> GetWorkCircleDropDownList();
        List<ExpenseDeductionVM> GetExpenseDeductionList(int? expId);
        List<DropDownVM> GetSubDepartmentListByDept(int? departmentId);
        List<WorkCodeVM> GetWorCodeDropDownBySubDept(int? workCircleId);
        WorkCodeVM GetWorkCodeBudgetBalance(int? workcodeId);
        ExpenseVoucherVM ViewExpenseVoucher(int? voucherCode);
        DataSourceResult GetDropDownDivisionListAsDataSource(DataSourceRequest request, DropDownVM ddvm);
        DataSourceResult GetDropDownDepartmentListAsDataSource(DataSourceRequest request, DropDownVM ddvm);
        DataSourceResult GetDropDownPartyMasterListAsDataSource(DataSourceRequest request, DropDownVM ddvm);
        DataSourceResult GetDropDownWorkCodeListAsDataSource(DataSourceRequest request, DropDownVM ddvm);
        //ChequePrintViewModel SavePrintedRTGSChequeStatus(ChequePrintViewModel model);
        DataSourceResult GetProjectInfoDetailAsDataSource(DataSourceRequest request, ProjectInfoViewModel model);
        DataSourceResult GetDeductionDetailAsDataSource(DataSourceRequest request, DeductionViewModel model);
        DataSourceResult GetAccountCodeDetailAsDataSource(DataSourceRequest request, AccountCodeViewModel model);
        DataSourceResult GetTaxDeductionCodeAsDataSource(DataSourceRequest request, AccountCodeViewModel model);
        DataSourceResult GetDropDownExpenseVoucherAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        DataSourceResult GetDropDownExVoucherDetailAsDataSource(DataSourceRequest request, ExpenseVoucherDetailsVM model);
        DataSourceResult GetDropDownPartyMasterAsDataSource(DataSourceRequest request, PartyMasterVM model);
        DataSourceResult GetDropDownCOALedgerDetailAsDataSource(DataSourceRequest request, COALedgerDetailVM model);
        DataSourceResult GetDropDownDepartmentDivisionAsDataSource(DataSourceRequest request, WorkCircleMasterVM model);
        DataSourceResult GetPartyCodeDetailsAsDataSource(DataSourceRequest request, PartyMasterVM pmvm);
        DataSourceResult GetDropDownProjectByIdAsDataSource(DataSourceRequest request, ProjectInfoViewModel model);
        DataSourceResult GetDropDownAccountHeadAsDataSource(DataSourceRequest request, AccountCodeViewModel model);
        List<AccountCodeViewModel> GetDropDownAccountHeadAsList(AccountCodeViewModel model);
        List<AccountCodeViewModel> GetDropDownIncomeTaxTypeAsList(AccountCodeViewModel model);
        List<AccountCodeViewModel> GetDropDownDeductionTypeAsList(AccountCodeViewModel model);
        ExpenseVoucherViewModel SaveExpenseVoucher(ExpenseVoucherViewModel voucher);
        ExpenseVoucherViewModel GetExpenseVoucherDataByVoucherCode(ExpenseVoucherViewModel voucher);
        ExpenseVoucherViewModel SaveExpenseVoucherStatus(ExpenseVoucherViewModel voucher);
        DataSourceResult ReadExpenseVoucherDetailsAsDataSource(DataSourceRequest request, VoucherMasterViewModel model);
        List<FinancialYearVM> GetFinancialYearList(FinancialYearVM fyvm);
        DataSourceResult GetExpenseVoucherVenderDetailsByVoucherCode(DataSourceRequest request, VoucherMasterViewModel model);
        List<AccountCodeViewModel> GetDropDownAccountHeadAsListWithoutWC(AccountCodeViewModel model);
        ActionResponseVM UpdateExpenseVoucherMasterDetail(List<VoucherMasterViewModel> vouchers);
        ExpenseVoucherViewModel GetExpenseVoucherDataForVoucherPrint(ExpenseVoucherViewModel voucher);
        DataSourceResult GetDeductionTypeListAsDataSource(DataSourceRequest request, AccountCodeViewModel model);
        DataSourceResult GetWorkCodeListAsDataSource(DataSourceRequest request, WorkCodeVM model);
        ExpenseVoucherVM GetExpenseVoucherDetailByVoucherCode(int voucherCode);
        ExpenseVoucherVM SaveExpenseVoucherStatusAction(ExpenseVoucherVM expenseVoucher);
        ExpenseVoucherVM CreateExpenseVoucherII(ExpenseVoucherVM expenseVoucher);
        DataSourceResult GetExpenseVoucherDeductionListAsDataSource(DataSourceRequest request, VoucherMasterViewModel vouchers);
        DataSourceResult GetProjectPartyDetailAsDataSource(DataSourceRequest request, ProjectPartyDetailVM model);
        DataSourceResult GetPartyDetailsForExpenseVoucherAsDataSource(DataSourceRequest request, ProjectPartyDetailVM model);
        DataSourceResult GetProjectWorkCodeBudgetDetailAsDataSource(DataSourceRequest request, ExpenseVoucherWorkDetailsRelationVM model);
        ExpenseVoucherMasterVM GetExpenseVoucherMasterByVoucherCode(int voucherCode);
        List<ExpenseVoucherDetailsVM> GetExpenseVoucherMasterDetailByVoucherCode(int voucherCode);
        List<ExpenseVoucherOrderDetailVM> GetExpenseVoucherOrderDetailByVoucherCode(int voucherCode);
        List<ExpenseVoucherWorkCodeVM> GetExpenseVoucherWorkCodeDetailRelationByVoucherCode(int voucherCode);
        List<ExpenseDeductionVM> GetExpenseVoucherDeductionsByVoucherCode(int voucherCode);
        ExpenseVoucherRefundDetailVM GetExpenseVoucherRefundsByVoucherCode(int voucherCode);
        ExpenseVoucherMasterVM SaveExpenseVoucherMasterStatus(ExpenseVoucherMasterVM model);
        DataSourceResult GetWorkCodeListForExpenseVoucherAsDataSource(DataSourceRequest request, ExpenseVoucherWorkDetailsRelationVM model);
        DataSourceResult GetInvoiceDropDownListAsDataSource(DataSourceRequest request, DropDownListVM model);
        ExpenseVoucherViewModel GetInvoiceDetailInfoByInvoiceCode(ExpenseVoucherViewModel model);
        DataSourceResult GetWorkSupplyOrderDetailAsDataSource(DataSourceRequest request, WorkSupplyOrderViewModel model);
        DataSourceResult GetProjectInvoiceDetailAsDataSource(DataSourceRequest request, ProjectInvoiceViewModel model);
        WorkSupplyOrderViewModel SaveWorkSupplyOrder(WorkSupplyOrderViewModel model, HttpPostedFileBase tenderDocument, HttpPostedFileBase bOQDocument, HttpPostedFileBase orderDocument);
        WorkSupplyOrderViewModel ValidateWorkSupplyOrder(WorkSupplyOrderViewModel model);
        DataSourceResult GetVoucherInvoiceMasterAsDataSource(DataSourceRequest request, VoucherInvoiceMasterVM model);
        VoucherInvoiceMasterVM SaveVoucherInvoiceMaster(VoucherInvoiceMasterVM model, HttpPostedFileBase billDocument);
        VoucherInvoiceMasterVM GetVoucherInvoiceMasterById(VoucherInvoiceMasterVM model);
        DataSourceResult GetReversalPaymentVoucherAsDataSource(DataSourceRequest request, PaymentVoucherReversalVM model);
        PaymentVoucherReversalVM SavePaymentVoucherReversal(PaymentVoucherReversalVM model);
        PaymentVoucherReversalVM GetPaymentReversalInfoByVoucherCode(PaymentVoucherReversalVM model);
        PaymentVoucherReversalVM GetPaymentVoucherDetailForReversalByVoucherCode(PaymentVoucherReversalVM model);
        DataSourceResult GetTDSTypeListAsDataSource(DataSourceRequest request, TDSTypeMasterVM model);
    }
}
