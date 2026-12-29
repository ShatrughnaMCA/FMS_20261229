using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ConfigurationVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public int ConfigurationId { get; set; }
        public string ConfigType { get; set; }
        public string ConfigText { get; set; }
        public string ConfigValue { get; set; }
        public string ConfigCode { get; set; }
        public Nullable<int> ConfigRefId { get; set; }
        public string ConfigRefType { get; set; }
        public Nullable<int> ValueTypeId { get; set; }
        public string ValueType { get; set; }
        public Nullable<int> FilterTypeId { get; set; }
        public string FilterType { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }

    public class ConfigurationViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public Nullable<int> ConfigurationId { get; set; }
        public Nullable<int> Range { get; set; }
        public Nullable<int> RefId { get; set; }
        
        public string ConfigType { get; set; }
        public string ConfigValue { get; set; }
        public string ConfigCode { get; set; }
        public string ConfigText { get; set; }
        public Nullable<int> ConfigRefId { get; set; }
        public string ConfigRefType { get; set; }
        public Nullable<int> ValueTypeId { get; set; }
        public string ValueType { get; set; }
        public Nullable<int> FilterTypeId { get; set; }
        public string FilterType { get; set; }
        public string Category { get; set; }

        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }

    public class ApiResponseVM
    {
        public int? StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public string VoucherNumber { get; set; }
        public string OF3 { get; set; }
        public string OF2 { get; set; }
        public string OF1 { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string BankId { get; set; }
        public string ChallanContent { get; set; }
        public string BankTransactionNo { get; set; }
    }

    public class ApiPaymentResponseVM
    {
        public int? StatusCode { get; set; }
        public string Message { get; set; }
        public string VoucherNo { get; set; }
        public string LockId { get; set; }
        public string PaymentMode { get; set; }
        public string BankCode { get; set; }
        public string OF1 { get; set; }
        public string OF2 { get; set; }
    }

    public class ReturnStatusCode
    {
        public int? StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public string VoucherNumber { get; set; }
        public string OF3 { get; set; }
        public string OF2 { get; set; }
        public string OF1 { get; set; }
        public string ChallanNo { get; set; }
        public string BankTransactionNo { get; set; }
    }
    public class StatusViewModel
    {
        public int? StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public string OF3 { get; set; }
        public string OF2 { get; set; }
        public string OF1 { get; set; }
        public string ChallanNo { get; set; }
        public string ChallanContent { get; set; }
    }
}
