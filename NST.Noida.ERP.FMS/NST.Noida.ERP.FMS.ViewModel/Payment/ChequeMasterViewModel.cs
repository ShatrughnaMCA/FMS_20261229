using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ChequeMasterViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ModeOfPaymentCode { get; set; }
        public Nullable<int> ExpVoucherId { get; set; }
        public Nullable<int> PayVoucherId { get; set; }
        public Nullable<int> LockId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<int> RequestorId { get; set; }
        public Nullable<int> ApproverId { get; set; }

        public string FinancialYearCode { get; set; }
        public string ExpVoucherCode { get; set; }
        public string PayVoucherCode { get; set; }
        public string PartyCode { get; set; }
        public string CancelledChequeNo { get; set; }
        public string CancelledChequeBankCode { get; set; }
        public string NewChequeNo { get; set; }
        public string NewChequeBankCode { get; set; }
        public string RequestorNotes { get; set; }
        public string ApproverNotes { get; set; }
        public string Remarks { get; set; }

        public Nullable<bool> IsActive { get; set; }

        public Nullable<decimal> Amount { get; set; }
       
        public Nullable<System.DateTime> CancelledChequeDate { get; set; }
        public Nullable<System.DateTime> NewChequeDate { get; set; }
        public Nullable<System.DateTime> RequestDate { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }      
    }
}
