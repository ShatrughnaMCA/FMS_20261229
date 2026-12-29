
using System;
using System.Configuration;

namespace NST.Noida.ERP.FMS.Common.Constants
{
    public static class Constants
    {
       
        //public static int IGST = Convert.ToInt32(ConfigurationManager.AppSettings["IGSTInput"]);
        //public static int SGST = Convert.ToInt32(ConfigurationManager.AppSettings["SGSTInput"]);
        //public static int CGST = Convert.ToInt32(ConfigurationManager.AppSettings["CGSTInput"]);
        //public static int IGST_Output = Convert.ToInt32(ConfigurationManager.AppSettings["IGSTOutput"]);
        //public static int SGST_Output = Convert.ToInt32(ConfigurationManager.AppSettings["SGSTOutput"]);
        //public static int CGST_Output = Convert.ToInt32(ConfigurationManager.AppSettings["CGSTOutput"]);
        //public static int TDS = Convert.ToInt32(ConfigurationManager.AppSettings["TDS"]);
        //public static int UNPAIDEXPENSE = Convert.ToInt32(ConfigurationManager.AppSettings["UNPAIDEXPENSE"]);
        //public static int SecurityDeposit = Convert.ToInt32(ConfigurationManager.AppSettings["SecurityDepositInput"]);
        //public static int MiscellaneousDeposit = Convert.ToInt32(ConfigurationManager.AppSettings["MiscellaneousDepositInput"]);
        //public static int LabourCess = Convert.ToInt32(ConfigurationManager.AppSettings["LabourCessInput"]);
        //public static int OtherDeductionOrDepositAmount = Convert.ToInt32(ConfigurationManager.AppSettings["OtherDeductionOrDepositAmountInput"]);
        public static string InvoiceDocumentPathPMS = Convert.ToString(ConfigurationManager.AppSettings["InvoiceDocumentPathPMS"]);
       
        public static int RentAccountCategory = Convert.ToInt32(ConfigurationManager.AppSettings["RentAccountCategory"]);
        public static int RentAccountHead = Convert.ToInt32(ConfigurationManager.AppSettings["RentAccountHead"]);
        public static int RentPrimaryAccount = Convert.ToInt32(ConfigurationManager.AppSettings["RentPrimaryAccount"]);
        
        public static int PaneltyAccountCategory = Convert.ToInt32(ConfigurationManager.AppSettings["PaneltyAccountCategory"]);
        public static int PaneltyAccountHead = Convert.ToInt32(ConfigurationManager.AppSettings["PaneltyAccountHead"]);
        public static int PaneltyPrimaryAccount = Convert.ToInt32(ConfigurationManager.AppSettings["PaneltyPrimaryAccount"]);
        
        public static int PIAccountCategory = Convert.ToInt32(ConfigurationManager.AppSettings["PIAccountCategory"]);
        public static int PIAccountHead = Convert.ToInt32(ConfigurationManager.AppSettings["PIAccountHead"]);
        public static int PIPrimaryAccount = Convert.ToInt32(ConfigurationManager.AppSettings["PIPrimaryAccount"]);
        
        public static int AccuredRentAccountCategory = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredRentAccountCategory"]);
        public static int AccuredRentAccountHead = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredRentAccountHead"]);
        public static int AccuredRentPrimaryAccount = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredRentPrimaryAccount"]);
        
        public static int AccuredPaneltyAccountCategory = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredPaneltyAccountCategory"]);
        public static int AccuredPaneltyAccountHead = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredPaneltyAccountHead"]);
        public static int AccuredPaneltyPrimaryAccount = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredPaneltyPrimaryAccount"]);
        
        public static int AccuredPIAccountCategory = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredPIAccountCategory"]);
        public static int AccuredPIAccountHead = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredPIAccountHead"]);
        public static int AccuredPIPrimaryAccount = Convert.ToInt32(ConfigurationManager.AppSettings["AccuredPIPrimaryAccount"]);

        public static int ChallanGetDataStartDate = Convert.ToInt32(ConfigurationManager.AppSettings["ChallanGetDataStartDate"]);
        
    }

