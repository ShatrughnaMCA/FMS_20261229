using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.LMSModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using static NST.Noida.ERP.FMS.ViewModel.DNSModuleNames;
namespace NST.Noida.ERP.FMS.Service
{
    public class ReceiptService : FMSService, IReceiptService
    {
        private readonly string _bankApiUrl = ConfigurationManager.AppSettings["BANK_API_BASE_URL"].ToString(CultureInfo.CurrentCulture);
        private readonly string _jalApiUrl = ConfigurationManager.AppSettings["JAL_API_BASE_URL"].ToString(CultureInfo.CurrentCulture);
        private List<int> DepartmentList = new List<int>();
        private List<int> DivisionList = new List<int>();

        CultureInfo cultures = new CultureInfo("en-US");
        private IFMSSetupService _fmsSetupService;
        private IPIMSService _IPIMSService;
        private readonly IHttpClientHelper _client;
        private ICommonService _commonService { get; }
        protected int _currentFYId = 0;
        private ViewModel.User.CurrentUserDetail _LoginUser;

        private readonly string _CGST = Convert.ToString(ConfigurationManager.AppSettings["CGSTOutput"], new CultureInfo("en-US"));
        private readonly string _SGST = Convert.ToString(ConfigurationManager.AppSettings["SGSTOutput"], new CultureInfo("en-US"));
        private readonly string _IGST = Convert.ToString(ConfigurationManager.AppSettings["IGSTOutput"], new CultureInfo("en-US"));

        public ReceiptService(IFMSSetupService fMSSetupService, ICommonService commonService, IPIMSService iPIMSService, IHttpClientHelper client)
        {
            _fmsSetupService = fMSSetupService;
            _IPIMSService = iPIMSService;
            _commonService = commonService;
            _client = client;

            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;

            if (HttpContext.Current != null)
            {
                if (HttpContext.Current.Session != null)
                {
                    if (HttpContext.Current.Session["CurrentUserDetail"] != null)
                    {
                        if (_LoginUser.UserID == 1613)
                        {
                            DivisionList = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Select(d => d.DivisionId).ToList();
                            DepartmentList = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().Select(d => d.DepartmentId).ToList();
                        }
                        else
                        {
                            DivisionList = _fMSUnitOfWork.DbEntityContext.Set<VUUserDepartmentDetail>().Where(d => d.UserRefId == _LoginUser.UserID).Select(d => d.DivisionId).ToList();
                            DepartmentList = _fMSUnitOfWork.DbEntityContext.Set<VUUserDepartmentDetail>().Where(d => d.UserRefId == _LoginUser.UserID).Select(d => d.DepartmentId.Value).ToList();
                        }
                    }
                }
            }
        }
        public List<PaymentScheduleVM> GetCalculatedSchedule(object[] parameters)
        {
            string spQuery = "[LMS].[sp_GetCalculatedSchduleDataByAllocationID]{0}";
            return mapper.Map<List<PaymentScheduleVM>>(_fMSUnitOfWork.usp_GetCalculatedSchduleDataByAllocationID_ResultRepository.ExecuteQuery(spQuery, parameters));
        }
        
        public ReceiptIncomeModel AddReceiptIncome(ReceiptIncomeModel model, int userId)
        {
            var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(xc => xc.ChallanNo == model.ChallanNo && xc.CanEditReceipt);
            if(_ExReceipt == null)
            {
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
                var prefix = "RI-" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture) + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;               
                model.VoucherNo = prefix + model.ChallanNo;
                model.VoucherDate = DateTime.Now;

                var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(x => x.Challan_Id == model.ChallanNo);
                var _Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == model.DepartmentId);
                var _Bank = _fMSUnitOfWork.DbEntityContext.Set<BankMaster>().FirstOrDefault(b => b.bankId == model.BankId);
                var _Branch = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(br => br.Bank_BranchCode == model.BankCode);

                model.BankName = _Bank.bankName;
                model.FYCode = _FY.Id;
                model.FinancialYear = _FY.FYYearCode;
                model.CanEditReceipt = true;
                model.DepartmentName = _Department.DepartmentName;

                var _Receipt = mapper.Map<ReceiptIncome>(model);
                _Receipt.ReceiptIncomeDetails = mapper.Map<List<ReceiptIncomeDetail>>(model.ReceiptTransactionList);

                // _fMSUnitOfWork.ReceiptRepository.AddReceiptAccountTransaction(primaryReceipt, userId, LedgerCodeVM);
                _fMSUnitOfWork.ReceiptRepository.AddReceiptIncome(_Receipt, userId, new LedgerCodeVM());

                _fMSUnitOfWork.Save();
            }
           
