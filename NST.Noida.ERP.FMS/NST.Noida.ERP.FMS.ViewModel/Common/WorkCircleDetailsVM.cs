using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class WorkCircleDetailsVM
    {
        public int CircleCodeUID { get; set; }
        public int WorkCircleCode { get; set; }
        public Nullable<int> SectorID { get; set; }
        public string BlockID { get; set; }
        public Nullable<bool> IsVillage { get; set; }
        public Nullable<int> VillageID { get; set; }
        public Nullable<bool> IsActive { get; set; }

        public SectorVM Sector { get; set; }
        public VillageVM Village { get; set; }

        public bool isVisible { get; set; }
        public bool IsFirstRow { get; set; }
    }
}
