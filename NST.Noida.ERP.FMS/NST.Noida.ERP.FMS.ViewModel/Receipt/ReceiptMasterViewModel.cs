using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ReceiptMasterViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ReceiptId { get; set; }
        public Nullable<int> SourceTypeId { get; set; }
        public Nullable<int> ReceiptIncomeId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> PaymentReceivedViaTypeId { get; set; }
        public Nullable<int> SectorId { get; set; }
        public Nullable<int> BlockId { get; set; }
        public Nullable<int> FinancialYearId { get; set; }
        public Nullable<int> RegId { get; set; }
        public Nullable<int> PlotNoId { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> PaymentReceiveTypeId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> OldReceiptId { get; set; }
        public Nullable<int> DepositHeadId { get; set; }
        public Nullable<int> SubDepositHeadId { get; set; }
        public Nullable<int> ItemSlno { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubheadId { get; set; }
        public Nullable<int> JalChallanNo { get; set; }

        public string SourceReferenceNo { get; set; }
        public string VoucherNo { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string Description { get; set; }
        public string ChallanNo { get; set; }
        public string DepartmentName { get; set; }
        public string DepositorName { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }
        public string PlotName { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantAddress { get; set; }
        public string TypeInfo { get; set; }
        public string TypeDesc { get; set; }
        public string PIMSReceiptStatus { get; set; }
        public string FinancialYearCode { get; set; }
        public string PaymentReceivedType { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptSubHead { get; set; }
        public string PropertyNo { get; set; }
        public string LedgerAccountName { get; set; }
        public string Division { get; set; }
        public string ChallanRefNo { get; set; }

        public Nullable<bool> IsYearClosed { get; set; }
        public Nullable<bool> IsEditable { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGSTPayableAmount { get; set; }
        public Nullable<decimal> SGSTPayableAmount { get; set; }
        public Nullable<decimal> IGSTPayableAmount { get; set; }

        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> BillStartDate { get; set; }
        public Nullable<System.DateTime> BillEndDate { get; set; }
        public Nullable<System.DateTime> BillDueDate { get; set; }
    }

    public class ReceiptHeadMstVM
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<int> AccountHeadRefId { get; set; }
        public Nullable<bool> IsIndustrial { get; set; }
        public Nullable<bool> IsInstitutional { get; set; }
        public Nullable<bool> IsCommercial { get; set; }
        public Nullable<bool> IsResidential { get; set; }
        public Nullable<bool> IsHousing { get; set; }
        public Nullable<bool> IsGroupHousing { get; set; }
        public Nullable<bool> IsGeneralAdmin { get; set; }
        public Nullable<bool> IsJal { get; set; }
        public Nullable<bool> IsSalaryAndBill { get; set; }
        public Nullable<bool> IsOther { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class ReceiptSubHeadMstVM
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public string ReceiptSubHead { get; set; }
        public Nullable<int> ReceiptRefId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsGSTApplied { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class ChallanReceiptIncomeVM
    {
        public int ReceiptIncomeId { get; set; }
        public string SourceReferenceNo { get; set; }
        public Nullable<int> SourceTypeId { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public Nullable<int> PaymentReceivedViaTypeId { get; set; }
        public string Description { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DepositorName { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string SectorName { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string BlockName { get; set; }
        public Nullable<int> PlotNoId { get; set; }
        public string PlotName { get; set; }
        public Nullable<int> RegId { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantAddress { get; set; }
        public Nullable<int> FYCode { get; set; }
        public Nullable<bool> IsYearClosed { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<int> OldReceiptId { get; set; }
        public bool CanEditReceipt { get; set; }
        public string TypeInfo { get; set; }
        public string TypeDesc { get; set; }
        public Nullable<int> PaymentReceiveTypeId { get; set; }
        public string PIMSReceiptStatus { get; set; }
        public string FinancialYear { get; set; }
        public List<ChallanReceiptIncomeDetailVM> ReceiptIncomeDetails { get; set; }
    }

    public class ChallanReceiptIncomeDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptIncomeId { get; set; }
        public Nullable<int> DepositHeadId { get; set; }
        public string DepositHead { get; set; }
        public Nullable<int> SubDepositHeadId { get; set; }
        public string DepositSubHead { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public string PrimaryAccount { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGSTPayableAmount { get; set; }
        public Nullable<decimal> SGSTPayableAmount { get; set; }
        public Nullable<decimal> IGSTPayableAmount { get; set; }
        public Nullable<int> ItemSlno { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<int> ReceiptSubheadId { get; set; }
        public string ReceiptSubhead { get; set; }
    }

    public class ApiReceiptMasterModel
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptMasterId { get; set; }
        public string ReceiptMaster { get; set; }
        public Nullable<int> AccountHeadRefId { get; set; }
        public Nullable<bool> IsIndustrial { get; set; }
        public Nullable<bool> IsInstitutional { get; set; }
        public Nullable<bool> IsCommercial { get; set; }
        public Nullable<bool> IsResidential { get; set; }
        public Nullable<bool> IsHousing { get; set; }
        public Nullable<bool> IsGroupHousing { get; set; }
        public Nullable<bool> IsGeneralAdmin { get; set; }
        public Nullable<bool> IsJal { get; set; }
        public Nullable<bool> IsSalaryAndBill { get; set; }
        public Nullable<bool> IsOther { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string Description { get; set; }
    }

    public class ApiReceiptHeadModel
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<int> ReceiptRefId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsGSTApplied { get; set; }
        public Nullable<int> LedgerId { get; set; }
    }

    public class DemandDraftViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ChallanId { get; set; }
        public string PaymentMode { get; set; }
        public string DemandDraftNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public string DDStatus { get; set; }
        public Nullable<bool> IsDDActive { get; set; }
        public string Reason { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<System.DateTime> UpdationDate { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public string Applicant { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public string ReceiptNo { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public Nullable<bool> IsReceiptActive { get; set; }
        public string BankCode { get; set; }
        public string ReceiptMode { get; set; }
        public Nullable<int> FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        
    }

    public class ReceiptIncomeViewModel
    {
        public int? Id { get; set; }
        public int? ReceiptIncomeId { get; set; }
        public string TransactionId { get; set; }
        public string SourceReferenceNo { get; set; }
        public Nullable<int> SourceTypeId { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string BankAccountNo { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
       
        public string Description { get; set; }
        public string ChallanId { get; set; }
        public string ExChallanId { get; set; }
        public Nullable<int> ChallanNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public string Depositor { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string SectorName { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string BlockName { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public string Allottee { get; set; }
        public string Applicant { get; set; }
        public string ApplicantAddress { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public Nullable<int> FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<bool> IsYearClosed { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<int> ExReceiptId { get; set; }
        public Nullable<int> EventId { get; set; }
        public Nullable<int> SchemeId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string SchemeName { get; set; }
        public bool CanEditReceipt { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<int> PaymentReceiveTypeId { get; set; }
        public string PaymentReceiveType { get; set; }
        public string SourceType { get; set; }
        public string Status { get; set; }
        public string HtmlContent { get; set; }
        public string Hyperlink { get; set; }

        public Nullable<int> ChallanTypeId { get; set; }
        public string ChallanType { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public string VendingZone { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }
        public string PropertyType { get; set; }
        public string FormNumber { get; set; }
        public string ControlNo { get; set; }
        public Nullable<System.DateTime> ChallanDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> DueDate { get; set; }

        public string ReceivedFrom { get; set; }
        public string ChequeIssueBank { get; set; }
        public string ChequeNo { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<decimal> ChequeAmount { get; set; }
        
        public string JalChallanId { get; set; }
        public string ConsumerNo { get; set; }
        public string Connection { get; set; }
        public string PipeSize { get; set; }
        public string BillPeriod { get; set; }
        public Nullable<System.DateTime> PaymentDueDate { get; set; }

        public string AmountInWords { get; set; }
        public Nullable<bool> IsReceiptEditable { get; set; }
        public Nullable<bool> IsReceiptExist { get; set; }
        public Nullable<bool> IsChallanExist { get; set; }

        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public string Message { get; set; }

        public List<ReceiptIncomeDetailVM> ReceiptTransactionList { get; set; }
    }

    public class ReceiptIncomeDetailVM
    {
        public int? Id { get; set; }
        public int? ReceiptIncomeId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public Nullable<decimal> CGSTAmount { get; set; }
        public Nullable<decimal> SGSTAmount { get; set; }
        public Nullable<decimal> IGSTAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> ReceiptTypeId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public string LedgerName { get; set; }
        public string ReceiptType { get; set; }
        public string ReceiptHead { get; set; }
        public string AccountHead { get; set; }
        public string PrimaryAccount { get; set; }
        public string Description { get; set; }

        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string ActionType { get; set; }
    }
}
