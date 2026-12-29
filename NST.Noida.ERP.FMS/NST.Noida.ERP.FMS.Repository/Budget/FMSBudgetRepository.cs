using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System;
using System.Data;
using System.Reflection;
using System.Data.SqlClient;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.Common.Helpers;

namespace NST.Noida.ERP.FMS.Repository.Budget
{
    public class FMSBudgetRepository : FMSRepository<PrimaryBudget>, IFMSBudgetRepository
    {
        private ViewModel.User.CurrentUserDetail _LoginUser;
        public FMSBudgetRepository(DbContext context) : base(context)
        {
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }
        #region Annual Budget
        public void CreateAnnualBudget(PrimaryBudget primaryBudget, int userId)
        {
            if (primaryBudget.Id != 0)
            {

                //foreach (var item in primaryBudget.BudgetDetails)
                //{
                //    if (item.Id == 0)
                //    {
                //        item.PrimaryBudgetId = primaryBudget.Id;
                //        _addOrUpdateHelper.Added(_context, item, userId);
                //    }
                //    else
                //    {
                //        item.PrimaryBudgetId = primaryBudget.Id;
                //        _addOrUpdateHelper.Modified(_context, item, userId);
                //    }
                //}
                //_addOrUpdateHelper.Modified(_context, primaryBudget, userId);
            }
            else
            {
                //_context.Set<PrimaryBudget>().Add(primaryBudget);
                //foreach (var item in primaryBudget.BudgetDetails)
                //{
                //    _addOrUpdateHelper.Added(_context, item, userId);
                //}
                //_addOrUpdateHelper.Added(_context, primaryBudget, userId);
            }


        }

        #endregion

        #region Budget Allocation
        public List<PMSConfigurationVM> GetProjectTypeOnCategory(int ProjectCategory)
        {
            var data = (from cfg in _context.Set<ConfigurationMaster>()
                       where cfg.ConfigType.ToUpper() == "PROJECTTYPE" && cfg.ConfigId != null
                       select new PMSConfigurationVM()
                       {
                           ConfigId = cfg.ConfigId.Value,
                           ConfigType = cfg.ConfigType,
                           ConfigValue = cfg.ConfigValue,
                           ConfigRefId = cfg.ConfigRefId,
                           ConfigRefType = cfg.ConfigRefType
                       }).ToList();

            return data.Distinct().ToList();
        }

        public List<Configuration> GetVillSectorFlagForDropDown(int DepartmentId, int ProjectCategoryId)
        {
            //var WorkCircle = _context.Set<WorkCircleMaster_PMS>();
            //var WorkDetail = _context.Set<WorkCircleDetails_PMS>();
            //var data = (from work in WorkCircle
            //            join detail in WorkDetail on work.WorkCircleCode equals detail.WorkCircleCode
            //            where work.ProjectCategory == DepartmentId
            //            && detail.IsActive == true && work.IsActive == true
            //            select new
            //            {
            //                ConfigurationId = detail.IsVillage == true ? 1 : 0,
            //                ConfigText = detail.IsVillage == true ? "Village" : "Sector"
            //            }).Distinct().ToList()
            //            .Select(x => new Configuration()
            //            {
            //                ConfigurationId = x.ConfigurationId,
            //                ConfigText = x.ConfigText
            //            });

            var data = new List<Configuration>();
            return data.ToList();
        }

