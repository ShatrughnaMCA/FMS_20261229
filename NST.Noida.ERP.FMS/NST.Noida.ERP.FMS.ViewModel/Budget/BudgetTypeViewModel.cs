using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BudgetTypeViewModel
    {
        public int Id { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetTypeName { get; set; }
        public Nullable<int> RefId { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string Description { get; set; }
        public string BudgetCode { get; set; }
        public string ConfigCode { get; set; }

        public Nullable<int> PrimaryBudgetRefId { get; set; }
        public string PrimaryBudgetType { get; set; }
        public string PrimaryCode { get; set; }
        public Nullable<int> AccountRefId { get; set; }
        public Nullable<int> CategoryRefId { get; set; }
        public Nullable<int> LedgerId { get; set; }
    }
}
