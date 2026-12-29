using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class VillageVM
    {
        public int VillageId { get; set; }
        public string VillageName { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }
}