    public static class NoidaAuthority
    {
        public const string NoidaAuthorityGSTNo = "09AAALN0120A1ZV";
        public const string BankCopy = "Bank Copy";
        public const string AuthorityCopy = "Authority Copy";
        public const string AllotteeCopy = "Allottee Copy";
        public const string EmployeeCopy = "Employee Copy";
        public const string NoidaAdmin = "Admin Copy";
        public const string NoidaFinance = "Finance Copy";
    }
    
    public static class ReturnType
    {
        public const int None = 0;
        public const int Approved = 1;
        public const int Success = 1;
        public const int Failure = 2;
        public const int Exist = 3;
        public const int NotExist = 4;
        public const int Saved = 5;
        public const int Updated = 6;
        public const int Removed = 7;
        public const int Failed = 8;
        public const int NotPaid = 9;
        public const int Paid = 10;
        public const int Locked = 11;
        public const int Rejected = 14;
        public const int Resend = 15;
        public const int Forwarded = 16;
        public const int Validated = 17;
        public const int Initiated = 18;
        public const int NotAvailable = 19;
        public const int Other = 20;
        public const int Cancelled = 21;
        public const int Mismatch = 22;
        public const int Verified = 23;
        public const int Rescheduled = 24;
        public const int Completed = 25;
        public const int Pending = 26;
        public const int Duplicate = 27;
        public const int Exception = 28;
    }
    
    public static class TaxesType
    {
        public const string CGST = "CGST";
        public const string SGST = "SGST";
        public const string IGST = "IGST";
        public const string TDS = "TDS";

        public static int IGST_Output = Convert.ToInt32(ConfigurationManager.AppSettings["IGSTOutput"]);
        public static int SGST_Output = Convert.ToInt32(ConfigurationManager.AppSettings["SGSTOutput"]);
        public static int CGST_Output = Convert.ToInt32(ConfigurationManager.AppSettings["CGSTOutput"]);

        public static int IGSTCode = Convert.ToInt32(ConfigurationManager.AppSettings["IGSTInput"]);
        public static int SGSTCode = Convert.ToInt32(ConfigurationManager.AppSettings["SGSTInput"]);
        public static int CGSTCode = Convert.ToInt32(ConfigurationManager.AppSettings["CGSTInput"]);
    }

    public static class ExpenceType
    {
        public static int TDS = Convert.ToInt32(ConfigurationManager.AppSettings["TDS"]);
        public static int UNPAIDEXPENSE = Convert.ToInt32(ConfigurationManager.AppSettings["UNPAIDEXPENSE"]);
        public static int SecurityDeposit = Convert.ToInt32(ConfigurationManager.AppSettings["SecurityDepositInput"]);
        public static int MiscellaneousDeposit = Convert.ToInt32(ConfigurationManager.AppSettings["MiscellaneousDepositInput"]);
        public static int LabourCess = Convert.ToInt32(ConfigurationManager.AppSettings["LabourCessInput"]);
        public static int OtherDeductionOrDepositAmount = Convert.ToInt32(ConfigurationManager.AppSettings["OtherDeductionOrDepositAmountInput"]);
    }

    public static class VoucherInitialName
    {
        public const string ExpenseVoucher = "EV";
        public const string JournalVoucher = "JV";
        public const string PaymentVoucher = "PV";
        public const string ReceiptDues = "RD";
        public const string ReceiptInvoice = "RI";
    }

    public static class StatusType
    {
        public const int active = 1;
        public const int inactive = 0;
    }

    public static class AccountCategory
    {
        public const int Assets = 1;
        public const int LiabilitiesandProvisions = 2;
        public const int RetainedEarnings = 3;
        public const int Revenue = 4;
        public const int Expenses = 5;

    }
    public static class EntryTypes
    {
        public const string New = "N";
        public const string Reverse = "R";
        public const string Adjustment = "A";
        public const string Edit = "E";
    }

    public static class PartyTypeIds
    {
        public const int Contractor = 27;
        public const int Employee = 28;
        public const int Allottee = 32;
        public const int Vendor = 71;
    }


    public static class ModeOfPayment
    {
        public const string Cheque = "Cheque";
        public const string Notepayables = "Note payables";
        public const string RTGS = "RTGS";
        public const int nRTGS = 31;
        public const string Bank = "Bank";
        public const string Cash = "Cash";
        public const string DD = "Demand Draft";

    }

