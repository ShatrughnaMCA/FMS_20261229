using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class OBPASApiViewModel
    {
        public string ChallanNo { get; set; }
        public string Transaction_id { get; set; }
        public string Status { get; set; }
        public string FormNumber { get; set; }
        public string OwnerName { get; set; }
        public string Transaction_amount { get; set; }
        public string PaymentMode { get; set; }
        public string Reciept_no { get; set; }
        public string Payment_date { get; set; }

        public string Message { get; set; }
        public string UserRefId { get; set; }
        public string ReturnType { get; set; }
    }
}
