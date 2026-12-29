using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class DARateMasterVM
    {
        public int DARateId { get; set; }
        public Nullable<System.DateTime> DARateDate { get; set; }
        public Nullable<decimal> DARateSixth { get; set; }
        public Nullable<decimal> DARateSeventh { get; set; }
    }
}
