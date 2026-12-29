using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.PMSModel
{
    public class BookingVM
    {
        public int BookingId { get; set; }
        public string BookingNo { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string BondNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> WorkDepartmentId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> ModifiedOn { get; set; }

        public string ProjectName { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string Department { get; set; }
        public string WorkDepartment { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? TotalBookingDeduction { get; set; }
        public decimal? TotalBookingPayableAmount { get; set; }
        public string Narration { get; set; }
        public int? ServiceCount { get; set; }
        public DateTime? VoucherDate { get; set; }
        public int? VoucherCode { get; set; }
        public string VoucherNumber { get; set; }

    }
}
