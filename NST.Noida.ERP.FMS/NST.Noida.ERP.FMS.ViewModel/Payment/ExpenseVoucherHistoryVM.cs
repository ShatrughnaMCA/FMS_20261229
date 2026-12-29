using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public partial class ExpenseVoucherHistoryVM
    {
        public int ID { get; set; }
        public Nullable<int> RoleID { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public string VoucherType { get; set; }
        public Nullable<int> Status { get; set; }
        public string EntryType { get; set; }
        public string Remark { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> SendForApprovalTo { get; set; }

        public Nullable<bool> isLastApproverId { get; set; }
        public Nullable<bool> IsLastApprover { get; set; }
    }
}
