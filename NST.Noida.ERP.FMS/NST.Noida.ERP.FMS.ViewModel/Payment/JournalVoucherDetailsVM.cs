
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class JournalVoucherDetailsVM
    {
        public int ID { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> AccountCategoryCode { get; set; }
        public Nullable<int> AccountHeadCode { get; set; }
        public Nullable<int> AccountCode { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public string Description { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public string AccountCategoryName { get; set; }
        public string AccountHeadName { get; set; }
        public string AccountName { get; set; }
        public bool Is_Visible { get; set; }
        public bool IsDeleted { get; set; }
        public bool CanBeDeleted { get; set; }

        public List<COALedgerDetailVM> COALedgerDetailVM { get; set; }
    }
}
