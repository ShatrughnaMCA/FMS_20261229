using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.LMSModel
{

    public class PaymentScheduleVM
    {
        public Nullable<long> Number { get; set; }
        public int Schedule_UID { get; set; }
        public int PropPayUID { get; set; }
        public Nullable<System.DateTime> PaymentDate { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> AmountDue { get; set; }
        public Nullable<int> Challan { get; set; }
        public Nullable<int> Status { get; set; }
        public string StatusName { get; set; }
        public System.DateTime PaymentDueDate { get; set; }
        public Nullable<decimal> AmountPaid { get; set; }
        public Nullable<decimal> Balance { get; set; }
        public Nullable<int> ChallanID { get; set; }
        public Nullable<bool> LastPaymentMade { get; set; }
        public Nullable<decimal> FeesAndPenalty { get; set; }
        public Nullable<decimal> BalanceRemaining { get; set; }
        public Nullable<decimal> PenalInterest { get; set; }
        public Nullable<bool> HistoricalData { get; set; }
        public Nullable<bool> AdjustFromAdvance { get; set; }
        public Nullable<int> PaymentState { get; set; }
        public Nullable<decimal> RentAmount { get; set; }
        public Nullable<decimal> TDSAmount { get; set; }
        public int UID { get; set; }

        public bool isVisible { get; set; }

        public int IsDisplay { get; set; }



        public bool? IsPostedInFMS { get; set; }

        public DateTime? LastPaymentDate { get; set; }

        public Nullable<decimal>  MonthlyRemaining { get; set; }


    }


}
