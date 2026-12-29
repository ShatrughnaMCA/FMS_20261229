using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Repository.Payroll
{
    public interface IFMSPayrollRepository : IFMSRepository<PayrollDetail>
    {
        List<dynamic> GetEmployeeDetails();
        void SavePayrollData(PayrollDetail Payroll, int userId);
        void SaveBasicData(BasicPayDetail BasicData, int userId);
        void DeletePayrollData(PayrollDetail Payroll);
        void SavePayrollReferenceEndDate(PayrollReferenceEndDate payrollRefEndDate, int userId);
        //void SaveEmployeeIncomeTax(EmployeeDetail employeeDetails, int Usearid);
        void SaveEmployeeIncomeTax(EmployeeMaster employeeDetails, int Usearid);
        void SaveBasicData66(BasicPayDetails66 BasicData, int userId);
        void SavePayrollReferenceEndDate66(PayrollReferenceEndDate66 payrollRefEndDate, int userId);
        void SavePayrollData66(PayrollDetails66 Payroll, int userId);

        void SaveBasicData77(BasicPayDetails77 BasicData, int userId);
        void SavePayrollReferenceEndDate77(PayrollReferenceEndDate77 payrollRefEndDate, int userId);
        void SavePayrollData77(PayrollDetails77 Payroll, int userId);
    }
}
