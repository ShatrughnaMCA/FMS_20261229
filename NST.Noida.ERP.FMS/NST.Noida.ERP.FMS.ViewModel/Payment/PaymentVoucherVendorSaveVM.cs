using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentVoucherVendorSaveVM
    {
        public PaymentVoucherVendorMasterVM PaymentVoucherVendorMasterVM { get; set; }
        public List<PaymentVoucherVendorDetailsVM> PaymentVoucherVendorDetailsVM { get; set; }
    }

    public class PaymentVoucherViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> VoucherTypeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> PaymentTypeId { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public Nullable<int> BankCode { get; set; }
        public Nullable<int> BranchCode { get; set; }
        public Nullable<DateTime> FromDate { get; set; }
        public Nullable<DateTime> ToDate { get; set; }
        public Nullable<int> ModeOfPaymentCode { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }
        public Nullable<int> FinancialYearId { get; set; }
        public string LockId { get; set; }
        public string ReturnType { get; set; }
        public string VoucherType { get; set; }
        public string FinancialYearCode { get; set; }

        public Nullable<bool> IsPaidByBank { get; set; }
        public Nullable<DateTime> BankClearanceDate { get; set; }
        public string Narration { get; set; }

        public ChequeIssueRTGSDispatchVM ChequeIssueRTGSDispatchVM { get; set; }
        public PaymentDispatchMasterVM PaymentDispatchMasterVM { get; set; }
        public ChequeDispatchViewModel ChequeDispatchViewModel { get; set; }
        public PaymentVoucherVendorMasterVM PaymentVoucherVendorMasterVM { get; set; }
        public List<PaymentVoucherVendorMasterVM> PaymentVoucherVendorMasterList { get; set; }
        public List<PaymentVoucherVendorDetailsVM> PaymentVoucherVendorDetailsVM { get; set; }      
    }
}
