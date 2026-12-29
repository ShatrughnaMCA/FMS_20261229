
using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class PartyMasterVM
    {
        public PartyMasterVM()
        {
            //this.BankList = new List<BankMasterVM>();
            //this.BranchList = new List<BranchMasterVM>();
            this.PartyTypeList = new List<ConfigurationVM>();
            //this.AccountHeadList = new List<COALedgerDetailVM>();
            //this.PrimaryAccountList = new List<COALedgerDetailVM>();
            this.GenderList = new List<ConfigurationVM>();
            this.EntityTypeList = new List<ConfigurationVM>();
            //this.COALedgerDetail = new COALedgerDetailVM();
        }

        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public bool? IsActive { get; set; }
        public int? PartyTypeId { get; set; }
        public string IFSCode { get; set; }
        public string PartyAcno { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string PanNo { get; set; }
        public string TinTanNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string GSTNo { get; set; }
        public int? LedgerId { get; set; }
        public int? EntityTypeId { get; set; }
        public string EntityType { get; set; }
        public string PartyAddress { get; set; }
        public string CorrespondenceAddress { get; set; }
        public string AuthorizedSignatory { get; set; }
        public System.DateTime? DateofBirth { get; set; }
        public int? Gender { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public int? MaritalStatus { get; set; }
        public string AadhaarNumber { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }

        public Nullable<int> OrganizationId { get; set; }
        public Nullable<int> OccupationID { get; set; }
        public Nullable<int> CategoryID { get; set; }

        public Nullable<bool> IsBeneficiary { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryMobileNo { get; set; }
        public string BeneficiaryEmail { get; set; }
        public string BeneficiaryAddress { get; set; }
        public string BeneficiaryPAN { get; set; }
        public string BeneficiaryGSTNo { get; set; }
        public string BeneficiaryAccountNo { get; set; }
        public string BeneficiaryIFSC { get; set; }
        public string BeneficiaryBank { get; set; }
        public string BeneficiaryBankBranch { get; set; }

        public string FaxNumber { get; set; }
        public int? BankId { get; set; }
        public int? BranchId { get; set; }
        public string LedgerName { get; set; }

        public int? AccountCategoryId { get; set; }
        public int? AccountHeadId { get; set; }
        public int? PrimaryAccountId { get; set; }

        public List<ConfigurationVM> PartyTypeList;
        //public List<BankMasterVM> BankList;
        //public List<BranchMasterVM> BranchList;
        public List<ConfigurationVM> GenderList;
        public List<ConfigurationVM> EntityTypeList;
        //public List<COALedgerDetailVM> AccountHeadList;
        //public List<COALedgerDetailVM> PrimaryAccountList;
        //public COALedgerDetailVM COALedgerDetail;

        public int SelectedPartyId { get; set; }
        public int Status { get; set; }
        public string ErrorMsg { get; set; }
        public string Message { get; set; }
        public string ActionType { get; set; }

        public string PartyTypeName { get; set; }
        public string EmployeeId { get; set; }
        public bool IsLedgerId { get; set; }
        public string PartyCode { get; set; }
        public string PartyWithCode { get; set; }


        public string Religion { get; set; }
        public Nullable<long> AnnualIncome { get; set; }
        public Nullable<long> YearlyTurnover { get; set; }

        public Nullable<decimal> PayAmount { get; set; }
    }

    public class VendorDetailsVM
    {
        public int PartyId { get; set; }
        public int? PartyTypeId { get; set; }
        public string PartyName { get; set; }
        public bool? IsActive { get; set; }
        
        public string IFSCode { get; set; }
        public string PartyAcno { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string PanNo { get; set; }
        public string TinTanNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string GSTNo { get; set; }
        public int? LedgerId { get; set; }
        public int? EntityTypeId { get; set; }
        public string PartyAddress { get; set; }
        public string CorrespondenceAddress { get; set; }
        public string AuthorizedSignatory { get; set; }
        public System.DateTime? DateofBirth { get; set; }
        public int? Gender { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public int? MaritalStatus { get; set; }
        public string AadhaarNumber { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }

        public Nullable<int> OrganizationId { get; set; }
        public Nullable<int> OccupationID { get; set; }
        public Nullable<int> CategoryID { get; set; }
        public string FaxNumber { get; set; }
        public int? BankId { get; set; }
        public int? BranchId { get; set; }
        public string LedgerName { get; set; }

        public int? AccountCategoryId { get; set; }
        public int? AccountHeadId { get; set; }
        public int? PrimaryAccountId { get; set; }

        public int SelectedPartyId { get; set; }
        public int Status { get; set; }
        public string ErrorMsg { get; set; }

        public string PartyTypeName { get; set; }
        public string EmployeeId { get; set; }
        public bool IsLedgerId { get; set; }
        public string PartyCode { get; set; }
        public string PartyWithCode { get; set; }


        public string Religion { get; set; }
        public Nullable<long> AnnualIncome { get; set; }
        public Nullable<long> YearlyTurnover { get; set; }

        public Nullable<decimal> PayAmount { get; set; }
    }

    public class PartyViewModel
    {
        public int? PartyId { get; set; }
        public int? PartyTypeId { get; set; }
        public string PartyType { get; set; }
        public int? EntityTypeId { get; set; }
        public string EntityType { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string PartyAddress { get; set; }
        public string CorrespondAddress { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSCode { get; set; }
        public string AccountNo { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string TinTanNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public bool? IsActive { get; set; }
        public int? StatusId { get; set; }

        public string ControlNo { get; set; }
        public int? LedgerId { get; set; }
        public string LedgerName { get; set; }
        public int? GenderId { get; set; }
        public string Gender { get; set; }
        public string AuthorizedSignatory { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public int? MaritalStatusId { get; set; }
        public string MaritalStatus { get; set; }
        public string AadhaarNo { get; set; }
        public int? OccupationId { get; set; }
        public string Occupation { get; set; }
        public int? CategoryId { get; set; }
        public string Category { get; set; }
        public int? OrganizationId { get; set; }
        public string Organization { get; set; }
        public string Religion { get; set; }
        public string FaxNumber { get; set; }
        public Nullable<long> AnnualIncome { get; set; }
        public Nullable<long> YearlyTurnover { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeCode { get; set; }    
       
        public Nullable<bool> IsBeneficiary { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryMobileNo { get; set; }
        public string BeneficiaryEmail { get; set; }
        public string BeneficiaryAddress { get; set; }
        public string BeneficiaryPAN { get; set; }
        public string BeneficiaryGSTNo { get; set; }
        public string BeneficiaryAccountNo { get; set; }
        public string BeneficiaryIFSC { get; set; }
        public string BeneficiaryBank { get; set; }
        public string BeneficiaryBankBranch { get; set; }

        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }

        public string PartyNameAndCode { get; set; }
        public string Message { get; set; }
        public Nullable<decimal> PartyAmount { get; set; }
    }
}
