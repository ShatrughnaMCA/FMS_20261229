using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.PMSModel
{
    public class BookingInvoiceOtherDeductionVM
    {
        public int? InvoiceOtherDeductionId { get; set; }
        public Nullable<int> InvoiceId { get; set; }
        public Nullable<int> DeductionId { get; set; }
        public Nullable<decimal> DeductionAmount { get; set; }
        public string Reason { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<bool> IsActive { get; set; }
    }
}
