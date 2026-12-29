using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service.Payroll
{
    public class FMSPayrollService : FMSService, IFMSPayrollService
    {
        public List<EmployeeDetailsVM> GetEmployeeDetailsData()
        {
            var data = _fMSUnitOfWork.PayrollRepository.GetEmployeeDetails();
            return mapper.Map<List<EmployeeDetailsVM>>(data);
        }

        public List<PayrollDetailsVM> Callusp_AddPayrollDetails(PayrollSaveDataVM payrollSaveVM, int userId)
        {
            DateTime EndDate = payrollSaveVM.EndDate;
            int EmployeeId = payrollSaveVM.EmployeeId;
            string ReferenceNum = payrollSaveVM.ReferenceNum;
            DateTime ReferenceDate = (DateTime)payrollSaveVM.ReferenceDate;

            //Save Grid Data for First OF Every Month
            object[] parameters = { EndDate, EmployeeId, ReferenceNum, ReferenceDate };
            string spQuery = "[FMS].[usp_AddPayrollDetails] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USP_AddPayrollDetails_Repository.ExecuteQuery(spQuery, parameters).ToList();
            var basicData = mapper.Map<List<BasicDetailsDataVM>>(_fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));

            var ReferenceDateData = _fMSUnitOfWork.ReferenceEndDateRepository.GetByOptions(x => x.ReferenceNum == ReferenceNum);
            if (ReferenceDateData != null)
            {

                ReferenceDateData.RefEndDate = EndDate;
                _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate(ReferenceDateData, userId);
                _fMSUnitOfWork.Save();
                EndDate = (DateTime)ReferenceDateData.RefEndDate;
            }

            var PayrollList = new List<PayrollDetailsVM>();
            var FirstEntry = true;
            foreach (var basicItem in basicData)
            {
                var dateBDay = basicItem.PayDateValue.Value.Day;
                var dateBMonth = basicItem.PayDateValue.Value.Month;
                var dateBYear = basicItem.PayDateValue.Value.Year;
                for (var i = 0; i < data.Count(); i++)
                {
                    var newItem = new PayrollDetailsVM();
                    var datePDay = data[i].PayrollDate.Value.Day;
                    var datePMonth = data[i].PayrollDate.Value.Month;
                    var datePYear = data[i].PayrollDate.Value.Year;

                    if (i == 0 && dateBDay != 1 && FirstEntry)
                    {
                        var dateVal = basicItem.PayDateValue;
                        var DARateList = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= dateVal).ToList();
                        var DARateId = DARateList.Max(x => x.DARateId);
                        var DARateSix = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateId == DARateId).DARateSixth;
                        var DARateSeven = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateId == DARateId).DARateSeventh;
                        var datePMonthDays = DateTime.DaysInMonth(basicItem.PayDateValue.Value.Year, basicItem.PayDateValue.Value.Month);
                        var rateReduced1st = Math.Round(((decimal)((datePMonthDays - dateBDay) + 1) / (decimal)datePMonthDays), 4);

                        newItem.PayrollDate = basicItem.PayDateValue;
                        newItem.DARateSix = DARateSix;
                        newItem.DARateSeven = DARateSeven;
                        newItem.GPAmountSix = Math.Round((decimal)(basicItem.GPAmountSix * rateReduced1st), 0);
                        newItem.BasicPaySix = Math.Round((decimal)(basicItem.BasicSixPay * rateReduced1st), 0);
                        newItem.BasicPaySeven = Math.Round((decimal)(basicItem.BasicSevenPay * rateReduced1st), 0);

                        newItem.DAAmountSix = Math.Round((decimal)(((newItem.BasicPaySix + newItem.GPAmountSix) * newItem.DARateSix) / 100), 0);
                        newItem.GrossPaySix = Math.Round((decimal)(newItem.BasicPaySix + newItem.GPAmountSix + newItem.DAAmountSix), 0);
                        newItem.DAAmountSeven = Math.Round((decimal)((newItem.BasicPaySeven * newItem.DARateSeven) / 100), 0);
                        newItem.GrossPaySeven = Math.Round((decimal)(newItem.BasicPaySeven + newItem.DAAmountSeven), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySeven - newItem.GrossPaySix), 0);
                        newItem.CPFDeduction = Math.Round((decimal)(newItem.PayrollDate.Value.Year == 2016 ? ((newItem.GrossPayDifference * 80) / 100) : ((newItem.GrossPayDifference * 12) / 100)), 0);
                        newItem.NetBeforeTaxes = Math.Round((decimal)(newItem.GrossPayDifference - newItem.CPFDeduction), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = ReferenceDate;
                        PayrollList.Add(newItem);
                        FirstEntry = false;
                    }

                    else if (dateBMonth == datePMonth && dateBYear == datePYear && dateBDay != datePDay)
                    {
                        var datePMonthDays = DateTime.DaysInMonth(data[i].PayrollDate.Value.Year, data[i].PayrollDate.Value.Month);
                        var rateReduced1 = Math.Round(((decimal)dateBDay / (decimal)datePMonthDays), 4);
                        var rateReduced2 = Math.Round(((decimal)(datePMonthDays - dateBDay) / (decimal)datePMonthDays), 4);

                        data[i].DARateSix = data[i - 1].DARateSix;
                        data[i].DARateSeven = data[i - 1].DARateSeven;
                        data[i].GPAmountSix = Math.Round((decimal)(data[i].GPAmountSix * rateReduced1), 0);
                        data[i].BasicPaySix = Math.Round((decimal)(data[i].BasicPaySix * rateReduced1), 0);
                        data[i].BasicPaySeven = Math.Round((decimal)(data[i].BasicPaySeven * rateReduced1), 0);

                        data[i].DAAmountSix = Math.Round((decimal)(((data[i].BasicPaySix + data[i].GPAmountSix) * data[i].DARateSix) / 100), 0);
                        data[i].GrossPaySix = Math.Round((decimal)(data[i].BasicPaySix + data[i].GPAmountSix + data[i].DAAmountSix), 0);
                        data[i].DAAmountSeven = Math.Round((decimal)((data[i].BasicPaySeven * data[i].DARateSeven) / 100), 0);
                        data[i].GrossPaySeven = Math.Round((decimal)(data[i].BasicPaySeven + data[i].DAAmountSeven), 0);
                        data[i].GrossPayDifference = Math.Round((decimal)(data[i].GrossPaySeven - data[i].GrossPaySix), 0);
                        data[i].CPFDeduction = Math.Round((decimal)(data[i].PayrollDate.Value.Year == 2016 ? ((data[i].GrossPayDifference * 80) / 100) : ((data[i].GrossPayDifference * 12) / 100)), 0);
                        data[i].NetBeforeTaxes = Math.Round((decimal)(data[i].GrossPayDifference - data[i].CPFDeduction), 0);

                        newItem.PayrollDate = basicItem.PayDateValue.Value;
                        newItem.EmployeeId = EmployeeId;
                        if ((i + 1) == data.Count())
                        {
                            newItem.DARateSix = data[i-1].DARateSix;
                            newItem.DARateSeven = data[i-1].DARateSeven;
                            newItem.GPAmountSix = Math.Round((decimal)(basicItem.GPAmountSix * rateReduced2), 0);
                            newItem.BasicPaySix = Math.Round((decimal)(basicItem.BasicSixPay * rateReduced2), 0);
                            newItem.BasicPaySeven = Math.Round((decimal)(basicItem.BasicSevenPay * rateReduced2), 0);
                        }
                        else
                        {
                            newItem.DARateSix = data[i + 1].DARateSix;
                            newItem.DARateSeven = data[i + 1].DARateSeven;
                            newItem.GPAmountSix = Math.Round((decimal)(data[i + 1].GPAmountSix * rateReduced2), 0);
                            newItem.BasicPaySix = Math.Round((decimal)(data[i + 1].BasicPaySix * rateReduced2), 0);
                            newItem.BasicPaySeven = Math.Round((decimal)(data[i + 1].BasicPaySeven * rateReduced2), 0);
                        }

                        newItem.DAAmountSix = Math.Round((decimal)(((newItem.BasicPaySix + newItem.GPAmountSix) * newItem.DARateSix) / 100), 0);
                        newItem.GrossPaySix = Math.Round((decimal)(newItem.BasicPaySix + newItem.GPAmountSix + newItem.DAAmountSix), 0);
                        newItem.DAAmountSeven = Math.Round((decimal)((newItem.BasicPaySeven * newItem.DARateSeven) / 100), 0);
                        newItem.GrossPaySeven = Math.Round((decimal)(newItem.BasicPaySeven + newItem.DAAmountSeven), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySeven - newItem.GrossPaySix), 0);
                        newItem.CPFDeduction = Math.Round((decimal)(newItem.PayrollDate.Value.Year == 2016 ? ((newItem.GrossPayDifference * 80) / 100) : ((newItem.GrossPayDifference * 12) / 100)), 0);
                        newItem.NetBeforeTaxes = Math.Round((decimal)(newItem.GrossPayDifference - newItem.CPFDeduction), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = ReferenceDate;
                        PayrollList.Add(newItem);
                    }
                }
            }

            //End Date Basic Pay Grid Calculation
            if (data[data.Count - 1].PayrollDate != EndDate)
            {
                var DateLastDay = EndDate.Day;
                var dateLastMonthDays = DateTime.DaysInMonth(data[data.Count - 1].PayrollDate.Value.Year, data[data.Count - 1].PayrollDate.Value.Month);
                var rateReducedLast = Math.Round(((decimal)DateLastDay / (decimal)dateLastMonthDays), 4);
                data[data.Count - 1].GPAmountSix = Math.Round((decimal)(data[data.Count - 1].GPAmountSix * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySix = Math.Round((decimal)(data[data.Count - 1].BasicPaySix * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySeven = Math.Round((decimal)(data[data.Count - 1].BasicPaySeven * rateReducedLast), 0);

                data[data.Count - 1].DAAmountSix = Math.Round((decimal)(((data[data.Count - 1].BasicPaySix + data[data.Count - 1].GPAmountSix) * data[data.Count - 1].DARateSix) / 100), 0);
                data[data.Count - 1].GrossPaySix = Math.Round((decimal)(data[data.Count - 1].BasicPaySix + data[data.Count - 1].GPAmountSix + data[data.Count - 1].DAAmountSix), 0);
                data[data.Count - 1].DAAmountSeven = Math.Round((decimal)((data[data.Count - 1].BasicPaySeven * data[data.Count - 1].DARateSeven) / 100), 0);
                data[data.Count - 1].GrossPaySeven = Math.Round((decimal)(data[data.Count - 1].BasicPaySeven + data[data.Count - 1].DAAmountSeven), 0);
                data[data.Count - 1].GrossPayDifference = Math.Round((decimal)(data[data.Count - 1].GrossPaySeven - data[data.Count - 1].GrossPaySix), 0);
                data[data.Count - 1].CPFDeduction = Math.Round((decimal)(data[data.Count - 1].PayrollDate.Value.Year == 2016 ? ((data[data.Count - 1].GrossPayDifference * 80) / 100) : ((data[data.Count - 1].GrossPayDifference * 12) / 100)), 0);
                data[data.Count - 1].NetBeforeTaxes = Math.Round((decimal)(data[data.Count - 1].GrossPayDifference - data[data.Count - 1].CPFDeduction), 0);
            }

            var maxReferenceDate = _fMSUnitOfWork.ReferenceEndDateRepository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate < EndDate).Max(x => x.RefEndDate);
            if (maxReferenceDate != null && maxReferenceDate.Value.Day != 1 && maxReferenceDate < data[data.Count - 1].PayrollDate)
            {
                var maxBasicDate = _fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.PayDateValue <= maxReferenceDate && x.EmployeeId == EmployeeId).Max(x => x.PayDateValue);
                var BasicPayStart = _fMSUnitOfWork.BasicDetailsRepository.GetByOptions(x => x.PayDateValue == maxBasicDate && x.EmployeeId == EmployeeId);

                var maxDARateDate = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= maxReferenceDate).Max(x => x.DARateDate);
                var DARateStart = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateDate == maxDARateDate);

                var dateLMonthDays = DateTime.DaysInMonth(maxReferenceDate.Value.Year, maxReferenceDate.Value.Month);
                var rateReduced3 = Math.Round(((decimal)(dateLMonthDays - maxReferenceDate.Value.Day) / (decimal)dateLMonthDays), 4);

                var newItem = new PayrollDetailsVM();

                newItem.PayrollDate = maxReferenceDate.Value.AddDays(1);
                newItem.EmployeeId = EmployeeId;
                newItem.DARateSix = DARateStart.DARateSixth;
                newItem.DARateSeven = DARateStart.DARateSeventh;
                newItem.GPAmountSix = Math.Round((decimal)(BasicPayStart.GPAmountSix * rateReduced3), 0);
                newItem.BasicPaySix = Math.Round((decimal)(BasicPayStart.BasicSixPay * rateReduced3), 0);
                newItem.BasicPaySeven = Math.Round((decimal)(BasicPayStart.BasicSevenPay * rateReduced3), 0);

                newItem.DAAmountSix = Math.Round((decimal)(((newItem.BasicPaySix + newItem.GPAmountSix) * newItem.DARateSix) / 100), 0);
                newItem.GrossPaySix = Math.Round((decimal)(newItem.BasicPaySix + newItem.GPAmountSix + newItem.DAAmountSix), 0);
                newItem.DAAmountSeven = Math.Round((decimal)((newItem.BasicPaySeven * newItem.DARateSeven) / 100), 0);
                newItem.GrossPaySeven = Math.Round((decimal)(newItem.BasicPaySeven + newItem.DAAmountSeven), 0);
                newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySeven - newItem.GrossPaySix), 0);
                newItem.CPFDeduction = Math.Round((decimal)(newItem.PayrollDate.Value.Year == 2016 ? ((newItem.GrossPayDifference * 80) / 100) : ((newItem.GrossPayDifference * 12) / 100)), 0);
                newItem.NetBeforeTaxes = Math.Round((decimal)(newItem.GrossPayDifference - newItem.CPFDeduction), 0);
                newItem.ReferenceNum = ReferenceNum;
                newItem.ReferenceDate = ReferenceDate;
                PayrollList.Add(newItem);
            }

            var dataToReturn = mapper.Map<List<PayrollDetailsVM>>(data);
            dataToReturn.AddRange(PayrollList);


            //Save Reference End Date Data
            if (ReferenceDateData == null)
            {
                var referenceEndDateVM = new PayrollReferenceEndDateVM();
                referenceEndDateVM.ReferenceNum = ReferenceNum;
                referenceEndDateVM.EmployeeId = EmployeeId;
                referenceEndDateVM.RefEndDate = EndDate;
                var referenceEndDate = mapper.Map<PayrollReferenceEndDate>(referenceEndDateVM);
                _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate(referenceEndDate, userId);
                _fMSUnitOfWork.Save();
            }
            var toDeletePayroll = new List<PayrollDetailsVM>();
            var endDateYear = EndDate.Year;
            var endDateMonth = EndDate.Month;
            foreach (var payroll in dataToReturn)
            {
                var year = payroll.PayrollDate.Value.Year;
                var month = payroll.PayrollDate.Value.Month;
                if ((year == endDateYear && month > endDateMonth) || (year > endDateYear))
                {
                    toDeletePayroll.Add(payroll);
                }
            }
            dataToReturn = dataToReturn.Except(toDeletePayroll).ToList();

            return dataToReturn.OrderBy(x => x.PayrollDate).ToList();
        }

        public List<PayrollDetailsVM> SavePayrollDetailsData(List<PayrollDetailsVM> PayrollDetailsDataVM, int UserId)
        {
            var EmpId = PayrollDetailsDataVM[0].EmployeeId;
            var PayStartDate = PayrollDetailsDataVM[0].PayrollDate;
            var count = PayrollDetailsDataVM.Count();
            var PayEndDate = PayrollDetailsDataVM[count - 1].PayrollDate;
            bool IsSaved = false;
            var PayrollNewDetailsVM = new List<PayrollDetailsVM>();
            var PayrollDetailsData = mapper.Map<List<PayrollDetail>>(PayrollDetailsDataVM);
            foreach (var Payroll in PayrollDetailsData)
            {
                _fMSUnitOfWork.PayrollRepository.SavePayrollData(Payroll, UserId);
                _fMSUnitOfWork.Save();
                IsSaved = true;
            }
            if (IsSaved)
            {
                PayrollNewDetailsVM = mapper.Map<List<PayrollDetailsVM>>(_fMSUnitOfWork.PayrollDetailsRepository.GetAll(x => x.EmployeeId == EmpId && x.PayrollDate >= PayStartDate && x.PayrollDate <= PayEndDate));
            }
            return PayrollNewDetailsVM;
        }

        public List<BasicDetailsDataVM> SaveBasicPayData(List<BasicDetailsDataVM> BasicDetailsDataVM, int UserId)
        {
            int EmployeeId = BasicDetailsDataVM[0].EmployeeId;
            string ReferenceNum = BasicDetailsDataVM[0].ReferenceNum;
            bool IsSaved = false;
            var data = new List<BasicDetailsDataVM>();
            var BasicDetailsData = mapper.Map<List<BasicPayDetail>>(BasicDetailsDataVM);
            foreach (var Basic in BasicDetailsData)
            {
                _fMSUnitOfWork.PayrollRepository.SaveBasicData(Basic, UserId);
                _fMSUnitOfWork.Save();
                IsSaved = true;
            }
            if (IsSaved)
            {
                data = mapper.Map<List<BasicDetailsDataVM>>(_fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.EmployeeId == EmployeeId && x.IsActive == true && x.ReferenceNum == ReferenceNum));
            }
            return data;
        }

        public BasicEmployeeGridDataVM GetEmployeeGridData(int EmployeeId)
        {
            var valuePayrollVM = new BasicEmployeeGridDataVM();
            valuePayrollVM.BasicDetailsDataVal = mapper.Map<List<BasicDetailsDataVM>>(_fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.EmployeeId == EmployeeId && x.IsActive == true));
            valuePayrollVM.PayrollDetailsVal = mapper.Map<List<PayrollDetailsVM>>(_fMSUnitOfWork.PayrollDetailsRepository.GetAll(x => x.EmployeeId == EmployeeId));
            return valuePayrollVM;
        }

        public BasicEmployeeGridDataVM GetEmployeeViewGridData(int EmployeeId, string ReferenceNum)
        {
            bool IsDataAfterExist = false;
            var valuePayrollVM = new BasicEmployeeGridDataVM();
            valuePayrollVM.BasicDetailsDataVal = mapper.Map<List<BasicDetailsDataVM>>(_fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.ReferenceNum == ReferenceNum && x.IsActive == true).OrderBy(x => x.PayDateValue));

            var data = mapper.Map<List<PayrollDetailsVM>>(_fMSUnitOfWork.PayrollDetailsRepository.GetAll(x => x.ReferenceNum == ReferenceNum).OrderBy(x => x.PayrollDate));
            var basicData = mapper.Map<List<BasicDetailsDataVM>>(_fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));



            var ReferenceDateData = _fMSUnitOfWork.ReferenceEndDateRepository.GetByOptions(x => x.ReferenceNum == ReferenceNum);
            var EndDate = (DateTime)ReferenceDateData.RefEndDate;

            var PayrollList = new List<PayrollDetailsVM>();
            var FirstEntry = true;
            foreach (var basicItem in basicData)
            {
                var dateBDay = basicItem.PayDateValue.Value.Day;
                var dateBMonth = basicItem.PayDateValue.Value.Month;
                var dateBYear = basicItem.PayDateValue.Value.Year;
                for (var i = 0; i < data.Count(); i++)
                {
                    var newItem = new PayrollDetailsVM();
                    var datePDay = data[i].PayrollDate.Value.Day;
                    var datePMonth = data[i].PayrollDate.Value.Month;
                    var datePYear = data[i].PayrollDate.Value.Year;


                    if (i == 0 && dateBDay != 1 && FirstEntry)
                    {
                        var dateVal = basicItem.PayDateValue;
                        var DARateList = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= dateVal).ToList();
                        var DARateId = DARateList.Max(x => x.DARateId);
                        var DARateSix = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateId == DARateId).DARateSixth;
                        var DARateSeven = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateId == DARateId).DARateSeventh;
                        var datePMonthDays = DateTime.DaysInMonth(basicItem.PayDateValue.Value.Year, basicItem.PayDateValue.Value.Month);
                        var rateReduced1st = Math.Round(((decimal)((datePMonthDays - dateBDay) + 1) / (decimal)datePMonthDays), 4);

                        newItem.PayrollDate = basicItem.PayDateValue;
                        newItem.DARateSix = DARateSix;
                        newItem.DARateSeven = DARateSeven;
                        newItem.GPAmountSix = Math.Round((decimal)(basicItem.GPAmountSix * rateReduced1st), 0);
                        newItem.BasicPaySix = Math.Round((decimal)(basicItem.BasicSixPay * rateReduced1st), 0);
                        newItem.BasicPaySeven = Math.Round((decimal)(basicItem.BasicSevenPay * rateReduced1st), 0);

                        newItem.DAAmountSix = Math.Round((decimal)(((newItem.BasicPaySix + newItem.GPAmountSix) * newItem.DARateSix) / 100), 0);
                        newItem.GrossPaySix = Math.Round((decimal)(newItem.BasicPaySix + newItem.GPAmountSix + newItem.DAAmountSix), 0);
                        newItem.DAAmountSeven = Math.Round((decimal)((newItem.BasicPaySeven * newItem.DARateSeven) / 100), 0);
                        newItem.GrossPaySeven = Math.Round((decimal)(newItem.BasicPaySeven + newItem.DAAmountSeven), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySeven - newItem.GrossPaySix), 0);
                        newItem.CPFDeduction = Math.Round((decimal)(newItem.PayrollDate.Value.Year == 2016 ? ((newItem.GrossPayDifference * 80) / 100) : ((newItem.GrossPayDifference * 12) / 100)), 0);
                        newItem.NetBeforeTaxes = Math.Round((decimal)(newItem.GrossPayDifference - newItem.CPFDeduction), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = data[i].ReferenceDate;
                        PayrollList.Add(newItem);
                        FirstEntry = false;
                    }

                    else if (dateBMonth == datePMonth && dateBYear == datePYear && dateBDay != datePDay)
                    {
                        var datePMonthDays = DateTime.DaysInMonth(data[i].PayrollDate.Value.Year, data[i].PayrollDate.Value.Month);
                        var rateReduced1 = Math.Round(((decimal)dateBDay / (decimal)datePMonthDays), 4);
                        var rateReduced2 = Math.Round(((decimal)(datePMonthDays - dateBDay) / (decimal)datePMonthDays), 4);

                        data[i].DARateSix = data[i - 1].DARateSix;
                        data[i].DARateSeven = data[i - 1].DARateSeven;
                        data[i].GPAmountSix = Math.Round((decimal)(data[i].GPAmountSix * rateReduced1), 0);
                        data[i].BasicPaySix = Math.Round((decimal)(data[i].BasicPaySix * rateReduced1), 0);
                        data[i].BasicPaySeven = Math.Round((decimal)(data[i].BasicPaySeven * rateReduced1), 0);

                        data[i].DAAmountSix = Math.Round((decimal)(((data[i].BasicPaySix + data[i].GPAmountSix) * data[i].DARateSix) / 100), 0);
                        data[i].GrossPaySix = Math.Round((decimal)(data[i].BasicPaySix + data[i].GPAmountSix + data[i].DAAmountSix), 0);
                        data[i].DAAmountSeven = Math.Round((decimal)((data[i].BasicPaySeven * data[i].DARateSeven) / 100), 0);
                        data[i].GrossPaySeven = Math.Round((decimal)(data[i].BasicPaySeven + data[i].DAAmountSeven), 0);
                        data[i].GrossPayDifference = Math.Round((decimal)(data[i].GrossPaySeven - data[i].GrossPaySix), 0);
                        data[i].CPFDeduction = Math.Round((decimal)(data[i].PayrollDate.Value.Year == 2016 ? ((data[i].GrossPayDifference * 80) / 100) : ((data[i].GrossPayDifference * 12) / 100)), 0);
                        data[i].NetBeforeTaxes = Math.Round((decimal)(data[i].GrossPayDifference - data[i].CPFDeduction), 0);

                        newItem.PayrollDate = basicItem.PayDateValue.Value;
                        newItem.EmployeeId = EmployeeId;
                        if ((i + 1) == data.Count())
                        {
                            newItem.DARateSix = data[i-1].DARateSix;
                            newItem.DARateSeven = data[i-1].DARateSeven;
                            newItem.GPAmountSix = Math.Round((decimal)(basicItem.GPAmountSix * rateReduced2), 0);
                            newItem.BasicPaySix = Math.Round((decimal)(basicItem.BasicSixPay * rateReduced2), 0);
                            newItem.BasicPaySeven = Math.Round((decimal)(basicItem.BasicSevenPay * rateReduced2), 0);
                        }
                        else
                        {
                            newItem.DARateSix = data[i + 1].DARateSix;
                            newItem.DARateSeven = data[i + 1].DARateSeven;
                            newItem.GPAmountSix = Math.Round((decimal)(data[i + 1].GPAmountSix * rateReduced2), 0);
                            newItem.BasicPaySix = Math.Round((decimal)(data[i + 1].BasicPaySix * rateReduced2), 0);
                            newItem.BasicPaySeven = Math.Round((decimal)(data[i + 1].BasicPaySeven * rateReduced2), 0);
                        }

                        newItem.DAAmountSix = Math.Round((decimal)(((newItem.BasicPaySix + newItem.GPAmountSix) * newItem.DARateSix) / 100), 0);
                        newItem.GrossPaySix = Math.Round((decimal)(newItem.BasicPaySix + newItem.GPAmountSix + newItem.DAAmountSix), 0);
                        newItem.DAAmountSeven = Math.Round((decimal)((newItem.BasicPaySeven * newItem.DARateSeven) / 100), 0);
                        newItem.GrossPaySeven = Math.Round((decimal)(newItem.BasicPaySeven + newItem.DAAmountSeven), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySeven - newItem.GrossPaySix), 0);
                        newItem.CPFDeduction = Math.Round((decimal)(newItem.PayrollDate.Value.Year == 2016 ? ((newItem.GrossPayDifference * 80) / 100) : ((newItem.GrossPayDifference * 12) / 100)), 0);
                        newItem.NetBeforeTaxes = Math.Round((decimal)(newItem.GrossPayDifference - newItem.CPFDeduction), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = data[i].ReferenceDate;
                        PayrollList.Add(newItem);
                    }
                }
            }

            //End Date Basic Pay Grid Calculation
            if (data[data.Count - 1].PayrollDate != EndDate)
            {
                var DateLastDay = EndDate.Day;
                var dateLastMonthDays = DateTime.DaysInMonth(data[data.Count - 1].PayrollDate.Value.Year, data[data.Count - 1].PayrollDate.Value.Month);
                var rateReducedLast = Math.Round(((decimal)DateLastDay / (decimal)dateLastMonthDays), 4);
                data[data.Count - 1].GPAmountSix = Math.Round((decimal)(data[data.Count - 1].GPAmountSix * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySix = Math.Round((decimal)(data[data.Count - 1].BasicPaySix * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySeven = Math.Round((decimal)(data[data.Count - 1].BasicPaySeven * rateReducedLast), 0);

                data[data.Count - 1].DAAmountSix = Math.Round((decimal)(((data[data.Count - 1].BasicPaySix + data[data.Count - 1].GPAmountSix) * data[data.Count - 1].DARateSix) / 100), 0);
                data[data.Count - 1].GrossPaySix = Math.Round((decimal)(data[data.Count - 1].BasicPaySix + data[data.Count - 1].GPAmountSix + data[data.Count - 1].DAAmountSix), 0);
                data[data.Count - 1].DAAmountSeven = Math.Round((decimal)((data[data.Count - 1].BasicPaySeven * data[data.Count - 1].DARateSeven) / 100), 0);
                data[data.Count - 1].GrossPaySeven = Math.Round((decimal)(data[data.Count - 1].BasicPaySeven + data[data.Count - 1].DAAmountSeven), 0);
                data[data.Count - 1].GrossPayDifference = Math.Round((decimal)(data[data.Count - 1].GrossPaySeven - data[data.Count - 1].GrossPaySix), 0);
                data[data.Count - 1].CPFDeduction = Math.Round((decimal)(data[data.Count - 1].PayrollDate.Value.Year == 2016 ? ((data[data.Count - 1].GrossPayDifference * 80) / 100) : ((data[data.Count - 1].GrossPayDifference * 12) / 100)), 0);
                data[data.Count - 1].NetBeforeTaxes = Math.Round((decimal)(data[data.Count - 1].GrossPayDifference - data[data.Count - 1].CPFDeduction), 0);
            }

            var maxReferenceDate = _fMSUnitOfWork.ReferenceEndDateRepository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate < EndDate).Max(x => x.RefEndDate);
            if (maxReferenceDate != null && maxReferenceDate.Value.Day != 1 && maxReferenceDate < data[data.Count - 1].PayrollDate)
            {
                var maxBasicDate = _fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.PayDateValue <= maxReferenceDate && x.EmployeeId == EmployeeId).Max(x => x.PayDateValue);
                var BasicPayStart = _fMSUnitOfWork.BasicDetailsRepository.GetByOptions(x => x.PayDateValue == maxBasicDate && x.EmployeeId == EmployeeId);

                var maxDARateDate = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= maxReferenceDate).Max(x => x.DARateDate);
                var DARateStart = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateDate == maxDARateDate);

                var dateLMonthDays = DateTime.DaysInMonth(maxReferenceDate.Value.Year, maxReferenceDate.Value.Month);
                var rateReduced3 = Math.Round(((decimal)(dateLMonthDays - maxReferenceDate.Value.Day) / (decimal)dateLMonthDays), 4);

                var newItem = new PayrollDetailsVM();

                newItem.PayrollDate = maxReferenceDate.Value.AddDays(1);
                newItem.EmployeeId = EmployeeId;
                newItem.DARateSix = DARateStart.DARateSixth;
                newItem.DARateSeven = DARateStart.DARateSeventh;
                newItem.GPAmountSix = Math.Round((decimal)(BasicPayStart.GPAmountSix * rateReduced3), 0);
                newItem.BasicPaySix = Math.Round((decimal)(BasicPayStart.BasicSixPay * rateReduced3), 0);
                newItem.BasicPaySeven = Math.Round((decimal)(BasicPayStart.BasicSevenPay * rateReduced3), 0);

                newItem.DAAmountSix = Math.Round((decimal)(((newItem.BasicPaySix + newItem.GPAmountSix) * newItem.DARateSix) / 100), 0);
                newItem.GrossPaySix = Math.Round((decimal)(newItem.BasicPaySix + newItem.GPAmountSix + newItem.DAAmountSix), 0);
                newItem.DAAmountSeven = Math.Round((decimal)((newItem.BasicPaySeven * newItem.DARateSeven) / 100), 0);
                newItem.GrossPaySeven = Math.Round((decimal)(newItem.BasicPaySeven + newItem.DAAmountSeven), 0);
                newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySeven - newItem.GrossPaySix), 0);
                newItem.CPFDeduction = Math.Round((decimal)(newItem.PayrollDate.Value.Year == 2016 ? ((newItem.GrossPayDifference * 80) / 100) : ((newItem.GrossPayDifference * 12) / 100)), 0);
                newItem.NetBeforeTaxes = Math.Round((decimal)(newItem.GrossPayDifference - newItem.CPFDeduction), 0);
                newItem.ReferenceNum = ReferenceNum;
                newItem.ReferenceDate = data[0].ReferenceDate;
                PayrollList.Add(newItem);
            }

            var dataToReturn = mapper.Map<List<PayrollDetailsVM>>(data);
            dataToReturn.AddRange(PayrollList);

            var toDeletePayroll = new List<PayrollDetailsVM>();
            var endDateYear = EndDate.Year;
            var endDateMonth = EndDate.Month;
            foreach (var payroll in dataToReturn)
            {
                var year = payroll.PayrollDate.Value.Year;
                var month = payroll.PayrollDate.Value.Month;
                if ((year == endDateYear && month > endDateMonth) || (year > endDateYear))
                {
                    toDeletePayroll.Add(payroll);
                }
            }
            dataToReturn = dataToReturn.Except(toDeletePayroll).ToList();

            valuePayrollVM.PayrollDetailsVal = dataToReturn.OrderBy(x => x.PayrollDate).ToList();

            valuePayrollVM.PayrollReferenceEndDateVal = mapper.Map<PayrollReferenceEndDateVM>(_fMSUnitOfWork.ReferenceEndDateRepository.GetByOptions(x => x.ReferenceNum == ReferenceNum));
            var DateGreater = _fMSUnitOfWork.ReferenceEndDateRepository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate > valuePayrollVM.PayrollReferenceEndDateVal.RefEndDate).Min(x => x.RefEndDate);
            if (DateGreater != null)
                IsDataAfterExist = true;
            valuePayrollVM.IsDataAfterExist = IsDataAfterExist;

            return valuePayrollVM;
        }


        public List<ReferenceDataVM> GetReferenceNumberForEmployee(int EmployeeId)
        {
            var referenceDataList = new List<ReferenceDataVM>();
            var data = mapper.Map<List<string>>(_fMSUnitOfWork.PayrollRepository.GetAll(x => x.EmployeeId == EmployeeId).Select(x => x.ReferenceNum).Distinct());
            foreach (var refId in data)
            {
                var refData = new ReferenceDataVM();
                refData.ReferenceNumber = refId;
                refData.ReferenceStartDate = _fMSUnitOfWork.PayrollRepository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId).ToList().Min(x => x.PayrollDate);
                var dataval = _fMSUnitOfWork.ReferenceEndDateRepository.GetByOptions(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId);
                if (dataval != null)
                    refData.ReferenceEndDate = dataval.RefEndDate;
                refData.ReferenceDate = _fMSUnitOfWork.PayrollRepository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId).ToList().Select(x => x.ReferenceDate).First();
                referenceDataList.Add(refData);
            }
            referenceDataList = referenceDataList.OrderBy(x => x.ReferenceEndDate).ToList();

            for (var i = 0; i < referenceDataList.Count(); i++)
            {
                if (i != 0 && referenceDataList[i - 1].ReferenceEndDate.Value.AddMonths(1) != referenceDataList[i].ReferenceStartDate)
                {
                    referenceDataList[i].ReferenceStartDate = referenceDataList[i - 1].ReferenceEndDate.Value.AddDays(1);
                }
            }
            return referenceDataList.OrderBy(x => x.ReferenceEndDate).ToList();
        }

        public EmployeeDetailsVM GetEmployeeDetailsById(int EmployeeId)
        {
            //var EmployeeVM = new EmployeeDetailsVM();
            //var Employee = _fMSUnitOfWork.EmployeeDetailsRepository.GetByOptions(x => x.EMP_ID == EmployeeId);
            //EmployeeVM.EMP_ID = Convert.ToInt32(Employee.EMP_ID);
            //EmployeeVM.EMP_FULLNAME = Employee.EMP_NAME;
            //EmployeeVM.DEPT_NAME = Employee.DEPT_NAME;
            //EmployeeVM.DESIGNATION = Employee.DESIGNATION;
            //EmployeeVM.PANNO = Employee.PANNO;
            //EmployeeVM.ADVANCE = (decimal)Employee.ADVANCE;
            //EmployeeVM.INCOMETAX = Employee.INCOMETAX == null ? 0 : (decimal)Employee.INCOMETAX;

            var EmployeeVM = new EmployeeDetailsVM();
            var Employee = _fMSUnitOfWork.DbEntityContext.Set<EmployeeMaster>().FirstOrDefault(x => x.EmployeeId == EmployeeId);
            EmployeeVM.EMP_ID = Employee.EmployeeId;
            EmployeeVM.EMP_FULLNAME = Employee.EmployeeName;
            EmployeeVM.DEPT_NAME = Employee.Department;
            EmployeeVM.DESIGNATION = Employee.Designation;
            EmployeeVM.PANNO = Employee.PanNo;
            EmployeeVM.ADVANCE = (decimal)Employee.Advance;
            EmployeeVM.INCOMETAX = Employee.IncomeTax == null ? 0 : (decimal)Employee.IncomeTax;
            return EmployeeVM;
        }

        public List<BasicDetailsDataVM> LockPayrollData(int EmployeeId, string ReferenceNum, int usearId)
        {
            var data = _fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum).ToList();
            foreach (var item in data)
            {
                item.IsLocked = true;
                _fMSUnitOfWork.PayrollRepository.SaveBasicData(item, usearId);
                _fMSUnitOfWork.Save();
            }
            return mapper.Map<List<BasicDetailsDataVM>>(_fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));
        }

        public bool CheckRefNumDuplicacy(string ReferenceNum)
        {
            var IsDuplicate = false;
            var data = _fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.ReferenceNum == ReferenceNum).ToList();
            if (data.Count > 0)
                IsDuplicate = true;
            return IsDuplicate;
        }

        public void UpdateReferenceData(ReferenceEditDataVM refernceEditData, int usearId)
        {
            var basicPayByReferenceNum = _fMSUnitOfWork.BasicDetailsRepository.GetAll(x => x.ReferenceNum == refernceEditData.OldReferenceNum).ToList();
            foreach (var basic in basicPayByReferenceNum)
            {
                basic.ReferenceNum = refernceEditData.NewReferenceNum;
                _fMSUnitOfWork.PayrollRepository.SaveBasicData(basic, usearId);
            }

            var basicPayrollByReferenceNum = _fMSUnitOfWork.PayrollDetailsRepository.GetAll(x => x.ReferenceNum == refernceEditData.OldReferenceNum).ToList();
            foreach (var basicPayroll in basicPayrollByReferenceNum)
            {
                basicPayroll.ReferenceNum = refernceEditData.NewReferenceNum;
                basicPayroll.ReferenceDate = refernceEditData.ReferenceDate;
                _fMSUnitOfWork.PayrollRepository.SavePayrollData(basicPayroll, usearId);
            }

            var referenceNumTableData = _fMSUnitOfWork.ReferenceEndDateRepository.GetByOptions(x => x.ReferenceNum == refernceEditData.OldReferenceNum);
            if (referenceNumTableData != null)
                referenceNumTableData.ReferenceNum = refernceEditData.NewReferenceNum;
            _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate(referenceNumTableData, usearId);

            _fMSUnitOfWork.Save();

        }

        public void SaveEmployeeIncomeTax(EmpIncomeTaxVM empIncomeTaxVM, int UsearId)
        {
            //var EmployeeDetail = _fMSUnitOfWork.EmployeeDetailsRepository.GetByOptions(e => e.EMP_ID == empIncomeTaxVM.EmployeeId);
            //if(EmployeeDetail != null && EmployeeDetail.INCOMETAX != empIncomeTaxVM.EmpIncomeTax)
            //{
            //    EmployeeDetail.INCOMETAX = empIncomeTaxVM.EmpIncomeTax;
            //    _fMSUnitOfWork.PayrollRepository.SaveEmployeeIncomeTax(EmployeeDetail, UsearId);
            //    _fMSUnitOfWork.Save();
            //}

            var EmployeeDetail = _fMSUnitOfWork.DbEntityContext.Set<EmployeeMaster>().FirstOrDefault(e => e.EmployeeId == empIncomeTaxVM.EmployeeId);
            if (EmployeeDetail != null && EmployeeDetail.IncomeTax != empIncomeTaxVM.EmpIncomeTax)
            {
                EmployeeDetail.IncomeTax = empIncomeTaxVM.EmpIncomeTax;
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
        }

        #region Payroll Arrears 6-6
        public bool CheckRefNumDuplicacy66(string ReferenceNum)
        {
            var IsDuplicate = false;
            var data = _fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.ReferenceNum == ReferenceNum).ToList();
            if (data.Count > 0)
                IsDuplicate = true;
            return IsDuplicate;
        }

        public List<BasicDetailsData66VM> SaveBasicPayData66(List<BasicDetailsData66VM> BasicDetailsDataVM, int UserId)
        {
            int EmployeeId = (int)BasicDetailsDataVM[0].EmployeeId;
            string ReferenceNum = BasicDetailsDataVM[0].ReferenceNum;
            bool IsSaved = false;
            var data = new List<BasicDetailsData66VM>();
            var BasicDetailsData = mapper.Map<List<BasicPayDetails66>>(BasicDetailsDataVM);
            foreach (var Basic in BasicDetailsData)
            {
                _fMSUnitOfWork.PayrollRepository.SaveBasicData66(Basic, UserId);
                _fMSUnitOfWork.Save();
                IsSaved = true;
            }
            if (IsSaved)
            {
                data = mapper.Map<List<BasicDetailsData66VM>>(_fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.IsActive == true && x.ReferenceNum == ReferenceNum));
            }
            return data;
        }

        public List<PayrollDetails66VM> Callusp_AddPayrollDetails66(PayrollSaveDataVM payrollSaveVM, int userId)
        {
            DateTime EndDate = payrollSaveVM.EndDate;
            int EmployeeId = payrollSaveVM.EmployeeId;
            string ReferenceNum = payrollSaveVM.ReferenceNum;
            DateTime ReferenceDate = (DateTime)payrollSaveVM.ReferenceDate;

            //Save Grid Data for First OF Every Month
            object[] parameters = { EndDate, EmployeeId, ReferenceNum, ReferenceDate };
            string spQuery = "[FMS].[usp_AddPayrollDetails66] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USP_AddPayrollDetails66_Repository.ExecuteQuery(spQuery, parameters).ToList();
            var basicData = mapper.Map<List<BasicDetailsData66VM>>(_fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));

            var ReferenceDateData = _fMSUnitOfWork.ReferenceEndDate66Repository.GetByOptions(x => x.ReferenceNum == ReferenceNum);
            if (ReferenceDateData != null)
            {

                ReferenceDateData.RefEndDate = EndDate;
                _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate66(ReferenceDateData, userId);
                _fMSUnitOfWork.Save();
                EndDate = (DateTime)ReferenceDateData.RefEndDate;
            }

            var PayrollList = new List<PayrollDetails66VM>();
            var FirstEntry = true;
            foreach (var basicItem in basicData)
            {
                var dateBDay = basicItem.PayDateValue.Value.Day;
                var dateBMonth = basicItem.PayDateValue.Value.Month;
                var dateBYear = basicItem.PayDateValue.Value.Year;
                for (var i = 0; i < data.Count(); i++)
                {
                    var newItem = new PayrollDetails66VM();
                    var datePDay = data[i].PayrollDate.Value.Day;
                    var datePMonth = data[i].PayrollDate.Value.Month;
                    var datePYear = data[i].PayrollDate.Value.Year;

                    if(i == 0 && dateBDay != 1 && FirstEntry)
                    {
                        var dateVal = basicItem.PayDateValue;
                        var DARateList = _fMSUnitOfWork.DARateMaster66Repository.GetAll(x => x.DARateDate <= dateVal).ToList();
                        var DARateId = DARateList.Max(x => x.DARateId);
                        var DARate = _fMSUnitOfWork.DARateMaster66Repository.GetByOptions(x => x.DARateId == DARateId).DARate;
                        var datePMonthDays = DateTime.DaysInMonth(basicItem.PayDateValue.Value.Year, basicItem.PayDateValue.Value.Month);
                        var rateReduced1st = Math.Round(((decimal)((datePMonthDays - dateBDay) + 1) / (decimal)datePMonthDays), 4);

                        newItem.PayrollDate = basicItem.PayDateValue;
                        newItem.DARateSixDr = DARate;
                        newItem.DARateSixDu = DARate;
                        newItem.GPAmountSixDr = Math.Round((decimal)(basicItem.GPAmountDr * rateReduced1st), 0);
                        newItem.GPAmountSixDu = Math.Round((decimal)(basicItem.GPAmountDu * rateReduced1st), 0);
                        newItem.BasicPaySixDr = Math.Round((decimal)(basicItem.BasicSixPayDr * rateReduced1st), 0);
                        newItem.BasicPaySixDu = Math.Round((decimal)(basicItem.BasicSixPayDu * rateReduced1st), 0);
                        newItem.HRAAmountSixDr = Math.Round((decimal)(basicItem.HRAAmountDr * rateReduced1st), 0);
                        newItem.HRAAmountSixDu = Math.Round((decimal)(basicItem.HRAAmountDu * rateReduced1st), 0);
                        newItem.CCAAmountSixDr = Math.Round((decimal)(basicItem.CCAAmountDr * rateReduced1st), 0);
                        newItem.CCAAmountSixDu = Math.Round((decimal)(basicItem.CCAAmountDu * rateReduced1st), 0);

                        newItem.GrossPaySixDr = Math.Round((decimal)(newItem.BasicPaySixDr + newItem.GPAmountSixDr + newItem.HRAAmountSixDr + newItem.CCAAmountSixDr + (((newItem.BasicPaySixDr + newItem.GPAmountSixDr) * newItem.DARateSixDr) / 100)), 0);
                        newItem.GrossPaySixDu = Math.Round((decimal)(newItem.BasicPaySixDu + newItem.GPAmountSixDu + newItem.HRAAmountSixDu + newItem.CCAAmountSixDu + (((newItem.BasicPaySixDu + newItem.GPAmountSixDu) * newItem.DARateSixDu) / 100)), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySixDu - newItem.GrossPaySixDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = ReferenceDate;
                        PayrollList.Add(newItem);
                        FirstEntry = false;
                    }

                    else if (dateBMonth == datePMonth && dateBYear == datePYear && dateBDay != datePDay)
                    {
                        var datePMonthDays = DateTime.DaysInMonth(data[i].PayrollDate.Value.Year, data[i].PayrollDate.Value.Month);
                        var rateReduced1 = Math.Round(((decimal)dateBDay / (decimal)datePMonthDays), 4);
                        var rateReduced2 = Math.Round(((decimal)(datePMonthDays - dateBDay) / (decimal)datePMonthDays), 4);

                        data[i].DARateSixDr = data[i - 1].DARateSixDr;
                        data[i].DARateSixDu = data[i - 1].DARateSixDu;
                        data[i].GPAmountSixDr = Math.Round((decimal)(data[i].GPAmountSixDr * rateReduced1), 0);
                        data[i].GPAmountSixDu = Math.Round((decimal)(data[i].GPAmountSixDu * rateReduced1), 0);
                        data[i].BasicPaySixDr = Math.Round((decimal)(data[i].BasicPaySixDr * rateReduced1), 0);
                        data[i].BasicPaySixDu = Math.Round((decimal)(data[i].BasicPaySixDu * rateReduced1), 0);
                        data[i].HRAAmountSixDr = Math.Round((decimal)(data[i].HRAAmountSixDr * rateReduced1), 0);
                        data[i].HRAAmountSixDu = Math.Round((decimal)(data[i].HRAAmountSixDu * rateReduced1), 0);
                        data[i].CCAAmountSixDr = Math.Round((decimal)(data[i].CCAAmountSixDr * rateReduced1), 0);
                        data[i].CCAAmountSixDu = Math.Round((decimal)(data[i].CCAAmountSixDu * rateReduced1), 0);

                        data[i].GrossPaySixDr = Math.Round((decimal)(data[i].BasicPaySixDr + data[i].GPAmountSixDr + data[i].HRAAmountSixDr + data[i].CCAAmountSixDr + (((data[i].BasicPaySixDr + data[i].GPAmountSixDr) * data[i].DARateSixDr) / 100)), 0);
                        data[i].GrossPaySixDu = Math.Round((decimal)(data[i].BasicPaySixDu + data[i].GPAmountSixDu + data[i].HRAAmountSixDu + data[i].CCAAmountSixDu + (((data[i].BasicPaySixDu + data[i].GPAmountSixDu) * data[i].DARateSixDu) / 100)), 0);
                        data[i].GrossPayDifference = Math.Round((decimal)(data[i].GrossPaySixDu - data[i].GrossPaySixDr), 0);

                        newItem.PayrollDate = basicItem.PayDateValue.Value;
                        newItem.EmployeeId = EmployeeId;
                        if ((i + 1) == data.Count())
                        {
                            newItem.DARateSixDr = data[i - 1].DARateSixDr;
                            newItem.DARateSixDu = data[i - 1].DARateSixDu;
                            newItem.GPAmountSixDr = Math.Round((decimal)(basicItem.GPAmountDr * rateReduced2), 0);
                            newItem.GPAmountSixDu = Math.Round((decimal)(basicItem.GPAmountDu * rateReduced2), 0);
                            newItem.BasicPaySixDr = Math.Round((decimal)(basicItem.BasicSixPayDr * rateReduced2), 0);
                            newItem.BasicPaySixDu = Math.Round((decimal)(basicItem.BasicSixPayDu * rateReduced2), 0);
                            newItem.HRAAmountSixDr = Math.Round((decimal)(basicItem.HRAAmountDr * rateReduced2), 0);
                            newItem.HRAAmountSixDu = Math.Round((decimal)(basicItem.HRAAmountDu * rateReduced2), 0);
                            newItem.CCAAmountSixDr = Math.Round((decimal)(basicItem.CCAAmountDr * rateReduced2), 0);
                            newItem.CCAAmountSixDu = Math.Round((decimal)(basicItem.CCAAmountDu * rateReduced2), 0);
                        }
                        else
                        {
                            newItem.DARateSixDr = data[i + 1].DARateSixDr;
                            newItem.DARateSixDu = data[i + 1].DARateSixDu;
                            newItem.GPAmountSixDr = Math.Round((decimal)(data[i + 1].GPAmountSixDr * rateReduced2), 0);
                            newItem.GPAmountSixDu = Math.Round((decimal)(data[i + 1].GPAmountSixDu * rateReduced2), 0);
                            newItem.BasicPaySixDr = Math.Round((decimal)(data[i + 1].BasicPaySixDr * rateReduced2), 0);
                            newItem.BasicPaySixDu = Math.Round((decimal)(data[i + 1].BasicPaySixDu * rateReduced2), 0);
                            newItem.HRAAmountSixDr = Math.Round((decimal)(data[i + 1].HRAAmountSixDr * rateReduced2), 0);
                            newItem.HRAAmountSixDu = Math.Round((decimal)(data[i + 1].HRAAmountSixDu * rateReduced2), 0);
                            newItem.CCAAmountSixDr = Math.Round((decimal)(data[i + 1].CCAAmountSixDr * rateReduced2), 0);
                            newItem.CCAAmountSixDu = Math.Round((decimal)(data[i + 1].CCAAmountSixDu * rateReduced2), 0);
                        }

                        newItem.GrossPaySixDr = Math.Round((decimal)(newItem.BasicPaySixDr + newItem.GPAmountSixDr + newItem.HRAAmountSixDr + newItem.CCAAmountSixDr + (((newItem.BasicPaySixDr + newItem.GPAmountSixDr) * newItem.DARateSixDr) / 100)), 0);
                        newItem.GrossPaySixDu = Math.Round((decimal)(newItem.BasicPaySixDu + newItem.GPAmountSixDu + newItem.HRAAmountSixDu + newItem.CCAAmountSixDu + (((newItem.BasicPaySixDu + newItem.GPAmountSixDu) * newItem.DARateSixDu) / 100)), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySixDu - newItem.GrossPaySixDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = ReferenceDate;
                        PayrollList.Add(newItem);
                    }
                }
            }

            //End Date Basic Pay Grid Calculation
            if (data[data.Count - 1].PayrollDate != EndDate)
            {
                var DateLastDay = EndDate.Day;
                var dateLastMonthDays = DateTime.DaysInMonth(data[data.Count - 1].PayrollDate.Value.Year, data[data.Count - 1].PayrollDate.Value.Month);
                var rateReducedLast = Math.Round(((decimal)DateLastDay / (decimal)dateLastMonthDays), 4);
                data[data.Count - 1].GPAmountSixDr = Math.Round((decimal)(data[data.Count - 1].GPAmountSixDr * rateReducedLast), 0);
                data[data.Count - 1].GPAmountSixDu = Math.Round((decimal)(data[data.Count - 1].GPAmountSixDu * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySixDr = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDr * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySixDu = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDu * rateReducedLast), 0);
                data[data.Count - 1].HRAAmountSixDr = Math.Round((decimal)(data[data.Count - 1].HRAAmountSixDr * rateReducedLast), 0);
                data[data.Count - 1].HRAAmountSixDu = Math.Round((decimal)(data[data.Count - 1].HRAAmountSixDu * rateReducedLast), 0);
                data[data.Count - 1].CCAAmountSixDr = Math.Round((decimal)(data[data.Count - 1].CCAAmountSixDr * rateReducedLast), 0);
                data[data.Count - 1].CCAAmountSixDu = Math.Round((decimal)(data[data.Count - 1].CCAAmountSixDu * rateReducedLast), 0);
                
                data[data.Count - 1].GrossPaySixDr = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDr + data[data.Count - 1].GPAmountSixDr + data[data.Count - 1].HRAAmountSixDr + data[data.Count - 1].CCAAmountSixDr + (((data[data.Count - 1].BasicPaySixDr + data[data.Count - 1].GPAmountSixDr) * data[data.Count - 1].DARateSixDr) / 100)), 0);
                data[data.Count - 1].GrossPaySixDu = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDu + data[data.Count - 1].GPAmountSixDu + data[data.Count - 1].HRAAmountSixDu + data[data.Count - 1].CCAAmountSixDu + (((data[data.Count - 1].BasicPaySixDu + data[data.Count - 1].GPAmountSixDu) * data[data.Count - 1].DARateSixDu) / 100)), 0);
                data[data.Count - 1].GrossPayDifference = Math.Round((decimal)(data[data.Count - 1].GrossPaySixDu - data[data.Count - 1].GrossPaySixDr), 0);
            }

            var maxReferenceDate = _fMSUnitOfWork.ReferenceEndDate66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate < EndDate).Max(x => x.RefEndDate);
            if (maxReferenceDate != null && maxReferenceDate.Value.Day != 1 && maxReferenceDate < data[data.Count - 1].PayrollDate)
            {
                var maxBasicDate = _fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.PayDateValue <= maxReferenceDate && x.EmployeeId == EmployeeId).Max(x => x.PayDateValue);
                var BasicPayStart = _fMSUnitOfWork.BasicDetails66Repository.GetByOptions(x => x.PayDateValue == maxBasicDate && x.EmployeeId == EmployeeId);

                var maxDARateDate = _fMSUnitOfWork.DARateMaster66Repository.GetAll(x => x.DARateDate <= maxReferenceDate).Max(x => x.DARateDate);
                var DARateStart = _fMSUnitOfWork.DARateMaster66Repository.GetByOptions(x => x.DARateDate == maxDARateDate);

                var dateLMonthDays = DateTime.DaysInMonth(maxReferenceDate.Value.Year, maxReferenceDate.Value.Month);
                var rateReduced3 = Math.Round(((decimal)(dateLMonthDays - maxReferenceDate.Value.Day) / (decimal)dateLMonthDays), 4);

                var newItem = new PayrollDetails66VM();

                newItem.PayrollDate = maxReferenceDate.Value.AddDays(1);
                newItem.EmployeeId = EmployeeId;


                newItem.DARateSixDr = DARateStart.DARate;
                newItem.DARateSixDu = DARateStart.DARate;
                newItem.GPAmountSixDr = Math.Round((decimal)(BasicPayStart.GPAmountDr * rateReduced3), 0);
                newItem.GPAmountSixDu = Math.Round((decimal)(BasicPayStart.GPAmountDu * rateReduced3), 0);
                newItem.BasicPaySixDr = Math.Round((decimal)(BasicPayStart.BasicSixPayDr * rateReduced3), 0);
                newItem.BasicPaySixDu = Math.Round((decimal)(BasicPayStart.BasicSixPayDu * rateReduced3), 0);
                newItem.HRAAmountSixDr = Math.Round((decimal)(BasicPayStart.HRAAmountDr * rateReduced3), 0);
                newItem.HRAAmountSixDu = Math.Round((decimal)(BasicPayStart.HRAAmountDu * rateReduced3), 0);
                newItem.CCAAmountSixDr = Math.Round((decimal)(BasicPayStart.CCAAmountDr * rateReduced3), 0);
                newItem.CCAAmountSixDu = Math.Round((decimal)(BasicPayStart.CCAAmountDu * rateReduced3), 0);

                newItem.GrossPaySixDr = Math.Round((decimal)(newItem.BasicPaySixDr + newItem.GPAmountSixDr + newItem.HRAAmountSixDr + newItem.CCAAmountSixDr + (((newItem.BasicPaySixDr + newItem.GPAmountSixDr) * newItem.DARateSixDr) / 100)), 0);
                newItem.GrossPaySixDu = Math.Round((decimal)(newItem.BasicPaySixDu + newItem.GPAmountSixDu + newItem.HRAAmountSixDu + newItem.CCAAmountSixDu + (((newItem.BasicPaySixDu + newItem.GPAmountSixDu) * newItem.DARateSixDu) / 100)), 0);
                newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySixDu - newItem.GrossPaySixDr), 0);
                newItem.ReferenceNum = ReferenceNum;
                newItem.ReferenceDate = ReferenceDate;
                PayrollList.Add(newItem);
            }

            var dataToReturn = mapper.Map<List<PayrollDetails66VM>>(data);
            dataToReturn.AddRange(PayrollList);


            //Save Reference End Date Data
            if (ReferenceDateData == null)
            {
                var referenceEndDateVM = new PayrollReferenceEndDateVM();
                referenceEndDateVM.ReferenceNum = ReferenceNum;
                referenceEndDateVM.EmployeeId = EmployeeId;
                referenceEndDateVM.RefEndDate = EndDate;
                var referenceEndDate = mapper.Map<PayrollReferenceEndDate66>(referenceEndDateVM);
                _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate66(referenceEndDate, userId);
                _fMSUnitOfWork.Save();
            }
            var toDeletePayroll = new List<PayrollDetails66VM>();
            var endDateYear = EndDate.Year;
            var endDateMonth = EndDate.Month;
            foreach (var payroll in dataToReturn)
            {
                var year = payroll.PayrollDate.Value.Year;
                var month = payroll.PayrollDate.Value.Month;
                if ((year == endDateYear && month > endDateMonth) || (year > endDateYear))
                {
                    toDeletePayroll.Add(payroll);
                }
            }
            dataToReturn = dataToReturn.Except(toDeletePayroll).ToList();

            return dataToReturn.OrderBy(x => x.PayrollDate).ToList();
        }

        public void UpdateReferenceData66(ReferenceEditDataVM refernceEditData, int usearId)
        {
            var basicPayByReferenceNum = _fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.ReferenceNum == refernceEditData.OldReferenceNum).ToList();
            foreach (var basic in basicPayByReferenceNum)
            {
                basic.ReferenceNum = refernceEditData.NewReferenceNum;
                _fMSUnitOfWork.PayrollRepository.SaveBasicData66(basic, usearId);
            }

            var basicPayrollByReferenceNum = _fMSUnitOfWork.PayrollDetails66Repository.GetAll(x => x.ReferenceNum == refernceEditData.OldReferenceNum).ToList();
            foreach (var basicPayroll in basicPayrollByReferenceNum)
            {
                basicPayroll.ReferenceNum = refernceEditData.NewReferenceNum;
                basicPayroll.ReferenceDate = refernceEditData.ReferenceDate;
                _fMSUnitOfWork.PayrollRepository.SavePayrollData66(basicPayroll, usearId);
            }

            var referenceNumTableData = _fMSUnitOfWork.ReferenceEndDate66Repository.GetByOptions(x => x.ReferenceNum == refernceEditData.OldReferenceNum);
            if (referenceNumTableData != null)
                referenceNumTableData.ReferenceNum = refernceEditData.NewReferenceNum;
            _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate66(referenceNumTableData, usearId);

            _fMSUnitOfWork.Save();

        }

        public List<ReferenceDataVM> GetReferenceNumberForEmployee66(int EmployeeId)
        {
            var referenceDataList = new List<ReferenceDataVM>();
            var data = mapper.Map<List<string>>(_fMSUnitOfWork.PayrollDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId).Select(x => x.ReferenceNum).Distinct());
            foreach (var refId in data)
            {
                var refData = new ReferenceDataVM();
                refData.ReferenceNumber = refId;
                refData.ReferenceStartDate = _fMSUnitOfWork.PayrollDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId).ToList().Min(x => x.PayrollDate);
                var dataval = _fMSUnitOfWork.ReferenceEndDate66Repository.GetByOptions(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId);
                if (dataval != null)
                    refData.ReferenceEndDate = dataval.RefEndDate;
                refData.ReferenceDate = _fMSUnitOfWork.PayrollDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId).ToList().Select(x => x.ReferenceDate).First();
                referenceDataList.Add(refData);
            }
            referenceDataList = referenceDataList.OrderBy(x => x.ReferenceEndDate).ToList();

            for (var i = 0; i < referenceDataList.Count(); i++)
            {
                if (i != 0 && referenceDataList[i - 1].ReferenceEndDate.Value.AddMonths(1) != referenceDataList[i].ReferenceStartDate)
                {
                    referenceDataList[i].ReferenceStartDate = referenceDataList[i - 1].ReferenceEndDate.Value.AddDays(1);
                }
            }
            return referenceDataList.OrderBy(x => x.ReferenceEndDate).ToList();
        }

        public List<BasicDetailsData66VM> LockPayrollData66(int EmployeeId, string ReferenceNum, int usearId)
        {
            var data = _fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum).ToList();
            foreach (var item in data)
            {
                item.IsLocked = true;
                _fMSUnitOfWork.PayrollRepository.SaveBasicData66(item, usearId);
                _fMSUnitOfWork.Save();
            }
            return mapper.Map<List<BasicDetailsData66VM>>(_fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));
        }

        public BasicEmployeeGridData66VM GetEmployeeViewGridData66(int EmployeeId, string ReferenceNum)
        {
            bool IsDataAfterExist = false;
            var valuePayrollVM = new BasicEmployeeGridData66VM();
            valuePayrollVM.BasicDetailsDataVal = mapper.Map<List<BasicDetailsData66VM>>(_fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.ReferenceNum == ReferenceNum && x.IsActive == true).OrderBy(x => x.PayDateValue));

            var data = mapper.Map<List<PayrollDetails66VM>>(_fMSUnitOfWork.PayrollDetails66Repository.GetAll(x => x.ReferenceNum == ReferenceNum).OrderBy(x => x.PayrollDate));
            var basicData = mapper.Map<List<BasicDetailsData66VM>>(_fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));



            var ReferenceDateData = _fMSUnitOfWork.ReferenceEndDate66Repository.GetByOptions(x => x.ReferenceNum == ReferenceNum);
            var EndDate = (DateTime)ReferenceDateData.RefEndDate;

            var PayrollList = new List<PayrollDetails66VM>();
            var FirstEntry = true;
            foreach (var basicItem in basicData)
            {
                var dateBDay = basicItem.PayDateValue.Value.Day;
                var dateBMonth = basicItem.PayDateValue.Value.Month;
                var dateBYear = basicItem.PayDateValue.Value.Year;
                for (var i = 0; i < data.Count(); i++)
                {
                    var newItem = new PayrollDetails66VM();
                    var datePDay = data[i].PayrollDate.Value.Day;
                    var datePMonth = data[i].PayrollDate.Value.Month;
                    var datePYear = data[i].PayrollDate.Value.Year;

                    if (i == 0 && dateBDay != 1 && FirstEntry)
                    {
                        var dateVal = basicItem.PayDateValue;
                        var DARateList = _fMSUnitOfWork.DARateMaster66Repository.GetAll(x => x.DARateDate <= dateVal).ToList();
                        var DARateId = DARateList.Max(x => x.DARateId);
                        var DARate = _fMSUnitOfWork.DARateMaster66Repository.GetByOptions(x => x.DARateId == DARateId).DARate;
                        var datePMonthDays = DateTime.DaysInMonth(basicItem.PayDateValue.Value.Year, basicItem.PayDateValue.Value.Month);
                        var rateReduced1st = Math.Round(((decimal)((datePMonthDays - dateBDay) + 1) / (decimal)datePMonthDays), 4);

                        newItem.PayrollDate = basicItem.PayDateValue;
                        newItem.DARateSixDr = DARate;
                        newItem.DARateSixDu = DARate;
                        newItem.GPAmountSixDr = Math.Round((decimal)(basicItem.GPAmountDr * rateReduced1st), 0);
                        newItem.GPAmountSixDu = Math.Round((decimal)(basicItem.GPAmountDu * rateReduced1st), 0);
                        newItem.BasicPaySixDr = Math.Round((decimal)(basicItem.BasicSixPayDr * rateReduced1st), 0);
                        newItem.BasicPaySixDu = Math.Round((decimal)(basicItem.BasicSixPayDu * rateReduced1st), 0);
                        newItem.HRAAmountSixDr = Math.Round((decimal)(basicItem.HRAAmountDr * rateReduced1st), 0);
                        newItem.HRAAmountSixDu = Math.Round((decimal)(basicItem.HRAAmountDu * rateReduced1st), 0);
                        newItem.CCAAmountSixDr = Math.Round((decimal)(basicItem.CCAAmountDr * rateReduced1st), 0);
                        newItem.CCAAmountSixDu = Math.Round((decimal)(basicItem.CCAAmountDu * rateReduced1st), 0);

                        newItem.GrossPaySixDr = Math.Round((decimal)(newItem.BasicPaySixDr + newItem.GPAmountSixDr + newItem.HRAAmountSixDr + newItem.CCAAmountSixDr + (((newItem.BasicPaySixDr + newItem.GPAmountSixDr) * newItem.DARateSixDr) / 100)), 0);
                        newItem.GrossPaySixDu = Math.Round((decimal)(newItem.BasicPaySixDu + newItem.GPAmountSixDu + newItem.HRAAmountSixDu + newItem.CCAAmountSixDu + (((newItem.BasicPaySixDu + newItem.GPAmountSixDu) * newItem.DARateSixDu) / 100)), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySixDu - newItem.GrossPaySixDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = data[i].ReferenceDate;
                        PayrollList.Add(newItem);
                        FirstEntry = false;
                    }

                    else if (dateBMonth == datePMonth && dateBYear == datePYear && dateBDay != datePDay)
                    {
                        var datePMonthDays = DateTime.DaysInMonth(data[i].PayrollDate.Value.Year, data[i].PayrollDate.Value.Month);
                        var rateReduced1 = Math.Round(((decimal)dateBDay / (decimal)datePMonthDays), 4);
                        var rateReduced2 = Math.Round(((decimal)(datePMonthDays - dateBDay) / (decimal)datePMonthDays), 4);

                        data[i].DARateSixDr = data[i - 1].DARateSixDr;
                        data[i].DARateSixDu = data[i - 1].DARateSixDu;
                        data[i].GPAmountSixDr = Math.Round((decimal)(data[i].GPAmountSixDr * rateReduced1), 0);
                        data[i].GPAmountSixDu = Math.Round((decimal)(data[i].GPAmountSixDu * rateReduced1), 0);
                        data[i].BasicPaySixDr = Math.Round((decimal)(data[i].BasicPaySixDr * rateReduced1), 0);
                        data[i].BasicPaySixDu = Math.Round((decimal)(data[i].BasicPaySixDu * rateReduced1), 0);
                        data[i].HRAAmountSixDr = Math.Round((decimal)(data[i].HRAAmountSixDr * rateReduced1), 0);
                        data[i].HRAAmountSixDu = Math.Round((decimal)(data[i].HRAAmountSixDu * rateReduced1), 0);
                        data[i].CCAAmountSixDr = Math.Round((decimal)(data[i].CCAAmountSixDr * rateReduced1), 0);
                        data[i].CCAAmountSixDu = Math.Round((decimal)(data[i].CCAAmountSixDu * rateReduced1), 0);

                        data[i].GrossPaySixDr = Math.Round((decimal)(data[i].BasicPaySixDr + data[i].GPAmountSixDr + data[i].HRAAmountSixDr + data[i].CCAAmountSixDr + (((data[i].BasicPaySixDr + data[i].GPAmountSixDr) * data[i].DARateSixDr) / 100)), 0);
                        data[i].GrossPaySixDu = Math.Round((decimal)(data[i].BasicPaySixDu + data[i].GPAmountSixDu + data[i].HRAAmountSixDu + data[i].CCAAmountSixDu + (((data[i].BasicPaySixDu + data[i].GPAmountSixDu) * data[i].DARateSixDu) / 100)), 0);
                        data[i].GrossPayDifference = Math.Round((decimal)(data[i].GrossPaySixDu - data[i].GrossPaySixDr), 0);

                        newItem.PayrollDate = basicItem.PayDateValue.Value;
                        newItem.EmployeeId = EmployeeId;
                        if ((i + 1) == data.Count())
                        {
                            newItem.DARateSixDr = data[i - 1].DARateSixDr;
                            newItem.DARateSixDu = data[i - 1].DARateSixDu;
                            newItem.GPAmountSixDr = Math.Round((decimal)(basicItem.GPAmountDr * rateReduced2), 0);
                            newItem.GPAmountSixDu = Math.Round((decimal)(basicItem.GPAmountDu * rateReduced2), 0);
                            newItem.BasicPaySixDr = Math.Round((decimal)(basicItem.BasicSixPayDr * rateReduced2), 0);
                            newItem.BasicPaySixDu = Math.Round((decimal)(basicItem.BasicSixPayDu * rateReduced2), 0);
                            newItem.HRAAmountSixDr = Math.Round((decimal)(basicItem.HRAAmountDr * rateReduced2), 0);
                            newItem.HRAAmountSixDu = Math.Round((decimal)(basicItem.HRAAmountDu * rateReduced2), 0);
                            newItem.CCAAmountSixDr = Math.Round((decimal)(basicItem.CCAAmountDr * rateReduced2), 0);
                            newItem.CCAAmountSixDu = Math.Round((decimal)(basicItem.CCAAmountDu * rateReduced2), 0);
                        }
                        else
                        {
                            newItem.DARateSixDr = data[i + 1].DARateSixDr;
                            newItem.DARateSixDu = data[i + 1].DARateSixDu;
                            newItem.GPAmountSixDr = Math.Round((decimal)(data[i + 1].GPAmountSixDr * rateReduced2), 0);
                            newItem.GPAmountSixDu = Math.Round((decimal)(data[i + 1].GPAmountSixDu * rateReduced2), 0);
                            newItem.BasicPaySixDr = Math.Round((decimal)(data[i + 1].BasicPaySixDr * rateReduced2), 0);
                            newItem.BasicPaySixDu = Math.Round((decimal)(data[i + 1].BasicPaySixDu * rateReduced2), 0);
                            newItem.HRAAmountSixDr = Math.Round((decimal)(data[i + 1].HRAAmountSixDr * rateReduced2), 0);
                            newItem.HRAAmountSixDu = Math.Round((decimal)(data[i + 1].HRAAmountSixDu * rateReduced2), 0);
                            newItem.CCAAmountSixDr = Math.Round((decimal)(data[i + 1].CCAAmountSixDr * rateReduced2), 0);
                            newItem.CCAAmountSixDu = Math.Round((decimal)(data[i + 1].CCAAmountSixDu * rateReduced2), 0);
                        }

                        newItem.GrossPaySixDr = Math.Round((decimal)(newItem.BasicPaySixDr + newItem.GPAmountSixDr + newItem.HRAAmountSixDr + newItem.CCAAmountSixDr + (((newItem.BasicPaySixDr + newItem.GPAmountSixDr) * newItem.DARateSixDr) / 100)), 0);
                        newItem.GrossPaySixDu = Math.Round((decimal)(newItem.BasicPaySixDu + newItem.GPAmountSixDu + newItem.HRAAmountSixDu + newItem.CCAAmountSixDu + (((newItem.BasicPaySixDu + newItem.GPAmountSixDu) * newItem.DARateSixDu) / 100)), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySixDu - newItem.GrossPaySixDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = data[i].ReferenceDate;
                        PayrollList.Add(newItem);
                    }
                }
            }

            //End Date Basic Pay Grid Calculation
            if (data[data.Count - 1].PayrollDate != EndDate)
            {
                var DateLastDay = EndDate.Day;
                var dateLastMonthDays = DateTime.DaysInMonth(data[data.Count - 1].PayrollDate.Value.Year, data[data.Count - 1].PayrollDate.Value.Month);
                var rateReducedLast = Math.Round(((decimal)DateLastDay / (decimal)dateLastMonthDays), 4);
                data[data.Count - 1].GPAmountSixDr = Math.Round((decimal)(data[data.Count - 1].GPAmountSixDr * rateReducedLast), 0);
                data[data.Count - 1].GPAmountSixDu = Math.Round((decimal)(data[data.Count - 1].GPAmountSixDu * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySixDr = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDr * rateReducedLast), 0);
                data[data.Count - 1].BasicPaySixDu = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDu * rateReducedLast), 0);
                data[data.Count - 1].HRAAmountSixDr = Math.Round((decimal)(data[data.Count - 1].HRAAmountSixDr * rateReducedLast), 0);
                data[data.Count - 1].HRAAmountSixDu = Math.Round((decimal)(data[data.Count - 1].HRAAmountSixDu * rateReducedLast), 0);
                data[data.Count - 1].CCAAmountSixDr = Math.Round((decimal)(data[data.Count - 1].CCAAmountSixDr * rateReducedLast), 0);
                data[data.Count - 1].CCAAmountSixDu = Math.Round((decimal)(data[data.Count - 1].CCAAmountSixDu * rateReducedLast), 0);

                data[data.Count - 1].GrossPaySixDr = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDr + data[data.Count - 1].GPAmountSixDr + data[data.Count - 1].HRAAmountSixDr + data[data.Count - 1].CCAAmountSixDr + (((data[data.Count - 1].BasicPaySixDr + data[data.Count - 1].GPAmountSixDr) * data[data.Count - 1].DARateSixDr) / 100)), 0);
                data[data.Count - 1].GrossPaySixDu = Math.Round((decimal)(data[data.Count - 1].BasicPaySixDu + data[data.Count - 1].GPAmountSixDu + data[data.Count - 1].HRAAmountSixDu + data[data.Count - 1].CCAAmountSixDu + (((data[data.Count - 1].BasicPaySixDu + data[data.Count - 1].GPAmountSixDu) * data[data.Count - 1].DARateSixDu) / 100)), 0);
                data[data.Count - 1].GrossPayDifference = Math.Round((decimal)(data[data.Count - 1].GrossPaySixDu - data[data.Count - 1].GrossPaySixDr), 0);
            }

            var maxReferenceDate = _fMSUnitOfWork.ReferenceEndDate66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate < EndDate).Max(x => x.RefEndDate);
            if (maxReferenceDate != null && maxReferenceDate.Value.Day != 1 && maxReferenceDate < data[data.Count - 1].PayrollDate)
            {
                var maxBasicDate = _fMSUnitOfWork.BasicDetails66Repository.GetAll(x => x.PayDateValue <= maxReferenceDate && x.EmployeeId == EmployeeId).Max(x => x.PayDateValue);
                var BasicPayStart = _fMSUnitOfWork.BasicDetails66Repository.GetByOptions(x => x.PayDateValue == maxBasicDate && x.EmployeeId == EmployeeId);

                var maxDARateDate = _fMSUnitOfWork.DARateMaster66Repository.GetAll(x => x.DARateDate <= maxReferenceDate).Max(x => x.DARateDate);
                var DARateStart = _fMSUnitOfWork.DARateMaster66Repository.GetByOptions(x => x.DARateDate == maxDARateDate);

                var dateLMonthDays = DateTime.DaysInMonth(maxReferenceDate.Value.Year, maxReferenceDate.Value.Month);
                var rateReduced3 = Math.Round(((decimal)(dateLMonthDays - maxReferenceDate.Value.Day) / (decimal)dateLMonthDays), 4);

                var newItem = new PayrollDetails66VM();

                newItem.PayrollDate = maxReferenceDate.Value.AddDays(1);
                newItem.EmployeeId = EmployeeId;


                newItem.DARateSixDr = DARateStart.DARate;
                newItem.DARateSixDu = DARateStart.DARate;
                newItem.GPAmountSixDr = Math.Round((decimal)(BasicPayStart.GPAmountDr * rateReduced3), 0);
                newItem.GPAmountSixDu = Math.Round((decimal)(BasicPayStart.GPAmountDu * rateReduced3), 0);
                newItem.BasicPaySixDr = Math.Round((decimal)(BasicPayStart.BasicSixPayDr * rateReduced3), 0);
                newItem.BasicPaySixDu = Math.Round((decimal)(BasicPayStart.BasicSixPayDu * rateReduced3), 0);
                newItem.HRAAmountSixDr = Math.Round((decimal)(BasicPayStart.HRAAmountDr * rateReduced3), 0);
                newItem.HRAAmountSixDu = Math.Round((decimal)(BasicPayStart.HRAAmountDu * rateReduced3), 0);
                newItem.CCAAmountSixDr = Math.Round((decimal)(BasicPayStart.CCAAmountDr * rateReduced3), 0);
                newItem.CCAAmountSixDu = Math.Round((decimal)(BasicPayStart.CCAAmountDu * rateReduced3), 0);

                newItem.GrossPaySixDr = Math.Round((decimal)(newItem.BasicPaySixDr + newItem.GPAmountSixDr + newItem.HRAAmountSixDr + newItem.CCAAmountSixDr + (((newItem.BasicPaySixDr + newItem.GPAmountSixDr) * newItem.DARateSixDr) / 100)), 0);
                newItem.GrossPaySixDu = Math.Round((decimal)(newItem.BasicPaySixDu + newItem.GPAmountSixDu + newItem.HRAAmountSixDu + newItem.CCAAmountSixDu + (((newItem.BasicPaySixDu + newItem.GPAmountSixDu) * newItem.DARateSixDu) / 100)), 0);
                newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPaySixDu - newItem.GrossPaySixDr), 0);
                newItem.ReferenceNum = ReferenceNum;
                newItem.ReferenceDate = data[0].ReferenceDate;
                PayrollList.Add(newItem);
            }

            var dataToReturn = mapper.Map<List<PayrollDetails66VM>>(data);
            dataToReturn.AddRange(PayrollList);

            var toDeletePayroll = new List<PayrollDetails66VM>();
            var endDateYear = EndDate.Year;
            var endDateMonth = EndDate.Month;
            foreach (var payroll in dataToReturn)
            {
                var year = payroll.PayrollDate.Value.Year;
                var month = payroll.PayrollDate.Value.Month;
                if ((year == endDateYear && month > endDateMonth) || (year > endDateYear))
                {
                    toDeletePayroll.Add(payroll);
                }
            }
            dataToReturn = dataToReturn.Except(toDeletePayroll).ToList();

            valuePayrollVM.PayrollDetailsVal = dataToReturn.OrderBy(x => x.PayrollDate).ToList();

            valuePayrollVM.PayrollReferenceEndDateVal = mapper.Map<PayrollReferenceEndDateVM>(_fMSUnitOfWork.ReferenceEndDate66Repository.GetByOptions(x => x.ReferenceNum == ReferenceNum));
            var DateGreater = _fMSUnitOfWork.ReferenceEndDate66Repository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate > valuePayrollVM.PayrollReferenceEndDateVal.RefEndDate).Min(x => x.RefEndDate);
            if (DateGreater != null)
                IsDataAfterExist = true;
            valuePayrollVM.IsDataAfterExist = IsDataAfterExist;

            return valuePayrollVM;
        }
        #endregion

        #region Payroll Arrears 7-7
        public bool CheckRefNumDuplicacy77(string ReferenceNum)
        {
            var IsDuplicate = false;
            var data = _fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.ReferenceNum == ReferenceNum).ToList();
            if (data.Count > 0)
                IsDuplicate = true;
            return IsDuplicate;
        }

        public List<BasicDetailsData77VM> SaveBasicPayData77(List<BasicDetailsData77VM> BasicDetailsDataVM, int UserId)
        {
            int EmployeeId = (int)BasicDetailsDataVM[0].EmployeeId;
            string ReferenceNum = BasicDetailsDataVM[0].ReferenceNum;
            bool IsSaved = false;
            var data = new List<BasicDetailsData77VM>();
            var BasicDetailsData = mapper.Map<List<BasicPayDetails77>>(BasicDetailsDataVM);
            foreach (var Basic in BasicDetailsData)
            {
                _fMSUnitOfWork.PayrollRepository.SaveBasicData77(Basic, UserId);
                _fMSUnitOfWork.Save();
                IsSaved = true;
            }
            if (IsSaved)
            {
                data = mapper.Map<List<BasicDetailsData77VM>>(_fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.IsActive == true && x.ReferenceNum == ReferenceNum));
            }
            return data;
        }

        public List<PayrollDetails77VM> Callusp_AddPayrollDetails77(PayrollSaveDataVM payrollSaveVM, int userId)
        {
            DateTime EndDate = payrollSaveVM.EndDate;
            int EmployeeId = payrollSaveVM.EmployeeId;
            string ReferenceNum = payrollSaveVM.ReferenceNum;
            DateTime ReferenceDate = (DateTime)payrollSaveVM.ReferenceDate;

            //Save Grid Data for First OF Every Month
            object[] parameters = { EndDate, EmployeeId, ReferenceNum, ReferenceDate };
            string spQuery = "[FMS].[usp_AddPayrollDetails77] {0}, {1}, {2}, {3}";
            var data = _fMSUnitOfWork.USP_AddPayrollDetails77_Repository.ExecuteQuery(spQuery, parameters).ToList();
            var basicData = mapper.Map<List<BasicDetailsData77VM>>(_fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));

            var ReferenceDateData = _fMSUnitOfWork.ReferenceEndDate77Repository.GetByOptions(x => x.ReferenceNum == ReferenceNum);
            if (ReferenceDateData != null)
            {

                ReferenceDateData.RefEndDate = EndDate;
                _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate77(ReferenceDateData, userId);
                _fMSUnitOfWork.Save();
                EndDate = (DateTime)ReferenceDateData.RefEndDate;
            }

            var PayrollList = new List<PayrollDetails77VM>();
            var FirstEntry = true;
            foreach (var basicItem in basicData)
            {
                var dateBDay = basicItem.PayDateValue.Value.Day;
                var dateBMonth = basicItem.PayDateValue.Value.Month;
                var dateBYear = basicItem.PayDateValue.Value.Year;
                for (var i = 0; i < data.Count(); i++)
                {
                    var newItem = new PayrollDetails77VM();
                    var datePDay = data[i].PayrollDate.Value.Day;
                    var datePMonth = data[i].PayrollDate.Value.Month;
                    var datePYear = data[i].PayrollDate.Value.Year;

                    if (i == 0 && dateBDay != 1 && FirstEntry)
                    {
                        var dateVal = basicItem.PayDateValue;
                        var DARateList = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= dateVal).ToList();
                        var DARateId = DARateList.Max(x => x.DARateId);
                        var DARate = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateId == DARateId).DARateSeventh;
                        var datePMonthDays = DateTime.DaysInMonth(basicItem.PayDateValue.Value.Year, basicItem.PayDateValue.Value.Month);
                        var rateReduced1st = Math.Round(((decimal)((datePMonthDays - dateBDay) + 1) / (decimal)datePMonthDays), 4);

                        newItem.PayrollDate = basicItem.PayDateValue;
                        newItem.DARateDr = DARate;
                        newItem.DARateDu = DARate;
                        newItem.BasicPayDr = Math.Round((decimal)(basicItem.BasicPayDr * rateReduced1st), 0);
                        newItem.BasicPayDu = Math.Round((decimal)(basicItem.BasicPayDu * rateReduced1st), 0);

                        newItem.DAAmountDr = Math.Round((decimal)(((newItem.BasicPayDr) * newItem.DARateDr) / 100), 0);
                        newItem.DAAmountDu = Math.Round((decimal)(((newItem.BasicPayDu) * newItem.DARateDu) / 100), 0);
                        newItem.GrossPayDr = Math.Round((decimal)(newItem.BasicPayDr + newItem.DAAmountDr), 0);
                        newItem.GrossPayDu = Math.Round((decimal)(newItem.BasicPayDu + newItem.DAAmountDu), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPayDu - newItem.GrossPayDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = ReferenceDate;
                        PayrollList.Add(newItem);
                        FirstEntry = false;
                    }

                    else if (dateBMonth == datePMonth && dateBYear == datePYear && dateBDay != datePDay)
                    {
                        var datePMonthDays = DateTime.DaysInMonth(data[i].PayrollDate.Value.Year, data[i].PayrollDate.Value.Month);
                        var rateReduced1 = Math.Round(((decimal)dateBDay / (decimal)datePMonthDays), 4);
                        var rateReduced2 = Math.Round(((decimal)(datePMonthDays - dateBDay) / (decimal)datePMonthDays), 4);

                        data[i].DARateDr = data[i - 1].DARateDr;
                        data[i].DARateDu = data[i - 1].DARateDu;
                        data[i].BasicPayDr = Math.Round((decimal)(data[i].BasicPayDr * rateReduced1), 0);
                        data[i].BasicPayDu = Math.Round((decimal)(data[i].BasicPayDu * rateReduced1), 0);

                        data[i].DAAmountDr = Math.Round((decimal)(((data[i].BasicPayDr) * data[i].DARateDr) / 100), 0);
                        data[i].DAAmountDu = Math.Round((decimal)(((data[i].BasicPayDu) * data[i].DARateDu) / 100), 0);
                        data[i].GrossPayDr = Math.Round((decimal)(data[i].BasicPayDr + data[i].DAAmountDr), 0);
                        data[i].GrossPayDu = Math.Round((decimal)(data[i].BasicPayDu + data[i].DAAmountDu), 0);
                        data[i].GrossPayDifference = Math.Round((decimal)(data[i].GrossPayDu - data[i].GrossPayDr), 0);

                        newItem.PayrollDate = basicItem.PayDateValue.Value;
                        newItem.EmployeeId = EmployeeId;
                        if ((i + 1) == data.Count())
                        {
                            newItem.DARateDr = data[i - 1].DARateDr;
                            newItem.DARateDu = data[i - 1].DARateDu;
                            newItem.BasicPayDr = Math.Round((decimal)(basicItem.BasicPayDr * rateReduced2), 0);
                            newItem.BasicPayDu = Math.Round((decimal)(basicItem.BasicPayDu * rateReduced2), 0);
                        }
                        else
                        {
                            newItem.DARateDr = data[i + 1].DARateDr;
                            newItem.DARateDu = data[i + 1].DARateDu;
                            newItem.BasicPayDr = Math.Round((decimal)(data[i + 1].BasicPayDr * rateReduced2), 0);
                            newItem.BasicPayDu = Math.Round((decimal)(data[i + 1].BasicPayDu * rateReduced2), 0);
                        }

                        newItem.DAAmountDr = Math.Round((decimal)(((newItem.BasicPayDr) * newItem.DARateDr) / 100), 0);
                        newItem.DAAmountDu = Math.Round((decimal)(((newItem.BasicPayDu) * newItem.DARateDu) / 100), 0);
                        newItem.GrossPayDr = Math.Round((decimal)(newItem.BasicPayDr + newItem.DAAmountDr), 0);
                        newItem.GrossPayDu = Math.Round((decimal)(newItem.BasicPayDu + newItem.DAAmountDu), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPayDu - newItem.GrossPayDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = ReferenceDate;
                        PayrollList.Add(newItem);
                    }
                }
            }

            //End Date Basic Pay Grid Calculation
            if (data[data.Count - 1].PayrollDate != EndDate)
            {
                var DateLastDay = EndDate.Day;
                var dateLastMonthDays = DateTime.DaysInMonth(data[data.Count - 1].PayrollDate.Value.Year, data[data.Count - 1].PayrollDate.Value.Month);
                var rateReducedLast = Math.Round(((decimal)DateLastDay / (decimal)dateLastMonthDays), 4);
                data[data.Count - 1].BasicPayDr = Math.Round((decimal)(data[data.Count - 1].BasicPayDr * rateReducedLast), 0);
                data[data.Count - 1].BasicPayDu = Math.Round((decimal)(data[data.Count - 1].BasicPayDu * rateReducedLast), 0);

                data[data.Count - 1].DAAmountDr = Math.Round((decimal)(((data[data.Count - 1].BasicPayDr) * data[data.Count - 1].DARateDr) / 100), 0);
                data[data.Count - 1].DAAmountDu = Math.Round((decimal)(((data[data.Count - 1].BasicPayDu) * data[data.Count - 1].DARateDu) / 100), 0);
                data[data.Count - 1].GrossPayDr = Math.Round((decimal)(data[data.Count - 1].BasicPayDr + data[data.Count - 1].DAAmountDr), 0);
                data[data.Count - 1].GrossPayDu = Math.Round((decimal)(data[data.Count - 1].BasicPayDu + data[data.Count - 1].DAAmountDu), 0);
                data[data.Count - 1].GrossPayDifference = Math.Round((decimal)(data[data.Count - 1].GrossPayDu - data[data.Count - 1].GrossPayDr), 0);
            }

            var maxReferenceDate = _fMSUnitOfWork.ReferenceEndDate77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate < EndDate).Max(x => x.RefEndDate);
            if (maxReferenceDate != null && maxReferenceDate.Value.Day != 1 && maxReferenceDate < data[data.Count - 1].PayrollDate)
            {
                var maxBasicDate = _fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.PayDateValue <= maxReferenceDate && x.EmployeeId == EmployeeId).Max(x => x.PayDateValue);
                var BasicPayStart = _fMSUnitOfWork.BasicDetails77Repository.GetByOptions(x => x.PayDateValue == maxBasicDate && x.EmployeeId == EmployeeId);

                var maxDARateDate = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= maxReferenceDate).Max(x => x.DARateDate);
                var DARateStart = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateDate == maxDARateDate);

                var dateLMonthDays = DateTime.DaysInMonth(maxReferenceDate.Value.Year, maxReferenceDate.Value.Month);
                var rateReduced3 = Math.Round(((decimal)(dateLMonthDays - maxReferenceDate.Value.Day) / (decimal)dateLMonthDays), 4);

                var newItem = new PayrollDetails77VM();

                newItem.PayrollDate = maxReferenceDate.Value.AddDays(1);
                newItem.EmployeeId = EmployeeId;


                newItem.DARateDr = DARateStart.DARateSeventh;
                newItem.DARateDu = DARateStart.DARateSeventh;
                newItem.BasicPayDr = Math.Round((decimal)(BasicPayStart.BasicPayDr * rateReduced3), 0);
                newItem.BasicPayDu = Math.Round((decimal)(BasicPayStart.BasicPayDu * rateReduced3), 0);

                newItem.DAAmountDr = Math.Round((decimal)(((newItem.BasicPayDr) * newItem.DARateDr) / 100), 0);
                newItem.DAAmountDu = Math.Round((decimal)(((newItem.BasicPayDu) * newItem.DARateDu) / 100), 0);
                newItem.GrossPayDr = Math.Round((decimal)(newItem.BasicPayDr + newItem.DAAmountDr), 0);
                newItem.GrossPayDu = Math.Round((decimal)(newItem.BasicPayDu + newItem.DAAmountDu), 0);
                newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPayDu - newItem.GrossPayDr), 0);
                newItem.ReferenceNum = ReferenceNum;
                newItem.ReferenceDate = ReferenceDate;
                PayrollList.Add(newItem);
            }

            var dataToReturn = mapper.Map<List<PayrollDetails77VM>>(data);
            dataToReturn.AddRange(PayrollList);


            //Save Reference End Date Data
            if (ReferenceDateData == null)
            {
                var referenceEndDateVM = new PayrollReferenceEndDateVM();
                referenceEndDateVM.ReferenceNum = ReferenceNum;
                referenceEndDateVM.EmployeeId = EmployeeId;
                referenceEndDateVM.RefEndDate = EndDate;
                var referenceEndDate = mapper.Map<PayrollReferenceEndDate77>(referenceEndDateVM);
                _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate77(referenceEndDate, userId);
                _fMSUnitOfWork.Save();
            }
            var toDeletePayroll = new List<PayrollDetails77VM>();
            var endDateYear = EndDate.Year;
            var endDateMonth = EndDate.Month;
            foreach (var payroll in dataToReturn)
            {
                var year = payroll.PayrollDate.Value.Year;
                var month = payroll.PayrollDate.Value.Month;
                if ((year == endDateYear && month > endDateMonth) || (year > endDateYear))
                {
                    toDeletePayroll.Add(payroll);
                }
            }
            dataToReturn = dataToReturn.Except(toDeletePayroll).ToList();

            return dataToReturn.OrderBy(x => x.PayrollDate).ToList();
        }

        public void UpdateReferenceData77(ReferenceEditDataVM refernceEditData, int usearId)
        {
            var basicPayByReferenceNum = _fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.ReferenceNum == refernceEditData.OldReferenceNum).ToList();
            foreach (var basic in basicPayByReferenceNum)
            {
                basic.ReferenceNum = refernceEditData.NewReferenceNum;
                _fMSUnitOfWork.PayrollRepository.SaveBasicData77(basic, usearId);
            }

            var basicPayrollByReferenceNum = _fMSUnitOfWork.PayrollDetails77Repository.GetAll(x => x.ReferenceNum == refernceEditData.OldReferenceNum).ToList();
            foreach (var basicPayroll in basicPayrollByReferenceNum)
            {
                basicPayroll.ReferenceNum = refernceEditData.NewReferenceNum;
                basicPayroll.ReferenceDate = refernceEditData.ReferenceDate;
                _fMSUnitOfWork.PayrollRepository.SavePayrollData77(basicPayroll, usearId);
            }

            var referenceNumTableData = _fMSUnitOfWork.ReferenceEndDate77Repository.GetByOptions(x => x.ReferenceNum == refernceEditData.OldReferenceNum);
            if (referenceNumTableData != null)
                referenceNumTableData.ReferenceNum = refernceEditData.NewReferenceNum;
            _fMSUnitOfWork.PayrollRepository.SavePayrollReferenceEndDate77(referenceNumTableData, usearId);

            _fMSUnitOfWork.Save();

        }

        public List<ReferenceDataVM> GetReferenceNumberForEmployee77(int EmployeeId)
        {
            var referenceDataList = new List<ReferenceDataVM>();
            var data = mapper.Map<List<string>>(_fMSUnitOfWork.PayrollDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId).Select(x => x.ReferenceNum).Distinct());
            foreach (var refId in data)
            {
                var refData = new ReferenceDataVM();
                refData.ReferenceNumber = refId;
                refData.ReferenceStartDate = _fMSUnitOfWork.PayrollDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId).ToList().Min(x => x.PayrollDate);
                var dataval = _fMSUnitOfWork.ReferenceEndDate77Repository.GetByOptions(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId);
                if (dataval != null)
                    refData.ReferenceEndDate = dataval.RefEndDate;
                refData.ReferenceDate = _fMSUnitOfWork.PayrollDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == refId).ToList().Select(x => x.ReferenceDate).First();
                referenceDataList.Add(refData);
            }
            referenceDataList = referenceDataList.OrderBy(x => x.ReferenceEndDate).ToList();

            for (var i = 0; i < referenceDataList.Count(); i++)
            {
                if (i != 0 && referenceDataList[i - 1].ReferenceEndDate.Value.AddMonths(1) != referenceDataList[i].ReferenceStartDate)
                {
                    referenceDataList[i].ReferenceStartDate = referenceDataList[i - 1].ReferenceEndDate.Value.AddDays(1);
                }
            }
            return referenceDataList.OrderBy(x => x.ReferenceEndDate).ToList();
        }

        public List<BasicDetailsData77VM> LockPayrollData77(int EmployeeId, string ReferenceNum, int usearId)
        {
            var data = _fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum).ToList();
            foreach (var item in data)
            {
                item.IsLocked = true;
                _fMSUnitOfWork.PayrollRepository.SaveBasicData77(item, usearId);
                _fMSUnitOfWork.Save();
            }
            return mapper.Map<List<BasicDetailsData77VM>>(_fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));
        }

        public BasicEmployeeGridData77VM GetEmployeeViewGridData77(int EmployeeId, string ReferenceNum)
        {
            bool IsDataAfterExist = false;
            var valuePayrollVM = new BasicEmployeeGridData77VM();
            valuePayrollVM.BasicDetailsDataVal = mapper.Map<List<BasicDetailsData77VM>>(_fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.ReferenceNum == ReferenceNum && x.IsActive == true).OrderBy(x => x.PayDateValue));

            var data = mapper.Map<List<PayrollDetails77VM>>(_fMSUnitOfWork.PayrollDetails77Repository.GetAll(x => x.ReferenceNum == ReferenceNum).OrderBy(x => x.PayrollDate));
            var basicData = mapper.Map<List<BasicDetailsData77VM>>(_fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.ReferenceNum == ReferenceNum));



            var ReferenceDateData = _fMSUnitOfWork.ReferenceEndDate77Repository.GetByOptions(x => x.ReferenceNum == ReferenceNum);
            var EndDate = (DateTime)ReferenceDateData.RefEndDate;

            var PayrollList = new List<PayrollDetails77VM>();
            var FirstEntry = true;
            foreach (var basicItem in basicData)
            {
                var dateBDay = basicItem.PayDateValue.Value.Day;
                var dateBMonth = basicItem.PayDateValue.Value.Month;
                var dateBYear = basicItem.PayDateValue.Value.Year;
                for (var i = 0; i < data.Count(); i++)
                {
                    var newItem = new PayrollDetails77VM();
                    var datePDay = data[i].PayrollDate.Value.Day;
                    var datePMonth = data[i].PayrollDate.Value.Month;
                    var datePYear = data[i].PayrollDate.Value.Year;

                    if (i == 0 && dateBDay != 1 && FirstEntry)
                    {
                        var dateVal = basicItem.PayDateValue;
                        var DARateList = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= dateVal).ToList();
                        var DARateId = DARateList.Max(x => x.DARateId);
                        var DARate = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateId == DARateId).DARateSeventh;
                        var datePMonthDays = DateTime.DaysInMonth(basicItem.PayDateValue.Value.Year, basicItem.PayDateValue.Value.Month);
                        var rateReduced1st = Math.Round(((decimal)((datePMonthDays - dateBDay) + 1) / (decimal)datePMonthDays), 4);

                        newItem.PayrollDate = basicItem.PayDateValue;
                        newItem.DARateDr = DARate;
                        newItem.DARateDu = DARate;
                        newItem.BasicPayDr = Math.Round((decimal)(basicItem.BasicPayDr * rateReduced1st), 0);
                        newItem.BasicPayDu = Math.Round((decimal)(basicItem.BasicPayDu * rateReduced1st), 0);

                        newItem.DAAmountDr = Math.Round((decimal)(((newItem.BasicPayDr) * newItem.DARateDr) / 100), 0);
                        newItem.DAAmountDu = Math.Round((decimal)(((newItem.BasicPayDu) * newItem.DARateDu) / 100), 0);
                        newItem.GrossPayDr = Math.Round((decimal)(newItem.BasicPayDr + newItem.DAAmountDr), 0);
                        newItem.GrossPayDu = Math.Round((decimal)(newItem.BasicPayDu + newItem.DAAmountDu), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPayDu - newItem.GrossPayDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = data[i].ReferenceDate;
                        PayrollList.Add(newItem);
                        FirstEntry = false;
                    }

                    else if (dateBMonth == datePMonth && dateBYear == datePYear && dateBDay != datePDay)
                    {
                        var datePMonthDays = DateTime.DaysInMonth(data[i].PayrollDate.Value.Year, data[i].PayrollDate.Value.Month);
                        var rateReduced1 = Math.Round(((decimal)dateBDay / (decimal)datePMonthDays), 4);
                        var rateReduced2 = Math.Round(((decimal)(datePMonthDays - dateBDay) / (decimal)datePMonthDays), 4);

                        data[i].DARateDr = data[i - 1].DARateDr;
                        data[i].DARateDu = data[i - 1].DARateDu;
                        data[i].BasicPayDr = Math.Round((decimal)(data[i].BasicPayDr * rateReduced1), 0);
                        data[i].BasicPayDu = Math.Round((decimal)(data[i].BasicPayDu * rateReduced1), 0);

                        data[i].DAAmountDr = Math.Round((decimal)(((data[i].BasicPayDr) * data[i].DARateDr) / 100), 0);
                        data[i].DAAmountDu = Math.Round((decimal)(((data[i].BasicPayDu) * data[i].DARateDu) / 100), 0);
                        data[i].GrossPayDr = Math.Round((decimal)(data[i].BasicPayDr + data[i].DAAmountDr), 0);
                        data[i].GrossPayDu = Math.Round((decimal)(data[i].BasicPayDu + data[i].DAAmountDu), 0);
                        data[i].GrossPayDifference = Math.Round((decimal)(data[i].GrossPayDu - data[i].GrossPayDr), 0);

                        newItem.PayrollDate = basicItem.PayDateValue.Value;
                        newItem.EmployeeId = EmployeeId;
                        if ((i + 1) == data.Count())
                        {
                            newItem.DARateDr = data[i - 1].DARateDr;
                            newItem.DARateDu = data[i - 1].DARateDu;
                            newItem.BasicPayDr = Math.Round((decimal)(basicItem.BasicPayDr * rateReduced2), 0);
                            newItem.BasicPayDu = Math.Round((decimal)(basicItem.BasicPayDu * rateReduced2), 0);
                        }
                        else
                        {
                            newItem.DARateDr = data[i + 1].DARateDr;
                            newItem.DARateDu = data[i + 1].DARateDu;
                            newItem.BasicPayDr = Math.Round((decimal)(data[i + 1].BasicPayDr * rateReduced2), 0);
                            newItem.BasicPayDu = Math.Round((decimal)(data[i + 1].BasicPayDu * rateReduced2), 0);
                        }

                        newItem.DAAmountDr = Math.Round((decimal)(((newItem.BasicPayDr) * newItem.DARateDr) / 100), 0);
                        newItem.DAAmountDu = Math.Round((decimal)(((newItem.BasicPayDu) * newItem.DARateDu) / 100), 0);
                        newItem.GrossPayDr = Math.Round((decimal)(newItem.BasicPayDr + newItem.DAAmountDr), 0);
                        newItem.GrossPayDu = Math.Round((decimal)(newItem.BasicPayDu + newItem.DAAmountDu), 0);
                        newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPayDu - newItem.GrossPayDr), 0);
                        newItem.ReferenceNum = ReferenceNum;
                        newItem.ReferenceDate = data[i].ReferenceDate;
                        PayrollList.Add(newItem);
                    }
                }
            }

            //End Date Basic Pay Grid Calculation
            if (data[data.Count - 1].PayrollDate != EndDate)
            {
                var DateLastDay = EndDate.Day;
                var dateLastMonthDays = DateTime.DaysInMonth(data[data.Count - 1].PayrollDate.Value.Year, data[data.Count - 1].PayrollDate.Value.Month);
                var rateReducedLast = Math.Round(((decimal)DateLastDay / (decimal)dateLastMonthDays), 4);
                data[data.Count - 1].BasicPayDr = Math.Round((decimal)(data[data.Count - 1].BasicPayDr * rateReducedLast), 0);
                data[data.Count - 1].BasicPayDu = Math.Round((decimal)(data[data.Count - 1].BasicPayDu * rateReducedLast), 0);

                data[data.Count - 1].DAAmountDr = Math.Round((decimal)(((data[data.Count - 1].BasicPayDr) * data[data.Count - 1].DARateDr) / 100), 0);
                data[data.Count - 1].DAAmountDu = Math.Round((decimal)(((data[data.Count - 1].BasicPayDu) * data[data.Count - 1].DARateDu) / 100), 0);
                data[data.Count - 1].GrossPayDr = Math.Round((decimal)(data[data.Count - 1].BasicPayDr + data[data.Count - 1].DAAmountDr), 0);
                data[data.Count - 1].GrossPayDu = Math.Round((decimal)(data[data.Count - 1].BasicPayDu + data[data.Count - 1].DAAmountDu), 0);
                data[data.Count - 1].GrossPayDifference = Math.Round((decimal)(data[data.Count - 1].GrossPayDu - data[data.Count - 1].GrossPayDr), 0);
            }

            var maxReferenceDate = _fMSUnitOfWork.ReferenceEndDate77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate < EndDate).Max(x => x.RefEndDate);
            if (maxReferenceDate != null && maxReferenceDate.Value.Day != 1 && maxReferenceDate < data[data.Count - 1].PayrollDate)
            {
                var maxBasicDate = _fMSUnitOfWork.BasicDetails77Repository.GetAll(x => x.PayDateValue <= maxReferenceDate && x.EmployeeId == EmployeeId).Max(x => x.PayDateValue);
                var BasicPayStart = _fMSUnitOfWork.BasicDetails77Repository.GetByOptions(x => x.PayDateValue == maxBasicDate && x.EmployeeId == EmployeeId);

                var maxDARateDate = _fMSUnitOfWork.DARateMasterRepository.GetAll(x => x.DARateDate <= maxReferenceDate).Max(x => x.DARateDate);
                var DARateStart = _fMSUnitOfWork.DARateMasterRepository.GetByOptions(x => x.DARateDate == maxDARateDate);

                var dateLMonthDays = DateTime.DaysInMonth(maxReferenceDate.Value.Year, maxReferenceDate.Value.Month);
                var rateReduced3 = Math.Round(((decimal)(dateLMonthDays - maxReferenceDate.Value.Day) / (decimal)dateLMonthDays), 4);

                var newItem = new PayrollDetails77VM();

                newItem.PayrollDate = maxReferenceDate.Value.AddDays(1);
                newItem.EmployeeId = EmployeeId;


                newItem.DARateDr = DARateStart.DARateSeventh;
                newItem.DARateDu = DARateStart.DARateSeventh;
                newItem.BasicPayDr = Math.Round((decimal)(BasicPayStart.BasicPayDr * rateReduced3), 0);
                newItem.BasicPayDu = Math.Round((decimal)(BasicPayStart.BasicPayDu * rateReduced3), 0);

                newItem.DAAmountDr = Math.Round((decimal)(((newItem.BasicPayDr) * newItem.DARateDr) / 100), 0);
                newItem.DAAmountDu = Math.Round((decimal)(((newItem.BasicPayDu) * newItem.DARateDu) / 100), 0);
                newItem.GrossPayDr = Math.Round((decimal)(newItem.BasicPayDr + newItem.DAAmountDr), 0);
                newItem.GrossPayDu = Math.Round((decimal)(newItem.BasicPayDu + newItem.DAAmountDu), 0);
                newItem.GrossPayDifference = Math.Round((decimal)(newItem.GrossPayDu - newItem.GrossPayDr), 0);
                newItem.ReferenceNum = ReferenceNum;
                newItem.ReferenceDate = data[0].ReferenceDate;
                PayrollList.Add(newItem);
            }

            var dataToReturn = mapper.Map<List<PayrollDetails77VM>>(data);
            dataToReturn.AddRange(PayrollList);

            var toDeletePayroll = new List<PayrollDetails77VM>();
            var endDateYear = EndDate.Year;
            var endDateMonth = EndDate.Month;
            foreach (var payroll in dataToReturn)
            {
                var year = payroll.PayrollDate.Value.Year;
                var month = payroll.PayrollDate.Value.Month;
                if ((year == endDateYear && month > endDateMonth) || (year > endDateYear))
                {
                    toDeletePayroll.Add(payroll);
                }
            }
            dataToReturn = dataToReturn.Except(toDeletePayroll).ToList();

            valuePayrollVM.PayrollDetailsVal = dataToReturn.OrderBy(x => x.PayrollDate).ToList();

            valuePayrollVM.PayrollReferenceEndDateVal = mapper.Map<PayrollReferenceEndDateVM>(_fMSUnitOfWork.ReferenceEndDate77Repository.GetByOptions(x => x.ReferenceNum == ReferenceNum));
            var DateGreater = _fMSUnitOfWork.ReferenceEndDate77Repository.GetAll(x => x.EmployeeId == EmployeeId && x.RefEndDate > valuePayrollVM.PayrollReferenceEndDateVal.RefEndDate).Min(x => x.RefEndDate);
            if (DateGreater != null)
                IsDataAfterExist = true;
            valuePayrollVM.IsDataAfterExist = IsDataAfterExist;

            return valuePayrollVM;
        }
        #endregion


    }
}
