using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ContractorVM
    {
        public int con_ContractorId { get; set; }
        public string con_Name { get; set; }
        public string con_Type { get; set; }
        public string con_Mobile { get; set; }
        public string con_PhNo { get; set; }
        public string con_Email { get; set; }
        public string con_Address1 { get; set; }
        public string con_Address2 { get; set; }
        public string con_Address3 { get; set; }
        public string con_City { get; set; }
        public Nullable<int> StateId { get; set; }
        public string PinCode { get; set; }
        public string con_GSTNo { get; set; }
        public string con_SigningAuthority { get; set; }
        public string con_BankName { get; set; }
        public string con_IFSCCode { get; set; }
        public Nullable<long> con_AccountNo { get; set; }
        public string con_BranchName { get; set; }
        public Nullable<System.DateTime> con_SytemCreatedDate { get; set; }
        public Nullable<System.DateTime> con_LastModifiedDate { get; set; }
        public string con_AddedBy { get; set; }
        public string con_UpdatedBy { get; set; }
        public Nullable<int> con_IsActive { get; set; }
        public string con_PANno { get; set; }
        public string con_TANno { get; set; }
        public string con_ContractorBondDocumentPath { get; set; }
        public string con_BankNameGurantor { get; set; }
        public string con_AadhaarNo { get; set; }
        public string con_DINNo { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public Nullable<int> LedgerId { get; set; }
    }
}
