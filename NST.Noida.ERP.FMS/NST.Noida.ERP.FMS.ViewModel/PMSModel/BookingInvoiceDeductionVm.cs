using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.PMSModel
{
    public class BookingInvoiceDeductionVm
    {
        public int? BookingInvoiceDeductionId { get; set; }
        public Nullable<int> InvoiceId { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> IncomeTax { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<decimal> OtherCess { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> BookingInvoiceDetailId { get; set; }
        public Nullable<decimal> NetAmount { get; set; }
        public string ServiceDescription { get; set; }
        public decimal? CGSTPercentage { get; set; }
        public decimal? SGSTPercentage { get; set; }
        public decimal? IGSTPercentage { get; set; }
        public bool? Is_Visible { get; set; }
        public Nullable<decimal> ServiceAmount { get; set; }
        public Nullable<decimal> EducationCess { get; set; }
        public decimal? LabourCessPercentage { get; set; }
        public decimal? OtherCessPercentage { get; set; }
        public decimal? IncomeTaxPercentage { get; set; }
        public Nullable<int> WorkId { get; set; }
        public string WorkCodeId { get; set; }
    }
}
