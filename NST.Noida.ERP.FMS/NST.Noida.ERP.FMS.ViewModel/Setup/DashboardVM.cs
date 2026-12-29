
using System;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class DashboardVM
    {
        public string FilterType { get; set; }
        public decimal? CountFirst { get; set; }
        public int CountSecond { get; set; }
        public string Name { get; set; }
        public int slno { get; set; }
    }

    public class DashboardParameterVM
    {
        public int? FinancialYearId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