        public List<Configuration> GetVillSectorDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue)
        {
            //var WorkCircle = _context.Set<WorkCircleMaster_PMS>();
            //var WorkDetail = _context.Set<WorkCircleDetails_PMS>();
            //var sectors = _context.Set<Sector>();
            //var village = _context.Set<Village>();

            var data = new List<Configuration>();
            //if (VillSectorValue == 0)
            //{
            //    data = (from work in WorkCircle
            //            join detail in WorkDetail on work.WorkCircleCode equals detail.WorkCircleCode
            //            join sect in sectors on detail.SectorID equals sect.SectorId
            //            where work.ProjectCategory == DepartmentId
            //            && detail.SectorID != null && detail.SectorID != 0
            //            && detail.IsActive == true && work.IsActive == true
            //            select new
            //            {
            //                ConfigurationId = sect.SectorId,
            //                ConfigText = sect.SectorName
            //            }).Distinct().ToList()
            //           .Select(x => new Configuration()
            //           {
            //               ConfigurationId = x.ConfigurationId,
            //               ConfigText = x.ConfigText
            //           }).ToList();
            //}
            //else
            //{
            //    data = (from work in WorkCircle
            //            join detail in WorkDetail on work.WorkCircleCode equals detail.WorkCircleCode
            //            join vill in village on detail.VillageID equals vill.VillageId
            //            where work.ProjectCategory == DepartmentId
            //            && detail.VillageID != null && detail.VillageID != 0
            //            && detail.IsActive == true && work.IsActive == true
            //            select new
            //            {
            //                ConfigurationId = vill.VillageId,
            //                ConfigText = vill.VillageName
            //            }).Distinct().ToList()
            //           .Select(x => new Configuration()
            //           {
            //               ConfigurationId = x.ConfigurationId,
            //               ConfigText = x.ConfigText
            //           }).ToList();
            //}
            return data;
        }

        public List<Configuration> GetWorkCircleDropDown(int DepartmentId, int ProjectCategoryId, int VillSectorValue, int SectorVillage)
        {
            //var WorkCircle = _context.Set<WorkCircleMaster_PMS>();
            //var WorkDetail = _context.Set<WorkCircleDetails_PMS>();
            //var sectors = _context.Set<Sector>();
            //var village = _context.Set<Village>();

            //var data = new List<Configuration>();
            //if (VillSectorValue == 0)
            //{
            //    data = (from work in WorkCircle
            //            join detail in WorkDetail on work.WorkCircleCode equals detail.WorkCircleCode
            //            join sect in sectors on detail.SectorID equals sect.SectorId
            //            where work.ProjectCategory == DepartmentId
            //            && detail.SectorID != null && detail.SectorID != 0 && detail.SectorID == SectorVillage
            //            && detail.IsActive == true && work.IsActive == true
            //            select new
            //            {
            //                ConfigurationId = work.WorkCircleCode,
            //                ConfigText = work.WorkCircle
            //            }).Distinct().ToList()
            //           .Select(x => new Configuration()
            //           {
            //               ConfigurationId = x.ConfigurationId,
            //               ConfigText = x.ConfigText
            //           }).ToList();
            //}
            //else
            //{
            //    data = (from work in WorkCircle
            //            join detail in WorkDetail on work.WorkCircleCode equals detail.WorkCircleCode
            //            join vill in village on detail.VillageID equals vill.VillageId
            //            where work.ProjectCategory == DepartmentId
            //            && detail.VillageID != null && detail.VillageID != 0 && detail.VillageID == SectorVillage && work.IsActive == true
            //            select new
            //            {
            //                ConfigurationId = work.WorkCircleCode,
            //                ConfigText = work.WorkCircle
            //            }).Distinct().ToList()
            //           .Select(x => new Configuration()
            //           {
            //               ConfigurationId = x.ConfigurationId,
            //               ConfigText = x.ConfigText
            //           }).ToList();
            //}
            //return data;

            var data = (from work in _context.Set<DivisionMaster>()
                        where work.IsActive == true
                        select new Configuration()
                        {
                            ConfigurationId = work.DivisionId,
                            ConfigText = work.DivisionName
                        }).ToList();
            return data;
        }


        public List<Configuration> GetWorkCircleDropDown(int DepartmentId, int UserID)
        {
            var WorkCircle = _context.Set<DivisionMaster>();
            var userWorkCircle = _context.Set<UserWorkCircleMaster>();
            var data = (from work in WorkCircle
                        join userwc in userWorkCircle on work.DivisionId equals userwc.WorkCircleId
                        where work.DepartmentId == DepartmentId && userwc.UserId == UserID
                        && work.IsActive == true
                        select new
                        {
                            ConfigurationId = work.DivisionId,
                            ConfigText = work.DivisionName
                        }).Distinct().ToList()
                        .Select(x => new Configuration()
                        {
                            ConfigurationId = x.ConfigurationId,
                            ConfigText = x.ConfigText
                        });

            return data.ToList();
        }

