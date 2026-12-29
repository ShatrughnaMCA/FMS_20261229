using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class AssetReceivableDetailVM
    {
        public int AssetId { get; set; }
        public string AssentName { get; set; }
        public Nullable<decimal> OpeningBalance { get; set; }
        public Nullable<System.DateTime> AssetInitiationDate { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }
}
