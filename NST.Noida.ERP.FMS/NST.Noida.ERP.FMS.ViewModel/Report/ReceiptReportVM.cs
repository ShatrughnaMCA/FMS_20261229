using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ReceiptReportVM
    {
        public string ReceiptId { get; set; }
        public string DepositorName { get; set; }

        public int? BankId { get; set; }
        public string BankName { get; set; }
        public int BranchId { get; set; }
        public string BankCode { get; set; }
        public string BranchName { get; set; }
        public string AccountNumber { get; set; }
        public string ChallanId { get; set; }
        public DateTime? DepositDate { get; set; }
        public decimal? AmountPaid { get; set; }
        public int ReceiptHeadId { get; set; }
        public string RecieptHeadName { get; set; }
        public int ReceiptSubHeadId { get; set; }
        public string ReceiptSubHead { get; set; }

        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? RIDNo { get; set; }
        public string AllotteeName { get; set; }
        public Nullable<int> PropRegId { get; set; }
        public string PropertyNumber { get; set; } // combination of sector / block - plotNo
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PLotNo { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime PFromDate { get; set; }
        public DateTime PToDate { get; set; }
        public string ConsNo { get; set; }

        public string GSTNo { get; set; }
        public DateTime? ChallanDate { get; set; }
        public string CompanyCode { get; set; }
        public string Narration { get; set; }

        public string GSTHeadName { get; set; }
        public string GSTHeadId { get; set; }
        public string PartyName { get; set; }
    }

    public class SummaryReportVM
    {
        public int? Id { get; set; }
        public int? HeadId { get; set; }
        public int? ReportTypeId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DivisionId { get; set; }
        public int? BankId { get; set; }
        public int? ReceiptSubHeadId { get; set; }
        public string HeadName { get; set; }
        public decimal? CreditAmount { get; set; }
        public decimal? DebitAmount { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    //public class USPReceiptDetailReportVM
    //{
    //    public int Id { get; set; }
    //    public string ReceiptId { get; set; }
    //    public string ChallanId { get; set; }
    //    public Nullable<System.DateTime> ChallanDate { get; set; }
    //    public int DepartmentId { get; set; }
    //    public string Department { get; set; }
    //    public int DivisionId { get; set; }
    //    public string Division { get; set; }
    //    public Nullable<decimal> ChallanAmount { get; set; }
    //    public Nullable<int> ReceiptGroupHeadId { get; set; }
    //    public string RecieptGroupHead { get; set; }
    //    public Nullable<int> ReceiptHeadId { get; set; }
    //    public string ReceiptHead { get; set; }
    //    public Nullable<decimal> HeadAmount { get; set; }
    //    public int CGST { get; set; }
    //    public int SGST { get; set; }
    //    public int IGST { get; set; }
    //    public Nullable<System.DateTime> EntryDate { get; set; }
    //    public Nullable<System.DateTime> DepositDate { get; set; }
    //    public Nullable<System.DateTime> ClearanceDate { get; set; }
    //    public string Depositor { get; set; }
    //    public string Allottee { get; set; }
    //    public string AllotteeAddress { get; set; }
    //    public string Sector { get; set; }
    //    public string Block { get; set; }
    //    public string PlotNo { get; set; }
    //    public string PropertyNo { get; set; }
    //    public Nullable<int> RID { get; set; }
    //    public string BankCode { get; set; }
    //    public Nullable<int> BankId { get; set; }
    //    public string BankName { get; set; }
    //    public int BranchId { get; set; }
    //    public string BranchName { get; set; }
    //    public string AccountNo { get; set; }
    //    public string PaymentMode { get; set; }
    //    public string PaymentRefNo { get; set; }
    //    public string GSTNo { get; set; }
    //}

    public class USPReceiptDetailReportVM
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public string ReceiptId { get; set; }
        public string SourceRefNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string Applicant { get; set; }
        public string GSTNo { get; set; }
        public string Depositor { get; set; }
        public Nullable<int> ReceiptGroupHeadId { get; set; }
        public string RecieptGroupHead { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public int BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public string Description { get; set; }
    }

    public class USPReceiptSummaryReportVM
    {
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public Nullable<decimal> Amount { get; set; }
    }

    public class ReceiptChallanReportVM
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptIncomeId { get; set; }
        public Nullable<int> ChallanTypeId { get; set; }
        public Nullable<int> ChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> SectorId { get; set; }
        public Nullable<int> BlockId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<int> CategoryTypeId { get; set; }
        public Nullable<int> PaymentTypeId { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public Nullable<int> ApprovalStatusId { get; set; }

        public string ChallanId { get; set; }
        public string Applicant { get; set; }
        public string Depositor { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string PropertyNo { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string IFSCCode { get; set; }
        public string AccountNo { get; set; }
        public string PaymentMode { get; set; }
        public string TransactionKey { get; set; }
        public string TransactionId { get; set; }
        public string Prefix { get; set; }
        public string BankAccountNo { get; set; }
        public string FixedAccountNo { get; set; }
        
        public string Content { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string FilterType { get; set; }
        public string ReferenceId { get; set; }
       
        public string HtmlContent { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedBank { get; set; }
        public string ReceivedOrg { get; set; }
        public string ChequeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string ConsumerNo { get; set; }
        public string ConsumerType { get; set; }
        public string ConnectionType { get; set; }
        public string BillPeriod { get; set; }
        public string ReceiptStatus { get; set; }
       
        public string ChallanType { get; set; }
        public string Remarks { get; set; }
        public string FinancialYearCode { get; set; }
        public string OldChallanId { get; set; }
        public string JalChallanId { get; set; }
        public string ReceiptRefId { get; set; }
        public string ReceiptHead { get; set; }
        public string Description { get; set; }

        public Nullable<bool> IsVerified { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsOnlinePaid { get; set; }
        public Nullable<bool> IsOfflinePaid { get; set; }
        public Nullable<bool> IsEdited { get; set; }
        public Nullable<bool> IsRegistered { get; set; }
        public Nullable<bool> IsEmployeeChallan { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> ChallanDate { get; set; }
        public Nullable<DateTime> ReceiptDate { get; set; }
        public Nullable<DateTime> DepositDate { get; set; }
        public Nullable<DateTime> ClearanceDate { get; set; }
        public Nullable<DateTime> ChequeDate { get; set; }
        public Nullable<DateTime> BillStartDate { get; set; }
        public Nullable<DateTime> BillEndDate { get; set; }
        public Nullable<DateTime> BillDueDate { get; set; }

        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<decimal> DepositAmount { get; set; }
        public Nullable<decimal> WaterCharges { get; set; }
        public Nullable<decimal> ArrearCharges { get; set; }
        public Nullable<decimal> ArrearInterest { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
    }
    public class ReceiptChallanTransReportVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ReceiptIncomeId { get; set; }
        public Nullable<int> ChallanMasterId { get; set; }
        public Nullable<int> ChallanId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ReferenceId { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptSubHead { get; set; }
        public string LedgerName { get; set; }
        public string ActionType { get; set; }
        public string Remarks { get; set; }
        public string ReceiptRefId { get; set; }
    }

    public class USPReceiptAmountReportVM
    {
        public Nullable<int> SNo { get; set; }
        public int ReceiptId { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public string ChallanId { get; set; }
        public Nullable<decimal> ReceiptAmount { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public string Applicant { get; set; }
        public string PropertyNo { get; set; }
        public string GSTNo { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public int BranchId { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountNo { get; set; }
        public string BankReferenceNo { get; set; }
        public string ReceiptMode { get; set; }
    }

    public class USPBankChallanStatementReportVM
    {
        public Nullable<int> SNo { get; set; }
        public string ReceiptId { get; set; }
        public string ChallanId { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public string PropertyNo { get; set; }
        public string DepositorName { get; set; }
        public string AllotteeName { get; set; }
        public string GSTNo { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public int BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string BankReferenceNo { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public string ReceiptMode { get; set; }
        public string PaymentMode { get; set; }
    }

    public partial class USP_DCReceiptReportVM
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public string ReceiptId { get; set; }
        public string SourceRefNo { get; set; }
        public string Department { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string PropertyNo { get; set; }
        public string Applicant { get; set; }
        public string Depositor { get; set; }
        public string GSTNo { get; set; }
        public string RecieptGroupHead { get; set; }
        public Nullable<int> ReceiptGroupHeadId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        public Nullable<decimal> HeadAmount { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public int BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public string ReceiptMode { get; set; }
    }
}
