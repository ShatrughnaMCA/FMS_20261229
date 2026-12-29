using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class EmployeeDetailsVM
    {
        public int EMP_ID { get; set; }
        public string EMP_FULLNAME { get; set; }
        public string DEPT_NAME { get; set; }
        public string DESIGNATION { get; set; }
        public string PANNO { get; set; }
        public decimal ADVANCE { get; set; }
        public decimal INCOMETAX { get; set; }
        public int? DepartmentId { get; set; }
    }

    public class EmployeeViewModel
    {
        public decimal EMP_ID { get; set; }
        public string EMP_NAME { get; set; }
        public string EMP_INITIAL { get; set; }
        public string EMP_FNAME { get; set; }
        public string EMP_MNAME { get; set; }
        public string EMP_LNAME { get; set; }
        public string EMP_SEX { get; set; }
        public Nullable<long> EMP_CASTE { get; set; }
        public string CASTE_NAME { get; set; }
        public Nullable<decimal> CLASS_ID { get; set; }
        public string DOB { get; set; }
        public string DOJ { get; set; }
        public string DOR { get; set; }
        public string P_ADDRESS_ALL { get; set; }
        public string P_ADDRESS { get; set; }
        public string P_CITY { get; set; }
        public string P_STATE { get; set; }
        public Nullable<long> P_PINCODE { get; set; }
        public string C_ADDRESS_ALL { get; set; }
        public string C_ADDRESS { get; set; }
        public string C_CITY { get; set; }
        public string C_STATE { get; set; }
        public Nullable<long> C_PINCODE { get; set; }
        public Nullable<long> PHONE_NO { get; set; }
        public string MOBILE_NO { get; set; }
        public string PANNO { get; set; }
        public string EMAILID { get; set; }
        public Nullable<decimal> PAY_REVESION { get; set; }
        public Nullable<decimal> STATUS { get; set; }
        public Nullable<decimal> DEPT_ID { get; set; }
        public string DEPT_NAME { get; set; }
        public Nullable<decimal> DEGI_ID { get; set; }
        public string DESIGNATION { get; set; }
        public Nullable<decimal> PAY_MODE { get; set; }
        public string PAYMENT_MODE_NAME { get; set; }
        public Nullable<decimal> BANK_CODE { get; set; }
        public string BANK_NAME { get; set; }
        public Nullable<decimal> BRANCH_ID { get; set; }
        public string BRANCH_NAME { get; set; }
        public string BANK_ACC_NO { get; set; }
        public Nullable<decimal> EMP_TYPE_ID { get; set; }
        public Nullable<decimal> EMP_SUB_TYPE_ID { get; set; }
        public string EMP_TYPE_NAME { get; set; }
        public string EMP_SUB_TYPE_NAME { get; set; }
        public Nullable<decimal> PAY_SCALE_ID { get; set; }
        public Nullable<decimal> NEW_PAY_SCALE_ID { get; set; }
        public Nullable<decimal> PAY_BAND { get; set; }
        public string HRA_Y_N { get; set; }
        public string CONV_Y_N { get; set; }
        public string SERVICE_STATUS { get; set; }
        public Nullable<decimal> EMP_CLASS_ID { get; set; }
        public string PAYBAND_NAME { get; set; }
        public string NEW_SCALE { get; set; }
        public Nullable<decimal> GRADE_PAY { get; set; }
        public string OLD_SCALE { get; set; }
        public string WASH_Y_N { get; set; }
        public Nullable<decimal> GLIS { get; set; }
        public Nullable<System.DateTime> GLIS_DATE_EFE { get; set; }
        public Nullable<decimal> ADVANCE { get; set; }
        public Nullable<decimal> INCOMETAX { get; set; }
    }

    public class EmployeeBasicInfoVM
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string Gender { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public string Category { get; set; }
        public Nullable<int> EmployeeTypeId { get; set; }
        public string EmployeeType { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public Nullable<System.DateTime> JoiningDate { get; set; }
        public Nullable<System.DateTime> RetiermentDate { get; set; }
        public string PermanentAddress { get; set; }
        public string CorrespondAddress { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string AadharNo { get; set; }
        public string BankName { get; set; }
        public string IFSCCode { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> ServiceStatusId { get; set; }
        public Nullable<int> EmployeeClassId { get; set; }
        public string ServiceStatus { get; set; }
        public string Description { get; set; }
        public string EDF1 { get; set; }
        public string EDF2 { get; set; }
        public string EDF3 { get; set; }
        public string EDF4 { get; set; }
        public string EDF5 { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }

    public class EmployeeDesignationVM
    {
        public int Id { get; set; }
        public Nullable<int> DesignationId { get; set; }
        public string Designation { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> RefId { get; set; }
        public string Description { get; set; }
    }

    public class EmployeeWorkProfileVM
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> DesignationId { get; set; }
        public string Designation { get; set; }
        public Nullable<int> EmployeeClassId { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string Description { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedId { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeClass { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string Status { get; set; }
    }

    public class EmployeeMasterVM
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public string Category { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public Nullable<System.DateTime> JoiningDate { get; set; }
        public Nullable<System.DateTime> RetiermentDate { get; set; }
        public string PermanentAddress { get; set; }
        public string CorrespondAddress { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string PAN { get; set; }
        public string Email { get; set; }
        public string AadharNo { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ServiceStatusId { get; set; }
        public Nullable<int> DesignationId { get; set; }
        public string Designation { get; set; }
        public string BankName { get; set; }
        public string IFSCCode { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public Nullable<int> EmployeeTypeId { get; set; }
        public string EmployeeType { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsHRAApplied { get; set; }
        public Nullable<bool> IsConvenienceApplied { get; set; }
        public string ServiceStatus { get; set; }
        public Nullable<int> EmployeeClassId { get; set; }
        public int Id { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<int> PayRevisionId { get; set; }
        public Nullable<decimal> PayBand { get; set; }
        public string PayBandName { get; set; }
        public Nullable<int> ExPayScaleId { get; set; }
        public string ExPayScale { get; set; }
        public Nullable<int> PayScaleId { get; set; }
        public string PayScale { get; set; }
        public Nullable<decimal> GradePay { get; set; }
        public Nullable<decimal> GLIS { get; set; }
        public Nullable<System.DateTime> GLIS_FeeDate { get; set; }
        public Nullable<decimal> Advance { get; set; }
        public Nullable<decimal> IncomeTax { get; set; }
        public string Description { get; set; }
        public string EDF1 { get; set; }
        public string EDF2 { get; set; }
        public string EDF3 { get; set; }
        public string EDF4 { get; set; }
        public string EDF5 { get; set; }
    }

    public class AuthorityEmployeeVM
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public string Category { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public Nullable<System.DateTime> JoiningDate { get; set; }
        public Nullable<System.DateTime> RetiermentDate { get; set; }
        public string PermanentAddress { get; set; }
        public string CorrespondAddress { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string PanNo { get; set; }
        public string Email { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSCCode { get; set; }
        public string AccountNo { get; set; }
        public Nullable<int> EmployeeTypeId { get; set; }
        public string EmployeeType { get; set; }
        public Nullable<bool> IsHRAApplied { get; set; }
        public Nullable<bool> IsConvenienceApplied { get; set; }
        public string ServiceStatus { get; set; }
        public Nullable<int> EmployeeClassId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public string EDF1 { get; set; }
        public string EDF2 { get; set; }
        public string EDF3 { get; set; }
        public string EDF4 { get; set; }
        public string EDF5 { get; set; }
    }

    public class EmployeePayscaleVM
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Nullable<System.DateTime> ScaleStartDate { get; set; }
        public Nullable<System.DateTime> ScaleEndDate { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> DesignationId { get; set; }
        public string Designation { get; set; }
        public Nullable<bool> IsHRAApplied { get; set; }
        public Nullable<bool> IsConvenienceApplied { get; set; }
        public Nullable<int> EmployeeClassId { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<int> PayRevisionId { get; set; }
        public Nullable<decimal> PayBand { get; set; }
        public string PayBandName { get; set; }
        public Nullable<int> ExPayScaleId { get; set; }
        public string ExPayScale { get; set; }
        public Nullable<int> PayScaleId { get; set; }
        public string PayScale { get; set; }
        public Nullable<decimal> GradePay { get; set; }
        public Nullable<decimal> GLIS { get; set; }
        public Nullable<System.DateTime> GLIS_FeeDate { get; set; }
        public Nullable<decimal> Advance { get; set; }
        public Nullable<decimal> IncomeTax { get; set; }

        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeClass { get; set; }
    }
}
