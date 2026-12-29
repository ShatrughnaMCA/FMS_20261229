using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ExpensePartyMasterVM
    {
        public int? BankId { get; set; }
        public string BankName { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public string EmailId { get; set; }
        public string GSTNo { get; set; }
        public string IFSCode { get; set; }
        public bool? IsActive { get; set; }
        public int? LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string MobileNo { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }
        public string PanNo { get; set; }
        public string PartyAcno { get; set; }
        public string PartyAddress { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public int? PartyTypeId { get; set; }
        public string PhoneNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public string TinTanNo { get; set; }
        public string PartyCode { get; set; }
    }
}
