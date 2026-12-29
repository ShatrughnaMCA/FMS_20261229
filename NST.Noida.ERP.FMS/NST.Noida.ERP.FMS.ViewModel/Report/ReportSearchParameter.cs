using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ReportSearchParameter
    {
        public int Id { get; set; }
        public int ReportTypeId { get; set; }
        public int LedgerTypeId { get; set; }
        public int ReportDataTypeId { get; set; }
        public int PropertyTypeId { get; set; }
        public int? FinancialYearId { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public string FinancialYearCode { get; set; }
        public DateTime? LedgerDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? PartyId { get; set; }
        public string PartyName { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? BankID { get; set; }
        public int? BranchID { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public int? ReceiptHeadId { get; set; }
        public string ReceiptHeadName { get; set; }
        public int? LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string PropertyType { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string AllotteeName { get; set; }
        public string GSTNo { get; set; }

        public string Regid{ get; set; }

        public int AllotteePartyId { get; set; }
        public int VendorPartyId { get; set; }

        public int? AccountCategoryId { get; set; }
        public int? AccountHeadId { get; set; }
        public int? PrimaryAccountId { get; set; }
        public int? IntermediateAccountId { get; set; }
        public int? DivisionalAccountId { get; set; }

        public string AccountCategoryName { get; set; }
        public string AccountHeadName { get; set; }
        public string PrimaryAccountName { get; set; }
        public string IntermediateAccountName { get; set; }
        public string DivisionalAccountName { get; set; }
        public int? SectionId { get; set; }
        public string SectionName { get; set; }
        public string LedgerType { get; set; }

        public int? WorkCircleId { get; set; }
        public string WorkCircleName { get; set; }
        public int? WorkCodeId { get; set; }
        public string WorkCodeName { get; set; }

        public int ViewType { get; set; }
        public int VoucherCode { get; set; }
        public DateTime? VoucherDate { get; set; }

        public int? DivisionId { get; set; }
        public string Division { get; set; }

        public int? DeductionTypeId { get; set; }
        public string DeductionType { get; set; }
        public int? BudgetTypeId { get; set; }
        public string BudgetType { get; set; }

        public int? PaymentModeId { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string LockId { get; set; }
        public int? LockRefId { get; set; }
        public bool? IsDispatched { get; set; }

        public string OrderType { get; set; }
    }

    public class ParameterViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ReportTypeId { get; set; }
        public int? ReportType { get; set; }
        public Nullable<int> FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> PropertyTypeId { get; set; }
        public string PropertyType { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public int? PartyTypeId { get; set; }
        public string PartyType { get; set; }
        public int? PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public int? BankId { get; set; }
        public string BankName { get; set; }
        public int? BranchId { get; set; }
        public string BranchAddress { get; set; }
        public int? ReceiptTypeId { get; set; }
        public string ReceiptType { get; set; }
        public int? ReceiptHeadId { get; set; }
        public string ReceiptHead { get; set; }
        
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public Nullable<DateTime> EntryDate { get; set; }
        public Nullable<DateTime> VoucherDate { get; set; }

        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string GSTNo { get; set; }

        public int? LedgerId { get; set; }
        public string LedgerName { get; set; }
        public Nullable<int> AccountTypeId { get; set; }
        public string AccountType { get; set; }
        public int? AccountCategoryId { get; set; }
        public string AccountCategory { get; set; }
        public int? AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public int? PrimaryAccountId { get; set; }
        public string PrimaryAccount { get; set; }
        public int? IntermediateAccountId { get; set; }
        public string IntermediateAccount { get; set; }
        public int? DivisionalAccountId { get; set; }
        public string DivisionalAccount { get; set; }

        public int? SectionId { get; set; }
        public string SectionName { get; set; }
        public int? WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        
        public int VoucherCode { get; set; }
        public string VoucherNo { get; set; }
        public int? DeductionId { get; set; }
        public string Deduction { get; set; }
        public int? BudgetTypeId { get; set; }
        public string BudgetType { get; set; }

        public int? PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string LockId { get; set; }
        public int? LockRefId { get; set; }
        public bool? IsDispatched { get; set; }
        public int? ProjectTypeId { get; set; }
        public string ProjectType { get; set; }
        public int? OrderTypeId { get; set; }
        public string OrderType { get; set; }
        public int? TaxTypeId { get; set; }
        public string TaxType { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
    }

}
