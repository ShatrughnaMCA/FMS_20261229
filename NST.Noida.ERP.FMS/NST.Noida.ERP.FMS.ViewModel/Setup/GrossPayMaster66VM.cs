using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class GrossPayMaster66VM
    {
        public int PayoutId { get; set; }
        public Nullable<decimal> GPAmount { get; set; }
        public Nullable<decimal> HRAAmount { get; set; }
        public Nullable<decimal> CCAAmount { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }
}
