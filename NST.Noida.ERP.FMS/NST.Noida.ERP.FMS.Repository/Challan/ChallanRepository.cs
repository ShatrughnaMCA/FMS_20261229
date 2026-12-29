using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;

namespace NST.Noida.ERP.FMS.Repository.Challan
{
    public class ChallanRepository
    {
        public ChallanViewModel GetDuesForGAChallan(int AllocationId)
        {
            ChallanViewModel DemandLetter = new ChallanViewModel();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var demandLeeter = (from allocation in dbcontext.PropertyAllocations.Where(x => x.Allocation_UID == AllocationId)
                                    join allocationPropPayment in dbcontext.AllocationPropertyRents on allocation.Allocation_UID equals allocationPropPayment.AllocationID
                                    join propMast in dbcontext.PropertyMasters on allocationPropPayment.PropertyID equals propMast.PropertyID
                                    join propDet in dbcontext.PropertyDetails on propMast.PropertyID equals propDet.PropertyID
                                    //join floors in dbcontext.Floors on propDet.FloorID equals floors.FloorId into fd
                                    //from f in fd.DefaultIfEmpty()
                                    join blocks in dbcontext.Blocks on propDet.BlockID equals blocks.BlockId into bd
                                    from b in bd.DefaultIfEmpty()
                                    join sectors in dbcontext.Sectors on propDet.SectorID equals sectors.SectorId into sd
                                    from s in sd.DefaultIfEmpty()
                                    join allote in dbcontext.PartyMasters on allocation.CustomerUID equals allote.PartyId
                                    join Propayment in dbcontext.PropPayments on allocation.Allocation_UID equals Propayment.AllocationUID
                                    join pschedule in dbcontext.PaymentSchedules on Propayment.PropPayUID equals pschedule.PropPayUID
                                    where allocation.Allocation_UID == AllocationId && pschedule.PaymentDueDate <= DateTime.Now && pschedule.Status != 2
                                    orderby pschedule.PaymentDueDate

                                    select new ChallanViewModel
                                    {
                                        //PropPayUID = pschedule.PropPayUID,
                                        Allottee = allote.PartyName,// allote.CustomerTypeID != (int)CustomerType.Company ? ((string.IsNullOrEmpty(allote.FirstName) ? "" : allote.FirstName) + (string.IsNullOrEmpty(allote.MiddleName) ? "" : " " + allote.MiddleName) + (string.IsNullOrEmpty(allote.LastName) ? "" : " " + allote.LastName)) : allote.NameOfCompany, //allote.FirstName,
                                        RentalAmount = pschedule.BalanceRemaining == null ? 0 : (decimal)pschedule.BalanceRemaining,
                                        PenaltyAmount = pschedule.FeesAndPenalty == null ? 0 : (decimal)pschedule.FeesAndPenalty,
                                        PenalInterestAmount = pschedule.PenalInterest == null ? 0 : (decimal)pschedule.PenalInterest,
                                        PayDueDate = pschedule.PaymentDueDate,
                                        IsHistoricalData = (bool)pschedule.HistoricalData,
                                        Address = allote.CorrespondenceAddress,
                                        //Address = (propDet.SectorID == null ? "" : (" सैक्टर- " + s.SectorName + ",")) + (propDet.BlockID == null ? "" : ("ब्लाक-" + b.BlockName + ",")) + (string.IsNullOrEmpty(propMast.PlotNo) ? "" : ("भूखण्ड सं.-" + propMast.PlotNo))
                                    }).OrderBy(x => x.PayDueDate).Distinct().ToList();

                decimal RentalPropertyAmounts = 0; decimal PenaltyAmounts = 0; decimal PenalInterestAmounts = 0; string Name = string.Empty;
                string PropertyAddress = string.Empty; string UserAddress = string.Empty;
                decimal TotalDues = 0;
                foreach (var x in demandLeeter)
                {
                    Name = x.Allottee;
                    PenaltyAmounts = PenaltyAmounts + x.PenaltyAmount.Value;
                    PenalInterestAmounts = PenalInterestAmounts + x.PenalInterestAmount.Value;
                    UserAddress = x.Address;
                    if (PropertyAddress.Contains(x.Address))
                    { }
                    else
                    { PropertyAddress = x.Address + ","; }
                }

                var duedate = demandLeeter.Max(x => x.PayDueDate);
                var lastItemHistorical = demandLeeter.Where(x => x.IsHistoricalData == true).LastOrDefault();
                var lastItemNew = demandLeeter.Where(x => x.IsHistoricalData == false).LastOrDefault();
                //var lastPropPayUID = demandLeeter.Select(x => x.PropPayUID).LastOrDefault();
                decimal HistoricalRent = 0;
                decimal NewRent = 0;
                if (lastItemHistorical == null)
                { HistoricalRent = 0; }
                else
                { HistoricalRent = lastItemHistorical.RentalAmount.Value; }
                if (lastItemNew == null)
                { NewRent = 0; }
                else
                { NewRent = lastItemNew.RentalAmount.Value; }

                RentalPropertyAmounts = HistoricalRent + NewRent;


                TotalDues = RentalPropertyAmounts + PenaltyAmounts + PenalInterestAmounts;

                //var data = (from psc in dbcontext.PaymentSchedule_Challan
                //            join pc in dbcontext.PaymentSchedules on psc.Schedule_UID equals pc.Schedule_UID
                //            where pc.PropPayUID == lastPropPayUID && pc.PaymentDueDate <= DateTime.Now && pc.Status != 2
                //            select psc.AmountPaid).Sum();
                //if (data == null)
                //{

                //}
                //else
                //{

                //    TotalDues = Convert.ToDecimal(TotalDues) - Convert.ToDecimal(data);
                //}

                DemandLetter.Allottee = Name;
                DemandLetter.Address = PropertyAddress;
                //DemandLetter.DateOfIssue = DateTime.Now.ToString("dd/MMM/yyyy");
                DemandLetter.PayDueDate = duedate;
                DemandLetter.Address = UserAddress;

            }
            return DemandLetter;
        }