    public static class PaymentModeChallan
    {
        public const string RTGS = "RTGS/NEFT/IMPS";
        public const string RTGS_NEFT = "RTGS/NEFT";
        public const string DD_Cash = "DD/Cash/Fund Transfer";
        public const string Online = "Online";
        public const string ICICI_DD = "Isure Pay";
        public const string Indus_DD = "INDUS FIRST COLLECT - Challan";
    }
    public static class PartyLegerMapIds
    {
        public const int accountCategoryId = 2;
        public const int accountHeadId = 0;
        public const int primaryAccountId = 0;
        public const int intermediateId = 0;
    }

    public static class BankType
    {
        public const string Debit = "Debit";
        public const string Credit = "Credit";
        public const string Both = "Debit/Credit";

        public const string Active = "Active";
        public const string InActive = "InActive";
    }

    public static class ReceiptPaymentType
    {
        public const string Cash = "Cash";
        public const string RTGS = "RTGS";
        public const string DD = "Demand Draft";
        public const string NEFT = "NEFT";
        public const string IMPS = "IMPS";
        public const string FundTransfer = "Fund Transfer";
        public const string Cheque = "Cheque";
        public const string CRNIF = "CRNIF"; //Cash,RTGS,NEFT,IMPS,Fund Transfer
    }

    public static class BankPaymentStatus
    {
        public const int PENDING = 1001;
        public const int CLEAR = 1002;
        public const int CANCEL = 1003;
        public const string PendingStatus = "Pending";
        public const string CancelStatus = "Cancel";
        public const string ClearStatus = "Clear";
    }
    public static class ErrorStatus
    {
        public const string Active = "Active";
        public const string InActive = "InActive";
    }

    public static class ResponseStatus
    {
        public const string Active = "Active";
        public const string InActive = "InActive";
        public const string NotFound = "NotFound";
        public const string Duplicate = "Duplicate";
        public const string Mismatch = "Mismatch";
        public const string Invalid = "Invalid";
    }

    public static class PaymentStatus
    {
        public const int APPROVED = 1;
        public const int WAITING_FOR_APPROVAL = 2;
        public const int CANCELLED = 3;
        public const int REJECTED = 4;
        public const int PAID = 5;
    }
    public static class ERPApplication
    {
        public const int APPLICATION_USER_MANAGEMENT = 105;
        public const int PROPERTY_INFORMATION_MANAGEMENT_SYSTEM = 101;
        public const int GENERAL_ADMINISTRATION = 106;
        public const int PROJECT_MANAGEMENT_SYSTEM = 107;
        public const int FINANCIAL_MANAGEMENT_SYSTEM = 108;
        public const int PAYROLL = 109;

    }
    public static class RegistationType
    {
        public const string Registered = "Registered";
        public const string UnRegistered = "UnRegistered";
        public const string Company = "Company";
    }

    public static class FMSROLEID
    {
        public static int Admin = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AdminRoleId"]);// 2224;
        public static int DEO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["DEORoleId"]);// 2225;
        public static int USER = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UserRoleId"]);// 2226;
        public static int ACCOUNTANT = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ACCOUNTANTRoleId"]);// 2227;
        public static int AO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AORoleId"]);//  2228;
        public static int SFO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SFORoleId"]);//  2229;
        public static int CEFO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CEFORoleId"]);//  2230;
        public static int FC = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["FMSFC"]);//  2231;
    }

    public static class FMSUSERID
    {
        public static int Admin = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AdminUserId"]);
        public static int DEO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["DEOUserId"]);
        public static int USER = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UsersUserId"]);
        public static int ACCOUNTANT = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AccountantUserId"]);
        public static int AO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AOUserId"]);
        public static int SFO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SFOUserId"]);
        public static int CEFO = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CEFOUserId"]);
        public static int FC = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["FCUserId"]);
        public static int ApproverL1 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AccountantUserId"]);
        public static int ApproverL2 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AOUserId"]);
        public static int ApproverL3 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SFOUserId"]);
        public static int ApproverL4 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CEFOUserId"]);
        public static int ApproverL5 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["FCUserId"]);
    }
        
}