        public bool AddWorkCode(WorkCode workCode)
        {
            bool IsSaved = false;
            var workCodeExist = _context.Set<WorkCode>().Where(x => x.WorkCodeId == workCode.WorkCodeId && x.WorkDepartmentId == workCode.WorkDepartmentId).Count() > 0;
            if (!workCodeExist)
            {
                _context.Set<WorkCode>().Add(workCode);
                IsSaved = true;
            }
            return IsSaved;
        }

        public List<Configuration> GetProjectCodeDropDown(string WorkCode)
        {
            var data = new List<Configuration>();
            if (WorkCode != "")
            {
                var WorkId = Int32.Parse(WorkCode);
                //var WorkCodePMS = _context.Set<pro_Tran_WorkCode>();
                var ProjectPMS = _context.Set<ProjectInformation>();
                var WorkCodeFMS = _context.Set<WorkCode>();
                data = (from proj in ProjectPMS
                        where proj.WorkCodeId.ToString() == WorkCode
                        select new
                        {
                            ProjectCode = proj.ProjectId,
                            ProjectName = proj.ProjectName
                        }).Distinct().ToList()
                        .Select(x => new Configuration()
                        {
                            ConfigurationId = x.ProjectCode.Value,
                            ConfigText = x.ProjectName
                        }).ToList();

                #region previous code. Project comes with TransWork table
                //data = (from work in WorkCodePMS
                //        join proj in ProjectPMS on work.TranWork_pro_ProjectId equals proj.pro_ProjectId
                //        join workF in WorkCodeFMS on WorkId equals workF.WorkId
                //        where work.TranWork_WorkCodeId == workF.WorkCodeId
                //        select new
                //        {
                //            ProjectCode = proj.pro_ProjectId,
                //            ProjectName = proj.pro_Name
                //        }).Distinct().ToList()
                //        .Select(x => new Configuration()
                //        {
                //            ConfigurationId = x.ProjectCode,
                //            ConfigText = x.ProjectName    
                //        }).ToList();

                #endregion
            }
            return data;
        }

        public void SaveBudgetAllocationData(PrimaryBudgetAllocationDetail budgetAllocationVM)
        {
            if (budgetAllocationVM.ProjectId == null || budgetAllocationVM.ProjectId == 0)
            {
                if (budgetAllocationVM.Id != 0)
                {
                    _context.Entry(budgetAllocationVM).State = budgetAllocationVM.Id == 0 ? EntityState.Added : EntityState.Modified;
                    _context.Entry(budgetAllocationVM).State = EntityState.Modified;
                }
                else
                    _context.Set<PrimaryBudgetAllocationDetail>().Add(budgetAllocationVM);
            }
        }

        //public void SaveBudgetAllocationProjectData(BudgetAllocationProject budgetAllocationProjectVM)
        //{
        //    if (budgetAllocationProjectVM.ProjectId != 0 && budgetAllocationProjectVM.ProjectId != null)
        //    {
        //        if (budgetAllocationProjectVM.Id != 0)
        //        {
        //            _context.Entry(budgetAllocationProjectVM).State = budgetAllocationProjectVM.Id == 0 ? EntityState.Added : EntityState.Modified;
        //            _context.Entry(budgetAllocationProjectVM).State = EntityState.Modified;
        //        }
        //        else
        //            _context.Set<BudgetAllocationProject>().Add(budgetAllocationProjectVM);
        //    }
        //}