        public DataSourceResult GetReceiptHeadListAsDataSource(DataSourceRequest request, DropDownVM model)
        {
            using (var dbContext = new NoidaFMSEntities())
            {
                bool? ind = null; bool? inst = null; bool? comm = null; bool? res = null; bool? house = null; bool? gh = null; bool? ga = null; bool? jal = null; bool? sal = null; bool? other = null;
                var flag = model.Id == 1 ? inst = true : (model.Id == 2 ? comm = true : (model.Id == 3 ? res = true : (model.Id == 4 ? ind = true : (model.Id == 5 ? house = true : (model.Id == 6 ? gh = true : (model.Id == 7 ? jal = true : (model.Id == 8 ? ga = true : (model.Id == 9 ? sal = true : (other = true)))))))));
                var headlist = dbContext.Database.SqlQuery<ReceiptHeadViewModel>("select * from FMS.ReceiptHeadMst");
                var list = (from head in headlist
                            where head.IsActive == true
                            && (ind==null || head.IsIndustrial == ind) && (inst == null || head.IsInstitutional == inst) && (comm == null || head.IsCommercial == comm)
                            && (res == null || head.IsResidential == res) && (house == null || head.IsHousing == house) && (gh == null || head.IsGroupHousing == gh)
                            && (ga == null || head.IsGeneralAdmin == ga) && (jal == null || head.IsJal == jal) && (sal == null || head.IsSalaryAndBill == sal)
                            && (other == null || head.IsOther == other)
                            select new DropDownListVM
                             {
                                 Text = head.ReceiptHead,
                                 Id = head.ReceiptId
                             });
                return list.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetReceiptSubHeadListAsDataSource(DataSourceRequest request, DropDownVM model)
        {
            using (var dbContext = new NoidaFMSEntities())
            {
                var headlist = dbContext.Database.SqlQuery<ReceiptHeadViewModel>("select * from FMS.ReceiptSubHeadMst");
                var list = (from head in headlist
                            where head.IsActive == true && head.ReceiptRefId == model.Id
                            select new DropDownListVM
                            {
                                Text = head.ReceiptSubHead,
                                Id = head.ReceiptSubHeadId.Value
                            });
                return list.ToDataSourceResult(request);
            }
        }

        public PropertyAllotmentViewModel GetPropertyAllotteeById(int rid)
        {
            using (var dbContext = new NoidaFMSEntities())
            {
                var data = (from prop in dbContext.VUPropertyAllotmentSummaries
                            where prop.RegistrationId == rid
                            select new PropertyAllotmentViewModel
                            {
                                RegistrationId = prop.RegistrationId,
                                PropertyId = prop.PropertyId,
                                DepartmentId = prop.DepartmentId,
                                Department = prop.Department,
                                SectorId = prop.SectorId,
                                SectorName = prop.SectorName,
                                BlockId = prop.BlockId,
                                BlockName = prop.BlockName,
                                PlotNo = prop.PlotNo,
                                PropertyNo = prop.PropertyNo,
                                AllotteeName = prop.AllotteeName,
                                AllotteeAddress = prop.AllotteeAddress,
                                CompanyName = prop.CompanyName,
                                AllotmentDate = prop.AllotmentDate,
                                FirstName = prop.FirstName,
                                MiddleName = prop.MiddleName,
                                LastName = prop.LastName,
                                MobileNo = prop.MobileNo,
                                Email = prop.Email,
                                PAN = prop.PAN,
                                GSTNo = prop.GSTNo,
                                LeaseDeedDate = prop.LeaseDeedDate,
                                FunctionalDate = prop.FunctionalDate,
                                PossessionDate = prop.PossessionDate
                            }).FirstOrDefault();
                return data;
            }
        }
       
    }
}
