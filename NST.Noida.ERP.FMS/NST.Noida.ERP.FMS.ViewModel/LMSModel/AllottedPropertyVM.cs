using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.LMSModel
{
    public class AllottedPropertyVM
    {
        public AllottedPropertyVM()
        {
            //this.allotteDetailsVM = new AllotteDetailsVM();
          
            this.paymentScheduleVM = new List<PaymentScheduleVM>();
            this.propertyAllocationVM = new PropertyAllocationVM();
        }

       
        public List<PaymentScheduleVM> paymentScheduleVM { get; set; }
        public PropertyAllocationVM propertyAllocationVM { get; set; }

    }
}
