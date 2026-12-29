using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Common
{
    public static class FMSConstant
    {
        public const int USER_MANAGEMENT_APPLICATION_ID = 105;
        public const int PIMS_APPLICATION_ID = 101;
        public const int GENERAL_ADMIN_APPLICATION_ID = 106;
        public const int PMS_APPLICATION_ID = 107;
        public const int FMS_APPLICATION_ID = 108;
        public const int PAYROLL_APPLICATION_ID = 109;

        public const string NOIDA_GST_NO = "09AAALN0120A1ZV";
        public const string ADMIN_EXPENSE_BUDGET = "ADMINISTRATIVE EXPENSES";
        public const string ADMIN_EXPENSE_BUDGET_CODE = "100000000100";
        public const int ADMIN_EXPENSE_BUDGET_ID = 5404; 
        public const int ADMIN_REFUND_ACCOUNT_ID = 5303; //5303-MISCELLANEOUS REFUND

        public const string SESSION_USER_INFO = "UserSessionInfo";
        public const string DD_MMM_YYYY = "dd-MMM-yyyy";
        public const string DD_MM_YYYY = "dd-MM-yyyy";

        public const int NA_SECTOR_ID = 211;
        public const int NA_BLOCK_ID = 14;

        public const int PARTY_TYPE_CONTRACTOR = 27;
        public const int PARTY_TYPE_EMPLOYEE = 28;
        public const int PARTY_TYPE_ALLOTTEE = 32;
        public const int PARTY_TYPE_VENDOR = 71;

        public const string CHALLAN_RTGS_NEFT_IMPS = "RTGS/NEFT/IMPS";
        public const string CHALLAN_RTGS_NEFT = "RTGS/NEFT";
        public const string CHALLAN_DD_CASH_FT = "DD/Cash/Fund Transfer";
        public const string CHALLAN_ONLINE = "Online";

        public const string CHALLAN_BANK_COPY = "Bank Copy";
        //public const string CHALLAN_AUTHORITY_COPY = "Authority Copy";
        public const string CHALLAN_ALLOTTEE_COPY = "Allottee Copy";
        public const string CHALLAN_EMPLOYEE_COPY = "Employee Copy";
        public const string CHALLAN_ADMIN_COPY = "Admin Copy";
        public const string CHALLAN_FINANCE_COPY = "Finance Copy";

        public const string RECEIPT_INVOICE_PREFIX = "RI";
        public const string RECEIPT_DUES_PREFIX = "RD";
        public const string EXPENSE_VOUCHER_PREFIX = "EX";
        public const string PAYMENT_VOUCHER_PREFIX = "PY";
        public const string JOURNAL_VOUCHER_PREFIX = "JV";
        public const string REVERSAL_VOUCHER_PREFIX = "RV";
        public const string CASH_VOUCHER_PREFIX = "CSV";
        public const string VOUCHER_INVOICE_PREFIX = "INV";
        public const string PROJECT_INVOICE_PREFIX = "CBV";
        public const string ORDER_INVOICE_PREFIX = "WSV";
        public const string RTGS_CHEQUE_PREFIX = "CIR";
        public const string PARTY_CHEQUE_PREFIX = "PCP";
        public const string CASH_PAYMENT_PREFIX = "CP";

        public const string NAMING_RECEIPT_INCOME = "RECEIPT_INCOME";
        public const string NAMING_EXPENSE_VOUCHER = "EXPENSE_VOUCHER";
        public const string NAMING_JOURNAL_VOUCHER = "JOURNAL_VOUCHER";
        public const string NAMING_PAYMENT_VOUCHER = "PAYMENT_VOUCHER";
        public const string NAMING_CASH_VOUCHER = "CASH_VOUCHER";
        public const string NAMING_CASH_PAYMENT = "CASH_PAYMENT";
        public const string NAMING_RTGS_CHEQUE = "RTGS_CHEQUE";
        public const string NAMING_PARTY_CHEQUE = "PARTY_CHEQUE";
        public const string NAMING_PROJECT_INVOICE = "PROJECT_INVOICE";
        public const string NAMING_ORDER_INVOICE = "ORDER_INVOICE";
        public const string NAMING_CONTRACT_BOND = "CONTRACT_BOND";
        public const string NAMING_VOUCHER_INVOICE = "VOUCHER_INVOICE";
        public const string NAMING_REVERSAL_PAYMENT = "REVERSAL_PAYMENT";

        public const string CLOSURE_STATUS_WAITING = "1";
        public const string CLOSURE_STATUS_INITIATED = "2";
        public const string CLOSURE_STATUS_CLOSED = "3";

        //public const int STATUS_ACTIVE = 1;
        //public const int STATUS_INACTIVE = 0;

        public const string STATUS_ACTIVE = "Active";
        public const string STATUS_INACTIVE = "InActive";
        public const string STATUS_NOT_FOUND = "NotFound";
        public const string STATUS_DUPLICATE = "Duplicate";
        public const string STATUS_MISMATCH = "Mismatch";
        public const string STATUS_INVALID = "Invalid";
        public const string STATUS_PENDING = "Pending";
        public const string STATUS_CANCEL = "Cancel";
        public const string STATUS_CLEAR = "Clear";

        public static int VOUCHER_TYPE_GENERAL = 1;
        public static int VOUCHER_TYPE_SALARY = 2;
        public static int VOUCHER_TYPE_LAND = 3;
        public static int VOUCHER_TYPE_LOAN = 4;
        public static int VOUCHER_TYPE_BANKING = 5;

        public const int ACCOUNT_CATEGORY_ASSETS = 1;
        public const int ACCOUNT_CATEGORY_LIABILITY = 2;
        public const int ACCOUNT_CATEGORY_RETAINED = 3;
        public const int ACCOUNT_CATEGORY_REVENUE = 4;
        public const int ACCOUNT_CATEGORY_EXPENSE = 5;

        public static int ACCOUNT_TYPE_CATEGORY = 1;
        public static int ACCOUNT_TYPE_HEAD = 2;
        public static int ACCOUNT_TYPE_PRIMARY = 3;
        public static int ACCOUNT_TYPE_INTERMEDIATE = 4;
        public static int ACCOUNT_TYPE_DIVISIONAL = 5;

        public const string ACCOUNT_DEBIT = "Debit";
        public const string ACCOUNT_CREDIT = "Credit";
        public const string ACCOUNT_DR_CR = "Debit/Credit";
        public const string ACCOUNT_ACTIVE = "Active";
        public const string ACCOUNT_INACTIVE = "Inactive";

        public const string MODE_OF_PAYMENT = "ModeOfPayment";
        public const string PAYMENT_MODE = "PAYMENT_MODE";

        public const string PAYMENT_MODE_BANK = "Bank";
        public const string PAYMENT_MODE_CASH = "Cash";
        public const string PAYMENT_MODE_RTGS = "RTGS";
        public const string PAYMENT_MODE_NEFT = "NEFT";
        public const string PAYMENT_MODE_IMPS = "IMPS";
        public const string PAYMENT_MODE_CHEQUE = "Cheque";
        public const string PAYMENT_MODE_DD = "Demand Draft";
        public const string PAYMENT_MODE_ONLINE = "Online";
        public const string PAYMENT_MODE_FT = "Fund Transfer";
        public const string PAYMENT_MODE_NONE = "Note payables";
        
        public const string RECEIPT_MODE_CASH = "Cash";
        public const string RECEIPT_MODE_RTGS = "RTGS";
        public const string RECEIPT_MODE_NEFT = "NEFT";
        public const string RECEIPT_MODE_IMPS = "IMPS";
        public const string RECEIPT_MODE_ONLINE = "Online";
        public const string RECEIPT_MODE_CHEQUE = "Cheque";
        public const string RECEIPT_MODE_DD = "Demand Draft";
        public const string RECEIPT_MODE_FT = "Fund Transfer";
        public const string RECEIPT_MODE_CRNIF = "CRNIF"; //Cash,RTGS,NEFT,IMPS,Fund Transfer

        public const int RTGS_PAYMENT_ID = 31;
        public const int NEFT_PAYMENT_ID = 130;
        public const int IMPS_PAYMENT_ID = 131;
        public const int FUND_TRANSFER_PAYMENT_ID = 132;
        public const int ONLINE_PAYMENT_ID = 104;
        public const int CHEQUE_PAYMENT_ID = 29;
        public const int DD_PAYMENT_ID = 72;
        public const int CASH_PAYMENT_ID = 68;
        public const int BANK_PAYMENT_ID = 69;
        public const int NONE_PAYMENT_ID = 30;

        public const int BANK_PAYMENT_PENDING = 1001;
        public const int BANK_PAYMENT_CLEAR = 1002;
        public const int BANK_PAYMENT_CANCEL = 1003;
        
        public const string CGST = "CGST";
        public const string SGST = "SGST";
        public const string IGST = "IGST";
        public const string TDS = "TDS";

        public const int REPORT_TYPE_NORMAL = 1;
        public const int REPORT_TYPE_GROUP = 2;
        public const int REPORT_TYPE_ALL = 3;
        public const int REPORT_TYPE_DETAIL = 4;
        public const int REPORT_TYPE_SUMMARY = 5;
        public const int REPORT_TYPE_DIVISIONAL = 6;
        public const int REPORT_TYPE_DEPARTMENTAL = 7;
        public const int REPORT_BY_RECEIPT_HEAD = 8;
        public const int REPORT_BY_RECEIPT_BANK = 9;
        public const int REPORT_BY_BUDGET_TYPE = 10;

        public const int RESPONSE_NONE = 0;
        public const int RESPONSE_APPROVED = 1;
        public const int RESPONSE_SUCCESS = 1;
        public const int RESPONSE_FAILURE = 2;
        public const int RESPONSE_EXIST = 3;
        public const int RESPONSE_NOT_EXIST = 4;
        public const int RESPONSE_SAVED = 5;
        public const int RESPONSE_UPDATED = 6;
        public const int RESPONSE_REMOVED = 7;
        public const int RESPONSE_FAILED = 8;
        public const int RESPONSE_NOT_PAID = 9;
        public const int RESPONSE_PAID = 10;
        public const int RESPONSE_LOCKED = 11;
        public const int RESPONSE_REJECTED = 14;
        public const int RESPONSE_RESEND = 15;
        public const int RESPONSE_FORWARDED = 16;
        public const int RESPONSE_VALIDATED = 17;
        public const int RESPONSE_INITIATED = 18;
        public const int RESPONSE_NOT_AVAILABLE = 19;
        public const int RESPONSE_OTHER = 20;
        public const int RESPONSE_CANCELLED = 21;
        public const int RESPONSE_MISMATCH = 22;
        public const int RESPONSE_VERIFIED = 23;
        public const int RESPONSE_RESCHEDULED = 24;
        public const int RESPONSE_COMPLETED = 25;
        public const int RESPONSE_PENDING = 26;
        public const int RESPONSE_DUPLICATE = 27;
        public const int RESPONSE_EXCEPTION = 28;

        public const int APPROVER_REJECTED = 0;
        public const int APPROVER_APPROVED = 1;
        public const int APPROVER_WAITING = 2;

        public const string PMS_PROJECT = "P";
        public const string PMS_NON_PROJECT = "NP";

        public const string ENTRY_TYPE_N = "N";
        public const string ENTRY_TYPE_R = "R";
        public const string ENTRY_TYPE_A = "A";
        public const string ENTRY_TYPE_E = "E";

        public const string CONFIG_BUDGET_SOURCE = "BUDGET_SOURCE";
        public const string CONFIG_PAYMENT_MODE = "PAYMENT_MODE";
        public const string CONFIG_VOUCHER_TYPE = "VOUCHER_TYPE";
        public const string CONFIG_SANCTION_OFFICER = "SANCTION_OFFICER";
        public const string CONFIG_ORDER_TYPE = "ORDER_TYPE";
        public const string CONFIG_PAYMENT_STATUS = "PAYMENT_STATUS";
        public const string CONFIG_GENDER = "GENDER";
        public const string CONFIG_PARTY_TYPE = "PARTY_TYPE";
        public const string CONFIG_PARTY_ENTITY_TYPE = "ENTITY_TYPE";
        public const string CONFIG_CHALLAN_TYPE = "CHALLAN_TYPE";
        public const string CONFIG_REFUND_TYPE = "REFUND_TYPE";

        public const string REGISTERED = "Registered";
        public const string NOT_REGISTERED = "UnRegistered";
        public const string COMPANY = "Company";
        
        public const string ALLOTMENT_AVAILABLE = "Available";
        public const string ALLOTMENT_IN_PROCESS = "In Process";
        public const string ALLOTMENT_NOT_ALLOTTED = "Not Allotted";
        public const string ALLOTMENT_ALLOTTED = "Allotted";
        public const string ALLOTMENT_REJECTED = "Rejected";
        public const string ALLOTMENT_SURRENDER = "Surrendered";
        public const string ALLOTMENT_CANCELLED = "Cancelled";

        public const int ALLOTMENT_AVAILABLE_ID = 0;
        public const int ALLOTMENT_IN_PROCESS_ID = 1;
        public const int ALLOTMENT_NOT_ALLOTTED_ID = 0;
        public const int ALLOTMENT_ALLOTTED_ID = 2;
        public const int ALLOTMENT_REJECTED_ID = 3;
        public const int ALLOTMENT_SURRENDER_ID = 4;
        public const int ALLOTMENT_CANCELLED_ID = 5;

        public const int POSSESSION_TAKEN_ID = 1;
        public const int POSSESSION_NOT_TAKEN_ID = 2;

        public const string POSSESSION_TAKEN = "Allotted/Possession taken";
        public const string POSSESSION_NOT_TAKEN = "Allotted/Possession not taken";


        //APP-SETTING

        public static string INVOICE_DOCUMENT_PATH = Convert.ToString(ConfigurationManager.AppSettings["INVOICE_DOCUMENT_PATH"]);

        public static int ADMIN_ROLE_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AdminRoleId"]);// 2224;
        public static int SFAO_ROLE_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SFAORoleId"]);//  2229;
        public static int CFAO_ROLE_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CFAORoleId"]);//  2230;
        public static int FC_ROLE_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["FMSFC"]);//  2231;

        public static int ERP_ADMIN_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["AdminUserId"]);
        public static int SFAO_ADMIN_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SFAOUserId"]);
        public static int CFAO_ADMIN_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["CFAOUserId"]);
        public static int FC_ADMIN_ID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["FCUserId"]);

        public static int APPROVER_LEVEL_1 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["APPROVER_LEVEL_1"]);
        public static int APPROVER_LEVEL_2 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["APPROVER_LEVEL_2"]);
        public static int APPROVER_LEVEL_3 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["APPROVER_LEVEL_3"]);
        public static int APPROVER_LEVEL_4 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["APPROVER_LEVEL_4"]);
        public static int APPROVER_LEVEL_5 = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["APPROVER_LEVEL_5"]);
    }
}
