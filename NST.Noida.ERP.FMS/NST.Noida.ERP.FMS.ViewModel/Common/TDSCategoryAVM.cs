using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class TDSCategoryAVM
    {
        public int Id { get; set; }
        public string SectionName { get; set; }
        public string NatureOfPayment { get; set; }
        public Nullable<decimal> TDSRate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }
}
