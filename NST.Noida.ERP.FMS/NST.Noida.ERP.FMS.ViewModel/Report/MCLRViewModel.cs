using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class MCLRViewModel
    {
        public int Id { get; set; }
        public Nullable<int> DeprtmentId { get; set; }
        public Nullable<int> TypeRefId { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public decimal NormalRate { get; set; }
        public decimal PenalRate { get; set; }
        public string OfficeOrder { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> OtherRefId { get; set; }
        public string Optional { get; set; }
        public string Description { get; set; }
    }
}
