using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.FMS.ViewModel.PIMS;
using System.Globalization;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using System.Web;
using NST.Noida.ERP.FMS.Common;
using System.Data.Objects.SqlClient;

namespace NST.Noida.ERP.FMS.Service
{
    public class CommonService : FMSService, ICommonService
    {
        private ViewModel.User.CurrentUserDetail _LoginUser;

        public CommonService()
        {
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }

        public int GetCurrentFYId()
        {
            int result = 0;
            //var allData = GetAll<FinancialYear, FinancialYear>();
            //var dateFY = allData.Where(xc => xc.IsCurrentFinancialYear == true).FirstOrDefault();
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x=>x.IsCurrentFinancialYear==true);
            if (_FY != null)
            {
                result = _FY.Id;
            }
            return result;
        }

        public List<UmUserDepartmentTran> GetUmDepartmentUserData(int UserId)
        {
            try
            {
                var data = GetAllPIMS<UmUserDepartmentTran, UmUserDepartmentTran>(x => x.UserRefId == UserId);
                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataSourceResult GetDropDownListByTypeAsDataSource(DataSourceRequest request, DropDownListVM ddvm)
        {
            if (ddvm.FilterType.ToUpperInvariant() == "SECTOR")
            {
                var list = (from sector in _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>()
                            where sector.IsActive==true
                            select new DropDownListVM
                            {
                                Id = sector.SectorId,
                                Text = sector.SectorName,
                                Value = sector.SectorName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "BLOCK")
            {
                var list = (from block in _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>()
                            where block.IsActive==true
                            select new DropDownListVM
                            {
                                Id = block.BlockId,
                                Text = block.BlockName,
                                Value = block.BlockName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "DEPARTMENT" && ddvm.ReturnType.ToUpperInvariant() == "ALL")
            {
                var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                            select new DropDownListVM
                            {
                                Id = dept.DepartmentId,
                                Text = dept.DepartmentName,
                                Value = dept.DepartmentName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "DEPARTMENT" && ddvm.ReturnType.ToUpperInvariant() == "PROPERTY")
            {
                var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                            where dept.DeptType == "P"
                            select new DropDownListVM
                            {
                                Id = dept.DepartmentId,
                                Text = dept.DepartmentName,
                                Value = dept.DepartmentName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "DEPARTMENT" && ddvm.ReturnType.ToUpperInvariant() == "GA")
            {
                var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                            where dept.DeptType == "GA"
                            select new DropDownListVM
                            {
                                Id = dept.DepartmentId,
                                Text = dept.DepartmentName,
                                Value = dept.DepartmentName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "PROPERTYCATEGORY")
            {
                var list = (from category in _fMSUnitOfWork.DbEntityContext.Set<GeneralCategoryMaster>()
                            select new DropDownListVM
                            {
                                Id = category.CategoryId,
                                Text = category.CategoryName,
                                Value = category.CategoryName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "PropertyTypeByCategory".ToUpperInvariant())
            {
                var list = (from property in _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>()
                            where property.CategoryId == ddvm.TypeId
                            select new DropDownListVM
                            {
                                Id = property.TypeId,
                                Text = property.PropertyType,
                                Value = property.PropertyType,
                                TypeId = ddvm.TypeId
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "BANK")
            {
                var list = (from bank in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                                //where bank.bankId == ddvm.TypeId
                            select new DropDownListVM
                            {
                                Id = bank.bankId,
                                Text = bank.bankName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "BankBranch".ToUpperInvariant())
            {
                var list = (from bank in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>()
                            where bank.bankId == ddvm.TypeId
                            select new DropDownListVM
                            {
                                Id = bank.branchId,
                                Text = bank.branchName
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ddvm.FilterType.ToUpperInvariant() == "CONFIGURATION")
            {
                var list = (from cfg in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                            where cfg.ConfigType == ddvm.Type
                            select new DropDownListVM
                            {
                                Id = cfg.ConfigId.Value,
                                Text = cfg.ConfigValue,
                                Type = cfg.ConfigType
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
        }

        public DataSourceResult GetUserListByTypeAsDataSource(DataSourceRequest request, DropDownListVM ddvm)
        {
            var list = (from usr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>()
                        where usr.IsActive == true && (ddvm.FilterType == null || usr.UserProfile == ddvm.FilterType)
                        select new UserViewModel
                        {
                            UserRefId = usr.UserRefId,
                            UserName = usr.UserName,
                            FirstName = usr.UserName,
                            MiddleName = usr.MiddleName,
                            LastName = usr.LastName,
                            Email = usr.Email,
                            Mobile = usr.Mobile,
                            UserProfile = usr.UserProfile,
                            UserProfileId = usr.UserProfileId,
                            OptionalId = usr.OptionalId
                        });
            return list?.ToDataSourceResult(request);
        }

        public UserViewModel GetUserDetailByRefId(int refid)
        {
            var user = (from usr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>()
                        where usr.UserRefId == refid && usr.IsActive == true
                        select new UserViewModel
                        {
                            UserRefId = usr.UserRefId,
                            UserName = usr.UserName,
                            FirstName = usr.UserName,
                            MiddleName = usr.MiddleName,
                            LastName = usr.LastName,
                            Email = usr.Email,
                            Mobile = usr.Mobile,
                            UserProfile = usr.UserProfile,
                            UserProfileId = usr.UserProfileId,
                            OptionalId = usr.OptionalId
                        }).FirstOrDefault();
            return user;
        }

        public UserViewModel GetUserDetailByUsername(string username)
        {
            var user = (from usr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>()
                        where usr.UserName == username && usr.IsActive == true
                        select new UserViewModel
                        {
                            UserRefId = usr.UserRefId,
                            UserName = usr.UserName,
                            FirstName = usr.UserName,
                            MiddleName = usr.MiddleName,
                            LastName = usr.LastName,
                            Email = usr.Email,
                            Mobile = usr.Mobile,
                            UserProfile = usr.UserProfile,
                            UserProfileId = usr.UserProfileId,
                            OptionalId = usr.OptionalId
                        }).FirstOrDefault();
            return user;
        }

        public DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, DepartmentDivisionVM ddvm)
        {
            if (ddvm.DepartmentType == "PIMS")
            {
                var list = (from dept in _pIMSUnitOfWork.DbEntityContext.Set<DepartmentMst>()
                            where dept.IsActive == true
                            select new DepartmentDivisionVM
                            {
                                Id = dept.departmentId,
                                DepartmentId = dept.departmentId,
                                Department = dept.departmentName,
                                DepartmentType = "PIMS",
                                PIMS_DepartmentId = dept.departmentId,
                                IsWorkCircle = false
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>()
                            where dept.IsActive == true
                            select new DepartmentDivisionVM
                            {
                                Id = dept.DepartmentId,
                                DepartmentId = dept.DepartmentId,
                                Department = dept.DepartmentName,
                                DepartmentType = dept.DeptType,
                                PIMS_DepartmentId = dept.PIMS_DepartmentId,
                                IsWorkCircle = dept.IsWorkCircle
                            });
                return list?.ToDataSourceResult(request);
            }

        }

        public DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DepartmentDivisionVM ddvm)
        {
            var list = (from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                        where dvzn.IsActive == true
                        && (ddvm.DepartmentId == null || dvzn.DepartmentId == ddvm.DepartmentId)
                        select new DepartmentDivisionVM
                        {
                            Id = dvzn.Id,
                            DivisionId = dvzn.DivisionId,
                            Division = dvzn.DivisionName,
                            DivisionCode = dvzn.DivisionCode,
                            DepartmentId = dvzn.DepartmentId,
                            Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == dvzn.DepartmentId).DepartmentName,
                            PIMS_DepartmentId = dvzn.PIMSDeptId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChangeRequestTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel ddvm)
        {
            var list = (from cr in _fMSUnitOfWork.DbEntityContext.Set<ChangeRequestType>()
                        where cr.IsActive == true && (ddvm.RequestType == null || cr.RequestType.ToUpper() == ddvm.RequestType.ToUpper())
                        select new ChangeRequestViewModel
                        {
                            Id = cr.Id,
                            RequestId = cr.RequestId,
                            RequestType = cr.RequestType,
                            Description = cr.Description,
                            Priority = cr.Priority,
                            IsActive = cr.IsActive
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetFinanialYearListAsDataSource(DataSourceRequest request, FinancialYearVM fyvm)
        {
            var list = (from fnyr in _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>()
                        select new FinancialYearVM
                        {
                            Id = fnyr.Id,
                            FYYearCode = fnyr.FYYearCode,
                            FinancialYearCode = fnyr.FYYearCode,
                            FYStartDate = fnyr.FYStartDate,
                            FYEndDate = fnyr.FYEndDate,
                            IsActive = fnyr.IsActive,
                            IsCurrentFinancialYear = fnyr.IsCurrentFinancialYear,
                            NoidaBudgetAmount = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(c => c.FinancialYearId == fnyr.Id).OpeningBalance,
                            PrimaryBudgetId = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().FirstOrDefault(c => c.FinancialYearId == fnyr.Id).Id
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetWorkcodeListAsDataSource(DataSourceRequest request, WorkCodeViewModel wcvm)
        {
            var list = (from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        from bt in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().Where(b => b.BudgetTypeId == wc.WorkCodeTypeId).DefaultIfEmpty()
                        from fy in _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().Where(f => f.IsCurrentFinancialYear == true).DefaultIfEmpty()
                        from pb in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudget>().Where(p => p.FinancialYearId == fy.Id).DefaultIfEmpty()
                        where wc.IsActive == true && wc.WorkType.Trim() != "DEDUCTION"
                        && (wcvm.DepartmentId == null || wc.DepartmentId == wcvm.DepartmentId)
                        && (wcvm.WorkDepartmentId == null || wc.WorkDepartmentId == wcvm.WorkDepartmentId)
                        && (wcvm.WorkCodeTypeId == null || wc.WorkCodeTypeId == wcvm.WorkCodeTypeId)
                        && (wcvm.WorkId == 0 || wc.WorkId == wcvm.WorkId)
                        && (wcvm.LedgerId == null || wc.LedgerId == wcvm.LedgerId)
                        select new WorkCodeViewModel
                        {
                            WorkId = wc.WorkId,
                            WorkCodeId = wc.WorkCodeId,
                            WorkCodeDescription = wc.WorkCodeDescription,
                            WorkAccountCode = wc.WorkAccountCode,
                            DepartmentId = wc.DepartmentId,
                            WorkDepartmentId = wc.WorkDepartmentId,
                            DivisionId = wc.WorkDepartmentId,
                            LedgerId = wc.LedgerId,
                            WorkCodeTypeId = wc.WorkCodeTypeId,
                            WorkCodeType = bt != null ? bt.BudgetTypeName : "",
                            LegacyAccountCode = wc.LegacyAccountCode,
                            LedgerName = wc.COALedgerDetail.LedgerName,
                            LedgerTypeId = wc.COALedgerDetail.AccountCategoryId,
                            LedgerType = wc.COALedgerDetail.COACategoryMaster.AccountCategoryDescription,
                            IsActive = wc.IsActive,
                            Department = wc.DepartmentMaster.DepartmentName,
                            Division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(w => w.DivisionId == wc.WorkDepartmentId).DivisionName,
                            WorkDepartment = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(w => w.DivisionId == wc.WorkDepartmentId).DivisionName,
                            IsBudgetAllocated = _fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().FirstOrDefault(b => b.WorkCodeId == wc.WorkId && b.BudgetId == pb.Id) != null ? true : false,
                            WorkCodeBudget = pb != null ? (_fMSUnitOfWork.DbEntityContext.Set<BudgetAllocationDetail>().FirstOrDefault(b => b.WorkCodeId == wc.WorkId && b.BudgetId == pb.Id).BudgetAmount) : 0,
                            FinancialYearCode = fy.FYYearCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBankListAsDataSource(DataSourceRequest request, BankViewModel bvm)
        {
            var list = (from bnk in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                        where bnk.IsActive == true
                        select new BankViewModel
                        {
                            Id = bnk.bankId,
                            BankId = bnk.bankId,
                            BankName = bnk.bankName,
                            BankType = bnk.BankType,
                            IsActive = bnk.IsActive,
                            IsOnline = bnk.Is_Online,
                            IsOffline = bnk.Is_Offline,
                            IsNGT = bnk.Is_NGT
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBanksBranchListAsDataSource(DataSourceRequest request, BankViewModel bvm)
        {
            var list = (from bnk in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>()
                        where bnk.IsActive == true && (bvm.BankId == null || bnk.bankId == bvm.BankId)
                        select new BankViewModel
                        {
                            Id = bnk.branchId,
                            BranchId = bnk.branchId,
                            BankId = bnk.bankId,
                            BankName = bnk.BankMaster.bankName,
                            BranchName = bnk.branchName,
                            BankType = bnk.BankMaster.BankType,
                            AccountNumber = bnk.accountNumber,
                            IFSCcode = bnk.IFSCcode,
                            BanksBranchCode = bnk.Bank_BranchCode,
                            BranchLedgerId = bnk.BranchLedgerId,
                            BranchType = bnk.BranchType,
                            Prefix = bnk.Prefix,
                            FixedAccountNumber = bnk.FixedAccountNumber,
                            IsNGT = bnk.Is_NGT,
                            OnlineChallanText = bnk.OnlineChallanText,
                            OfflineChallanText = bnk.OfflineChallanText,
                            IsChallanAccount = bnk.IsChallanAccount,
                            IsDebitAccount = bnk.IsDebitAccount,
                            IsCreditAccount = bnk.IsCreditAccount,
                            IsAccountOffline = bnk.IsAccountOffline,
                            IsAccountOnline = bnk.IsAccountOnline
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChallanReceiptHeadAsDataSource(DataSourceRequest request)
        {
            var list = (from receipt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                        where receipt.IsActive == true
                        select new DropDownListVM
                        {
                            Text = receipt.ReceiptHead,
                            Id = receipt.ReceiptId.Value
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChallanReceiptSubHeadAsDataSource(DataSourceRequest request, int? id)
        {
            var list = (from receipt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>()
                        where receipt.IsActive == true && (id == null || receipt.ReceiptRefId == id)
                        select new DropDownListVM
                        {
                            Text = receipt.ReceiptSubHead,
                            Id = receipt.ReceiptSubHeadId.Value,
                            RefId = receipt.ReceiptRefId.Value,
                            LedgerId = receipt.LedgerId != null ? receipt.LedgerId.Value : 0,
                            IsGSTApplied = receipt.IsGSTApplied
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetRegistrationIdListAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            if (model.FilterType.ToUpperInvariant() == "RID" || model.TypeId == 1 || model.TypeId == 2)
            {
                var ridList = (from alotment in _pIMSUnitOfWork.DbEntityContext.Set<AllotmentMaster>()
                               where alotment.isActive == 1 && (model.Id == 0 || alotment.rid == model.Id)
                               select new DropDownListVM
                               {
                                   Id = alotment.rid,
                                   Text = alotment.rid.ToString(),
                                   Value = alotment.rid.ToString()
                               });
                return ridList?.ToDataSourceResult(request);
            }
            else if (model.FilterType.ToUpperInvariant() == "EMPLOYEE" || model.TypeId == 4)
            {
                var list = (from emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>()
                            where emp.StatusId == 1 && (model.Id == 00 || emp.EmployeeId == model.Id)
                            select new DropDownListVM
                            {
                                Text = emp.EmployeeId.ToString(),
                                Id = emp.EmployeeId,
                                Value = emp.EmployeeId.ToString()
                            }).ToList();
                return list.ToDataSourceResult(request);
            }
            else if (model.FilterType.ToUpperInvariant() == "GA" || model.TypeId == 3)
            {
                var list = (from prop in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyAllotment>()
                            where (model.Id == 0 || prop.AllocationId == model.Id)
                            select new DropDownListVM
                            {
                                Text = prop.AllocationId.ToString(),
                                Id = prop.AllocationId,
                                Value = prop.AllocationId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
        }

        public ReceiptChallanViewModel GetApplicantDetailForChallanById(ReceiptChallanViewModel model)
        {
            if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByRegistrationId(model);
            }
            else if (model.ActionType == FMSConstant.NOT_REGISTERED && model.ChallanTypeId == 1)
            {
                model = GetPropertyDetailByPropertyNo(model);
            }
            else if (model.ChallanTypeId == 2)
            {
                model = GetPropertyDetailByConsumerId(model);
            }
            else if (model.ActionType == FMSConstant.REGISTERED && model.ChallanTypeId == 3)
            {
                model = GetPropertyDetailByAllocationId(model);
            }
            else if (model.ChallanTypeId == 4)
            {
                model = GetEmployeeDetailsByIdForChallan(model);
            }
            return model;
        }
        private ReceiptChallanViewModel GetPropertyDetailByRegistrationId(ReceiptChallanViewModel model)
        {
            //var detail = (from alotment in _pIMSUnitOfWork.DbEntityContext.Set<AllotmentMaster>()
            //              join aplicant in _pIMSUnitOfWork.DbEntityContext.Set<ApplicationDetail>() on alotment.rid equals aplicant.registrationId
            //              join property in _pIMSUnitOfWork.DbEntityContext.Set<SchemePropTran>() on alotment.propertyId equals property.propertyId
            //              join depatmnt in _pIMSUnitOfWork.DbEntityContext.Set<DepartmentMst>() on alotment.departmentId equals depatmnt.departmentId
            //              where alotment.rid == model.RegistrationId
            //              select new ReceiptChallanViewModel
            //              {
            //                  RegistrationId = alotment.rid,
            //                  DepartmentId = alotment.departmentId,
            //                  Department = depatmnt.departmentName,
            //                  SectorId = property.sectorId,
            //                  Sector = property.sectorId == null ? string.Empty : property.SectorMst.sectorName,
            //                  BlockId = property.blockId,
            //                  Block = property.blockId == null ? string.Empty : property.BlockMst.blockName,
            //                  PlotNo = property.propertyNo,
            //                  Allottee = aplicant.tGender == RegistationType.Company ? (string.IsNullOrEmpty(aplicant.T_Company_Name) ? aplicant.tFirstName : aplicant.T_Company_Name) : aplicant.tFirstName + " " + (string.IsNullOrEmpty(aplicant.tMiddleName) ? string.Empty : aplicant.tMiddleName + " ") + aplicant.tLastName,
            //                  //ApplicantType = aplicant.tGender,
            //                  Address = aplicant.tCorrespondanceAdd,
            //                  MobileNo = aplicant.tMobileNumber,
            //                  Email = aplicant.tEmail,
            //                  PAN = aplicant.tPan,
            //                  GSTNo = aplicant.tGSTNo
            //              }).FirstOrDefault();
            //if (detail != null)
            //{
            //    //var functional = GetData<FunctionalDetail>().Where(f => f.Rid == detail.Rid).ToList().OrderByDescending(o => o.RequestNo).FirstOrDefault();
            //    //detail.IsPropertyFunctional = functional != null ? true : false;
            //    //var mortgage = GetData<MortgageDetail>().Where(m => m.RID == detail.Rid).ToList().OrderByDescending(o => o.RequestNo).FirstOrDefault();
            //    //detail.IsMortgaged = mortgage != null ? true : false;
            //    //var leaserent = GetData<LeaseRentPayment>().FirstOrDefault(l => l.RegistrationId == detail.Rid && l.IsOneTimeLeasePaid == true);
            //    //detail.IsOneTimeLeasePaid = leaserent != null ? true : false;
            //    //detail.IsTotalPremiumPaid = false;
            //    //var leaseDeed = GetData<RegistryDetail>().FirstOrDefault(r => r.Rid == detail.Rid);
            //    //detail.IsLeaseDeadDone = leaseDeed != null ? true : false;
            //    //detail.LeaseDeedDate = leaseDeed != null ? leaseDeed.RegistryDoneDate : null;

            //    //PropertyAllotteeViewModel allottee = _pIMSUnitOfWork._context.Database.SqlQuery<PropertyAllotteeViewModel>("select * from ApplicationDetails where registrationId="+detail.Rid);
            //    //detail.GST_No = allottee != null ? allottee.tGSTNo : null;
            //}
            //return detail;

            var _property = (from alotment in _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>()
                             join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on alotment.DepartmentId equals dept.DepartmentId
                             let catgr = _fMSUnitOfWork.DbEntityContext.Set<GeneralCategoryMaster>().FirstOrDefault(x => x.CategoryId == dept.CategoryId)
                             let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x=>x.DepartmentId==alotment.DepartmentId && x.IsActive==true)
                             where alotment.RegistrationId == model.RegistrationId
                             select new ReceiptChallanViewModel
                             {
                                 RegistrationId = alotment.RegistrationId,
                                 DepartmentId = alotment.DepartmentId,
                                 Department = alotment.Department,
                                 DivisionId = dvzn.DivisionId,
                                 Division = dvzn.DivisionName,
                                 SectorId = alotment.SectorId,
                                 Sector = alotment.SectorName,
                                 BlockId = alotment.BlockId,
                                 Block = alotment.BlockName,
                                 PlotNo = alotment.PlotNo,
                                 Allottee = alotment.AllotteeName,
                                 Applicant = alotment.AllotteeName,
                                 Address = alotment.AllotteeAddress,
                                 MobileNo = alotment.MobileNo,
                                 Email = alotment.Email,
                                 PAN = alotment.PAN,
                                 GSTNo = alotment.GSTNo,
                                 CategoryTypeId = dept.CategoryId,
                                 CategoryType = catgr != null ? catgr.CategoryName : ""
                             }).FirstOrDefault();
            
            return _property;
        }
        private ReceiptChallanViewModel GetPropertyDetailByPropertyNo(ReceiptChallanViewModel model)
        {
            //var detail = (from property in _pIMSUnitOfWork.DbEntityContext.Set<SchemePropTran>()
            //              from alotment in _pIMSUnitOfWork.DbEntityContext.Set<AllotmentMaster>().Where(a => a.propertyId == property.propertyId).DefaultIfEmpty()
            //              from aplicant in _pIMSUnitOfWork.DbEntityContext.Set<ApplicationDetail>().Where(r => r.registrationId == alotment.rid).DefaultIfEmpty()
            //              join depatmnt in _pIMSUnitOfWork.DbEntityContext.Set<DepartmentMst>() on alotment.departmentId equals depatmnt.departmentId
            //              where property.sectorId == model.SectorId
            //              && (model.BlockId == null || property.blockId == model.BlockId)
            //              && property.propertyNo == model.PlotNo && (alotment == null || alotment.isActive == 1)
            //              select new ReceiptChallanViewModel
            //              {
            //                  RegistrationId = alotment.rid,
            //                  DepartmentId = alotment.departmentId,
            //                  Department = depatmnt.departmentName,
            //                  SectorId = property.sectorId,
            //                  Sector = property.sectorId == null ? string.Empty : property.SectorMst.sectorName,
            //                  BlockId = property.blockId,
            //                  Block = property.blockId == null ? string.Empty : property.BlockMst.blockName,
            //                  PlotNo = property.propertyNo,
            //                  Allottee = aplicant.tGender == RegistationType.Company ? (string.IsNullOrEmpty(aplicant.T_Company_Name) ? aplicant.tFirstName : aplicant.T_Company_Name) : aplicant.tFirstName + " " + (string.IsNullOrEmpty(aplicant.tMiddleName) ? string.Empty : aplicant.tMiddleName + " ") + aplicant.tLastName,
            //                  //ApplicantType = aplicant.tGender,
            //                  Address = aplicant.tCorrespondanceAdd,
            //                  MobileNo = aplicant.tMobileNumber,
            //                  Email = aplicant.tEmail,
            //                  PAN = aplicant.tPan,
            //                  GSTNo = "" //aplicant.tgst,
            //              }).FirstOrDefault();
            //return detail;

            var detail = (from property in _fMSUnitOfWork.DbEntityContext.Set<VUPropertyAllotmentSummary>()
                          join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on property.DepartmentId equals dept.DepartmentId
                          let catgr = _fMSUnitOfWork.DbEntityContext.Set<GeneralCategoryMaster>().FirstOrDefault(x=>x.CategoryId == dept.CategoryId)
                          let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x => x.DepartmentId == property.DepartmentId && x.IsActive == true)
                          where property.SectorId == model.SectorId
                          && (model.BlockId == null || property.BlockId == model.BlockId)
                          && property.PlotNo.Trim() == model.PlotNo.Trim()
                          select new ReceiptChallanViewModel
                          {
                              RegistrationId = property.RegistrationId,
                              DepartmentId = property.DepartmentId,
                              Department = property.Department,
                              DivisionId = dvzn.DivisionId,
                              Division = dvzn.DivisionName,
                              SectorId = property.SectorId,
                              Sector = property.SectorName,
                              BlockId = property.BlockId,
                              Block = property.BlockName,
                              PlotNo = property.PlotNo,
                              Allottee = property.AllotteeName,
                              Applicant = property.AllotteeName,
                              Address = property.AllotteeAddress,
                              MobileNo = property.MobileNo,
                              Email = property.Email,
                              PAN = property.PAN,
                              GSTNo = property.GSTNo,
                              CategoryTypeId = dept.CategoryId,
                              CategoryType = catgr != null ? catgr.CategoryName : ""
                          }).FirstOrDefault();
            return detail;
        }
        private ReceiptChallanViewModel GetPropertyDetailByConsumerId(ReceiptChallanViewModel model)
        {
            var _sector = !string.IsNullOrEmpty(model.Sector.Trim()) ? _fMSUnitOfWork.DbSetRepository<SectorMaster>().Where(s => s.SectorName.Trim() == model.Sector.Trim()).FirstOrDefault() : null;
            var _block = !string.IsNullOrEmpty(model.Block.Trim()) ? _fMSUnitOfWork.DbSetRepository<BlockMaster>().Where(s => s.BlockName == model.Block).FirstOrDefault() : null;
            var _department = !string.IsNullOrEmpty(model.Department.Trim()) ? _fMSUnitOfWork.DbSetRepository<DepartmentMaster>().Where(s => s.DepartmentName == model.Department.Trim()).FirstOrDefault() : null;
            model.SectorId = _sector != null ? _sector.SectorId : 211;
            model.BlockId = _block != null ? _block.BlockId : 1;
            model.DepartmentId = _department != null ? _department.DepartmentId : 94;
            return model;
        }
        private ReceiptChallanViewModel GetPropertyDetailByAllocationId(ReceiptChallanViewModel model)
        {
            var _property = (from gpa in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyAllotment>()
                             join gpm in _fMSUnitOfWork.DbEntityContext.Set<GeneralPropertyMaster>() on gpa.PropertyId equals gpm.PropertyId
                             join pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>() on gpa.PartyId equals pat.PartyId
                             join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on gpm.DepartmentId equals dept.DepartmentId
                             join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on gpm.DivisionId equals dvzn.DivisionId
                             let sect = _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().FirstOrDefault(x => x.SectorId == gpm.SectorId)
                             let bloc = _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>().FirstOrDefault(x => x.BlockId == gpm.BlockId)
                             let type = _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>().FirstOrDefault(x => x.TypeId == gpm.TypeId)
                             let catg = _fMSUnitOfWork.DbEntityContext.Set<GeneralCategoryMaster>().FirstOrDefault(x => x.CategoryId == gpm.CategoryId)
                             where gpa.AllocationId == model.RegistrationId
                             select new ReceiptChallanViewModel
                             {
                                 RegistrationId = gpa.AllocationId,
                                 DepartmentId = gpm.DepartmentId,
                                 Department = dept.DepartmentName,
                                 DivisionId = dvzn.DivisionId,
                                 Division = dvzn.DivisionName,
                                 Allottee = pat.PartyName,
                                 Applicant = pat.PartyName,
                                 Address = pat.CorrespondenceAddress,
                                 MobileNo = pat.MobileNo,
                                 Email = pat.EmailId,
                                 PAN = pat.PanNo,
                                 GSTNo = pat.GSTNo,
                                 SectorId = gpm.SectorId,
                                 Sector = sect != null ? sect.SectorName : "",
                                 BlockId = gpm.BlockId,
                                 Block = bloc != null ? bloc.BlockName : "",
                                 PlotNo = gpm.PlotNo,
                                 CategoryTypeId = gpm.CategoryId,
                                 CategoryType = catg != null ? catg.CategoryName : "",
                                 PropertyTypeId = gpm.TypeId,
                                 PropertyType = type.PropertyType,
                                 ControlNo = gpa.ControlNo.ToString(),
                                 FormNumber = gpa.FormNo
                             }).FirstOrDefault();
            return _property;
        }
        private ReceiptChallanViewModel GetEmployeeDetailsByIdForChallan(ReceiptChallanViewModel model)
        {
            //var employee = _fMSUnitOfWork.DbEntityContext.Set<EmployeeMaster>().FirstOrDefault(f => f.EmployeeId == model.RegistrationId);
            //if (employee != null)
            //{
            //    model.Allottee = employee.EmployeeName;
            //    model.EmployeeName = employee.EmployeeName;
            //    model.Department = "Salary & Bill";
            //    model.DepartmentId = 80;
            //}
            var employee = _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>().FirstOrDefault(f => f.EmployeeId == model.RegistrationId);
            if (employee != null)
            {
                model.Allottee = employee.EmployeeName;
                model.Applicant = employee.EmployeeName;
                model.EmployeeName = employee.EmployeeName;
                model.Address = employee.CorrespondAddress;
                model.EmployeeCode = employee.EmployeeCode;
                model.MobileNo = employee.MobileNo;
                model.Email = employee.Email;
                model.PAN = employee.PAN;
                model.EmployeeCode = employee.EmployeeCode;
                model.Department = "SALARY AND BILL";
                model.DepartmentId = 80;
                model.DivisionId = 1061;
                model.Division = "SALARY AND BILL";
                model.PropertyTypeId = 49;
                model.PropertyType = "NOIDA STAFF";
                model.CategoryTypeId = 1;
                model.CategoryType = "GOVERNMENT OFFICE";
            }

            return model;
        }

        public ReceiptChallanViewModel SaveAndGenerateChallan(ReceiptChallanViewModel model)
        {
            //var _SessionProvider = new SessionProvider();
            //var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
            var flag = true;
            if (flag == true)
            {
                decimal? total = 0;
                var _BankAc = new BranchMaster();
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                model.FinancialYear = string.IsNullOrEmpty(model.FinancialYear) ? _FY.FYYearCode : model.FinancialYear;
                var _divisionId = model.DivisionId == null ? (model.CategoryTypeId == null ? 0 : model.CategoryTypeId) : model.DivisionId; //Centeral Account -- 1072
                if (_divisionId > 0)
                {
                    var _Division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(f => f.DivisionId == _divisionId && f.IsActive==true);
                    model.CategoryType = _Division != null ? _Division.DivisionName : "";
                    model.Division = _Division != null ? _Division.DivisionName : "";
                }
                else
                {
                    var _Department = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(f => f.DepartmentId == model.DepartmentId && f.IsActive == true);
                    
                    model.CategoryType = _Department != null ? _Department.DivisionName : "";
                    model.Division = _Department != null ? _Department.DivisionName : "";
                }

                if (string.IsNullOrEmpty(model.Department))
                {
                    model.Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(x => x.DepartmentId == model.DepartmentId).DepartmentName;
                }

                if (string.IsNullOrEmpty(model.PropertyType))
                {
                    var _type = _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>().FirstOrDefault(x => x.TypeId == model.PropertyTypeId);
                    model.PropertyType = _type != null ? _type.PropertyType : "";
                }

                if(model.PropertyTypeId == null)
                {
                    model.PropertyTypeId = model.DepartmentId;
                }

                if (string.IsNullOrEmpty(model.BankAccountNumber)){
                    _BankAc = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().Where(c => c.branchId == model.BranchId).FirstOrDefault();
                    model.BankAccountNumber = _BankAc.accountNumber;
                }

                ChallanMaster challanMaster = new ChallanMaster
                {
                    Rid = model.RegistrationId,
                    Department_Id = model.DepartmentId,
                    Sector_Id = model.SectorId,
                    Block_Id = model.BlockId,
                    Plot_No = model.PlotNo,
                    Allottee = model.Allottee,
                    Address = model.Address,
                    Mobile_No = model.MobileNo,
                    Email = model.Email,
                    Bank_Id = model.BankId,
                    Branch_Id = model.BranchId,
                    //challanMaster.Account_Number = model.Account_Number; //filled by virtual account number
                    IFSCCode = model.IFSCCode,
                    ChallanTypeId = model.ChallanTypeId,
                    Created_Date = DateTime.Now,
                    Generate_Date = DateTime.Now,
                    Created_By = _LoginUser != null ? _LoginUser.UserID : 0,
                    Is_Active = true,
                    Is_Verified = false,
                    PAN = model.PAN,
                    GST_No = model.GSTNo,
                    Sector_Name = model.Sector,
                    Block_Name = model.Block,
                    CategoryTypeId = model.CategoryTypeId,
                    ReceivedFromOrg = model.ReceivedOrg,
                    ReceivedFrom = model.ReceivedBank,
                    FormNumber = model.FormNumber,
                    OldChallanId = model.OldChallanId,
                    ChequeDate = model.ChequeDate,
                    ChequeNumber = model.ChequeNumber,
                    TotalAmount = model.TotalAmount,
                    PaymentMode = model.PaymentMode.ToUpperInvariant(),
                    BankAccountNumber = model.BankAccountNumber,
                    FinancialYear = model.FinancialYear,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    DueDate = model.DueDate,
                    PropertyTypeId = model.PropertyTypeId
                };

                _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().Add(challanMaster);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();


                var challanId = challanMaster.Id;
                model.Id = challanMaster.Id;
                model.ChallanId = challanMaster.Challan_Id;
                model.BankName = _fMSUnitOfWork.DbEntityContext.Set<BankMaster>().FirstOrDefault(b => b.bankId == model.BankId).bankName;
                
                if (model.ActionType.ToUpper(CultureInfo.CurrentCulture) == "LOCALHOST")
                {
                    _BankAc = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().Where(c => c.branchId == model.BranchId).FirstOrDefault();
                }
                else
                {
                    _BankAc = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().Where(c => c.bankId == model.BankId && c.IsActive == true && c.BranchType == "Debit").FirstOrDefault();
                }

                if (model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_RTGS_NEFT_IMPS.ToUpperInvariant() || model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_RTGS_NEFT.ToUpperInvariant())
                {
                    challanMaster.Account_Number = !string.IsNullOrEmpty(_BankAc.Prefix) ? _BankAc.Prefix + model.ChallanId : _BankAc.accountNumber;
                    model.AccountNo = challanMaster.Account_Number;
                }
                else if (model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_DD_CASH_FT.ToUpperInvariant())
                {
                    if (model.BankId == 15)
                    {
                        challanMaster.Account_Number = !string.IsNullOrEmpty(_BankAc.FixedAccountNumber) ? _BankAc.FixedAccountNumber + model.ChallanId : (!string.IsNullOrEmpty(_BankAc.Prefix) ? _BankAc.Prefix + model.ChallanId : _BankAc.accountNumber);
                    }
                    else
                    {
                        challanMaster.Account_Number = !string.IsNullOrEmpty(_BankAc.FixedAccountNumber) ? _BankAc.FixedAccountNumber : (!string.IsNullOrEmpty(_BankAc.Prefix) ? _BankAc.Prefix + model.ChallanId : _BankAc.accountNumber);
                    }
                    model.AccountNo = challanMaster.Account_Number;
                }
                else
                {
                    challanMaster.Account_Number = model.AccountNo;
                }
                List<ChallanTran> challanTrans = new List<ChallanTran>();
                List<ChallanTransactionDetail> _ChallanTransactionList = new List<ChallanTransactionDetail>();
                foreach (var data in model.ReceiptTransactionList)
                {
                    if (data != null && (data.ReceiptSubHeadId == 622 || data.ReceiptSubHeadId == 633 || data.ReceiptSubHeadId == 635 || data.ReceiptSubHeadId == 649))
                    {
                        data.HeadAmount = decimal.Negate(data.HeadAmount.Value);
                    }

                    ChallanTran trans = new ChallanTran
                    {
                        Rid = model.RegistrationId,
                        Challan_Master_Id = model.Id,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubHeadId,
                        Amount = data.HeadAmount,
                        EmployeeCode = data.EmployeeCode,
                        EmployeeName = data.EmployeeName,
                        Is_Active = true,
                        Created_By = _LoginUser != null ? _LoginUser.UserID : 0,
                        Created_Date = DateTime.Now
                    };

                    ChallanTransactionDetail _Transaction = new ChallanTransactionDetail
                    {
                        Rid = model.RegistrationId,
                        Challan_Master_Id = model.Id,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubHeadId,
                        Head_Amount = data.HeadAmount,
                        CGST_Amount = data.CGSTAmount,
                        SGST_Amount = data.SGSTAmount,
                        IGST_Amount = data.IGSTAmount,
                        Is_Active = true,
                        Created_By = _LoginUser != null ? _LoginUser.UserID : 0,
                        Created_Date = DateTime.Now
                    };

                    challanTrans.Add(trans);
                    _ChallanTransactionList.Add(_Transaction);
                    total = total + data.HeadAmount;
                }

                ChallanExtension _Extension = new ChallanExtension
                {
                    ChallanId = challanId,
                    DivisionId = model.DivisionId,
                    JalChallanId = model.OldChallanId,
                    ConsumerNo = model.ConsumerNumber,
                    PropertyType = model.ConsumerType,
                    Connection = model.ConnectionType,
                    BillPeriod = model.BillPeriod,
                    PipeSize = model.PipeSize,
                    PaymentDueDate = model.DueDate,
                    Description = _LoginUser != null ? "DEPARTMENT PORTAL CHALLAN" : "PUBLIC PORTAL CHALLAN",
                    UDF01 = model.ChallanType,
                    UDF02 = model.Applicant,
                    UDF03 = model.Division,
                    UDF04 = model.PropertyType,
                    UDF05 = _LoginUser != null ? (_LoginUser.UserID != 1613 ? _LoginUser.FullName : null) : null,
                    UDF10 = model.AmountInWords
                };
                _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Add(_Extension);

                model.TotalAmount = total;
                challanMaster.TotalAmount = model.TotalAmount; // add fields
                if (challanTrans.Count > 0)
                {
                    challanTrans.ForEach(x => x.Created_Date = DateTime.Now);
                    _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().AddRange(challanTrans);
                    _fMSUnitOfWork.DbEntityContext.Set<ChallanTransactionDetail>().AddRange(_ChallanTransactionList);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }
                //dbContext.SaveChanges();
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                string challanDetail = string.Empty;
                string applicantDetail = string.Empty;
                string footer = string.Empty;
                if (model.ChallanTypeId == 2)
                {
                    challanDetail = ReceiptChallanExtension.GetNoidaJalChallanChargesTemplate(model);
                    applicantDetail = ReceiptChallanExtension.GetNoidaJalApplicantTemplate(model);
                    footer = ReceiptChallanExtension.GetChallanFooterTemplate(model);
                }
                else
                {
                    challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? ReceiptChallanExtension.GetChallanChargesTable(model) : ReceiptChallanExtension.GetChallanChargesTableForEmployee(model);
                    applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? ReceiptChallanExtension.GetApplicantTable(model) : string.Empty;
                    footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? ReceiptChallanExtension.GetChallanFooterTemplate(model) : ReceiptChallanExtension.GetChallanFooterTemplateForEmployee(model);
                }

                string content = string.Empty;

                if (model.PaymentMode == "Online")
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    challanTemplate = ReceiptChallanExtension.GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                }
                else
                {
                    //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    if (model.ChallanTypeId == 1 || model.ChallanTypeId == 3)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    if (model.ChallanTypeId == 2)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = ReceiptChallanExtension.GetNoidaJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = ReceiptChallanExtension.GetNoidaJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = ReceiptChallanExtension.GetNoidaJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = ReceiptChallanExtension.GetNoidaJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    if (model.ChallanTypeId == 5)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForOther(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }
                    if (model.ChallanTypeId == 4)
                    {
                        model.ChallanType = "Finance";
                        string _sbfooter = ReceiptChallanExtension.GetChallanFooterTemplateForEmployee(model);
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";
                        bankCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                        adminCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + _sbfooter;
                    }

                    challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                }

                var exChallan = _fMSUnitOfWork.DbSetRepository<ChallanMaster>().FirstOrDefault(x => x.Id == model.Id);
                exChallan.Content = challanTemplate;
                exChallan.TotalAmount = total;
                _fMSUnitOfWork.Save();

                var originalChallan = new OriginalChallan();
                originalChallan.ChallanId = model.ChallanId;
                originalChallan.PrintContent = challanTemplate;
                originalChallan.CreatedDate = DateTime.Now;
                var rawChallan = _fMSUnitOfWork.DbSetRepository<OriginalChallan>().Add(originalChallan);
                _fMSUnitOfWork.Save();

                model.HtmlContent = challanTemplate;
                model.ReturnType = "SUCCESS";
                return model;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch; //Constants.Mismatch;
                return model;
            }
        }

        public DataSourceResult GetAccountsOfficerListAsDataSource(DataSourceRequest request, UserViewModel model)
        {
            var user = (from urol in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>()
                        join usr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>() on urol.UserRefId equals usr.UserRefId
                        join rol in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMaster>() on urol.RoleId equals rol.RoleId
                        join app in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>() on urol.RoleId equals app.RoleId
                        where usr.IsActive == true //&& (rol.RoleInDepartment == "AO" || rol.RoleInDepartment == "AccountsOfficer" || rol.RoleInDepartment == "Accountant")
                        && app.ApplicationId == 108
                        select new UserViewModel
                        {
                            UserRefId = usr.UserRefId,
                            UserName = usr.UserName,
                            FirstName = usr.FirstName,
                            MiddleName = usr.MiddleName,
                            LastName = usr.LastName,
                            FullName = usr.FirstName + " " + (usr.MiddleName == null ? usr.LastName : (usr.MiddleName + " " + usr.LastName)),
                            Email = usr.Email,
                            Mobile = usr.Mobile,
                            UserProfile = usr.UserProfile,
                            UserProfileId = usr.UserProfileId,
                            OptionalId = usr.OptionalId
                        }).Distinct();
            return user?.ToDataSourceResult(request);
        }

        public DataSourceResult GetERPUserListAsDataSource(DataSourceRequest request, UserViewModel model)
        {
            var user = (from urol in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>()
                        join usr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>() on urol.UserRefId equals usr.UserRefId
                        join rol in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMaster>() on urol.RoleId equals rol.RoleId
                        join app in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>() on urol.RoleId equals app.RoleId
                        where usr.IsActive == true && (app.ApplicationId == 106 || app.ApplicationId == 107 || app.ApplicationId == 108 || app.ApplicationId == 109)
                        select new UserViewModel
                        {
                            UserRefId = usr.UserRefId,
                            UserName = usr.UserName,
                            FirstName = usr.FirstName,
                            MiddleName = usr.MiddleName,
                            LastName = usr.LastName,
                            FullName = usr.FirstName + " " + (usr.MiddleName == null ? usr.LastName : (usr.MiddleName + " " + usr.LastName)),
                            Email = usr.Email,
                            Mobile = usr.Mobile,
                            UserProfile = usr.UserProfile,
                            UserProfileId = usr.UserProfileId,
                            OptionalId = usr.OptionalId
                        }).Distinct();
            return user?.ToDataSourceResult(request);
        }

        public ERPActionInformationVM SaveERPActionInformation(ERPActionInformationVM model)
        {
            //model.ActionDate = DateTime.Now;
            //model.LoginUserId = _LoginUser.UserID;
            //model.LoginUser = _LoginUser.UserName;
            //model.UserName = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            //model.HostName = System.Net.Dns.GetHostName();
            //model.IPConfiguration = Utility.GetLocalIPAddress();
            //model.SystemName = System.Environment.MachineName;
            //model.SystemModel = System.Environment.OSVersion.ToString();

            model.ActionDate = DateTime.Now;
            model.LoginUserId = _LoginUser.UserID;
            model.LoginUser = _LoginUser.UserName;
            model.UserName = HttpContext.Current.Request.LogonUserIdentity.Name;
            model.HostName = HttpContext.Current.Request.UserHostName;
            model.IPConfiguration = Utility.GetClientIPAddress();
            model.SystemName = HttpContext.Current.Request.UserHostAddress;
            model.SystemModel = System.Environment.OSVersion.ToString();

            var _ActionInfo = mapper.Map<ERPActionInformation>(model);
            _fMSUnitOfWork.DbEntityContext.Set<ERPActionInformation>().Add(_ActionInfo);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();
            return model;
        }

        public DataSourceResult GetERPActionInformationAsDataSource(DataSourceRequest request, ERPActionInformationVM model)
        {
            var list = (from info in _fMSUnitOfWork.DbEntityContext.Set<ERPActionInformation>()
                        select new ERPActionInformation
                        {
                            Id = info.Id,
                            ActionType = info.ActionType,
                            ActionName = info.ActionName,
                            ActionDate = info.ActionDate,
                            ControllerName = info.ControllerName,
                            Description = info.Description,
                            ReferenceId = info.ReferenceId,
                            ReferenceNo = info.ReferenceNo,
                            LoginUserId = info.LoginUserId,
                            LoginUser = info.LoginUser,
                            UserName = info.UserName,
                            HostName = info.HostName,
                            IPConfiguration = info.IPConfiguration,
                            SystemName = info.SystemName,
                            SystemModel = info.SystemModel
                        });
            return list?.ToDataSourceResult(request);
        }

        public ERPActionInformationVM SaveERPUsersActionInformation(ERPActionInformationVM info)
        {
            var _ActionInfo = mapper.Map<ERPActionInformation>(info);
            _fMSUnitOfWork.DbEntityContext.Set<ERPActionInformation>().Add(_ActionInfo);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();
            return info;
        }

        public DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm)
        {
            if(ddlvm.IsRegistrationId == true)
            {
                var list = (from s in _fMSUnitOfWork.DbEntityContext.Set<VUPropertySector>()
                            where s.PIMS_SectorId != null
                            select new DropDownListVM
                            {
                                Id = s.PIMS_SectorId.Value,
                                Text = s.PIMS_SectorName,
                                Value = s.PIMS_SectorName,
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from s in _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>()
                            where s.IsActive == true
                            select new DropDownListVM
                            {
                                Id = s.SectorId,
                                Text = s.SectorName,
                                Value = s.SectorName,
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetBlockListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm)
        {
            if(ddlvm.IsRegistrationId == true)
            {
                var list = (from s in _fMSUnitOfWork.DbEntityContext.Set<VUPropertyBlock>()
                            where s.PIMS_BlockId != null
                            select new DropDownListVM
                            {
                                Id = s.PIMS_BlockId.Value,
                                Text = s.PIMS_BlockName,
                                Value = s.PIMS_BlockName,
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from s in _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>()
                            where s.IsActive==true
                            select new DropDownListVM
                            {
                                Id = s.BlockId,
                                Text = s.BlockName,
                                Value = s.BlockName,
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetBankApiUserListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm)
        {
            var list = (from b in _fMSUnitOfWork.DbEntityContext.Set<Bank_UserMaster>()
                        where b.Is_Active == true
                        select new DropDownListVM
                        {
                            Id = b.UserId,
                            Text = b.UserName,
                            Value = b.Password,
                            Type = b.Bank_BranchCode,
                            RefCode = b.Bank_BranchCode,
                            RefId = b.UserRefId != null ? b.UserRefId.Value : 0
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetApiPaymentModeListAsDataSource(DataSourceRequest request, PaymentModeVM model)
        {
            var list = (from b in _fMSUnitOfWork.DbEntityContext.Set<BankPaymentMode>()
                        where b.IsActive == true && b.BankCode == model.BankCode
                        select new ApiPaymentModeViewModel
                        {
                            Id = b.Id,
                            PaymentMode = b.PaymentMode,
                            BankCode = b.BankCode,
                            ConfigId = b.ConfigId,
                            ModeValue = b.ModeValue,
                            ModeTypeId = b.ModeTypeId,
                            Description = b.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetVendingZoneListAsDataSource(DataSourceRequest request, DepartmentDivisionVM ddvm)
        {
            var list = (from dvzn in _fMSUnitOfWork.DbEntityContext.Set<VendingZoneMaster>()
                        where dvzn.IsActive == true
                        select new DepartmentDivisionVM
                        {
                            Id = dvzn.VZoneId,
                            VendingZoneId = dvzn.VZoneId,
                            VendingZone = dvzn.VendingZone,
                            Department = ""
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPMSConfigurationMasterAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from cfg in _fMSUnitOfWork.DbEntityContext.Set<PMSConfiguration>()
                        where cfg.ConfigType.ToUpper() == model.FilterType.ToUpper()
                        select new DropDownListVM
                        {
                            Id = cfg.ConfigId.Value,
                            RefId = cfg.ConfigId.Value,
                            Text = cfg.ConfigValue,
                            Value = cfg.ConfigValue,
                            RefCode = cfg.ConfigCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetApproverListAsDataSource(DataSourceRequest request, VUApplicationUserVM model)
        {
            var list = (from usr in _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUser>()
                        where (model.ApplicationId == 0 || usr.ApplicationId == model.ApplicationId)
                        && (model.IsActive == null || usr.IsActive == model.IsActive)
                        select new VUApplicationUserVM
                        {
                            UserRefId = usr.UserRefId,
                            UserName = usr.UserName,
                            FirstName = usr.FirstName,
                            MiddleName = usr.MiddleName,
                            LastName = usr.LastName,
                            FullName = usr.FullName,
                            Mobile = usr.Mobile,
                            Email = usr.Email,
                            UserProfile = usr.UserProfile,
                            UserProfileId = usr.UserProfileId,
                            OptionalId = usr.OptionalId,
                            IsActive = usr.IsActive,
                            RoleId = usr.RoleId,
                            RoleType = usr.RoleType,
                            RoleName = usr.RoleName,
                            RoleDescription = usr.RoleDescription,
                            RoleInDepartment = usr.RoleInDepartment,
                            ApplicationId = usr.ApplicationId,
                            ApplicationName = usr.ApplicationName,
                            ApplicationUrl = usr.ApplicationUrl
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetFMSConfigurationAsDataSource(DataSourceRequest request, DropDownListVM model)
        {
            var list = (from cfg in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                        where cfg.ConfigType.ToUpper() == model.FilterType.ToUpper()
                        select new DropDownListVM
                        {
                            Id = cfg.ConfigId.Value,
                            RefId = cfg.ConfigId.Value,
                            Text = cfg.ConfigValue,
                            Value = cfg.ConfigValue,
                            RefCode = cfg.ConfigCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPropertyTypeListAsDataSource(DataSourceRequest request, DropDownListVM ddlvm)
        {
            var _typeList = (from ptype in _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>()
                             join catgr in _fMSUnitOfWork.DbEntityContext.Set<GeneralCategoryMaster>() on ptype.CategoryId equals catgr.CategoryId
                             where (ddlvm.RefId == 0 || ptype.CategoryId == ddlvm.RefId)
                             select new DropDownListVM
                             {
                                 Id = ptype.TypeId,
                                 Text = ptype.PropertyType,
                                 Value = ptype.TypeId.ToString(),
                                 TypeId = ptype.TypeId,
                                 Type = ptype.PropertyType,
                                 RefId = catgr.CategoryId,
                                 RefType = catgr.CategoryName
                             });
            return _typeList?.ToDataSourceResult(request);
        }

        public List<AccountViewModel> GetAccountLedgerListByType(AccountViewModel model)
        {
            var list = new List<AccountViewModel>();
            if (!string.IsNullOrEmpty(model.FilterType) && model.FilterType.ToUpperInvariant() == "CATEGORY")
            {
                list = (from cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>()
                        select new AccountViewModel
                        {
                            Id = cat.AccountCategoryId,
                            AccountId = cat.AccountCategoryId,
                            AccountCategoryId = cat.AccountCategoryId,
                            AccountTypeId = cat.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountName = cat.AccountCategoryDescription,
                            AccountType = cat.AccountCategoryDescription,
                            LedgerId = cat.AccountCategoryId,
                            LedgerName = cat.AccountCategoryDescription,
                            FilterType = model.FilterType
                        }).ToList();
            }
            if (!string.IsNullOrEmpty(model.FilterType) && model.FilterType.ToUpperInvariant() == "ACCOUNT_HEAD")
            {
                list = (from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join atp in _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>() on lzr.AccountTypeId equals atp.AccountTypeId
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on lzr.AccountCategoryId equals cat.AccountCategoryId
                        where lzr.AccountTypeId == 2
                        && (model.AccountCategoryId == null || lzr.AccountCategoryId == model.AccountCategoryId)
                        select new AccountViewModel
                        {
                            Id = lzr.LedgerId,
                            AccountCategoryId = lzr.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = lzr.AccountTypeId,
                            AccountType = atp.AccountCategoryDescription,
                            AccountId = lzr.LedgerId,
                            AccountName = lzr.LedgerName,
                            LedgerId = lzr.LedgerId,
                            LedgerName = lzr.LedgerName,
                            FilterType = model.FilterType
                        }).ToList();
            }
            if (!string.IsNullOrEmpty(model.FilterType) && model.FilterType.ToUpperInvariant() == "PRIMARY_ACCOUNT")
            {
                list = (from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join prm in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on lzr.AccountHeadId equals prm.LedgerId
                        join atp in _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>() on lzr.AccountTypeId equals atp.AccountTypeId
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on lzr.AccountCategoryId equals cat.AccountCategoryId
                        where lzr.AccountTypeId == 3
                        && (model.AccountCategoryId == null || lzr.AccountCategoryId == model.AccountCategoryId)
                        && (model.AccountHeadId == null || lzr.AccountHeadId == model.AccountHeadId)
                        select new AccountViewModel
                        {
                            Id = lzr.LedgerId,
                            AccountCategoryId = lzr.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = lzr.AccountTypeId,
                            AccountType = atp.AccountCategoryDescription,
                            AccountHeadId = prm.LedgerId,
                            AccountHead = prm.LedgerName,
                            AccountId = lzr.LedgerId,
                            AccountName = lzr.LedgerName,
                            LedgerId = lzr.LedgerId,
                            LedgerName = lzr.LedgerName,
                            FilterType = model.FilterType
                        }).ToList();
            }
            if (!string.IsNullOrEmpty(model.FilterType) && model.FilterType.ToUpperInvariant() == "INTERMEDIATE_ACCOUNT")
            {
                list = (from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join prm in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on lzr.AccountHeadId equals prm.LedgerId
                        join sec in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on lzr.PrimaryAccountId equals sec.LedgerId
                        join atp in _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>() on lzr.AccountTypeId equals atp.AccountTypeId
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on lzr.AccountCategoryId equals cat.AccountCategoryId
                        where lzr.AccountTypeId == 4
                        && (model.AccountCategoryId == null || lzr.AccountCategoryId == model.AccountCategoryId)
                        && (model.AccountHeadId == null || lzr.AccountHeadId == model.AccountHeadId)
                        select new AccountViewModel
                        {
                            Id = lzr.LedgerId,
                            AccountCategoryId = lzr.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = lzr.AccountTypeId,
                            AccountType = atp.AccountCategoryDescription,
                            AccountHeadId = prm.LedgerId,
                            AccountHead = prm.LedgerName,
                            PrimaryAccountId = lzr.PrimaryAccountId,
                            PrimaryAccount = sec.LedgerName,
                            AccountId = lzr.LedgerId,
                            AccountName = lzr.LedgerName,
                            LedgerId = lzr.LedgerId,
                            LedgerName = lzr.LedgerName,
                            FilterType = model.FilterType
                        }).ToList();
            }
            if (!string.IsNullOrEmpty(model.FilterType) && model.FilterType.ToUpperInvariant() == "DIVISIONAL_ACCOUNT")
            {
                list = (from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join prm in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on lzr.AccountHeadId equals prm.LedgerId
                        join sec in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on lzr.PrimaryAccountId equals sec.LedgerId
                        join div in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on lzr.IntemediateAccountId equals div.LedgerId
                        join atp in _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>() on lzr.AccountTypeId equals atp.AccountTypeId
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on lzr.AccountCategoryId equals cat.AccountCategoryId
                        where lzr.AccountTypeId == 5
                        && (model.AccountCategoryId == null || lzr.AccountCategoryId == model.AccountCategoryId)
                        && (model.AccountHeadId == null || lzr.AccountHeadId == model.AccountHeadId)
                        && (model.PrimaryAccountId == null || lzr.PrimaryAccountId == model.PrimaryAccountId)
                        select new AccountViewModel
                        {
                            Id = lzr.LedgerId,
                            AccountCategoryId = lzr.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = lzr.AccountTypeId,
                            AccountType = atp.AccountCategoryDescription,
                            AccountHeadId = prm.LedgerId,
                            AccountHead = prm.LedgerName,
                            PrimaryAccountId = lzr.PrimaryAccountId,
                            PrimaryAccount = sec.LedgerName,
                            IntermediateAccountId = lzr.IntemediateAccountId,
                            IntermediateAccount = div.LedgerName,
                            AccountId = lzr.LedgerId,
                            AccountName = lzr.LedgerName,
                            LedgerId = lzr.LedgerId,
                            LedgerName = lzr.LedgerName,
                            FilterType = model.FilterType
                        }).ToList();
            }
            return list;
        }

        public DataSourceResult GetFMSConfigurationListAsDataSource(DataSourceRequest request, ConfigurationViewModel model)
        {
            var list = (from cfg in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                        where cfg.ConfigType.ToUpper() == model.ConfigType.ToUpper()
                        select new ConfigurationViewModel
                        {
                            Id = cfg.ConfigId.Value,
                            ConfigId = cfg.ConfigId,
                            ConfigType = cfg.ConfigType,
                            ConfigValue = cfg.ConfigValue,
                            ConfigCode = cfg.ConfigCode,
                            ConfigRefId = cfg.ConfigRefId,
                            ConfigRefType = cfg.ConfigRefType,
                            ValueTypeId = cfg.ValueTypeId,
                            ValueType = cfg.ValueType,
                            FilterTypeId = cfg.FilterTypeId,
                            FilterType = cfg.FilterType
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPMSConfigurationListAsDataSource(DataSourceRequest request, ConfigurationViewModel model)
        {
            var list = (from cfg in _fMSUnitOfWork.DbEntityContext.Set<PMSConfiguration>()
                        where cfg.ConfigType.ToUpper() == model.ConfigType.ToUpper()
                        select new ConfigurationViewModel
                        {
                            Id = cfg.ConfigId.Value,
                            ConfigType = cfg.ConfigType,
                            ConfigValue = cfg.ConfigValue,
                            ConfigCode = cfg.ConfigCode,
                            ConfigRefId = cfg.ConfigRefId,
                            ConfigRefType = cfg.ConfigRefType
                        });
            return list?.ToDataSourceResult(request);
        }

        public NomenclatureViewModel GetNamingConventionCodeByModuleName(string moduleName)
        {
            var _NomenclatureInfo = new NomenclatureViewModel();
            if (!string.IsNullOrEmpty(moduleName))
            {
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                var _ExNomenclature = _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().FirstOrDefault(d => d.ModuleName.ToUpper().Trim() == moduleName.ToUpper().Trim() && d.FinancialYear.Trim() == _FY.FYYearCode.Trim());
                _NomenclatureInfo = mapper.Map<NomenclatureViewModel>(_ExNomenclature);
                if (_NomenclatureInfo != null)
                {
                    if ((_NomenclatureInfo.CurrentNo) == _NomenclatureInfo.EndingNo)
                    {
                        _NomenclatureInfo.Message = "Not Available";
                        return _NomenclatureInfo;
                    }
                    else
                    {
                        var _documentNo = string.Empty;
                        if (!string.IsNullOrEmpty(_NomenclatureInfo.Prefix))
                        {
                            _documentNo = _NomenclatureInfo.Prefix;
                        }
                        var currentNo = _NomenclatureInfo.CurrentNo.ToString();
                        if (!_NomenclatureInfo.IsNumeric)
                        {
                            if (_NomenclatureInfo.CharacterFill != null)
                            {
                                currentNo = currentNo.PadLeft(_NomenclatureInfo.BodyLength, Convert.ToChar(_NomenclatureInfo.CharacterFill));
                            }
                        }
                        _documentNo += currentNo;
                        if (!string.IsNullOrEmpty(_NomenclatureInfo.Suffix))
                        {
                            _documentNo += _NomenclatureInfo.Suffix;
                        }
                        _NomenclatureInfo.DocumentNo = _documentNo;
                        _NomenclatureInfo.Message = "SUCCESS";
                        
                        _ExNomenclature.CurrentNo++;
                        _ExNomenclature.UDF01 = _documentNo;
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                }
                else
                {
                    _NomenclatureInfo.Message = "Not Exist"; // no data found
                }
            }
            else
            {
                _NomenclatureInfo.Message = "Invalid Module Name";
            }

            return _NomenclatureInfo;
        }
    }
}
