using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service.Payroll
{
    public interface IFMSPayrollService : IFMSService
    {
        List<EmployeeDetailsVM> GetEmployeeDetailsData();
        List<PayrollDetailsVM> Callusp_AddPayrollDetails(PayrollSaveDataVM payrollSaveVM, int userId);
        List<PayrollDetailsVM> SavePayrollDetailsData(List<PayrollDetailsVM> PayrollDetailsDataVM, int UserId);
        BasicEmployeeGridDataVM GetEmployeeGridData(int EmployeeId);
        List<BasicDetailsDataVM> SaveBasicPayData(List<BasicDetailsDataVM> BasicDetailsDataVM, int UserId);
        List<ReferenceDataVM> GetReferenceNumberForEmployee(int EmployeeId);
        BasicEmployeeGridDataVM GetEmployeeViewGridData(int EmployeeId, string ReferenceNum);
        EmployeeDetailsVM GetEmployeeDetailsById(int EmployeeId);
        List<BasicDetailsDataVM> LockPayrollData(int EmployeeId, string ReferenceNum, int usearId);
        bool CheckRefNumDuplicacy(string ReferenceNum);
        void UpdateReferenceData(ReferenceEditDataVM refernceEditData, int usearId);
        void SaveEmployeeIncomeTax(EmpIncomeTaxVM empIncomeTaxVM, int UsearId);

        bool CheckRefNumDuplicacy66(string ReferenceNum);
        List<BasicDetailsData66VM> SaveBasicPayData66(List<BasicDetailsData66VM> BasicDetailsDataVM, int UserId);
        List<PayrollDetails66VM> Callusp_AddPayrollDetails66(PayrollSaveDataVM payrollSaveVM, int userId);
        void UpdateReferenceData66(ReferenceEditDataVM refernceEditData, int usearId);
        List<ReferenceDataVM> GetReferenceNumberForEmployee66(int EmployeeId);
        List<BasicDetailsData66VM> LockPayrollData66(int EmployeeId, string ReferenceNum, int usearId);
        BasicEmployeeGridData66VM GetEmployeeViewGridData66(int EmployeeId, string ReferenceNum);

        bool CheckRefNumDuplicacy77(string ReferenceNum);
        List<BasicDetailsData77VM> SaveBasicPayData77(List<BasicDetailsData77VM> BasicDetailsDataVM, int UserId);
        List<PayrollDetails77VM> Callusp_AddPayrollDetails77(PayrollSaveDataVM payrollSaveVM, int userId);
        void UpdateReferenceData77(ReferenceEditDataVM refernceEditData, int usearId);
        List<ReferenceDataVM> GetReferenceNumberForEmployee77(int EmployeeId);
        List<BasicDetailsData77VM> LockPayrollData77(int EmployeeId, string ReferenceNum, int usearId);
        BasicEmployeeGridData77VM GetEmployeeViewGridData77(int EmployeeId, string ReferenceNum);
    }
}
