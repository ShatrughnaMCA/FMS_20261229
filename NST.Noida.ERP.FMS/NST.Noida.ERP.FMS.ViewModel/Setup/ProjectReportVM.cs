using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ProjectReportVM
    {
        public int ReportTypeId { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DepartmentCount { get; set; }
        public int WorkCircleId { get; set; }
        public string WorkCircleName { get; set; }
        public int WorkCircleCount { get; set; }
        public int DelayedProject { get; set; }
        public int LatestInspection { get; set; }
        public int NonInspectedProjects { get; set; }
        public int PendingStatus { get; set; }
        public int projectOnHold { get; set; }
        public int projectOnClosed { get; set; }
        public int slno { get; set; }
    }
}
