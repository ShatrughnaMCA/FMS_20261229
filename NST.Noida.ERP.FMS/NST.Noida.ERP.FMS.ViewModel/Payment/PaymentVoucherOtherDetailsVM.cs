using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentVoucherOtherDetailsVM
    {
        public int ID { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> AccountCode { get; set; }
        public Nullable<int> AccountHeadCode { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<int> PartyCode { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }



        public string AccountHeadName { get; set; }
        public string AccountName { get; set; }
        public string PartyName { get; set; }
        public bool Is_Visible { get; set; }
        public bool IsDeleted { get; set; }

    }
}
