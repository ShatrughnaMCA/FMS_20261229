using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service.Challan
{
    public interface IFMSChallanService : IFMSService
    {
        DataSourceResult GetRIdList(DataSourceRequest request);
        DataSourceResult GetMasterSearchParameter(DataSourceRequest request, ChallanViewModel model);
        DataSourceResult GetBankListForPayment(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetBranchListOfBank(DataSourceRequest request, int? bankId);
        DataSourceResult GetReceiptSubHeadList(DataSourceRequest request, int? id);
        DataSourceResult GetReceiptHeadList(DataSourceRequest request);
        DataSourceResult GetTempChallanCharges(DataSourceRequest request, ChallanViewModel model);
        ChallanViewModel SaveChallanDetails(ChallanViewModel model);
        ChallanViewModel SaveTempChallanCharges(ChallanViewModel model);
        ChallanViewModel GetPropertyDetailById(ChallanViewModel model);
        BranchMasterVM GetBankAccountDetailById(ChallanViewModel model);
        int CheckChallanSessionDataById(ChallanViewModel model);
        EmployeeDetailsVM GetEmployeeDetailsById(int empId);
        DataSourceResult GetEmployeeList(DataSourceRequest request);
        decimal GetTotalAmount(decimal? amount);
        DataSourceResult GetTempChallanChargesForEmployee(DataSourceRequest request);
        ChallanViewModel SaveTempChallanChargeDetailForEmployee(ChallanViewModel model);
        ChallanViewModel SaveChallanDetailsForEmployee(ChallanViewModel model);

        DataSourceResult GetRegistrationIdListAsDataSource(DataSourceRequest request, DropDownListVM model);
        ChallanViewModel TempCalculationForPartialChallan(ChallanViewModel model);
        DataSourceResult GetAllPropertyTypes(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetAllConfigValuesByTypeName(DataSourceRequest request, string masterParam);
        DataSourceResult GetGeneralAdminPropertyAsDataSource(DataSourceRequest request, PropertyViewModel model);
        ChallanViewModel GetPropertyDetailByConsumerId(ChallanViewModel model);
        DataSourceResult GetDepartmentList(DataSourceRequest request, DropDownListVM model);
        ChallanViewModel DisplayChallan(ChallanViewModel model);
        ChallanViewModel GetApplicantDetailForChallanById(ChallanViewModel model);
        DataSourceResult GetCategoryList(DataSourceRequest request, ChallanViewModel model);
        DataSourceResult GetPayableAmountListAsDataSource(DataSourceRequest request, ChallanViewModel model);
        ChallanViewModel GetOnlinePaymentChallanById(ChallanViewModel model);
        ChallanViewModel PayOnlineChallanById(ChallanViewModel model);
        ChallanViewModel GetChallanDetailsBYId(ChallanViewModel challan);
        bool SaveIDBIServiceResponse(ChallanViewModel model, string res);
        DataSourceResult GetChallanChargeDetailsForEdit(DataSourceRequest request, ChallanViewModel model);
        ChallanViewModel SaveTempChallanChargesForEdit(ChallanViewModel model);
        ChallanViewModel UpdateChallanDetails(ChallanViewModel model);
        decimal GetTotalTempChallanAmount(decimal? amount,int? challanId);
        ChallanViewModel SaveUpdatedChallanForApproval(ChallanViewModel model);
        DataSourceResult GetModifiedChallanChargeDetails(DataSourceRequest request, ChallanViewModel model);
        DataSourceResult GetReceiptHeadListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetReceiptSubHeadListAsDataSource(DataSourceRequest request, DropDownListVM model);
        ReceiptChallanViewModel SaveAndGenerateSalaryBillChallan(ReceiptChallanViewModel model);
        ReceiptChallanViewModel VerifyChallanAndReceipt(ReceiptChallanViewModel model);
        DataSourceResult GetAllReceiptHeadListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetBankListForChallanAsDataSource(DataSourceRequest request, DropDownListVM model);
        ChallanViewModel SaveAndGenerateChallan(ChallanViewModel model);
        ChallanViewModel GetDetailsByIdToDownloadChallan(ChallanViewModel challan);
        EmployeeMasterVM GetEmployeeBasicInfoById(int empId);
        DataSourceResult GetReceiptHeadMasterAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetReceiptGSTEnablementAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetGeneralPropertyCategoryAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetVendingZoneListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, DropDownListVM model);
        ReceiptIncomeViewModel SaveOnlineReceiptVoucher(ReceiptIncomeViewModel receipt);
        DataSourceResult GetBlockListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetPlotListAsDataSource(DataSourceRequest request, DropDownListVM model);
        PropertyViewModel GetPropertyInfoByPropertyNo(PropertyViewModel model);
        DataSourceResult GetChallanListAsDataSource(DataSourceRequest request, ChallanViewModel model);
        ChallanViewModel GetChallanInfoDetailById(ChallanViewModel model);
        ChallanViewModel UpdateChallanReceiptDetailById(ChallanViewModel model);
        DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetChallanBankListAsDataSource(DataSourceRequest request, BankViewModel model);
        DataSourceResult GetPropertyTypeListAsDataSource(DataSourceRequest request, DropDownListVM model);
        ChallanViewModel GetApplicantInfoDetailById(ChallanViewModel model);
        DataSourceResult GetReceiptTypeListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetBankListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetBranchListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetReceiptChallanBankAccountAsDataSource(DataSourceRequest request, DropDownListVM model);
        ChallanBankAccountVM GetReceiptChallanBankAccountDetailById(DataSourceRequest request, ChallanBankAccountVM model);
        ChallanViewModel GetExChallanDetailByChallanId(ChallanViewModel model);
        DataSourceResult GetExChallanFinancialYearListAsDataSource(DataSourceRequest request, DropDownListVM model);
        DataSourceResult GetExChallanListAsDataSource(DataSourceRequest request, ChallanViewModel model);
    }
}
