using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.Payroll
{
    public class EmployeeDetailDataVM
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
    }
}