        public List<dynamic> PrimaryBudgetAllocteDetailGetName(List<PrimaryBudgetAllocationDetail> budgetDetailAllocate)
        {
            //var budgetAllocationProject = _context.Set<BudgetAllocationProject>();
            //var ProjectPMS = _context.Set<ProjectInfo>();
            //var MasterData = _context.Set<MasterDataConfig_PMS>();

            //var data = (from x in budgetDetailAllocate

            //            join budget_project in budgetAllocationProject on x.WorkCodeId equals budget_project.WorkCodeId into _budgetProject
            //            from budget_project_allocated in _budgetProject.DefaultIfEmpty()

            //            join mType in MasterData on x.TypeId equals mType.config_Id into _mType
            //            from mTypeOuter in _mType.DefaultIfEmpty()

            //            select new
            //            {
            //                x.Id,
            //                x.PrimaryBudgetId,
            //                x.IsActive,
            //                x.CreatedOn,
            //                x.CreatedBy,
            //                x.ModifiedOn,
            //                x.ModifiedBy,
            //                IsVisible = false,
            //                x.DepartmentId,
            //                x.TypeId,
            //                ProjectTypeId = x.TypeId,
            //                AccountHead = "",
            //                PrimaryAccount = "",
            //                IntermediateAccount = "",
            //                x.WorkCircleId,
            //                x.WorkCodeId,
            //                x.ProjectId,
            //                BudgetAmount = budget_project_allocated == null ? x.BudgetAmount : budget_project_allocated.BudgetAmount,
            //                WorkCircle = x.WorkCircleMaster_PMS != null ? x.WorkCircleMaster_PMS.WorkCircle : string.Empty,
            //                WorkCode = x.WorkCode != null ? x.WorkCode.WorkCodeId : string.Empty,
            //                //Project = budget_project_allocated == null ? "" : ProjectPMS.Where(m => m.pro_ProjectId == budget_project_allocated.ProjectId).FirstOrDefault().pro_Name,
            //                Project = x.WorkCode.WorkCodeDescription,//skumar
            //                DepartmentName = x.DepartmentMaster != null ? x.DepartmentMaster.DepartmentName : "",
            //                //ProjectTypeName = mTypeOuter != null ? mTypeOuter.config_MasterDataValue : string.Empty,
            //                ProjectTypeName = x.WorkCode.WorkCodeTypeId == null ? string.Empty : _context.Set<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>().FirstOrDefault(cf=>cf.ConfigurationId==x.WorkCode.WorkCodeTypeId).ConfigText,
            //                BudgetBalanceAmountSUM = 0,
            //                BudgetAmountSUM = 0,
            //                LedgerId = x.WorkCode != null ? x.WorkCode.LedgerId : 0,
            //                //CategoryId = x.WorkCode != null ? x.WorkCode.COALedgerDetail.AccountCategoryId : 0
            //                CategoryId = 0
            //            }).ToList();
            //return data.Count > 0 ? data.ToList<dynamic>() : null;
            return null;
        }

