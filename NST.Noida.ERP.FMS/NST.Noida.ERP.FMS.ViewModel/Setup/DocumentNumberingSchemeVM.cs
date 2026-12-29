
using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class DocumentNumberingSchemeVM
    {
        public DocumentNumberingSchemeVM()
        {
            this.ModuleList = new List<ConfigurationVM>();
            this.StyleList = new List<ConfigurationVM>();
            this.DocModeList = new List<ConfigurationVM>();
            this.FinancialYearList = new List<FinancialYearVM>();
        }

        public int Id { get; set; }
        public string ModuleName { get; set; }
        public int? FinancialYear { get; set; }
        public string FullModuleName
        {
            get { return DNSModuleNames.GetModuleNameCode(ModuleName); }
            set { DNSModuleNames.GetModuleNameCode(ModuleName); }
        }
        public string DocDesc { get; set; }
        public string DocType { get; set; }
        public System.DateTime DocStartDate { get; set; }
        public System.DateTime DocEndDate { get; set; }
        public string DocMode { get; set; }
        public string DocPrefix { get; set; }
        public string DocSuffix { get; set; }
        public int DocBodyLen { get; set; }
        public int DocTotalLen { get; set; }
        public bool DocNumFill { get; set; }
        public string DocCharFill { get; set; }
        public int DocStartNo { get; set; }
        public int DocEndNo { get; set; }
        public int DocCurrNo { get; set; }
        public int BranchId { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }

        public List<ConfigurationVM> ModuleList;
        public List<ConfigurationVM> StyleList;
        public List<ConfigurationVM> DocModeList;
        public List<FinancialYearVM> FinancialYearList { get; set; }

        public string DocumentNumber { get; set; }
        public int status { get; set; }
        public string FinancialYearCode { get; set; }
    }

    public class DocumentNomenclatureVM
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public string ModuleName { get; set; }
        public string Description { get; set; }
        public string ModuleType { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public int BodyLength { get; set; }
        public int TotalLength { get; set; }
        public bool IsNumeric { get; set; }
        public string CharacterFill { get; set; }
        public int StartingNo { get; set; }
        public int EndingNo { get; set; }
        public int CurrentNo { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }

    public class NomenclatureViewModel
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public string ModuleName { get; set; }
        public string Description { get; set; }
        public string ModuleType { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public int BodyLength { get; set; }
        public int TotalLength { get; set; }
        public bool IsNumeric { get; set; }
        public string CharacterFill { get; set; }
        public int StartingNo { get; set; }
        public int EndingNo { get; set; }
        public int CurrentNo { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public Nullable<DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string DocumentNo { get; set; }
        public string Message { get; set; }
    }

    public class DNSModuleNames
    {
        public static string GetModuleNameCode(string ModuleName)
        {
            var moduleNameCode = string.Empty;
            switch (ModuleName)
            {
                case DocumentModules.ReceiptIncomeCode:
                    moduleNameCode = DocumentModules.sReceiptIncome;
                    break;
                case DocumentModules.ExpenseVoucherCode:
                    moduleNameCode = DocumentModules.sExpenseVoucher;
                    break;
                case DocumentModules.JournalVoucherCode:
                    moduleNameCode = DocumentModules.sJournalVoucher;
                    break;
                case DocumentModules.PaymentCode:
                    moduleNameCode = DocumentModules.sPayment;
                    break;
                case DocumentModules.ReceiptDueCode:
                    moduleNameCode = DocumentModules.sReceiptDue;
                    break;
                case DocumentModules.ChequeIssueRTGSCode:
                    moduleNameCode = DocumentModules.sChequeIssueRTGS;
                    break;
                case DocumentModules.WorkCodeBudgetTransferCode:
                    moduleNameCode = DocumentModules.sWorkCodeBudgetTransfer;
                    break;
                case DocumentModules.PartyChequePayment:
                    moduleNameCode = DocumentModules.sPartyChequePayment;
                    break;
                case DocumentModules.CashPayment:
                    moduleNameCode = DocumentModules.sCashPayment;
                    break;
                case DocumentModules.CashVoucher:
                    moduleNameCode = DocumentModules.sCashVoucher;
                    break;
            }
            return moduleNameCode;
        }

        public static class DocumentModules
        {
            public const string sReceiptIncome = "Receipt Income";
            public const string ReceiptIncomeCode = "RI";

            public const string sExpenseVoucher = "Expense Voucher";
            public const string ExpenseVoucherCode = "ExV";

            public const string sJournalVoucher = "Journal Voucher";
            public const string JournalVoucherCode = "JV";

            public const string sPayment = "Payment";
            public const string PaymentCode = "Py";

            public const string sReceiptDue = "Receipt Due";
            public const string ReceiptDueCode = "RD";

            public const string sChequeIssueRTGS = "Cheque Issue RTGS";
            public const string ChequeIssueRTGSCode = "CIR";

            public const string sWorkCodeBudgetTransfer = "Work Code Budget Transfer";
            public const string WorkCodeBudgetTransferCode = "WCBT";

            public const string sPartyChequePayment = "Party Cheque Payment";
            public const string PartyChequePayment = "PartyCheque";

            public const string sCashPayment = "Cash Payment";
            public const string CashPayment = "CashPayment";

            public const string sCashVoucher = "Cash Voucher";
            public const string CashVoucher = "CV";
        }
    }

    public static class ERPDocument
    {
        public const string RECEIPT_INCOME = "RECEIPT_INCOME";
        public const string EXPENSE_VOUCHER = "EXPENSE_VOUCHER";
        public const string JOURNAL_VOUCHER = "JOURNAL_VOUCHER";
        public const string PAYMENT_VOUCHER = "PAYMENT_VOUCHER";
        public const string CASH_VOUCHER = "CASH_VOUCHER";
        public const string CASH_PAYMENT = "CASH_PAYMENT";
        public const string RTGS_CHEQUE = "RTGS_CHEQUE";
        public const string PARTY_CHEQUE = "PARTY_CHEQUE";
        public const string PROJECT_INVOICE = "PROJECT_INVOICE";
        public const string ORDER_INVOICE = "ORDER_INVOICE";
        public const string CONTRACT_BOND = "CONTRACT_BOND";
        public const string VOUCHER_INVOICE = "VOUCHER_INVOICE";
    }
}
