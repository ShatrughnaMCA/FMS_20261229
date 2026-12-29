using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PropertyTypeVM
    {
        public int PropertyTypeID { get; set; }
        public string PropertyTypeName { get; set; }
        public Nullable<int> Category_UID { get; set; }
    }
}
