using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.PMSModel
{
    public class BookingInvoiceVM
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public Nullable<int> BookingId { get; set; }
        public Nullable<decimal> InvoiceAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> ModifiedOn { get; set; }

        public Nullable<decimal> NetAmount { get; set; }
        public Nullable<decimal> CGSTAmount { get; set; }
        public Nullable<decimal> SGSTAmount { get; set; }
        public Nullable<decimal> IGSTAmount { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<decimal> OtherCess { get; set; }
        public Nullable<decimal> EducationCess { get; set; }
        public Nullable<decimal> InvoiceGrossAmount { get; set; }
    }
}
