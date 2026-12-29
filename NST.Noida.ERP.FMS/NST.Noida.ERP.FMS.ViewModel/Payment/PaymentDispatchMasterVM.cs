using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentDispatchMasterVM
    {
        public int Id { get; set; }
        public Nullable<int> PayModeId { get; set; }
        public Nullable<int> PayForTypeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string VoucherNumber { get; set; }
        public string LockId { get; set; }
        public string ChequeNumber { get; set; }
        public string PartyCode { get; set; }
        public string Description { get; set; }
        public string ChequeContent { get; set; }
        public string Remarks { get; set; }

        public Nullable<decimal> PayAmount { get; set; }
      
        public Nullable<bool> IsDispatched { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }

        public Nullable<System.DateTime> DispatchDate { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }
}
