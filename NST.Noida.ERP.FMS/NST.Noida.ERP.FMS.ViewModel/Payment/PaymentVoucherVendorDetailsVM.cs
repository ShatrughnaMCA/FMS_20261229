using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentVoucherVendorDetailsVM
    {
        public int ID { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        //public Nullable<System.DateTime> InvoiceDate { get; set; }
        //public string InvoiceNumber { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> AmountPaid { get; set; }
        public Nullable<decimal> DueAmount { get; set; }
        public string Desciprtion { get; set; }
        public Nullable<int> PayStatus { get; set; }

        public Nullable<bool> IsPay { get; set; }

        public Nullable<bool> IsActive { get; set; }

        public int ExpenseVoucherCode { get; set; }

        public Nullable<System.DateTime> VoucherDate { get; set; }
        public string VoucherNumber { get; set; }

        public string PaymentVoucherNumber { get; set; }

        public decimal ToPay { get; set; }

        public Nullable<int> IsChildCreated { get; set; }

        public Nullable<int> DepartmentID { get; set; }
        public Nullable<int> PayStatusView { get; set; }
        public Nullable<int> VendorCode { get; set; }
        public string VendorName { get; set; }
        public Nullable<int> OrderId { get; set; }
        public Nullable<int> PartialPayStatus { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
    }
}
