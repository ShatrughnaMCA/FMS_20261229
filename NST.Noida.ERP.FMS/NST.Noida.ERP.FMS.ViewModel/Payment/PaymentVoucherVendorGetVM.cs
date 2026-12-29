using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PaymentVoucherVendorGetVM
    {
        public List<ExpensePartyMasterVM> ContractorVM { get; set; }
        public List<BankNameListVM> BankNameListVM { get; set; }

        public List<BankBranchNameListVM> BankBranchVM { get; set; }

        public List<ConfigurationVM> ModeOfPaymentVM { get; set; }

    }
}