            return model;
        }

        public ReceiptDetailAddModelVM UpdateReceipt(int Id, int userId)
        {
            var receiptIncome = _fmsSetupService.GetAll<ReceiptIncomeUpdate, ReceiptIncome>(xc => xc.ReceiptIncomeId == Id).FirstOrDefault();
            receiptIncome.CanEditReceipt = false;
            
            Update<ReceiptIncomeUpdate, ReceiptIncome>(receiptIncome, userId);
            //var result = new ReceiptDetailAddModelVM();
            //result.ReceiptIncomeId = receiptIncome.ReceiptIncomeId;
            //result.VoucherNo = receiptIncome.VoucherNo;
            var result = new ReceiptDetailAddModelVM
            {
                ReceiptIncomeId = receiptIncome.ReceiptIncomeId,
                VoucherNo = receiptIncome.VoucherNo
            };

            _fMSUnitOfWork.ReceiptRepository.ReverseReceiptTransaction(result.VoucherNo, userId);


            _fMSUnitOfWork.Save();
            return result;
        }

        public int UpdateReceiptDueIfMismatchLMS(object[] parameters)
        {
            int result = 0;
            // int UpdateReceiptDueIfMismatchLMS(object[] parameters)
            var data = _fMSUnitOfWork.ReceiptRepository.UpdateReceiptDueIfMismatchLMS(parameters);
            return data;
        }

        public ReceiptDetailAddModelVM UpdateReceiptDue(ReceiptDetailAddModelVM ReceiptDetailAddModelVM, int userId, int regid = 0)
        {
            var receiptIncome = _fmsSetupService.GetAll<ReceiptDueUpdate, ReceiptDue>(xc => xc.ReceiptDueId == ReceiptDetailAddModelVM.ReceiptIncomeId).FirstOrDefault();
            receiptIncome.CanEditReceipt = false;
            receiptIncome.TypeDesc = ReceiptDetailAddModelVM.TypeDesc;
            receiptIncome.TypeInfo = ReceiptDetailAddModelVM.TypeInfo;
            receiptIncome.ClearanceDate = Convert.ToDateTime(ReceiptDetailAddModelVM.ClearanceDate, cultures);
            Update<ReceiptDueUpdate, ReceiptDue>(receiptIncome, userId);
            var result = new ReceiptDetailAddModelVM
            {
                ReceiptIncomeId = receiptIncome.ReceiptDueId,
                VoucherNo = receiptIncome.VoucherNo
            };
            _currentFYId = _commonService.GetCurrentFYId();

            int partyId = Convert.ToInt32(receiptIncome.LedgerId, cultures);
            int departmentID = Convert.ToInt32(receiptIncome.DepartmentId, cultures);
            if (ReceiptDetailAddModelVM.TypeInfo != null && ReceiptDetailAddModelVM.TypeInfo.ToLowerInvariant() == "true")
            {
                var receiptDues = _fmsSetupService.GetAll<ReceiptDueDetail, ReceiptDueDetail>(xc => (int)xc.ReceiptDueId == ReceiptDetailAddModelVM.ReceiptIncomeId).ToList();
                _fMSUnitOfWork.ReceiptRepository.AddDue(receiptDues, userId, result.VoucherNo, _currentFYId, departmentID, partyId);
            }

            _fMSUnitOfWork.Save();
            return result;
        }

        public ReceiptDetailAddModelVM UpdateReceiptDueLMS(List<ReceiptDetailAddModelVM> ReceiptDetailAddModelVM, int userId, int regid = 0)
        {
            var result = new ReceiptDetailAddModelVM();
            //ReceiptDetailAddModelVM = _fmsSetupService.GetAll<ReceiptDetailAddModelVM, ReceiptDue>(xc => xc.RegId == regid).ToList();

            foreach (var x in ReceiptDetailAddModelVM)
            {
                int receiptdueID = Convert.ToInt32(x.ReceiptDueId, cultures);
                var receiptIncome = _fMSUnitOfWork.ReceiptDueRepository.GetAll(xc => xc.ReceiptDueId == receiptdueID).FirstOrDefault();
                //var receiptIncome = _fmsSetupService.GetAll<ReceiptDueUpdate, ReceiptDue>(xc => xc.ReceiptDueId == x.ReceiptIncomeId).FirstOrDefault();
                receiptIncome.CanEditReceipt = false;
                receiptIncome.TypeDesc = x.TypeDesc;
                receiptIncome.TypeInfo = x.TypeInfo;
                receiptIncome.ClearanceDate = Convert.ToDateTime(x.ClearanceDate, cultures);
                // Update<ReceiptDueUpdate, ReceiptDue>(receiptIncome, userId);

                if (x.TypeInfo == "False")
                {
                    //receiptIncome.IsActive = false;
                }

                _fMSUnitOfWork.ReceiptRepository.saveReceiptDue(receiptIncome, userId);

                if (x.ScheduleIDRange != null)
                {
                    PaymentScheduleVM schedule = new PaymentScheduleVM();
                    string[] split = x.ScheduleIDRange.Split('-');

                    int FirstNumber = Convert.ToInt32(split[0], cultures);
                    int LastNumber = Convert.ToInt32(split[split.Length - 1], cultures);
                    //foreach (var vscheduleid in split)
                    for (int i = FirstNumber; i <= LastNumber; i++)
                    {

                        var paymentSchedule = _fMSUnitOfWork.PaymentScheduleRepository.GetByOptions(xc => (int)xc.Schedule_UID == (int)i);

                        if (x.TypeInfo == "False")
                        {
                            paymentSchedule.IsPostedInFMS = null;
                        }
                        else
                        { paymentSchedule.IsPostedInFMS = true; }
                        _fMSUnitOfWork.ReceiptRepository.UpdateScheduleData(paymentSchedule, userId);
                    }
                }
                else
                {
                    PaymentScheduleVM schedule = new PaymentScheduleVM();
                    var paymentSchedule = _fMSUnitOfWork.PaymentScheduleRepository.GetByOptions(xc => (int)xc.Schedule_UID == receiptIncome.ScheduleID);


                    if (paymentSchedule != null)
                    {

                        if (x.TypeInfo == "False")
                        {
                            paymentSchedule.IsPostedInFMS = null;
                        }
                        else
                        {
                            paymentSchedule.IsPostedInFMS = true;
                        }

                        _fMSUnitOfWork.ReceiptRepository.UpdateScheduleData(paymentSchedule, userId);
                    }


                }
                //    if (x.TypeInfo == "False")
                //{
                //    if (x.ScheduleIDRange != null)
                //    {
                //        PaymentScheduleVM schedule = new PaymentScheduleVM();
                //        string [] split = x.ScheduleIDRange.Split("-");

                //        foreach (var scheduleid in split)
                //        {
                //            var paymentSchedule = _fMSUnitOfWork.PaymentScheduleRepository.GetByOptions(xc => (int)xc.Schedule_UID == (int) scheduleid);
                //            paymentSchedule.IsPostedInFMS = null;
                //            _fMSUnitOfWork.ReceiptRepository.UpdateScheduleData(paymentSchedule, userId);
                //        }
                //    }
                //    else {
                //        PaymentScheduleVM schedule = new PaymentScheduleVM();
                //        var paymentSchedule = _fMSUnitOfWork.PaymentScheduleRepository.GetByOptions(xc => (int)xc.Schedule_UID == receiptIncome.ScheduleID);
                //        paymentSchedule.IsPostedInFMS = null;
                //        _fMSUnitOfWork.ReceiptRepository.UpdateScheduleData(paymentSchedule, userId);
                //    }

                //}
                //else if (x.TypeInfo == "True")
                //{

                //    PaymentScheduleVM schedule = new PaymentScheduleVM();
                //    var paymentSchedule = _fMSUnitOfWork.PaymentScheduleRepository.GetByOptions(xc => (int)xc.Schedule_UID == receiptIncome.ScheduleID);
                //    paymentSchedule.IsPostedInFMS = true;
                //    _fMSUnitOfWork.ReceiptRepository.UpdateScheduleData(paymentSchedule, userId);
                //}



                result = new ReceiptDetailAddModelVM
                {
                    ReceiptIncomeId = receiptIncome.ReceiptDueId,
                    VoucherNo = receiptIncome.VoucherNo
                };
                _currentFYId = _commonService.GetCurrentFYId();

                int partyId = Convert.ToInt32(receiptIncome.LedgerId, cultures);
                int departmentID = Convert.ToInt32(receiptIncome.DepartmentId, cultures);
                if (x.TypeInfo != null && x.TypeInfo.ToLowerInvariant() == "true")
                {
                    var receiptDues = _fmsSetupService.GetAll<ReceiptDueDetail, ReceiptDueDetail>(xc => (int)xc.ReceiptDueId == receiptdueID).ToList();
                    _fMSUnitOfWork.ReceiptRepository.AddDue(receiptDues, userId, result.VoucherNo, _currentFYId, departmentID, partyId);
                }
            }
            _fMSUnitOfWork.Save();
            return result;
        }



        public ReceiptDetailAddModelVM ReverseReceiptTransaction(int Id, int userId)
        {
            var receiptIncome = _fmsSetupService.GetAll<ReceiptIncomeUpdate, ReceiptIncome>(xc => xc.ReceiptIncomeId == Id).FirstOrDefault();
            receiptIncome.CanEditReceipt = false;
            Update<ReceiptIncomeUpdate, ReceiptIncome>(receiptIncome, userId);
            var result = new ReceiptDetailAddModelVM
            {
                ReceiptIncomeId = receiptIncome.ReceiptIncomeId,
                VoucherNo = receiptIncome.VoucherNo
            };
            Save();
            return result;
        }


        public List<M> GetAllInfo<M, T>(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "") where M : class where T : class
        {
            var model = _IPIMSService.GetAll<M, T>(filter, orderBy, includeProperties);
            return model;
        }




        //public List<BankNameListVM> GetBankMasterDetail()
        //{
        //    var result = new List<BankNameListVM>();
        //    //result = _receiptRepository.GetBankMasterDetail();
        //    result = _mapper.Map<List<BankNameListVM>>(_receiptRepository.GetBankMasterDetail().Where(xc => (bool)xc.IsActive));

        //    return result;
        //}

        public ReceiptDetailOtherAddModelVM CreateReceiptOther(ReceiptDetailOtherAddModelVM receiptDetailAddModelVM, int userId)
        {
            #region Get Voucher Number By Module
            //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ReceiptIncomeCode);
            //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            //{
            //    receiptDetailAddModelVM.PrimaryReceiptVM.VoucherNo = documentNumberingScheme.DocumentNumber;
            //    documentNumberingScheme.DocCurrNo++;
            //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
            //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
            //}

            var _DocumentInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.RECEIPT_INCOME);
            if (_DocumentInfo != null && !string.IsNullOrEmpty(_DocumentInfo.DocumentNo))
            {
                receiptDetailAddModelVM.PrimaryReceiptVM.VoucherNo = _DocumentInfo.DocumentNo;
            }
            #endregion

            var receiptIncome = mapper.Map<ReceiptIncome>(receiptDetailAddModelVM);
            _fMSUnitOfWork.ReceiptOtherRepository.CreateReceiptOther(receiptIncome);
            _fMSUnitOfWork.Save();
            return receiptDetailAddModelVM;
        }

        public ReceiptDetailAddModelVM AddReceiptDue(ReceiptDetailAddModelVM addReceipt, int userId, List<PaymentScheduleVM> lst, string emptryString)
        {
            #region Get Voucher Number By Module
            //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleName(DocumentModules.ReceiptDueCode);
            //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
            //{
            //    addReceipt.VoucherNo = documentNumberingScheme.DocumentNumber;
            //    documentNumberingScheme.DocCurrNo++;
            //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);
            //    _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
            //}

            var _DocumentInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.RECEIPT_INCOME);
            if (_DocumentInfo != null && !string.IsNullOrEmpty(_DocumentInfo.DocumentNo))
            {
                addReceipt.VoucherNo = _DocumentInfo.DocumentNo;
            }
            #endregion

            var primaryReceipt = mapper.Map<ReceiptDue>(addReceipt);
            this._currentFYId = _commonService.GetCurrentFYId();
            primaryReceipt.CanEditReceipt = true;
            primaryReceipt.FYCode = _currentFYId;
            primaryReceipt.ReceiptDueDetails = mapper.Map<List<ReceiptDueDetail>>(addReceipt.HeadDetailVMs);
            LedgerCodeVM LedgerCodeVM = new LedgerCodeVM
            {
                BankBalance = addReceipt.BankLedgerId
            };
            LedgerCodeVM.CGSTPayable = Convert.ToInt32(_CGST, cultures);
            LedgerCodeVM.SGSTPayable = Convert.ToInt32(_SGST, cultures);
            LedgerCodeVM.IGSTPayable = Convert.ToInt32(_IGST, cultures);

            var schedule = mapper.Map<List<PaymentSchedule>>(lst);

            _fMSUnitOfWork.ReceiptRepository.AddReceiptDue(primaryReceipt, userId, LedgerCodeVM, schedule);

            _fMSUnitOfWork.Save();

            return addReceipt;
        }
        public DataSourceResult GetAllReceiptDetails(DataSourceRequest request, ReceiptDetailAddModelVM searchModel,int? RoleId,int UserId)
        {
            int departmentId = 0;
            int bankId = 0;
            int brachId = 0;

            //var challanData = GetData<Challan_Master>();
            var challanData = GetDataFMS<ChallanMaster>();
            var branchmaster = GetDataFMS<BranchMaster>();
            var BranchMasterPMIS = GetDataFMS<BranchMaster>();
            var bankMasterPMIS = GetDataFMS<BankMaster>();
            var departmentMst = GetDataFMS<DepartmentMaster>();
            if (RoleId != FMSConstant.ADMIN_ROLE_ID)
            {
                var PIMSDepartmentListByUserId = _commonService.GetUmDepartmentUserData(UserId);
                List<int?> departmentlist = new List<int?>();
                foreach(var item in PIMSDepartmentListByUserId)
                {
                    departmentlist.Add(item.DepartmentId);
                }
                departmentMst = departmentMst.Where(item => departmentlist.Any(item2 => item2.Value == item.DepartmentId));
                List<DepartmentMaster> listtest = departmentMst.ToList();
            }
            else
            {
                departmentMst = departmentMst;
            }

            //var BranchMasterPMIS = GetData<BranchMst>();
            //var bankMasterPMIS = GetData<BankMst>();
            //var departmentMst = GetData<DepartmentMst>();

            List<string> bankBranchIdLst = new List<string>();

            if (!string.IsNullOrEmpty(searchModel.DepartmentId))
            {
                departmentId = Convert.ToInt32(searchModel.DepartmentId);
            }

            if (!string.IsNullOrEmpty(searchModel.BankCodeId))
            {
                brachId = Convert.ToInt32(searchModel.BankCodeId);
            }
            if (!string.IsNullOrEmpty(searchModel.BankId))
            {
                bankId = Convert.ToInt32(searchModel.BankId);

                bankBranchIdLst = branchmaster.Where(x => x.bankId == bankId).Select(c => c.Bank_BranchCode).ToList();

            }
            if (!string.IsNullOrEmpty(searchModel.BankId) && !string.IsNullOrEmpty(searchModel.BankCodeId))
            {
                bankBranchIdLst = branchmaster.Where(x => x.bankId == bankId && x.branchId == brachId).Select(c => c.Bank_BranchCode).ToList();

            }

            var query = challanData.AsQueryable();
            if (bankBranchIdLst.Count > 0)
            {
                query = (from qry in query
                         join branch in BranchMasterPMIS on qry.Branch_Id equals branch.branchId
                         where bankBranchIdLst.Contains(branch.Bank_BranchCode)
                         select qry
                         );
            }
            if (searchModel.ChallanNo != null)
            {
                query = (from qry in query
                         where qry.Challan_Id == searchModel.ChallanNo
                         select qry
                        );
            }
            if (departmentId > 0 )
            {
                query = (from qry in query
                         where qry.Department_Id == departmentId
                         select qry
                        );
            }

            var data = (from chal in query
                        join bank in bankMasterPMIS on chal.Bank_Id equals bank.bankId
                        join branch in BranchMasterPMIS on chal.Branch_Id equals branch.branchId
                        join dept in departmentMst on chal.Department_Id equals dept.DepartmentId
                        select new ChallanViewModel
                        {
                            Allottee = chal.Allottee,
                            Bank_Id = chal.Bank_Id,
                            BankName = bank.bankName,
                            Branch_Id = chal.Branch_Id,
                            BranchName = branch.branchName,
                            Challan_Id = chal.Challan_Id,
                            Department_Id = chal.Department_Id,
                            Id = chal.Id,
                            Content = chal.Content,
                            Rid = chal.Rid,
                            DepartmentName = dept.DepartmentName,
                            ChallanTypeId=chal.ChallanTypeId
                        });

            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptIncomeAsDataSource(DataSourceRequest request, ReceiptIncomeVVM model)
        {
            var data = (from income in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                        let challan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c=>c.Challan_Id==income.ChallanNo)
                        let config = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(f=>f.ConfigId==income.PaymentReceiveTypeId && f.ConfigType.ToUpper()== "PAYMENT_MODE")
                        where (model.ReceiptIncomeId == 0 || income.ReceiptIncomeId == model.ReceiptIncomeId)
                         && (model.VoucherNo == null || income.VoucherNo == model.VoucherNo)
                         && (model.BankId == null || income.BankId == model.BankId)
                         && (model.BankCode == null || income.BankCode == model.BankCode)
                         && (model.ChallanNo == null || income.ChallanNo == model.ChallanNo)
                         && (model.ChallanAmount == null || income.ChallanAmount == model.ChallanAmount)
                         && (model.DepartmentId == null || income.DepartmentId == model.DepartmentId)
                         && (model.FinancialYear == null || income.FinancialYear == model.FinancialYear)
                         && (model.ApplicantName == null || income.ApplicantName.Contains(model.ApplicantName))
                         && (model.VoucherDate == null || DbFunctions.TruncateTime(income.VoucherDate) == DbFunctions.TruncateTime(model.VoucherDate))
                         && (model.DepositeDate == null || DbFunctions.TruncateTime(income.DepositeDate) == DbFunctions.TruncateTime(model.DepositeDate))
                        select new ReceiptIncomeVVM
                        {
                            ReceiptIncomeId = income.ReceiptIncomeId,
                            SourceReferenceNo = income.SourceReferenceNo,
                            SourceTypeId = income.SourceTypeId,
                            VoucherNo = income.VoucherNo,
                            VoucherDate = income.VoucherDate,
                            ChallanNo = income.ChallanNo,
                            ChallanAmount = income.ChallanAmount,
                            BankId = income.BankId,
                            BankName = income.BankName,
                            BankCode = income.BankCode,
                            DepositeDate = income.DepositeDate,
                            ClearanceDate = income.ClearanceDate,
                            DepositorName = income.DepositorName,
                            ApplicantName = income.ApplicantName,
                            ApplicantAddress = income.ApplicantAddress,
                            RegId = income.RegId,
                            DepartmentId = income.DepartmentId,
                            DepartmentName = income.DepartmentName,
                            GSTNo = income.GSTNo,
                            SectorId = income.SectorId,
                            SectorName = income.SectorName,
                            BlockId = income.BlockId,
                            BlockName = income.BlockName,
                            PlotName = income.PlotName,
                            FYCode = income.FYCode,
                            FinancialYear = income.FinancialYear,
                            CanEditReceipt =income.CanEditReceipt,
                            Description=income.Description,
                            PaymentReceivedTypeId=income.PaymentReceiveTypeId,
                            TypeInfo = income.TypeInfo,
                            TypeDesc = income.TypeDesc,
                            PIMSReceiptStatus = income.PIMSReceiptStatus,
                            PaymentReceivedType = config != null ? config.ConfigValue : null,
                            OldChallanId = challan != null ? challan.OldChallanId : null
                        });
            return data.ToDataSourceResult(request);
        }


        #region LMS Integration

        public List<ReceiptIncomeDetailCumulativeViewModelVM> GetDetailsRecordCumulative(List<ReceiptIncomeDetailViewModelVM> lst)
        {
            var query = lst
            .GroupBy(g => new
            {
                g.SubDepositHead,
                g.DepositHead,

            })
            .Select(group => new
            {
                //SubDepositHeadId = group.Key.SubDepositHeadId,
                //DepositHeadId = group.Key.DepositHeadId,
                SubDepositHead = group.Key.SubDepositHead,
                DepositHead = group.Key.DepositHead,
                CGSTPayableAmount = group.Sum(a => a.CGSTPayableAmount),
                SGSTPayableAmount = group.Sum(c => c.SGSTPayableAmount)
            }).ToList();




            var receiptlist = mapper.Map<List<ReceiptIncomeDetailCumulativeViewModelVM>>(query);
            var totalList = new ReceiptIncomeDetailCumulativeViewModelVM();
            decimal totalCGSTPayableAmount = 0; decimal totalSGSTPayableAmount = 0;
            foreach (var x in receiptlist)
            {
                totalCGSTPayableAmount += (decimal)x.CGSTPayableAmount;
                totalSGSTPayableAmount += (decimal)x.SGSTPayableAmount;
            }
            totalList.SubDepositHead = "Total (Rs.)";
            totalList.CGSTPayableAmount = totalCGSTPayableAmount; totalList.SGSTPayableAmount = totalSGSTPayableAmount;
            receiptlist.Add(totalList);
            return receiptlist;

        }
        public List<ReceiptIncomeDetailAddModelVM> ReturnHeadList(List<PaymentScheduleVM> lst)
        {
            var headlist = new List<ReceiptIncomeDetailAddModelVM>();

            if (lst.Count > 0)
            {
                var finalResult = lst.OrderByDescending(t => t.PaymentDueDate).First();
                if (finalResult.Balance > 0)
                {
                    var head = new ReceiptIncomeDetailAddModelVM
                    {
                        DepositHeadId = Constants.RentAccountCategory,// 1;
                        PrimaryHeadId = Constants.RentAccountHead, //1715;
                        SubDepositHeadId = Constants.RentPrimaryAccount, //1733;
                        CGSTPayableAmount = Math.Round((decimal)finalResult.Balance, 2), //deit
                        SGSTPayableAmount = 0  //credit
                    };
                    headlist.Add(head);

                    var head1 = new ReceiptIncomeDetailAddModelVM
                    {
                        DepositHeadId = Constants.AccuredRentAccountCategory, //4;
                        PrimaryHeadId = Constants.AccuredRentAccountHead, //3715;
                        SubDepositHeadId = Constants.AccuredRentPrimaryAccount, //3717;
                        CGSTPayableAmount = 0, //deit
                        SGSTPayableAmount = Math.Round((decimal)finalResult.Balance, 2) //credit
                    };
                    headlist.Add(head1);


                }



                if (finalResult.PenalInterest > 0)
                {

                    if (finalResult.PenalInterest > 0)
                    {
                        var head = new ReceiptIncomeDetailAddModelVM
                        {
                            DepositHeadId = Constants.PIAccountCategory, //1;
                            PrimaryHeadId = Constants.PIAccountHead, //1715;
                            SubDepositHeadId = Constants.PIPrimaryAccount, //4122;
                            CGSTPayableAmount = Math.Round((decimal)finalResult.PenalInterest, 2), //deit
                            SGSTPayableAmount = 0  //credit
                        };
                        headlist.Add(head);


                        var head1 = new ReceiptIncomeDetailAddModelVM
                        {
                            DepositHeadId = Constants.AccuredPIAccountCategory, //4;
                            PrimaryHeadId = Constants.AccuredPIAccountHead, //3891;
                            SubDepositHeadId = Constants.AccuredPIPrimaryAccount, //4120;
                            CGSTPayableAmount = 0,
                            SGSTPayableAmount = Math.Round((decimal)finalResult.PenalInterest, 2) //credit
                        };
                        headlist.Add(head1);
                    }

                }
                else
                {
                    if (finalResult.FeesAndPenalty > 0)
                    {
                        var head = new ReceiptIncomeDetailAddModelVM
                        {
                            DepositHeadId = Constants.RentAccountCategory, //1;
                            PrimaryHeadId = Constants.RentAccountHead, //1715;
                            SubDepositHeadId = Constants.PaneltyPrimaryAccount, //4122;
                            CGSTPayableAmount = Math.Round((decimal)finalResult.FeesAndPenalty, 2), //deit
                            SGSTPayableAmount = 0  //credit
                        };
                        headlist.Add(head);


                        var head1 = new ReceiptIncomeDetailAddModelVM
                        {
                            DepositHeadId = Constants.AccuredPaneltyAccountCategory, //4;
                            PrimaryHeadId = Constants.AccuredPaneltyAccountHead, //3891;
                            SubDepositHeadId = Constants.AccuredPaneltyPrimaryAccount, //4120;
                            CGSTPayableAmount = 0, //deit
                            SGSTPayableAmount = Math.Round((decimal)finalResult.FeesAndPenalty, 2) //credit
                        };
                        headlist.Add(head1);
                    }

                }



                //if (finalResult.PenalInterest > 0)
                //{
                //    var head = new ReceiptIncomeDetailAddModelVM();
                //    head.DepositHeadId = 1;
                //    head.PrimaryHeadId = 1715;
                //    head.SubDepositHeadId = 4123;
                //    head.CGSTPayableAmount = finalResult.PenalInterest; //deit
                //    head.SGSTPayableAmount = 0;  //credit
                //    headlist.Add(head);
                //}
            }

            return headlist;
        }
        public ReceiptDetailAddModelVM GetDuesByRegistrationId(int AllocationNumber, int Checking, out List<PaymentScheduleVM> pment, DateTime? dtFrom = null, DateTime? dtTo = null)
        {
            List<PaymentScheduleVM> PaymentSchedule1 = new List<PaymentScheduleVM>();
            var receiptDetailAddModel = new ReceiptDetailAddModelVM();
            List<ReceiptIncomeDetailAddModelVM> headDetailsVM = new List<ReceiptIncomeDetailAddModelVM>();

            var dataAllottee = _fMSUnitOfWork.PropertyAllocationRepository.GetAll(x => x.Allocation_UID == AllocationNumber).FirstOrDefault();

            if (dataAllottee != null)
            {
                var propPayment = _fMSUnitOfWork.PropPaymentRepository.GetAll(x => x.AllocationUID == AllocationNumber).FirstOrDefault();

                if (propPayment != null)
                {
                    var allocationPropertyRent = _fMSUnitOfWork.AllocationPropertyRentRepository.GetAll(x => x.AllocationID == AllocationNumber).FirstOrDefault();

                    if (allocationPropertyRent != null)
                    {
                        var propertyMaster = _fMSUnitOfWork.PropertyMasterRepository.GetAll(x => x.PropertyID == allocationPropertyRent.PropertyID).FirstOrDefault();
                        var propertydetails = _fMSUnitOfWork.PropertyDetailRepository.GetAll(x => x.PropertyID == propertyMaster.PropertyID).FirstOrDefault();

                        var head = new ReceiptIncomeDetailAddModelVM();

                        if (propPayment != null)
                        {
                            var schedule = GetAllottedPropertyDetails(AllocationNumber, propPayment.PropPayUID, Checking, dtFrom, dtTo);
                            PaymentSchedule1 = schedule;
                            if (schedule != null)
                            {
                                receiptDetailAddModel.RegistrationId = Convert.ToString(AllocationNumber, cultures);

                                if (propertyMaster.DepartmentID.ToString() == "10")
                                {
                                    receiptDetailAddModel.DepartmentId = "90";
                                }
                                else
                                {
                                    receiptDetailAddModel.DepartmentId = propertyMaster.DepartmentID.ToString();
                                }
                                receiptDetailAddModel.Sector = propertydetails.SectorID.ToString();
                                receiptDetailAddModel.Block = propertydetails.BlockID.ToString();
                                receiptDetailAddModel.PlotNo = propertyMaster.PlotNo;
                                receiptDetailAddModel.PartyId = Convert.ToString(dataAllottee.CustomerUID, cultures); //dataAllottee.CustomerUID.ToString();
                                receiptDetailAddModel.SourceTypeId = "2";
                                receiptDetailAddModel.HeadDetailVMs = ReturnHeadList(schedule);
                            }
                        }
                    }
                }
            }
            pment = PaymentSchedule1;
            return receiptDetailAddModel;

        }


        public PropertyAllocationVM GetPropertyAllocationByAllocationId(int allocationId)
        {
            var propertyAllocation = new PropertyAllocationVM();
            var propertyAllocations = _fMSUnitOfWork.PropertyAllocationRepository.GetAll(x => x.Allocation_UID == allocationId).ToList();
            try
            {

                var _allocationDetails = (from details in propertyAllocations
                                          where details.Allocation_UID == allocationId
                                          select new PropertyAllocationVM
                                          {
                                              Allocation_UID = details.Allocation_UID,
                                              CustomerUID = details.CustomerUID,
                                              CustomerType = details.CustomerType,
                                              Lease_StartDate = details.Lease_StartDate,
                                              Lease_EndDate = details.Lease_EndDate,
                                              AllotmentDate = details.Lease_StartDate,
                                              PossessionDate = details.PossessionDate,
                                              PossessionStatus = details.PossessionStatus,
                                              BillingDate = details.BillingDate,
                                              FormNumber = details.FormNumber,
                                              Status = details.Status,
                                              ApproverBy = details.ApproverBy,
                                              ApproveDate = details.ApproveDate,
                                              Remark = details.Remark,
                                              PossessionStatusName = details.PossessionStatus == FMSConstant.POSSESSION_TAKEN_ID.ToString() ? FMSConstant.POSSESSION_TAKEN : ((details.PossessionStatus == FMSConstant.POSSESSION_NOT_TAKEN_ID.ToString()) ? FMSConstant.POSSESSION_NOT_TAKEN : string.Empty),
                                              StatusName = details.Status == FMSConstant.ALLOTMENT_IN_PROCESS_ID
                                                              ? FMSConstant.ALLOTMENT_IN_PROCESS
                                                              : (details.Status == FMSConstant.ALLOTMENT_ALLOTTED_ID
                                                              ? FMSConstant.ALLOTMENT_ALLOTTED
                                                              : (details.Status == FMSConstant.ALLOTMENT_REJECTED_ID
                                                              ? FMSConstant.ALLOTMENT_REJECTED
                                                              : (details.Status == FMSConstant.ALLOTMENT_SURRENDER_ID
                                                              ? FMSConstant.ALLOTMENT_SURRENDER
                                                              : (details.Status == FMSConstant.ALLOTMENT_CANCELLED_ID
                                                              ? FMSConstant.ALLOTMENT_CANCELLED
                                                              : FMSConstant.ALLOTMENT_NOT_ALLOTTED))))
                                          }
                                           ).FirstOrDefault();

                var InstallmentDate = ((DateTime)_allocationDetails.Lease_StartDate).AddMonths(1);
                _allocationDetails.InstallmentDate = InstallmentDate;
                propertyAllocation = _allocationDetails;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return propertyAllocation;
        }

        public List<PaymentScheduleVM> GetPropertyPaymentScheduleByAllocationId(int paymentId, int Checking, DateTime? dtFfrom, DateTime? dtTo)
        {
            var PaymentSchedulelst = new List<PaymentScheduleVM>();
            var allProperty = new List<PaymentScheduleVM>();
            if (Checking == 0)
            {
                allProperty = GetPropertyPaymentScheduleByAllocationIdResult(paymentId);
            }
            else
            {
                allProperty = GetPropertyPaymentScheduleByAllocationIdResult(paymentId).Where(x => x.PaymentDueDate >= (DateTime)dtFfrom && x.PaymentDueDate <= (DateTime)dtTo).ToList();

            }

            var RecentPaymentToScheduleUID = allProperty.Where(x => x.LastPaymentMade == true).Select(x => x.Schedule_UID).FirstOrDefault();
            int? schedule_UID = 0;
            decimal? balance_Amt = 0;
            decimal? feesAndPenalty = 0;
            decimal? TotalFeesAndPenalty = 0;
            decimal? penaltyUsedForBalance = 0;
            decimal? penal_Interest = 0;
            bool goInside = true;   //specially made to traverse the below if condition just once
            int i = 0;

            for (int j = 0; j < allProperty.Count(); j++)
            {
                if (allProperty[j].HistoricalData == false && goInside == true)
                {
                    balance_Amt = 0;
                    penal_Interest = 0;
                    TotalFeesAndPenalty = 0;
                    penaltyUsedForBalance = 0;
                    goInside = false;

                }
                PaymentScheduleVM propertySchedule = new PaymentScheduleVM();
                if (schedule_UID == allProperty[j].Schedule_UID)
                {
                    PaymentSchedulelst[i - 1].IsDisplay = 0;
                    propertySchedule.IsDisplay = 1;
                    schedule_UID = allProperty[j].Schedule_UID;
                }
                else
                {
                    propertySchedule.IsDisplay = 1;
                    schedule_UID = allProperty[j].Schedule_UID;
                }
                if (allProperty[j].AmountPaid == null)
                    allProperty[j].AmountPaid = 0;
                if (allProperty[j].PenalInterest == null)
                    allProperty[j].PenalInterest = 0;
                if (allProperty[j].FeesAndPenalty == null)
                    allProperty[j].FeesAndPenalty = 0;
                balance_Amt = balance_Amt + allProperty[j].AmountPaid;
                penal_Interest = penal_Interest + allProperty[j].PenalInterest;
                propertySchedule.Schedule_UID = allProperty[j].Schedule_UID;
                propertySchedule.PropPayUID = allProperty[j].PropPayUID;
                propertySchedule.PaymentDueDate = allProperty[j].PaymentDueDate;
                propertySchedule.PenalInterest = allProperty[j].PenalInterest;

                propertySchedule.Description = allProperty[j].Description;


                propertySchedule.MonthlyRemaining = allProperty[j].MonthlyRemaining;
                propertySchedule.LastPaymentDate = allProperty[j].LastPaymentDate;
                propertySchedule.IsPostedInFMS = allProperty[j].IsPostedInFMS;


                if (allProperty[j].AmountPaid != 0)
                {
                    if (j > 0 && allProperty[j].Schedule_UID == allProperty[j - 1].Schedule_UID)
                    {
                        propertySchedule.AmountDue = allProperty[j - 1].AmountDue + allProperty[j - 1].FeesAndPenalty + allProperty[j - 1].PenalInterest - allProperty[j - 1].AmountPaid;
                    }
                    else
                    {
                        propertySchedule.AmountDue = allProperty[j].AmountDue;
                    }
                }
                else
                    propertySchedule.AmountDue = allProperty[j].AmountDue;

                if (propertySchedule.AmountDue < 0)
                    propertySchedule.AmountDue = 0;

                //ChallanID = ps.ChallanID,
                if (allProperty[j].RentAmount == null)
                    allProperty[j].RentAmount = 0;
                if (allProperty[j].TDSAmount == null)
                    allProperty[j].TDSAmount = 0;
                propertySchedule.RentAmount = allProperty[j].RentAmount;
                propertySchedule.TDSAmount = allProperty[j].TDSAmount;
                propertySchedule.AmountPaid = allProperty[j].AmountPaid;

                if (j == 0)
                    propertySchedule.FeesAndPenalty = feesAndPenalty;
                else if (j > 0 && allProperty[j].Schedule_UID != allProperty[j - 1].Schedule_UID)
                    if (allProperty[j].FeesAndPenalty > 0 && feesAndPenalty != 0)
                        propertySchedule.FeesAndPenalty = feesAndPenalty;
                    else
                        propertySchedule.FeesAndPenalty = allProperty[j].FeesAndPenalty;
                else
                    propertySchedule.FeesAndPenalty = 0;

                if (allProperty[j].Status != 2)
                    TotalFeesAndPenalty += propertySchedule.FeesAndPenalty;

                penaltyUsedForBalance += propertySchedule.FeesAndPenalty;

                if (allProperty[j].Schedule_UID < RecentPaymentToScheduleUID && propertySchedule.IsDisplay == 1 && allProperty[j].Status != 2 && allProperty[j].HistoricalData == false)
                {
                    propertySchedule.Balance = 0;
                    propertySchedule.Status = 2;
                }
                else
                {
                    propertySchedule.Status = allProperty[j].Status;
                    if (allProperty[j].Status == 2 && allProperty[j].AmountPaid == 0 && j != 0)
                        propertySchedule.Balance = 0;
                    else
                    {
                        if (j == 0)
                            propertySchedule.Balance = (allProperty[j].Balance + propertySchedule.FeesAndPenalty + penal_Interest) - balance_Amt;
                        else if (j > 0 && (allProperty[j].Schedule_UID == allProperty[j - 1].Schedule_UID))
                            propertySchedule.Balance = PaymentSchedulelst[j - 1].Balance - propertySchedule.AmountPaid;
                        else
                            propertySchedule.Balance = (allProperty[j].Balance + penaltyUsedForBalance + penal_Interest) - balance_Amt;
                    }
                }

                propertySchedule.Challan = allProperty[j].Challan;
                propertySchedule.ChallanID = allProperty[j].ChallanID;
                propertySchedule.PaymentDate = allProperty[j].PaymentDate;
                propertySchedule.PaymentState = allProperty[j].PaymentState;
                propertySchedule.AdjustFromAdvance = allProperty[j].AdjustFromAdvance;
                propertySchedule.HistoricalData = allProperty[j].HistoricalData;
                propertySchedule.UID = i + 1;
                if (propertySchedule.Balance == 0)
                {
                    propertySchedule.Status = 2;
                }
                i = i + 1;
                PaymentSchedulelst.Add(propertySchedule);
                feesAndPenalty = 0;
            }

            return PaymentSchedulelst;
        }
        public List<AllocationPenaltyVM> GetPenaltyDataByAllocationID(int AllocationID)
        {
            try
            {
                return mapper.Map<List<AllocationPenaltyVM>>(_fMSUnitOfWork.AllocationPenaltyRepository.GetAll().Where(i => i.AllocationID == AllocationID));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public List<PaymentScheduleVM> CalculateAmount(List<PaymentScheduleVM> PaymentSchedulelstlst, int allocationId)
        {
            dynamic maxRentDate = null;
            dynamic indexWhenBalance0 = null;
            var getData = _fMSUnitOfWork.AllocationPropertyRentRepository.GetAll().Where(z => z.AllocationID == allocationId).ToList();
            foreach (var x in getData)
            {
                if (x.EndDate > maxRentDate)
                    maxRentDate = x.EndDate;
            }

            var lstPaymentSchedule = PaymentSchedulelstlst;

            var penaltyData = GetPenaltyDataByAllocationID(allocationId);


            decimal TotalBalanceRemaining = 0;
            decimal TotalFees = 0;
            decimal PenalFees = 0;
            decimal TotalPenalInterest = 0;
            decimal FeeAmountAtTheEnd = 0;
            decimal totalPenalty = 0;
            bool? _IsEntryAllowed = true;
            var i = 0;
            decimal feesAndPenaltyDemand = 0; decimal PenalInterestDemand = 0; // new
            int index = 0;

            foreach (var lst in lstPaymentSchedule)
            {
                if (lst.PaymentDueDate > maxRentDate) { }
                else
                {
                    lst.AmountPaid = lst.RentAmount + lst.TDSAmount;
                    if (_IsEntryAllowed == true)
                    {
                    }
                    else if (lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID)
                        lst.Balance = (lst.AmountDue + lstPaymentSchedule[index - 1].Balance + lstPaymentSchedule[index - 1].PenalInterest - lst.AmountPaid);
                    else
                        lst.Balance = lstPaymentSchedule[index - 1].Balance + lstPaymentSchedule[index - 1].PenalInterest - lst.AmountPaid;
                    decimal feesAndPenalty = 0;
                    decimal penalInterest = 0;

                    if (lst.Balance > 0 || (lst.PaymentDate > lst.PaymentDueDate && lst.Balance > 0) || lst.PaymentState == 0 || lst.PaymentState == null)
                    {
                        foreach (var plist in penaltyData)
                        {
                            if (plist.StartDate <= lst.PaymentDueDate && lst.PaymentDueDate <= plist.EndDate)
                            {
                                var FromDate = DateTime.Now;
                                var ToDate = DateTime.Now;
                                if (lst.PaymentDate != null)
                                {
                                    if (lst.PaymentDate > lst.PaymentDueDate)
                                    {
                                        ToDate = (DateTime)lst.PaymentDate;
                                    }
                                    else
                                    {
                                        ToDate = (DateTime)lst.PaymentDueDate;
                                    }
                                }
                                else
                                {
                                    ToDate = (DateTime)lst.PaymentDueDate;
                                }
                                if (_IsEntryAllowed == true)
                                {
                                    FromDate = (DateTime)lst.PaymentDueDate;
                                }
                                else
                                {
                                    if (lstPaymentSchedule[index - 1].PaymentDate != null)
                                        FromDate = (DateTime)lstPaymentSchedule[index - 1].PaymentDate;
                                    else
                                        FromDate = (DateTime)lstPaymentSchedule[index - 1].PaymentDueDate;
                                }

                                //  var dateDiff = ToDate - FromDate;
                                TimeSpan dateDiff = ToDate - FromDate;


                                // var days = Math.Ceiling(dateDiff / 1000 / 60 / 60 / 24);
                                var days = Math.Abs(dateDiff.Days);


                                var month = 0;
                                var year = 0;
                                if (_IsEntryAllowed == true)
                                {
                                    month = lst.PaymentDueDate.Month;
                                    year = lst.PaymentDueDate.Year;
                                }
                                else
                                {
                                    month = lst.PaymentDueDate.Month;
                                    year = lst.PaymentDueDate.Year;
                                    //month = lstPaymentSchedule[index - 1].PaymentDueDate.Month - 1;
                                    //year = lstPaymentSchedule[index - 1].PaymentDueDate.Year;
                                }
                                //var noOfDays = new Date(year, month + 1, 0).getDate();
                                //var noOfDays = new DateTime(year, month + 1, 0);
                                decimal noOfDays = 0;
                                if (month == 12)
                                { noOfDays = System.DateTime.DaysInMonth(year, month + 0); }
                                else
                                { noOfDays = System.DateTime.DaysInMonth(year, month + 1); }

                                decimal fixedOrAreaPenalty = days / noOfDays;// days / noOfDays;

                                if (_IsEntryAllowed == true) { fixedOrAreaPenalty = 0; }
                                //if (feesAndPenalty > 1) { feesAndPenalty = 1; }

                                var yearsPenalty = (decimal)days / 365;

                                if (plist.PenaltyType == 44)
                                    feesAndPenalty = (decimal)plist.PenaltyValue * (decimal)fixedOrAreaPenalty;
                                else if (plist.PenaltyType == 45)
                                    feesAndPenalty = (decimal)plist.TotalArea * (decimal)plist.PenaltyValue * (decimal)fixedOrAreaPenalty;
                                else if (plist.PenaltyType == 46)
                                {
                                    //var valueBalance = 0;
                                    decimal? Balance = 0;
                                    if (_IsEntryAllowed == true)
                                    {
                                        Balance = 0;
                                    }
                                    else
                                    {
                                        Balance = lstPaymentSchedule[index - 1].Balance;

                                    }
                                    feesAndPenalty = (int)((Balance * plist.PenaltyValue) / 100) * yearsPenalty;
                                }
                                //  return ;
                            }
                        }
                        if (lst.AdjustFromAdvance == false || lst.AdjustFromAdvance == null)
                        {
                            feesAndPenalty = Math.Round(feesAndPenalty);
                            //feesAndPenalty = feesAndPenalty;
                            if (feesAndPenalty < 0)
                                feesAndPenalty = 0;

                            if (index != 0) //val.AdjustFromAdvance() != 0 && val.AdjustFromAdvance() != null
                            {
                                if (lst.Balance <= 0 || lstPaymentSchedule[index - 1].Balance <= 0)
                                    feesAndPenalty = 0;
                            }
                            lst.FeesAndPenalty = (decimal)feesAndPenalty;
                            TotalFees += feesAndPenalty;
                            PenalFees += feesAndPenalty;
                            //if (lst.Balance <= 0 || lstPaymentSchedule[index - 1].Balance <= 0)
                            //    feesAndPenalty = 0;


                            //lst.FeesAndPenalty = (decimal)feesAndPenalty;
                            //TotalFees += (decimal)feesAndPenalty;
                            //PenalFees += (decimal)feesAndPenalty;

                        }
                    }

                    TotalBalanceRemaining = (decimal)lst.Balance;
                    //}
                    if (lst.Balance >= 0 || lst.AdjustFromAdvance == true)
                    {
                        if (index != 0 && _IsEntryAllowed == false)
                        {
                            if (lst.PaymentState == 0 || lst.PaymentState == null ||
                                (feesAndPenalty != 0 && lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID) || (lst.Balance > 0 && lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID))
                            {   // || (val.PaymentState() == 1 && ((val.AmountDue() - val.AmountPaid()) > 0 && val.AmountPaid() != 0))
                                if (lst.AmountDue != 49180)
                                {
                                    ++i;
                                }
                            }
                        }
                        else if (_IsEntryAllowed == true)
                        {
                            ++i;
                        }
                    }
                    if (i == 6)
                    {
                        penalInterest = PenalFees;
                        lst.PenalInterest = penalInterest;
                        i = 0;
                        PenalFees = 0;
                    }
                    TotalPenalInterest += penalInterest;
                    PenalInterestDemand = penalInterest;
                    FeeAmountAtTheEnd += (decimal)(Math.Round((decimal)lst.FeesAndPenalty, 2));
                    if (lst.PenalInterest != 0)
                    {
                        FeeAmountAtTheEnd = 0;
                    }

                    if (lst.PenalInterest == 0)
                    {
                        feesAndPenaltyDemand += FeeAmountAtTheEnd;
                    }
                    _IsEntryAllowed = false;
                }
                if (lst.Balance <= 0)
                    indexWhenBalance0 = index;

                index = index + 1;
                totalPenalty += (decimal)lst.FeesAndPenalty;
                if (lst.PenalInterest > 0)
                { totalPenalty = 0; }

            }
            var TotalDue = TotalBalanceRemaining + FeeAmountAtTheEnd;
            //$("#totalAmountDue").val(TotalDue);
            if (lstPaymentSchedule.Count > 0)
                lstPaymentSchedule[lstPaymentSchedule.Count - 1].FeesAndPenalty = totalPenalty;

            return lstPaymentSchedule;
        }

        public List<PaymentScheduleVM> GetPropertyPaymentScheduleByAllocationIdResult(int paymentId)
        {
            var paymentSchedules = new List<PaymentScheduleVM>();
            try
            {
                paymentSchedules = (from paymentschedule in _fMSUnitOfWork.PaymentScheduleRepository.GetAll(x => x.IsPostedInFMS != true)
                                    join paymentScheduleChallan in _fMSUnitOfWork.PaymentSchedule_ChallanRepository.GetAll() on paymentschedule.Schedule_UID equals paymentScheduleChallan.Schedule_UID into psc
                                    from ps in psc.DefaultIfEmpty()
                                    where paymentschedule.PropPayUID == paymentId
                                    select new PaymentScheduleVM
                                    {
                                        Schedule_UID = paymentschedule.Schedule_UID,
                                        PropPayUID = paymentschedule.PropPayUID,
                                        PaymentDueDate = paymentschedule.PaymentDueDate,
                                        Description = paymentschedule.Description,
                                        AmountDue = paymentschedule.AmountDue,
                                        Status = paymentschedule.Status,
                                        ChallanID = ps != null ? ps.ChallanID : 0,
                                        Challan = ps != null ? ps.Challan : 0,
                                        AmountPaid = ps != null ? ps.AmountPaid : 0,
                                        PaymentDate = ps != null ? ps.PaymentDate : null,
                                        Balance = paymentschedule.Balance,
                                        LastPaymentMade = ps.LastPaymentMade != null ? ps.LastPaymentMade : false,
                                        FeesAndPenalty = paymentschedule.FeesAndPenalty,
                                        BalanceRemaining = paymentschedule.BalanceRemaining,
                                        PenalInterest = paymentschedule.PenalInterest,
                                        HistoricalData = paymentschedule.HistoricalData,
                                        PaymentState = paymentschedule.PaymentState,
                                        AdjustFromAdvance = ps != null ? ps.fromAdvance : false,
                                        RentAmount = ps != null ? ps.RentAmount : 0,
                                        TDSAmount = ps != null ? ps.TDSAmount : 0,


                                        MonthlyRemaining = paymentschedule.MonthlyRemaining,
                                        LastPaymentDate = paymentschedule.LastPaymentDate,
                                        IsPostedInFMS = paymentschedule.IsPostedInFMS

                                    }).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return paymentSchedules;
        }
        public List<PaymentScheduleVM> GetAllottedPropertyDetails(int allocationId, int PropPayUID, int Checking, DateTime? dtFfrom, DateTime? dtTo)
        {
            var paymentScheduleVM = new List<PaymentScheduleVM>();
            var _allocationDetails = GetPropertyAllocationByAllocationId(allocationId);
            if (_allocationDetails != null)
            {
                int status = (int)_allocationDetails.Status;
                if (status == FMSConstant.ALLOTMENT_ALLOTTED_ID)
                {
                    paymentScheduleVM = GetPropertyPaymentScheduleByAllocationId(PropPayUID, Checking, dtFfrom, dtTo).Where(x => x.HistoricalData == true).ToList();

                    paymentScheduleVM = CalculateAmount(paymentScheduleVM, allocationId);

                }
            }
            return paymentScheduleVM;
        }
        #endregion


        #region LMS INTEGRATION AUTO in Service, Now not used. SP used instead of this function
        public PropertyAllocationVM GetPropertyAllocationByAllocationIdAutofunction(int allocationId)
        {
            var propertyAllocation = new PropertyAllocationVM();
            var propertyAllocations = _fMSUnitOfWork.PropertyAllocationRepository.GetAll(x => x.Allocation_UID == allocationId).ToList();
            try
            {

                var _allocationDetails = (from details in propertyAllocations
                                          where details.Allocation_UID == allocationId
                                          select new PropertyAllocationVM
                                          {
                                              Allocation_UID = details.Allocation_UID,
                                              CustomerUID = details.CustomerUID,
                                              CustomerType = details.CustomerType,
                                              Lease_StartDate = details.Lease_StartDate,
                                              Lease_EndDate = details.Lease_EndDate,
                                              AllotmentDate = details.Lease_StartDate,
                                              PossessionDate = details.PossessionDate,
                                              PossessionStatus = details.PossessionStatus,
                                              BillingDate = details.BillingDate,
                                              FormNumber = details.FormNumber,
                                              Status = details.Status,
                                              ApproverBy = details.ApproverBy,
                                              ApproveDate = details.ApproveDate,
                                              Remark = details.Remark,
                                              PossessionStatusName = details.PossessionStatus == FMSConstant.POSSESSION_TAKEN_ID.ToString() ? FMSConstant.POSSESSION_TAKEN : ((details.PossessionStatus == FMSConstant.POSSESSION_NOT_TAKEN_ID.ToString()) ? FMSConstant.POSSESSION_NOT_TAKEN : string.Empty),
                                              StatusName = details.Status == FMSConstant.ALLOTMENT_IN_PROCESS_ID
                                                              ? FMSConstant.ALLOTMENT_IN_PROCESS
                                                              : (details.Status == FMSConstant.ALLOTMENT_ALLOTTED_ID
                                                              ? FMSConstant.ALLOTMENT_ALLOTTED
                                                              : (details.Status == FMSConstant.ALLOTMENT_REJECTED_ID
                                                              ? FMSConstant.ALLOTMENT_REJECTED
                                                              : (details.Status == FMSConstant.ALLOTMENT_SURRENDER_ID
                                                              ? FMSConstant.ALLOTMENT_SURRENDER
                                                              : (details.Status == FMSConstant.ALLOTMENT_CANCELLED_ID
                                                              ? FMSConstant.ALLOTMENT_CANCELLED
                                                              : FMSConstant.ALLOTMENT_NOT_ALLOTTED))))
                                          }
                                           ).FirstOrDefault();

                var InstallmentDate = ((DateTime)_allocationDetails.Lease_StartDate).AddMonths(1);
                _allocationDetails.InstallmentDate = InstallmentDate;
                propertyAllocation = _allocationDetails;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return propertyAllocation;
        }
        public List<AllocationPenaltyVM> GetPenaltyDataByAllocationIDAutofunction(int AllocationID)
        {
            try
            {
                return mapper.Map<List<AllocationPenaltyVM>>(_fMSUnitOfWork.AllocationPenaltyRepository.GetAll().Where(i => i.AllocationID == AllocationID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<PaymentScheduleVM> GetPropertyPaymentScheduleByAllocationIdResultAutofunction(int paymentId)
        {
            var paymentSchedules = new List<PaymentScheduleVM>();
            try
            {
                paymentSchedules = (from paymentschedule in _fMSUnitOfWork.PaymentScheduleRepository.GetAll()
                                    join paymentScheduleChallan in _fMSUnitOfWork.PaymentSchedule_ChallanRepository.GetAll() on paymentschedule.Schedule_UID equals paymentScheduleChallan.Schedule_UID into psc
                                    from ps in psc.DefaultIfEmpty()
                                    where paymentschedule.PropPayUID == paymentId
                                    select new PaymentScheduleVM
                                    {
                                        Schedule_UID = paymentschedule.Schedule_UID,
                                        PropPayUID = paymentschedule.PropPayUID,
                                        PaymentDueDate = paymentschedule.PaymentDueDate,
                                        Description = paymentschedule.Description,
                                        AmountDue = paymentschedule.AmountDue,
                                        Status = paymentschedule.Status,
                                        ChallanID = ps != null ? ps.ChallanID : 0,
                                        Challan = ps != null ? ps.Challan : 0,
                                        AmountPaid = ps != null ? ps.AmountPaid : 0,
                                        PaymentDate = ps != null ? ps.PaymentDate : null,
                                        Balance = paymentschedule.Balance,
                                        LastPaymentMade = ps.LastPaymentMade != null ? ps.LastPaymentMade : false,
                                        FeesAndPenalty = paymentschedule.FeesAndPenalty,
                                        BalanceRemaining = paymentschedule.BalanceRemaining,
                                        PenalInterest = paymentschedule.PenalInterest,
                                        HistoricalData = paymentschedule.HistoricalData,
                                        PaymentState = paymentschedule.PaymentState,
                                        AdjustFromAdvance = ps != null ? ps.fromAdvance : false,
                                        RentAmount = ps != null ? ps.RentAmount : 0,
                                        TDSAmount = ps != null ? ps.TDSAmount : 0
                                    }).ToList();
            }
            catch (Exception ex)
            {
                throw ex;

            }
            return paymentSchedules;
        }
        public List<PaymentScheduleVM> CalculateAmountAutofunction(List<PaymentScheduleVM> PaymentSchedulelstlst, int allocationId)
        {
            dynamic maxRentDate = null;
            dynamic indexWhenBalance0 = null;
            var getData = _fMSUnitOfWork.AllocationPropertyRentRepository.GetAll().Where(z => z.AllocationID == allocationId).ToList();
            foreach (var x in getData)
            {
                if (x.EndDate > maxRentDate)
                    maxRentDate = x.EndDate;
            }

            var lstPaymentSchedule = PaymentSchedulelstlst;

            var penaltyData = GetPenaltyDataByAllocationIDAutofunction(allocationId);


            decimal TotalBalanceRemaining = 0;
            decimal TotalFees = 0;
            decimal PenalFees = 0;
            decimal TotalPenalInterest = 0;
            decimal FeeAmountAtTheEnd = 0;
            decimal totalPenalty = 0;
            var i = 0;
            decimal feesAndPenaltyDemand = 0; decimal PenalInterestDemand = 0; // new
            int index = 0;
            foreach (var lst in lstPaymentSchedule)
            {
                if (lst.PaymentDueDate > maxRentDate) { }
                else
                {
                    lst.AmountPaid = lst.RentAmount + lst.TDSAmount;
                    if (index == 0)
                    {
                    }
                    else if (lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID)
                        lst.Balance = (lst.AmountDue + lstPaymentSchedule[index - 1].Balance + lstPaymentSchedule[index - 1].PenalInterest - lst.AmountPaid);
                    else
                        lst.Balance = lstPaymentSchedule[index - 1].Balance + lstPaymentSchedule[index - 1].PenalInterest - lst.AmountPaid;
                    decimal feesAndPenalty = 0;
                    decimal penalInterest = 0;

                    if (lst.Balance > 0 || (lst.PaymentDate > lst.PaymentDueDate && lst.Balance > 0) || lst.PaymentState == 0 || lst.PaymentState == null)
                    {
                        foreach (var plist in penaltyData)
                        {
                            if (plist.StartDate <= lst.PaymentDueDate && lst.PaymentDueDate <= plist.EndDate)
                            {
                                var FromDate = DateTime.Now;
                                var ToDate = DateTime.Now;
                                if (lst.PaymentDate != null)
                                {
                                    if (lst.PaymentDate > lst.PaymentDueDate)
                                    {
                                        ToDate = (DateTime)lst.PaymentDate;
                                    }
                                    else
                                    {
                                        ToDate = (DateTime)lst.PaymentDueDate;
                                    }
                                }
                                else
                                {
                                    ToDate = (DateTime)lst.PaymentDueDate;
                                }
                                if (index == 0)
                                {
                                    FromDate = (DateTime)lst.PaymentDueDate;
                                }
                                else
                                {
                                    if (lstPaymentSchedule[index - 1].PaymentDate != null)
                                        FromDate = (DateTime)lstPaymentSchedule[index - 1].PaymentDate;
                                    else
                                        FromDate = (DateTime)lstPaymentSchedule[index - 1].PaymentDueDate;
                                }

                                //  var dateDiff = ToDate - FromDate;
                                TimeSpan dateDiff = ToDate - FromDate;


                                // var days = Math.Ceiling(dateDiff / 1000 / 60 / 60 / 24);
                                var days = Math.Abs(dateDiff.Days);


                                var month = 0;
                                var year = 0;
                                if (index == 0)
                                {
                                    month = lst.PaymentDueDate.Month;
                                    year = lst.PaymentDueDate.Year;
                                }
                                else
                                {
                                    month = lstPaymentSchedule[index - 1].PaymentDueDate.Month - 1;
                                    year = lstPaymentSchedule[index - 1].PaymentDueDate.Year;
                                }
                                //var noOfDays = new Date(year, month + 1, 0).getDate();
                                //var noOfDays = new DateTime(year, month + 1, 0);
                                decimal noOfDays = System.DateTime.DaysInMonth(year, month + 1);
                                decimal fixedOrAreaPenalty = days / noOfDays;// days / noOfDays;

                                if (feesAndPenalty > 1) { feesAndPenalty = 1; }

                                var yearsPenalty = (decimal)days / 365;

                                if (plist.PenaltyType == 44)
                                    feesAndPenalty = (decimal)plist.PenaltyValue * (decimal)fixedOrAreaPenalty;
                                else if (plist.PenaltyType == 45)
                                    feesAndPenalty = (decimal)plist.TotalArea * (decimal)plist.PenaltyValue * (decimal)fixedOrAreaPenalty;
                                else if (plist.PenaltyType == 46)
                                {
                                    //var valueBalance = 0;
                                    if (index == 0)
                                    {
                                        lst.Balance = 0;
                                    }
                                    else
                                        lstPaymentSchedule[index - 1].Balance = lstPaymentSchedule[index - 1].Balance;
                                    feesAndPenalty = (int)((lstPaymentSchedule[index - 1].Balance * plist.PenaltyValue) / 100) * yearsPenalty;
                                }
                                //  return ;
                            }
                        }
                        if (lst.AdjustFromAdvance == false || lst.AdjustFromAdvance == null)
                        {
                            //feesAndPenalty = feesAndPenalty;
                            if (feesAndPenalty < 0)
                                feesAndPenalty = 0;
                            lst.FeesAndPenalty = (decimal)feesAndPenalty;
                            TotalFees += (decimal)feesAndPenalty;
                            PenalFees += (decimal)feesAndPenalty;

                        }
                    }

                    TotalBalanceRemaining = (decimal)lst.Balance;
                    //}
                    if (lst.Balance >= 0 || lst.AdjustFromAdvance == true)
                    {
                        if (index != 0)
                        {
                            if (lst.PaymentState == 0 || lst.PaymentState == null ||
                                (feesAndPenalty != 0 && lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID) || (lst.Balance > 0 && lst.Schedule_UID != lstPaymentSchedule[index - 1].Schedule_UID))
                            {   // || (val.PaymentState() == 1 && ((val.AmountDue() - val.AmountPaid()) > 0 && val.AmountPaid() != 0))
                                if (lst.AmountDue != 49180)
                                {
                                    ++i;
                                }
                            }
                        }
                        else if (index == 0)
                        {
                            ++i;
                        }
                    }
                    if (i == 6)
                    {
                        penalInterest = PenalFees;
                        lst.PenalInterest = penalInterest;
                        i = 0;
                        PenalFees = 0;
                    }
                    TotalPenalInterest += penalInterest;
                    PenalInterestDemand = penalInterest;
                    FeeAmountAtTheEnd += (decimal)(Math.Round((decimal)lst.FeesAndPenalty, 2));
                    if (lst.PenalInterest != 0)
                    {
                        FeeAmountAtTheEnd = 0;
                    }

                    if (lst.PenalInterest == 0)
                    {
                        feesAndPenaltyDemand += FeeAmountAtTheEnd;
                    }
                }
                if (lst.Balance <= 0)
                    indexWhenBalance0 = index;

                index = index + 1;
                totalPenalty += (decimal)lst.FeesAndPenalty;
                if (lst.PenalInterest > 0)
                { totalPenalty = 0; }

            }

            //lstPaymentSchedule[lstPaymentSchedule.Count - 1].FeesAndPenalty = totalPenalty;

            return lstPaymentSchedule;
        }
        public List<PaymentScheduleVM> GetPropertyPaymentScheduleByAllocationIdAutofunction(int paymentId)
        {
            var PaymentSchedulelst = new List<PaymentScheduleVM>();
            var allProperty = GetPropertyPaymentScheduleByAllocationIdResultAutofunction(paymentId);

            var RecentPaymentToScheduleUID = allProperty.Where(x => x.LastPaymentMade == true).Select(x => x.Schedule_UID).FirstOrDefault();
            int? schedule_UID = 0;
            decimal? balance_Amt = 0;
            decimal? feesAndPenalty = 0;
            decimal? TotalFeesAndPenalty = 0;
            decimal? penaltyUsedForBalance = 0;
            decimal? penal_Interest = 0;
            bool goInside = true;   //specially made to traverse the below if condition just once
            int i = 0;

            for (int j = 0; j < allProperty.Count(); j++)
            {
                if (allProperty[j].HistoricalData == false && goInside == true)
                {
                    balance_Amt = 0;
                    penal_Interest = 0;
                    TotalFeesAndPenalty = 0;
                    penaltyUsedForBalance = 0;
                    goInside = false;

                }
                PaymentScheduleVM propertySchedule = new PaymentScheduleVM();
                if (schedule_UID == allProperty[j].Schedule_UID)
                {
                    PaymentSchedulelst[i - 1].IsDisplay = 0;
                    propertySchedule.IsDisplay = 1;
                    schedule_UID = allProperty[j].Schedule_UID;
                }
                else
                {
                    propertySchedule.IsDisplay = 1;
                    schedule_UID = allProperty[j].Schedule_UID;
                }
                if (allProperty[j].AmountPaid == null)
                    allProperty[j].AmountPaid = 0;
                if (allProperty[j].PenalInterest == null)
                    allProperty[j].PenalInterest = 0;
                if (allProperty[j].FeesAndPenalty == null)
                    allProperty[j].FeesAndPenalty = 0;
                balance_Amt = balance_Amt + allProperty[j].AmountPaid;
                penal_Interest = penal_Interest + allProperty[j].PenalInterest;
                propertySchedule.Schedule_UID = allProperty[j].Schedule_UID;
                propertySchedule.PropPayUID = allProperty[j].PropPayUID;
                propertySchedule.PaymentDueDate = allProperty[j].PaymentDueDate;
                propertySchedule.PenalInterest = allProperty[j].PenalInterest;

                propertySchedule.Description = allProperty[j].Description;

                if (allProperty[j].AmountPaid != 0)
                {
                    if (j > 0 && allProperty[j].Schedule_UID == allProperty[j - 1].Schedule_UID)
                    {
                        propertySchedule.AmountDue = allProperty[j - 1].AmountDue + allProperty[j - 1].FeesAndPenalty + allProperty[j - 1].PenalInterest - allProperty[j - 1].AmountPaid;
                    }
                    else
                    {
                        propertySchedule.AmountDue = allProperty[j].AmountDue;
                    }
                }
                else
                    propertySchedule.AmountDue = allProperty[j].AmountDue;

                if (propertySchedule.AmountDue < 0)
                    propertySchedule.AmountDue = 0;

                //ChallanID = ps.ChallanID,
                if (allProperty[j].RentAmount == null)
                    allProperty[j].RentAmount = 0;
                if (allProperty[j].TDSAmount == null)
                    allProperty[j].TDSAmount = 0;
                propertySchedule.RentAmount = allProperty[j].RentAmount;
                propertySchedule.TDSAmount = allProperty[j].TDSAmount;
                propertySchedule.AmountPaid = allProperty[j].AmountPaid;

                if (j == 0)
                    propertySchedule.FeesAndPenalty = feesAndPenalty;
                else if (j > 0 && allProperty[j].Schedule_UID != allProperty[j - 1].Schedule_UID)
                    if (allProperty[j].FeesAndPenalty > 0 && feesAndPenalty != 0)
                        propertySchedule.FeesAndPenalty = feesAndPenalty;
                    else
                        propertySchedule.FeesAndPenalty = allProperty[j].FeesAndPenalty;
                else
                    propertySchedule.FeesAndPenalty = 0;

                if (allProperty[j].Status != 2)
                    TotalFeesAndPenalty += propertySchedule.FeesAndPenalty;

                penaltyUsedForBalance += propertySchedule.FeesAndPenalty;

                if (allProperty[j].Schedule_UID < RecentPaymentToScheduleUID && propertySchedule.IsDisplay == 1 && allProperty[j].Status != 2 && allProperty[j].HistoricalData == false)
                {
                    propertySchedule.Balance = 0;
                    propertySchedule.Status = 2;
                }
                else
                {
                    propertySchedule.Status = allProperty[j].Status;
                    if (allProperty[j].Status == 2 && allProperty[j].AmountPaid == 0 && j != 0)
                        propertySchedule.Balance = 0;
                    else
                    {
                        if (j == 0)
                            propertySchedule.Balance = (allProperty[j].Balance + propertySchedule.FeesAndPenalty + penal_Interest) - balance_Amt;
                        else if (j > 0 && (allProperty[j].Schedule_UID == allProperty[j - 1].Schedule_UID))
                            propertySchedule.Balance = PaymentSchedulelst[j - 1].Balance - propertySchedule.AmountPaid;
                        else
                            propertySchedule.Balance = (allProperty[j].Balance + penaltyUsedForBalance + penal_Interest) - balance_Amt;
                    }
                }

                propertySchedule.Challan = allProperty[j].Challan;
                propertySchedule.ChallanID = allProperty[j].ChallanID;
                propertySchedule.PaymentDate = allProperty[j].PaymentDate;
                propertySchedule.PaymentState = allProperty[j].PaymentState;
                propertySchedule.AdjustFromAdvance = allProperty[j].AdjustFromAdvance;
                propertySchedule.HistoricalData = allProperty[j].HistoricalData;
                propertySchedule.UID = i + 1;
                if (propertySchedule.Balance == 0)
                {
                    propertySchedule.Status = 2;
                }
                i = i + 1;
                PaymentSchedulelst.Add(propertySchedule);
                feesAndPenalty = 0;
            }

            return PaymentSchedulelst;
        }
        public List<PaymentScheduleVM> GetAllottedPropertyDetailsAutofunction(int allocationId, int PropPayUID)
        {
            var paymentScheduleVM = new List<PaymentScheduleVM>();
            var _allocationDetails = GetPropertyAllocationByAllocationIdAutofunction(allocationId);
            if (_allocationDetails != null)
            {
                int status = (int)_allocationDetails.Status;
                if (status == FMSConstant.ALLOTMENT_ALLOTTED_ID)
                {
                    paymentScheduleVM = GetPropertyPaymentScheduleByAllocationIdAutofunction(PropPayUID).Where(x => x.HistoricalData == true).ToList();
                    paymentScheduleVM = CalculateAmountAutofunction(paymentScheduleVM, allocationId);

                }
            }
            return paymentScheduleVM;
        }
        public void Autofunction()
        {
            List<ReceiptDetailAddModelVM> listreceiptDetailAddModel = new List<ReceiptDetailAddModelVM>();

            List<ReceiptIncomeDetailAddModelVM> headDetailsVM = new List<ReceiptIncomeDetailAddModelVM>();

            var propertyPayments = _fMSUnitOfWork.PropPaymentRepository.GetAll();
            var schedules = _fMSUnitOfWork.PaymentScheduleRepository.GetAll();

            var result = (from schedule in schedules
                          join propertypayment in propertyPayments on schedule.PropPayUID equals propertypayment.PropPayUID
                          select propertypayment.AllocationUID).Distinct();

            foreach (var allocationID in result)
            {
                var receiptDetailAddModel = new ReceiptDetailAddModelVM();
                var dataAllottee = _fMSUnitOfWork.PropertyAllocationRepository.GetAll(x => x.Allocation_UID == allocationID).FirstOrDefault();
                if (dataAllottee != null)
                {
                    var propPayment = _fMSUnitOfWork.PropPaymentRepository.GetAll(x => x.AllocationUID == allocationID).FirstOrDefault();

                    if (propPayment != null)
                    {
                        var allocationPropertyRent = _fMSUnitOfWork.AllocationPropertyRentRepository.GetAll(x => x.AllocationID == allocationID).FirstOrDefault();

                        if (allocationPropertyRent != null)
                        {
                            var propertyMaster = _fMSUnitOfWork.PropertyMasterRepository.GetAll(x => x.PropertyID == allocationPropertyRent.PropertyID).FirstOrDefault();
                            var propertydetails = _fMSUnitOfWork.PropertyDetailRepository.GetAll(x => x.PropertyID == propertyMaster.PropertyID).FirstOrDefault();

                            var head = new ReceiptIncomeDetailAddModelVM();

                            if (propPayment != null)
                            {
                                var schedule = GetAllottedPropertyDetailsAutofunction(allocationID, propPayment.PropPayUID);
                                //var finalResult = schedule.OrderByDescending(t => t.PaymentDueDate).First();
                                if (schedule != null)
                                {
                                    foreach (var sch in schedule)
                                    {
                                        receiptDetailAddModel.RegistrationId = Convert.ToString(allocationID, cultures);

                                        if (propertyMaster.DepartmentID.ToString() == "10")
                                        {
                                            receiptDetailAddModel.DepartmentId = "90";
                                        }
                                        else
                                        {
                                            receiptDetailAddModel.DepartmentId = propertyMaster.DepartmentID.ToString();
                                        }
                                        receiptDetailAddModel.Sector = propertydetails.SectorID.ToString();
                                        receiptDetailAddModel.Block = propertydetails.BlockID.ToString();
                                        receiptDetailAddModel.PlotNo = propertyMaster.PlotNo;
                                        receiptDetailAddModel.PartyId = Convert.ToString(dataAllottee.CustomerUID, cultures); //dataAllottee.CustomerUID.ToString();
                                        receiptDetailAddModel.SourceTypeId = "2";
                                        receiptDetailAddModel.HeadDetailVMs = ReturnHeadService(sch);
                                        listreceiptDetailAddModel.Add(receiptDetailAddModel);
                                    }

                                }
                            }
                        }
                    }
                }

            }
            //return listreceiptDetailAddModel;
            AddReceiptAutofunction(listreceiptDetailAddModel, 0);
        }
        public List<ReceiptIncomeDetailAddModelVM> ReturnHeadService(PaymentScheduleVM lst)
        {
            var finalResult = lst;

            var headlist = new List<ReceiptIncomeDetailAddModelVM>();

            if (lst.AmountDue > 0)
            {
                var head = new ReceiptIncomeDetailAddModelVM
                {
                    DepositHeadId = Constants.RentAccountCategory,// 1;
                    PrimaryHeadId = Constants.RentAccountHead, //1715;
                    SubDepositHeadId = Constants.RentPrimaryAccount, //1733;
                    CGSTPayableAmount = Math.Round((decimal)lst.AmountDue, 2), //deit
                    SGSTPayableAmount = 0  //credit
                };
                headlist.Add(head);

                var head1 = new ReceiptIncomeDetailAddModelVM
                {
                    DepositHeadId = Constants.AccuredRentAccountCategory, //4;
                    PrimaryHeadId = Constants.AccuredRentAccountHead, //3715;
                    SubDepositHeadId = Constants.AccuredRentPrimaryAccount, //3717;
                    CGSTPayableAmount = 0,
                    SGSTPayableAmount = Math.Round((decimal)lst.AmountDue, 2) //credit
                };
                headlist.Add(head1);


            }



            if (lst.PenalInterest > 0)
            {

                if (lst.PenalInterest > 0)
                {
                    var head = new ReceiptIncomeDetailAddModelVM
                    {
                        DepositHeadId = Constants.PIAccountCategory, //1;
                        PrimaryHeadId = Constants.PIAccountHead, //1715;
                        SubDepositHeadId = Constants.PIPrimaryAccount, //4122;
                        CGSTPayableAmount = Math.Round((decimal)lst.PenalInterest, 2), //deit
                        SGSTPayableAmount = 0  //credit
                    };
                    headlist.Add(head);


                    var head1 = new ReceiptIncomeDetailAddModelVM
                    {
                        DepositHeadId = Constants.AccuredPIAccountCategory, //4;
                        PrimaryHeadId = Constants.AccuredPIAccountHead, //3891;
                        SubDepositHeadId = Constants.AccuredPIPrimaryAccount, //4120;
                        CGSTPayableAmount = 0, //deit
                        SGSTPayableAmount = Math.Round((decimal)lst.PenalInterest, 2) //credit
                    };
                    headlist.Add(head1);
                }

            }
            else
            {
                if (lst.FeesAndPenalty > 0)
                {
                    var head = new ReceiptIncomeDetailAddModelVM
                    {
                        DepositHeadId = Constants.RentAccountCategory, //1;
                        PrimaryHeadId = Constants.RentAccountHead, //1715;
                        SubDepositHeadId = Constants.PaneltyPrimaryAccount, //4122;
                        CGSTPayableAmount = Math.Round((decimal)lst.FeesAndPenalty, 2), //deit
                        SGSTPayableAmount = 0  //credit
                    };
                    headlist.Add(head);


                    var head1 = new ReceiptIncomeDetailAddModelVM
                    {
                        DepositHeadId = Constants.AccuredPaneltyAccountCategory, //4;
                        PrimaryHeadId = Constants.AccuredPaneltyAccountHead, //3891;
                        SubDepositHeadId = Constants.AccuredPaneltyPrimaryAccount, //4120;
                        CGSTPayableAmount = 0,
                        SGSTPayableAmount = Math.Round((decimal)lst.FeesAndPenalty, 2) //credit
                    };
                    headlist.Add(head1);
                }

            }

            return headlist;
        }

        public void AddReceiptAutofunction(List<ReceiptDetailAddModelVM> addReceipt, int userId)
        {
            int CurrentNumbers = 0; int currentrow = 0;
            int totalcount = addReceipt.Count;
            foreach (var receipt in addReceipt)
            {
                currentrow += 1;
                #region Get Voucher Number By Module
                //var documentNumberingScheme = _fmsSetupService.GetDocumentNumberByModuleNameAutofunction(DocumentModules.ReceiptDueCode, ref CurrentNumbers);
                //if (documentNumberingScheme != null && !string.IsNullOrEmpty(documentNumberingScheme.DocumentNumber))
                //{
                //    receipt.VoucherNo = documentNumberingScheme.DocumentNumber;
                //    documentNumberingScheme.DocCurrNo++;
                //    var _documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingScheme);

                //    if (currentrow == totalcount)
                //        _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(_documentNumberingScheme, userId);
                //}

                var _DocumentInfo = _fmsSetupService.GetDocumentCodeByModuleName(ERPDocument.RECEIPT_INCOME);
                if (_DocumentInfo != null && !string.IsNullOrEmpty(_DocumentInfo.DocumentNo))
                {
                    receipt.VoucherNo = _DocumentInfo.DocumentNo;
                }
                #endregion


                var primaryReceipt = mapper.Map<ReceiptDue>(receipt);
                this._currentFYId = _commonService.GetCurrentFYId();
                primaryReceipt.CanEditReceipt = true;
                primaryReceipt.FYCode = _currentFYId;
                primaryReceipt.ReceiptDueDetails = mapper.Map<List<ReceiptDueDetail>>(receipt.HeadDetailVMs);
                LedgerCodeVM LedgerCodeVM = new LedgerCodeVM
                {
                    BankBalance = receipt.BankLedgerId
                };
                LedgerCodeVM.CGSTPayable = Convert.ToInt32(_CGST, cultures);
                LedgerCodeVM.SGSTPayable = Convert.ToInt32(_SGST, cultures);
                LedgerCodeVM.IGSTPayable = Convert.ToInt32(_IGST, cultures);

                _fMSUnitOfWork.ReceiptRepository.AddReceiptDue(primaryReceipt, userId, LedgerCodeVM, null);
            }
            _fMSUnitOfWork.Save();


        }

        #endregion

        public DataSourceResult SearchChallanHistoryAsDataSource(DataSourceRequest request, ChallanViewModel model)
        {
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
            model.FinancialYear = string.IsNullOrEmpty(model.FinancialYear) ? _FY.FYYearCode : model.FinancialYear;

            var data = (from challan in _fMSUnitOfWork._context.Set<ChallanMaster>()
                        join bank in _fMSUnitOfWork._context.Set<BankMaster>() on challan.Bank_Id equals bank.bankId
                        join branch in _fMSUnitOfWork._context.Set<BranchMaster>() on challan.Branch_Id equals branch.branchId
                        join dept in _fMSUnitOfWork._context.Set<DepartmentMaster>() on challan.Department_Id equals dept.DepartmentId
                        from receipt in _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).DefaultIfEmpty()
                        from demand in _fMSUnitOfWork._context.Set<Bank_DemandDraft>().Where(c=>c.ChallanId==challan.Id && c.Is_Active==true).OrderByDescending(o=>o.Id).DefaultIfEmpty()
                        let dvzn = _fMSUnitOfWork._context.Set<DivisionMaster>().Where(d=>d.DivisionId==challan.CategoryTypeId).FirstOrDefault()
                        let rincom = _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).FirstOrDefault()
                        where (model.Challan_Id == null || challan.Challan_Id == model.Challan_Id)
                           && (model.Bank_Id == null || challan.Bank_Id == model.Bank_Id)
                           && (model.Branch_Id == null || challan.Branch_Id == model.Branch_Id)
                           && (model.Department_Id == null || challan.Department_Id == model.Department_Id)
                           && (model.StartDate == null || DbFunctions.TruncateTime(challan.Created_Date) >= DbFunctions.TruncateTime(model.StartDate))
                           && (model.EndDate == null || DbFunctions.TruncateTime(challan.Created_Date) <= DbFunctions.TruncateTime(model.EndDate))
                           //&& (_FYstartDate == null || DbFunctions.TruncateTime(challan.Created_Date) >= DbFunctions.TruncateTime(_FYstartDate))
                           //&& (_FYendDate == null || DbFunctions.TruncateTime(challan.Created_Date) <= DbFunctions.TruncateTime(_FYendDate))
                           && (model.FinancialYear == null || challan.FinancialYear.Trim() == model.FinancialYear.Trim())
                           && DepartmentList.Contains(challan.Department_Id.Value)
                        select new ChallanViewModel
                        {
                            Id = challan.Id,
                            Challan_Id = challan.Challan_Id,
                            Rid = challan.Rid,
                            Department_Id = challan.Department_Id,
                            DepartmentName = dvzn != null ? dvzn.DivisionName : dept.DepartmentName,
                            Allottee = challan.Allottee,
                            Bank_Id = challan.Bank_Id,
                            BankName = bank.bankName,
                            Branch_Id = challan.Branch_Id,
                            BranchName = branch.branchName,
                            Account_Number = challan.Account_Number,
                            IFSCCode = challan.IFSCCode,
                            GST_No = challan.GST_No,
                            Content = challan.Content,
                            ChallanTypeId = challan.ChallanTypeId,
                            Is_Verified = challan.Is_Verified,
                            Is_Active = challan.Is_Active,
                            Created_Date = challan.Created_Date,
                            VoucherNo = receipt.VoucherNo!=null? receipt.VoucherNo:string.Empty,
                            ReceiptId = receipt.ReceiptIncomeId,
                            //ReceiptStatus = receiptQuery.ReceiptIncomeId > 0 ? "Paid" : (demandQuery.Id > 0 ? "DD Deposited on "+ demandQuery.Depositedate: "Not Paid"),
                            ReceiptStatus = receipt != null ? "Paid" : "Not Paid",
                            Is_Edited = challan.IsEditChallan,
                            FinancialYear = challan.FinancialYear
                        });
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptIncomeListAsDataSource(DataSourceRequest request, ReceiptIncomeViewModel model)
        {
            var _fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearId = model.FinancialYearId ?? _fy.Id;

            var data = (from _receipt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                        let _config =_fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c=>c.ConfigId== _receipt.PaymentReceiveTypeId && c.ConfigType.ToUpper()== "PAYMENT_MODE")
                        let _chalan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c => c.Challan_Id == _receipt.ChallanNo)
                        let _branch = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(c => c.Bank_BranchCode == _receipt.BankCode)
                        where _receipt.ReceiptIncomeId > 0 && _receipt.FYCode == model.FinancialYearId
                         && (model.VoucherNo == null || _receipt.VoucherNo == model.VoucherNo)
                         && (model.DepartmentId == null || _receipt.DepartmentId == model.DepartmentId)
                         && (model.BankId == null || _receipt.BankId == model.BankId)
                         && (model.BankCode == null || _receipt.BankCode == model.BankCode)
                         && (model.ChallanId == null || _receipt.ChallanNo == model.ChallanId)
                         && (model.PaymentReceiveTypeId == null || _receipt.PaymentReceiveTypeId == model.PaymentReceiveTypeId)
                         && (model.VoucherDate == null || DbFunctions.TruncateTime(_receipt.VoucherDate) == DbFunctions.TruncateTime(model.VoucherDate))
                         && (model.DepositeDate == null || DbFunctions.TruncateTime(_receipt.DepositeDate) == DbFunctions.TruncateTime(model.DepositeDate))
                        select new ReceiptIncomeViewModel
                        {
                            Id = _receipt.ReceiptIncomeId,
                            ReceiptIncomeId = _receipt.ReceiptIncomeId,
                            TransactionId = _receipt.SourceReferenceNo,
                            VoucherNo = _receipt.VoucherNo,
                            VoucherDate = _receipt.VoucherDate,
                            DepositeDate = _receipt.DepositeDate,
                            ClearanceDate = _receipt.ClearanceDate,
                            DepartmentId = _receipt.DepartmentId,
                            Department = _receipt.DepartmentName,
                            ChallanId = _receipt.ChallanNo,
                            ChallanAmount = _receipt.ChallanAmount,
                            BankId = _receipt.BankId,
                            BankCode = _receipt.BankCode,
                            BankName = _receipt.BankName,
                            BranchAddress = _branch.branchName,
                            BranchId = _branch.branchId,
                            BankAccountNo = _branch.accountNumber,
                            Depositor = _receipt.DepositorName,
                            Applicant = _receipt.ApplicantName,
                            ApplicantAddress = _receipt.ApplicantAddress,
                            IsReceiptEditable = _receipt.CanEditReceipt,
                            Description = _receipt.Description,
                            PaymentReceiveTypeId = _receipt.PaymentReceiveTypeId,
                            PaymentReceiveType = _config.ConfigValue,
                            SourceReferenceNo = _receipt.SourceReferenceNo,
                            FinancialYearId = _receipt.FYCode,
                            RegistrationId = _receipt.RegId,
                            HtmlContent = _chalan.Content,
                            PaymentMode = _chalan.PaymentMode.ToUpper(),
                            PropertyNo = (string.IsNullOrEmpty(_receipt.SectorName) ? "NA" : _receipt.SectorName) + "/" + (string.IsNullOrEmpty(_receipt.BlockName) ? "NA" : _receipt.BlockName) + "/" + (string.IsNullOrEmpty(_receipt.PlotName) ? "NA" : _receipt.PlotName)
                        });
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptIncomeDetailByReceiptIdAsDataSource(DataSourceRequest request, ReceiptIncomeViewModel model)
        {
            var data = (from _receipt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>()
                        join _ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on _receipt.SubDepositHeadId equals _ledger.LedgerId
                        join _rsh in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on _receipt.ReceiptSubheadId equals _rsh.ReceiptSubHeadId
                        where _receipt.ReceiptIncomeId == model.ReceiptIncomeId //&& _receipt.IsActive == true
                        select new ReceiptIncomeDetailVM
                        {
                            Id = _receipt.Id,
                            ReceiptIncomeId = _receipt.ReceiptIncomeId,
                            AccountHeadId = _receipt.DepositHeadId,
                            PrimaryAccountId = _receipt.SubDepositHeadId,
                            PrimaryAccount = _ledger.LedgerName,
                            LedgerName = _ledger.LedgerName,
                            LedgerId = _receipt.LedgerId,
                            TaxableAmount = _receipt.TaxableAmount,
                            CGSTAmount = _receipt.CGSTPayableAmount,
                            SGSTAmount = _receipt.SGSTPayableAmount,
                            IGSTAmount = _receipt.IGSTPayableAmount,
                            ReceiptTypeId = _receipt.ReceiptHeadId,
                            ReceiptHeadId = _receipt.ReceiptSubheadId,
                            ReceiptHead = _rsh.ReceiptSubHead,
                            Description = _receipt.Description,
                            IsActive = _receipt.IsActive
                        });
            return data?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChallanNoDropDownAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model)
        {
            var data = (from c in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                        join b in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on c.Branch_Id equals b.branchId
                        select new ReceiptChallanViewModel
                        {
                            Id = c.Id,
                            ChallanId = c.Challan_Id,
                            ChallanNo = c.Id,
                            TotalAmount = c.TotalAmount,
                            BankCode = b.Bank_BranchCode
                        });
            //request.Filters.RemoveAt(0);
            return data?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPaidChallanReceiptHeadAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model)
        {
            var data = (from c in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                        from h in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>().Where(r=>r.ReceiptId==c.Head_Id).DefaultIfEmpty()
                        from s in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>().Where(s=>s.ReceiptSubHeadId==c.Subhead_Id).DefaultIfEmpty()
                        where c.Challan_Master_Id == model.ChallanNo
                        select new ReceiptChallanTransactionVM
                        {
                            Id = c.Id,
                            RegistrationId = c.Rid,
                            ChallanId = c.Challan_Master_Id,
                            Amount = c.Amount,
                            HeadAmount = c.Amount,
                            ReceiptHeadId = c.Head_Id,
                            ReceiptHead = h.ReceiptHead,
                            ReceiptSubHeadId = c.Subhead_Id,
                            ReceiptSubHead = s.ReceiptSubHead,
                            EmployeeCode = c.EmployeeCode,
                            EmployeeName = c.EmployeeName,
                            ReferenceId = c.ReferenceId,
                            Remarks = c.Remarks,
                            IsActive = c.Is_Active,
                            LedgerId = s.LedgerId,
                            ActionTypeId = 0
                        });
            return data?.ToDataSourceResult(request);
        }

        public ReceiptChallanViewModel GetPaidChallanDetailToEditById(ReceiptChallanViewModel model)
        {
            var data = (from chlan in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                        let ext = _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().FirstOrDefault(x=>x.ChallanId == chlan.Id)
                        where chlan.Challan_Id == model.ChallanId
                        select new ReceiptChallanViewModel
                        {
                            Id = chlan.Id,
                            RegistrationId = chlan.Rid,
                            DepartmentId = chlan.Department_Id,
                            Department = chlan.DepartmentMaster.DepartmentName,
                            ChallanId = chlan.Challan_Id,
                            ChallanTypeId = chlan.ChallanTypeId,
                            TotalAmount = chlan.TotalAmount,
                            Sector = chlan.Sector_Name,
                            SectorId = chlan.Sector_Id,
                            Block = chlan.Block_Name,
                            BlockId = chlan.Block_Id,
                            PlotNo = chlan.Plot_No,
                            Allottee = chlan.Allottee,
                            MobileNo = chlan.Mobile_No,
                            Email = chlan.Email,
                            PAN = chlan.PAN,
                            GSTNo = chlan.GST_No,
                            Address = chlan.Address,
                            BankId = chlan.Bank_Id,
                            BankName = chlan.BankMaster.bankName,
                            BranchId = chlan.Branch_Id,
                            BranchName = chlan.BranchMaster.branchName,
                            AccountNo = chlan.Account_Number,
                            IFSCCode = chlan.IFSCCode,
                            IsActive = chlan.Is_Active,
                            IsVerified = chlan.Is_Verified,
                            ReceivedBank = chlan.ReceivedFrom,
                            ReceivedOrg = chlan.ReceivedFromOrg,
                            ChequeNumber = chlan.ChequeNumber,
                            ChequeDate = chlan.ChequeDate,
                            PaymentMode = chlan.PaymentMode,
                            OldChallanId = chlan.OldChallanId,
                            TransactionId = chlan.TransactionId,
                            CreatedDate = chlan.Created_Date,
                            HtmlContent = chlan.Content,
                            FormNumber = chlan.FormNumber,
                            IsEdited = chlan.IsEditChallan,
                            StartDate = chlan.StartDate,
                            EndDate = chlan.EndDate,
                            DueDate = chlan.DueDate,
                            FinancialYear = chlan.FinancialYear,
                            PropertyTypeId = chlan.PropertyTypeId,
                            DivisionId = ext.DivisionId,
                            VendingZoneId = ext.VendingZoneId,
                            ControlNo = ext.ControlNo,
                            EventId = ext.EventId,
                            SchemeId = ext.SchemeId,
                            JalChallanId = ext.JalChallanId,
                            ConsumerNumber = ext.ControlNo,
                            ConnectionType = ext.Connection,
                            BillPeriod = ext.BillPeriod,
                            PipeSize = ext.PipeSize,
                            PropertyType = ext.PropertyType,
                            PaymentDueDate = ext.PaymentDueDate,
                            Description = ext.Description
                        }).FirstOrDefault();
            if(data != null)
            {
                data.ReceiptTransactionList = (from trans in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                               join rh in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on trans.Head_Id equals rh.ReceiptId
                                               join rsh in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on trans.Subhead_Id equals rsh.ReceiptSubHeadId
                                               let ledgr = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x=>x.LedgerId==rsh.LedgerId)
                                               where trans.Is_Active == true && trans.Challan_Master_Id == data.Id
                                               select new ReceiptChallanTransactionVM
                                               {
                                                   ChallanId = trans.Challan_Master_Id,
                                                   RegistrationId = trans.Rid,
                                                   ReceiptRefId = trans.Head_Id,
                                                   ReceiptHeadId = trans.Head_Id,
                                                   ReceiptSubHeadId = trans.Subhead_Id,
                                                   ReceiptHead = rh.ReceiptHead,
                                                   ReceiptSubHead = rsh.ReceiptSubHead,
                                                   IsActive = trans.Is_Active,
                                                   Amount = trans.Amount,
                                                   HeadAmount = trans.Amount,
                                                   LedgerId = rsh.LedgerId,
                                                   LedgerName = ledgr.LedgerName,
                                                   EmployeeCode = trans.EmployeeCode,
                                                   EmployeeName = trans.EmployeeName,
                                                   ReferenceId = trans.ReferenceId,
                                                   Remarks = trans.Remarks,
                                                   ActionTypeId = 0
                                               }).ToList();

                var receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == data.ChallanId);
                if(receipt != null)
                {
                    data.DepositDate = receipt.DepositeDate;
                    data.ClearanceDate = receipt.ClearanceDate;
                }
            }
            return data;
        }

        public ReceiptChallanViewModel UpdateChallanAndReceiptByChallanNo(ReceiptChallanViewModel model)
        {
            if (model.ActionType == "ClearanceDate")
            {
                var receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId);
                if (receipt != null)
                {
                    receipt.DepositeDate = model.DepositDate;
                    receipt.ClearanceDate = model.ClearanceDate;
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    SaveERPActionInfo("ClearanceDate Changed", receipt.ReceiptIncomeId, receipt.VoucherNo);
                }
            }
            if (model.ActionType == "Bank")
            {
                var _challan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(r => r.Challan_Id == model.ChallanId);
                if (_challan != null)
                {
                    _challan.Bank_Id = model.BankId;
                    _challan.Branch_Id = model.BranchId;
                    _challan.Account_Number = model.AccountNo;
                    _challan.IFSCCode = model.IFSCCode;
                    SaveERPActionInfo("Challan Bank Changed", _challan.Id, _challan.Challan_Id);
                }

                var _receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId);
                if (_receipt != null)
                {
                    _receipt.DepositeDate = model.DepositDate;
                    _receipt.ClearanceDate = model.ClearanceDate;
                    _receipt.BankId = model.BankId;
                    _receipt.BankName = model.BankName;
                    _receipt.BankCode = model.BankCode;
                    SaveERPActionInfo("Receipt Bank Changed", _receipt.ReceiptIncomeId, _receipt.VoucherNo);
                }

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.ReturnType = "SUCCESS";
            }
            if (model.ActionType == "Both")
            {
                var _challan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(r => r.Challan_Id == model.ChallanId);
                if (_challan != null)
                {
                    _challan.Bank_Id = model.BankId;
                    _challan.Branch_Id = model.BranchId;
                    _challan.Account_Number = model.AccountNo;
                    _challan.IFSCCode = model.IFSCCode;
                }

                var _receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId);
                if (_receipt != null)
                {
                    _receipt.DepositeDate = model.DepositDate;
                    _receipt.ClearanceDate = model.ClearanceDate;
                    _receipt.BankId = model.BankId;
                    _receipt.BankName = model.BankName;
                    _receipt.BankCode = model.BankCode;
                    SaveERPActionInfo("Receipt Bank And Clearance/Deposit Date Changed", _receipt.ReceiptIncomeId, _receipt.VoucherNo);
                }

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.ReturnType = "SUCCESS";
            }
            if (model.ActionType == "ReceiptHead")
            {
                model = SaveChallanReceiptHeadDetail(model);
                var _receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId);
                SaveERPActionInfo("Receipts Head in Challan Changed", _receipt.ReceiptIncomeId, _receipt.VoucherNo);
            }

            return model;
        }

        private ReceiptChallanViewModel SaveChallanReceiptHeadDetail(ReceiptChallanViewModel model)
        {
            foreach (var item in model.ReceiptTransactionList)
            {
                var _challaMst = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c => c.Challan_Id == model.ChallanId);
                if(item.ActionTypeId == 1)
                {
                    var _chalan = _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().FirstOrDefault(c => c.Id == item.Id);
                    if(_chalan != null)
                    {
                        _chalan.Is_Active = false;
                        _chalan.Modified_Date = DateTime.Now;
                        _chalan.Modified_By = _LoginUser.UserID;
                    }
                    _challaMst.Modified_By = _LoginUser.UserID;
                    _challaMst.Modified_Date = DateTime.Now;
                    var _receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId);
                    if(_receipt != null)
                    {
                        var _rt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>().FirstOrDefault(r => r.ReceiptIncomeId == _receipt.ReceiptIncomeId && r.ReceiptSubheadId==item.ReceiptSubHeadId);
                        _rt.IsActive = false;
                        _rt.ModifiedOn = DateTime.Now;
                        _rt.ModifiedBy = _LoginUser.UserID;
                    }
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }

                if (item.ActionTypeId == 2)
                {
                    var _challan = new ChallanTran
                    {
                        Rid = model.RegistrationId,
                        Challan_Master_Id = model.ChallanNo,
                        Head_Id = item.ReceiptHeadId,
                        Subhead_Id = item.ReceiptSubHeadId,
                        Amount = item.Amount,
                        Is_Active = true,
                        EmployeeCode = item.EmployeeCode,
                        EmployeeName = item.EmployeeName,
                        ReferenceId = item.ReferenceId,
                        Created_Date = DateTime.Now,
                        Modified_Date = DateTime.Now,
                        Created_By = _LoginUser.UserID,
                        Modified_By = _LoginUser.UserID
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().Add(_challan);

                    var _receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId);
                    if (_receipt != null)
                    {
                        var _ledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == item.LedgerId);
                        var _rt = new ReceiptIncomeDetail
                        {
                            ReceiptIncomeId = _receipt.ReceiptIncomeId,
                            DepositHeadId = _ledger != null ? _ledger.AccountCategoryId : 5,
                            SubDepositHeadId = _ledger != null ? _ledger.LedgerId : item.LedgerId,
                            TaxableAmount = item.Amount,
                            CGSTPayableAmount = 0,
                            SGSTPayableAmount = 0,
                            IGSTPayableAmount = 0,
                            IsActive = true,
                            CreatedOn = DateTime.Now,
                            ReceiptHeadId = item.ReceiptHeadId,
                            ReceiptSubheadId = item.ReceiptSubHeadId,
                            CreatedBy = _LoginUser.UserID,
                            ModifiedBy = _LoginUser.UserID,
                            ModifiedOn = DateTime.Now
                        };
                        _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>().Add(_rt);
                        _receipt.ModifiedOn = DateTime.Now;
                        _receipt.ModifiedBy = _LoginUser.UserID;
                    }
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }

                model.ReturnType = "SUCCESS";
            }
            return model;
        }

        private void SaveERPActionInfo(string desc, int? refId, string refNo)
        {
            var _Info = new ERPActionInformationVM
            {
                ActionType = "ChallanAndReceiptModification",
                ActionName = "UpdateChallanAndReceiptByChallanNo",
                ControllerName = "Receipt",
                Description = desc,
                ReferenceId = refId,
                ReferenceNo = refNo
            };

            var sinfo = _commonService.SaveERPActionInformation(_Info);
        }

        public ReceiptChallanViewModel SaveReceiptChallanDetail(ReceiptChallanViewModel model)
        {
            model = SaveChallanMasterDetail(model);
            if(model.ReturnType == "SUCCESS")
            {
                model = SaveChallanTransDetail(model);
            }
            if (model.ReturnType == "SUCCESS")
            {
                var _SessionProvider = new SessionProvider();
                var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                //var header = GetBankChallanHeaderTemplate(challan);
                var challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? ReceiptChallanExtension.GetChallanChargesTable(model) : ReceiptChallanExtension.GetChallanChargesTableForEmployee(model);
                var applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? ReceiptChallanExtension.GetApplicantTable(model) : string.Empty;
                var footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5) ? ReceiptChallanExtension.GetChallanFooterTemplate(model) : ReceiptChallanExtension.GetChallanFooterTemplateForEmployee(model);

                string content = string.Empty;

                if (model.PaymentMode == "Online")
                {
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    challanTemplate = ReceiptChallanExtension.GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                }
                else
                {
                    //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                    if (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3)
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = ReceiptChallanExtension.GetChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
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
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;border-right: 1px solid black;'> " + challanDetail + "</td></tr></table>";
                        bankCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                        adminCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                    }

                    challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                }

                var exChallan = _fMSUnitOfWork.DbSetRepository<ChallanMaster>().FirstOrDefault(x => x.Id == model.Id);
                exChallan.Content = challanTemplate;
                _fMSUnitOfWork.Save();

                var originalChallan = new OriginalChallan();
                originalChallan.ChallanId = model.ChallanId;
                originalChallan.PrintContent = challanTemplate;
                originalChallan.CreatedDate = DateTime.Now;
                var rawChallan = _fMSUnitOfWork.DbSetRepository<OriginalChallan>().Add(originalChallan);
                _fMSUnitOfWork.Save();

                model.HtmlContent = challanTemplate;
                model.ReturnType = "SUCCESS";
            }

            return model;
        }

        private ReceiptChallanViewModel SaveChallanTransDetail(ReceiptChallanViewModel model)
        {
            var _SessionProvider = new SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
            decimal? total = 0;
            var _ExChallanTrans = _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().Where(c => c.Challan_Master_Id == model.Id).ToList();
            if(_ExChallanTrans == null || _ExChallanTrans.Count == 0)
            {
                List<ChallanTran> challanTrans = new List<ChallanTran>();
                foreach (var data in model.ReceiptTransactionList)
                {
                    ChallanTran trans = new ChallanTran
                    {
                        Rid = model.RegistrationId,
                        Challan_Master_Id = model.Id,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubHeadId,
                        Amount = data.Amount,
                        Is_Active = true,
                        Created_By = _UserInfo != null ? _UserInfo.UserID : 0,
                        Created_Date = DateTime.Now
                    };

                    challanTrans.Add(trans);
                    total = total + data.Amount;
                }

                model.TotalAmount = total;
                //challanMaster.TotalAmount = model.TotalAmount; // add fields
                if (challanTrans.Count > 0)
                {
                    challanTrans.ForEach(x => x.Created_Date = DateTime.Now);
                    _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().AddRange(challanTrans);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
            }
            else
            {
                SaveChallanReceiptHeadDetail(model);
            }
            return model;
        }

        private ReceiptChallanViewModel SaveChallanMasterDetail(ReceiptChallanViewModel model)
        {
            var _SessionProvider = new SessionProvider();
            var _UserInfo = _SessionProvider.SessionCurrentUserDetail;
            
            if (string.IsNullOrEmpty(model.ChallanId))
            {
                ChallanMaster _challan = new ChallanMaster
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
                    //challanMaster.Account_Number = model.Account_Number;  //dynamic account or virtual account no
                    IFSCCode = model.IFSCCode,
                    ChallanTypeId = model.ChallanTypeId,
                    Created_Date = DateTime.Now,
                    Generate_Date = DateTime.Now,
                    Created_By = _UserInfo != null ? _UserInfo.UserID : 0,
                    Is_Active = true,
                    Is_Verified = false,
                    IsEditChallan = true,
                    PAN = model.PAN,
                    GST_No = model.GSTNo,
                    
                    Sector_Name = model.Sector,
                    Block_Name = model.Block,
                    CategoryTypeId = model.CategoryTypeId,
                    ReceivedFromOrg = model.ReceivedOrg,
                    ReceivedFrom = model.ReceivedBank,
                    ChequeDate = model.ChequeDate,
                    ChequeNumber = model.ChequeNumber,
                    FormNumber = model.FormNumber,
                    TotalAmount = model.TotalAmount, //model.ChallanTypeId == 4 && model.DepositedAmount != null ? model.DepositedAmount : null,
                    PaymentMode = model.PaymentMode,
                    BankAccountNumber = model.BankAccountNumber,
                    FinancialYear = model.FinancialYear,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    DueDate = model.DueDate,
                    PropertyTypeId = model.PropertyTypeId
                };

                _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().Add(_challan);

                _fMSUnitOfWork.DbEntityContext.SaveChanges();

                //var challanId = challanMaster.Id;
                model.Id = _challan.Id;
                model.ChallanNo = _challan.Id;
                model.ChallanId = _challan.Challan_Id;
                if (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT)
                {
                    _challan.Account_Number = !string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.ChallanId : model.AccountNo;
                    model.AccountNo = _challan.Account_Number;
                }
                else if (model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT)
                {
                    if (model.BankId == 15)
                    {
                        _challan.Account_Number = !string.IsNullOrEmpty(model.FixedAccountNumber) ? model.FixedAccountNumber + model.ChallanId : (!string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.ChallanId : model.AccountNo);
                    }
                    else
                    {
                        _challan.Account_Number = !string.IsNullOrEmpty(model.FixedAccountNumber) ? model.FixedAccountNumber : (!string.IsNullOrEmpty(model.Prefix) ? model.Prefix + model.ChallanId : model.AccountNo);
                    }
                    model.AccountNo = _challan.Account_Number;
                }
                else
                {
                    _challan.Account_Number = model.AccountNo;
                }
                _challan.TotalAmount = model.ReceiptTransactionList.Sum(x => x.Amount);

                //challan extension
                var _extension = new ChallanExtension
                {
                    ChallanId = model.Id,
                    DivisionId = model.DivisionId,
                    VendingZoneId = model.VendingZoneId,
                    ControlNo = model.ControlNo,
                    EventId = model.EventId,
                    SchemeId = model.SchemeId,
                    JalChallanId = model.JalChallanId,
                    Connection = model.ConnectionType,
                    PipeSize = model.PipeSize,
                    ConsumerNo = model.ConsumerNumber,
                    BillPeriod = model.BillPeriod,
                    PropertyType = model.PropertyType,
                    PaymentDueDate = model.PaymentDueDate,
                    Description = model.Description,
                    UDF10 = model.AmountInWords
                };

                _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Add(_extension);

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.ReturnType = "SUCCESS";
                return model;
            }
            else
            {
                var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c => c.Challan_Id == model.ChallanId);
                if(_ExChallan != null)
                {
                    _ExChallan.Sector_Id = model.SectorId;
                    _ExChallan.Block_Id = model.BlockId;
                    _ExChallan.Plot_No = model.PlotNo;
                    _ExChallan.Allottee = model.Allottee;
                    _ExChallan.Address = model.Address;
                    _ExChallan.Mobile_No = model.MobileNo;
                    _ExChallan.Email = model.Email;
                    _ExChallan.PAN = model.PAN;
                    _ExChallan.GST_No = model.GSTNo;
                    _ExChallan.Bank_Id = model.BankId;
                    _ExChallan.Branch_Id = model.BranchId;
                    _ExChallan.IFSCCode = model.IFSCCode;
                    //challanMaster.Account_Number = model.Account_Number; //dynamic/virtual account no

                    _ExChallan.Modified_Date = DateTime.Now;
                    _ExChallan.Modified_By = _UserInfo != null ? _UserInfo.UserID : 0;
                    
                    _ExChallan.Sector_Name = model.Sector;
                    _ExChallan.Block_Name = model.Block;
                    _ExChallan.CategoryTypeId = model.CategoryTypeId;
                    _ExChallan.ReceivedFromOrg = model.ReceivedOrg;
                    _ExChallan.ReceivedFrom = model.ReceivedBank;
                    _ExChallan.ChequeDate = model.ChequeDate;
                    _ExChallan.ChequeNumber = model.ChequeNumber;
                    _ExChallan.FormNumber = model.FormNumber;
                    _ExChallan.TotalAmount = model.TotalAmount; //model.ChallanTypeId == 4 && model.DepositedAmount != null ? model.DepositedAmount : null;
                    _ExChallan.PaymentMode = model.PaymentMode;
                    _ExChallan.BankAccountNumber = model.BankAccountNumber;
                    _ExChallan.StartDate = model.StartDate;
                    _ExChallan.EndDate = model.EndDate;
                    _ExChallan.DueDate = model.DueDate;
                    _ExChallan.PropertyTypeId = model.PropertyTypeId;
                    _ExChallan.FinancialYear = model.FinancialYear;
                    _ExChallan.IsEditChallan = true;

                    // challan extension
                    var _Extension = _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().FirstOrDefault(x=>x.ChallanId.ToString() == model.ChallanId);
                    if(_Extension != null)
                    {
                        _Extension.ChallanId = model.Id;
                        _Extension.DivisionId = model.DivisionId;
                        _Extension.VendingZoneId = model.VendingZoneId;
                        _Extension.ControlNo = model.ControlNo;
                        _Extension.EventId = model.EventId;
                        _Extension.SchemeId = model.SchemeId;
                        _Extension.JalChallanId = model.JalChallanId;
                        _Extension.Connection = model.ConnectionType;
                        _Extension.PipeSize = model.PipeSize;
                        _Extension.ConsumerNo = model.ConsumerNumber;
                        _Extension.BillPeriod = model.BillPeriod;
                        _Extension.PropertyType = model.PropertyType;
                        _Extension.PaymentDueDate = model.PaymentDueDate;
                        _Extension.Description = model.Description;
                        _Extension.UDF10 = model.AmountInWords;
                    }
                    else
                    {
                        var _extension = new ChallanExtension
                        {
                            ChallanId = model.Id,
                            DivisionId = model.DivisionId,
                            VendingZoneId = model.VendingZoneId,
                            ControlNo = model.ControlNo,
                            EventId = model.EventId,
                            SchemeId = model.SchemeId,
                            JalChallanId = model.JalChallanId,
                            Connection = model.ConnectionType,
                            PipeSize = model.PipeSize,
                            ConsumerNo = model.ConsumerNumber,
                            BillPeriod = model.BillPeriod,
                            PropertyType = model.PropertyType,
                            PaymentDueDate = model.PaymentDueDate,
                            Description = model.Description,
                            UDF10 = model.AmountInWords
                        };
                        _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Add(_extension);
                    }
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
                else
                {
                    model.ReturnType = "FAILED";
                }
                return model;
            }
        }

        public DataSourceResult GetReceiptIncomeReportForCAAsDataSource(DataSourceRequest request, ReceiptMasterViewModel model)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearId = model.FinancialYearId ?? fy.Id;

            //var configMaster = GetDataFMS<Model.DbContextEntities.FMSEntityDataModel.Configuration>();

            var data = (from income in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                        join idetal in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>() on income.ReceiptIncomeId equals idetal.ReceiptIncomeId
                        //join chalan in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>() on income.ChallanNo equals chalan.Challan_Master_Id.ToString()
                        join rh  in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on idetal.ReceiptHeadId equals rh.ReceiptId
                        join rsh in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on idetal.ReceiptSubheadId equals rsh.ReceiptSubHeadId
                        from bnk in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().Where(b=>b.Bank_BranchCode == income.BankCode).DefaultIfEmpty()
                        from config in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().Where(x=>x.ConfigId == income.PaymentReceiveTypeId && x.ConfigType.ToUpper()=="PAYMENT_MODE").DefaultIfEmpty()
                        where income.ReceiptIncomeId > 0
                         && (model.FinancialYearId == null || income.FYCode == model.FinancialYearId)
                         && (model.BankId == null || income.BankId == model.BankId)
                         && (model.BankCode == null || income.BankCode == model.BankCode)
                         && (model.ChallanNo == null || income.ChallanNo == model.ChallanNo)
                         && (model.DepartmentId == null || income.DepartmentId == model.DepartmentId)
                         && (model.PaymentReceiveTypeId == null || income.PaymentReceiveTypeId == model.PaymentReceiveTypeId)
                         && (model.StartDate == null || DbFunctions.TruncateTime(income.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                         && (model.EndDate == null || DbFunctions.TruncateTime(income.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate))
                        select new ReceiptMasterViewModel
                        {
                            Id = income.ReceiptIncomeId,
                            ReceiptIncomeId = income.ReceiptIncomeId,
                            VoucherNo = income.VoucherNo,
                            VoucherDate = income.VoucherDate,
                            ChallanNo = income.ChallanNo,
                            BankId = bnk.bankId,
                            BankCode = income.BankCode,
                            BankName = bnk.BankMaster.bankName,
                            BranchId = bnk.branchId,
                            BranchAddress = bnk.branchName,
                            IFSC = bnk.IFSCcode,
                            AccountNo = bnk.accountNumber,
                            DepositeDate = income.DepositeDate,
                            ClearanceDate = income.ClearanceDate,
                            ChallanAmount = income.ChallanAmount,
                            TaxableAmount = idetal.TaxableAmount,
                            CGSTPayableAmount = idetal.CGSTPayableAmount,
                            SGSTPayableAmount = idetal.SGSTPayableAmount,
                            IGSTPayableAmount = idetal.IGSTPayableAmount,
                            IsEditable = income.CanEditReceipt,
                            Description = income.Description,
                            PaymentReceiveTypeId = income.PaymentReceiveTypeId,
                            PaymentReceivedType = config !=null ? config.ConfigValue : string.Empty,
                            //PaymentReceivedType = income.PaymentReceiveTypeId != null ? config.ConfigText : string.Empty,
                            SourceReferenceNo = income.SourceReferenceNo,
                            DepartmentId = income.DepartmentId,
                            DepartmentName = income.DepartmentName,
                            SectorId = income.SectorId,
                            SectorName = income.SectorName,
                            BlockId = income.BlockId,
                            BlockName = income.BlockName,
                            PlotNoId = income.PlotNoId,
                            PlotName = income.PlotName,
                            RegId = income.RegId,
                            GSTNo = income.GSTNo,
                            ApplicantName = income.ApplicantName,
                            ApplicantAddress = income.ApplicantAddress,
                            DepositorName = income.DepositorName,
                            FinancialYearId = income.FYCode,
                            ReceiptHeadId = rh.ReceiptId,
                            ReceiptHead = rh.ReceiptHead,
                            ReceiptSubheadId = rsh.ReceiptSubHeadId,
                            ReceiptSubHead = rsh.ReceiptSubHead,
                            PropertyNo = (string.IsNullOrEmpty(income.SectorName) ? "NA" : income.SectorName) + "/" + (string.IsNullOrEmpty(income.BlockName) ? "NA" : income.BlockName) + "/" + (string.IsNullOrEmpty(income.PlotName) ? "NA" : income.PlotName)
                        });
            return data.ToDataSourceResult(request);
        }

        public JalPaymentMasterVM SaveJalChallanPaymentDetail(JalPaymentMasterVM model)
        {
            var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<JalPaymentMaster>().Where(c => c.ChallanRefNo == model.ChallanRefNo).FirstOrDefault();
            if(_ExChallan == null)
            {
                model.CreatedOn = DateTime.Now;
                model.CreatedBy = _LoginUser.UserID;
                foreach(var data in model.JalPayemntMasterTransList)
                {
                    data.CreatedBy = _LoginUser.UserID;
                    data.CreatedOn = DateTime.Now;
                }

                var challan = mapper.Map<JalPaymentMaster>(model);
                challan.JalPaymentMasterTrans = mapper.Map<List<JalPaymentMasterTran>>(model.JalPayemntMasterTransList);
                
                _fMSUnitOfWork.DbEntityContext.Set<JalPaymentMaster>().Add(challan);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();

                //save ERP ChallanMaster and ChallanTrans
                model = SaveERPJalChallan(model);
                //save ERP Receipt Income and Details
                if(model.ReturnType == "SUCCESS")
                {
                    //challan.ERPChallanId = model.ERPChallanId;
                    var _NewChallan = _fMSUnitOfWork.DbEntityContext.Set<JalPaymentMaster>().FirstOrDefault(c => c.ChallanRefNo == model.ChallanRefNo);
                    _NewChallan.ERPChallanId = model.ERPChallanId;
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model = SaveJalChallanReceipt(model);
                }
                //SAVE CHALLAN CONTENT
                {
                    string challanTemplate = string.Empty;
                    string bankCopy = string.Empty;
                    string adminCopy = string.Empty;
                    string allotteeCopy = string.Empty;
                    string financeCopy = string.Empty;
                    
                    var challanDetail = ReceiptChallanExtension.GetJalChallanChargesTable(model);
                    var applicantDetail = ReceiptChallanExtension.GetJalChallanApplicantTable(model);
                    var footer = ReceiptChallanExtension.GetJalChallanFooterTemplate(model);

                    string content = string.Empty;

                    if (model.PaymentMode == "Online")
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        challanTemplate = ReceiptChallanExtension.GetOnlineJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    }
                    else
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        bankCopy = ReceiptChallanExtension.GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                        allotteeCopy = ReceiptChallanExtension.GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        adminCopy = ReceiptChallanExtension.GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                        financeCopy = ReceiptChallanExtension.GetJalChallanHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;

                        challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                    }

                    var exChallan = _fMSUnitOfWork.DbSetRepository<ChallanMaster>().FirstOrDefault(x => x.Id == model.ERPChallanId);
                    exChallan.Content = challanTemplate;
                    _fMSUnitOfWork.Save();

                    var originalChallan = new OriginalChallan
                    {
                        ChallanId = model.ERPChallanId.ToString(),
                        PrintContent = challanTemplate,
                        CreatedDate = DateTime.Now
                    };
                    var rawChallan = _fMSUnitOfWork.DbSetRepository<OriginalChallan>().Add(originalChallan);
                    _fMSUnitOfWork.Save();

                    //model.HtmlContent = challanTemplate;
                    model.ReturnType = "SUCCESS";
                }

                model.ReturnType = "SUCCESS";
            }
            return model;
        }

        private JalPaymentMasterVM SaveJalChallanReceipt(JalPaymentMasterVM model)
        {
            var prefix = "RI-" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture) + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
            var FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.FYYearCode == model.FinancialYearCode);
            var _receipt = new ReceiptIncome
            {
                SourceReferenceNo = model.ChequeOrDDNo,
                SourceTypeId = 2,
                VoucherNo = prefix + model.ERPChallanId,
                VoucherDate = DateTime.Now,
                BankId = model.BankId,
                BankCode = model.BankCode,
                BankName = model.BankName,
                PaymentReceivedViaTypeId = model.PaymentModeId,
                PaymentReceiveTypeId = 72,
                ChallanNo = model.ERPChallanId.ToString(),
                ChallanAmount = model.ChallanAmount,
                DepositeDate = model.DepositDate,
                ClearanceDate = model.DepositDate,
                DepartmentId = model.DepartmentId,
                DepartmentName = model.DepartmentName,
                SectorId = model.SectorId,
                SectorName = model.SectorName,
                BlockId = model.BlockId,
                BlockName = model.BlockName,
                PlotName = model.PlotFlatNo,
                RegId = model.RegistrationId,
                ApplicantName = model.Applicant,
                ApplicantAddress = model.Address,
                DepositorName = model.Applicant,
                GSTNo = model.GSTNo,
                FYCode = FY.Id,
                CanEditReceipt = true,
                CreatedBy = _LoginUser.UserID,
                CreatedOn = DateTime.Now
            };

            List<ReceiptIncomeDetail> _reciptDetial = new List<ReceiptIncomeDetail>();
            int count = 1;
            foreach(var data in model.JalPayemntMasterTransList)
            {
                var _rtrans = new ReceiptIncomeDetail
                {
                    DepositHeadId = 4,
                    SubDepositHeadId = data.LedgerId,
                    LedgerId = data.LedgerId,
                    ReceiptHeadId = data.ReceiptHeadId,
                    ReceiptSubheadId = data.ReceiptSubheadId,
                    TaxableAmount = data.Amount,
                    CGSTPayableAmount = 0,
                    SGSTPayableAmount = 0,
                    IGSTPayableAmount = 0,
                    CreatedBy = _LoginUser.UserID,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    ItemSlno = count
                };
                _reciptDetial.Add(_rtrans);
                count++;
            }
            _receipt.ReceiptIncomeDetails = _reciptDetial;
            _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Add(_receipt);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();

            model.ReturnType = "SUCCESS";
            return model;
        }

        private JalPaymentMasterVM SaveERPJalChallan(JalPaymentMasterVM model)
        {
            if (model.ERPChallanId == null)
            {
                var bankBranch = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(b => b.branchId == model.BranchId);
                ChallanMaster _challan = new ChallanMaster
                {
                    Rid = model.RegistrationId,
                    Department_Id = model.DepartmentId,
                    Sector_Id = model.SectorId,
                    Block_Id = model.BlockId,
                    Plot_No = model.PlotFlatNo,
                    Allottee = model.Applicant,
                    Address = model.Address,
                    Mobile_No = model.MobileNo,
                    Bank_Id = model.BankId,
                    Branch_Id = model.BranchId,
                    IFSCCode = bankBranch.IFSCcode,
                    ChallanTypeId = 2,
                    Created_Date = DateTime.Now,
                    Generate_Date = DateTime.Now,
                    Created_By = _LoginUser.UserID,
                    Is_Active = true,
                    Is_Verified = false,
                    GST_No = model.GSTNo,
                    Sector_Name = model.SectorName,
                    Block_Name = model.BlockName,
                    
                    ChequeNumber = model.ChequeOrDDNo,
                    TotalAmount = model.ChallanAmount,
                    PaymentMode = model.PaymentMode,
                    Account_Number = bankBranch.accountNumber,
                    BankAccountNumber = bankBranch.accountNumber
                };

                List<ChallanTran> challanTrans = new List<ChallanTran>();
                foreach (var data in model.JalPayemntMasterTransList)
                {
                    ChallanTran trans = new ChallanTran
                    {
                        Rid = model.RegistrationId,
                        Head_Id = data.ReceiptHeadId,
                        Subhead_Id = data.ReceiptSubheadId,
                        Amount = data.Amount,
                        Is_Active = true,
                        Created_By = _LoginUser.UserID,
                        Created_Date = DateTime.Now
                    };

                    challanTrans.Add(trans);
                }

                _challan.ChallanTrans = challanTrans;
                _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().Add(_challan);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();

                model.ERPChallanId = _challan.Id;
                model.ReturnType = "SUCCESS";
                
            }
            return model;
        }

        public DataSourceResult GetJalChallanReceiptIncomeDetailAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model)
        {
            var fy = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsCurrentFinancialYear == true);
            model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;

            var data = (from jpm in _fMSUnitOfWork.DbEntityContext.Set<JalPaymentMaster>()
                        join cm in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>() on jpm.ERPChallanId equals cm.Id
                        join income in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>() on jpm.ERPChallanId.ToString() equals income.ChallanNo
                        join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on jpm.DivisionId equals dvzn.DivisionId
                        from bnk in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().Where(b => b.Bank_BranchCode == jpm.BankCode).DefaultIfEmpty()
                        from config in _fMSUnitOfWork.DbEntityContext.Set<Model.DbContextEntities.FMSEntityDataModel.Configuration>().Where(x => x.ConfigurationId == income.PaymentReceiveTypeId).DefaultIfEmpty()
                        where jpm.FinancialYearCode == model.FinancialYearCode
                         && (model.DivisionId == null || jpm.DivisionId == model.DivisionId)
                         && (model.BankId == null || income.BankId == model.BankId)
                         && (model.BankCode == null || income.BankCode == model.BankCode)
                         && (model.ChallanNo == null || jpm.ERPChallanId == model.ChallanNo)
                         && (model.BillStartDate == null || DbFunctions.TruncateTime(income.VoucherDate) >= DbFunctions.TruncateTime(model.BillStartDate))
                         && (model.BillEndDate == null || DbFunctions.TruncateTime(income.VoucherDate) <= DbFunctions.TruncateTime(model.BillEndDate))
                        select new ReceiptMasterViewModel
                        {
                            Id = jpm.Id,
                            ChallanRefNo = jpm.ChallanRefNo,
                            JalChallanNo = jpm.JalChallanNo,
                            BillStartDate = jpm.BillStartDate,
                            BillEndDate = jpm.BillEndDate,
                            BillDueDate = jpm.BillDueDate,
                            FinancialYearCode = jpm.FinancialYearCode,
                            ReceiptIncomeId = income.ReceiptIncomeId,
                            VoucherNo = income.VoucherNo,
                            VoucherDate = income.VoucherDate,
                            ChallanNo = income.ChallanNo,
                            BankId = bnk.bankId,
                            BankCode = income.BankCode,
                            BankName = bnk.BankMaster.bankName,
                            BranchId = bnk.branchId,
                            BranchAddress = bnk.branchName,
                            IFSC = bnk.IFSCcode,
                            AccountNo = bnk.accountNumber,
                            DepositeDate = income.DepositeDate,
                            ClearanceDate = income.ClearanceDate,
                            ChallanAmount = income.ChallanAmount,
                            IsEditable = income.CanEditReceipt,
                            Description = income.Description,
                            PaymentReceiveTypeId = income.PaymentReceiveTypeId,
                            PaymentReceivedType = config != null ? config.ConfigText : string.Empty,
                            SourceReferenceNo = income.SourceReferenceNo,
                            DepartmentId = income.DepartmentId,
                            DepartmentName = income.DepartmentName,
                            DivisionId = jpm.DivisionId,
                            Division = dvzn.DivisionName,
                            SectorId = income.SectorId,
                            SectorName = income.SectorName,
                            BlockId = income.BlockId,
                            BlockName = income.BlockName,
                            PlotNoId = income.PlotNoId,
                            PlotName = income.PlotName,
                            RegId = income.RegId,
                            GSTNo = income.GSTNo,
                            ApplicantName = income.ApplicantName,
                            ApplicantAddress = income.ApplicantAddress,
                            DepositorName = income.DepositorName,
                            FinancialYearId = income.FYCode,
                            PropertyNo = (string.IsNullOrEmpty(income.SectorName) ? "NA" : income.SectorName) + "/" + (string.IsNullOrEmpty(income.BlockName) ? "NA" : income.BlockName) + "/" + (string.IsNullOrEmpty(income.PlotName) ? "NA" : income.PlotName)
                        });
            return data.ToDataSourceResult(request);
        }

        public ChallanReceiptIncomeVM GetChallanDetailForReceipt(ChallanReceiptIncomeVM receipt)
        {
            var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == receipt.ChallanNo && r.CanEditReceipt);
            if(_ExReceipt == null)
            {
                var _challan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c => c.Challan_Id == receipt.ChallanNo);
                receipt.BankId = _challan.Bank_Id;
                receipt.BankCode = _challan.BranchMaster.Bank_BranchCode;
                receipt.BankName = _challan.BankMaster.bankName;
                receipt.PaymentReceivedViaTypeId = _challan.Branch_Id;
                receipt.ChallanAmount = _challan.TotalAmount;
                receipt.DepartmentId = _challan.Department_Id;
                receipt.DepartmentName = _challan.DepartmentMaster.DepartmentName;
                receipt.SectorId = _challan.Sector_Id;
                receipt.SectorName = _challan.Sector_Name;
                receipt.BlockId = _challan.Block_Id;
                receipt.BlockName = _challan.Block_Name;
                receipt.PlotName = _challan.Plot_No;
                receipt.RegId = _challan.Rid;
                receipt.GSTNo = _challan.GST_No;
                receipt.DepositorName = _challan.Allottee;
                receipt.ApplicantName = _challan.Allottee;
                receipt.ApplicantAddress = _challan.Address;
                receipt.FYCode = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsActive == true && f.IsCurrentFinancialYear == true).Id;
                receipt.TypeInfo = _challan.PaymentMode;

                var _translist = (from trans in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                  join rshd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on trans.Subhead_Id equals rshd.ReceiptSubHeadId
                                  join lazr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on rshd.LedgerId equals lazr.LedgerId
                                  where trans.Challan_Master_Id.ToString() == receipt.ChallanNo
                                  select new ChallanReceiptIncomeDetailVM
                                  {
                                      DepositHead = lazr.COACategoryMaster.AccountCategoryDescription,
                                      DepositHeadId = lazr.AccountCategoryId,
                                      SubDepositHeadId = lazr.LedgerId,
                                      DepositSubHead = lazr.LedgerName,
                                      LedgerId = lazr.LedgerId,
                                      TaxableAmount = trans.Amount,
                                      IsActive = true,
                                      ReceiptHeadId = trans.Head_Id,
                                      ReceiptHead = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>().FirstOrDefault(r=>r.ReceiptId==trans.Head_Id).ReceiptHead,
                                      ReceiptSubheadId = trans.Subhead_Id,
                                      ReceiptSubhead = rshd.ReceiptSubHead
                                  }).ToList();
                receipt.ReceiptIncomeDetails = _translist;
            }
            else
            {
                receipt.TypeInfo = "EXIST";
            }
            return receipt;
        }

        public ChallanReceiptIncomeVM SaveReceiptIncomeData(ChallanReceiptIncomeVM receiptVM)
        {
            var prefix = "RI-" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture) + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
            receiptVM.VoucherNo = prefix + receiptVM.ChallanNo;

            var _ReceiptIncome = mapper.Map<ReceiptIncome>(receiptVM);
            this._currentFYId = _commonService.GetCurrentFYId();
            _ReceiptIncome.CanEditReceipt = true;
            _ReceiptIncome.VoucherDate = DateTime.Now;
            _ReceiptIncome.FYCode = _currentFYId;
            _ReceiptIncome.CreatedOn = DateTime.Now;
            _ReceiptIncome.CreatedBy = _LoginUser.UserID;

            _ReceiptIncome.ReceiptIncomeDetails = mapper.Map<List<ReceiptIncomeDetail>>(receiptVM.ReceiptIncomeDetails);
            _ReceiptIncome.ReceiptIncomeDetails.Each(c => c.CreatedOn = DateTime.Now);
            _ReceiptIncome.ReceiptIncomeDetails.Each(c => c.CreatedBy = _LoginUser.UserID);
            _ReceiptIncome.ReceiptIncomeDetails.Each(c => c.IsActive = true);

            ////_fMSUnitOfWork.ReceiptRepository.AddReceipt(_ReceiptIncome, userId, LedgerCodeVM);
            //_fMSUnitOfWork.ReceiptRepository.SaveReceiptIncomeData(_ReceiptIncome, _LoginUser.UserID);

            //_fMSUnitOfWork.Save();

            _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Add(_ReceiptIncome);

            //var _AcTransaction = _fMSUnitOfWork.ReceiptRepository.GetAccountTransactionList(_ReceiptIncome, _LoginUser.UserID);
            //_fMSUnitOfWork.DbEntityContext.Set<AccountTransaction>().AddRange(_AcTransaction);

            _fMSUnitOfWork.DbEntityContext.SaveChanges();

            ////In case of jal payment
            //if (_ReceiptIncome.DepartmentId == 94)
            //{
            //    BankApiToken _apiToken = _client.GetJalApiToken();
            //    var _challan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c => c.Challan_Id == receiptVM.ChallanNo);
                
            //    string[] _receiptId = _ReceiptIncome.VoucherNo.Split('-');
            //    var _jalReceipt = new JalApiModel
            //    {
            //        Erp_Receipt_Id = _receiptId[1],
            //        Rid = _ReceiptIncome.RegId != null ? _ReceiptIncome.RegId.ToString() : "",
            //        Consumer_No = _challan.FormNumber,
            //        Paid_Amt = (float)_ReceiptIncome.ChallanAmount,
            //        Challan_NO = _ReceiptIncome.ChallanNo,
            //        Clearance_Date = _ReceiptIncome.ClearanceDate.Value,
            //        Status = "SUCCESS",
            //        Bank_Code = _ReceiptIncome.BankCode
            //    };

            //    var data = _client.PostJalReceiptData(_apiToken.access_token, _jalReceipt);
            //}

            receiptVM = mapper.Map<ChallanReceiptIncomeVM>(_ReceiptIncome);
            receiptVM.ReceiptIncomeDetails = mapper.Map<List<ChallanReceiptIncomeDetailVM>>(_ReceiptIncome.ReceiptIncomeDetails);

            return receiptVM;
        }

        public DataSourceResult GetJalChallanAsDataSource(DataSourceRequest request, ChallanViewModel model)
        {
            List<int> Departmentlist = new List<int>();
            if (model.RoleId != FMSConstant.ADMIN_ROLE_ID)
            {
                var PIMSDepartmentList = _commonService.GetUmDepartmentUserData(model.UserId.Value);
                Departmentlist = PIMSDepartmentList.Select(c => c.DepartmentId.Value).ToList();
                //departmentMst = departmentMst.Where(item => departmentlist.Any(item2 => item2.Value == item.DepartmentId));
                //List<DepartmentMaster> listtest = departmentMst.ToList();
            }
            else
            {
                Departmentlist = _fMSUnitOfWork._context.Set<DepartmentMaster>().Select(d => d.DepartmentId).ToList();
            }

            DateTime? _FYstartDate = null;
            DateTime? _FYendDate = null;

            var cy = DateTime.Now.Year;
            if (!string.IsNullOrEmpty(model.FilterType))
            {
                string[] fy = model.FilterType.Split('-');
                int _year = int.Parse(fy[0], CultureInfo.CurrentCulture);

                _FYstartDate = DateTime.Parse(fy[0] + "-4-1", CultureInfo.CurrentCulture);
                var _nextYear = _year + 1;
                _FYendDate = DateTime.Parse(_nextYear + "-3-31", CultureInfo.CurrentCulture);
            }
            else
            {
                int _prevYear = cy;
                int _nextYear = cy + 1;
                if (DateTime.Now.Month <= 3)
                {
                    _prevYear = cy - 1;
                    _nextYear = cy;
                }
                _FYstartDate = DateTime.Parse(_prevYear + "-4-1", CultureInfo.CurrentCulture);
                _FYendDate = DateTime.Parse(_nextYear + "-3-31", CultureInfo.CurrentCulture);
            }

            var data = (from challan in _fMSUnitOfWork._context.Set<ChallanMaster>()
                        join bank in _fMSUnitOfWork._context.Set<BankMaster>() on challan.Bank_Id equals bank.bankId
                        join branch in _fMSUnitOfWork._context.Set<BranchMaster>() on challan.Branch_Id equals branch.branchId
                        join dept in _fMSUnitOfWork._context.Set<DepartmentMaster>() on challan.Department_Id equals dept.DepartmentId
                        from receipt in _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).DefaultIfEmpty()
                        from demand in _fMSUnitOfWork._context.Set<Bank_DemandDraft>().Where(c => c.ChallanId == challan.Id && c.Is_Active == true).OrderByDescending(o => o.Id).DefaultIfEmpty()
                        let dvzn = _fMSUnitOfWork._context.Set<DivisionMaster>().Where(d => d.DivisionId == challan.CategoryTypeId).FirstOrDefault()
                        let rincom = _fMSUnitOfWork._context.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).FirstOrDefault()
                        where (model.Challan_Id == null || challan.Challan_Id == model.Challan_Id)
                           && (model.Bank_Id == null || challan.Bank_Id == model.Bank_Id)
                           && (model.Branch_Id == null || challan.Branch_Id == model.Branch_Id)
                           && (model.Department_Id == null || challan.Department_Id == model.Department_Id)
                           && (model.CategoryTypeId == null || challan.CategoryTypeId == model.CategoryTypeId)
                           && (model.StartDate == null || DbFunctions.TruncateTime(challan.Created_Date) >= DbFunctions.TruncateTime(model.StartDate))
                           && (model.EndDate == null || DbFunctions.TruncateTime(challan.Created_Date) <= DbFunctions.TruncateTime(model.EndDate))
                           && (_FYstartDate == null || DbFunctions.TruncateTime(challan.Created_Date) >= DbFunctions.TruncateTime(_FYstartDate))
                           && (_FYendDate == null || DbFunctions.TruncateTime(challan.Created_Date) <= DbFunctions.TruncateTime(_FYendDate))
                        select new ChallanViewModel
                        {
                            Id = challan.Id,
                            Challan_Id = challan.Challan_Id,
                            Rid = challan.Rid,
                            Department_Id = challan.Department_Id,
                            DepartmentName = dvzn != null ? dvzn.DivisionName : dept.DepartmentName,
                            Allottee = challan.Allottee,
                            Bank_Id = challan.Bank_Id,
                            BankName = bank.bankName,
                            Branch_Id = challan.Branch_Id,
                            BranchName = branch.branchName,
                            Account_Number = challan.Account_Number,
                            IFSCCode = challan.IFSCCode,
                            GST_No = challan.GST_No,
                            Content = challan.Content,
                            ChallanTypeId = challan.ChallanTypeId,
                            Is_Verified = challan.Is_Verified,
                            Is_Active = challan.Is_Active,
                            Created_Date = challan.Created_Date,
                            VoucherNo = receipt.VoucherNo != null ? receipt.VoucherNo : string.Empty,
                            ReceiptId = receipt.ReceiptIncomeId,
                            //ReceiptStatus = receiptQuery.ReceiptIncomeId > 0 ? "Paid" : (demandQuery.Id > 0 ? "DD Deposited on "+ demandQuery.Depositedate: "Not Paid"),
                            ReceiptStatus = receipt != null ? "Paid" : "Not Paid",
                            //Is_Edited= challan.IsEditChallan != null ? challan.IsEditChallan : false
                            Is_Edited = challan.IsEditChallan,
                            FormNumber = challan.FormNumber,
                            OldChallanId = challan.OldChallanId
                        });
            return data.ToDataSourceResult(request);
        }

        public ReceiptChallanViewModel GetReceiptChallanDetialsByReceiptIncomeId(ReceiptChallanViewModel model)
        {
            var data = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                        join chln in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>() on rcpt.ChallanNo equals chln.Challan_Id
                        join bank in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on rcpt.BankCode equals bank.Bank_BranchCode
                        from chext in _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Where(d => d.ChallanId == chln.Id).DefaultIfEmpty()
                        from cnfg in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().Where(c => c.ConfigId == rcpt.PaymentReceiveTypeId && c.ConfigType.ToUpper() == "PAYMENT_MODE").DefaultIfEmpty()
                        from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == chln.CategoryTypeId).DefaultIfEmpty()
                        let chtype = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x=>x.ConfigType.ToUpper()=="CHALLAN_TYPE" && x.ConfigId==chln.ChallanTypeId)
                        where rcpt.ReceiptIncomeId == model.ReceiptId
                        select new ReceiptChallanViewModel
                        {
                            ReceiptId = rcpt.ReceiptIncomeId,
                            ChallanId = rcpt.ChallanNo,
                            RegistrationId = rcpt.RegId,
                            ReceiptRefId = rcpt.VoucherNo,
                            ReceiptDate = rcpt.VoucherDate,
                            TransactionId = rcpt.SourceReferenceNo,
                            ReferenceId = rcpt.SourceReferenceNo,
                            TotalAmount = rcpt.ChallanAmount,
                            DepartmentId = rcpt.DepartmentId,
                            Department = rcpt.DepartmentName,
                            SectorId = rcpt.SectorId,
                            Sector = rcpt.SectorName,
                            BlockId = rcpt.BlockId,
                            Block = rcpt.BlockName,
                            PlotNo = rcpt.PlotName,
                            PropertyNo = rcpt.SectorName + "/" + (string.IsNullOrEmpty(rcpt.BlockName) ? "NA" : rcpt.BlockName) + "-" + rcpt.PlotName,
                            Applicant = rcpt.ApplicantName,
                            Allottee = rcpt.ApplicantName,
                            Address = rcpt.ApplicantAddress,
                            Depositor = rcpt.DepositorName,
                            DepositDate = rcpt.DepositeDate,
                            ClearanceDate = rcpt.ClearanceDate,
                            GSTNo = rcpt.GSTNo,
                            BankId = rcpt.BankId,
                            BankCode = rcpt.BankCode,
                            BankName = bank.BankMaster.bankName,
                            BranchId = bank.branchId,
                            BranchName = bank.branchName,
                            BankAccountNumber = bank.accountNumber,
                            PaymentModeId = rcpt.PaymentReceiveTypeId,
                            PaymentMode = cnfg.ConfigValue,
                            Description = rcpt.Description,
                            MobileNo = chln.Mobile_No,
                            Email = chln.Email,
                            PAN = chln.PAN,
                            ChallanDate = chln.Generate_Date,
                            AccountNo = chln.Account_Number,
                            IFSCCode = chln.IFSCCode,
                            ChallanTypeId = chln.ChallanTypeId,
                            ChallanType = chtype.ConfigValue,
                            OldChallanId = chln.OldChallanId,
                            FormNumber = chln.FormNumber,
                            ReceivedFrom = chln.ReceivedFrom,
                            ReceivedOrg = chln.ReceivedFromOrg,
                            ChequeNumber = chln.ChequeNumber,
                            ChequeDate = chln.ChequeDate,
                            FinancialYear = chln.FinancialYear,
                            StartDate = chln.StartDate,
                            EndDate = chln.EndDate,
                            DueDate = chln.DueDate,
                            PropertyTypeId = chln.PropertyTypeId,

                            DivisionId = chext.DivisionId,
                            Division = dvzn != null ? dvzn.DivisionName : "",
                            VendingZoneId = chext.VendingZoneId,
                            ControlNo = chext.ControlNo,
                            EventId = chext.EventId,
                            SchemeId = chext.SchemeId,
                            JalChallanId = chext.JalChallanId,
                            ConsumerNumber = chext.ConsumerNo,
                            ConnectionType = chext.Connection,
                            BillPeriod = chext.BillPeriod,
                            PipeSize = chext.PipeSize,
                            PaymentDueDate = chext.PaymentDueDate,
                            PropertyType = chln.Department_Id == 94 ? chext.PropertyType : "",
                            ReceiptStatus = rcpt.CanEditReceipt == false ? "CANCELLED" : "SUCCESS",
                            IsReceiptEditable = rcpt.CanEditReceipt,
                            UserRefId = _LoginUser.UserID
                        }).FirstOrDefault();
            if (data != null)
            {
                data.ReceiptTransactionList = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                                         join rdtl in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>() on rcpt.ReceiptIncomeId equals rdtl.ReceiptIncomeId
                                         join rhdn in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on rdtl.ReceiptHeadId equals rhdn.ReceiptId
                                         join rshd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on rdtl.ReceiptSubheadId equals rshd.ReceiptSubHeadId
                                         from cnfg in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(c => c.LedgerId == rdtl.SubDepositHeadId).DefaultIfEmpty()
                                         from achd in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>().Where(a=>a.AccountCategoryId == rdtl.DepositHeadId).DefaultIfEmpty()
                                         where rcpt.ReceiptIncomeId == model.ReceiptId && rdtl.IsActive != false
                                         select new ReceiptChallanTransactionVM
                                         {
                                             Id = rdtl.Id,
                                             ReceiptRefId = rcpt.ReceiptIncomeId,
                                             AccountHeadId = rdtl.DepositHeadId,
                                             AccountHead = achd.AccountCategoryDescription,
                                             ReceiptHeadId = rdtl.ReceiptHeadId,
                                             ReceiptHead = rhdn.ReceiptHead,
                                             ReceiptSubHeadId = rdtl.ReceiptSubheadId,
                                             ReceiptSubHead = rshd.ReceiptSubHead,
                                             LedgerId = rdtl.SubDepositHeadId,
                                             LedgerName = cnfg.LedgerName,
                                             Amount = rdtl.TaxableAmount,
                                             HeadAmount = rdtl.TaxableAmount,
                                             CreditAmount = rdtl.TaxableAmount>=0 ? rdtl.TaxableAmount : 0,
                                             DebitAmount = rdtl.TaxableAmount < 0 ? (rdtl.TaxableAmount * (-1)) : 0
                                         }).ToList();
            }
            return data;
        }

        public OBPASApiViewModel GetChallanReceiptDetailsForOBPAS(OBPASApiViewModel model)
        {
            var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c=>c.Challan_Id==model.ChallanNo && c.Department_Id==92);
            if(_ExChallan != null)
            {
                var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r=>r.ChallanNo==model.ChallanNo);
                if(_ExReceipt != null)
                {
                    var _cfg = _fMSUnitOfWork.DbEntityContext.Set<Model.DbContextEntities.FMSEntityDataModel.Configuration>().FirstOrDefault(c=>c.ConfigurationId==_ExReceipt.PaymentReceiveTypeId);
                    model.ChallanNo = model.ChallanNo;
                    model.FormNumber = _ExChallan.FormNumber;
                    model.OwnerName = _ExChallan.Allottee;
                    model.PaymentMode = _cfg.ConfigText.ToUpper(CultureInfo.CurrentCulture);
                    model.Transaction_amount = _ExReceipt.ChallanAmount.Value.ToString(CultureInfo.CurrentCulture);
                    model.Payment_date = _ExReceipt.DepositeDate.Value.ToString("dd-MM-yyyy");
                    model.Reciept_no = _ExReceipt.VoucherNo;
                    model.Transaction_id = _ExReceipt.SourceReferenceNo;
                    model.Status = "Success";

                    model.Message = "Challan receipt ready to post OBPAS Api.";
                    model.UserRefId = _LoginUser.UserID.ToString(CultureInfo.CurrentCulture);
                    model.ReturnType = "SUCCESS";
                }
                else
                {
                    model.Message = "Receipt is not updated.";
                    model.UserRefId = "0";
                    model.ReturnType = "FAILED";
                }
            }
            else
            {
                model.Message = "Challan No doesn't exist.";
                model.UserRefId = "0";
                model.ReturnType = "FAILED";
            }
            return model;
        }

        public DataSourceResult GeChequeDemandDrafttReceiptAsDataSource(DataSourceRequest request, DemandDraftViewModel model)
        {
            var list = (from dd in _fMSUnitOfWork.DbEntityContext.Set<VUChequeDemandDraftReceiptDetail>()
                        where (model.DepartmentId == null || dd.DepartmentId == model.DepartmentId)
                        && (model.DivisionId == null || dd.DivisionId == model.DivisionId)
                        && (model.BankId == null || dd.BankId == model.BankId)
                        && (model.ChallanId == null || dd.ChallanId == model.ChallanId)
                        && (model.FinancialYear == null || dd.FinancialYear.Trim() == model.FinancialYear.Trim())
                        && (model.StartDate == null || DbFunctions.TruncateTime(dd.EntryDate) >= DbFunctions.TruncateTime(model.StartDate))
                        && (model.EndDate == null || DbFunctions.TruncateTime(dd.EntryDate) <= DbFunctions.TruncateTime(model.EndDate))
                        select new DemandDraftViewModel
                        {
                            Id = dd.Id,
                            ChallanId = dd.ChallanId,
                            DemandDraftNo = dd.DemandDraftNo,
                            PaymentMode = dd.PaymentMode,
                            ChallanAmount = dd.ChallanAmount,
                            DepositeDate = dd.DepositeDate,
                            ClearanceDate = dd.ClearanceDate,
                            DDStatus = dd.DDStatus,
                            IsDDActive = dd.IsDDActive,
                            EntryDate = dd.EntryDate,
                            UpdationDate = dd.UpdationDate,
                            Reason = dd.Reason,
                            RegistrationId = dd.RegistrationId,
                            Applicant = dd.Applicant,
                            BankId = dd.BankId,
                            BankCode = dd.BankCode,
                            BankName = dd.BankName,
                            ReceiptNo = dd.ReceiptNo,
                            ReceiptMode = dd.ReceiptMode,
                            IsReceiptActive = dd.IsReceiptActive,
                            ReceiptDate = dd.ReceiptDate,
                            DepartmentId = dd.DepartmentId,
                            Department = dd.Department,
                            DivisionId = dd.DivisionId,
                            Division = dd.Division,
                            FinancialYearId = dd.FinancialYearId,
                            FinancialYear = dd.FinancialYear
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetChallanInfoDetailAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model)
        {
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
            model.FinancialYear = string.IsNullOrEmpty(model.FinancialYear) ? _FY.FYYearCode : model.FinancialYear;

            var data = (from challan in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                        join bank in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on challan.Bank_Id equals bank.bankId
                        join branch in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on challan.Branch_Id equals branch.branchId
                        join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on challan.Department_Id equals dept.DepartmentId
                        from demand in _fMSUnitOfWork.DbEntityContext.Set<Bank_DemandDraft>().Where(c => c.ChallanId == challan.Id && c.Is_Active == true).OrderByDescending(o => o.Id).DefaultIfEmpty()
                        let extn = _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Where(d => d.ChallanId == challan.Id).FirstOrDefault()
                        let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == challan.CategoryTypeId).FirstOrDefault()
                        let receipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Where(x => x.ChallanNo == challan.Challan_Id && x.CanEditReceipt != false).OrderByDescending(o => o.ReceiptIncomeId).FirstOrDefault()
                        let config = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().Where(d => d.ConfigId == receipt.PaymentReceiveTypeId && d.ConfigType.ToUpper()== "PAYMENT_MODE").FirstOrDefault()
                        where (model.ChallanId == null || challan.Challan_Id == model.ChallanId)
                           && (model.BankId == null || challan.Bank_Id == model.BankId)
                           && (model.BranchId == null || challan.Branch_Id == model.BranchId)
                           && (model.DepartmentId == null || challan.Department_Id == model.DepartmentId)
                           && (model.StartDate == null || DbFunctions.TruncateTime(challan.Created_Date) >= DbFunctions.TruncateTime(model.StartDate))
                           && (model.EndDate == null || DbFunctions.TruncateTime(challan.Created_Date) <= DbFunctions.TruncateTime(model.EndDate))
                           && (model.FinancialYear == null || challan.FinancialYear.Trim() == model.FinancialYear.Trim())
                           //&& DepartmentList.Contains(challan.Department_Id.Value)
                        select new ReceiptChallanViewModel
                        {
                            Id = challan.Id,
                            ChallanId = challan.Challan_Id,
                            RegistrationId = challan.Rid,
                            DepartmentId = challan.Department_Id,
                            Department = dept.DepartmentName,
                            DivisionId = extn.DivisionId,
                            Division = dvzn.DivisionName,
                            Allottee = challan.Department_Id != 80 ? challan.Allottee : "", //string.Join(",", _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().Where(c=>c.Challan_Master_Id==challan.Id).Select(x=>x.EmployeeName).ToList()),
                            BankId = challan.Bank_Id,
                            BankName = bank.bankName,
                            BranchId = challan.Branch_Id,
                            BranchName = branch.branchName,
                            AccountNo = challan.Account_Number,
                            IFSCCode = challan.IFSCCode,
                            GSTNo = challan.GST_No,
                            Content = challan.Content,
                            ChallanTypeId = challan.ChallanTypeId,
                            IsVerified = challan.Is_Verified,
                            IsActive = challan.Is_Active,
                            CreatedDate = challan.Created_Date,
                            VoucherNo = receipt.VoucherNo != null ? receipt.VoucherNo : string.Empty,
                            ReceiptRefId = receipt.VoucherNo != null ? receipt.VoucherNo : string.Empty,
                            ReceiptId = receipt.ReceiptIncomeId,
                            BankReferenceNo = receipt != null ? receipt.SourceReferenceNo : "",
                            ReceiptDate = receipt != null ? receipt.VoucherDate : null,
                            ReceiptStatus = receipt != null ? "Paid" : "Not Paid",
                            DepositDate = receipt.DepositeDate,
                            ClearanceDate = receipt.ClearanceDate,
                            IsEdited = challan.IsEditChallan,
                            PaymentMode = config.ConfigValue,
                            FinancialYear = challan.FinancialYear
                        });
            return data.ToDataSourceResult(request);
        }

        public ReceiptChallanViewModel GetChallanInfoDetailById(ReceiptChallanViewModel model)
        {
            model = (from mst in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                     join dept in _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>() on mst.Department_Id equals dept.DepartmentId
                     join bank in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on mst.Bank_Id equals bank.bankId
                     let extn = _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Where(d => d.ChallanId == mst.Id).FirstOrDefault()
                     let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(c => c.DivisionId == extn.DivisionId).FirstOrDefault()
                     let cfgtyp = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().Where(d => d.ConfigId == mst.ChallanTypeId && d.ConfigType.ToUpper() == "CHALLAN_TYPE").FirstOrDefault()
                     let proptype = _fMSUnitOfWork.DbEntityContext.Set<PropertyTypeMaster>().Where(d => d.TypeId == mst.PropertyTypeId).FirstOrDefault()
                     where mst.Challan_Id == model.ChallanId && mst.Is_Active == true
                     select new ReceiptChallanViewModel
                     {
                         Id = mst.Id,
                         ChallanNo = mst.Id,
                         ChallanId = mst.Challan_Id,
                         ChallanTypeId = mst.ChallanTypeId,
                         ChallanType = cfgtyp != null ? cfgtyp.ConfigValue : "OTHER",
                         RegistrationId = mst.Rid,
                         DepartmentId = mst.Department_Id,
                         Department = dept.DepartmentName,
                         DivisionId = extn.DivisionId,
                         Division = dvzn.DivisionName,
                         SectorId = mst.Sector_Id,
                         BlockId = mst.Block_Id,
                         Sector = mst.Sector_Name,
                         Block = mst.Block_Name,
                         PlotNo = mst.Plot_No,
                         Allottee = mst.Allottee,
                         Applicant = mst.Allottee,
                         Address = mst.Address,
                         MobileNo = mst.Mobile_No,
                         Email = mst.Email,
                         PAN = mst.PAN,
                         GSTNo = mst.GST_No,
                         BankId = mst.Bank_Id,
                         BranchId = mst.Branch_Id,
                         BankName = bank.bankName,
                         BranchName = mst.BranchMaster.branchName,
                         AccountNo = mst.Account_Number,
                         IFSCCode = mst.IFSCCode,
                         PaymentMode = mst.PaymentMode,
                         BankAccountNumber = mst.BankAccountNumber,
                         CreatedDate = mst.Created_Date,
                         ChallanDate = mst.Generate_Date,
                         CategoryTypeId = mst.CategoryTypeId,
                         CategoryType = dvzn.DivisionName,

                         ReceivedOrg = mst.ReceivedFromOrg,
                         ReceivedFrom = mst.ReceivedFrom,
                         ReceivedBank = mst.ReceivedFrom,
                         FormNumber = mst.FormNumber,
                         ChequeDate = mst.ChequeDate,
                         ChequeNumber = mst.ChequeNumber,
                         DepositedAmount = mst.TotalAmount,

                         ConsumerNumber = extn.ConsumerNo,
                         VendingZoneId = extn.VendingZoneId,
                         ControlNo = extn.ControlNo,
                         ConnectionType = extn.Connection,
                         BillPeriod = extn.BillPeriod,
                         PipeSize = extn.PipeSize,
                         PaymentDueDate = extn.PaymentDueDate,
                         Description = extn.Description,

                         TotalAmount = mst.TotalAmount,
                         IsEdited = mst.IsEditChallan,
                         FinancialYear = mst.FinancialYear,
                         StartDate = mst.StartDate,
                         EndDate = mst.EndDate,
                         DueDate = mst.DueDate,
                         PropertyTypeId = mst.PropertyTypeId,
                         PropertyType = proptype != null ? (mst.Department_Id==94 ? extn.PropertyType : proptype.PropertyType) : "",
                         ConsumerType = extn.PropertyType,
                         Content = mst.Content,
                         DisplayType = "View",
                     }).FirstOrDefault();
            if (model.Id >= 0)
            {
                model.ReceiptTransactionList = (from tran in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                             join head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on tran.Head_Id equals head.ReceiptId
                                             join sub in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                             where tran.Challan_Master_Id == model.Id && tran.Is_Active == true
                                             select new ReceiptChallanTransactionVM
                                             {
                                                 ChallanId = tran.Challan_Master_Id,
                                                 RegistrationId = tran.Rid,
                                                 ReceiptHead = head.ReceiptHead,
                                                 ReceiptHeadId = tran.Head_Id,
                                                 ReceiptSubHead = sub.ReceiptSubHead,
                                                 ReceiptSubHeadId = tran.Subhead_Id,
                                                 HeadAmount = tran.Amount,
                                                 IsActive = tran.Is_Active,
                                                 EmployeeCode = tran.EmployeeCode,
                                                 EmployeeName = tran.EmployeeName,
                                                 ReferenceId = tran.ReferenceId,
                                                 Remarks = tran.Remarks
                                             }).ToList();

                //HttpContext.Current.Session["TempChallanModel"] = challantransList;
                var content = string.Empty;
                string challanTemplate = string.Empty;
                string bankCopy = string.Empty;
                string adminCopy = string.Empty;
                string allotteeCopy = string.Empty;
                string financeCopy = string.Empty;
                string challanDetail = string.Empty;
                string applicantDetail = string.Empty;
                if (model.ChallanTypeId == 2)
                {
                    challanDetail = ReceiptChallanExtension.GetNoidaJalChallanChargesTemplate(model);
                    applicantDetail = ReceiptChallanExtension.GetNoidaJalApplicantTemplate(model);
                }
                else
                {
                    challanDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? ReceiptChallanExtension.GetChallanChargesTable(model) : ReceiptChallanExtension.GetChallanChargesTableForEmployee(model);
                    applicantDetail = (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? ReceiptChallanExtension.GetApplicantTable(model) : string.Empty;
                }
                var footer = (model.ChallanTypeId == 1 || model.ChallanTypeId == 2 || model.ChallanTypeId == 3 || model.ChallanTypeId == 5 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6) ? ReceiptChallanExtension.GetChallanFooterTemplate(model) : ReceiptChallanExtension.GetChallanFooterTemplateForEmployee(model);

                //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                if (model.ChallanTypeId == 1 || model.ChallanTypeId == 3 || model.ChallanTypeId == 7 || model.ChallanTypeId == 6)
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
                    content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";
                    bankCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                    allotteeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_EMPLOYEE_COPY) + content + footer;
                    adminCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                    financeCopy = ReceiptChallanExtension.GetChallanHeaderTemplateForEmployee(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                }

                challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                model.HtmlContent = challanTemplate;
                model.ReturnTypeId = ReturnType.Success;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Mismatch;
            }
            return model;
        }

        public ReceiptIncomeViewModel GetReceiptIncomeDetialsByReceiptIncomeId(ReceiptIncomeViewModel model)
        {
            var data = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                        join chln in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>() on rcpt.ChallanNo equals chln.Challan_Id
                        join bank in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on rcpt.BankCode equals bank.Bank_BranchCode
                        from chext in _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Where(d => d.ChallanId == chln.Id).DefaultIfEmpty()
                        from cnfg in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().Where(c => c.ConfigId == rcpt.PaymentReceiveTypeId && c.ConfigType.ToUpper() == "PAYMENT_MODE").DefaultIfEmpty()
                        from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == chln.CategoryTypeId).DefaultIfEmpty()
                        let chtype = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x => x.ConfigType.ToUpper() == "CHALLAN_TYPE" && x.ConfigId == chln.ChallanTypeId)
                        where rcpt.ReceiptIncomeId == model.ReceiptIncomeId
                        select new ReceiptIncomeViewModel
                        {
                            ReceiptIncomeId = rcpt.ReceiptIncomeId,
                            ChallanId = rcpt.ChallanNo,
                            RegistrationId = rcpt.RegId,
                            VoucherNo = rcpt.VoucherNo,
                            VoucherDate = rcpt.VoucherDate,
                            TransactionId = rcpt.SourceReferenceNo,
                            SourceReferenceNo = rcpt.SourceReferenceNo,
                            ChallanAmount = rcpt.ChallanAmount,
                            DepartmentId = rcpt.DepartmentId,
                            Department = rcpt.DepartmentName,
                            SectorId = rcpt.SectorId,
                            SectorName = rcpt.SectorName,
                            BlockId = rcpt.BlockId,
                            BlockName = rcpt.BlockName,
                            PlotNo = rcpt.PlotName,
                            PropertyNo = rcpt.SectorName + "/" + (string.IsNullOrEmpty(rcpt.BlockName) ? "NA" : rcpt.BlockName) + "-" + rcpt.PlotName,
                            Applicant = rcpt.ApplicantName,
                            Allottee = rcpt.ApplicantName,
                            ApplicantAddress = rcpt.ApplicantAddress,
                            Depositor = rcpt.DepositorName,
                            DepositeDate = rcpt.DepositeDate,
                            ClearanceDate = rcpt.ClearanceDate,
                            GSTNo = rcpt.GSTNo,
                            BankId = rcpt.BankId,
                            BankCode = rcpt.BankCode,
                            BankName = bank.BankMaster.bankName,
                            BranchId = bank.branchId,
                            BranchAddress = bank.branchName,
                            BankAccountNo = bank.accountNumber,
                            AccountNo = chln.Account_Number,
                            PaymentModeId = rcpt.PaymentReceiveTypeId,
                            PaymentMode = cnfg.ConfigValue,
                            Description = rcpt.Description,
                            MobileNo = chln.Mobile_No,
                            Email = chln.Email,
                            PAN = chln.PAN,
                            ChallanDate = chln.Generate_Date,
                            HtmlContent = chln.Content,
                            IFSC = chln.IFSCCode,
                            ChallanTypeId = chln.ChallanTypeId,
                            ChallanType = chtype.ConfigValue,
                            ExChallanId = chln.OldChallanId,
                            FormNumber = chln.FormNumber,
                            ChequeIssueBank = chln.ReceivedFrom,
                            ReceivedFrom = chln.ReceivedFromOrg,
                            ChequeNo = chln.ChequeNumber,
                            ChequeDate = chln.ChequeDate,
                            ChequeAmount = chln.TotalAmount,
                            FinancialYear = chln.FinancialYear,
                            StartDate = chln.StartDate,
                            EndDate = chln.EndDate,
                            DueDate = chln.DueDate,
                            PropertyTypeId = chln.PropertyTypeId,

                            DivisionId = chext.DivisionId,
                            Division = dvzn != null ? dvzn.DivisionName : "",
                            VendingZoneId = chext.VendingZoneId,
                            ControlNo = chext.ControlNo,
                            EventId = chext.EventId,
                            SchemeId = chext.SchemeId,
                            JalChallanId = chext.JalChallanId,
                            ConsumerNo = chext.ConsumerNo,
                            Connection = chext.Connection,
                            BillPeriod = chext.BillPeriod,
                            PipeSize = chext.PipeSize,
                            PaymentDueDate = chext.PaymentDueDate,
                            PropertyType = chln.Department_Id == 94 ? chext.PropertyType : "",
                            Status = rcpt.CanEditReceipt == false ? "CANCELLED" : "SUCCESS",
                            IsReceiptEditable = rcpt.CanEditReceipt,
                            UserRefId = _LoginUser.UserID
                        }).FirstOrDefault();
            if (data != null)
            {
                data.ReceiptTransactionList = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>()
                                               join rdtl in _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>() on rcpt.ReceiptIncomeId equals rdtl.ReceiptIncomeId
                                               join rhdn in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on rdtl.ReceiptHeadId equals rhdn.ReceiptId
                                               join rshd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on rdtl.ReceiptSubheadId equals rshd.ReceiptSubHeadId
                                               from ledr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(c => c.LedgerId == rdtl.SubDepositHeadId).DefaultIfEmpty()
                                               from catg in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>().Where(a => a.AccountCategoryId == rdtl.DepositHeadId).DefaultIfEmpty()
                                               where rcpt.ReceiptIncomeId == model.ReceiptIncomeId && rdtl.IsActive != false
                                               select new ReceiptIncomeDetailVM
                                               {
                                                   Id = rdtl.Id,
                                                   ReceiptIncomeId = rcpt.ReceiptIncomeId,
                                                   AccountHeadId = rdtl.DepositHeadId,
                                                   AccountHead = catg.AccountCategoryDescription,
                                                   PrimaryAccountId = rdtl.SubDepositHeadId,
                                                   PrimaryAccount = ledr.LedgerName,
                                                   ReceiptTypeId = rdtl.ReceiptHeadId,
                                                   ReceiptType = rhdn.ReceiptHead,
                                                   ReceiptHeadId = rdtl.ReceiptSubheadId,
                                                   ReceiptHead = rshd.ReceiptSubHead,
                                                   LedgerId = rdtl.SubDepositHeadId,
                                                   LedgerName = ledr.LedgerName,
                                                   TaxableAmount = rdtl.TaxableAmount,
                                                   HeadAmount = rdtl.TaxableAmount,
                                                   CreditAmount = rdtl.TaxableAmount >= 0 ? rdtl.TaxableAmount : 0,
                                                   DebitAmount = rdtl.TaxableAmount < 0 ? (rdtl.TaxableAmount * (-1)) : 0,
                                                   EmployeeCode = _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().FirstOrDefault(x => x.Challan_Master_Id.ToString() == rcpt.ChallanNo && x.Amount == rdtl.TaxableAmount).EmployeeCode,
                                                   EmployeeName = _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>().FirstOrDefault(x=>x.Challan_Master_Id.ToString()==rcpt.ChallanNo && x.Amount == rdtl.TaxableAmount).EmployeeName,
                                                   ActionTypeId = 1
                                               }).ToList();
            }
            return data;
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
                        && (model.AccountCategoryId == null || lzr.AccountCategoryId==model.AccountCategoryId)
                        select new AccountViewModel
                        {
                            Id = lzr.LedgerId,
                            AccountCategoryId = lzr.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = lzr.AccountTypeId,
                            AccountType = atp.AccountCategoryDescription,
                            AccountId = lzr.LedgerId,
                            AccountName = lzr.LedgerName,
                            AccountHeadId = lzr.LedgerId,
                            AccountHead = lzr.LedgerName,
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
                            PrimaryAccountId = lzr.LedgerId,
                            PrimaryAccount = lzr.LedgerName,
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

            if (string.IsNullOrEmpty(model.FilterType))
            {
                list = (from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        join atp in _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>() on lzr.AccountTypeId equals atp.AccountTypeId
                        join cat in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>() on lzr.AccountCategoryId equals cat.AccountCategoryId
                        where (model.AccountCategoryId == null || lzr.AccountCategoryId == model.AccountCategoryId)
                        select new AccountViewModel
                        {
                            Id = lzr.LedgerId,
                            AccountCategoryId = lzr.AccountCategoryId,
                            AccountCategory = cat.AccountCategoryDescription,
                            AccountTypeId = lzr.AccountTypeId,
                            AccountType = atp.AccountCategoryDescription,
                            AccountId = lzr.LedgerId,
                            AccountName = lzr.LedgerName,
                            AccountHeadId = lzr.LedgerId,
                            AccountHead = lzr.LedgerName,
                            LedgerId = lzr.LedgerId,
                            LedgerName = lzr.LedgerName,
                            FilterType = model.FilterType
                        }).ToList();
            }
            return list;
        }

        public ReceiptIncomeViewModel GetChallanInformationForReceipt(string id)
        {
            var data = new ReceiptIncomeViewModel();
            data.ChallanId = id;
            data.SourceReferenceNo = null;
            data.VoucherDate = DateTime.Now;
            data.IsReceiptEditable = true;

            var receiptIncomes = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(xc => xc.ChallanNo == id && xc.CanEditReceipt);
            if (receiptIncomes != null)
            {
                data.IsReceiptExist = true;
                data.IsChallanExist = false;
            }
            else
            {
                data.IsReceiptExist = false;
                var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(x => x.Challan_Id == id);
                if (_ExChallan != null)
                {
                    data.IsChallanExist = true;
                    data.ChallanNo = _ExChallan.Id;
                    data.ChallanId = _ExChallan.Challan_Id;
                    data.RegistrationId = _ExChallan.Rid;
                    data.Applicant = _ExChallan.Allottee;
                    data.Allottee = _ExChallan.Allottee;
                    data.Depositor = _ExChallan.Allottee;
                    data.ApplicantAddress = _ExChallan.Address;
                    data.SectorId = _ExChallan.Sector_Id;
                    data.SectorName = _ExChallan.Sector_Name;
                    data.BlockId = _ExChallan.Block_Id;
                    data.BlockName = _ExChallan.Block_Name;
                    data.PlotNo = _ExChallan.Plot_No;
                    data.GSTNo = _ExChallan.GST_No;
                    data.ChallanAmount = _ExChallan.TotalAmount;
                    data.ChallanDate = _ExChallan.Generate_Date;
                    data.Description = "CENTRAL ACCOUNT";
                    data.IsActive = true;
                    data.CanEditReceipt = true;
                    data.IsReceiptEditable = true;
                    data.SourceTypeId = 2;
                    data.UserRefId = _LoginUser.UserID;
                    data.VoucherDate = DateTime.Now;

                    var _Department = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(xc => xc.DepartmentId == _ExChallan.Department_Id);
                    data.Department = _Department != null ? _Department.DepartmentName : null;

                    var _ExTransaction = _ExChallan.ChallanTrans.Where(x => x.Is_Active == true).ToList();
                    if (_ExTransaction != null && _ExTransaction.Count > 0)
                    {
                        data.BankId = _ExChallan.Bank_Id;
                        data.BranchId = _ExChallan.Branch_Id;

                        var _Bank = _fMSUnitOfWork.DbEntityContext.Set<BankMaster>().FirstOrDefault(xc => xc.bankId == _ExChallan.Bank_Id);
                        var _Branch = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(xc => xc.branchId == _ExChallan.Branch_Id);

                        data.BankName = _Bank != null ? _Bank.bankName : null;
                        data.BranchAddress = _Branch != null ? _Branch.branchName : null;
                        data.BankCode = _Branch != null ? _Branch.Bank_BranchCode : null;
                        data.BankAccountNo = _Branch != null ? _Branch.accountNumber : null;
                        data.IFSC = _Branch != null ? _Branch.IFSCcode : null;
                        data.AccountNo = _ExChallan.Account_Number;

                        var _TransactionList = new List<ReceiptIncomeDetailVM>();
                        foreach(var item in _ExTransaction)
                        {
                            var _RcptType = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>().FirstOrDefault(x=>x.ReceiptId == item.Head_Id);
                            var _RcptHead = _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>().FirstOrDefault(x => x.ReceiptSubHeadId == item.Subhead_Id);
                            var _ledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _RcptHead.LedgerId);
                            var _category = _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>().FirstOrDefault(x => x.AccountCategoryId == _ledger.AccountCategoryId);
                            var _transaction = new ReceiptIncomeDetailVM
                            {
                                AccountHeadId = _ledger.AccountCategoryId,
                                PrimaryAccountId = _ledger.LedgerId,
                                ReceiptTypeId = item.Head_Id,
                                ReceiptHeadId = item.Subhead_Id,
                                LedgerId = _RcptHead.LedgerId,
                                TaxableAmount = item.Amount,
                                HeadAmount = item.Amount,
                                AccountHead = _ledger.COACategoryMaster.AccountCategoryDescription,
                                PrimaryAccount = _ledger.LedgerName,
                                ReceiptType = _RcptType.ReceiptHead,
                                ReceiptHead = _RcptHead.ReceiptSubHead,
                                LedgerName = _ledger.LedgerName,
                                IsActive = true,
                                CGSTAmount = 0,
                                SGSTAmount = 0,
                                IGSTAmount = 0
                            };

                            _TransactionList.Add(_transaction);
                        }

                        data.ReceiptTransactionList = _TransactionList;
                    }
                }
                else
                {
                    data.IsChallanExist = false;
                }
            }
            return data;
        }

        public ReceiptIncomeViewModel SaveReceiptIncomeInfo(ReceiptIncomeViewModel model)
        {
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x=>x.IsCurrentFinancialYear==true);
            var prefix = "RI-" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture) + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
            model.VoucherNo = prefix + model.ChallanId;

            var _receipt = new ReceiptIncome
            {
                VoucherNo = prefix + model.ChallanId,
                VoucherDate = DateTime.Now,
                SourceReferenceNo = model.SourceReferenceNo,
                SourceTypeId = model.SourceTypeId,
                ChallanNo = model.ChallanId,
                ChallanAmount = model.ChallanAmount,
                RegId = model.RegistrationId,
                BankId = model.BankId,
                BankCode = model.BankCode,
                BankName = model.BankName,
                DepositeDate = model.DepositeDate,
                ClearanceDate = model.ClearanceDate,
                DepartmentId = model.DepartmentId,
                DepartmentName = model.Department,
                DepositorName = model.Depositor,
                ApplicantName = model.Applicant,
                ApplicantAddress = model.ApplicantAddress,
                Description = model.Description,
                SectorId = model.SectorId,
                SectorName = model.SectorName,
                BlockId = model.BlockId,
                BlockName = model.BlockName,
                PlotName = model.PlotNo,
                GSTNo = model.GSTNo,
                FYCode = _FY.Id,
                FinancialYear = _FY.FYYearCode,
                OldReceiptId = model.ExReceiptId,
                CanEditReceipt = model.IsReceiptEditable.Value,
                TypeInfo = model.ChallanType,
                TypeDesc = model.PropertyType,
                PaymentReceiveTypeId = model.PaymentReceiveTypeId,
                CreatedOn = DateTime.Now,
                CreatedBy = _LoginUser.UserID
            };
            _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Add(_receipt);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();
            model.ReceiptIncomeId = _receipt.ReceiptIncomeId;

            var _TransactionList = new List<ReceiptIncomeDetail>();
            if(model.ReceiptTransactionList.Count > 0)
            {
                foreach(var item in model.ReceiptTransactionList)
                {
                    var _transaction = new ReceiptIncomeDetail
                    {
                        ReceiptIncomeId = _receipt.ReceiptIncomeId,
                        DepositHeadId = item.AccountHeadId,
                        SubDepositHeadId = item.PrimaryAccountId,
                        LedgerId = item.LedgerId,
                        TaxableAmount = item.HeadAmount,
                        CGSTPayableAmount = item.CGSTAmount,
                        SGSTPayableAmount = item.SGSTAmount,
                        IGSTPayableAmount = item.IGSTAmount,
                        Description = item.Description,
                        IsActive = true,
                        ReceiptHeadId = item.ReceiptTypeId,
                        ReceiptSubheadId = item.ReceiptHeadId,
                        CreatedOn = DateTime.Now,
                        CreatedBy = _LoginUser.UserID
                    };
                    _TransactionList.Add(_transaction);
                }

                _receipt.ReceiptIncomeDetails = _TransactionList;
            }
            
            _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncomeDetail>().AddRange(_TransactionList);
            _fMSUnitOfWork.DbEntityContext.SaveChanges();

            //var _AcTransaction = _fMSUnitOfWork.ReceiptRepository.GetAccountTransactionList(_ReceiptIncome, _LoginUser.UserID);
            //_fMSUnitOfWork.DbEntityContext.Set<AccountTransaction>().AddRange(_AcTransaction);


            model.Message = "SUCCESS";

            return model;
        }

        public ReceiptChallanViewModel GetReceiptChallanDetialsByChallanId(ReceiptChallanViewModel model)
        {
            var data = (from chln in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                        join bank in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>() on chln.Branch_Id equals bank.branchId  //rcpt.BankCode equals bank.Bank_BranchCode
                        from chext in _fMSUnitOfWork.DbEntityContext.Set<ChallanExtension>().Where(d => d.ChallanId == chln.Id).DefaultIfEmpty()
                        from dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Where(d => d.DivisionId == chln.CategoryTypeId).DefaultIfEmpty()
                        let chtype = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x => x.ConfigType.ToUpper() == "CHALLAN_TYPE" && x.ConfigId == chln.ChallanTypeId)
                        let rcpt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(x=>x.ChallanNo.Trim()==chln.Challan_Id.Trim() && x.CanEditReceipt==true)
                        let cnfg = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().Where(c => c.ConfigId == rcpt.PaymentReceiveTypeId && c.ConfigType.ToUpper() == "PAYMENT_MODE").FirstOrDefault()
                        where chln.Challan_Id.Trim() == model.ChallanId.Trim()
                        select new ReceiptChallanViewModel
                        {
                            ReceiptId = rcpt != null ? rcpt.ReceiptIncomeId : 0,
                            ChallanId = chln.Challan_Id,
                            RegistrationId = chln.Rid,
                            ReceiptRefId = rcpt.VoucherNo,
                            ReceiptDate = rcpt.VoucherDate,
                            TransactionId = rcpt.SourceReferenceNo,
                            ReferenceId = rcpt.SourceReferenceNo,
                            TotalAmount = chln.TotalAmount, //rcpt.ChallanAmount,
                            DepartmentId = chln.Department_Id, //rcpt.DepartmentId,
                            Department = chln.DepartmentMaster.DepartmentName, //rcpt.DepartmentName,
                            SectorId = chln.Sector_Id, //rcpt.SectorId,
                            Sector = chln.Sector_Name, //rcpt.SectorName,
                            BlockId = chln.Block_Id, //rcpt.BlockId,
                            Block = chln.Block_Name, //rcpt.BlockName,
                            PlotNo = chln.Plot_No, //rcpt.PlotName,
                            PropertyNo = chln.Sector_Name + "/" + (string.IsNullOrEmpty(chln.Block_Name) ? "NA" : chln.Block_Name) + "-" + chln.Plot_No,
                            Applicant = chln.Allottee, //rcpt.ApplicantName,
                            Allottee = chln.Allottee, //rcpt.ApplicantName,
                            Address = chln.Address, //rcpt.ApplicantAddress,
                            Depositor = chln.Allottee,  //rcpt.DepositorName,
                            DepositDate = rcpt.DepositeDate,
                            ClearanceDate = rcpt.ClearanceDate,
                            GSTNo = chln.GST_No, //rcpt.GSTNo,
                            BankId = chln.Bank_Id, //rcpt.BankId,
                            BankCode = bank.Bank_BranchCode, //rcpt.BankCode,
                            BankName = bank.BankMaster.bankName,
                            BranchId = bank.branchId,
                            BranchName = bank.branchName,
                            VirtualAccountNo = chln.Account_Number,
                            BankAccountNumber = bank.accountNumber,
                            PaymentModeId = rcpt.PaymentReceiveTypeId,
                            PaymentMode = chln.PaymentMode.ToUpper(), //cnfg.ConfigValue,
                            Description = chext.Description, //rcpt.Description,
                            MobileNo = chln.Mobile_No,
                            Email = chln.Email,
                            PAN = chln.PAN,
                            ChallanDate = chln.Generate_Date,
                            AccountNo = chln.Account_Number,
                            IFSCCode = chln.IFSCCode,
                            ChallanTypeId = chln.ChallanTypeId,
                            ChallanType = chtype.ConfigValue,
                            OldChallanId = chln.OldChallanId,
                            FormNumber = chln.FormNumber,
                            ReceivedFrom = chln.ReceivedFrom,
                            ReceivedOrg = chln.ReceivedFromOrg,
                            ChequeNumber = chln.ChequeNumber,
                            ChequeDate = chln.ChequeDate,
                            FinancialYear = chln.FinancialYear,
                            StartDate = chln.StartDate,
                            EndDate = chln.EndDate,
                            DueDate = chln.DueDate,
                            PropertyTypeId = chln.PropertyTypeId,
                            HtmlContent = chln.Content,
                            DivisionId = chext.DivisionId,
                            Division = dvzn != null ? dvzn.DivisionName : "",
                            VendingZoneId = chext.VendingZoneId,
                            ControlNo = chext.ControlNo,
                            EventId = chext.EventId,
                            SchemeId = chext.SchemeId,
                            JalChallanId = chext.JalChallanId,
                            ConsumerNumber = chext.ConsumerNo,
                            ConnectionType = chext.Connection,
                            BillPeriod = chext.BillPeriod,
                            PipeSize = chext.PipeSize,
                            PaymentDueDate = chext.PaymentDueDate,
                            PropertyType = chln.Department_Id == 94 ? chext.PropertyType : "",
                            ReceiptStatus = rcpt.CanEditReceipt == false ? "CANCELLED" : "SUCCESS",
                            IsReceiptEditable = rcpt.CanEditReceipt,
                            UserRefId = _LoginUser.UserID
                        }).FirstOrDefault();
            if (data != null)
            {
                data.ReceiptTransactionList = (from rcpt in _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>()
                                               join rdtl in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>() on rcpt.Id equals rdtl.Challan_Master_Id
                                               join rhdn in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on rdtl.Head_Id equals rhdn.ReceiptId
                                               join rshd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>() on rdtl.Subhead_Id equals rshd.ReceiptId
                                               from cnfg in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(c => c.LedgerId == rshd.LedgerId).DefaultIfEmpty()
                                               from achd in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>().Where(a => a.AccountCategoryId == cnfg.AccountCategoryId).DefaultIfEmpty()
                                               where rcpt.Challan_Id.Trim() == model.ChallanId.Trim() && rdtl.Is_Active != false
                                               select new ReceiptChallanTransactionVM
                                               {
                                                   Id = rdtl.Id,
                                                   //ReceiptRefId = rcpt.ReceiptIncomeId,
                                                   AccountHeadId = rshd.LedgerId,
                                                   AccountHead = cnfg.LedgerName,
                                                   ReceiptHeadId = rdtl.Head_Id,
                                                   ReceiptHead = rhdn.ReceiptHead,
                                                   ReceiptSubHeadId = rshd.ReceiptId,
                                                   ReceiptSubHead = rshd.ReceiptHead,
                                                   LedgerId = rshd.LedgerId,
                                                   LedgerName = cnfg.LedgerName,
                                                   Amount = rdtl.Amount,
                                                   HeadAmount = rdtl.Amount,
                                                   CreditAmount = rdtl.Amount >= 0 ? rdtl.Amount : 0,
                                                   DebitAmount = rdtl.Amount < 0 ? (rdtl.Amount * (-1)) : 0,
                                                   ActionTypeId = 1
                                               }).ToList();
            }
            return data;
        }

        public DataSourceResult GetPendingChallanInfoAsDataSource(DataSourceRequest request, PendingChallanInfoVM model)
        {
            var list = (from pc in _fMSUnitOfWork.DbEntityContext.Set<PendingChallanInfo>()
                        where (model.FinancialYear == null || pc.FinancialYear == model.FinancialYear)
                        select new PendingChallanInfoVM
                        {
                            Id = pc.Id,
                            ChallanId = pc.ChallanId,
                            DepositDate = pc.DepositDate,
                            ClearanceDate = pc.ClearanceDate,
                            TotalAmount = pc.TotalAmount,
                            PaymentMode = pc.PaymentMode,
                            BankReferenceNo = pc.BankReferenceNo,
                            Applicant = pc.Applicant,
                            BankName = pc.BankName,
                            ReceiptDate = pc.ReceiptDate,
                            ReceiptRefNo = pc.ReceiptRefNo,
                            Description = pc.Description,
                            Remarks = pc.Remarks,
                            SourceReference = pc.SourceReference,
                            EntryDate = pc.EntryDate,
                            StatusId = pc.StatusId,
                            IsActive = pc.IsActive,
                            Narration = pc.Narration,
                            PayModeId = pc.PayModeId,
                            FinancialYear = pc.FinancialYear
                        });
            return list?.ToDataSourceResult(request);
        }

        public ResponseViewModel SavePendingChallanReceipt(List<PendingChallanInfoVM> list)
        {
            var _response = new ResponseViewModel();
            if (list != null && list.Count > 0)
            {
                foreach(var challan in list)
                {
                    var _receipt = GetReceiptChallanForUpdation(challan);
                    var prefix = "RI-" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture) + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
                    _receipt.VoucherNo = prefix + _receipt.ChallanNo;
                    _receipt.SourceReferenceNo = challan.BankReferenceNo;
                    _receipt.DepositeDate = challan.DepositDate;
                    _receipt.ClearanceDate = challan.ClearanceDate == null ? challan.DepositDate : challan.ClearanceDate;
                    _receipt.PaymentReceiveTypeId = challan.PayModeId;

                    _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Add(_receipt);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();

                    //update pending challan
                    var _PendingChallan = _fMSUnitOfWork.DbEntityContext.Set<PendingChallanInfo>().FirstOrDefault(x => x.ChallanId == challan.ChallanId);
                    _PendingChallan.ReceiptDate = _receipt.VoucherDate;
                    _PendingChallan.ReceiptRefNo = _receipt.VoucherNo;
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }
                _response.Status = "SUCCESS";
            }
            else
            {
                _response.Status = "FAILED";
                _response.Message = "Pending challans are updated already.";
            }
            return _response;
        }

        private ReceiptIncome GetReceiptChallanForUpdation(PendingChallanInfoVM model)
        {
            var receipt = new ReceiptIncome();
            var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.IsActive == true && f.IsCurrentFinancialYear == true);
            var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId.ToString() && r.CanEditReceipt);
            if (_ExReceipt == null)
            {
                var _challan = _fMSUnitOfWork.DbEntityContext.Set<ChallanMaster>().FirstOrDefault(c => c.Id == model.ChallanId);
                receipt.ChallanNo = model.ChallanId.ToString();
                receipt.VoucherDate = DateTime.Now;
                receipt.BankId = _challan.Bank_Id;
                receipt.BankCode = _challan.BranchMaster.Bank_BranchCode;
                receipt.BankName = _challan.BankMaster.bankName;
                receipt.PaymentReceivedViaTypeId = _challan.Branch_Id;
                receipt.ChallanAmount = _challan.TotalAmount;
                receipt.DepartmentId = _challan.Department_Id;
                receipt.DepartmentName = _challan.DepartmentMaster.DepartmentName;
                receipt.SectorId = _challan.Sector_Id;
                receipt.SectorName = _challan.Sector_Name;
                receipt.BlockId = _challan.Block_Id;
                receipt.BlockName = _challan.Block_Name;
                receipt.PlotName = _challan.Plot_No;
                receipt.RegId = _challan.Rid;
                receipt.GSTNo = _challan.GST_No;
                receipt.DepositorName = _challan.Allottee;
                receipt.ApplicantName = _challan.Allottee;
                receipt.ApplicantAddress = _challan.Address;
                receipt.FYCode = _FY.Id;
                receipt.FinancialYear = _FY.FYYearCode;
                receipt.CanEditReceipt = true;
                receipt.TypeInfo = _challan.PaymentMode;
                receipt.CreatedOn = DateTime.Now;
                receipt.CreatedBy = _LoginUser.UserID;

                var _translist = (from trans in _fMSUnitOfWork.DbEntityContext.Set<ChallanTran>()
                                  join rshd in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>() on trans.Subhead_Id equals rshd.ReceiptSubHeadId
                                  join lazr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>() on rshd.LedgerId equals lazr.LedgerId
                                  where trans.Challan_Master_Id.ToString() == receipt.ChallanNo
                                  select new ReceiptIncomeDetail
                                  {
                                      DepositHeadId = lazr.AccountCategoryId,
                                      SubDepositHeadId = lazr.LedgerId,
                                      LedgerId = lazr.LedgerId,
                                      TaxableAmount = trans.Amount,
                                      IsActive = true,
                                      ReceiptHeadId = trans.Head_Id,
                                      ReceiptSubheadId = trans.Subhead_Id,
                                      CGSTPayableAmount = 0,
                                      SGSTPayableAmount = 0,
                                      IGSTPayableAmount = 0,
                                      CreatedOn = DateTime.Now,
                                      CreatedBy = _LoginUser.UserID
                                  }).ToList();
                receipt.ReceiptIncomeDetails = _translist;
            }
            else
            {
                receipt.TypeInfo = "EXIST";
            }
            return receipt;
        }

        public ResponseViewModel SavePendingChallanInfo(PendingChallanInfoVM model)
        {
            var _resposne = new ResponseViewModel();
            var _ExChallan = _fMSUnitOfWork.DbEntityContext.Set<PendingChallanInfo>().FirstOrDefault(x => x.Id == model.Id);
            if(_ExChallan != null)
            {
                _ExChallan.ChallanId = model.ChallanId;
                _ExChallan.DepositDate = model.DepositDate;
                _ExChallan.ClearanceDate = model.ClearanceDate;
                _ExChallan.TotalAmount = model.TotalAmount;
                _ExChallan.PaymentMode = model.PaymentMode;
                _ExChallan.BankReferenceNo = model.BankReferenceNo;
                _ExChallan.Applicant = model.Applicant;
                _ExChallan.BankName = model.BankName;
                _ExChallan.ReceiptDate = model.ReceiptDate;
                _ExChallan.ReceiptRefNo = model.ReceiptRefNo;
                _ExChallan.Description = model.Description;
                _ExChallan.Remarks = model.Remarks;
                _ExChallan.SourceReference = model.SourceReference;
                _ExChallan.EntryDate = model.EntryDate;
                _ExChallan.StatusId = model.StatusId;
                _ExChallan.IsActive = model.IsActive;
                _ExChallan.Narration = model.Narration;
                _ExChallan.PayModeId = model.PayModeId;
                _ExChallan.FinancialYear = model.FinancialYear;

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                _resposne.Status = "SUCCESS";
                _resposne.Message = "Updated successfully.";
            }
            else
            {
                var _Challan = new PendingChallanInfo
                {
                    ChallanId = model.ChallanId,
                    DepositDate = model.DepositDate,
                    ClearanceDate = model.ClearanceDate,
                    TotalAmount = model.TotalAmount,
                    PaymentMode = model.PaymentMode,
                    BankReferenceNo = model.BankReferenceNo,
                    Applicant = model.Applicant,
                    BankName = model.BankName,
                    ReceiptDate = model.ReceiptDate,
                    ReceiptRefNo = model.ReceiptRefNo,
                    Description = model.Description,
                    Remarks = model.Remarks,
                    SourceReference = model.SourceReference,
                    EntryDate = model.EntryDate,
                    StatusId = model.StatusId,
                    IsActive = model.IsActive,
                    Narration = model.Narration,
                    PayModeId = model.PayModeId,
                    FinancialYear = model.FinancialYear
                };
                _fMSUnitOfWork.DbEntityContext.Set<PendingChallanInfo>().Add(_Challan);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                _resposne.Status = "SUCCESS";
                _resposne.Message = "Saved successfully.";
            }
            return _resposne;
        }

        public DemandDraftViewModel SavePendingDemandDraft(DemandDraftViewModel model)
        {
            var _ExDD = _fMSUnitOfWork.DbEntityContext.Set<Bank_DemandDraft>().FirstOrDefault(x => x.ChallanId == model.ChallanId);
            if(_ExDD.DDStatus.ToUpper() == "PENDING")
            {
                var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().FirstOrDefault(r => r.ChallanNo == model.ChallanId.Value.ToString());
                if (_ExReceipt != null)
                {
                    _ExDD.DDStatus = "Clear";
                    _ExDD.ClearanceDate = _ExReceipt.ClearanceDate;
                    _ExDD.ModifiedDate = DateTime.Now;
                    _ExDD.ModifiedBy = _LoginUser.UserID.ToString();
                }
                else
                {
                    var _pchallan = new PendingChallanInfoVM() { ChallanId = model.ChallanId};
                    var _receipt = GetReceiptChallanForUpdation(_pchallan);

                    var prefix = "RI-" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture) + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
                    _receipt.VoucherNo = prefix + _receipt.ChallanNo;
                    _receipt.SourceReferenceNo = _ExDD.DemandDraftNo;
                    _receipt.DepositeDate = _ExDD.Depositedate;
                    _receipt.ClearanceDate = _ExDD.Depositedate;
                    _receipt.PaymentReceiveTypeId = _ExDD.PaymentMode == "DD" ? 72 : 29;

                    _fMSUnitOfWork.DbEntityContext.Set<ReceiptIncome>().Add(_receipt);

                    _ExDD.DDStatus = "Clear";
                    _ExDD.ClearanceDate = _ExDD.Depositedate;
                    _ExDD.ModifiedDate = DateTime.Now;
                    _ExDD.ModifiedBy = _LoginUser.UserID.ToString();

                    _fMSUnitOfWork.DbEntityContext.SaveChanges();

                }
            }
            return model;
        }
    }
}
