using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentModeVM
    {
        public int Id { get; set; }
        public string BankCode { get; set; }
        public Nullable<int> PaymentMode_ConfigId { get; set; }
        public string PaymentMode1 { get; set; }
        public string ModeValue { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public int? StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public int? ModeType { get; set; }
    }

    public class ApiPaymentModeViewModel
    {
        public int Id { get; set; }
        public string BankCode { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public string PaymentMode { get; set; }
        public string ModeValue { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public int? StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public int? ModeTypeId { get; set; }
    }
}
