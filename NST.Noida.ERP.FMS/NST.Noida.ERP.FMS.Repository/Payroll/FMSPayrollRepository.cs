using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Linq;
using System;
using NST.Noida.ERP.FMS.Repository.Helpers.NoidaFMSHelpers;

namespace NST.Noida.ERP.FMS.Repository.Payroll
{
    public class FMSPayrollRepository : FMSRepository<PayrollDetail>, IFMSPayrollRepository
    {
        public FMSPayrollRepository(DbContext context) : base(context) { }

        public List<dynamic> GetEmployeeDetails()
        {
            //var EmplDetails = _context.Set<EmployeeDetail>();
            //var MasterDataLMS = _context.Set<MasterDataConfig_LMS>();

            //try
            //{
            //    var data = (from emp in EmplDetails
            //                select new
            //                {
            //                    emp.EMP_ID,
            //                    EMP_FULLNAME = emp.EMP_NAME,
            //                    emp.DEPT_NAME,
            //                    emp.DESIGNATION,
            //                    emp.PANNO,
            //                    emp.ADVANCE,
            //                    emp.INCOMETAX,
            //                    DepartmentId = emp.DEPT_ID
            //                }).ToList<dynamic>();

            //    return data;
            //}
            //catch (Exception ex)
            //{

            //    throw ex;
            //}

            return null;
        }

        public void SavePayrollData(PayrollDetail Payroll, int userId)
        {
            if (Payroll.PayrollId != 0)
            {
                _addOrUpdateHelper.Modified(_context, Payroll, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, Payroll, userId);
            }
        }

        public void SaveBasicData(BasicPayDetail BasicData, int userId)
        {
            if (BasicData.BasicId != 0)
            {
                _addOrUpdateHelper.Modified(_context, BasicData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, BasicData, userId);
            }
        }

        public void DeletePayrollData(PayrollDetail Payroll)
        {
            _addOrUpdateHelper.Deleted(_context, Payroll);
        }

        public void SavePayrollReferenceEndDate(PayrollReferenceEndDate payrollRefEndDate, int userId)
        {
            if (payrollRefEndDate.ReferenceId != 0)
            {
                _addOrUpdateHelper.Modified(_context, payrollRefEndDate, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, payrollRefEndDate, userId);
            }
        }

        //public void SaveEmployeeIncomeTax(EmployeeDetail employeeDetails, int Usearid)
        //{
        //    if (employeeDetails.EMP_ID != 0)
        //    {
        //        _context.Entry(employeeDetails).State = EntityState.Modified;
        //    }
        //    else
        //    {
        //        _context.Entry(employeeDetails).State = EntityState.Added;
        //    }
        //}
        public void SaveEmployeeIncomeTax(EmployeeMaster employeeDetails, int Usearid)
        {
            if (employeeDetails.EmployeeId != 0)
            {
                _context.Entry(employeeDetails).State = EntityState.Modified;
            }
            else
            {
                _context.Entry(employeeDetails).State = EntityState.Added;
            }
        }

        #region Payroll Arrears 6 - 6
        public void SaveBasicData66(BasicPayDetails66 BasicData, int userId)
        {
            if (BasicData.BasicId != 0)
            {
                _addOrUpdateHelper.Modified(_context, BasicData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, BasicData, userId);
            }
        }

        public void SavePayrollReferenceEndDate66(PayrollReferenceEndDate66 payrollRefEndDate, int userId)
        {
            if (payrollRefEndDate.ReferenceId != 0)
            {
                _addOrUpdateHelper.Modified(_context, payrollRefEndDate, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, payrollRefEndDate, userId);
            }
        }

        public void SavePayrollData66(PayrollDetails66 Payroll, int userId)
        {
            if (Payroll.PayrollId != 0)
            {
                _addOrUpdateHelper.Modified(_context, Payroll, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, Payroll, userId);
            }
        }

        #endregion

        #region Payroll Arrears 7 - 7
        public void SaveBasicData77(BasicPayDetails77 BasicData, int userId)
        {
            if (BasicData.BasicId != 0)
            {
                _addOrUpdateHelper.Modified(_context, BasicData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, BasicData, userId);
            }
        }

        public void SavePayrollReferenceEndDate77(PayrollReferenceEndDate77 payrollRefEndDate, int userId)
        {
            if (payrollRefEndDate.ReferenceId != 0)
            {
                _addOrUpdateHelper.Modified(_context, payrollRefEndDate, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, payrollRefEndDate, userId);
            }
        }

        public void SavePayrollData77(PayrollDetails77 Payroll, int userId)
        {
            if (Payroll.PayrollId != 0)
            {
                _addOrUpdateHelper.Modified(_context, Payroll, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, Payroll, userId);
            }
        }

        #endregion
    }
}
