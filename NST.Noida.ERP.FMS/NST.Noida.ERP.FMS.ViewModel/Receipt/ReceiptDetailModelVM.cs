using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.ModelBinding;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ReceiptIncomeModel
    {
        public ReceiptIncomeModel()
        {
            this.ReceiptTransactionList = new List<ReceiptIncomeDetailModel>();
        }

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
        
        public List<ReceiptIncomeDetailModel> ReceiptTransactionList { get; set; }
    }

    public class ReceiptIncomeDetailModel
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptIncomeId { get; set; }
        public Nullable<int> DepositHeadId { get; set; }
        public Nullable<int> SubDepositHeadId { get; set; }
        public Nullable<int> LedgerId { get; set; }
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
        public Nullable<int> ReceiptSubheadId { get; set; }

        //public virtual ReceiptIncome ReceiptIncome { get; set; }
    }
    
    public class ReceiptDetailModelVM
    {
        public ReceiptDetailModelVM()
        {
            BankNameListVM = new List<BankNameListVM>();
            BankBranchNameListVM = new List<BankBranchNameListVM>();
        }

        public List<BankNameListVM> BankNameListVM { get; set; }
        public List<BankBranchNameListVM> BankBranchNameListVM { get; set; }
        public List<ConfigurationVM> PaymentSourceListVM { get; set; }
        public List<DepartmentMasterVM> DepartmentListVM { get; set; }
        public List<PartyNameListVM> DepositorListVM { get; set; }
        public List<SectorListVM> SectorListVM { get; set; }
        public List<BlockListVM> BlockListVM { get; set; }
    }

    public class ReceiptDetailAddModelVM
    {
        public ReceiptDetailAddModelVM()
        {
            HeadDetailVMs = new List<ReceiptIncomeDetailAddModelVM>();
        }

        public string BankId { get; set; }
        public string BankName { get; set; }
        public string BankCodeId { get; set; }
        public string SourceReferenceNo { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherDate { get; set; }
        public string DepositeDate { get; set; }
        public string PaymentReceivedViaTypeId { get; set; }
        public string Description { get; set; }
        public string ChallanNo { get; set; }
        public string ChallanAmount { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentId { get; set; }
        public string DepositorId { get; set; }
        public string DepositorName { get; set; }
        public string RecieptType { get; set; }
        public int LedgerId { get; set; }
        public int BankLedgerId { get; set; }
        public string PartyId { get; set; }
        public string ClearanceDate { get; set; }

        public string SourceTypeId { get; set; }

        public int ReceiptIncomeId { get; set; }
        public int OldReceiptId { get; set; }
        public bool CanEditReceipt { get; set; }

        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string RegistrationId { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string Address { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }

        public string TypeInfo { get; set; }
        public string TypeDesc { get; set; }
        public bool CheckTaxType { get; set; }
        public bool IsLMSData { get; set; }// new code
        public bool IsActive { get; set; }// new code
        public string RegId { get; set; }// new code

        public int? ScheduleID { get; set; }// new code
        public string ScheduleIDRange { get; set; }// new code
        public string ReceiptDueId { get; set; } // new code
        public List<ReceiptIncomeDetailAddModelVM> HeadDetailVMs { get; set; }

        public List<TaxDetailVM> LedgerHeadDetailVMs { get; set; }
        public Nullable<int> PaymentReceiveTypeId { get; set; }
    }
   
    public class TaxDetailVM
    {
       
        public decimal? TaxableAmount { get; set; }
        public int? SubheadId { get; set; }
        public string Subhead { get; set; }

    }

    public class ReceiptIncomeDetailAddModelVM
    {
        public int Id { get; set; }
        public int? ReceiptIncomeId { get; set; }
        public int? DepositHeadId { get; set; }
        public int? SubDepositHeadId { get; set; }
        public int? LedgerId { get; set; }
        public decimal? TaxableAmount { get; set; }
        public decimal? CGSTPayableAmount { get; set; }
        public decimal? SGSTPayableAmount { get; set; }
        public decimal? IGSTPayableAmount { get; set; }
        public int? ItemSlno { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedOn { get { return DateTime.Now; } }
        public int? CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }

        public string SubDepositHeadText { get; set; }
        public int? PrimaryHeadId { get; set; }
        public int? PimsReceiptHeadId { get; set; }
        public int? PimsReceiptSubHeadId { get; set; }
        public int? ReceiptHeadId { get; set; }
        public int? ReceiptSubHeadId { get; set; }
        public Nullable<bool> IsActive { get; set; }
    }

    public class APIReceiptDetailsVM
    {
        public Nullable<DateTime> ClearanceDate { get; set; }
        public Nullable<DateTime> DepositeDate { get; set; }
        public string BankTransactionNo { get; set; }
        public string SourceReferenceNo { get; set; }
        public string ChallanNo { get; set; }
        public string PaymentMode { get; set; }
        public string User { get; set; }
        public decimal? Amount { get; set; }
        public int? Status { get; set; }
        public string OF1 { get; set; }
        public string OF2 { get; set; }
        public string OF3 { get; set; }
        public string BankId { get; set; }
        public string challanId { get; set; }
    }

    public class ReceiptIncomeVM
    {
        public ReceiptIncomeVM()
        {
            HeadDetailVMs = new List<ReceiptIncomeDetailAddModelVM>();
        }


        public string BankId { get; set; }
        public string BankName { get; set; }
        public string BankCodeId { get; set; }
        public string SourceReferenceNo { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<DateTime> VoucherDate { get; set; }

        public Nullable<DateTime> DepositeDate { get; set; }
        public int PaymentReceivedViaTypeId { get; set; }
        public string Description { get; set; }

        public string ChallanNo { get; set; }
        public decimal? ChallanAmount { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentId { get; set; }
        public string DepositorId { get; set; }
        public string DepositorName { get; set; }
        public string RecieptType { get; set; }
        public int LedgerId { get; set; }
        public int BankLedgerId { get; set; }
        public string PartyId { get; set; }
        public Nullable<DateTime> ClearanceDate { get; set; }

        public string SourceTypeId { get; set; }

        public int ReceiptIncomeId { get; set; }
        public int OldReceiptId { get; set; }
        public bool CanEditReceipt { get; set; }

        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string RegistrationId { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string Address { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }

        public string TypeInfo { get; set; }
        public string TypeDesc { get; set; }
        public bool CheckTaxType { get; set; }
        public bool IsLMSData { get; set; }// new code
        public bool IsActive { get; set; }// new code
        public string RegId { get; set; }// new code

        public int? ScheduleID { get; set; }// new code
        public string ScheduleIDRange { get; set; }// new code
        public string ReceiptDueId { get; set; } // new code
        public List<ReceiptIncomeDetailAddModelVM> HeadDetailVMs { get; set; }
        public Nullable<int> ReturnType { get; set; }
        public string PaymentReceiveType { get; set; }
        public Nullable<int> PaymentReceiveTypeId { get; set; }
        public string UserId { get; set; }
        public int? PaymentStatus { get; set; }
        public int? StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public List<string> PaymentList { get; set; }
        public string OF1 { get; set; }
        public string OF2 { get; set; }
        public string OF3 { get; set; }
        public int? ModeType { get; set; }
    }

    public class ReceiptIncomeDetailCumulativeViewModelVM
    {
        //public int Id { get; set; }
        //public int? ReceiptIncomeId { get; set; }
        //public int? DepositHeadId { get; set; }
        public string DepositHead { get; set; }
        //public int? SubDepositHeadId { get; set; }
        public string SubDepositHead { get; set; }
        //public int? LedgerId { get; set; }
        //public decimal? TaxableAmount { get; set; }
        public decimal? CGSTPayableAmount { get; set; }
        public decimal? SGSTPayableAmount { get; set; }
        //public decimal? IGSTPayableAmount { get; set; }
        // public int? ItemSlno { get; set; }
        // public string Description { get; set; }

    }
    public class ReceiptViewDetailModelVM
    {
        public ReceiptViewDetailModelVM()
        {

        }
        public string ReceiptIncomeId { get; set; }
        public string BankId { get; set; }
        //public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public string BankCodeName { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherDate { get; set; }
        public string DepositeDate { get; set; }
        public string ClearanceDate { get; set; }
        public string PaymentReceivedViaTypeId { get; set; }
        public string PaymentReceivedViaType { get; set; }
        public string Description { get; set; }
        public string ChallanNo { get; set; }
        public string ChallanAmount { get; set; }
        public string DepartmentName { get; set; }
        public string SubDepartmentName { get; set; }
        public string DepartmentId { get; set; }
        public string DepositorName { get; set; }
        public string RecieptType { get; set; }
        public string SourceReferenceNo { get; set; }

        public string SourceTypeId { get; set; }

        public string SectorName { get; set; }
        public string BlockName { get; set; }
        public string PlotName { get; set; }
        public string RegId { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantAddress { get; set; }

        public string TypeInfo { get; set; }
        public string TypeDesc { get; set; }
        public string PaymentMode { get; set; }
        public string OldChallanId { get; set; }

        public Nullable<int> PaymentReceiveTypeId { get; set; }

        public string OldReceiptId { get; set; }
        public bool CanEditReceipt { get; set; }
        public bool IsLMSData { get; set; }
        public bool IsActive { get; set; }
        public int? ScheduleID { get; set; }// new code
        public bool? IsPimsChallan { get; set; }

        public string ScheduleIDRange { get; set; }// new code
        public List<ReceiptIncomeDetailViewModelVM> HeadDetailVMs { get; set; }
        public List<AccountTransactionVM> AccountTransactionVMs { get; set; }

        public List<ReceiptIncomeDetailCumulativeViewModelVM> HeadDetailCumulativeVMs { get; set; }  // new on 05 may 2019

    }

    public class ReceiptIncomeDetailViewModelVM
    {
        public int Id { get; set; }
        public int? ReceiptIncomeId { get; set; }
        public int? DepositHeadId { get; set; }
        public string DepositHead { get; set; }
        public int? SubDepositHeadId { get; set; }
        public string SubDepositHead { get; set; }
        public int? LedgerId { get; set; }
        public decimal? TaxableAmount { get; set; }
        public decimal? CGSTPayableAmount { get; set; }
        public decimal? SGSTPayableAmount { get; set; }
        public decimal? IGSTPayableAmount { get; set; }
        public int? ItemSlno { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public int? ReceiptHeadId { get; set; }
        public int? ReceiptSubheadId { get; set; }

        public int ReceiptDueId { get; set; } // new keshav
        public string VoucherNo { get; set; }// new keshav
        public DateTime VoucherDate { get; set; }// new keshav

    }

    public class AccountTransactionVM_R
    {
        public int Id { get; set; }
        public string VNo { get; set; }
        public decimal VDate { get; set; }
        public string CrCode { get; set; }
        public decimal CrRate { get; set; }
        public int GlCode { get; set; }
        public decimal DrAmt { get; set; }
        public decimal CrAmt { get; set; }
        public decimal LocalDrAmt { get; set; }
        public decimal LocalCrAmt { get; set; }
        public string Narration { get; set; }
        public string Remarks { get; set; }
        public string Source { get; set; }
        public int SNO { get; set; }
        public int CbCode { get; set; }
        public int CreatedById { get; set; }
        public int ReferenceId { get; set; }
        public int FYId { get; set; }
        public DateTime DueDate { get; set; }
        public int SlCode { get; set; }
        public int BranchId { get; set; }
        public string VMiti { get; set; }
        public string AgentCode { get; set; }
        public bool IsActive { get; set; }

        public string DepositHead { get; set; }
        public string SubDepositHead { get; set; }

    }

    public class ReceiptPropDetailModelVM
    {
        public ReceiptPropDetailModelVM()
        {
            HeadDetailVMs = new List<ReceiptIncomeDetailAddModelVM>();
        }

        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string RegistrationId { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string Address { get; set; }
        public string ChallanNo { get; set; }
        public string ChallanAmount { get; set; }
        public string VoucherDate { get; set; }
        public string DepositeDate { get; set; }
        public string ClearanceDate { get; set; }
        public string BankId { get; set; }
        public string BankCodeId { get; set; }
        public string DepartmentId { get; set; }
        public string SourceReferenceNo { get; set; }
        public int LedgerId { get; set; }
        public bool ChallanExists { get; set; }
        public string Link { get; set; }
        public bool FieldDisabled { get; set; }

        public string SectorT { get; set; }
        public string BlockT { get; set; }

        public string VoucherNo { get; set; }
        public string PaymentReceivedViaTypeId { get; set; }
        public string Description { get; set; }

        public string ChallanType { get; set; }
        public string OldChallanNo { get; set; }
        public string NewChallanNo { get; set; }

        public List<ReceiptIncomeDetailModelVM> PrimarySourcesSel { get; set; }
        public List<ReceiptIncomeDetailModelVM> SubHeadSourcesSel { get; set; }

        public List<ReceiptIncomeDetailAddModelVM> HeadDetailVMs { get; set; }
    }

    public partial class ReceiptIncomeUpdate
    {

        public ReceiptIncomeUpdate()
        {

        }

        public int ReceiptIncomeId { get; set; }
        public string SourceReferenceNo { get; set; }
        public int? SourceTypeId { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public int? BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public int? PaymentReceivedViaTypeId { get; set; }
        public string Description { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DepositorName { get; set; }
        public int? SectorId { get; set; }
        public string SectorName { get; set; }
        public int? BlockId { get; set; }
        public string BlockName { get; set; }
        public int? PlotNoId { get; set; }
        public string PlotName { get; set; }
        public int? RegId { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantAddress { get; set; }
        public int? FYCode { get; set; }
        public Nullable<bool> IsYearClosed { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public int? LedgerId { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public int? OldReceiptId { get; set; }
        public bool CanEditReceipt { get; set; }

        public bool IsLMSData { get; set; }
        public bool IsActive { get; set; }
        public int? ScheduleID { get; set; }// new code
        public string ScheduleIDRange { get; set; }// new code
    }

    public partial class ReceiptDueUpdate
    {

        public ReceiptDueUpdate()
        {

        }

        public int ReceiptDueId { get; set; }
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
        public Nullable<int> LedgerId { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<int> OldReceiptId { get; set; }
        public bool CanEditReceipt { get; set; }
        public string TypeInfo { get; set; }
        public string TypeDesc { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public bool IsLMSData { get; set; }
        public bool IsActive { get; set; }
        public int? ScheduleID { get; set; }// new code
        public string ScheduleIDRange { get; set; }// new code
    }

    public class LedgerCodeVM
    {
        public int CGSTReceivable { get; set; }
        public int SGSTReceivable { get; set; }
        public int TDS { get; set; }
        public int IGSTReceivable { get; set; }
        public int BankBalance { get; set; }
        public int CGSTPayable { get; set; }
        public int SGSTPayable { get; set; }
        public int IGSTPayable { get; set; }
    }

    public class ChallanTranVM
    {
        public int? Id { get; set; }
        public Nullable<int> Rid { get; set; }
        public Nullable<int> Challan_Master_Id { get; set; }
        public Nullable<int> Head_Id { get; set; }
        public Nullable<int> Subhead_Id { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<bool> Is_Active { get; set; }
        public Nullable<int> Created_By { get; set; }
        public Nullable<System.DateTime> Created_Date { get; set; }
        public Nullable<int> Modified_By { get; set; }
        public Nullable<System.DateTime> Modified_Date { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ReferenceId { get; set; }

        public string ReceiptHeadName { get; set; }
        public string ReceiptSubHeadName { get; set; }
    }
    public class ChallanModel
    {
        [Required(ErrorMessage = "Department Id is required")]
        public Nullable<int> Department_Id { get; set; }

        [Required(ErrorMessage = "Allottee Name is required")]
        [MaxLength(500, ErrorMessage = "Maximum 500 characters allowed")]
        public string Allottee { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [MaxLength(500, ErrorMessage = "Maximum 500 characters allowed")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Mobile no is required")]
        [MaxLength(10, ErrorMessage = "Mobile No shuould be of 10 digits")]
        [MinLength(10, ErrorMessage = "Mobile No shuould be of 10 digits")]
        public string Mobile_No { get; set; }

        [Required(ErrorMessage = "Bank Code is required")]
        public string BankCode { get; set; }

        [Required(ErrorMessage = "ChallanType is Required")]
        public Nullable<int> ChallanTypeId { get; set; }

        [Required(ErrorMessage = "Total Amount is Required")]
        public Nullable<decimal> TotalAmount { get; set; }

        [Required(ErrorMessage = "Payment Mode is Required")]
        public int? PaymentModeId { get; set; }

        [Required(ErrorMessage = "Application No is Required")]
        public string FormNumber { get; set; }
        public List<ChallanChargesModel> ChallanChargesVM { get; set; }
        public string Email { get; set; }

        public Nullable<int> Rid { get; set; }
        public string Plot_No { get; set; }
        public string PAN { get; set; }
        public string GST_No { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }
        public string User { get; set; }
        public string ControlNo { get; set; }
        public Nullable<int> CategoryTypeId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public Nullable<int> EventId { get; set; }
        public Nullable<int> SchemeId { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string UDF06 { get; set; }
        public string UDF07 { get; set; }
        public string UDF08 { get; set; }
        public string UDF09 { get; set; }
        public string UDF10 { get; set; }
    }
    public class ChallanChargesModel
    {
        public Nullable<int> Rid { get; set; }

        [Required(ErrorMessage = "Head Id is Required")]
        public Nullable<int> HeadId { get; set; }
        [Required(ErrorMessage = "Subhead Id is Required")]
        public Nullable<int> SubheadId { get; set; }
        [Required(ErrorMessage = "Amount is Required")]
        public Nullable<decimal> Amount { get; set; }
    }

    public class ApiChallanModel
    {
        [Required(ErrorMessage = "Department Id is required")]
        public Nullable<int> Department_Id { get; set; }

        [Required(ErrorMessage = "Allottee Name is required")]
        [MaxLength(500, ErrorMessage = "Maximum 500 characters allowed")]
        public string Allottee { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [MaxLength(500, ErrorMessage = "Maximum 500 characters allowed")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Mobile no is required")]
        [MaxLength(10, ErrorMessage = "Mobile No shuould be of 10 digits")]
        [MinLength(10, ErrorMessage = "Mobile No shuould be of 10 digits")]
        public string Mobile_No { get; set; }

        [Required(ErrorMessage = "Bank Code is required")]
        public string BankCode { get; set; }

        [Required(ErrorMessage = "ChallanType is Required")]
        public Nullable<int> ChallanTypeId { get; set; }

        [Required(ErrorMessage = "Total Amount is Required")]
        public Nullable<decimal> TotalAmount { get; set; }

        [Required(ErrorMessage = "Payment Mode is Required")]
        public int? PaymentModeId { get; set; }

        [Required(ErrorMessage = "Application No is Required")]
        public string FormNumber { get; set; }

        public string Email { get; set; }
        public Nullable<int> Rid { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public Nullable<int> CategoryTypeId { get; set; }
        public string Plot_No { get; set; }
        public string PAN { get; set; }
        public string GST_No { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }
        public string ControlNo { get; set; }
        public string Division { get; set; }
        public string VendingZone { get; set; }
        public Nullable<int> EventId { get; set; }
        public Nullable<int> SchemeId { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string UDF06 { get; set; }
        public string UDF07 { get; set; }
        public string UDF08 { get; set; }
        public string UDF09 { get; set; }
        public string UDF10 { get; set; }
        public string User { get; set; }
        public string Description { get; set; }
        public List<ApiChallanChargesModel> ChallanChargesVM { get; set; }
    }
    public class ApiChallanChargesModel
    {
        public Nullable<int> Rid { get; set; }

        [Required(ErrorMessage = "Head Id is Required")]
        public Nullable<int> HeadId { get; set; }
        [Required(ErrorMessage = "Subhead Id is Required")]
        public Nullable<int> SubheadId { get; set; }
        [Required(ErrorMessage = "Amount is Required")]
        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ReferenceId { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptSubhead { get; set; }
    }

    public class JalChallanModel
    {
        [Required(ErrorMessage = "Department Id is required")]
        public Nullable<int> Department_Id { get; set; }

        [Required(ErrorMessage = "Allottee Name is required")]
        [MaxLength(500, ErrorMessage = "Maximum 500 characters allowed")]
        public string Allottee { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [MaxLength(500, ErrorMessage = "Maximum 500 characters allowed")]
        public string Address { get; set; }

        //[Required(ErrorMessage = "Mobile no is required")]
        //[MaxLength(10, ErrorMessage = "Mobile No shuould be of 10 digits")]
        //[MinLength(10, ErrorMessage = "Mobile No shuould be of 10 digits")]
        public string Mobile_No { get; set; }

        [Required(ErrorMessage = "Bank Code is required")]
        public string BankCode { get; set; }

        [Required(ErrorMessage = "ChallanType is Required")]
        public Nullable<int> ChallanTypeId { get; set; }

        [Required(ErrorMessage = "Total Amount is Required")]
        public Nullable<decimal> TotalAmount { get; set; }

        [Required(ErrorMessage = "Payment Mode is Required")]
        public int? PaymentModeId { get; set; }

        [Required(ErrorMessage = "Application No is Required")]
        public string FormNumber { get; set; }
        public List<ChallanChargesModel> ChallanChargesVM { get; set; }
        public string Email { get; set; }

        public Nullable<int> Rid { get; set; }
        public string Plot_No { get; set; }
        public string PAN { get; set; }
        public string GST_No { get; set; }
        public string SectorName { get; set; }
        public string BlockName { get; set; }       
        public string User { get; set; }
        public Nullable<int> CategoryTypeId { get; set; }
        public string ConsumerNo { get; set; }
        public string ChallanId { get; set; }
        public string OldChallanId { get; set; }
        public string Status { get; set; }
        public string PropertyType { get; set; }
        public Nullable<int> ServiceRequestNo { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string BillPeriod { get; set; }
        public string ConnectionType { get; set; }
        public string CustomerType { get; set; }
    }

    public class JalApiModel
    {
        [Required]
        public string Erp_Receipt_Id { get; set; }
        [Required]
        public string Rid { get; set; }
        [Required]
        public string Consumer_No { get; set; }
        [Required]
        public float Paid_Amt { get; set; }
        [Required]
        public string Challan_NO { get; set; }
        [Required]
        public DateTime Clearance_Date { get; set; }
        [Required]
        public string Status { get; set; }
        [Required]
        public string Bank_Code { get; set; }
    }

    public class BankApiToken
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int? expires_in { get; set; }
    }

    public class ChallanMasterVM
    {
        public int? Id { get; set; }
        public Nullable<int> Rid { get; set; }
        public Nullable<int> Department_Id { get; set; }
        public string Challan_Id { get; set; }
        public Nullable<int> Sector_Id { get; set; }
        public Nullable<int> Block_Id { get; set; }
        public string Plot_No { get; set; }
        public string Allottee { get; set; }
        public string Address { get; set; }
        public string Mobile_No { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }
        public Nullable<System.DateTime> Generate_Date { get; set; }
        public Nullable<int> Bank_Id { get; set; }
        public Nullable<int> Branch_Id { get; set; }
        public string Account_Number { get; set; }
        public string PAN { get; set; }
        public string GST_No { get; set; }
        public Nullable<bool> Is_Verified { get; set; }
        public Nullable<bool> Is_Active { get; set; }
        public Nullable<int> Created_By { get; set; }
        public Nullable<System.DateTime> Created_Date { get; set; }
        public Nullable<int> Modified_By { get; set; }
        public Nullable<System.DateTime> Modified_Date { get; set; }
        public Nullable<int> ServiceRequestNo { get; set; }
        public Nullable<int> ChallanTypeId { get; set; }
        public string IFSCCode { get; set; }
        public string Sector_Name { get; set; }
        public string Block_Name { get; set; }
        public string Comment { get; set; }
        public string ReceivedFrom { get; set; }
        public string ReceivedFromOrg { get; set; }
        public string ChequeNumber { get; set; }
        public Nullable<System.DateTime> ChequeDate { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<int> CategoryTypeId { get; set; }
        public Nullable<int> EventId { get; set; }
        public Nullable<int> SchemeId { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public Nullable<int> DivisionId { get; set; }

        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BankBranchCode { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string CategoryName { get; set; }
        public string OldChallanId { get; set; }
        public int? PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public string BankAccountNumber { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string HtmlContent { get; set; }
        
        public string Prefix { get; set; }
        public string FixedAccountNumber { get; set; }
        public string VoucherNo { get; set; }
        public string ChallanType { get; set; }
        public string Remarks { get; set; }
        public string OnlineChallanText { get; set; }
        public string OfflineChallanText { get; set; }
        public string DepartmentName { get; set; }
        public string FormNumber { get; set; }
        public string CreatedUser { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> DueDate { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }

        public string ReceivedBank { get; set; }
        public string ReceivedOrg { get; set; }
        public string DisplayType { get; set; }
        public Nullable<decimal> DepositedAmount { get; set; }
        public Nullable<bool> Is_Edited { get; set; }
        public Nullable<int> ReturnType { get; set; }
        public string AppUser { get; set; }
        //public Nullable<DateTime> DueDate { get; set; }
        public string BillPeriod { get; set; }
        public string ConnectionType { get; set; }
        public string CustomerType { get; set; }
        public string ControlNo { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string UDF06 { get; set; }
        public string UDF07 { get; set; }
        public string UDF08 { get; set; }
        public string UDF09 { get; set; }
        public string UDF10 { get; set; }
        public List<ChallanTranVM> challanTransVM { get; set; }
    }

    public class ChallanVM
    {
        public string Challan_Id { get; set; }
        public string IFSCCode { get; set; }
        public string Sector_Name { get; set; }
        public string Block_Name { get; set; }
        public string Account_Number { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string Plot_No { get; set; }
        public string ChallanAmount { get; set; }
        public string ChallanDate { get; set; }
        public string Allotee { get; set; }
        public string Department { get; set; }
        public string RegistrationId { get; set; }
        public string OF1 { get; set; }
        public string OF2 { get; set; }
        public string OF3 { get; set; }
        public string StatusMessage { get; set; }
        public int? StatusCode { get; set; }

    }

    public class ChallanViewModel
    {
        public int Id { get; set; }
        //public int PropPayUID { get; set; }
        public Nullable<int> Rid { get; set; }
        public Nullable<int> Department_Id { get; set; }
        public Nullable<int> Dept_Id { get; set; }
        public Nullable<int> Branch_Id { get; set; }
        public Nullable<int> Bank_Id { get; set; }
        public Nullable<int> Sector_Id { get; set; }
        public Nullable<int> Block_Id { get; set; }
        public Nullable<int> Created_By { get; set; }
        public Nullable<int> Modified_By { get; set; }
        public Nullable<int> ServiceRequestNo { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<int> PropertyId { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }
        public Nullable<int> EmployeeCode { get; set; }
        public Nullable<int> ChallanTypeId { get; set; }
        public Nullable<int> TypeId { get; set; }
        public Nullable<int> RoleId { get; set; }
        public Nullable<int> UserId { get; set; }
        public Nullable<int> CategoryTypeId { get; set; }
        public Nullable<int> PaymentTypeId { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public Nullable<int> ReceiptId { get; set; }
        public Nullable<int> ApprovalStatusId { get; set; }
        public Nullable<int> ControlNo { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> VendingZoneId { get; set; }
        public Nullable<int> EventId { get; set; }
        public Nullable<int> SchemeId { get; set; }
        public Nullable<int> UserRefId { get; set; }

        //ChallanTran
        public Nullable<int> Challan_Master_Id { get; set; }
        public Nullable<int> Head_Id { get; set; }
        public Nullable<int> Subhead_Id { get; set; }
        public Nullable<decimal> Amount { get; set; }

        public string Challan_Id { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string Allottee { get; set; }
        public string Content { get; set; }
        public string DepartmentName { get; set; }
        public string Division { get; set; }
        public string Plot_No { get; set; }
        public string Address { get; set; }
        public string Mobile_No { get; set; }
        public string Email { get; set; }
        public string Account_Number { get; set; }
        public string PAN { get; set; }
        public string GST_No { get; set; }
        public string PropertyNo { get; set; }
        public string IFSCCode { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string FilterType { get; set; }
        public string ReferenceType { get; set; }
        public string ReferenceId { get; set; }
        public string ControlId { get; set; }
        public string ApplicantType { get; set; }
        public string NonEmployeeRefId { get; set; }
        public string CategoryName { get; set; }

        public string Sector { get; set; }
        public string Block { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptSubHead { get; set; }
        public string HtmlContent { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedBank { get; set; }
        public string ReceivedOrg { get; set; }
        public string ReceivedFromOrg { get; set; }
        public string ChequeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string ConsumerNumber { get; set; }
        public string BillStartDate { get; set; }
        public string BillEndDate { get; set; }

        public string DisplayType { get; set; }
        public string PaymentType { get; set; }
        public string PaymentMode { get; set; }
        public string TransactionKey { get; set; }
        public string TransactionId { get; set; }
        public string ReceiptNumber { get; set; }
        public string ProductInfo { get; set; }
        public string HtmlPayForm { get; set; }
        public string OldChallanId { get; set; }
        public string Prefix { get; set; }
        public string BankAccountNumber { get; set; }
        public string FixedAccountNumber { get; set; }
        public string DebitAccountNo { get; set; }
        public string CreditAccountNo { get; set; }
        public string VoucherNo { get; set; }
        public string ChallanType { get; set; }
        public string Remarks { get; set; }
        public string OnlineChallanText { get; set; }
        public string OfflineChallanText { get; set; }
        public string FormNumber { get; set; }
        public string ReceivedFrom { get; set; }
        public string VendingZone { get; set; }
        public string BankBranchCode { get; set; }
        public string AppUser { get; set; }
        public string BillPeriod { get; set; }
        public string ConnectionType { get; set; }
        public string ConsumerType { get; set; }
        public string CustomerType { get; set; }
        public string Comment { get; set; }
        public string Description { get; set; }
        public string JalChallanId { get; set; }
        public string PipeSize { get; set; }
        public string PropertyType { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public string UDF06 { get; set; }
        public string UDF07 { get; set; }
        public string UDF08 { get; set; }
        public string UDF09 { get; set; }
        public string UDF10 { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> DueDate { get; set; }
        public string Message { get; set; }
        public string TotalAmountInWords { get; set; }

        public Nullable<bool> Is_Verified { get; set; }
        public Nullable<bool> Is_Active { get; set; }
        public Nullable<bool> IsOnlinePaid { get; set; }
        public Nullable<bool> IsOfflinePaid { get; set; }
        public Nullable<bool> IsPropertyFunctional { get; set; }
        public Nullable<bool> IsLeaseDeadDone { get; set; }
        public Nullable<bool> IsMortgaged { get; set; }
        public Nullable<bool> IsOneTimeLeasePaid { get; set; }
        public Nullable<bool> IsTotalPremiumPaid { get; set; }
        public Nullable<bool> IsInstallmentPaid { get; set; }
        public Nullable<bool> IsLeaserentPaid { get; set; }
        public Nullable<bool> IsRentDuesPaid { get; set; }
        public Nullable<bool> IsDuesExist { get; set; }
        public Nullable<bool> IsPartialChallan { get; set; }
        public Nullable<bool> IsHistoricalData { get; set; }
        public Nullable<bool> IsJalDuesPaid { get; set; }
        public Nullable<bool> IsAllotteeGST { get; set; }
        public Nullable<bool> IsGSTNo { get; set; }
        public Nullable<bool> IsGST_Applied { get; set; }
        public Nullable<bool> IsClientExist { get; set; }
        public Nullable<bool> Is_Edited { get; set; }
        public Nullable<bool> IsRegistered { get; set; }
        public Nullable<bool> IsRegistrationId { get; set; }

        public Nullable<DateTime> Generate_Date { get; set; }
        public Nullable<DateTime> Created_Date { get; set; }
        public Nullable<DateTime> Modified_Date { get; set; }
        public Nullable<DateTime> LeaseRentDueDate { get; set; }
        public Nullable<DateTime> InstallmentDueDate { get; set; }
        public Nullable<DateTime> DuesUptoDate { get; set; }
        public Nullable<DateTime> ChequeDate { get; set; }
        public Nullable<DateTime> PayDueDate { get; set; }
        
        public Nullable<DateTime> AllotmentDate { get; set; }
        public Nullable<DateTime> PossessionDate { get; set; }
        public Nullable<DateTime> LeaseDeedDate { get; set; }
        public Nullable<DateTime> FunctionalDate { get; set; }
        public Nullable<DateTime> PaymentDueDate { get; set; }

        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<decimal> ChequeAmount { get; set; }
        public Nullable<decimal> LeaseRentAmount { get; set; }
        public Nullable<decimal> LeaseRentInterest { get; set; }
        public Nullable<decimal> LeaseRentPenalInterest { get; set; }
        public Nullable<decimal> LeaseRentDuesAmount { get; set; }
        public Nullable<decimal> InstallmentAmount { get; set; }
        public Nullable<decimal> InstallmentNormalInterest { get; set; }
        public Nullable<decimal> InstallmentPenalInterest { get; set; }
        public Nullable<decimal> InstallmentDuesAmount { get; set; }
        public Nullable<decimal> DepositedAmount { get; set; }
        public Nullable<decimal> PartialAmount { get; set; }
        public Nullable<decimal> RentalAmount { get; set; }
        public Nullable<decimal> PenaltyAmount { get; set; }
        public Nullable<decimal> PenalInterestAmount { get; set; }
        public Nullable<decimal> WaterCharges { get; set; }
        public Nullable<decimal> ArrearCharges { get; set; }
        public Nullable<decimal> ArrearInterest { get; set; }
        public Nullable<decimal> CessTax { get; set; }
        public Nullable<decimal> CGSTAmount { get; set; }
        public Nullable<decimal> SGSTAmount { get; set; }
        public Nullable<decimal> IGSTAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }

        public Nullable<decimal> LrCGSTAmount { get; set; }
        public Nullable<decimal> LrSGSTAmount { get; set; }
        public Nullable<decimal> PrCGSTAmount { get; set; }
        public Nullable<decimal> PrSGSTAmount { get; set; }

        public string ReceiptStatus { get; set; }

        public OnlineTransactionViewModel OnlineTransaction { get; set; }
        public List<ChallanTranVM> ChallantransList { get; set; }
        public List<ChallanTransViewModel> TransactionHeadList { get; set; }
    }
    public class ChallanTransViewModel
    {
        public int? Id { get; set; }
        public Nullable<int> RId { get; set; }
        public Nullable<int> ChallanMasterId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ReferenceId { get; set; }
        public string Remarks { get; set; }
        public string ActionType { get; set; }

        public string ReceiptHead { get; set; }
        public string ReceiptSubHead { get; set; }

        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class ReceiptChallanViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ChallanTypeId { get; set; }
        public Nullable<int> ChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> SectorId { get; set; }
        public Nullable<int> BlockId { get; set; }
        public Nullable<int> CategoryTypeId { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }
        public Nullable<int> PaymentTypeId { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public Nullable<int> ReceiptId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ApprovalStatusId { get; set; }
       
        public Nullable<int> VendingZoneId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public Nullable<int> EventId { get; set; }
        public Nullable<int> SchemeId { get; set; }

        public string ChallanId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string IFSCCode { get; set; }
        public string AccountNo { get; set; }
        public string Applicant { get; set; }
        public string Allottee { get; set; }
        public string Depositor { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string PropertyNo { get; set; }
        public string ControlNo { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string VendingZone { get; set; }
        public string CategoryType { get; set; }
        public string PropertyType { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string FilterType { get; set; }
        public string DisplayType { get; set; }
        public string ReferenceId { get; set; }
        public string Content { get; set; }
        public string HtmlContent { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedFrom { get; set; }
        public string ReceivedBank { get; set; }
        public string ReceivedOrg { get; set; }
        public string ChequeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string ConsumerNumber { get; set; }
        public string ConsumerType { get; set; }
        public string ConnectionType { get; set; }
        public string BillPeriod { get; set; }
        public string PipeSize { get; set; }
        public string ReceiptStatus { get; set; }
        public string PaymentMode { get; set; }
        public string TransactionKey { get; set; }
        public string TransactionId { get; set; }
        public string Prefix { get; set; }
        public string BankAccountNumber { get; set; }
        public string FixedAccountNumber { get; set; }
        public string VirtualAccountNo { get; set; }
        public string DebitAccountNo { get; set; }
        public string CreditAccountNo { get; set; }
        public string ChallanType { get; set; }
        public string Remarks { get; set; }
        public string FinancialYearCode { get; set; }
        public string EventName { get; set; }
        public string SchemeName { get; set; }
        public string AmountInWords { get; set; }

        public string OldChallanId { get; set; }
        public string JalChallanId { get; set; }
        public string ReceiptRefId { get; set; }
        public string VoucherNo { get; set; }
        public string BankReferenceNo { get; set; }
        public string ReceiptHead { get; set; }
        public string Description { get; set; }
        public string EmployeeCode { get; set; }
        public string FormNumber { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }

        public Nullable<bool> IsVerified { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsOnlinePaid { get; set; }
        public Nullable<bool> IsOfflinePaid { get; set; }
        public Nullable<bool> IsEdited { get; set; }
        public Nullable<bool> IsReceiptEditable { get; set; }
        public Nullable<bool> IsRegistered { get; set; }
        public Nullable<bool> IsEmployeeChallan { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> ChallanDate { get; set; }
        public Nullable<DateTime> ReceiptDate { get; set; }
        public Nullable<DateTime> VoucherDate { get; set; }
        public Nullable<DateTime> DepositDate { get; set; }
        public Nullable<DateTime> ClearanceDate { get; set; }
        public Nullable<DateTime> ChequeDate { get; set; }
        public Nullable<DateTime> BillStartDate { get; set; }
        public Nullable<DateTime> BillEndDate { get; set; }
        public Nullable<DateTime> BillDueDate { get; set; }
        public Nullable<DateTime> PaymentDueDate { get; set; }

        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<decimal> DepositedAmount { get; set; }
        public Nullable<decimal> WaterCharges { get; set; }
        public Nullable<decimal> ArrearCharges { get; set; }
        public Nullable<decimal> ArrearInterest { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }

        public OnlineTransactionViewModel OnlineTransaction { get; set; }
        public List<ReceiptChallanTransactionVM> ReceiptTransactionList { get; set; }
    }
    public class ReceiptChallanTransactionVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ReceiptRefId { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> ChallanMasterId { get; set; }
        public Nullable<int> ChallanId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> SGSTAmount { get; set; }
        public Nullable<decimal> CGSTAmount { get; set; }
        public Nullable<decimal> IGSTAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }      
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ReferenceId { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptSubHead { get; set; }
        public string AccountHead { get; set; }
        public string LedgerName { get; set; }
        public string ActionType { get; set; }
        public string Remarks { get; set; }
    }

    public class ReceiptHeadViewModel
    {
        public int Id { get; set; }
        public int ReceiptId { get; set; }
        public Nullable<int> ReceiptTypeId { get; set; }
        public Nullable<int> ReceiptRefId { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public string ReceiptType { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptCode { get; set; }
        public string ReceiptSubHead { get; set; }
        public Nullable<int> AccountHeadRefId { get; set; }
        public Nullable<int> AccountTypeId { get; set; }
        public Nullable<int> AccountRefId { get; set; }
        public Nullable<int> OtherRefId { get; set; }
        public Nullable<int> LedgerId { get; set; }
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
        public Nullable<bool> IsGSTApplied { get; set; }
        public string Description { get; set; }
        public Nullable<int> OrderId { get; set; }
        public string RDF01 { get; set; }
        public string RDF02 { get; set; }
        public string RDF03 { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public string LedgerName { get; set; }
        public string Message { get; set; }
    }

    public class PropertyAllotmentViewModel
    {
        public int RegistrationId { get; set; }
        public int PropertyId { get; set; }
        public Nullable<System.DateTime> AllotmentDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public int SectorId { get; set; }
        public string SectorName { get; set; }
        public int BlockId { get; set; }
        public string BlockName { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public string Gender { get; set; }
        public string AllotteeName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string AllotteeAddress { get; set; }
        public Nullable<System.DateTime> LeaseDeedDate { get; set; }
        public Nullable<System.DateTime> PossessionDate { get; set; }
        public Nullable<System.DateTime> FunctionalDate { get; set; }
    }

    public class ReceiptChallanVM
    {
        public int Id { get; set; }
        public Nullable<int> ChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public Nullable<int> BankId { get; set; }

        public string ChallanId { get; set; }
        public string Applicant { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string ConsumerNo { get; set; }
        public string BankName { get; set; }
        public string BankRefNo { get; set; }
        public string ReceiptRefNo { get; set; }

        public Nullable<DateTime> ChallanDate { get; set; }
        public Nullable<DateTime> DepositDate { get; set; }
        public Nullable<DateTime> ClearanceDate { get; set; }
       
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptSubHead { get; set; }
    }

    public class ChallanTransactionDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> Rid { get; set; }
        public Nullable<int> Challan_Master_Id { get; set; }
        public Nullable<int> Head_Id { get; set; }
        public Nullable<int> Subhead_Id { get; set; }
        public Nullable<decimal> Head_Amount { get; set; }
        public Nullable<decimal> CGST_Amount { get; set; }
        public Nullable<decimal> SGST_Amount { get; set; }
        public Nullable<decimal> IGST_Amount { get; set; }
        public Nullable<decimal> Head_Total { get; set; }
        public Nullable<bool> Is_Active { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ReferenceId { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> Created_By { get; set; }
        public Nullable<System.DateTime> Created_Date { get; set; }
        public Nullable<int> Modified_By { get; set; }
        public Nullable<System.DateTime> Modified_Date { get; set; }
    }

    public class ReceiptHeadMasterVM
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptId { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptCode { get; set; }
        public Nullable<int> ReceiptRefId { get; set; }
        public Nullable<int> ReceiptTypeId { get; set; }
        public Nullable<int> AccountTypeId { get; set; }
        public Nullable<int> AccountRefId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> OtherRefId { get; set; }
        public Nullable<bool> IsIndustrial { get; set; }
        public Nullable<bool> IsInstitutional { get; set; }
        public Nullable<bool> IsCommercial { get; set; }
        public Nullable<bool> IsResidential { get; set; }
        public Nullable<bool> IsHousing { get; set; }
        public Nullable<bool> IsGroupHousing { get; set; }
        public Nullable<bool> IsBuildingCell { get; set; }
        public Nullable<bool> IsGeneralAdmin { get; set; }
        public Nullable<bool> IsJal { get; set; }
        public Nullable<bool> IsSalaryAndBill { get; set; }
        public Nullable<bool> IsOther { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsGSTApplied { get; set; }
        public string Description { get; set; }
        public Nullable<int> OrderId { get; set; }
        public string RDF01 { get; set; }
        public string RDF02 { get; set; }
        public string RDF03 { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ReceiptType { get; set; }
        public string LedgerName { get; set; }
    }

    public class ReceiptGSTEnablementVM
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptRefId { get; set; }
        public Nullable<bool> InIndustrial { get; set; }
        public Nullable<bool> InInstitutional { get; set; }
        public Nullable<bool> InCommercial { get; set; }
        public Nullable<bool> InResidential { get; set; }
        public Nullable<bool> InHousing { get; set; }
        public Nullable<bool> InGroupHousing { get; set; }
        public Nullable<bool> InBuildingCell { get; set; }
        public Nullable<bool> InGeneralAdmin { get; set; }
        public Nullable<bool> InJal { get; set; }
        public Nullable<bool> InSalaryAndBill { get; set; }
        public Nullable<bool> InOther { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> MinTurnOver { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public string ReceiptHead { get; set; }
    }
}

public class ReceiptIncomeVVM
{
    public int ReceiptIncomeId { get; set; }
    public Nullable<int> SourceTypeId { get; set; }
    public Nullable<int> BankId { get; set; }
    public Nullable<int> PaymentReceivedViaTypeId { get; set; }
    public Nullable<int> DepartmentId { get; set; }
    public Nullable<int> SectorId { get; set; }
    public Nullable<int> BlockId { get; set; }
    public Nullable<int> PlotNoId { get; set; }
    public Nullable<int> RegId { get; set; }
    public Nullable<int> FYCode { get; set; }
    public Nullable<int> CreatedBy { get; set; }
    public Nullable<int> ModifiedBy { get; set; }
    public Nullable<int> LedgerId { get; set; }
    public Nullable<int> OldReceiptId { get; set; }
    public Nullable<int> PaymentReceivedTypeId { get; set; }
    public string SourceReferenceNo { get; set; }
    public string VoucherNo { get; set; }
    public string Description { get; set; }
    public string ChallanNo { get; set; }
    public string DepartmentName { get; set; }
    public string DepositorName { get; set; }
    public string BankCode { get; set; }
    public string BankName { get; set; }
    public string SectorName { get; set; }
    public string BlockName { get; set; }
    public string PlotName { get; set; }
    public string GSTNo { get; set; }
    public string ApplicantName { get; set; }
    public string ApplicantAddress { get; set; }
    public string TypeInfo { get; set; }
    public string TypeDesc { get; set; }
    public string OldChallanId { get; set; }
    public string PaymentReceivedType { get; set; }
    public string PIMSReceiptStatus { get; set; }
    public string FinancialYear { get; set; }

    public bool CanEditReceipt { get; set; }
    public Nullable<bool> IsYearClosed { get; set; }

    public Nullable<decimal> ChallanAmount { get; set; }

    public Nullable<System.DateTime> DepositeDate { get; set; }
    public Nullable<System.DateTime> ClearanceDate { get; set; }
    public Nullable<System.DateTime> VoucherDate { get; set; }
    public Nullable<System.DateTime> CreatedOn { get; set; }
    public Nullable<System.DateTime> ModifiedOn { get; set; }
}

public class BillDetailsVM
{
    public string CHALLAN_NO { get; set; }
    public string CONSUMER_NO { get; set; }
    public string NAME { get; set; }
    public string SECTOR { get; set; }
    public string BLK_NO { get; set; }
    public string FLAT_PLOT_NO { get; set; }
    public DateTime? BILL_FROM_DATE { get; set; }
    public DateTime? BILL_UPTO_DATE { get; set; }
    public DateTime? BILL_DATE { get; set; }
    public DateTime? BILL_DUE_DATE { get; set; }
    public decimal? BILL_AMOUNT { get; set; }
    public string Trans_For { get; set; }
    public string paymentMode { get; set; }
    public DateTime? realisation_date { get; set; }
    public string bank_transaction_no { get; set; }
    public DateTime? Date { get; set; }
    public string User { get; set; }
}
public class PropertyDuesVM
{
    public Nullable<int> rid { get; set; }
    public Nullable<decimal> InstallmentAmount { get; set; }
    public Nullable<decimal> DepositAmount { get; set; }
    public Nullable<DateTime> InstallmentDueDate { get; set; }
    public Nullable<DateTime> NextDate { get; set; }
    public Nullable<DateTime> PreviousDate { get; set; }
    public Nullable<decimal> DuesTill { get; set; }
    public Nullable<decimal> DuesNextWithInterest { get; set; }
    public Nullable<decimal> PenalAmount { get; set; }
    public Nullable<int> NewDateDiff { get; set; }
    public Nullable<decimal> TotalPanelAmount { get; set; }
    public Nullable<decimal> TotalPrincipalAmount { get; set; }
    public string DepositDate { get; set; }
    public Nullable<DateTime> CI { get; set; }
}

public class LeaseRentDuesVM
{
    public Nullable<decimal> InstallmentAmount { get; set; }
    public Nullable<decimal> DepositAmount { get; set; }
    public Nullable<System.DateTime> InstallmentDueDate { get; set; }
    public Nullable<System.DateTime> NextDate { get; set; }
    public Nullable<System.DateTime> PreviousDate { get; set; }
    public Nullable<decimal> DuesTill { get; set; }
    public Nullable<System.DateTime> CI { get; set; }
    public Nullable<decimal> DuesNextWithInterest { get; set; }
    public Nullable<decimal> PenalAmount { get; set; }
    public Nullable<int> NewDateDiff { get; set; }
    public Nullable<decimal> TotalPanelAmount { get; set; }
    public Nullable<decimal> TotalPrincipalAmount { get; set; }
    public string DepositDate { get; set; }
    public Nullable<int> rid { get; set; }
}

public class OnlineTransactionViewModel
{
    public string TransactionStatus { get; set; }
    public string Status { get; set; }
    public string Error { get; set; }
    public string ErrorMessage { get; set; }
    public string TransactionId { get; set; }
    public string TransactionKey { get; set; }
    public string Mode { get; set; }
    public string MihPayId { get; set; }
    public string ProductInfo { get; set; }
    public string EntryDate { get; set; }
    public string PaymentSource { get; set; }
    public string PGType { get; set; }
    public string BankRefNo { get; set; }
    public string BankCode { get; set; }
    public string NameOnCard { get; set; }
    public string CardNo { get; set; }
    public string CardHash { get; set; }
    public string IssuingBank { get; set; }
    public string CardType { get; set; }
    public string UDF1 { get; set; }
    public string UDF2 { get; set; }
    public string UDF3 { get; set; }
    public string UDF4 { get; set; }
    public string ChallanId { get; set; }
}

