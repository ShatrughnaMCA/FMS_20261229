using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ProjectReportsWorkCircleWiseVM
    {
        public int pro_projectId { get; set; }
        public string ProjectName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string VendorName { get; set; }
        public string is_Draft_Name { get; set; }
        public string pro_Status_Name { get; set; }
    }
}
