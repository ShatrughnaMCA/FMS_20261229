using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class AssetReceivableMasterVM
    {
        public int Id { get; set; }
        public int? AssetId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? DepriciationRate { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }

        public string AssetName { get; set; }
        public string FinancialYearCode { get; set; }
    }
}
