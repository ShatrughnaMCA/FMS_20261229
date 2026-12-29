using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.PMSModel
{
    public class BookingWorkcodeVM
    {
        public int BookingInvoiceWorkCodeId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> BookingId { get; set; }
        public string WorkCodeName { get; set; }
        public string WorkCodeDescription { get; set; }
        public decimal? BudgetBalance { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> ModifiedOn { get; set; }
    }
}