        public DataSourceResult SearchAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM model)
        {
            if (model.DepartmentId == 109)
            {
                //var data = SearchAllocatedBudgetAsDataSourceForPartA(request, budgetAllocationVM);
                //return data;
                return null;
            }
            else
            {
                var list = (from budget in _context.Set<BudgetAllocationDetail>()
                            join dept in _context.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                            join dvsn in _context.Set<DivisionMaster>() on budget.DivisionId equals dvsn.DivisionId
                            join prmbzt in _context.Set<PrimaryBudget>() on budget.BudgetId equals prmbzt.Id
                            join wrkcod in _context.Set<WorkCode>() on budget.WorkCodeId equals wrkcod.WorkId
                            from bztype in _context.Set<BudgetTypeMaster>().Where(p => p.BudgetTypeId == budget.BudgetTypeId).DefaultIfEmpty()
                            //let fy = _context.Set<FinancialYear>().FirstOrDefault(x => x.FYYearCode.Trim() == budget.FinancialYear.Trim())
                            where  budget.IsActive == true
                                && (model.BudgetId == null || budget.BudgetId == model.BudgetId)
                                && (model.FinancialYearId == null || prmbzt.FinancialYearId == model.FinancialYearId)
                                && (model.FinancialYear == null || budget.FinancialYear.Trim() == model.FinancialYear.Trim())
                                && (model.DepartmentId == null || budget.DepartmentId == model.DepartmentId)
                                && (model.BudgetTypeId == null || wrkcod.WorkCodeTypeId == model.BudgetTypeId)
                                && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                                && (model.BudgetAmount == null || budget.BudgetAmount == model.BudgetAmount)
                                && (model.WorkCodeId == null || wrkcod.WorkId == model.WorkCodeId)
                            select new BudgetAllocationDetailVM
                            {
                                Id = budget.Id,
                                BudgetId = budget.BudgetId,
                                DepartmentId = budget.DepartmentId,
                                Department = dept.DepartmentName,
                                DivisionId = budget.DivisionId,
                                Division = dvsn.DivisionName,
                                WorkCodeId = budget.WorkCodeId,
                                WorkCode = wrkcod.WorkCodeId,
                                WorkCodeDescription = wrkcod.WorkCodeDescription,
                                WorkCodeTypeId = wrkcod.WorkCodeTypeId,
                                LegacyAccountCode = wrkcod.LegacyAccountCode,
                                BudgetType = bztype != null ? bztype.BudgetTypeName : "Special Project Work",
                                BudgetTypeId = bztype != null ? bztype.BudgetTypeId : 108,
                                FinancialYearId = prmbzt.FinancialYearId,
                                FinancialYear = budget.FinancialYear,
                                ApprovedAmount = budget.ApprovedAmount,
                                BudgetAmount = budget.BudgetAmount,
                                RevisedAmount = budget.RevisedAmount,
                                CutoffAmount = budget.CutoffAmount,
                                WorkCodeBudget = _context.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).RevisedBudget,
                                BudgetBalance = _context.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).BudgetBalance,
                                EstimatedExpense = _context.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).EstimatedBudgetExpense,
                                EstimatedBalance = _context.Set<VUWorkCodeBudgetBalance>().FirstOrDefault(w => w.WorkCodeId == wrkcod.WorkId).EstimatedBudgetBalance,
                                LedgerId = wrkcod.LedgerId,
                                LedgerName = wrkcod.COALedgerDetail.LedgerName,
                                UserRefId = _LoginUser.UserID
                            }).OrderByDescending(o => o.Id);

                return list.ToDataSourceResult(request);
            }
        }
        public DataSourceResult SearchAllocatedBudgetAsDataSourceForPartA(DataSourceRequest request, BudgetAllocationDetailVM budgetAllocationVM)
        {
            int _BudgetId = 0;
            //int? _DeptId = budgetAllocationVM.DepartmentId == null ? 0 : (budgetAllocationVM.DepartmentId == 109 ? );
            List<int?> DepartmentList = new List<int?>() { 81, 80, 83 };
            List<int?> WorkCircleList = new List<int?>() { 1061, 1064, 1065 };


            var _PrimaryBudget = _context.Set<PrimaryBudget>().Where(p => p.FinancialYearId == budgetAllocationVM.BudgetId);
            if (_PrimaryBudget != null) _BudgetId = _PrimaryBudget.FirstOrDefault().Id;

            //var dept = _context.Set<DepartmentMaster>().Where(d => d.DepartmentId == budgetAllocationVM.DepartmentId);
            //if (dept != null) flag = dept.FirstOrDefault().IsWorkCircle == true ? true : false;

            var _ProjectInfo = _context.Set<ProjectInformation>();

            var list = (from budget in _context.Set<PrimaryBudgetAllocationDetail>()
                        join wrcode in _context.Set<WorkCode>() on budget.WorkCodeId equals wrcode.WorkId into _wrcode
                        from wrkcod in _wrcode.DefaultIfEmpty()
                        join mstData in _context.Set<BudgetTypeMaster>() on budget.TypeId equals mstData.BudgetTypeId into _MstData
                        from master in _MstData.DefaultIfEmpty()
                        from config in _context.Set<NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel.Configuration>().Where(c => c.ConfigurationId == wrkcod.WorkCodeTypeId).DefaultIfEmpty()
                        let dvsn = _context.Set<DivisionMaster>().FirstOrDefault(x => x.DivisionId == budget.WorkCircleId)
                        where budget.PrimaryBudgetId == _BudgetId
                            && (budgetAllocationVM.DepartmentId == null || DepartmentList.Contains(budget.DepartmentId))
                            //&& (budgetAllocationVM.DepartmentId == null || budget.DepartmentId == budgetAllocationVM.DepartmentId)
                            //&& (budgetAllocationVM.TypeId == null || budget.TypeId == budgetAllocationVM.TypeId)
                            && (budgetAllocationVM.BudgetTypeId == null || wrkcod.WorkCodeTypeId == budgetAllocationVM.BudgetTypeId)
                            && (budgetAllocationVM.DivisionId == null || WorkCircleList.Contains(budget.WorkCircleId))
                            && (budgetAllocationVM.BudgetAmount == null || budget.BudgetAmount == budgetAllocationVM.BudgetAmount)
                            && (budgetAllocationVM.WorkCodeId == null || wrkcod.WorkId == budgetAllocationVM.WorkCodeId)
                        select new BudgetAllocationDetailVM
                        {
                            Id = budget.Id,
                            BudgetId = budget.PrimaryBudgetId,
                            DepartmentId = budget.DepartmentId,
                            Department = budget.DepartmentMaster != null ? budget.DepartmentMaster.DepartmentName : "",
                            //AccountHeadId = budget.WorkCode != null ? (_context.Set<COALedgerDetail>().FirstOrDefault(c => c.LedgerId == budget.WorkCode.LedgerId).AccountHeadId) : null,
                            //PrimaryAccountId = budget.WorkCode != null ? (_context.Set<COALedgerDetail>().FirstOrDefault(c => c.LedgerId == budget.WorkCode.LedgerId).PrimaryAccountId) : null,
                            //IntermediateAccountId = budget.WorkCode != null ? (_context.Set<COALedgerDetail>().FirstOrDefault(c => c.LedgerId == budget.WorkCode.LedgerId).IntemediateAccountId) : null,
                            //AccountHead = budget.WorkCode != null ? (_context.Set<COALedgerDetail>().FirstOrDefault(c=>c.LedgerId== _context.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == budget.WorkCode.LedgerId).AccountHeadId).LedgerName) : string.Empty,
                            //PrimaryAccount = budget.WorkCode != null ? (_context.Set<COALedgerDetail>().FirstOrDefault(c => c.LedgerId == _context.Set<COALedgerDetail>().FirstOrDefault(p => p.LedgerId == budget.WorkCode.LedgerId).PrimaryAccountId).LedgerName) : string.Empty,
                            //IntermediateAccount = budget.WorkCode != null ? (_context.Set<COALedgerDetail>().FirstOrDefault(c => c.LedgerId == _context.Set<COALedgerDetail>().FirstOrDefault(i => i.LedgerId == budget.WorkCode.LedgerId).IntemediateAccountId).LedgerName) : string.Empty,
                            DivisionId = budget.WorkCircleId,
                            Division = dvsn.DivisionName, //budget.WorkCircleMaster_PMS != null ? budget.WorkCircleMaster_PMS.WorkCircle : string.Empty,
                            WorkCode = budget.WorkCode != null ? budget.WorkCode.WorkCodeId : string.Empty,
                            //Project = project == null ? _ProjectInfo.Where(m => m.pro_ProjectId == budget.TypeId).FirstOrDefault().pro_Name : _ProjectInfo.Where(m => m.pro_ProjectId == project.ProjectId).FirstOrDefault().pro_Name,
                            //Project = project == null ? _ProjectInfo.Where(m => m.WorkCodeId == budget.WorkCodeId).FirstOrDefault().pro_Name : _ProjectInfo.Where(m => m.pro_ProjectId == project.ProjectId).FirstOrDefault().pro_Name,
                            //BudgetAmount = project == null ? budget.BudgetAmount : project.BudgetAmount,
                            //IsVisible = true,
                            //WorkCodeTypeId = budget.WorkCode.WorkCodeTypeId,
                            LegacyAccountCode = budget.WorkCode.LegacyAccountCode,
                            WorkCodeDescription = budget.WorkCode.WorkCodeDescription,
                            BudgetType = config.ConfigText,
                            BudgetTypeId = config.ConfigurationId
                        }).OrderByDescending(o => o.Id);

            return list.ToDataSourceResult(request);
        }

        #endregion

        #region Budget Transfer        
        public List<dynamic> GetAllWorkCodeDropDownByAccountHead(int accountHeadId)
        {
            //var PrimaryBudgetAllocationDetail = _context.Set<PrimaryBudgetAllocationDetail>();
            //var WorkCode = _context.Set<WorkCode>();
            var _data = (from primary in _context.Set<BudgetAllocationDetail>()
                         join work in _context.Set<WorkCode>() on primary.WorkCodeId equals work.WorkId
                         where work.COALedgerDetail.AccountHeadId == accountHeadId
                         select new
                         {
                             work.WorkId,
                             work.WorkCodeId,
                             work.WorkCodeDescription,
                             work.WorkAccountCode,
                             work.WorkDepartmentId,
                             work.CreatedOn,
                             work.ModifiedOn,
                             work.CreatedBy,
                             work.ModifiedBy,
                             WorkCodeBudget = 0,
                             ProjectName = "",
                             ProjectCategoryId = 0,
                             work.IsActive,
                             //work.WorkCircleMaster_PMS,
                             work.DepartmentMaster,
                             work.DepartmentId,
                             work.LedgerId,
                             work.LegacyAccountCode,
                             work.WorkCodeTypeId,
                             work.COALedgerDetail,
                             WorkCodeBudgetBalance = 0,
                             ExpenseAmount = 0
                         }).ToList<dynamic>();
            return _data;
        }
        #endregion

        #region Budget Estimation
        public void SaveBudgetEstimationData(BudgetEstimationDetail budgetEstimationVM, int UserId)
        {
            if (budgetEstimationVM.Id != 0)
            {
                _addOrUpdateHelper.Modified(_context, budgetEstimationVM, UserId);
            }
            else
                _addOrUpdateHelper.Added(_context, budgetEstimationVM, UserId);
        }

        public List<dynamic> PrimaryBudgetEstimateDetailGetName(List<PrimaryBudgetEstimationDetail> budgetDetailAllocateVM)
        {
            var WorkCircle = _context.Set<DivisionMaster>();
            var WorkCodeFMS = _context.Set<WorkCode>();
            var MasterData = _context.Set<BudgetTypeMaster>();
            var DepartmentData = _context.Set<DepartmentMaster>(); // Department new

            var data = (from x in budgetDetailAllocateVM
                        join work in WorkCircle on x.WorkCircleId equals work.DivisionId into _work
                        from mworkOuter in _work.DefaultIfEmpty()

                        join code in WorkCodeFMS on x.WorkCodeId equals code.WorkId into _code
                        from mcodeOuter in _code.DefaultIfEmpty()

                        join mDep in DepartmentData on x.DepartmentId equals mDep.DepartmentId into _mDep
                        from mDepOuter in _mDep.DefaultIfEmpty()

                        join mast in MasterData on x.TypeId equals mast.BudgetTypeId into _mast
                        from mastOuter in _mast.DefaultIfEmpty()
                        select new
                        {
                            x.Id,
                            x.PrimaryBudgetId,
                            x.IsActive,
                            x.CreatedOn,
                            x.CreatedBy,
                            x.ModifiedOn,
                            x.ModifiedBy,
                            IsVisible = false,
                            x.DepartmentId,
                            x.TypeId,
                            x.WorkCircleId,
                            x.WorkCodeId,
                            x.BudgetAmount,
                            WorkCircle = mworkOuter != null ? mworkOuter.DivisionName : string.Empty,
                            WorkCode = mcodeOuter != null ? mcodeOuter.WorkCodeId : string.Empty,
                            mDepOuter.DepartmentName,
                            ProjectTypeName = mastOuter != null ? mastOuter.BudgetTypeName : "",
                            BudgetBalanceAmountSUM = 0,
                            BudgetAmountSUM = 0
                        }).ToList<dynamic>();
            return data;
        }

        //public void SaveBudgetApproverData(BudgetEstimationApproval BudgetApproverData, int UserId)
        //{
        //    if (BudgetApproverData.Id != 0)
        //    {
        //        _addOrUpdateHelper.Modified(_context, BudgetApproverData, UserId);
        //    }
        //    else
        //        _addOrUpdateHelper.Added(_context, BudgetApproverData, UserId);
        //}

        public void SavePrimaryBugetInitiateDetails(PrimaryBudget primaryBudget, int UserId)
        {
            _addOrUpdateHelper.Modified(_context, primaryBudget, UserId);
        }

        #endregion

        #region Budget Upload

        public List<ImportBudgetErrorVM> ImportBulkBudgetData(List<ImportBudgetVM> budgetList)
        {
            DataTable dataTable = new DataTable();
            var dt = new DataTable();
            dt.Columns.Add("WorkCode");
            dt.Columns.Add("WorkCircle");
            dt.Columns.Add("budgetAmount");

            foreach (var item in budgetList)
            {
                dt.Rows.Add(item.WorkCode, item.SheetName, item.BudgetAmount);
            }

            var budgetData = new SqlParameter("tablevariable", SqlDbType.Structured);
            budgetData.Value = dt;
            budgetData.TypeName = "[dbo].[budgetAllocationType]";
            var conn = _context.Database.Connection as SqlConnection;

            string executeStr = "[fms].[usp_UpLoadBudgetData]";
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            List<ImportBudgetErrorVM> importBudgetErrorVMs = new List<ImportBudgetErrorVM>();
            try
            {
                using (SqlCommand cmd = new SqlCommand(executeStr, conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    SqlParameter sqlParam = cmd.Parameters.AddWithValue("@tablevariable", dt);
                    sqlParam.SqlDbType = SqlDbType.Structured;

                    SqlDataReader sqlReader = cmd.ExecuteReader();
                    while (sqlReader.Read())
                    {
                        var ImportBudgetErrorVM = new ImportBudgetErrorVM
                        {
                            WorkCode = sqlReader.GetString(sqlReader.GetOrdinal("WorkCode")),
                            WorkCircle = sqlReader.GetString(sqlReader.GetOrdinal("WorkCircle")),
                            BudgetAmount = sqlReader.GetString(sqlReader.GetOrdinal("budgetAmount")),
                            Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                        };

                        importBudgetErrorVMs.Add(ImportBudgetErrorVM);
                    }
                }
            }
            finally
            {
                conn.Close();
            }
            return importBudgetErrorVMs;
        }

        public DataSourceResult ReadAllocatedBudgetAsDataSource(DataSourceRequest request, BudgetAllocationDetailVM model)
        {
            var _IsActive = false;
            if (!string.IsNullOrEmpty(model.FinancialYear))
            {
                var _FY = _context.Set<FinancialYear>().Where(x => x.FYYearCode == model.FinancialYear).FirstOrDefault();
                _IsActive = _FY.IsCurrentFinancialYear == true ? true : false;
            }
            var list = (from budget in _context.Set<BudgetAllocationDetail>()
                        join dept in _context.Set<DepartmentMaster>() on budget.DepartmentId equals dept.DepartmentId
                        join prmbzt in _context.Set<PrimaryBudget>() on budget.BudgetId equals prmbzt.Id
                        //join fybdgt in _context.Set<FinancialYear>() on prmbzt.FinancialYearId equals fybdgt.Id
                        join wrcode in _context.Set<WorkCode>() on budget.WorkCodeId equals wrcode.WorkId
                        from bztype in _context.Set<BudgetTypeMaster>().Where(b => b.BudgetTypeId == budget.BudgetTypeId).DefaultIfEmpty()
                        let dvsn = _context.Set<DivisionMaster>().FirstOrDefault(x => x.DivisionId == budget.DivisionId)
                        where (_IsActive == false || budget.IsActive == _IsActive)
                            && (model.FinancialYear == null || budget.FinancialYear.Trim() == model.FinancialYear.Trim())
                            && (model.DepartmentId == null || budget.DepartmentId == model.DepartmentId)
                            && (model.BudgetTypeId == null || budget.BudgetTypeId == model.BudgetTypeId)
                            && (model.DivisionId == null || budget.DivisionId == model.DivisionId)
                            && (model.WorkCodeId == null || budget.WorkCodeId == model.WorkCodeId)
                        select new BudgetAllocationDetailVM
                        {
                            Id = budget.Id,
                            BudgetId = budget.BudgetId,
                            DepartmentId = budget.DepartmentId,
                            Department = dept.DepartmentName,
                            DivisionId = budget.DivisionId,
                            Division = dvsn.DivisionName,
                            WorkCodeId = budget.WorkCodeId,
                            WorkCode = wrcode.WorkCodeId,
                            WorkCodeDescription = wrcode.WorkCodeDescription,
                            WorkCodeTypeId = wrcode.WorkCodeTypeId,
                            LegacyAccountCode = wrcode.LegacyAccountCode,
                            BudgetTypeId = budget.BudgetTypeId,
                            BudgetType = bztype.BudgetTypeName,
                            ApprovedAmount = budget.ApprovedAmount,
                            RevisedAmount = budget.RevisedAmount,
                            CutoffAmount = budget.CutoffAmount,
                            BudgetAmount = budget.BudgetAmount,
                            FinancialYearId = prmbzt.FinancialYearId,
                            FinancialYear = budget.FinancialYear,
                            Remarks = budget.Remarks,
                            Description = budget.Description
                        }).OrderByDescending(o => o.Id);

            return list.ToDataSourceResult(request);
        }

        #endregion
    }
}
