using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.LMSModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Web.Mvc;
using AccountTransactionVM = NST.Noida.ERP.FMS.ViewModel.AccountTransactionVM;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class ReceiptController : BaseController
    {
        private ICommonService _commonService;
        private IReceiptService _receiptService { get; }
        private readonly string _AccruedRevenue = ConfigurationManager.AppSettings["AccruedRevenue"].ToString();

        public ReceiptController(ReceiptService receiptService, ISessionProvider sessionProvider, ICommonService commonService) : base(sessionProvider)
        {
            _receiptService = receiptService;
            _commonService = commonService;
        }

        public List<ReceiptViewDetailModelVM> GetDetailsByReferenceNumber(int referenceNumber)
        {
            var receiptIncome = new List<ReceiptViewDetailModelVM>();
            receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptDue>(xc => xc.RegId == referenceNumber && xc.ScheduleID == null).ToList();
            return receiptIncome;
        }


        public JsonResult GetDuesByRegistrationId(string ReferenceNumber)
        {
            var receiptDetailAddModel = new ReceiptDetailAddModelVM();
            int _referenceNumber = Convert.ToInt32(ReferenceNumber);
            var result = GetDetailsByReferenceNumber(_referenceNumber);
            //if (result != null)
            //{
            //return Json(receiptDetailAddModel, JsonRequestBehavior.AllowGet);
            //}
            var paymentschedule = new List<PaymentScheduleVM>();
            receiptDetailAddModel.SourceTypeId = "2";
            if (ReferenceNumber != string.Empty && ReferenceNumber != "")
            {
                int AllotteeId = Convert.ToInt32(ReferenceNumber);
                var data = _receiptService.GetDuesByRegistrationId(AllotteeId, 0, out paymentschedule, null, null);
                Session["PaymentSchedule"] = paymentschedule;
                return Json(data, JsonRequestBehavior.AllowGet);
            }

            return Json(receiptDetailAddModel, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Landing()
        {
            var ReceiptDetailModelVM = new ReceiptDetailModelVM();
            return View(ReceiptDetailModelVM);
        }

        // GET: Receipt
        public ActionResult Index()
        {
            var ReceiptDetailModelVM = new ReceiptDetailModelVM();

            return View(ReceiptDetailModelVM);
        }

        public ActionResult Search()
        {
            var ReceiptDetailModelVM = new ReceiptDetailModelVM();
            ////  var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptIncome>(xc => xc.ReceiptIncomeId > 0);
            //var test = _sessionProvider.SessionCurrentUserDetail.MenuMaster.Where(m => m.MenuId == 210).FirstOrDefault().IsWrite;
            return View(ReceiptDetailModelVM);
        }

        public ActionResult History(int id)
        {
            ViewBag.ReceiptIncomeId = id;
            //ReceiptViewDetailModelVM ReceiptDetailModelVM = GetReceiptDetail(id);
            ////ReceiptDetailModelVM.CanEditReceipt = false;
            ////ReceiptDetailModelVM.CanEditReceipt = true;
            ReceiptChallanViewModel model = new ReceiptChallanViewModel
            {
                ReceiptId = id
            };

            ReceiptChallanViewModel _RDVM = _receiptService.GetReceiptChallanDetialsByReceiptIncomeId(model);
            return View(_RDVM);
        }

        public ActionResult GetReceiptIncomes([DataSourceRequest] DataSourceRequest request)
        {
            var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptIncome>(xc => xc.ReceiptIncomeId > 1000);

            return Json(receiptIncome.ToDataSourceResult(request));
        }

        public JsonResult GetReceiptDetailsByRegistrationId(string RegistrationId)
        {
            var ReceiptDetailModelVM = new ReceiptDetailModelVM();
            return new JsonResult()
            {
                ContentEncoding = Encoding.Default,
                ContentType = "application/json",
                Data = ReceiptDetailModelVM,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = int.MaxValue
            };
        }

        public JsonResult GetReceiptDetails()
        {
            var ReceiptDetailModelVM = new ReceiptDetailModelVM();
            //var result = _ReceiptService.GetBankMasterDetail();
            ReceiptDetailModelVM.BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => xc.bankId > 0);//_ReceiptService.GetBankMasterDetail();
            ReceiptDetailModelVM.BankBranchNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId > 0);//_ReceiptService.GetBankBranchMasterDetail();
            ReceiptDetailModelVM.PaymentSourceListVM = _receiptService.GetAll<ConfigurationVM, Model.DbContextEntities.FMSEntityDataModel.Configuration>(xc => xc.ConfigType == "PaymentSource");

            if((int)_sessionProvider.SessionCurrentUserDetail.RoleId != FMSConstant.ADMIN_ROLE_ID)
            {
                var PIMSDepartmentListByUserId = _receiptService.GetAllPIMS<UmUserDepartmentTran, UmUserDepartmentTran>(x => x.UserRefId == _sessionProvider.SessionCurrentUserDetail.UserID && x.Status==true);
                var data = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
                ReceiptDetailModelVM.DepartmentListVM = data.Where(item => PIMSDepartmentListByUserId.Any(x => x.DepartmentId == item.PIMS_DepartmentId)).ToList();
            }
            else
            {
                ReceiptDetailModelVM.DepartmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
            }
           
            //ReceiptDetailModelVM.DepositorListVM = _receiptService.GetAll<PartyNameListVM, PartyMaster>(xc => xc.PartyId > 0);
            ReceiptDetailModelVM.SectorListVM = _receiptService.GetAllInfo<SectorListVM, SectorMst>();
            ReceiptDetailModelVM.BlockListVM = _receiptService.GetAllInfo<BlockListVM, BlockMst>();
            //return Json(ReceiptDetailModelVM, JsonRequestBehavior.AllowGet);
            return new JsonResult()
            {
                ContentEncoding = Encoding.Default,
                ContentType = "application/json",
                Data = ReceiptDetailModelVM,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = int.MaxValue
            };
        }

        public ActionResult GetReceiptPartyDetails([DataSourceRequest] DataSourceRequest request)
        {
            var dataPartyList = _receiptService.GetKendoGrid<PartyNameListVM, PartyMaster>();
            return Json(dataPartyList.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetExpensePartyDetails([DataSourceRequest] DataSourceRequest request)
        {
            var dataPartyList = _receiptService.GetAll<PartyMasterVM, PartyMaster>(x => x.IsActive == true && (x.PartyTypeId == FMSConstant.PARTY_TYPE_CONTRACTOR || x.PartyTypeId == FMSConstant.PARTY_TYPE_VENDOR));
            foreach (var item in dataPartyList)
            {
                item.PartyWithCode = !string.IsNullOrEmpty(item.PartyCode) ? item.PartyName + " - " + item.PartyCode : item.PartyName;
            }
            return Json(dataPartyList.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAllotteePartyDetails([DataSourceRequest] DataSourceRequest request)
        {
            var dataPartyList = _receiptService.GetAll<PartyMasterVM, PartyMaster>(x => x.IsActive == true && (x.PartyTypeId == FMSConstant.PARTY_TYPE_EMPLOYEE));
            return Json(dataPartyList.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult Party_ValueMapper(int[] values)
        {
            var indices = new List<int>();

            if (values != null && values.Any())
            {
                var index = 0;
                //var partyList = _receiptService.GetAll<PartyNameListVM, PartyMaster>().ToList();
                //var partyList = _receiptService.GetAll<PartyNameListVM, PartyMaster>();
                var partyList = _receiptService.GetAllAsIQueryable<PartyNameListVM, PartyMaster>();
                foreach (var order in partyList)
                {
                    if (values.Contains(order.PartyId))
                    {
                        indices.Add(index);
                    }

                    index += 1;
                }
            }

            return Json(indices, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategoryDetail()
        {
            var data = new ReceiptIncomeDetailModelVM();
            data.CategoryHead = _receiptService.GetAll<CategoryHeadVM, COACategoryMaster>(x => (int)x.AccountCategoryId > 0);

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetHeadDetail(int id = 0)
        {
            var data = new ReceiptIncomeDetailModelVM();
            //primart account = 3
            data.DepositHead = _receiptService.GetAll<ReceiptHeadVM, COALedgerDetail>(x => (int)x.AccountCategoryId == 1 && x.AccountTypeId == 3 && x.LedgerId == 1715); // _receiptService.GetAll<ReceiptHeadVM, RECIEPT_HEAD>(x => (int)x.RECIEPT_CODE >= 0);
                                                                                                                                                                         // data.DepositHead = _receiptService.GetAll<ReceiptHeadVM, COACategoryMaster>(x => (int)x.AccountCategoryId == AccountCategory.Assets || x.AccountCategoryId == AccountCategory.Revenue);
            data.SubDepositHead = _receiptService.GetAll<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(x => (int)x.RECEIPT_CODE >= 0);

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSubHeadDetail(int id, int ids = 0)
        {
            var data = new ReceiptIncomeDetailModelVM();
            //Intermediate Account                                = 4
            data.SubDepositHead = _receiptService.GetAll<ReceiptSubHeadVM, COALedgerDetail>(x => (int)x.AccountCategoryId == 1 && x.AccountTypeId == 4 && x.PrimaryAccountId == id);

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBankDetail(string id)
        {
            var data = new ReceiptPropDetailModelVM();


            var branchDetails = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.Bank_BranchCode == id && (bool)xc.IsActive).FirstOrDefault();
            if (branchDetails != null)
            {
                data.BankCodeId = branchDetails.BranchId.ToString();
                data.BankId = branchDetails.BankId.ToString();
            }


            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPropertyDetailTest(string id) // Replaced it for a better performance -- 15th july 2020 
        {
            var data = new ReceiptPropDetailModelVM();
            data.ChallanNo = id;
            data.SourceReferenceNo = null;
            //data.VoucherDate = DateTime.Now.ToString(FMSConstants.dateFormat);
            data.VoucherDate = DateTime.Now.ToString(FMSConstant.DD_MMM_YYYY);
            data.FieldDisabled = true;

            var receiptIncomes = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == id && xc.CanEditReceipt);
            if (receiptIncomes != null && receiptIncomes.Count() > 0)
            {
                data.ChallanExists = true;
                var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
                {
                    Path = Url.Action("History", "Receipt", new { id = receiptIncomes[0].ReceiptIncomeId }),
                    Query = null,
                };
                Uri uri = urlBuilder.Uri;
                string url = urlBuilder.ToString();
                data.Link = url;
            }
            else
            {
                int allocationID = 0;
                var challanMaster = _receiptService.GetAll<ChallanMaster, ChallanMaster>(x => x.Challan_Id == id);
                var ChalT = challanMaster[0].ChallanTrans.Where(c => c.Is_Active == true).ToList();
                if (challanMaster != null && challanMaster.Count() > 0)
                {
                    if (challanMaster[0].Rid != null)
                    {
                        allocationID = challanMaster[0].Rid.Value;
                    }
                    data.FieldDisabled = !(ChalT.Count() > 0);
                    data.ApplicantName = challanMaster[0].Allottee;
                    //  data.VoucherDate = challanMaster[0].Generate_Date.Value.ToShortDateString();
                    data.BankId = challanMaster[0].Bank_Id.Value.ToString();
                    data.BankCodeId = challanMaster[0].Branch_Id.Value.ToString();
                    if (!string.IsNullOrEmpty(data.BankCodeId))
                    {
                        var pBankId = Convert.ToInt32(data.BankId);
                        var bankDetails = _receiptService.GetAll<BankMaster, BankMaster>(xc => xc.bankId == pBankId).FirstOrDefault();
                        if (bankDetails != null)
                        {
                            var bankName = bankDetails.bankName.ToLowerInvariant();
                            var BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => xc.bankName.Contains(bankName) && xc.IsActive == true).FirstOrDefault();
                            if (BankNameListVM != null)
                            {
                                data.BankId = BankNameListVM.BankId.ToString();
                            }
                            else
                            {
                                BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => xc.bankId > 0).FirstOrDefault();
                                if (BankNameListVM != null)
                                {
                                    data.BankId = BankNameListVM.BankId.ToString();
                                }
                            }
                        }

                        var pBankCodeId = Convert.ToInt32(data.BankCodeId);
                        var bankCodeDetails = _receiptService.GetAll<BranchMaster, BranchMaster>(xc => xc.branchId == pBankCodeId).FirstOrDefault();
                        if (bankCodeDetails != null)
                        {
                            var bankCodeName = bankCodeDetails.branchName.ToLowerInvariant();
                            var BankCodeNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchName.Contains(bankCodeName) && xc.IsActive == true).FirstOrDefault();
                            if (BankCodeNameListVM != null)
                            {
                                data.BankCodeId = BankCodeNameListVM.BranchId.ToString();
                                data.PaymentReceivedViaTypeId = BankCodeNameListVM.Bank_BranchCode;
                            }
                            else
                            {
                                var pBankIds = Convert.ToInt32(data.BankId);
                                BankCodeNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId > 0 && xc.bankId == pBankIds).FirstOrDefault();
                                if (BankCodeNameListVM != null)
                                {
                                    data.BankCodeId = BankCodeNameListVM.BranchId.ToString();
                                    data.PaymentReceivedViaTypeId = BankCodeNameListVM.Bank_BranchCode;
                                }
                            }
                        }


                        //var code = Convert.ToInt32(data.BankCodeId);
                        //var branchDetails = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId == code).FirstOrDefault();
                        //if (branchDetails != null)
                        //{
                        //    data.PaymentReceivedViaTypeId = branchDetails.Bank_BranchCode;
                        //}
                    }

                    if (ChalT != null && ChalT.Count() > 0)
                    {
                        var HeadDetailVMs = new List<ReceiptIncomeDetailAddModelVM>();
                        var SubDepositHeads = _receiptService.GetAll<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(x => (int)x.RECEIPT_CODE >= 0);
                        decimal cAmount = decimal.Zero;
                        foreach (var item in ChalT)
                        {

                            var Sub_LedgerId = _receiptService.GetByOptions<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).AccruedLedgerId;
                            var LedgerDetails = _receiptService.GetByOptions<COALedgerDetailVM, COALedgerDetail>(m => m.LedgerId == Sub_LedgerId);
                            int? Primary_LedgerId = 0, Head_LedgerId = 0;
                            if (LedgerDetails != null)
                            {
                                Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                                Head_LedgerId = LedgerDetails.AccountCategoryId;
                            }
                            var HeadDetailVM = new ReceiptIncomeDetailAddModelVM
                            {
                                DepositHeadId = Head_LedgerId,
                                PrimaryHeadId = Primary_LedgerId,
                                SubDepositHeadId = Sub_LedgerId,
                                TaxableAmount = item.Amount,
                                SGSTPayableAmount = decimal.Zero,
                                CGSTPayableAmount = decimal.Zero
                            };

                            cAmount = cAmount + item.Amount.Value;
                            if (SubDepositHeads != null && SubDepositHeads.Count() > 0)
                            {
                                var SubDepositHeadText = SubDepositHeads.Where(xc => xc.RECEIPT_SUBHEAD_ID == item.Subhead_Id).FirstOrDefault();
                                if (SubDepositHeadText != null && !string.IsNullOrEmpty(SubDepositHeadText.RECEIPT_SUB_HEAD1))
                                {
                                    HeadDetailVM.SubDepositHeadText = SubDepositHeadText.RECEIPT_SUB_HEAD1;
                                }
                            }
                            HeadDetailVMs.Add(HeadDetailVM);
                        }
                        data.HeadDetailVMs = HeadDetailVMs;
                        data.ChallanAmount = cAmount.ToString();
                    }
                }
                data.RegistrationId = allocationID.ToString();
                var DepartmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
                if (allocationID == 0)
                {
                    if (challanMaster != null && challanMaster.Count() > 0)
                    {
                        var propertyDetails = challanMaster[0];
                        var sectors = _receiptService.GetAllInfo<SectorMst, SectorMst>(x => (int)x.sectorId == (int)propertyDetails.Sector_Id).FirstOrDefault();
                        var blocks = _receiptService.GetAllInfo<BlockMst, BlockMst>(x => (int)x.blockId == (int)propertyDetails.Block_Id).FirstOrDefault();
                        data.Sector = sectors.sectorId.ToString();
                        data.Block = blocks.blockId.ToString();
                        data.PlotNo = propertyDetails.Plot_No;
                        data.RegistrationId = null;
                        data.GSTNo = propertyDetails.GST_No == null ? propertyDetails.PAN : propertyDetails.GST_No;
                        data.ApplicantName = propertyDetails.Allottee;
                        data.Address = propertyDetails.Address;
                        var departId = propertyDetails.Department_Id;
                        var departments = _receiptService.GetAllInfo<DepartmentMst, DepartmentMst>(x => (int)x.departmentId == departId).FirstOrDefault();
                        if (departments != null)
                        {
                            data.DepartmentId = GetDepartmentId(departments.departmentName, DepartmentListVM);
                        }
                    }
                }

                var propertyDetail = _receiptService.GetAllInfo<AllotmentMaster, AllotmentMaster>(x => (int)x.rid == allocationID);
                if (propertyDetail != null && propertyDetail.Count() > 0 && challanMaster[0].Department_Id!=90)
                {
                    //var ledgerDetails = _receiptService.GetAllInfo<Challan_ApplicationDetails_COA, Challan_ApplicationDetails_COA>(x => x.applicationId == allocationID);
                    //if (ledgerDetails != null && ledgerDetails.Count() > 0)
                    //{
                    //    data.LedgerId = ledgerDetails[0].ledgerId.Value;
                    //}
                    var applicationDetail = _receiptService.GetAllInfo<ApplicationDetail, ApplicationDetail>(x => (int)x.registrationId == allocationID);
                    if (applicationDetail != null && applicationDetail.Count() > 0)
                    {
                        var allotteDetail = applicationDetail[0];
                        data.Address = allotteDetail.tCorrespondanceAdd;
                        if (!string.IsNullOrEmpty(allotteDetail.tCorrespondanceAdd))
                        {
                            data.Address = allotteDetail.tCorrespondanceAdd;
                        }
                        else
                        {
                            data.Address = allotteDetail.tPermanentAdd;
                        }
                        if (allotteDetail != null)
                        {
                            data.ApplicantName = allotteDetail.tFirstName;

                            if (!string.IsNullOrEmpty(allotteDetail.tMiddleName))
                            {
                                data.ApplicantName += " " + allotteDetail.tMiddleName;
                            }
                            if (!string.IsNullOrEmpty(allotteDetail.tLastName))
                            {
                                data.ApplicantName += " " + allotteDetail.tLastName;
                            }
                        }


                        data.GSTNo = challanMaster[0].GST_No; //allotteDetail.tPan == null ? allotteDetail.pan : allotteDetail.tPan;
                        //data.DepartmentId = GetDepartmentId(propertyDetail[0].DepartmentMst.departmentName, DepartmentListVM);
                    }
                    var propId = propertyDetail[0].propertyId;
                    var schemePropTrans = _receiptService.GetAllInfo<SchemePropTran, SchemePropTran>(x => (int)x.propertyId == propId);
                    if (schemePropTrans != null && schemePropTrans.Count() > 0)
                    {
                        // var schemePropTrans = propertyDetail[0].SchemeMst.SchemePropTrans.Where(x => (int)x.propertyId == propertyDetail[0].propertyId).FirstOrDefault();
                        data.Sector = schemePropTrans[0].SectorMst.sectorId.ToString();
                        data.Block = schemePropTrans[0].BlockMst.blockId.ToString();
                        data.PlotNo = schemePropTrans[0].propertyNo;
                        data.DepartmentId = GetDepartmentId(schemePropTrans[0].DepartmentMst.departmentName, DepartmentListVM);
                    }
                }
                else
                {
                    var property = _receiptService.GetAll<AllocationPropertyRent, AllocationPropertyRent>(x => (int)x.AllocationID == allocationID);
                    if (property != null && property.Count() > 0)
                    {
                        if (property[0].PropertyAllocation != null && property[0].PropertyAllocation.AllotteDetail != null)
                        {
                            var allotteDetail = property[0].PropertyAllocation.AllotteDetail;
                            data.Address = challanMaster[0].Address; //allotteDetail.CorrespondenceAddraess;
                            if (!string.IsNullOrEmpty(allotteDetail.CorrespondenceAddraess))
                            {
                                data.Address = allotteDetail.CorrespondenceAddraess;
                            }
                            else
                            {
                                data.Address = allotteDetail.PermamentAddress;
                            }
                            data.ApplicantName = allotteDetail.FirstName;
                            if (!string.IsNullOrEmpty(allotteDetail.MiddleName))
                            {
                                data.ApplicantName += " " + allotteDetail.MiddleName;
                            }
                            if (!string.IsNullOrEmpty(allotteDetail.LastName))
                            {
                                data.ApplicantName += " " + allotteDetail.LastName;
                            }
                            data.GSTNo = challanMaster[0].GST_No; //allotteDetail.TANNumber;
                        }
                        if (property[0].PropertyMaster != null && property[0].PropertyMaster.PlotNo != null)
                        {
                            data.PlotNo = property[0].PropertyMaster.PlotNo;
                        }
                        //if (property[0].PropertyMaster != null && property[0].PropertyMaster.PropertyDetail1 != null && property[0].PropertyMaster.PropertyDetail1.Count() > 0)
                        if (property[0].PropertyMaster != null && property[0].PropertyMaster.PropertyDetails != null && property[0].PropertyMaster.PropertyDetails.Count() > 0)
                        {
                            //var propertyDetails = property[0].PropertyMaster.PropertyDetail1.FirstOrDefault();
                            var propertyDetails = property[0].PropertyMaster.PropertyDetails.FirstOrDefault();
                            var sectors = _receiptService.GetAll<Sector, Sector>(x => (int)x.SectorId == (int)propertyDetails.SectorID).FirstOrDefault();
                            var blocks = _receiptService.GetAll<Block, Block>(x => (int)x.BlockId == (int)propertyDetails.BlockID).FirstOrDefault();
                            data.Sector = sectors == null ? "NA" : sectors.SectorName;
                            data.Block = blocks == null ? "NA" : blocks.BlockName;
                            data.SectorT = data.Sector;
                            data.BlockT = data.Block;
                            data.DepartmentId = challanMaster[0].Department_Id.ToString();
                        }
                    }
                }

                if (!string.IsNullOrEmpty(data.Sector) && challanMaster[0].Department_Id != 90)
                {
                    var SectorListVM = _receiptService.GetAllInfo<SectorListVM, SectorMst>();
                    if (SectorListVM != null && SectorListVM.Count() > 0)
                    {
                        var sector = data.Sector == "NA" ? 211 : Convert.ToInt32(data.Sector);
                        var objSect = SectorListVM.Where(xc => xc.SectorId == sector).FirstOrDefault();
                        if (objSect != null)
                        {
                            data.SectorT = objSect.SectorName;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(data.Block) && challanMaster[0].Department_Id != 90)
                {
                    var BlockListVM = _receiptService.GetAllInfo<BlockListVM, BlockMst>();
                    if (BlockListVM != null && BlockListVM.Count() > 0)
                    {
                        var block = data.Block == "NA" ? 14 : Convert.ToInt32(data.Block);
                        var objSect = BlockListVM.Where(xc => xc.BlockId == block).FirstOrDefault();
                        if (objSect != null)
                        {
                            data.BlockT = objSect.BlockName;
                        }
                    }
                }
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPropertyDetailTemp(string id,string type)
        {
            var data = new ReceiptPropDetailModelVM();
            if (type == "ERP Challan")
            {
                data.ChallanNo = id;
                data.ChallanType = "ERP Challan";
            }
            else
            {
                data.ChallanNo = _receiptService.GetAll<ChallanMaster, ChallanMaster>(x => x.OldChallanId == id).FirstOrDefault().Challan_Id;
                data.OldChallanNo = id;
                id = data.ChallanNo;
                data.ChallanType = "PIMS Challan";
                data.NewChallanNo = data.ChallanNo;
            }
            data.SourceReferenceNo = null;
            //data.VoucherDate = DateTime.Now.ToString(FMSConstants.dateFormat);
            data.VoucherDate = DateTime.Now.ToString(FMSConstant.DD_MM_YYYY);
            data.FieldDisabled = true;

            var receiptIncomes = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == id && xc.CanEditReceipt);
            if (receiptIncomes != null && receiptIncomes.Count() > 0)
            {
                data.ChallanNo = type == "PIMS Challan" ? data.OldChallanNo : data.ChallanNo;
                data.ChallanExists = true;
                var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
                {
                    Path = Url.Action("History", "Receipt", new { id = receiptIncomes[0].ReceiptIncomeId }),
                    Query = null,
                };
                Uri uri = urlBuilder.Uri;
                string url = urlBuilder.ToString();
                data.Link = url;
            }
            else
            {
                int allocationID = 0;
                //var chall = _receiptService.GetAll<ChallanMaster, ChallanMaster>();
                var challanMaster = _receiptService.GetAll<ChallanMaster, ChallanMaster>(x => x.Challan_Id == id);
                var ChalT = challanMaster[0].ChallanTrans.Where(c => c.Is_Active == true).ToList();
                if (challanMaster != null && challanMaster.Count() > 0)
                {
                    data.BankId = challanMaster[0].Bank_Id.Value.ToString();
                    data.BankCodeId = challanMaster[0].Branch_Id.Value.ToString();
                    if (!string.IsNullOrEmpty(data.BankCodeId))
                    {
                        var pBankId = Convert.ToInt32(data.BankId);
                        var bankDetails = _receiptService.GetAll<BankMaster, BankMaster>(xc => xc.bankId == pBankId).FirstOrDefault();
                        if (bankDetails != null)
                        {
                            var bankName = bankDetails.bankName.ToLowerInvariant();
                            var BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => xc.bankName.Contains(bankName) && xc.IsActive == true).FirstOrDefault();
                            if (BankNameListVM != null)
                            {
                                data.BankId = BankNameListVM.BankId.ToString();
                            }
                            else
                            {
                                BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => xc.bankId > 0).FirstOrDefault();
                                if (BankNameListVM != null)
                                {
                                    data.BankId = BankNameListVM.BankId.ToString();
                                }
                            }
                        }

                        var pBankCodeId = Convert.ToInt32(data.BankCodeId);
                        var bankCodeDetails = _receiptService.GetAll<BranchMaster, BranchMaster>(xc => xc.branchId == pBankCodeId).FirstOrDefault();
                        if (bankCodeDetails != null)
                        {
                            data.BankCodeId = bankCodeDetails.branchId.ToString();
                            data.PaymentReceivedViaTypeId = bankCodeDetails.Bank_BranchCode;
                        }
                        //if (bankCodeDetails != null)
                        //{
                        //    var bankCodeName = bankCodeDetails.branchName.ToLowerInvariant();
                        //    var BankCodeNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchName.Contains(bankCodeName) && xc.IsActive == true).FirstOrDefault();
                        //    if (BankCodeNameListVM != null)
                        //    {
                        //        data.BankCodeId = BankCodeNameListVM.BranchId.ToString();
                        //        data.PaymentReceivedViaTypeId = BankCodeNameListVM.Bank_BranchCode;
                        //    }
                        //    else
                        //    {
                        //        var pBankIds = Convert.ToInt32(data.BankId);
                        //        BankCodeNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId > 0 && xc.bankId == pBankIds).FirstOrDefault();
                        //        if (BankCodeNameListVM != null)
                        //        {
                        //            data.BankCodeId = BankCodeNameListVM.BranchId.ToString();
                        //            data.PaymentReceivedViaTypeId = BankCodeNameListVM.Bank_BranchCode;
                        //        }
                        //    }
                        //}

                    }
                    if (ChalT != null && ChalT.Count() > 0)
                    {
                        var HeadDetailVMs = new List<ReceiptIncomeDetailAddModelVM>();
                        var SubDepositHeads = _receiptService.GetAll<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(x => (int)x.RECEIPT_CODE >= 0);
                        decimal cAmount = decimal.Zero;
                        foreach (var item in ChalT)
                        {

                            var Sub_LedgerId = _receiptService.GetByOptions<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).AccruedLedgerId;
                            var LedgerDetails = _receiptService.GetByOptions<COALedgerDetailVM, COALedgerDetail>(m => m.LedgerId == Sub_LedgerId);
                            int? Primary_LedgerId = 0, Head_LedgerId = 0;
                            if (LedgerDetails != null)
                            {
                                Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                                Head_LedgerId = LedgerDetails.AccountCategoryId;
                            }
                            var HeadDetailVM = new ReceiptIncomeDetailAddModelVM
                            {
                                DepositHeadId = Head_LedgerId,
                                PrimaryHeadId = Primary_LedgerId,
                                SubDepositHeadId = Sub_LedgerId,
                                TaxableAmount = item.Amount,
                                SGSTPayableAmount = decimal.Zero,
                                CGSTPayableAmount = decimal.Zero,
                                PimsReceiptHeadId = item.Head_Id,
                                PimsReceiptSubHeadId = item.Subhead_Id
                            };

                            cAmount = cAmount + item.Amount.Value;
                            if (SubDepositHeads != null && SubDepositHeads.Count() > 0)
                            {
                                var SubDepositHeadText = SubDepositHeads.Where(xc => xc.RECEIPT_SUBHEAD_ID == item.Subhead_Id).FirstOrDefault();
                                if (SubDepositHeadText != null && !string.IsNullOrEmpty(SubDepositHeadText.RECEIPT_SUB_HEAD1))
                                {
                                    HeadDetailVM.SubDepositHeadText = SubDepositHeadText.RECEIPT_SUB_HEAD1;
                                }
                            }
                            HeadDetailVMs.Add(HeadDetailVM);
                        }
                        data.HeadDetailVMs = HeadDetailVMs;
                        data.ChallanAmount = cAmount.ToString();
                    }

                    //challan Details
                    data.RegistrationId = challanMaster[0].Rid.ToString();
                    var DepartmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
                    data.ApplicantName = challanMaster[0].Allottee;
                    data.Address = challanMaster[0].Address;

                    if (challanMaster[0].Department_Id == 101)
                    {
                        data.DepartmentId = "90";
                    }
                    else if (challanMaster[0].Department_Id == 98)
                    {
                        data.DepartmentId = "6";
                    }
                    else if (challanMaster[0].Department_Id == 99)
                    {
                        data.DepartmentId = "2";
                    }
                    else if (challanMaster[0].Department_Id == 100)
                    {
                        data.DepartmentId = "1";
                    }
                    else if (challanMaster[0].Department_Id == 102)
                    {
                        data.DepartmentId = "90";
                    }
                    else
                    {
                        data.DepartmentId = challanMaster[0].Department_Id.ToString();
                    }

                    data.Sector = challanMaster[0].Sector_Id.ToString();
                    data.SectorT = challanMaster[0].Sector_Name;
                    data.Block = challanMaster[0].Block_Id.ToString();
                    data.BlockT = challanMaster[0].Block_Name;
                    data.PlotNo = challanMaster[0].Plot_No;
                    data.GSTNo = challanMaster[0].GST_No;
                    data.ChallanNo = type == "PIMS Challan" ? data.OldChallanNo : data.ChallanNo;
                    data.NewChallanNo = id;
                }
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        //new receipt
        public JsonResult GetPropertyDetail(string id)
        {
            ReceiptIncomeViewModel model = _receiptService.GetChallanInformationForReceipt(id);   
            if(model.IsReceiptExist == true)
            {
                var _ExReceipt = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == id && xc.CanEditReceipt).FirstOrDefault();
                var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
                {
                    Path = Url.Action("History", "Receipt", new { id = _ExReceipt.ReceiptIncomeId }),
                    Query = null,
                };
                Uri uri = urlBuilder.Uri;
                string url = urlBuilder.ToString();
                model.Hyperlink = url;
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetChallanDetailForReceipt(string id, string type)
        {
            var data = new ChallanReceiptIncomeVM();
            if (string.IsNullOrEmpty(id))
            {
                // to do
            }
            else
            {
                data.ChallanNo = id;
                data.SourceTypeId = 2;
                data.VoucherDate = DateTime.Now;

                var _ExReceipt = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == id && xc.CanEditReceipt).FirstOrDefault();
                if (_ExReceipt != null)
                {
                    data.ChallanNo = data.ChallanNo;
                    data.CanEditReceipt = true;
                    var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
                    {
                        Path = Url.Action("History", "Receipt", new { id = _ExReceipt.ReceiptIncomeId }),
                        Query = null,
                    };
                    Uri uri = urlBuilder.Uri;
                    string url = urlBuilder.ToString();
                    data.SourceReferenceNo = url;
                }
                else
                {
                    var _ExChallan = _receiptService.GetAll<ChallanMaster, ChallanMaster>(x => x.Challan_Id == id).FirstOrDefault();
                    var _ExTransactionList = _ExChallan.ChallanTrans.Where(c => c.Is_Active == true).ToList();
                    if (_ExChallan != null && _ExTransactionList != null && _ExTransactionList.Count() > 0)
                    {
                        data.BankId = _ExChallan.Bank_Id;
                        data.BankName = _ExChallan.BankMaster.bankName;
                        data.PaymentReceivedViaTypeId = _ExChallan.Branch_Id;
                        data.BankCode = _ExChallan.BranchMaster.Bank_BranchCode;
                        data.RegId = _ExChallan.Rid;
                        data.DepartmentId = _ExChallan.Department_Id;
                        data.DepartmentName = _ExChallan.DepartmentMaster.DepartmentName;
                        data.ApplicantName = _ExChallan.Allottee;
                        data.ApplicantAddress = _ExChallan.Address;
                        data.DepositorName = _ExChallan.Allottee;
                        data.SectorId = _ExChallan.Sector_Id;
                        data.SectorName = _ExChallan.Sector_Name;
                        data.BlockId = _ExChallan.Block_Id;
                        data.BlockName = _ExChallan.Block_Name;
                        data.PlotName = _ExChallan.Plot_No;
                        data.GSTNo = _ExChallan.GST_No;
                        data.FinancialYear = _ExChallan.FinancialYear;
                        data.Description = "CENTRAL ACCOUNT";

                        var _ReceiptTransactionList = new List<ChallanReceiptIncomeDetailVM>();
                        var _ReceiptHeadList = _receiptService.GetAll<ReceiptSubHeadMstVM, ReceiptSubHeadMst>(x => (int)x.ReceiptRefId >= 0 && x.IsActive == true);
                        decimal cAmount = decimal.Zero;
                        foreach (var item in _ExTransactionList)
                        {
                            var _Receipt = _ReceiptHeadList.FirstOrDefault(x => x.ReceiptSubHeadId == item.Subhead_Id);
                            var _ReceiptType = _receiptService.GetByOptions<ReceiptHeadMstVM, ReceiptHeadMst>(m => m.ReceiptId == item.Head_Id && m.IsActive==true);
                            //var rsh_LedgerId = _receiptService.GetByOptions<ReceiptSubHeadMstVM, ReceiptSubHeadMst>(m => m.ReceiptSubHeadId == item.Subhead_Id).LedgerId;
                            //var _LedgerDetails = _receiptService.GetByOptions<COALedgerDetailVM, COALedgerDetail>(m => m.LedgerId == rsh_LedgerId);
                            var _Ledger = _receiptService.GetByOptions<COALedgerDetailVM, COALedgerDetail>(m => m.LedgerId == _Receipt.LedgerId);
                            var _Transaction = new ChallanReceiptIncomeDetailVM
                            {
                                DepositHeadId = _Ledger.AccountCategoryId,
                                PrimaryAccountId = _Ledger.PrimaryAccountId,
                                SubDepositHeadId = _Receipt.LedgerId,
                                DepositSubHead = _Ledger.LedgerName,
                                LedgerId = _Receipt.LedgerId,
                                LedgerName = _Ledger.LedgerName,
                                TaxableAmount = item.Amount,
                                SGSTPayableAmount = decimal.Zero,
                                CGSTPayableAmount = decimal.Zero,
                                IGSTPayableAmount = decimal.Zero,
                                ReceiptHeadId = item.Head_Id,
                                ReceiptHead = _ReceiptType.ReceiptHead,
                                ReceiptSubheadId = item.Subhead_Id,
                                ReceiptSubhead = _Receipt.ReceiptSubHead
                            };

                            cAmount = cAmount + item.Amount.Value;

                            _ReceiptTransactionList.Add(_Transaction);
                        }
                        data.ReceiptIncomeDetails = _ReceiptTransactionList;
                        data.ChallanAmount = cAmount;
                    }
                }
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #region Cancel Receipt
        public ActionResult Cancel(int id)
        {
            ReceiptViewDetailModelVM ReceiptDetailModelVM = GetReceiptDetail(id);
            return View("History", ReceiptDetailModelVM);
        }

        [HttpPost]
        public JsonResult CancelReceipt(int id)
        {
            // ReceiptViewDetailModelVM ReceiptDetailModelVM = GetReceiptDetail(id);
            var dataResult = _receiptService.UpdateReceipt(id, _sessionProvider.SessionCurrentUserDetail.UserID);

            var _Info = new ERPActionInformationVM
            {
                ActionType = "ReceiptCancellation",
                ActionName = "CancelReceipt",
                ControllerName = "Receipt",
                Description = "Receipt Cancelled Manually",
                ReferenceId = dataResult.ReceiptIncomeId,
                ReferenceNo = dataResult.VoucherNo
            };

            var sinfo = _commonService.SaveERPActionInformation(_Info);

            return Json(dataResult);
        }

        #endregion

        #region Save Receipt
        
        [HttpPost]
        public JsonResult SaveReceiptData(ReceiptIncomeModel model)
        {
            if (model != null)
            {
                var _ExReceipt = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == model.ChallanNo && xc.CanEditReceipt).FirstOrDefault();
                if (_ExReceipt != null)
                {
                    var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
                    {
                        Path = Url.Action("History", "Receipt", new { id = _ExReceipt.ReceiptIncomeId }),
                        Query = null,
                    };
                    Uri uri = urlBuilder.Uri;
                    string url = urlBuilder.ToString();
                    //model.Hyperlink = url;
                    //model.IsReceiptExist = true;
                }
                else
                {
                    var dataResult = _receiptService.AddReceiptIncome(model, _sessionProvider.SessionCurrentUserDetail.UserID);

                    var _Info = new ERPActionInformationVM
                    {
                        ActionType = "ReceiptCreation",
                        ActionName = "SaveReceiptData",
                        ControllerName = "Receipt",
                        Description = "Receipt Created Manually",
                        ReferenceId = dataResult.ReceiptIncomeId,
                        ReferenceNo = dataResult.VoucherNo
                    };

                    var sinfo = _commonService.SaveERPActionInformation(_Info);
                }
            }
          
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ReadReceiptIncomeAsDataSource([DataSourceRequest] DataSourceRequest request, ReceiptIncomeVVM model)
        {
            //var receiptIncome = _receiptService.GetKendoGrid<ReceiptViewDetailModelVM, ReceiptIncome>(xc => xc.ReceiptIncomeId > 0);
            //var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptIncome>(xc => xc.ReceiptIncomeId > 0);
            DataSourceResult receiptIncome = _receiptService.GetReceiptIncomeAsDataSource(request, model);
            return Json(receiptIncome, JsonRequestBehavior.AllowGet);
            //return Json(receiptIncome.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SearchReceiptData(ReceiptDetailAddModelVM searchModel, [DataSourceRequest] DataSourceRequest request)
        {
            var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptIncome>(xc => xc.ReceiptIncomeId > 0);
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.VoucherNo))
            {
                receiptIncome = receiptIncome.Where(xc => xc.VoucherNo != null && xc.VoucherNo.Contains(searchModel.VoucherNo)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.BankId))
            {
                receiptIncome = receiptIncome.Where(xc => xc.BankId != null && xc.BankId.Contains(searchModel.BankId)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.BankCodeId))
            {
                receiptIncome = receiptIncome.Where(xc => xc.BankCode != null && xc.BankCode.Contains(searchModel.BankCodeId)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.ChallanNo))
            {
                receiptIncome = receiptIncome.Where(xc => xc.ChallanNo != null && xc.ChallanNo.Contains(searchModel.ChallanNo)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.ChallanAmount))
            {
                receiptIncome = receiptIncome.Where(xc => xc.ChallanAmount != null && xc.ChallanAmount.Contains(searchModel.ChallanAmount)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.PaymentReceivedViaTypeId))
            {
                receiptIncome = receiptIncome.Where(xc => xc.PaymentReceivedViaTypeId != null && xc.PaymentReceivedViaTypeId.Contains(searchModel.PaymentReceivedViaTypeId)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.Description))
            {
                receiptIncome = receiptIncome.Where(xc => xc.Description != null && xc.Description.Contains(searchModel.Description)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.DepartmentId))
            {
                receiptIncome = receiptIncome.Where(xc => xc.DepartmentId != null && xc.DepartmentId.Contains(searchModel.DepartmentId)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.PartyId))
            {
                var depositorListVM = _receiptService.GetAll<PartyNameListVM, PartyMaster>();
                var depositorList = depositorListVM.Where(xv => xv.PartyId == Convert.ToInt32(searchModel.PartyId)).FirstOrDefault();
                receiptIncome = receiptIncome.Where(xc => xc.DepositorName != null && xc.DepositorName.Contains(depositorList.PartyName)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.VoucherDate))
            {
                var VoucherDate = Convert.ToDateTime(searchModel.VoucherDate).ToShortDateString();
                receiptIncome = receiptIncome.Where(xc => xc.VoucherDate != null && xc.VoucherDate.Contains(VoucherDate)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.DepositeDate))
            {
                var DepositeDate = Convert.ToDateTime(searchModel.DepositeDate).ToShortDateString();
                receiptIncome = receiptIncome.Where(xc => xc.DepositeDate != null && xc.DepositeDate.Contains(DepositeDate)).ToList();
            }
            if (receiptIncome.Count() > 0)
            {
                foreach (var item in receiptIncome)
                {
                    item.VoucherDate = Convert.ToDateTime(item.VoucherDate).ToString(FMSConstant.DD_MMM_YYYY);
                    item.DepositeDate = Convert.ToDateTime(item.DepositeDate).ToString(FMSConstant.DD_MMM_YYYY);
                    item.ClearanceDate = Convert.ToDateTime(item.ClearanceDate).ToString(FMSConstant.DD_MMM_YYYY);
                }

                receiptIncome = receiptIncome.OrderByDescending(xc => xc.ReceiptIncomeId).ToList();
                //receiptIncome = receiptIncome.OrderByDescending(xc => xc.ReceiptIncomeId);
            }

            //DataSourceResult result = receiptIncome.ToDataSourceResult(request);
            //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            //jsonResult.MaxJsonLength = int.MaxValue;


            return new JsonResult()
            {
                ContentEncoding = Encoding.Default,
                ContentType = "application/json",
                Data = receiptIncome,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = int.MaxValue
            };


            //return Json(receiptIncome);
        }
        #endregion

        #region Private Method
        public string GetDepartmentId(string sourceDepartmentName, List<DepartmentMasterVM> destDepartList)
        {
            string result = "0";
            if (destDepartList != null && destDepartList.Count() > 0)
            {
                sourceDepartmentName = sourceDepartmentName.ToUpper();
                var results = destDepartList.Where(xv => xv.DepartmentName.ToUpper() == sourceDepartmentName).FirstOrDefault();
                if (results != null)
                {
                    result = results.DepartmentId.ToString();
                }
            }

            return result;
        }
        
        private ReceiptViewDetailModelVM GetReceiptDetail(int id)
        {
            var ReceiptDetailModelVM = new ReceiptViewDetailModelVM();
            var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptIncome>(xc => xc.ReceiptIncomeId == id);
            if (receiptIncome != null || receiptIncome.Count() > 0)
            {
                ReceiptDetailModelVM = receiptIncome[0];
                //added on 9th Oct 2020

                if (ReceiptDetailModelVM.PaymentReceiveTypeId != null && ReceiptDetailModelVM.PaymentReceiveTypeId>0)
                {
                    var config = _receiptService.GetAll<ConfigurationVM,Model.DbContextEntities.FMSEntityDataModel.Configuration>(xc => xc.ConfigurationId== ReceiptDetailModelVM.PaymentReceiveTypeId).FirstOrDefault();
                    ReceiptDetailModelVM.PaymentMode = config.ConfigText;
                }
                var challanMst = _receiptService.GetAll<ChallanMaster, ChallanMaster>(xc => xc.Challan_Id == ReceiptDetailModelVM.ChallanNo).FirstOrDefault();
                if(challanMst != null)
                {
                    ReceiptDetailModelVM.OldChallanId = !string.IsNullOrEmpty(challanMst.OldChallanId) ? challanMst.OldChallanId : string.Empty;
                    ReceiptDetailModelVM.IsPimsChallan = !string.IsNullOrEmpty(challanMst.OldChallanId) ? true : false;
                    //ReceiptDetailModelVM.SubDepartmentName= challanMst.CategoryTypeId!=null ? _receiptService.GetAll<WorkCircleMasterVM, WorkCircleMaster_PMS>(xc => xc.WorkCircleCode == challanMst.CategoryTypeId).FirstOrDefault().WorkCircle : string.Empty;
                    ReceiptDetailModelVM.SubDepartmentName = challanMst.CategoryTypeId != null ? _receiptService.GetAll<DivisionMasterVM, DivisionMaster>(xc => xc.DivisionId == challanMst.CategoryTypeId).FirstOrDefault().DivisionName : string.Empty;
                }

                ReceiptDetailModelVM.DepositeDate = Convert.ToDateTime(ReceiptDetailModelVM.DepositeDate).ToString(FMSConstant.DD_MMM_YYYY);
                ReceiptDetailModelVM.ClearanceDate = Convert.ToDateTime(ReceiptDetailModelVM.ClearanceDate).ToString(FMSConstant.DD_MMM_YYYY);
                ReceiptDetailModelVM.VoucherDate = Convert.ToDateTime(ReceiptDetailModelVM.VoucherDate).ToString(FMSConstant.DD_MMM_YYYY);
                var VoucherNo = ReceiptDetailModelVM.VoucherNo;
                ReceiptDetailModelVM.HeadDetailVMs = _receiptService.GetAll<ReceiptIncomeDetailViewModelVM, ReceiptIncomeDetail>(xc => xc.ReceiptIncomeId == id && xc.IsActive == true).ToList();
                ReceiptDetailModelVM.AccountTransactionVMs = _receiptService.GetAll<AccountTransactionVM, AccountTransaction>(xc => xc.VNo == VoucherNo).ToList();
                var BankBranchNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId > 0);
                if (BankBranchNameListVM != null && BankBranchNameListVM.Count() > 0)
                {
                    var branchCodes = BankBranchNameListVM.Where(xc => xc.Bank_BranchCode == ReceiptDetailModelVM.BankCode).FirstOrDefault();
                    if (branchCodes != null)
                    {
                        ReceiptDetailModelVM.BankCodeName = branchCodes.BranchName;
                        ReceiptDetailModelVM.PaymentReceivedViaType = branchCodes.Bank_BranchCode;
                    }
                }
                //var PaymentSourceListVM = _receiptService.GetAll<ConfigurationVM, Configuration>(xc => xc.ConfigType == "PaymentSource");
                //if (PaymentSourceListVM != null && PaymentSourceListVM.Count() > 0)
                //{
                //    var SourceList = PaymentSourceListVM.Where(xc => xc.ConfigurationId == Convert.ToInt32(ReceiptDetailModelVM.PaymentReceivedViaTypeId)).FirstOrDefault();
                //    if (SourceList != null)
                //    {
                //        ReceiptDetailModelVM.PaymentReceivedViaType = SourceList.ConfigText;
                //    }
                //}
                var DepartmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
                if (DepartmentListVM != null && DepartmentListVM.Count() > 0)
                {
                    var DepartmentList = DepartmentListVM.Where(xc => xc.DepartmentId == Convert.ToInt32(ReceiptDetailModelVM.DepartmentId)).FirstOrDefault();
                    if (DepartmentList != null)
                    {
                        ReceiptDetailModelVM.DepartmentName = DepartmentList.DepartmentName;
                    }
                }
                if (ReceiptDetailModelVM.HeadDetailVMs != null && ReceiptDetailModelVM.HeadDetailVMs.Count() > 0)
                {
                    var DepositHead = _receiptService.GetAll<COACategoryMaster, COACategoryMaster>(x => (int)x.AccountCategoryId > 0);
                    var SubDepositHead = _receiptService.GetAll<ReceiptSubHeadVM, COALedgerDetail>(x => (int)x.LedgerId > 0);
                    foreach (var item in ReceiptDetailModelVM.HeadDetailVMs)
                    {
                        item.DepositHead = DepositHead.Where(dc => dc.AccountCategoryId == item.DepositHeadId).FirstOrDefault().AccountCategoryDescription;
                        item.SubDepositHead = SubDepositHead.Where(dc => dc.RECEIPT_SUBHEAD_ID == item.SubDepositHeadId).FirstOrDefault().RECEIPT_SUB_HEAD1;
                    }
                }
                if (ReceiptDetailModelVM.AccountTransactionVMs != null && ReceiptDetailModelVM.AccountTransactionVMs.Count() > 0)
                {
                    var DepositHead = _receiptService.GetAll<COACategoryMaster, COACategoryMaster>(x => (int)x.AccountCategoryId > 0);
                    var SubDepositHead = _receiptService.GetAll<COALedgerDetail, COALedgerDetail>(x => (int)x.LedgerId > 0);
                    foreach (var item in ReceiptDetailModelVM.AccountTransactionVMs)
                    {

                        var SubDepositHeads = SubDepositHead.Where(dc => dc.LedgerId == item.GlCode).FirstOrDefault();
                        if (SubDepositHeads != null)
                        {
                            item.SubDepositHead = SubDepositHeads.LedgerName;
                            var DepositHeads = DepositHead.Where(dc => dc.AccountCategoryId == SubDepositHeads.AccountCategoryId).FirstOrDefault();
                            if (DepositHeads != null)
                            {
                                item.DepositHead = DepositHeads.AccountCategoryDescription;

                            }
                        }
                        if (item.CrAmt == 0)
                        {
                            item.CrAmt = decimal.Zero;
                        }
                        if (item.DrAmt == 0)
                        {
                            item.DrAmt = decimal.Zero;
                        }

                    }
                    ReceiptDetailModelVM.AccountTransactionVMs = ReceiptDetailModelVM.AccountTransactionVMs.OrderBy(xc => xc.SNO).ToList();
                }
                if (ReceiptDetailModelVM.AccountTransactionVMs != null && ReceiptDetailModelVM.AccountTransactionVMs.Count() > 0)
                {
                    List<AccountTransactionVM> AccountTransactionVMs = new List<AccountTransactionVM>();
                    decimal bankD = decimal.Zero;
                    decimal bankC = decimal.Zero;
                    foreach (var item in ReceiptDetailModelVM.AccountTransactionVMs)
                    {

                        if (item.SNO == 1)
                        {
                            bankD = bankD + item.DrAmt.Value;
                            bankC = bankC + item.CrAmt.Value;
                            AccountTransactionVMs.Add(item);
                        }
                    }
                    AccountTransactionVM AccountTrans = new AccountTransactionVM
                    {
                        SubDepositHead = "Total",
                        DrAmt = bankD,
                        CrAmt = bankC
                    };
                    AccountTransactionVMs.Add(AccountTrans);

                    bankD = decimal.Zero;
                    bankC = decimal.Zero;
                    foreach (var item in ReceiptDetailModelVM.AccountTransactionVMs)
                    {

                        if (item.SNO > 1)
                        {
                            bankD = bankD + item.DrAmt.Value;
                            bankC = bankC + item.CrAmt.Value;
                            AccountTransactionVMs.Add(item);
                        }
                    }
                    AccountTrans = new AccountTransactionVM
                    {
                        SubDepositHead = "Total",
                        DrAmt = bankD,
                        CrAmt = bankC
                    };
                    AccountTransactionVMs.Add(AccountTrans);

                    ReceiptDetailModelVM.AccountTransactionVMs = AccountTransactionVMs;
                }

            }

            return ReceiptDetailModelVM;
        }

        //private ReceiptViewDetailModelVM GetDueDetail(int id)  comment on 03 May 2019.. for Bulk aproval according too allocation id
        //{
        //    var ReceiptDetailModelVM = new ReceiptViewDetailModelVM();
        //    var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptDue>(xc => xc.ReceiptDueId == id);
        //    if (receiptIncome != null || receiptIncome.Count() > 0)
        //    {
        //        ReceiptDetailModelVM = receiptIncome[0];
        //        //ReceiptDetailModelVM.DepositeDate = Convert.ToDateTime(ReceiptDetailModelVM.DepositeDate).ToString("MM/dd/yyyy");
        //        if (!string.IsNullOrEmpty(ReceiptDetailModelVM.ClearanceDate))
        //        {
        //            ReceiptDetailModelVM.ClearanceDate = Convert.ToDateTime(ReceiptDetailModelVM.ClearanceDate).ToString(FMSConstant.DD_MMM_YYYY);
        //        }
        //        ReceiptDetailModelVM.VoucherDate = Convert.ToDateTime(ReceiptDetailModelVM.VoucherDate).ToString(FMSConstant.DD_MMM_YYYY);
        //        var VoucherNo = ReceiptDetailModelVM.VoucherNo;
        //        ReceiptDetailModelVM.HeadDetailVMs = _receiptService.GetAll<ReceiptIncomeDetailViewModelVM, ReceiptDueDetail>(xc => xc.ReceiptDueId == id).ToList();
        //        ReceiptDetailModelVM.AccountTransactionVMs = _receiptService.GetAll<AccountTransactionVM, AccountTransaction>(xc => xc.VNo == VoucherNo).ToList();
        //        var BankBranchNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId > 0);
        //        if (BankBranchNameListVM != null && BankBranchNameListVM.Count() > 0)
        //        {
        //            var branchCodes = BankBranchNameListVM.Where(xc => xc.BranchId == Convert.ToInt32(ReceiptDetailModelVM.BankCode)).FirstOrDefault();
        //            if (branchCodes != null)
        //            {
        //                ReceiptDetailModelVM.BankCodeName = branchCodes.BranchName;
        //                ReceiptDetailModelVM.PaymentReceivedViaType = branchCodes.Bank_BranchCode;
        //            }
        //        }
        //        var DepartmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
        //        if (ReceiptDetailModelVM.DepartmentId != null && DepartmentListVM != null && DepartmentListVM.Count() > 0)
        //        {
        //            var DepartmentList = DepartmentListVM.Where(xc => xc.DepartmentId == Convert.ToInt32(ReceiptDetailModelVM.DepartmentId)).FirstOrDefault();
        //            if (DepartmentList != null)
        //            {
        //                ReceiptDetailModelVM.DepartmentName = DepartmentList.DepartmentName;
        //            }
        //        }
        //        if (ReceiptDetailModelVM.HeadDetailVMs != null && ReceiptDetailModelVM.HeadDetailVMs.Count() > 0)
        //        {
        //            var DepositHead = _receiptService.GetAll<ReceiptHeadVM, COACategoryMaster>(x => (int)x.AccountCategoryId >= 0);
        //            var SubDepositHead = _receiptService.GetAll<ReceiptSubHeadVM, COALedgerDetail>(x => x.AccountTypeId == 4);
        //            foreach (var item in ReceiptDetailModelVM.HeadDetailVMs)
        //            {
        //                item.DepositHead = DepositHead.Where(dc => dc.RECIEPT_CODE == item.DepositHeadId).FirstOrDefault().RECIEPT_HEAD_NAME;
        //                item.SubDepositHead = SubDepositHead.Where(dc => dc.RECEIPT_SUBHEAD_ID == item.SubDepositHeadId).FirstOrDefault().RECEIPT_SUB_HEAD1;
        //            }
        //        }
        //        if (ReceiptDetailModelVM.AccountTransactionVMs != null && ReceiptDetailModelVM.AccountTransactionVMs.Count() > 0)
        //        {
        //            var DepositHead = _receiptService.GetAll<COACategoryMaster, COACategoryMaster>(x => (int)x.AccountCategoryId > 0);
        //            var SubDepositHead = _receiptService.GetAll<COALedgerDetail, COALedgerDetail>(x => (int)x.LedgerId > 0);
        //            foreach (var item in ReceiptDetailModelVM.AccountTransactionVMs)
        //            {

        //                var SubDepositHeads = SubDepositHead.Where(dc => dc.LedgerId == item.GlCode).FirstOrDefault();
        //                if (SubDepositHeads != null)
        //                {
        //                    item.SubDepositHead = SubDepositHeads.LedgerName;
        //                    var DepositHeads = DepositHead.Where(dc => dc.AccountCategoryId == SubDepositHeads.AccountCategoryId).FirstOrDefault();
        //                    if (DepositHeads != null)
        //                    {
        //                        item.DepositHead = DepositHeads.AccountCategoryDescription;

        //                    }
        //                }
        //                if (item.CrAmt == 0)
        //                {
        //                    item.CrAmt = decimal.Zero;
        //                }
        //                if (item.DrAmt == 0)
        //                {
        //                    item.DrAmt = decimal.Zero;
        //                }

        //            }
        //            ReceiptDetailModelVM.AccountTransactionVMs = ReceiptDetailModelVM.AccountTransactionVMs.OrderBy(xc => xc.SNO).ToList();
        //        }


        //    }

        //    return ReceiptDetailModelVM;
        //}
        
        private List<ReceiptIncomeDetailCumulativeViewModelVM> GetDetailsRecordCumulative(List<ReceiptIncomeDetailViewModelVM> lst)
        {
            return _receiptService.GetDetailsRecordCumulative(lst);
        }
        private List<ReceiptIncomeDetailViewModelVM> GetDetailsRecord(string RegId)
        {
            int regId = Convert.ToInt32(RegId);
            var receiptIncomeDetailViewModelVM = new List<ReceiptIncomeDetailViewModelVM>();
            var receiptDueDetail = _receiptService.GetAll<ReceiptIncomeDetailViewModelVM, ReceiptDueDetail>();
            var master = _receiptService.GetAll<ReceiptDueUpdate, ReceiptDue>().Where(x => x.RegId == regId && x.VoucherDate != null && x.IsActive == true).ToList();
            var coa = _receiptService.GetAll<COALedgerDetailVM, COALedgerDetail>().ToList();
            var categoryies = _receiptService.GetAll<COACategoryMasterVM, COACategoryMaster>().ToList();
            var result = (from details in receiptDueDetail
                          join mast in master on details.ReceiptDueId equals mast.ReceiptDueId
                          join co in coa on details.SubDepositHeadId equals co.LedgerId
                          join cat in categoryies on details.DepositHeadId equals cat.AccountCategoryId
                          select new ReceiptIncomeDetailViewModelVM
                          {
                              Id = details.Id,
                              ReceiptDueId = details.ReceiptDueId,
                              DepositHeadId = details.DepositHeadId,
                              SubDepositHeadId = details.SubDepositHeadId,
                              LedgerId = mast.LedgerId,
                              TaxableAmount = details.TaxableAmount,
                              CGSTPayableAmount = details.CGSTPayableAmount,
                              SGSTPayableAmount = details.SGSTPayableAmount,
                              ItemSlno = details.ItemSlno,
                              Description = details.Description,
                              VoucherDate = (DateTime)mast.VoucherDate,
                              VoucherNo = mast.VoucherNo,
                              DepositHead = cat.AccountCategoryDescription == null ? string.Empty : cat.AccountCategoryDescription,
                              SubDepositHead = co.LedgerName == null ? string.Empty : co.LedgerName
                          }
                          ).ToList();

            var uids = new List<int>();
            uids = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptDue>(xc => xc.RegId == regId).Select(x => int.Parse(x.ReceiptIncomeId)).ToList();

            receiptIncomeDetailViewModelVM = (from info in result
                                              where uids.Contains((int)info.ReceiptDueId)
                                              select info).ToList();
            return receiptIncomeDetailViewModelVM;
        }
        private ReceiptViewDetailModelVM GetDueDetail(int id)
        {
            var ReceiptDetailModelVM = new ReceiptViewDetailModelVM();
            //var ReceiptDetailsCumulativeViewModelVM = new ReceiptIncomeDetailCumulativeViewModelVM();

            var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptDue>(xc => xc.ReceiptDueId == id && xc.IsActive == true);
            if (receiptIncome != null || receiptIncome.Count() > 0)
            {
                ReceiptDetailModelVM = receiptIncome[0];
                //ReceiptDetailModelVM.DepositeDate = Convert.ToDateTime(ReceiptDetailModelVM.DepositeDate).ToString("MM/dd/yyyy");
                if (!string.IsNullOrEmpty(ReceiptDetailModelVM.ClearanceDate))
                {
                    ReceiptDetailModelVM.ClearanceDate = Convert.ToDateTime(ReceiptDetailModelVM.ClearanceDate).ToString(FMSConstant.DD_MMM_YYYY);
                }
                ReceiptDetailModelVM.VoucherDate = Convert.ToDateTime(ReceiptDetailModelVM.VoucherDate).ToString(FMSConstant.DD_MMM_YYYY);
                var VoucherNo = ReceiptDetailModelVM.VoucherNo;
                //ReceiptDetailModelVM.HeadDetailVMs = _receiptService.GetAll<ReceiptIncomeDetailViewModelVM, ReceiptDueDetail>(xc => xc.ReceiptDueId == id).ToList();

                // New Code on 05 May 2019.
                ReceiptDetailModelVM.HeadDetailVMs = GetDetailsRecord(receiptIncome[0].RegId);
                ReceiptDetailModelVM.HeadDetailCumulativeVMs = GetDetailsRecordCumulative(ReceiptDetailModelVM.HeadDetailVMs);

                // New Code on 05 May 2019.


                ReceiptDetailModelVM.AccountTransactionVMs = _receiptService.GetAll<AccountTransactionVM, AccountTransaction>(xc => xc.VNo == VoucherNo).ToList();
                var BankBranchNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => xc.branchId > 0);
                if (BankBranchNameListVM != null && BankBranchNameListVM.Count() > 0)
                {
                    var branchCodes = BankBranchNameListVM.Where(xc => xc.BranchId == Convert.ToInt32(ReceiptDetailModelVM.BankCode)).FirstOrDefault();
                    if (branchCodes != null)
                    {
                        ReceiptDetailModelVM.BankCodeName = branchCodes.BranchName;
                        ReceiptDetailModelVM.PaymentReceivedViaType = branchCodes.Bank_BranchCode;
                    }
                }
                var DepartmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
                if (ReceiptDetailModelVM.DepartmentId != null && DepartmentListVM != null && DepartmentListVM.Count() > 0)
                {
                    var DepartmentList = DepartmentListVM.Where(xc => xc.DepartmentId == Convert.ToInt32(ReceiptDetailModelVM.DepartmentId)).FirstOrDefault();
                    if (DepartmentList != null)
                    {
                        ReceiptDetailModelVM.DepartmentName = DepartmentList.DepartmentName;
                    }
                }
                if (ReceiptDetailModelVM.HeadDetailVMs != null && ReceiptDetailModelVM.HeadDetailVMs.Count() > 0)
                {
                    var DepositHead = _receiptService.GetAll<ReceiptHeadVM, COACategoryMaster>(x => (int)x.AccountCategoryId >= 0);
                    var SubDepositHead = _receiptService.GetAll<ReceiptSubHeadVM, COALedgerDetail>(x => x.AccountTypeId == 4);
                    foreach (var item in ReceiptDetailModelVM.HeadDetailVMs)
                    {
                        item.DepositHead = DepositHead.Where(dc => dc.RECIEPT_CODE == item.DepositHeadId).FirstOrDefault().RECIEPT_HEAD_NAME;
                        item.SubDepositHead = SubDepositHead.Where(dc => dc.RECEIPT_SUBHEAD_ID == item.SubDepositHeadId).FirstOrDefault().RECEIPT_SUB_HEAD1;
                    }
                }
                if (ReceiptDetailModelVM.AccountTransactionVMs != null && ReceiptDetailModelVM.AccountTransactionVMs.Count() > 0)
                {
                    var DepositHead = _receiptService.GetAll<COACategoryMaster, COACategoryMaster>(x => (int)x.AccountCategoryId > 0);
                    var SubDepositHead = _receiptService.GetAll<COALedgerDetail, COALedgerDetail>(x => (int)x.LedgerId > 0);
                    foreach (var item in ReceiptDetailModelVM.AccountTransactionVMs)
                    {

                        var SubDepositHeads = SubDepositHead.Where(dc => dc.LedgerId == item.GlCode).FirstOrDefault();
                        if (SubDepositHeads != null)
                        {
                            item.SubDepositHead = SubDepositHeads.LedgerName;
                            var DepositHeads = DepositHead.Where(dc => dc.AccountCategoryId == SubDepositHeads.AccountCategoryId).FirstOrDefault();
                            if (DepositHeads != null)
                            {
                                item.DepositHead = DepositHeads.AccountCategoryDescription;

                            }
                        }
                        if (item.CrAmt == 0)
                        {
                            item.CrAmt = decimal.Zero;
                        }
                        if (item.DrAmt == 0)
                        {
                            item.DrAmt = decimal.Zero;
                        }

                    }
                    ReceiptDetailModelVM.AccountTransactionVMs = ReceiptDetailModelVM.AccountTransactionVMs.OrderBy(xc => xc.SNO).ToList();
                }


            }

            return ReceiptDetailModelVM;
        }
        private string PrimaryAccountHead(List<COALedgerDetail> COALedgerDetail, string ledgerName, int? HeadId)
        {
            string result = ledgerName;
            if (COALedgerDetail != null && COALedgerDetail.Count() > 0 && HeadId != null)
            {
                var objName = COALedgerDetail.Where(xc => xc.LedgerId == (int)HeadId).FirstOrDefault();
                if (objName != null)
                {
                    result = objName.LedgerName + " - " + ledgerName;
                }
            }

            return result;
        }

        #endregion

        
        public ActionResult Due()
        {
            var ReceiptDetailModelVM = new ReceiptDetailModelVM();

            return View("../Due/Index", ReceiptDetailModelVM);
        }

        public ActionResult SearchDue()
        {
            var ReceiptDetailModelVM = new ReceiptDetailModelVM();
            //  var receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptIncome>(xc => xc.ReceiptIncomeId > 0);

            return View("../Due/Search", ReceiptDetailModelVM);
        }
        //}
        [HttpPost]
        public JsonResult SaveDueData(ReceiptDetailAddModelVM addModelVM)
        {
            if (addModelVM != null)
            {

                addModelVM.IsActive = true;
                addModelVM.PaymentReceivedViaTypeId = null;
                //addModelVM.ClearanceDate = Convert.ToDateTime(addModelVM.ClearanceDate).ToShortDateString();
                //addModelVM.DepositeDate = Convert.ToDateTime(addModelVM.DepositeDate).ToShortDateString();
                addModelVM.VoucherDate = DateTime.Now.ToShortDateString();
                var BankNameListVM = _receiptService.GetAll<BankNameListVM, BankMaster>(xc => (bool)xc.IsActive);
                if (addModelVM.BankId != null)
                {
                    var BankNameList = BankNameListVM.Where(xv => xv.BankId == Convert.ToInt32(addModelVM.BankId)).FirstOrDefault();
                    if (BankNameList != null)
                    {
                        addModelVM.BankName = BankNameList.BankName;
                    }
                }
                var BankBranchNameListVM = _receiptService.GetAll<BankBranchNameListVM, BranchMaster>(xc => (bool)xc.IsActive);
                if (addModelVM.BankCodeId != null)
                {
                    var BranchNameList = BankBranchNameListVM.Where(xv => xv.BranchId == Convert.ToInt32(addModelVM.BankCodeId)).FirstOrDefault();
                    if (BranchNameList != null && BranchNameList.BranchLedgerId != null)
                    {
                        addModelVM.BankLedgerId = (int)BranchNameList.BranchLedgerId;
                    }
                }
                var depositorListVM = _receiptService.GetAll<PartyNameListVM, PartyMaster>();
                if (addModelVM.PartyId != null && depositorListVM.Count() > 0)
                {
                    addModelVM.LedgerId = Convert.ToInt32(addModelVM.PartyId);
                    var depositorList = depositorListVM.Where(xv => xv.PartyId == Convert.ToInt32(addModelVM.PartyId)).FirstOrDefault();
                    if (depositorList != null)
                    {
                        //addModelVM.DepositorName = depositorList.PartyName;
                        addModelVM.ApplicantName = depositorList.PartyName;
                        addModelVM.LedgerId = depositorList.PartyId;
                    }
                }
                var departmentListVM = _receiptService.GetAll<DepartmentMasterVM, DepartmentMaster>(xc => xc.IsActive == true);
                if (addModelVM.DepartmentId != null && departmentListVM.Count() > 0)
                {
                    var departmentList = departmentListVM.Where(xv => xv.DepartmentId == Convert.ToInt32(addModelVM.DepartmentId)).FirstOrDefault();
                    if (departmentList != null)
                    {
                        addModelVM.DepartmentName = departmentList.DepartmentName;
                    }
                }
                int sectorId = Convert.ToInt32(addModelVM.Sector);
                int blockId = Convert.ToInt32(addModelVM.Block);
                var sectors = _receiptService.GetAllInfo<SectorMst, SectorMst>(x => (int)x.sectorId == sectorId).FirstOrDefault();
                var blocks = _receiptService.GetAllInfo<BlockMst, BlockMst>(x => (int)x.blockId == blockId).FirstOrDefault();
                if (sectors != null)
                {
                    addModelVM.SectorName = sectors.sectorName;
                }
                if (blocks != null)
                {
                    addModelVM.BlockName = blocks.blockName;
                }

                if (addModelVM.HeadDetailVMs.Count() > 0)
                {
                    var SubDepositHeads = _receiptService.GetAll<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(x => (int)x.RECEIPT_CODE >= 0);
                    foreach (var item in addModelVM.HeadDetailVMs)
                    {
                        var ledgers = SubDepositHeads.Where(xc => xc.RECEIPT_SUBHEAD_ID == item.SubDepositHeadId).FirstOrDefault();
                        if (ledgers != null && ledgers.GLCode != null)
                        {
                            item.LedgerId = ledgers.GLCode;
                        }
                    }
                }
            }

            List<PaymentScheduleVM> lst = new List<PaymentScheduleVM>();
            string scheduleData = string.Empty;

            lst = Session["PaymentSchedule"] as List<PaymentScheduleVM>;
            if (lst.Count > 0)
            {
                addModelVM.IsLMSData = true;
                scheduleData = "ScheduleData";
                lst = Session["PaymentSchedule"] as List<PaymentScheduleVM>;
                foreach (var x in lst)
                {
                    if (addModelVM.TypeInfo == "True")
                    {
                        x.IsPostedInFMS = true;
                    }
                    else
                    {
                        x.IsPostedInFMS = null;
                    }

                }
            }
            int? firstNumber = null; int? lastNumber = null;
            if (lst.Count > 0)
            {
                firstNumber = lst[0].Schedule_UID; lastNumber = lst[lst.Count - 1].Schedule_UID;
                addModelVM.ScheduleIDRange = firstNumber + "-" + lastNumber;
            }
            var dataResult = _receiptService.AddReceiptDue(addModelVM, _sessionProvider.SessionCurrentUserDetail.UserID, lst, scheduleData);


            var result = new ReceiptDetailAddModelVM
            {
                VoucherNo = dataResult.VoucherNo,
                SourceTypeId = dataResult.SourceTypeId
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CheckBalaceAmount(int allocationId, int id)
        {
            bool isMismatch = false;
            ReceiptViewDetailModelVM lst = GetDueDetail(id);// Data stored in fs


            decimal totalRent = 0; decimal totalPI = 0; decimal totalPanelty = 0;
            totalRent = lst.HeadDetailVMs.Where(a => a.DepositHeadId == 1 && a.SubDepositHeadId == 1733).Sum(x => x.CGSTPayableAmount).Value;
            totalPI = lst.HeadDetailVMs.Where(a => a.DepositHeadId == 1 && a.SubDepositHeadId == 4125).Sum(x => x.CGSTPayableAmount).Value;
            totalPanelty = lst.HeadDetailVMs.Where(a => a.DepositHeadId == 1 && a.SubDepositHeadId == 4122).Sum(x => x.CGSTPayableAmount).Value;

            var _startDate = lst.HeadDetailVMs.Min(a => a.VoucherDate);
            var _endDate = lst.HeadDetailVMs.Max(a => a.VoucherDate);
            var startDate = Convert.ToDateTime(_startDate); var endDate = Convert.ToDateTime(_endDate);
            int AllotteeId = Convert.ToInt32(allocationId);
            // var data = _receiptService.GetDuesByRegistrationId(AllotteeId,1, startDate, endDate);//forchecking


            decimal totalRentLMS = 0; decimal totalPILMS = 0; decimal totalPaneltyLMS = 0;
            object[] parameters = { AllotteeId, startDate, endDate };
            var data = _receiptService.GetCalculatedSchedule(parameters);

            totalRentLMS = data.Sum(x => x.AmountDue).Value;

            totalPILMS = data.Sum(x => x.PenalInterest).Value;
            totalPaneltyLMS = data.Sum(x => x.FeesAndPenalty).Value;

            if (lst.ScheduleID == null)
            {
                isMismatch = false;
                return Json(isMismatch, JsonRequestBehavior.AllowGet);
            }


            if (totalRent != totalRentLMS || totalPI != totalPILMS || totalPanelty != totalPaneltyLMS)
            {
                isMismatch = true;
            }
            return Json(isMismatch, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult ApproveReceipt(int id, string desc, bool isApprove, int regid)
        {
            ReceiptDetailAddModelVM ReceiptDetailModelVM = new ReceiptDetailAddModelVM();
            ReceiptDetailModelVM.ReceiptIncomeId = id;
            ReceiptDetailModelVM.TypeDesc = desc;
            ReceiptDetailModelVM.TypeInfo = isApprove.ToString();
            ReceiptDetailModelVM.ClearanceDate = DateTime.Now.ToShortDateString();

            var receiptDetailAddModelVM = new ReceiptDetailAddModelVM();
            if (regid == 0) //n if (regid == null || regid == 0)
            {
                receiptDetailAddModelVM = _receiptService.UpdateReceiptDue(ReceiptDetailModelVM, _sessionProvider.SessionCurrentUserDetail.UserID, regid);
            }
            else
            {
                List<ReceiptDetailAddModelVM> lst = new List<ReceiptDetailAddModelVM>();
                //lst = _fmsSetupService.GetAll<ReceiptDetailAddModelVM, ReceiptDue>(xc => xc.RegId == regid).ToList();
                lst = _receiptService.GetAll<ReceiptDetailAddModelVM, ReceiptDue>().Where(x => x.RegId == regid.ToString() && x.TypeInfo == null).ToList();
                foreach (var x in lst)
                {
                    //x.ReceiptIncomeId = id;
                    x.TypeDesc = desc;
                    x.TypeInfo = isApprove.ToString();
                    x.ClearanceDate = DateTime.Now.ToShortDateString();
                }
                receiptDetailAddModelVM = _receiptService.UpdateReceiptDueLMS(lst, _sessionProvider.SessionCurrentUserDetail.UserID, regid);

            }
            return Json(receiptDetailAddModelVM);
        }

        public JsonResult ApproveReceiptLMS(int id, string desc, bool isApprove, int regid)
        {
            object[] parameters = { regid };
            var dataResult = _receiptService.UpdateReceiptDueIfMismatchLMS(parameters);
            return Json(dataResult);
        }

        public ActionResult HistoryDue(int id)
        {
            ReceiptViewDetailModelVM ReceiptDetailModelVM = GetDueDetail(id);
            ReceiptDetailModelVM.CanEditReceipt = false;

            return View("../Due/History", ReceiptDetailModelVM);
        }

        public ActionResult DueApprove(int id)
        {

            ReceiptViewDetailModelVM ReceiptDetailModelVM = GetDueDetail(id);
            // ReceiptDetailModelVM.CanEditReceipt = true;

            return View("../Due/History", ReceiptDetailModelVM);
        }

        public JsonResult GetAccHeadDetail(int id = 0)
        {
            var data = new ReceiptIncomeDetailModelVM();
            //primart account = 3
            data.DepositHead = _receiptService.GetAll<ReceiptHeadVM, COACategoryMaster>(x => (int)x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_ASSETS || x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_REVENUE || x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_EXPENSE || x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_LIABILITY);
            data.SubDepositHead = _receiptService.GetAll<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>(x => (int)x.RECEIPT_CODE >= 0);

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountHeadDetail(int id = 0)
        {
            var data = new ReceiptIncomeCategorDetailVM
            {
                AccountHeadList = _receiptService.GetAll<AccountHeadMasterVM, COACategoryMaster>(x => (int)x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_ASSETS || x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_REVENUE || x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_EXPENSE || x.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_LIABILITY),
                ReceiptSubHeadList = _receiptService.GetAll<ReceiptSubHeadMstVM, ReceiptSubHeadMst>(x => (int)x.ReceiptRefId >= 0)
            };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPrimaryHeadDetail(int id, int ids = 0)
        {
            var data = new ReceiptIncomeDetailModelVM();
            //Intermediate Account = 4
            var allSubDepositHeads = new List<ReceiptSubHeadVM>();
            var allRecords = _receiptService.GetAll<COALedgerDetail, COALedgerDetail>(x => (int)x.AccountCategoryId == id && x.AccountTypeId == 3);
            var allLedgers = _receiptService.GetAll<COALedgerDetail, COALedgerDetail>(x => (int)x.LedgerId > 0);
            if (allRecords != null && allRecords.Count() > 0)
            {
                foreach (var item in allRecords)
                {
                    var allSubDepositHead = new ReceiptSubHeadVM();
                    allSubDepositHead.RECEIPT_SUBHEAD_ID = item.LedgerId;
                    allSubDepositHead.RECEIPT_SUB_HEAD1 = PrimaryAccountHead(allLedgers, item.LedgerName, item.AccountHeadId); // item.LedgerName;

                    allSubDepositHeads.Add(allSubDepositHead);
                }
            }


            data.SubDepositHead = allSubDepositHeads;
            data.SubDepositHead = data.SubDepositHead.OrderBy(xv => xv.RECEIPT_SUB_HEAD1.Trim()).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPrimaryLedgerAccountHeadDetail(int id, int ids = 0)
        {
            var data = new ReceiptIncomeCategorDetailVM();
            //Intermediate Account = 4
            var allSubDepositHeads = new List<COALedgerDetailVM>();
            var allRecords = _receiptService.GetAll<COALedgerDetail, COALedgerDetail>(x => (int)x.AccountCategoryId == id && x.AccountTypeId == 3);
            var allLedgers = _receiptService.GetAll<COALedgerDetail, COALedgerDetail>(x => (int)x.LedgerId > 0);
            if (allRecords != null && allRecords.Count() > 0)
            {
                foreach (var item in allRecords)
                {
                    var allSubDepositHead = new COALedgerDetailVM
                    {
                        LedgerId = item.LedgerId,
                        LedgerName = PrimaryAccountHead(allLedgers, item.LedgerName, item.AccountHeadId) // item.LedgerName;
                    };

                    allSubDepositHeads.Add(allSubDepositHead);
                }
            }


            data.PrimaryAccountHeadList = allSubDepositHeads;
            data.PrimaryAccountHeadList = data.PrimaryAccountHeadList.OrderBy(xv => xv.LedgerName.Trim()).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccSubHeadDetail(int id, int ids = 0)
        {
            var data = new ReceiptIncomeDetailModelVM();
            //Intermediate Account                                = 4
            data.SubDepositHead = _receiptService.GetAll<ReceiptSubHeadVM, COALedgerDetail>(x => (int)x.PrimaryAccountId == id);
            data.SubDepositHead = data.SubDepositHead.OrderBy(xv => xv.RECEIPT_SUB_HEAD1.Trim()).ToList();
            if (!string.IsNullOrEmpty(_AccruedRevenue))
            {
                data.CategoryHead = new List<CategoryHeadVM>();
                var lst = _AccruedRevenue.Split(',');
                foreach (var item in lst)
                {
                    var cate = new CategoryHeadVM();
                    cate.AccountCategoryId = Convert.ToInt32(item);
                    if (id == cate.AccountCategoryId)
                    {
                        data.CategoryHead.Add(cate);
                    }
                }

            }

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSecondaryAccountHeadDetail(int id, int ids = 0)
        {
            var data = new ReceiptIncomeCategorDetailVM();
            //Intermediate Account                                = 4
            data.SecondaryAccountHeadList = _receiptService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => (int)x.PrimaryAccountId == id);
            data.SecondaryAccountHeadList = data.SecondaryAccountHeadList.OrderBy(xv => xv.LedgerName.Trim()).ToList();
            //if (!string.IsNullOrEmpty(_AccruedRevenue))
            //{
            //    data.CategoryHeadList = new List<COACategoryMasterVM>();
            //    var lst = _AccruedRevenue.Split(',');
            //    foreach (var item in lst)
            //    {
            //        var cate = new COACategoryMasterVM();
            //        cate.AccountCategoryId = Convert.ToInt32(item);
            //        if (id == cate.AccountCategoryId)
            //        {
            //            data.CategoryHeadList.Add(cate);
            //        }
            //    }

            //}

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SearchReceiptDueData(ReceiptDetailAddModelVM searchModel)
        {
            var receiptIncome = new List<ReceiptViewDetailModelVM>();
            receiptIncome = _receiptService.GetAll<ReceiptViewDetailModelVM, ReceiptDue>(xc => xc.ReceiptDueId > 0 && xc.IsActive == true);
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.VoucherNo))
            {
                receiptIncome = receiptIncome.Where(xc => xc.VoucherNo != null && xc.VoucherNo.Contains(searchModel.VoucherNo)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.BankId))
            {
                //receiptIncome = receiptIncome.Where(xc => xc.BankId != null && xc.BankId.Contains(searchModel.BankId)).ToList();
                receiptIncome = receiptIncome.Where(xc => xc.BankId != null && xc.BankId.ToString() == searchModel.BankId).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.BankCodeId))
            {
                receiptIncome = receiptIncome.Where(xc => xc.BankCode != null && xc.BankCode.Contains(searchModel.BankCodeId)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.ChallanNo))
            {
                receiptIncome = receiptIncome.Where(xc => xc.ChallanNo != null && xc.ChallanNo.Contains(searchModel.ChallanNo)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.ChallanAmount))
            {
                receiptIncome = receiptIncome.Where(xc => xc.ChallanAmount != null && xc.ChallanAmount.Contains(searchModel.ChallanAmount)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.PaymentReceivedViaTypeId))
            {
                receiptIncome = receiptIncome.Where(xc => xc.PaymentReceivedViaTypeId != null && xc.PaymentReceivedViaTypeId.Contains(searchModel.PaymentReceivedViaTypeId)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.Description))
            {
                receiptIncome = receiptIncome.Where(xc => xc.Description != null && xc.Description.Contains(searchModel.Description)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.DepartmentId))
            {
                receiptIncome = receiptIncome.Where(xc => xc.DepartmentId != null && xc.DepartmentId.Contains(searchModel.DepartmentId)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.PartyId))
            {
                var depositorListVM = _receiptService.GetAll<PartyNameListVM, PartyMaster>();
                var depositorList = depositorListVM.Where(xv => xv.PartyId == Convert.ToInt32(searchModel.PartyId)).FirstOrDefault();
                receiptIncome = receiptIncome.Where(xc => xc.ApplicantName != null && xc.ApplicantName.Contains(depositorList.PartyName)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.VoucherDate))
            {
                var VoucherDate = Convert.ToDateTime(searchModel.VoucherDate).ToShortDateString();
                receiptIncome = receiptIncome.Where(xc => xc.VoucherDate != null && xc.VoucherDate.Contains(VoucherDate)).ToList();
            }
            if (receiptIncome.Count() > 0 && !string.IsNullOrEmpty(searchModel.DepositeDate))
            {
                var DepositeDate = Convert.ToDateTime(searchModel.DepositeDate).ToShortDateString();
                receiptIncome = receiptIncome.Where(xc => xc.DepositeDate != null && xc.DepositeDate.Contains(DepositeDate)).ToList();
            }
            if (receiptIncome.Count() > 0)
            {
                foreach (var item in receiptIncome)
                {
                    item.VoucherDate = Convert.ToDateTime(item.VoucherDate).ToString(FMSConstant.DD_MMM_YYYY);
                    item.DepositeDate = Convert.ToDateTime(item.DepositeDate).ToString(FMSConstant.DD_MMM_YYYY);
                    item.ClearanceDate = Convert.ToDateTime(item.ClearanceDate).ToString(FMSConstant.DD_MMM_YYYY);
                }

                receiptIncome = receiptIncome.OrderByDescending(xc => Convert.ToInt32(xc.ReceiptIncomeId)).ToList();
            }

            return new JsonResult()
            {
                ContentEncoding = Encoding.Default,
                ContentType = "application/json",
                Data = receiptIncome,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = int.MaxValue
            };
        }

        public ActionResult ChallanHistory()
        {
            return View();
        }

        [HttpPost]
        public JsonResult SearchChallanData([DataSourceRequest]DataSourceRequest request, ReceiptDetailAddModelVM searchModel)
        {
            var challanData = _receiptService.GetAllReceiptDetails(request,searchModel, _sessionProvider.SessionCurrentUserDetail.RoleId, _sessionProvider.SessionCurrentUserDetail.UserID);
            return Json(challanData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchChallanHistoryAsDataSource([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            model.RoleId = _sessionProvider.SessionCurrentUserDetail.RoleId; model.UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            var challanData = _receiptService.SearchChallanHistoryAsDataSource(request, model);
            return Json(challanData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetJalChallanAsDataSource([DataSourceRequest]DataSourceRequest request, ChallanViewModel model)
        {
            model.RoleId = _sessionProvider.SessionCurrentUserDetail.RoleId; model.UserId = _sessionProvider.SessionCurrentUserDetail.UserID;
            DataSourceResult challanData = _receiptService.GetJalChallanAsDataSource(request, model);
            return Json(challanData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Manage()
        {
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.ReceiptIncomeId = id;
            return View();
        }
        public ActionResult Detail(int id)
        {
            ViewBag.ReceiptIncomeId = id;
            return View();
        }

        public ActionResult ManageChallan()
        {
            return View();
        }

        public ActionResult Report()
        {
            return View();
        }

        public JsonResult GetReceiptIncomeListAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptIncomeViewModel model)
        {
            DataSourceResult data = _receiptService.GetReceiptIncomeListAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptIncomeDetailByReceiptIdAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptIncomeViewModel model)
        {
            DataSourceResult data = _receiptService.GetReceiptIncomeDetailByReceiptIdAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UpdateInfo()
        {
            return View();
        }

        public ActionResult Challan()
        {
            return View();
        }

        public ActionResult EditChallan()
        {
            return View();
        }

        public ActionResult JalPayEntry()
        {
            return View();
        }

        public JsonResult GetChallanNoDropDownAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptChallanViewModel model)
        {
            DataSourceResult data = _receiptService.GetChallanNoDropDownAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaidChallanReceiptHeadAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptChallanViewModel model)
        {
            DataSourceResult data = _receiptService.GetPaidChallanReceiptHeadAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaidChallanDetailToEditById(ReceiptChallanViewModel model)
        {
            model = _receiptService.GetPaidChallanDetailToEditById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateChallanAndReceiptByChallanNo(ReceiptChallanViewModel model)
        {
            model = _receiptService.UpdateChallanAndReceiptByChallanNo(model);
            ERPActionInformationVM _info = new ERPActionInformationVM {
                ActionType = "ReceiptHeadModification",
                ActionName = "UpdateChallanAndReceiptByChallanNo",
                Description = "Receipt Head is changed in Receipt and Challan",
                ControllerName = "Receipt",
                ReferenceId = model.ChallanNo,
                ReferenceNo = model.ChallanId,
                ActionDate = DateTime.Now,
                LoginUserId = _sessionProvider.SessionCurrentUserDetail.UserID,
                LoginUser = _sessionProvider.SessionCurrentUserDetail.UserName,
                UserName = System.Security.Principal.WindowsIdentity.GetCurrent().Name,
                HostName = System.Net.Dns.GetHostName(),
                IPConfiguration = Utility.GetLocalIPAddress(),
                //SystemName = System.Environment.MachineName,
                SystemName = NetworkInterface.GetAllNetworkInterfaces().Where(nic => nic.OperationalStatus == OperationalStatus.Up && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback).Select(nic => nic.GetPhysicalAddress().ToString()).FirstOrDefault(),
                SystemModel = System.Environment.OSVersion.ToString(),
            };
            _info = _commonService.SaveERPUsersActionInformation(_info);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveReceiptChallanDetail(ReceiptChallanViewModel model)
        {
            model = _receiptService.SaveReceiptChallanDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }


        public ActionResult CAReport()
        {
            return View();
        }

        public JsonResult GetReceiptIncomeReportForCAAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptMasterViewModel model)
        {
            DataSourceResult data = _receiptService.GetReceiptIncomeReportForCAAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveJalChallanPaymentDetail(JalPaymentMasterVM model)
        {
            model = _receiptService.SaveJalChallanPaymentDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageWaterBill()
        {
            return View();
        }

        public JsonResult GetJalChallanReceiptIncomeDetailAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptChallanViewModel model)
        {
            DataSourceResult data = _receiptService.GetJalChallanReceiptIncomeDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult JalChallan()
        {
            return View();
        }

        public ActionResult FMSAPI()
        {
            return View();
        }

        public ActionResult JalApi()
        {
            return View();
        }

        public ActionResult BankApi()
        {
            return View();
        }

        public ActionResult CREntry()
        {
            return View();
        }        

        public ActionResult ManageJalChallan()
        {
            return View();
        }

        [HttpPost]
        public JsonResult SaveReceiptIncomeData(ChallanReceiptIncomeVM receiptVM)
        {
            if (receiptVM != null)
            {
                var receiptIncomes = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == receiptVM.ChallanNo && xc.CanEditReceipt);
                if (receiptIncomes != null && receiptIncomes.Count() > 0)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    receiptVM = _receiptService.SaveReceiptIncomeData(receiptVM);
                    try
                    {
                        var _Info = new ERPActionInformationVM
                        {
                            ActionType = "ReceiptCreation",
                            ActionName = "SaveReceiptData",
                            ControllerName = "Receipt",
                            Description = "Receipt Created Manually",
                            ReferenceId = receiptVM.ReceiptIncomeId,
                            ReferenceNo = receiptVM.VoucherNo
                        };

                        var sinfo = _commonService.SaveERPActionInformation(_Info);
                    }
                    catch (Exception e)
                    {
                        return Json(receiptVM, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            
            return Json(receiptVM, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OBPAS()
        {
            return View();
        }

        public JsonResult GetChallanReceiptDetailsForOBPAS(OBPASApiViewModel model)
        {
            model = _receiptService.GetChallanReceiptDetailsForOBPAS(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageDemandDraft()
        {
            return View();
        }
        public ActionResult DemandDraft()
        {
            return View();
        }

        public JsonResult GeChequeDemandDrafttReceiptAsDataSource([DataSourceRequest]DataSourceRequest request, DemandDraftViewModel model)
        {
            DataSourceResult data = _receiptService.GeChequeDemandDrafttReceiptAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetChallanInfoDetailAsDataSource([DataSourceRequest]DataSourceRequest request, ReceiptChallanViewModel model)
        {
            DataSourceResult data = _receiptService.GetChallanInfoDetailAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetChallanInfoDetailById(ReceiptChallanViewModel model)
        {
            model = _receiptService.GetChallanInfoDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ChallanE(int? id)
        {
            ViewBag.ChallanId = id;
            return View();
        }

        public ActionResult ChallanV(int id)
        {
            ViewBag.ReceiptIncomeId = id;
            //ReceiptChallanViewModel model = new ReceiptChallanViewModel
            //{
            //    ReceiptId = id
            //};

            //ReceiptChallanViewModel _RDVM = _receiptService.GetReceiptChallanDetialsByReceiptIncomeId(model);
            //return View(_RDVM);
            return View();
        }

        public JsonResult GetReceiptChallanDetialsByChallanId(ReceiptChallanViewModel model)
        {
            model = _receiptService.GetReceiptChallanDetialsByChallanId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetReceiptChallanDetialsByReceiptIncomeId(ReceiptChallanViewModel model)
        {
            model = _receiptService.GetReceiptChallanDetialsByReceiptIncomeId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptIncomeDetialsByReceiptIncomeId(ReceiptIncomeViewModel model)
        {
            model = _receiptService.GetReceiptIncomeDetialsByReceiptIncomeId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccountLedgerListByType(AccountViewModel model)
        {
            List<AccountViewModel> list = _receiptService.GetAccountLedgerListByType(model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveReceiptIncomeInfo(ReceiptIncomeViewModel model)
        {
            if (model != null)
            {
                var receiptIncomes = _receiptService.GetAll<ReceiptIncome, ReceiptIncome>(xc => xc.ChallanNo == model.ChallanId && xc.CanEditReceipt).FirstOrDefault();
                if (receiptIncomes != null)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //var dataResult = _receiptService.AddReceipt(addModelVM, _sessionProvider.SessionCurrentUserDetail.UserID);
                    model = _receiptService.SaveReceiptIncomeInfo(model);
                    try
                    {
                        var _Info = new ERPActionInformationVM
                        {
                            ActionType = "ReceiptCreation",
                            ActionName = "SaveReceiptData",
                            ControllerName = "Receipt",
                            Description = "Receipt Created Manually",
                            ReferenceId = model.ReceiptIncomeId,
                            ReferenceNo = model.VoucherNo
                        };

                        var sinfo = _commonService.SaveERPActionInformation(_Info);
                    }
                    catch (Exception e)
                    {
                        return Json(model, JsonRequestBehavior.AllowGet);
                    }
                }
            }

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManagePendingChallan()
        {
            return View();
        }
        public ActionResult PendingChallan()
        {
            return View();
        }
        public ActionResult Pending()
        {
            return View();
        }
        public JsonResult GetPendingChallanInfoAsDataSource([DataSourceRequest]DataSourceRequest request, PendingChallanInfoVM model)
        {
            DataSourceResult data = _receiptService.GetPendingChallanInfoAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePendingChallanInfo(PendingChallanInfoVM model)
        {
            ResponseViewModel rmodel = _receiptService.SavePendingChallanInfo(model);
            return Json(rmodel, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SavePendingChallanReceipt(List<PendingChallanInfoVM> list)
        {
            ResponseViewModel model = _receiptService.SavePendingChallanReceipt(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePendingDemandDraft(DemandDraftViewModel model)
        {
            model = _receiptService.SavePendingDemandDraft(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
    }
}