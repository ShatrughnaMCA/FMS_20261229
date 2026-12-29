using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ApiChallanReceiptModel
    {
        public Nullable<int> ChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }

        public string ChallanId { get; set; }
        public string Applicant { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PlotNo { get; set; }
        public string VoucherNo { get; set; }
        public string BankReferenceNo { get; set; }
        public string ConsumerNo { get; set; }
        public string JalChallanId { get; set; }
        public string BankName { get; set; }
        public string PaymentMode { get; set; }
        public string Application { get; set; }

        public Nullable<DateTime> VoucherDate { get; set; }
        public Nullable<DateTime> DepositDate { get; set; }
        public Nullable<DateTime> ClearanceDate { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }

        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
    }
}
